namespace ControlProyectoPID
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.nupdVardeTiempo = new System.Windows.Forms.NumericUpDown();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.numSP = new System.Windows.Forms.NumericUpDown();
            this.lblTitSP = new System.Windows.Forms.Label();
            this.numKd = new System.Windows.Forms.NumericUpDown();
            this.lblKd = new System.Windows.Forms.Label();
            this.numKi = new System.Windows.Forms.NumericUpDown();
            this.lblKi = new System.Windows.Forms.Label();
            this.numKp = new System.Windows.Forms.NumericUpDown();
            this.lblKp = new System.Windows.Forms.Label();
            this.lblTitPID = new System.Windows.Forms.Label();
            this.btnConnect = new System.Windows.Forms.Button();
            this.cbxBaud = new System.Windows.Forms.ComboBox();
            this.lblBaud = new System.Windows.Forms.Label();
            this.cbxPort = new System.Windows.Forms.ComboBox();
            this.lblPuerto = new System.Windows.Forms.Label();
            this.lblTitConexion = new System.Windows.Forms.Label();
            this.pnlGraph = new System.Windows.Forms.Panel();
            this.btImprimir = new System.Windows.Forms.Button();
            this.rbAcel = new System.Windows.Forms.RadioButton();
            this.rbVel = new System.Windows.Forms.RadioButton();
            this.rbPasos = new System.Windows.Forms.RadioButton();
            this.rbPos = new System.Windows.Forms.RadioButton();
            this.pnlMetrics = new System.Windows.Forms.Panel();
            this.timerUI = new System.Windows.Forms.Timer(this.components);
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.rtxLog = new System.Windows.Forms.RichTextBox();
            this.lblTitLog = new System.Windows.Forms.Label();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.btLimpiarOUT = new System.Windows.Forms.Button();
            this.lblmonitorout = new System.Windows.Forms.Label();
            this.txbSerialOUT = new System.Windows.Forms.RichTextBox();
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupdVardeTiempo)).BeginInit();
            this.pnlStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKp)).BeginInit();
            this.pnlGraph.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.Transparent;
            this.pnlLeft.Controls.Add(this.nupdVardeTiempo);
            this.pnlLeft.Controls.Add(this.pnlStatus);
            this.pnlLeft.Controls.Add(this.btnReset);
            this.pnlLeft.Controls.Add(this.btnStart);
            this.pnlLeft.Controls.Add(this.numSP);
            this.pnlLeft.Controls.Add(this.lblTitSP);
            this.pnlLeft.Controls.Add(this.numKd);
            this.pnlLeft.Controls.Add(this.lblKd);
            this.pnlLeft.Controls.Add(this.numKi);
            this.pnlLeft.Controls.Add(this.lblKi);
            this.pnlLeft.Controls.Add(this.numKp);
            this.pnlLeft.Controls.Add(this.lblKp);
            this.pnlLeft.Controls.Add(this.lblTitPID);
            this.pnlLeft.Controls.Add(this.btnConnect);
            this.pnlLeft.Controls.Add(this.cbxBaud);
            this.pnlLeft.Controls.Add(this.lblBaud);
            this.pnlLeft.Controls.Add(this.cbxPort);
            this.pnlLeft.Controls.Add(this.lblPuerto);
            this.pnlLeft.Controls.Add(this.lblTitConexion);
            this.pnlLeft.Location = new System.Drawing.Point(16, 12);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(268, 620);
            this.pnlLeft.TabIndex = 0;
            // 
            // nupdVardeTiempo
            // 
            this.nupdVardeTiempo.DecimalPlaces = 4;
            this.nupdVardeTiempo.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nupdVardeTiempo.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.nupdVardeTiempo.Location = new System.Drawing.Point(17, 481);
            this.nupdVardeTiempo.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nupdVardeTiempo.Name = "nupdVardeTiempo";
            this.nupdVardeTiempo.Size = new System.Drawing.Size(135, 28);
            this.nupdVardeTiempo.TabIndex = 16;
            this.nupdVardeTiempo.Value = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.nupdVardeTiempo.ValueChanged += new System.EventHandler(this.nupdVardeTiempo_ValueChanged);
            // 
            // pnlStatus
            // 
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Location = new System.Drawing.Point(11, 538);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(248, 65);
            this.pnlStatus.TabIndex = 3;
            this.pnlStatus.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlStatus_Paint);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblStatus.Location = new System.Drawing.Point(3, 21);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(232, 16);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Listo. Selecciona un puerto COM.";
            this.lblStatus.Click += new System.EventHandler(this.lblStatus_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(11, 402);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(248, 23);
            this.btnReset.TabIndex = 15;
            this.btnReset.Text = "RESET";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnStart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnStart.Cursor = System.Windows.Forms.Cursors.PanEast;
            this.btnStart.Location = new System.Drawing.Point(159, 359);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(100, 28);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "▶  INICIAR";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // numSP
            // 
            this.numSP.DecimalPlaces = 2;
            this.numSP.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numSP.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numSP.Location = new System.Drawing.Point(14, 359);
            this.numSP.Name = "numSP";
            this.numSP.Size = new System.Drawing.Size(136, 28);
            this.numSP.TabIndex = 14;
            this.numSP.ValueChanged += new System.EventHandler(this.numSP_ValueChanged);
            // 
            // lblTitSP
            // 
            this.lblTitSP.AutoSize = true;
            this.lblTitSP.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitSP.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblTitSP.Location = new System.Drawing.Point(11, 336);
            this.lblTitSP.Name = "lblTitSP";
            this.lblTitSP.Size = new System.Drawing.Size(105, 21);
            this.lblTitSP.TabIndex = 13;
            this.lblTitSP.Text = "SETPOINT";
            // 
            // numKd
            // 
            this.numKd.DecimalPlaces = 2;
            this.numKd.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numKd.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numKd.Location = new System.Drawing.Point(14, 297);
            this.numKd.Name = "numKd";
            this.numKd.Size = new System.Drawing.Size(135, 28);
            this.numKd.TabIndex = 12;
            this.numKd.ValueChanged += new System.EventHandler(this.numKd_ValueChanged);
            // 
            // lblKd
            // 
            this.lblKd.AutoSize = true;
            this.lblKd.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKd.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblKd.Location = new System.Drawing.Point(11, 274);
            this.lblKd.Name = "lblKd";
            this.lblKd.Size = new System.Drawing.Size(145, 21);
            this.lblKd.TabIndex = 11;
            this.lblKd.Text = "Kd  (Derivativo)";
            // 
            // numKi
            // 
            this.numKi.DecimalPlaces = 2;
            this.numKi.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numKi.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numKi.Location = new System.Drawing.Point(14, 238);
            this.numKi.Name = "numKi";
            this.numKi.Size = new System.Drawing.Size(135, 28);
            this.numKi.TabIndex = 10;
            this.numKi.ValueChanged += new System.EventHandler(this.numKi_ValueChanged);
            // 
            // lblKi
            // 
            this.lblKi.AutoSize = true;
            this.lblKi.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKi.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblKi.Location = new System.Drawing.Point(11, 215);
            this.lblKi.Name = "lblKi";
            this.lblKi.Size = new System.Drawing.Size(116, 21);
            this.lblKi.TabIndex = 9;
            this.lblKi.Text = "Ki  (Integral)";
            // 
            // numKp
            // 
            this.numKp.DecimalPlaces = 2;
            this.numKp.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numKp.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numKp.Location = new System.Drawing.Point(14, 184);
            this.numKp.Name = "numKp";
            this.numKp.Size = new System.Drawing.Size(135, 28);
            this.numKp.TabIndex = 8;
            this.numKp.ValueChanged += new System.EventHandler(this.numKp_ValueChanged);
            // 
            // lblKp
            // 
            this.lblKp.AutoSize = true;
            this.lblKp.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKp.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblKp.Location = new System.Drawing.Point(11, 161);
            this.lblKp.Name = "lblKp";
            this.lblKp.Size = new System.Drawing.Size(167, 21);
            this.lblKp.TabIndex = 7;
            this.lblKp.Text = "Kp  (Proporcional)";
            // 
            // lblTitPID
            // 
            this.lblTitPID.AutoSize = true;
            this.lblTitPID.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblTitPID.Location = new System.Drawing.Point(63, 139);
            this.lblTitPID.Name = "lblTitPID";
            this.lblTitPID.Size = new System.Drawing.Size(137, 16);
            this.lblTitPID.TabIndex = 6;
            this.lblTitPID.Text = "PARÁMETROS PID";
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(138, 101);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(121, 23);
            this.btnConnect.TabIndex = 5;
            this.btnConnect.Text = "CONECTAR";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // cbxBaud
            // 
            this.cbxBaud.FormattingEnabled = true;
            this.cbxBaud.Location = new System.Drawing.Point(11, 101);
            this.cbxBaud.Name = "cbxBaud";
            this.cbxBaud.Size = new System.Drawing.Size(121, 24);
            this.cbxBaud.TabIndex = 4;
            this.cbxBaud.SelectedIndexChanged += new System.EventHandler(this.cbxBaud_SelectedIndexChanged);
            // 
            // lblBaud
            // 
            this.lblBaud.AutoSize = true;
            this.lblBaud.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblBaud.Location = new System.Drawing.Point(11, 81);
            this.lblBaud.Name = "lblBaud";
            this.lblBaud.Size = new System.Drawing.Size(78, 16);
            this.lblBaud.TabIndex = 3;
            this.lblBaud.Text = "Baud Rate";
            // 
            // cbxPort
            // 
            this.cbxPort.FormattingEnabled = true;
            this.cbxPort.Location = new System.Drawing.Point(11, 51);
            this.cbxPort.Name = "cbxPort";
            this.cbxPort.Size = new System.Drawing.Size(121, 24);
            this.cbxPort.TabIndex = 2;
            this.cbxPort.SelectedIndexChanged += new System.EventHandler(this.cbxPort_SelectedIndexChanged);
            // 
            // lblPuerto
            // 
            this.lblPuerto.AutoSize = true;
            this.lblPuerto.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblPuerto.Location = new System.Drawing.Point(8, 31);
            this.lblPuerto.Name = "lblPuerto";
            this.lblPuerto.Size = new System.Drawing.Size(92, 16);
            this.lblPuerto.TabIndex = 1;
            this.lblPuerto.Text = "Puerto COM";
            this.lblPuerto.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblTitConexion
            // 
            this.lblTitConexion.AutoSize = true;
            this.lblTitConexion.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblTitConexion.Location = new System.Drawing.Point(63, 10);
            this.lblTitConexion.Name = "lblTitConexion";
            this.lblTitConexion.Size = new System.Drawing.Size(140, 16);
            this.lblTitConexion.TabIndex = 0;
            this.lblTitConexion.Text = "CONEXIÓN SERIAL";
            // 
            // pnlGraph
            // 
            this.pnlGraph.Controls.Add(this.rbAcel);
            this.pnlGraph.Controls.Add(this.rbVel);
            this.pnlGraph.Controls.Add(this.rbPasos);
            this.pnlGraph.Controls.Add(this.rbPos);
            this.pnlGraph.Location = new System.Drawing.Point(318, 12);
            this.pnlGraph.Name = "pnlGraph";
            this.pnlGraph.Size = new System.Drawing.Size(837, 509);
            this.pnlGraph.TabIndex = 1;
            this.pnlGraph.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGraph_Paint);
            // 
            // btImprimir
            // 
            this.btImprimir.Location = new System.Drawing.Point(1017, 596);
            this.btImprimir.Name = "btImprimir";
            this.btImprimir.Size = new System.Drawing.Size(112, 35);
            this.btImprimir.TabIndex = 4;
            this.btImprimir.Text = "IMPRIMIR >";
            this.btImprimir.UseVisualStyleBackColor = true;
            this.btImprimir.Click += new System.EventHandler(this.btImprimir_Click);
            // 
            // rbAcel
            // 
            this.rbAcel.AutoSize = true;
            this.rbAcel.ForeColor = System.Drawing.Color.Red;
            this.rbAcel.Location = new System.Drawing.Point(401, 10);
            this.rbAcel.Name = "rbAcel";
            this.rbAcel.Size = new System.Drawing.Size(103, 20);
            this.rbAcel.TabIndex = 3;
            this.rbAcel.Text = "Aceleración";
            this.rbAcel.UseVisualStyleBackColor = true;
            this.rbAcel.CheckedChanged += new System.EventHandler(this.rbAcel_CheckedChanged);
            // 
            // rbVel
            // 
            this.rbVel.AutoSize = true;
            this.rbVel.ForeColor = System.Drawing.Color.LightSalmon;
            this.rbVel.Location = new System.Drawing.Point(289, 10);
            this.rbVel.Name = "rbVel";
            this.rbVel.Size = new System.Drawing.Size(89, 20);
            this.rbVel.TabIndex = 2;
            this.rbVel.Text = "Velocidad";
            this.rbVel.UseVisualStyleBackColor = true;
            this.rbVel.CheckedChanged += new System.EventHandler(this.rbVel_CheckedChanged);
            // 
            // rbPasos
            // 
            this.rbPasos.AutoSize = true;
            this.rbPasos.ForeColor = System.Drawing.Color.Aquamarine;
            this.rbPasos.Location = new System.Drawing.Point(201, 8);
            this.rbPasos.Name = "rbPasos";
            this.rbPasos.Size = new System.Drawing.Size(65, 20);
            this.rbPasos.TabIndex = 1;
            this.rbPasos.Text = "Pasos";
            this.rbPasos.UseVisualStyleBackColor = true;
            this.rbPasos.CheckedChanged += new System.EventHandler(this.rbPasos_CheckedChanged);
            // 
            // rbPos
            // 
            this.rbPos.AutoSize = true;
            this.rbPos.Checked = true;
            this.rbPos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.rbPos.Location = new System.Drawing.Point(92, 10);
            this.rbPos.Name = "rbPos";
            this.rbPos.Size = new System.Drawing.Size(80, 20);
            this.rbPos.TabIndex = 0;
            this.rbPos.TabStop = true;
            this.rbPos.Text = "Posición";
            this.rbPos.UseVisualStyleBackColor = true;
            this.rbPos.CheckedChanged += new System.EventHandler(this.rbPos_CheckedChanged);
            // 
            // pnlMetrics
            // 
            this.pnlMetrics.Location = new System.Drawing.Point(318, 538);
            this.pnlMetrics.Name = "pnlMetrics";
            this.pnlMetrics.Size = new System.Drawing.Size(655, 93);
            this.pnlMetrics.TabIndex = 2;
            this.pnlMetrics.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMetrics_Paint);
            // 
            // timerUI
            // 
            this.timerUI.Interval = 1;
            this.timerUI.Tick += new System.EventHandler(this.timerUI_Tick);
            // 
            // serialPort1
            // 
            this.serialPort1.BaudRate = 11520;
            // 
            // rtxLog
            // 
            this.rtxLog.Location = new System.Drawing.Point(1161, 52);
            this.rtxLog.Name = "rtxLog";
            this.rtxLog.ReadOnly = true;
            this.rtxLog.Size = new System.Drawing.Size(250, 172);
            this.rtxLog.TabIndex = 0;
            this.rtxLog.Text = "";
            // 
            // lblTitLog
            // 
            this.lblTitLog.AutoSize = true;
            this.lblTitLog.ForeColor = System.Drawing.Color.Snow;
            this.lblTitLog.Location = new System.Drawing.Point(1198, 22);
            this.lblTitLog.Name = "lblTitLog";
            this.lblTitLog.Size = new System.Drawing.Size(179, 16);
            this.lblTitLog.TabIndex = 3;
            this.lblTitLog.Text = "MONITOR SERIAL INPUT";
            // 
            // btnClearLog
            // 
            this.btnClearLog.Location = new System.Drawing.Point(1244, 250);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(75, 23);
            this.btnClearLog.TabIndex = 4;
            this.btnClearLog.Text = "LIMPIAR";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click_1);
            // 
            // btLimpiarOUT
            // 
            this.btLimpiarOUT.Location = new System.Drawing.Point(1244, 546);
            this.btLimpiarOUT.Name = "btLimpiarOUT";
            this.btLimpiarOUT.Size = new System.Drawing.Size(75, 23);
            this.btLimpiarOUT.TabIndex = 7;
            this.btLimpiarOUT.Text = "LIMPIAR";
            this.btLimpiarOUT.UseVisualStyleBackColor = true;
            // 
            // lblmonitorout
            // 
            this.lblmonitorout.AutoSize = true;
            this.lblmonitorout.ForeColor = System.Drawing.Color.Snow;
            this.lblmonitorout.Location = new System.Drawing.Point(1198, 318);
            this.lblmonitorout.Name = "lblmonitorout";
            this.lblmonitorout.Size = new System.Drawing.Size(195, 16);
            this.lblmonitorout.TabIndex = 6;
            this.lblmonitorout.Text = "MONITOR SERIAL OUTPUT";
            // 
            // txbSerialOUT
            // 
            this.txbSerialOUT.Location = new System.Drawing.Point(1161, 348);
            this.txbSerialOUT.Name = "txbSerialOUT";
            this.txbSerialOUT.ReadOnly = true;
            this.txbSerialOUT.Size = new System.Drawing.Size(250, 172);
            this.txbSerialOUT.TabIndex = 5;
            this.txbSerialOUT.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.ClientSize = new System.Drawing.Size(1484, 643);
            this.Controls.Add(this.btLimpiarOUT);
            this.Controls.Add(this.lblmonitorout);
            this.Controls.Add(this.txbSerialOUT);
            this.Controls.Add(this.btImprimir);
            this.Controls.Add(this.btnClearLog);
            this.Controls.Add(this.lblTitLog);
            this.Controls.Add(this.rtxLog);
            this.Controls.Add(this.pnlMetrics);
            this.Controls.Add(this.pnlGraph);
            this.Controls.Add(this.pnlLeft);
            this.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1200, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PID Controller — PIC18F4550";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupdVardeTiempo)).EndInit();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKp)).EndInit();
            this.pnlGraph.ResumeLayout(false);
            this.pnlGraph.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblTitConexion;
        private System.Windows.Forms.Label lblPuerto;
        private System.Windows.Forms.Label lblTitPID;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.ComboBox cbxBaud;
        private System.Windows.Forms.Label lblBaud;
        private System.Windows.Forms.ComboBox cbxPort;
        private System.Windows.Forms.NumericUpDown numKd;
        private System.Windows.Forms.Label lblKd;
        private System.Windows.Forms.NumericUpDown numKi;
        private System.Windows.Forms.Label lblKi;
        private System.Windows.Forms.NumericUpDown numKp;
        private System.Windows.Forms.Label lblKp;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.NumericUpDown numSP;
        private System.Windows.Forms.Label lblTitSP;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel pnlGraph;
        private System.Windows.Forms.Panel pnlMetrics;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;
        public System.Windows.Forms.Timer timerUI;
        public System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.RichTextBox rtxLog;
        private System.Windows.Forms.Label lblTitLog;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.RadioButton rbAcel;
        private System.Windows.Forms.RadioButton rbVel;
        private System.Windows.Forms.RadioButton rbPasos;
        private System.Windows.Forms.RadioButton rbPos;
        private System.Windows.Forms.Button btImprimir;
        private System.Windows.Forms.NumericUpDown nupdVardeTiempo;
        private System.Windows.Forms.Button btLimpiarOUT;
        private System.Windows.Forms.Label lblmonitorout;
        private System.Windows.Forms.RichTextBox txbSerialOUT;
    }
}

