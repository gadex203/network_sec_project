namespace CAServer
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox_caInfo = new System.Windows.Forms.GroupBox();
            this.label_caStatus = new System.Windows.Forms.Label();
            this.textBox_caPublicKey = new System.Windows.Forms.TextBox();
            this.label_publicKey = new System.Windows.Forms.Label();
            this.button_generateKeys = new System.Windows.Forms.Button();
            this.groupBox_server = new System.Windows.Forms.GroupBox();
            this.button_stopServer = new System.Windows.Forms.Button();
            this.button_startServer = new System.Windows.Forms.Button();
            this.textBox_port = new System.Windows.Forms.TextBox();
            this.label_port = new System.Windows.Forms.Label();
            this.groupBox_logs = new System.Windows.Forms.GroupBox();
            this.richTextBox_logs = new System.Windows.Forms.RichTextBox();
            this.groupBox_certificates = new System.Windows.Forms.GroupBox();
            this.listBox_issuedCerts = new System.Windows.Forms.ListBox();
            this.label_certCount = new System.Windows.Forms.Label();
            this.groupBox_caInfo.SuspendLayout();
            this.groupBox_server.SuspendLayout();
            this.groupBox_logs.SuspendLayout();
            this.groupBox_certificates.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox_caInfo
            // 
            this.groupBox_caInfo.Controls.Add(this.label_caStatus);
            this.groupBox_caInfo.Controls.Add(this.textBox_caPublicKey);
            this.groupBox_caInfo.Controls.Add(this.label_publicKey);
            this.groupBox_caInfo.Controls.Add(this.button_generateKeys);
            this.groupBox_caInfo.Location = new System.Drawing.Point(12, 12);
            this.groupBox_caInfo.Name = "groupBox_caInfo";
            this.groupBox_caInfo.Size = new System.Drawing.Size(560, 150);
            this.groupBox_caInfo.TabIndex = 0;
            this.groupBox_caInfo.TabStop = false;
            this.groupBox_caInfo.Text = "CA Bilgileri";
            // 
            // label_caStatus
            // 
            this.label_caStatus.AutoSize = true;
            this.label_caStatus.ForeColor = System.Drawing.Color.Red;
            this.label_caStatus.Location = new System.Drawing.Point(180, 30);
            this.label_caStatus.Name = "label_caStatus";
            this.label_caStatus.Size = new System.Drawing.Size(150, 20);
            this.label_caStatus.TabIndex = 3;
            this.label_caStatus.Text = "Anahtar üretilmedi";
            // 
            // textBox_caPublicKey
            // 
            this.textBox_caPublicKey.Location = new System.Drawing.Point(120, 60);
            this.textBox_caPublicKey.Multiline = true;
            this.textBox_caPublicKey.Name = "textBox_caPublicKey";
            this.textBox_caPublicKey.ReadOnly = true;
            this.textBox_caPublicKey.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox_caPublicKey.Size = new System.Drawing.Size(420, 75);
            this.textBox_caPublicKey.TabIndex = 2;
            // 
            // label_publicKey
            // 
            this.label_publicKey.AutoSize = true;
            this.label_publicKey.Location = new System.Drawing.Point(20, 60);
            this.label_publicKey.Name = "label_publicKey";
            this.label_publicKey.Size = new System.Drawing.Size(90, 20);
            this.label_publicKey.TabIndex = 1;
            this.label_publicKey.Text = "Public Key:";
            // 
            // button_generateKeys
            // 
            this.button_generateKeys.Location = new System.Drawing.Point(20, 25);
            this.button_generateKeys.Name = "button_generateKeys";
            this.button_generateKeys.Size = new System.Drawing.Size(150, 30);
            this.button_generateKeys.TabIndex = 0;
            this.button_generateKeys.Text = "Anahtar Üret";
            this.button_generateKeys.UseVisualStyleBackColor = true;
            this.button_generateKeys.Click += new System.EventHandler(this.button_generateKeys_Click);
            // 
            // groupBox_server
            // 
            this.groupBox_server.Controls.Add(this.button_stopServer);
            this.groupBox_server.Controls.Add(this.button_startServer);
            this.groupBox_server.Controls.Add(this.textBox_port);
            this.groupBox_server.Controls.Add(this.label_port);
            this.groupBox_server.Location = new System.Drawing.Point(590, 12);
            this.groupBox_server.Name = "groupBox_server";
            this.groupBox_server.Size = new System.Drawing.Size(280, 150);
            this.groupBox_server.TabIndex = 1;
            this.groupBox_server.TabStop = false;
            this.groupBox_server.Text = "Sunucu Ayarları";
            // 
            // button_stopServer
            // 
            this.button_stopServer.Enabled = false;
            this.button_stopServer.Location = new System.Drawing.Point(145, 100);
            this.button_stopServer.Name = "button_stopServer";
            this.button_stopServer.Size = new System.Drawing.Size(120, 35);
            this.button_stopServer.TabIndex = 3;
            this.button_stopServer.Text = "Durdur";
            this.button_stopServer.UseVisualStyleBackColor = true;
            this.button_stopServer.Click += new System.EventHandler(this.button_stopServer_Click);
            // 
            // button_startServer
            // 
            this.button_startServer.Enabled = false;
            this.button_startServer.Location = new System.Drawing.Point(15, 100);
            this.button_startServer.Name = "button_startServer";
            this.button_startServer.Size = new System.Drawing.Size(120, 35);
            this.button_startServer.TabIndex = 2;
            this.button_startServer.Text = "Başlat";
            this.button_startServer.UseVisualStyleBackColor = true;
            this.button_startServer.Click += new System.EventHandler(this.button_startServer_Click);
            // 
            // textBox_port
            // 
            this.textBox_port.Location = new System.Drawing.Point(70, 40);
            this.textBox_port.Name = "textBox_port";
            this.textBox_port.Size = new System.Drawing.Size(100, 26);
            this.textBox_port.TabIndex = 1;
            this.textBox_port.Text = "9000";
            // 
            // label_port
            // 
            this.label_port.AutoSize = true;
            this.label_port.Location = new System.Drawing.Point(15, 43);
            this.label_port.Name = "label_port";
            this.label_port.Size = new System.Drawing.Size(42, 20);
            this.label_port.TabIndex = 0;
            this.label_port.Text = "Port:";
            // 
            // groupBox_logs
            // 
            this.groupBox_logs.Controls.Add(this.richTextBox_logs);
            this.groupBox_logs.Location = new System.Drawing.Point(12, 170);
            this.groupBox_logs.Name = "groupBox_logs";
            this.groupBox_logs.Size = new System.Drawing.Size(560, 380);
            this.groupBox_logs.TabIndex = 2;
            this.groupBox_logs.TabStop = false;
            this.groupBox_logs.Text = "Olay Günlüğü";
            // 
            // richTextBox_logs
            // 
            this.richTextBox_logs.BackColor = System.Drawing.Color.White;
            this.richTextBox_logs.ForeColor = System.Drawing.Color.Black;
            this.richTextBox_logs.Location = new System.Drawing.Point(10, 25);
            this.richTextBox_logs.Name = "richTextBox_logs";
            this.richTextBox_logs.ReadOnly = true;
            this.richTextBox_logs.Size = new System.Drawing.Size(540, 345);
            this.richTextBox_logs.TabIndex = 0;
            this.richTextBox_logs.Text = "";
            // 
            // groupBox_certificates
            // 
            this.groupBox_certificates.Controls.Add(this.listBox_issuedCerts);
            this.groupBox_certificates.Controls.Add(this.label_certCount);
            this.groupBox_certificates.Location = new System.Drawing.Point(590, 170);
            this.groupBox_certificates.Name = "groupBox_certificates";
            this.groupBox_certificates.Size = new System.Drawing.Size(280, 380);
            this.groupBox_certificates.TabIndex = 3;
            this.groupBox_certificates.TabStop = false;
            this.groupBox_certificates.Text = "Verilen Sertifikalar";
            // 
            // listBox_issuedCerts
            // 
            this.listBox_issuedCerts.FormattingEnabled = true;
            this.listBox_issuedCerts.ItemHeight = 20;
            this.listBox_issuedCerts.Location = new System.Drawing.Point(10, 55);
            this.listBox_issuedCerts.Name = "listBox_issuedCerts";
            this.listBox_issuedCerts.Size = new System.Drawing.Size(260, 304);
            this.listBox_issuedCerts.TabIndex = 1;
            // 
            // label_certCount
            // 
            this.label_certCount.AutoSize = true;
            this.label_certCount.Location = new System.Drawing.Point(10, 28);
            this.label_certCount.Name = "label_certCount";
            this.label_certCount.Size = new System.Drawing.Size(140, 20);
            this.label_certCount.TabIndex = 0;
            this.label_certCount.Text = "Toplam: 0 sertifika";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.groupBox_certificates);
            this.Controls.Add(this.groupBox_logs);
            this.Controls.Add(this.groupBox_server);
            this.Controls.Add(this.groupBox_caInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Certificate Authority (CA) Server";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.groupBox_caInfo.ResumeLayout(false);
            this.groupBox_caInfo.PerformLayout();
            this.groupBox_server.ResumeLayout(false);
            this.groupBox_server.PerformLayout();
            this.groupBox_logs.ResumeLayout(false);
            this.groupBox_certificates.ResumeLayout(false);
            this.groupBox_certificates.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox_caInfo;
        private System.Windows.Forms.Label label_caStatus;
        private System.Windows.Forms.TextBox textBox_caPublicKey;
        private System.Windows.Forms.Label label_publicKey;
        private System.Windows.Forms.Button button_generateKeys;
        private System.Windows.Forms.GroupBox groupBox_server;
        private System.Windows.Forms.Button button_stopServer;
        private System.Windows.Forms.Button button_startServer;
        private System.Windows.Forms.TextBox textBox_port;
        private System.Windows.Forms.Label label_port;
        private System.Windows.Forms.GroupBox groupBox_logs;
        private System.Windows.Forms.RichTextBox richTextBox_logs;
        private System.Windows.Forms.GroupBox groupBox_certificates;
        private System.Windows.Forms.ListBox listBox_issuedCerts;
        private System.Windows.Forms.Label label_certCount;
    }
}
