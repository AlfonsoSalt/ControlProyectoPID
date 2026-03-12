using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO.Ports;
using System.Windows.Forms;

namespace ControlProyectoPID
{
    public partial class Form1 : Form
    {
        // ── Colores ───────────────────────────────────────────────────
        readonly Color ACCENT = Color.FromArgb(0, 200, 150);
        readonly Color AMBER = Color.FromArgb(255, 160, 60);
        readonly Color BORDER = Color.FromArgb(48, 54, 61);
        readonly Color TXTSEC = Color.FromArgb(130, 138, 150);
        readonly Color SURFACE = Color.FromArgb(15, 15, 15);
        readonly Color RED = Color.FromArgb(255, 80, 80);
        readonly Color BLUE = Color.FromArgb(120, 180, 255);

        // ── Protocolo Serial ──────────────────────────────────────────
        const byte HEADER = 0xCA;
        byte[] rxPacket = new byte[5];
        int rxIndex = 0;
        bool esperandoHeader = true;

        // ── Datos del PIC ─────────────────────────────────────────────
        short posicion = 0;
        ushort pasos = 0;
        double velocidad = 0.0;
        double velocidadrps = 0.0;
        DateTime ultimaTransmision = DateTime.MinValue;//fijado por que se dibuja feo

        double varTiempo = 0.001;

        // ── PID ───────────────────────────────────────────────────────
        double setpoint = 0;
        double integral = 0;
        double prevError = 0;
        double output = 0;

        // ── Gráfica ───────────────────────────────────────────────────
        const int MAX_PTS = 1000;
        List<double> histPos = new List<double>();
        List<double> histSP = new List<double>();
        List<double> histPasos = new List<double>();

        // ── Históricos adicionales ────────────────────────────────
        List<double> histVel = new List<double>();
        List<double> histAcel = new List<double>();
        double velocidadAnterior = 0;
        DateTime ultimaVelocidad = DateTime.MinValue;

        // ── Selector de gráfica activa ────────────────────────────
        // 0 = Posición  1 = Pasos  2 = Velocidad  3 = Aceleración
        int graficaActiva = 0;

        bool running = false;
        bool connected = false;

        // ── Captura CSV ───────────────────────────────────────────
        bool capturando = false;
        List<string[]> csvDatos = new List<string[]>();
        DateTime inicioCapturaCSV = DateTime.MinValue;

        // ─────────────────────────────────────────────────────────────
        public Form1()
        {
            InitializeComponent();
        }

        // ══════════════════════════════════════════════════════════════
        //  EVENTOS GENERADOS POR EL DISEÑADOR — no borrar
        // ══════════════════════════════════════════════════════════════

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarPuertos();
            serialPort1.DataReceived += SerialPort1_DataReceived;
        }

        // Estos dos los generó el diseñador al hacer doble clic accidentalmente
        // Los dejamos vacíos para que no rompa la compilación
        private void label1_Click(object sender, EventArgs e) { }
        private void lblStatus_Click(object sender, EventArgs e) { }

        // ── Cambios en NumericUpDown ───────────────────────────────────
        private void numKp_ValueChanged(object sender, EventArgs e) { /* se lee directo en el timer */ }
        private void numKi_ValueChanged(object sender, EventArgs e) { /* se lee directo en el timer */ }
        private void numKd_ValueChanged(object sender, EventArgs e) { /* se lee directo en el timer */ }

        private void numSP_ValueChanged(object sender, EventArgs e)
        {
            setpoint = (double)numSP.Value;
        }

        // ── Paint del panel de estado (si lo generó el diseñador) ─────
        private void pnlStatus_Paint(object sender, PaintEventArgs e)
        {
            // Puedes dejar esto vacío o dibujar una línea superior
            Graphics g = e.Graphics;
            g.DrawLine(new Pen(BORDER, 1), 0, 0, pnlStatus.Width, 0);
        }

