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
            this.pnlLeft = new System.Windows.Forms.Panel();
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
            this.pnlMetrics = new System.Windows.Forms.Panel();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.timerUI = new System.Windows.Forms.Timer(this.components);
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKp)).BeginInit();
            this.pnlStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.Gainsboro;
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
            this.pnlLeft.Location = new System.Drawing.Point(34, 12);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(230, 620);
            this.pnlLeft.TabIndex = 0;
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(140, 563);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 15;
            this.btnReset.Text = "RESET";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(22, 563);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(87, 23);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "▶  INICIAR";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // numSP
            // 
            this.numSP.DecimalPlaces = 2;
            this.numSP.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numSP.Location = new System.Drawing.Point(22, 509);
            this.numSP.Name = "numSP";
            this.numSP.Size = new System.Drawing.Size(120, 23);
            this.numSP.TabIndex = 14;
            this.numSP.ValueChanged += new System.EventHandler(this.numSP_ValueChanged);
            // 
            // lblTitSP
            // 
            this.lblTitSP.AutoSize = true;
            this.lblTitSP.Location = new System.Drawing.Point(19, 490);
            this.lblTitSP.Name = "lblTitSP";
            this.lblTitSP.Size = new System.Drawing.Size(79, 16);
            this.lblTitSP.TabIndex = 13;
            this.lblTitSP.Text = "SETPOINT";
            // 
            // numKd
            // 
            this.numKd.DecimalPlaces = 2;
            this.numKd.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numKd.Location = new System.Drawing.Point(22, 425);
            this.numKd.Name = "numKd";
            this.numKd.Size = new System.Drawing.Size(120, 23);
            this.numKd.TabIndex = 12;
            this.numKd.ValueChanged += new System.EventHandler(this.numKd_ValueChanged);
            // 
            // lblKd
            // 
            this.lblKd.AutoSize = true;
            this.lblKd.Location = new System.Drawing.Point(19, 406);
            this.lblKd.Name = "lblKd";
            this.lblKd.Size = new System.Drawing.Size(113, 16);
            this.lblKd.TabIndex = 11;
            this.lblKd.Text = "Kd  (Derivativo)";
            // 
            // numKi
            // 
            this.numKi.DecimalPlaces = 2;
            this.numKi.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numKi.Location = new System.Drawing.Point(22, 363);
            this.numKi.Name = "numKi";
            this.numKi.Size = new System.Drawing.Size(120, 23);
            this.numKi.TabIndex = 10;
            this.numKi.ValueChanged += new System.EventHandler(this.numKi_ValueChanged);
            // 
            // lblKi
            // 
            this.lblKi.AutoSize = true;
            this.lblKi.Location = new System.Drawing.Point(19, 344);
            this.lblKi.Name = "lblKi";
            this.lblKi.Size = new System.Drawing.Size(90, 16);
            this.lblKi.TabIndex = 9;
            this.lblKi.Text = "Ki  (Integral)";
            // 
            // numKp
            // 
            this.numKp.DecimalPlaces = 2;
            this.numKp.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numKp.Location = new System.Drawing.Point(22, 304);
            this.numKp.Name = "numKp";
            this.numKp.Size = new System.Drawing.Size(120, 23);
            this.numKp.TabIndex = 8;
            this.numKp.ValueChanged += new System.EventHandler(this.numKp_ValueChanged);
            // 
            // lblKp
            // 
            this.lblKp.AutoSize = true;
            this.lblKp.Location = new System.Drawing.Point(19, 285);
            this.lblKp.Name = "lblKp";
            this.lblKp.Size = new System.Drawing.Size(129, 16);
            this.lblKp.TabIndex = 7;
            this.lblKp.Text = "Kp  (Proporcional)";
            // 
            // lblTitPID
            // 
            this.lblTitPID.AutoSize = true;
            this.lblTitPID.Location = new System.Drawing.Point(16, 244);
            this.lblTitPID.Name = "lblTitPID";
            this.lblTitPID.Size = new System.Drawing.Size(137, 16);
            this.lblTitPID.TabIndex = 6;
            this.lblTitPID.Text = "PARÁMETROS PID";
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(140, 189);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(75, 23);
            this.btnConnect.TabIndex = 5;
            this.btnConnect.Text = "CONECTAR";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // cbxBaud
            // 
            this.cbxBaud.FormattingEnabled = true;
            this.cbxBaud.Location = new System.Drawing.Point(13, 189);
            this.cbxBaud.Name = "cbxBaud";
            this.cbxBaud.Size = new System.Drawing.Size(121, 24);
            this.cbxBaud.TabIndex = 4;
            this.cbxBaud.SelectedIndexChanged += new System.EventHandler(this.cbxBaud_SelectedIndexChanged);
            // 
            // lblBaud
            // 
            this.lblBaud.AutoSize = true;
            this.lblBaud.Location = new System.Drawing.Point(13, 169);
            this.lblBaud.Name = "lblBaud";
            this.lblBaud.Size = new System.Drawing.Size(78, 16);
            this.lblBaud.TabIndex = 3;
            this.lblBaud.Text = "Baud Rate";
            // 
            // cbxPort
            // 
            this.cbxPort.FormattingEnabled = true;
            this.cbxPort.Location = new System.Drawing.Point(16, 124);
            this.cbxPort.Name = "cbxPort";
            this.cbxPort.Size = new System.Drawing.Size(121, 24);
            this.cbxPort.TabIndex = 2;
            this.cbxPort.SelectedIndexChanged += new System.EventHandler(this.cbxPort_SelectedIndexChanged);
            // 
            // lblPuerto
            // 
            this.lblPuerto.AutoSize = true;
            this.lblPuerto.Location = new System.Drawing.Point(13, 104);
            this.lblPuerto.Name = "lblPuerto";
            this.lblPuerto.Size = new System.Drawing.Size(92, 16);
            this.lblPuerto.TabIndex = 1;
            this.lblPuerto.Text = "Puerto COM";
            this.lblPuerto.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblTitConexion
            // 
            this.lblTitConexion.AutoSize = true;
            this.lblTitConexion.Location = new System.Drawing.Point(13, 88);
            this.lblTitConexion.Name = "lblTitConexion";
            this.lblTitConexion.Size = new System.Drawing.Size(140, 16);
            this.lblTitConexion.TabIndex = 0;
            this.lblTitConexion.Text = "CONEXIÓN SERIAL";
            // 
            // pnlGraph
            // 
            this.pnlGraph.Location = new System.Drawing.Point(318, 12);
            this.pnlGraph.Name = "pnlGraph";
            this.pnlGraph.Size = new System.Drawing.Size(839, 360);
            this.pnlGraph.TabIndex = 1;
            this.pnlGraph.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGraph_Paint);
            // 
            // pnlMetrics
            // 
            this.pnlMetrics.Location = new System.Drawing.Point(318, 401);
            this.pnlMetrics.Name = "pnlMetrics";
            this.pnlMetrics.Size = new System.Drawing.Size(429, 197);
            this.pnlMetrics.TabIndex = 2;
            this.pnlMetrics.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMetrics_Paint);
            // 
            // pnlStatus
            // 
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Location = new System.Drawing.Point(769, 401);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(388, 197);
            this.pnlStatus.TabIndex = 3;
            this.pnlStatus.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlStatus_Paint);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(18, 17);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(232, 16);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Listo. Selecciona un puerto COM.";
            // 
            // timerUI
            // 
            this.timerUI.Tick += new System.EventHandler(this.timerUI_Tick);
            // 
            // serialPort1
            // 
            this.serialPort1.BaudRate = 11520;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1626, 814);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlMetrics);
            this.Controls.Add(this.pnlGraph);
            this.Controls.Add(this.pnlLeft);
            this.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1342, 729);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PID Controller — PIC18F4550";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKp)).EndInit();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.ResumeLayout(false);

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
        private System.Windows.Forms.Timer timerUI;
        private System.IO.Ports.SerialPort serialPort1;
    }
}

