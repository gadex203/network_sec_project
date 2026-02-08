namespace Client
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
            this.tabControl_main = new System.Windows.Forms.TabControl();
            this.tabPage_setup = new System.Windows.Forms.TabPage();
            this.tabPage_chat = new System.Windows.Forms.TabPage();
            
            // === SETUP TAB ===
            this.groupBox_identity = new System.Windows.Forms.GroupBox();
            this.textBox_clientId = new System.Windows.Forms.TextBox();
            this.label_clientId = new System.Windows.Forms.Label();
            this.button_generateKeys = new System.Windows.Forms.Button();
            this.label_keyStatus = new System.Windows.Forms.Label();
            
            this.groupBox_ca = new System.Windows.Forms.GroupBox();
            this.textBox_caIp = new System.Windows.Forms.TextBox();
            this.label_caIp = new System.Windows.Forms.Label();
            this.textBox_caPort = new System.Windows.Forms.TextBox();
            this.label_caPort = new System.Windows.Forms.Label();
            this.button_getCertificate = new System.Windows.Forms.Button();
            this.label_certStatus = new System.Windows.Forms.Label();
            
            this.groupBox_role = new System.Windows.Forms.GroupBox();
            this.radioButton_clientA = new System.Windows.Forms.RadioButton();
            this.radioButton_clientB = new System.Windows.Forms.RadioButton();
            this.label_roleInfo = new System.Windows.Forms.Label();
            
            this.groupBox_peer = new System.Windows.Forms.GroupBox();
            this.textBox_peerIp = new System.Windows.Forms.TextBox();
            this.label_peerIp = new System.Windows.Forms.Label();
            this.textBox_peerPort = new System.Windows.Forms.TextBox();
            this.label_peerPort = new System.Windows.Forms.Label();
            this.button_connect = new System.Windows.Forms.Button();
            this.button_listen = new System.Windows.Forms.Button();
            this.label_connectionStatus = new System.Windows.Forms.Label();
            
            this.groupBox_setupLogs = new System.Windows.Forms.GroupBox();
            this.richTextBox_setupLogs = new System.Windows.Forms.RichTextBox();
            
            // === CHAT TAB ===
            this.groupBox_chatArea = new System.Windows.Forms.GroupBox();
            this.richTextBox_chat = new System.Windows.Forms.RichTextBox();
            this.textBox_message = new System.Windows.Forms.TextBox();
            this.button_send = new System.Windows.Forms.Button();
            
            this.groupBox_securityInfo = new System.Windows.Forms.GroupBox();
            this.label_peerCert = new System.Windows.Forms.Label();
            this.label_sessionKey = new System.Windows.Forms.Label();
            this.label_encryptionStatus = new System.Windows.Forms.Label();
            
            // TabControl
            this.tabControl_main.SuspendLayout();
            this.tabPage_setup.SuspendLayout();
            this.tabPage_chat.SuspendLayout();
            this.groupBox_identity.SuspendLayout();
            this.groupBox_ca.SuspendLayout();
            this.groupBox_role.SuspendLayout();
            this.groupBox_peer.SuspendLayout();
            this.groupBox_setupLogs.SuspendLayout();
            this.groupBox_chatArea.SuspendLayout();
            this.groupBox_securityInfo.SuspendLayout();
            this.SuspendLayout();
            
            // tabControl_main
            this.tabControl_main.Controls.Add(this.tabPage_setup);
            this.tabControl_main.Controls.Add(this.tabPage_chat);
            this.tabControl_main.Location = new System.Drawing.Point(12, 12);
            this.tabControl_main.Name = "tabControl_main";
            this.tabControl_main.SelectedIndex = 0;
            this.tabControl_main.Size = new System.Drawing.Size(960, 640);
            this.tabControl_main.TabIndex = 0;
            
            // tabPage_setup
            this.tabPage_setup.Controls.Add(this.groupBox_identity);
            this.tabPage_setup.Controls.Add(this.groupBox_ca);
            this.tabPage_setup.Controls.Add(this.groupBox_role);
            this.tabPage_setup.Controls.Add(this.groupBox_peer);
            this.tabPage_setup.Controls.Add(this.groupBox_setupLogs);
            this.tabPage_setup.Location = new System.Drawing.Point(4, 29);
            this.tabPage_setup.Name = "tabPage_setup";
            this.tabPage_setup.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_setup.Size = new System.Drawing.Size(952, 607);
            this.tabPage_setup.TabIndex = 0;
            this.tabPage_setup.Text = "Kurulum";
            this.tabPage_setup.UseVisualStyleBackColor = true;
            
            // tabPage_chat
            this.tabPage_chat.Controls.Add(this.groupBox_chatArea);
            this.tabPage_chat.Controls.Add(this.groupBox_securityInfo);
            this.tabPage_chat.Location = new System.Drawing.Point(4, 29);
            this.tabPage_chat.Name = "tabPage_chat";
            this.tabPage_chat.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_chat.Size = new System.Drawing.Size(952, 607);
            this.tabPage_chat.TabIndex = 1;
            this.tabPage_chat.Text = "Chat";
            this.tabPage_chat.UseVisualStyleBackColor = true;
            
            // === IDENTITY GROUP ===
            this.groupBox_identity.Controls.Add(this.textBox_clientId);
            this.groupBox_identity.Controls.Add(this.label_clientId);
            this.groupBox_identity.Controls.Add(this.button_generateKeys);
            this.groupBox_identity.Controls.Add(this.label_keyStatus);
            this.groupBox_identity.Location = new System.Drawing.Point(10, 10);
            this.groupBox_identity.Name = "groupBox_identity";
            this.groupBox_identity.Size = new System.Drawing.Size(300, 130);
            this.groupBox_identity.TabIndex = 0;
            this.groupBox_identity.TabStop = false;
            this.groupBox_identity.Text = "1. Kimlik ve Anahtar";
            
            this.label_clientId.AutoSize = true;
            this.label_clientId.Location = new System.Drawing.Point(15, 35);
            this.label_clientId.Name = "label_clientId";
            this.label_clientId.Size = new System.Drawing.Size(70, 20);
            this.label_clientId.TabIndex = 0;
            this.label_clientId.Text = "Client ID:";
            
            this.textBox_clientId.Location = new System.Drawing.Point(95, 32);
            this.textBox_clientId.Name = "textBox_clientId";
            this.textBox_clientId.Size = new System.Drawing.Size(180, 26);
            this.textBox_clientId.TabIndex = 1;
            this.textBox_clientId.Text = "Client_A";
            
            this.button_generateKeys.Location = new System.Drawing.Point(15, 70);
            this.button_generateKeys.Name = "button_generateKeys";
            this.button_generateKeys.Size = new System.Drawing.Size(130, 35);
            this.button_generateKeys.TabIndex = 2;
            this.button_generateKeys.Text = "Anahtar Üret";
            this.button_generateKeys.UseVisualStyleBackColor = true;
            this.button_generateKeys.Click += new System.EventHandler(this.button_generateKeys_Click);
            
            this.label_keyStatus.AutoSize = true;
            this.label_keyStatus.ForeColor = System.Drawing.Color.Red;
            this.label_keyStatus.Location = new System.Drawing.Point(155, 78);
            this.label_keyStatus.Name = "label_keyStatus";
            this.label_keyStatus.Size = new System.Drawing.Size(100, 20);
            this.label_keyStatus.TabIndex = 3;
            this.label_keyStatus.Text = "Üretilmedi";
            
            // === CA GROUP ===
            this.groupBox_ca.Controls.Add(this.textBox_caIp);
            this.groupBox_ca.Controls.Add(this.label_caIp);
            this.groupBox_ca.Controls.Add(this.textBox_caPort);
            this.groupBox_ca.Controls.Add(this.label_caPort);
            this.groupBox_ca.Controls.Add(this.button_getCertificate);
            this.groupBox_ca.Controls.Add(this.label_certStatus);
            this.groupBox_ca.Location = new System.Drawing.Point(320, 10);
            this.groupBox_ca.Name = "groupBox_ca";
            this.groupBox_ca.Size = new System.Drawing.Size(300, 130);
            this.groupBox_ca.TabIndex = 1;
            this.groupBox_ca.TabStop = false;
            this.groupBox_ca.Text = "2. CA'dan Sertifika Al";
            
            this.label_caIp.AutoSize = true;
            this.label_caIp.Location = new System.Drawing.Point(15, 35);
            this.label_caIp.Name = "label_caIp";
            this.label_caIp.Size = new System.Drawing.Size(50, 20);
            this.label_caIp.TabIndex = 0;
            this.label_caIp.Text = "CA IP:";
            
            this.textBox_caIp.Location = new System.Drawing.Point(75, 32);
            this.textBox_caIp.Name = "textBox_caIp";
            this.textBox_caIp.Size = new System.Drawing.Size(120, 26);
            this.textBox_caIp.TabIndex = 1;
            this.textBox_caIp.Text = "127.0.0.1";
            
            this.label_caPort.AutoSize = true;
            this.label_caPort.Location = new System.Drawing.Point(200, 35);
            this.label_caPort.Name = "label_caPort";
            this.label_caPort.Size = new System.Drawing.Size(38, 20);
            this.label_caPort.TabIndex = 2;
            this.label_caPort.Text = "Port:";
            
            this.textBox_caPort.Location = new System.Drawing.Point(240, 32);
            this.textBox_caPort.Name = "textBox_caPort";
            this.textBox_caPort.Size = new System.Drawing.Size(50, 26);
            this.textBox_caPort.TabIndex = 3;
            this.textBox_caPort.Text = "9000";
            
            this.button_getCertificate.Enabled = false;
            this.button_getCertificate.Location = new System.Drawing.Point(15, 70);
            this.button_getCertificate.Name = "button_getCertificate";
            this.button_getCertificate.Size = new System.Drawing.Size(130, 35);
            this.button_getCertificate.TabIndex = 4;
            this.button_getCertificate.Text = "Sertifika Al";
            this.button_getCertificate.UseVisualStyleBackColor = true;
            this.button_getCertificate.Click += new System.EventHandler(this.button_getCertificate_Click);
            
            this.label_certStatus.AutoSize = true;
            this.label_certStatus.ForeColor = System.Drawing.Color.Red;
            this.label_certStatus.Location = new System.Drawing.Point(155, 78);
            this.label_certStatus.Name = "label_certStatus";
            this.label_certStatus.Size = new System.Drawing.Size(70, 20);
            this.label_certStatus.TabIndex = 5;
            this.label_certStatus.Text = "Alınmadı";
            
            // === ROLE GROUP ===
            this.groupBox_role.Controls.Add(this.radioButton_clientA);
            this.groupBox_role.Controls.Add(this.radioButton_clientB);
            this.groupBox_role.Controls.Add(this.label_roleInfo);
            this.groupBox_role.Location = new System.Drawing.Point(630, 10);
            this.groupBox_role.Name = "groupBox_role";
            this.groupBox_role.Size = new System.Drawing.Size(310, 130);
            this.groupBox_role.TabIndex = 2;
            this.groupBox_role.TabStop = false;
            this.groupBox_role.Text = "3. Rol Seçimi";
            
            this.radioButton_clientA.AutoSize = true;
            this.radioButton_clientA.Checked = true;
            this.radioButton_clientA.Location = new System.Drawing.Point(15, 35);
            this.radioButton_clientA.Name = "radioButton_clientA";
            this.radioButton_clientA.Size = new System.Drawing.Size(180, 24);
            this.radioButton_clientA.TabIndex = 0;
            this.radioButton_clientA.TabStop = true;
            this.radioButton_clientA.Text = "Client A (Bağlantı Başlatan)";
            this.radioButton_clientA.UseVisualStyleBackColor = true;
            this.radioButton_clientA.CheckedChanged += new System.EventHandler(this.radioButton_role_CheckedChanged);
            
            this.radioButton_clientB.AutoSize = true;
            this.radioButton_clientB.Location = new System.Drawing.Point(15, 65);
            this.radioButton_clientB.Name = "radioButton_clientB";
            this.radioButton_clientB.Size = new System.Drawing.Size(180, 24);
            this.radioButton_clientB.TabIndex = 1;
            this.radioButton_clientB.Text = "Client B (Bağlantı Bekleyen)";
            this.radioButton_clientB.UseVisualStyleBackColor = true;
            this.radioButton_clientB.CheckedChanged += new System.EventHandler(this.radioButton_role_CheckedChanged);
            
            this.label_roleInfo.AutoSize = true;
            this.label_roleInfo.ForeColor = System.Drawing.Color.Blue;
            this.label_roleInfo.Location = new System.Drawing.Point(15, 100);
            this.label_roleInfo.Name = "label_roleInfo";
            this.label_roleInfo.Size = new System.Drawing.Size(280, 20);
            this.label_roleInfo.TabIndex = 2;
            this.label_roleInfo.Text = "A: Karşı tarafa bağlanır | B: Dinler";
            
            // === PEER GROUP ===
            this.groupBox_peer.Controls.Add(this.textBox_peerIp);
            this.groupBox_peer.Controls.Add(this.label_peerIp);
            this.groupBox_peer.Controls.Add(this.textBox_peerPort);
            this.groupBox_peer.Controls.Add(this.label_peerPort);
            this.groupBox_peer.Controls.Add(this.button_connect);
            this.groupBox_peer.Controls.Add(this.button_listen);
            this.groupBox_peer.Controls.Add(this.label_connectionStatus);
            this.groupBox_peer.Location = new System.Drawing.Point(10, 150);
            this.groupBox_peer.Name = "groupBox_peer";
            this.groupBox_peer.Size = new System.Drawing.Size(610, 100);
            this.groupBox_peer.TabIndex = 3;
            this.groupBox_peer.TabStop = false;
            this.groupBox_peer.Text = "4. Peer Bağlantısı";
            
            this.label_peerIp.AutoSize = true;
            this.label_peerIp.Location = new System.Drawing.Point(15, 35);
            this.label_peerIp.Name = "label_peerIp";
            this.label_peerIp.Size = new System.Drawing.Size(60, 20);
            this.label_peerIp.TabIndex = 0;
            this.label_peerIp.Text = "Peer IP:";
            
            this.textBox_peerIp.Location = new System.Drawing.Point(85, 32);
            this.textBox_peerIp.Name = "textBox_peerIp";
            this.textBox_peerIp.Size = new System.Drawing.Size(130, 26);
            this.textBox_peerIp.TabIndex = 1;
            this.textBox_peerIp.Text = "127.0.0.1";
            
            this.label_peerPort.AutoSize = true;
            this.label_peerPort.Location = new System.Drawing.Point(225, 35);
            this.label_peerPort.Name = "label_peerPort";
            this.label_peerPort.Size = new System.Drawing.Size(38, 20);
            this.label_peerPort.TabIndex = 2;
            this.label_peerPort.Text = "Port:";
            
            this.textBox_peerPort.Location = new System.Drawing.Point(270, 32);
            this.textBox_peerPort.Name = "textBox_peerPort";
            this.textBox_peerPort.Size = new System.Drawing.Size(60, 26);
            this.textBox_peerPort.TabIndex = 3;
            this.textBox_peerPort.Text = "9001";
            
            this.button_connect.Enabled = false;
            this.button_connect.Location = new System.Drawing.Point(350, 28);
            this.button_connect.Name = "button_connect";
            this.button_connect.Size = new System.Drawing.Size(100, 35);
            this.button_connect.TabIndex = 4;
            this.button_connect.Text = "Bağlan";
            this.button_connect.UseVisualStyleBackColor = true;
            this.button_connect.Click += new System.EventHandler(this.button_connect_Click);
            
            this.button_listen.Enabled = false;
            this.button_listen.Location = new System.Drawing.Point(350, 28);
            this.button_listen.Name = "button_listen";
            this.button_listen.Size = new System.Drawing.Size(100, 35);
            this.button_listen.TabIndex = 5;
            this.button_listen.Text = "Dinle";
            this.button_listen.UseVisualStyleBackColor = true;
            this.button_listen.Visible = false;
            this.button_listen.Click += new System.EventHandler(this.button_listen_Click);
            
            this.label_connectionStatus.AutoSize = true;
            this.label_connectionStatus.ForeColor = System.Drawing.Color.Red;
            this.label_connectionStatus.Location = new System.Drawing.Point(460, 35);
            this.label_connectionStatus.Name = "label_connectionStatus";
            this.label_connectionStatus.Size = new System.Drawing.Size(100, 20);
            this.label_connectionStatus.TabIndex = 6;
            this.label_connectionStatus.Text = "Bağlantı yok";
            
            // === SETUP LOGS GROUP ===
            this.groupBox_setupLogs.Controls.Add(this.richTextBox_setupLogs);
            this.groupBox_setupLogs.Location = new System.Drawing.Point(10, 260);
            this.groupBox_setupLogs.Name = "groupBox_setupLogs";
            this.groupBox_setupLogs.Size = new System.Drawing.Size(930, 335);
            this.groupBox_setupLogs.TabIndex = 4;
            this.groupBox_setupLogs.TabStop = false;
            this.groupBox_setupLogs.Text = "Olay Günlüğü";
            
            this.richTextBox_setupLogs.BackColor = System.Drawing.Color.White;
            this.richTextBox_setupLogs.ForeColor = System.Drawing.Color.Black;
            this.richTextBox_setupLogs.Location = new System.Drawing.Point(10, 25);
            this.richTextBox_setupLogs.Name = "richTextBox_setupLogs";
            this.richTextBox_setupLogs.ReadOnly = true;
            this.richTextBox_setupLogs.Size = new System.Drawing.Size(910, 300);
            this.richTextBox_setupLogs.TabIndex = 0;
            this.richTextBox_setupLogs.Text = "";
            
            // === CHAT AREA GROUP ===
            this.groupBox_chatArea.Controls.Add(this.richTextBox_chat);
            this.groupBox_chatArea.Controls.Add(this.textBox_message);
            this.groupBox_chatArea.Controls.Add(this.button_send);
            this.groupBox_chatArea.Location = new System.Drawing.Point(10, 10);
            this.groupBox_chatArea.Name = "groupBox_chatArea";
            this.groupBox_chatArea.Size = new System.Drawing.Size(700, 585);
            this.groupBox_chatArea.TabIndex = 0;
            this.groupBox_chatArea.TabStop = false;
            this.groupBox_chatArea.Text = "Şifreli Mesajlaşma (AES-256)";
            
            this.richTextBox_chat.BackColor = System.Drawing.Color.White;
            this.richTextBox_chat.Location = new System.Drawing.Point(10, 25);
            this.richTextBox_chat.Name = "richTextBox_chat";
            this.richTextBox_chat.ReadOnly = true;
            this.richTextBox_chat.Size = new System.Drawing.Size(680, 490);
            this.richTextBox_chat.TabIndex = 0;
            this.richTextBox_chat.Text = "";
            
            this.textBox_message.Location = new System.Drawing.Point(10, 525);
            this.textBox_message.Name = "textBox_message";
            this.textBox_message.Size = new System.Drawing.Size(570, 26);
            this.textBox_message.TabIndex = 1;
            this.textBox_message.Enabled = false;
            this.textBox_message.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_message_KeyPress);
            
            this.button_send.Enabled = false;
            this.button_send.Location = new System.Drawing.Point(590, 520);
            this.button_send.Name = "button_send";
            this.button_send.Size = new System.Drawing.Size(100, 35);
            this.button_send.TabIndex = 2;
            this.button_send.Text = "Gönder";
            this.button_send.UseVisualStyleBackColor = true;
            this.button_send.Click += new System.EventHandler(this.button_send_Click);
            
            // === SECURITY INFO GROUP ===
            this.groupBox_securityInfo.Controls.Add(this.label_peerCert);
            this.groupBox_securityInfo.Controls.Add(this.label_sessionKey);
            this.groupBox_securityInfo.Controls.Add(this.label_encryptionStatus);
            this.groupBox_securityInfo.Location = new System.Drawing.Point(720, 10);
            this.groupBox_securityInfo.Name = "groupBox_securityInfo";
            this.groupBox_securityInfo.Size = new System.Drawing.Size(220, 585);
            this.groupBox_securityInfo.TabIndex = 1;
            this.groupBox_securityInfo.TabStop = false;
            this.groupBox_securityInfo.Text = "Güvenlik Bilgileri";
            
            this.label_peerCert.AutoSize = true;
            this.label_peerCert.Location = new System.Drawing.Point(15, 35);
            this.label_peerCert.Name = "label_peerCert";
            this.label_peerCert.Size = new System.Drawing.Size(150, 20);
            this.label_peerCert.TabIndex = 0;
            this.label_peerCert.Text = "Peer: Bağlı değil";
            
            this.label_sessionKey.AutoSize = true;
            this.label_sessionKey.Location = new System.Drawing.Point(15, 70);
            this.label_sessionKey.Name = "label_sessionKey";
            this.label_sessionKey.Size = new System.Drawing.Size(180, 20);
            this.label_sessionKey.TabIndex = 1;
            this.label_sessionKey.Text = "Session Key: Yok";
            
            this.label_encryptionStatus.AutoSize = true;
            this.label_encryptionStatus.ForeColor = System.Drawing.Color.Red;
            this.label_encryptionStatus.Location = new System.Drawing.Point(15, 105);
            this.label_encryptionStatus.Name = "label_encryptionStatus";
            this.label_encryptionStatus.Size = new System.Drawing.Size(180, 20);
            this.label_encryptionStatus.TabIndex = 2;
            this.label_encryptionStatus.Text = "Şifreleme: Pasif";
            
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.tabControl_main);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Secure Chat Client";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            
            this.tabControl_main.ResumeLayout(false);
            this.tabPage_setup.ResumeLayout(false);
            this.tabPage_chat.ResumeLayout(false);
            this.groupBox_identity.ResumeLayout(false);
            this.groupBox_identity.PerformLayout();
            this.groupBox_ca.ResumeLayout(false);
            this.groupBox_ca.PerformLayout();
            this.groupBox_role.ResumeLayout(false);
            this.groupBox_role.PerformLayout();
            this.groupBox_peer.ResumeLayout(false);
            this.groupBox_peer.PerformLayout();
            this.groupBox_setupLogs.ResumeLayout(false);
            this.groupBox_chatArea.ResumeLayout(false);
            this.groupBox_chatArea.PerformLayout();
            this.groupBox_securityInfo.ResumeLayout(false);
            this.groupBox_securityInfo.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        // Tab Control
        private System.Windows.Forms.TabControl tabControl_main;
        private System.Windows.Forms.TabPage tabPage_setup;
        private System.Windows.Forms.TabPage tabPage_chat;
        
        // Identity Group
        private System.Windows.Forms.GroupBox groupBox_identity;
        private System.Windows.Forms.TextBox textBox_clientId;
        private System.Windows.Forms.Label label_clientId;
        private System.Windows.Forms.Button button_generateKeys;
        private System.Windows.Forms.Label label_keyStatus;
        
        // CA Group
        private System.Windows.Forms.GroupBox groupBox_ca;
        private System.Windows.Forms.TextBox textBox_caIp;
        private System.Windows.Forms.Label label_caIp;
        private System.Windows.Forms.TextBox textBox_caPort;
        private System.Windows.Forms.Label label_caPort;
        private System.Windows.Forms.Button button_getCertificate;
        private System.Windows.Forms.Label label_certStatus;
        
        // Role Group
        private System.Windows.Forms.GroupBox groupBox_role;
        private System.Windows.Forms.RadioButton radioButton_clientA;
        private System.Windows.Forms.RadioButton radioButton_clientB;
        private System.Windows.Forms.Label label_roleInfo;
        
        // Peer Group
        private System.Windows.Forms.GroupBox groupBox_peer;
        private System.Windows.Forms.TextBox textBox_peerIp;
        private System.Windows.Forms.Label label_peerIp;
        private System.Windows.Forms.TextBox textBox_peerPort;
        private System.Windows.Forms.Label label_peerPort;
        private System.Windows.Forms.Button button_connect;
        private System.Windows.Forms.Button button_listen;
        private System.Windows.Forms.Label label_connectionStatus;
        
        // Setup Logs Group
        private System.Windows.Forms.GroupBox groupBox_setupLogs;
        private System.Windows.Forms.RichTextBox richTextBox_setupLogs;
        
        // Chat Area Group
        private System.Windows.Forms.GroupBox groupBox_chatArea;
        private System.Windows.Forms.RichTextBox richTextBox_chat;
        private System.Windows.Forms.TextBox textBox_message;
        private System.Windows.Forms.Button button_send;
        
        // Security Info Group
        private System.Windows.Forms.GroupBox groupBox_securityInfo;
        private System.Windows.Forms.Label label_peerCert;
        private System.Windows.Forms.Label label_sessionKey;
        private System.Windows.Forms.Label label_encryptionStatus;
    }
}