        // ══════════════════════════════════════════════════════════════
        //  BOTONES
        // ══════════════════════════════════════════════════════════════

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (!connected)
            {
                try
                {
                    serialPort1.PortName = cbxPort.SelectedItem != null
                        ? cbxPort.SelectedItem.ToString() : "COM9";
                    serialPort1.BaudRate = int.Parse(cbxBaud.SelectedItem != null
                        ? cbxBaud.SelectedItem.ToString() : "115200");
                    serialPort1.Open();

                    connected = true;
                    btnConnect.Text = "DESCONECTAR";
                    btnConnect.BackColor = RED;

                    lblStatus.Text = "✓ Conectado en " + serialPort1.PortName;
                    AgregarLog("── Conexión abierta: " + serialPort1.PortName
                             + " @ " + serialPort1.BaudRate + " baud ──");
                }
                catch (Exception ex)
                {
                    lblStatus.Text = "✗ Error: " + ex.Message;
                    AgregarLog("ERROR al abrir puerto: " + ex.Message);
                }
            }
            else
            {
                serialPort1.Close();
                connected = false;
                btnConnect.Text = "CONECTAR";
                btnConnect.BackColor = ACCENT;
                lblStatus.Text = "Desconectado.";
                AgregarLog("── Puerto cerrado ──");
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            running = !running;

            if (running)
            {
                timerUI.Start();
                btnStart.Text = "■  DETENER";
                btnStart.BackColor = RED;
                lblStatus.Text = "Control activo.";
            }
            else
            {
                timerUI.Stop();
                btnStart.Text = "▶  INICIAR";
                btnStart.BackColor = ACCENT;
                lblStatus.Text = "Control detenido.";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            integral = 0;
            prevError = 0;
            output = 0;
            histPos.Clear();
            histSP.Clear();
            posicion = 0;
            pasos = 0;
            velocidad = 0;
            lblStatus.Text = "Variables reiniciadas.";
            pnlGraph.Invalidate();
            pnlMetrics.Invalidate();
            histVel.Clear();
            histAcel.Clear();
            histPasos.Clear();
        }

        // ══════════════════════════════════════════════════════════════
        //  TIMER
        // ══════════════════════════════════════════════════════════════

        private void timerUI_Tick(object sender, EventArgs e)
        {
            // Solo refresca los paneles visuales
            pnlGraph.Invalidate();
            pnlMetrics.Invalidate();
        }

        // ══════════════════════════════════════════════════════════════
        //  SERIAL
        // ══════════════════════════════════════════════════════════════

        private void SerialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int n = serialPort1.BytesToRead;
                byte[] buf = new byte[n];
                serialPort1.Read(buf, 0, n);
                foreach (byte b in buf)
                    ProcesarByte(b);
            }
            catch { }
        }

        void ProcesarByte(byte b)
        {
            if (esperandoHeader)
            {
                if (b == HEADER)
                {
                    rxPacket[0] = b;
                    rxIndex = 1;
                    esperandoHeader = false;
                }
                return;
            }

            rxPacket[rxIndex] = b;
            rxIndex++;

            if (rxIndex == 5)
            {
                ProcesarPaquete();
                rxIndex = 0;
                esperandoHeader = true;
            }
        }

        void ProcesarPaquete()
        {
            // ── Decodificar bytes ────────────────
            posicion = (short)((rxPacket[1] << 8) | rxPacket[2]);
            pasos = (ushort)((rxPacket[3] << 8) | rxPacket[4]);

            // ── Tiempo entre transmisiones ───────
            DateTime ahora = DateTime.UtcNow;
            double dt = 0;

            if (ultimaTransmision != DateTime.MinValue)
            {
                dt = (ahora - ultimaTransmision).TotalSeconds;
                if (dt > 0)
                {
                    double velAnterior = velocidad;
                    velocidad = ((360.0 / 2000.0) * pasos) / dt;
                    velocidadrps = velocidad / 360.0;

                    double acel = (velocidad - velAnterior) / dt;
                    histAcel.Add(acel);
                    if (histAcel.Count > MAX_PTS) histAcel.RemoveAt(0);
                }
            }
            ultimaTransmision = ahora;

            // ── Calcular PID ----------------------------------------------
            // Se calcula aquí, justo al recibir el dato fresco del PIC
            double error = setpoint - posicion;
            integral += error * (dt > 0 ? dt : 0.001);
            double deriv = (dt > 0) ? (error - prevError) / dt : 0;

            output = (double)numKp.Value * error
                   + (double)numKi.Value * integral
                   + (double)numKd.Value * deriv;

            if (output > 100) output = 100;
            if (output < -100) output = -100;

            prevError = error;

            // ── Enviar comando al PIC inmediatamente ──────────────────────
            if (connected && serialPort1.IsOpen)
                EnviarComando();

            // ── Guardar históricos ────────────────────────────────────────
            histPos.Add(posicion);
            histSP.Add(setpoint);
            histVel.Add(velocidad);
            histPasos.Add(pasos);

            if (histPos.Count > MAX_PTS) histPos.RemoveAt(0);
            if (histSP.Count > MAX_PTS) histSP.RemoveAt(0);
            if (histVel.Count > MAX_PTS) histVel.RemoveAt(0);
            if (histPasos.Count > MAX_PTS) histPasos.RemoveAt(0);

            // ── CSV ───────────────────────────────────────────────────────
            if (capturando)
            {
                double tiempoS = (ahora - inicioCapturaCSV).TotalSeconds;
                double acel = histAcel.Count > 0 ? histAcel[histAcel.Count - 1] : 0;

                csvDatos.Add(new string[]
                {
            tiempoS.ToString("F3"),
            posicion.ToString(),
            pasos.ToString(),
            velocidadrps.ToString("F4"),
            velocidad.ToString("F4"),
            acel.ToString("F4"),
            setpoint.ToString("F2"),
            output.ToString("F4")
                });
            }

            // ── Log RX ────────────────────────────────────────────────────
            string rawBytes = "";
            foreach (byte b in rxPacket)
                rawBytes += b.ToString("X2") + " ";
            AgregarLog("RX [ " + rawBytes.Trim() + " ]");

            // ── Actualizar status ─────────────────────────────────────────
            Invoke(new Action(delegate
            {
                lblStatus.Text = DateTime.Now.ToString("HH:mm:ss:fff")
                    + "  POS: " + posicion
                    + "  VEL: " + velocidad.ToString("F1") + " °/s"
                    + "  OUT: " + output.ToString("F1");
            }));
        }

        void EnviarComando()
        {
            try
            {
                // ── Dirección ─────────────────────────────────────────────
                // Igual que el PIC: output<0 → FW (0xF0) | output>0 → BW (0xBA)
                byte dirByte;
                if (output < 0)
                    dirByte = 0xF0;   // Forward
                else if (output > 0)
                    dirByte = 0xBA;   // Backward
                else
                    dirByte = 0x00;   // Stop

                // ── Mapeo |output| [0,100] → PWM [510, 800] ───────────────
                // Igual que el PIC: duty = absu * 963 / 12, clamp [510,800]
                // Equivalente lineal desde la PC:
                // PWM = 510 + (|output| / 100.0) * 290
                double absOutput = Math.Abs(output);
                int pwm = (int)(510.0 + (absOutput / 100.0) * 290.0);

                if (pwm > 800) pwm = 800;
                if (pwm < 510) pwm = 510;

                // Si output es exactamente 0, apagar PWM
                if (output == 0) pwm = 0;

                byte pwmHigh = (byte)((pwm >> 8) & 0xFF);
                byte pwmLow = (byte)(pwm & 0xFF);

                // ── Trama: CA | dir | PWM_H | PWM_L ──────────────────────
                byte[] trama = new byte[] { 0xCA, dirByte, pwmHigh, pwmLow };
                serialPort1.Write(trama, 0, trama.Length);

                // ── Log TX ────────────────────────────────────────────────
                string log = "CA "
                           + dirByte.ToString("X2") + " "
                           + pwmHigh.ToString("X2") + " "
                           + pwmLow.ToString("X2")
                           + "  (OUT:" + output.ToString("F1")
                           + "  PWM:" + pwm + ")";

                AgregarLogOUT(log);
            }
            catch (Exception ex)
            {
                AgregarLogOUT("ERROR TX: " + ex.Message);
            }
        }

        // ══════════════════════════════════════════════════════════════
        //  GRÁFICA GDI+ banda la verdad si le pedí a chat para que lo deje bonito
        // ══════════════════════════════════════════════════════════════

        private void pnlGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(SURFACE);

            int W = pnlGraph.Width;
            int H = pnlGraph.Height;
            int pL = 60, pR = 14, pT = 28, pB = 34;
            int plotW = W - pL - pR;
            int plotH = H - pT - pB;

            // ── Seleccionar datos y etiquetas según gráfica activa ──────── -------------------------------------------- CAMBIAR PARA GRAFICAS ASÍ
            List<double> datos;
            string etiquetaY;
            Color colorLinea;
            double yMin, yMax;

            switch (graficaActiva)
            {
                case 1:
                    datos = histPasos;
                    etiquetaY = "R/s";
                    colorLinea = AMBER;
                    yMin = -1000;
                    yMax = 100000;
                   break;
                case 2:
                    datos = histVel;
                    etiquetaY = "°/s";
                    colorLinea = BLUE;
                    yMin = -1000;
                    yMax = 100000;
                   break;
                case 3:
                    datos = histAcel;
                    etiquetaY = "°/s²";
                    colorLinea = RED;
                    yMin = -1000;
                    yMax = 1000;
                   break;
                default: // 0 = Posición
                    datos = histPos;
                    etiquetaY = "pulsos";
                    colorLinea = ACCENT;
                    yMin = -200;
                    yMax = 4200;
                   break;
            }

           /* // ── Ajuste dinámico del rango Y ───────────────────────────────
            if (datos.Count > 1)
            {
                double dMin = datos[0], dMax = datos[0];
                foreach (double v in datos)
                {
                    if (v < dMin) dMin = v;
                    if (v > dMax) dMax = v;
                }
                double margen = (dMax - dMin) * 0.1;
                if (margen < 1) margen = 1;
                yMin = dMin - margen;
                yMax = dMax + margen;
                if (yMin == yMax) { yMin -= 1; yMax += 1; }
            }*/

            // ── Grid y etiquetas Y ────────────────────────────────────────
            Font fNum = new Font("MS UI Gothic", 7.5f);
            Brush brSec = new SolidBrush(TXTSEC);
            Pen gridPen = new Pen(Color.FromArgb(28, 255, 255, 255), 1f);
            gridPen.DashStyle = DashStyle.Dash;

            for (int i = 0; i <= 5; i++)
            {
                int gy = pT + plotH * i / 5;
                double val = yMax - (yMax - yMin) * i / 5;
                g.DrawLine(gridPen, pL, gy, pL + plotW, gy);
                g.DrawString(val.ToString("F0"), fNum, brSec, 2, gy - 7);
            }

            gridPen.Dispose();

            // Marco y etiqueta eje Y
            Pen borderPen = new Pen(BORDER, 1);
            g.DrawRectangle(borderPen, pL, pT, plotW, plotH);
            borderPen.Dispose();

            g.DrawString(etiquetaY, new Font("Segoe UI", 7.5f), brSec, 2, pT - 14);

            // ── Línea cero si aplica ──────────────────────────────────────
            if (yMin < 0 && yMax > 0)
            {
                float yZero = MapY(0, yMin, yMax, pT, plotH);
                Pen zeroPen = new Pen(Color.FromArgb(60, 255, 255, 255), 1f);
                g.DrawLine(zeroPen, pL, yZero, pL + plotW, yZero);
                zeroPen.Dispose();
            }

            if (datos.Count < 2)
            {
                // Mensaje de espera
                Font fWait = new Font("Segoe UI", 9f);
                g.DrawString("Esperando datos...", fWait,
                    new SolidBrush(TXTSEC),
                    pL + plotW / 2 - 60, pT + plotH / 2 - 10);
                fWait.Dispose();
                fNum.Dispose();
                brSec.Dispose();
                return;
            }

            // ── Setpoint (solo en Pos) ─────────────────────────
            if (graficaActiva == 0 && histSP.Count >= 2)
            {
                PointF[] ptsSP = new PointF[histSP.Count];
                for (int i = 0; i < histSP.Count; i++)
                    ptsSP[i] = new PointF(
                        MapX(i, histSP.Count, pL, plotW),
                        MapY(histSP[i], yMin, yMax, pT, plotH));

                Pen spPen = new Pen(Color.FromArgb(160, AMBER), 1.5f);
                spPen.DashStyle = DashStyle.Dash;
                g.DrawLines(spPen, ptsSP);
                spPen.Dispose();
            }

            // ── Área rellena + línea principal ───────────────────────────
            PointF[] pts = new PointF[datos.Count];
            for (int i = 0; i < datos.Count; i++)
                pts[i] = new PointF(
                    MapX(i, datos.Count, pL, plotW),
                    MapY(datos[i], yMin, yMax, pT, plotH));

            PointF[] fillPts = new PointF[pts.Length + 2];
            pts.CopyTo(fillPts, 0);
            fillPts[pts.Length] = new PointF(pts[pts.Length - 1].X, pT + plotH);
            fillPts[pts.Length + 1] = new PointF(pL, pT + plotH);

            LinearGradientBrush grad = new LinearGradientBrush(
                new PointF(0, pT), new PointF(0, pT + plotH),
                Color.FromArgb(50, colorLinea), Color.Transparent);
            g.FillPolygon(grad, fillPts);
            grad.Dispose();

            Pen lineaPen = new Pen(colorLinea, 2f);
            g.DrawLines(lineaPen, pts);
            lineaPen.Dispose();

            // Punto actual
            PointF last = pts[pts.Length - 1];
            SolidBrush dotBrush = new SolidBrush(colorLinea);
            g.FillEllipse(dotBrush, last.X - 5, last.Y - 5, 10, 10);
            dotBrush.Dispose();

            // ── Leyenda ───────────────────────────────────────────────────
            string[] leyTxt = { "Posición", "Setpoint" };
            Color[] leyColor = { colorLinea, AMBER };
            bool[] leyDash = { false, true };
            int cx = pL;

            for (int i = 0; i < (graficaActiva == 0 ? 2 : 1); i++)
            {
                Pen lp = new Pen(leyColor[i], leyDash[i] ? 1.5f : 2f);
                if (leyDash[i]) lp.DashStyle = DashStyle.Dash;
                g.DrawLine(lp, cx, 14, cx + 16, 14);
                lp.Dispose();
                g.DrawString(leyTxt[i], new Font("Segoe UI", 8f), brSec, cx + 20, 6);
                cx += 100;
            }

            fNum.Dispose();
            brSec.Dispose();
        }

        void ExportarCSV()
        {
            try
            {
                SaveFileDialog dlg = new SaveFileDialog();
                dlg.Title = "Guardar datos capturados";
                dlg.Filter = "Archivo CSV|*.csv";
                dlg.FileName = "captura_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(dlg.FileName, false, System.Text.Encoding.UTF8))
                {
                    // Encabezado
                    sw.WriteLine("Tiempo(s),Posicion(pulsos),Velocidad(rps),Velocidad(grad_s),Aceleracion(grad_s2),Setpoint,SalidaPID");

                    foreach (string[] fila in csvDatos)
                        sw.WriteLine(string.Join(",", fila));
                }

                int n = csvDatos.Count;
                csvDatos.Clear();

                lblStatus.Text = "✓ CSV exportado: " + n + " muestras → " + dlg.FileName;
                AgregarLog("── CSV exportado: " + n + " muestras ──");
            }
            catch (Exception ex)
            {
                lblStatus.Text = "✗ Error al exportar: " + ex.Message;
                AgregarLog("ERROR CSV: " + ex.Message);
            }
        }

        // ══════════════════════════════════════════════════════════════
        //  MÉTRICAS GDI+
        // ══════════════════════════════════════════════════════════════

        private void pnlMetrics_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int pw = pnlMetrics.Width;
            int ph = pnlMetrics.Height;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(SURFACE);
            g.DrawLine(new Pen(BORDER, 1), 0, 0, pw, 0);

            string[] titulos = { "POSICIÓN encoder", "VELOCIDAD RPS", "VELOCIDAD (°/s)", "ERROR", "SALIDA PID" };
            string[] valores =
            {
                posicion.ToString(),
                velocidadrps.ToString("F2"),
                velocidad.ToString("F2"),
                (setpoint - posicion).ToString("+0;-0"),
                output.ToString("F2")
            };
            Color[] colores = { ACCENT, AMBER, BLUE, RED, Color.FromArgb(200, 200, 200) };

            int cw = pw / titulos.Length;
            Font fLbl = new Font("MS UI Gothic", 10f);
            Font fVal = new Font("MS UI Gothic", 17f, FontStyle.Bold);
            Pen divPen = new Pen(BORDER, 1);

            for (int i = 0; i < titulos.Length; i++)
            {
                int cx = i * cw;
                if (i > 0)
                    g.DrawLine(divPen, cx, 6, cx, ph - 6);

                g.DrawString(titulos[i], fLbl, new SolidBrush(TXTSEC), cx + 10, 8);
                g.DrawString(valores[i], fVal, new SolidBrush(colores[i]), cx + 10, 26);
            }

            fLbl.Dispose();
            fVal.Dispose();
            divPen.Dispose();
        }

        // ══════════════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════════════

        float MapX(int i, int count, int pL, int plotW)
        {
            return pL + (float)i / Math.Max(count - 1, 1) * plotW;
        }

        float MapY(double v, double yMin, double yMax, int pT, int plotH)
        {
            return pT + plotH - (float)((v - yMin) / (yMax - yMin) * plotH);
        }

        void CargarPuertos()
        {
            cbxPort.Items.Clear();
            string[] puertos = SerialPort.GetPortNames();

            if (puertos.Length > 0)
            {
                foreach (string p in puertos)
                    cbxPort.Items.Add(p);
                cbxPort.SelectedIndex = 0;
            }
            else
            {
                cbxPort.Items.Add("COM9");
                cbxPort.SelectedIndex = 0;
            }

            cbxBaud.Items.Clear();
            cbxBaud.Items.AddRange(new string[] { "9600", "19200", "38400", "57600", "115200" });
            cbxBaud.SelectedItem = "115200";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (serialPort1.IsOpen)
                serialPort1.Close();
            base.OnFormClosing(e);
        }

        private void cbxBaud_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbxPort_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // Máximo de líneas en el log antes de limpiar automáticamente
        const int MAX_LOG_LINES = 6;

        void AgregarLog(string texto)
        {
            if (rtxLog.InvokeRequired)
            {
                rtxLog.Invoke(new Action(delegate { AgregarLog(texto); }));
                return;
            }

            string linea = DateTime.Now.ToString("mm:ss.fff") + "  " + texto;
            rtxLog.AppendText(linea + "\n");
            rtxLog.ScrollToCaret();

            if (rtxLog.Lines.Length > MAX_LOG_LINES)
            {
                rtxLog.Select(0, rtxLog.GetFirstCharIndexFromLine(
                    rtxLog.Lines.Length - MAX_LOG_LINES));
                rtxLog.SelectedText = "      ";
            }
        }

        const int MAX_LOG_LINES_OUT = 6;

        void AgregarLogOUT(string texto)
        {
            if (txbSerialOUT.InvokeRequired)
            {
                txbSerialOUT.Invoke(new Action(delegate { AgregarLogOUT(texto); }));
                return;
            }

            string linea = DateTime.Now.ToString("mm:ss.fff") + "  TX → " + texto;
            txbSerialOUT.AppendText(linea + "\n");
            txbSerialOUT.ScrollToCaret();

            if (txbSerialOUT.Lines.Length > MAX_LOG_LINES_OUT)
            {
                txbSerialOUT.Select(0, txbSerialOUT.GetFirstCharIndexFromLine(
                    txbSerialOUT.Lines.Length - MAX_LOG_LINES_OUT));
                txbSerialOUT.SelectedText = "    ";
            }
        }

        private void btLimpiarOUT_Click(object sender, EventArgs e)
        {
            txbSerialOUT.Clear();
        }

        private void btnClearLog_Click_1(object sender, EventArgs e)
        {
            rtxLog.Clear();
            histVel.Clear();
            histAcel.Clear();
            histPasos.Clear();
        }

        private void rbPos_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPos.Checked) graficaActiva = 0;
            pnlGraph.Invalidate();
        }

        private void rbPasos_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPasos.Checked) graficaActiva = 1;
            pnlGraph.Invalidate();
        }

        private void rbVel_CheckedChanged(object sender, EventArgs e)
        {
            if (rbVel.Checked) graficaActiva = 2;
            pnlGraph.Invalidate();
        }

        private void rbAcel_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAcel.Checked) graficaActiva = 3;
            pnlGraph.Invalidate();
        }

        private void btImprimir_Click(object sender, EventArgs e)
        {
            if (!capturando)
            {
                // ── Iniciar captura ───────────────────────────────────
                capturando = true;
                csvDatos.Clear();
                inicioCapturaCSV = DateTime.UtcNow;

                btImprimir.Text = "⏹  EXPORTAR CSV";
                btImprimir.BackColor = AMBER;
                btImprimir.ForeColor = Color.FromArgb(13, 17, 23);

                lblStatus.Text = "● Capturando datos para CSV...";
                AgregarLog("── Inicio de captura CSV ──");
            }
            else
            {
                // ── Detener y exportar ────────────────────────────────
                capturando = false;

                btImprimir.Text = "⏺  CAPTURAR CSV";
                btImprimir.BackColor = Color.FromArgb(48, 54, 61);
                btImprimir.ForeColor = Color.FromArgb(130, 138, 150);

                AgregarLog("── Fin de captura: " + csvDatos.Count + " muestras ──");
                ExportarCSV();
            }
        }

        private void nupdVardeTiempo_ValueChanged(object sender, EventArgs e)
        {
            varTiempo = (double)nupdVardeTiempo.Value;
        }
    }
}