using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Common;
using Client.Services;

namespace Client
{
   
    /// Secure Chat Client - Güvenli Haberleşme İstemcisi
    
    /// Bu uygulama şu özellikleri sağlar:
    /// 1. RSA anahtar çifti üretimi
    /// 2. CA'dan sertifika alma
    /// 3. Peer ile güvenli el sıkışma (Needham-Schroeder benzeri protokol)
    /// 4. Master Key ve Session Key türetimi
    /// 5. AES-256 ile şifreli mesajlaşma
   
    /// Roller:
    /// - Client A (Initiator): Bağlantıyı başlatır, handshake'i yönetir
    /// - Client B (Responder): Bağlantı bekler, handshake'e yanıt verir
   
    public partial class Form1 : Form
    {
        #region Private Fields (Özel Alanlar)

        // === KRİPTOGRAFİK ANAHTARLAR ===
        private string _myPrivateKey;
        private string _myPublicKey;
        private string _caPublicKey;
        private Certificate _myCertificate;

        // === SERVİSLER ===
        private HandshakeService _handshakeService;
        private MessagingService _messagingService;

        // === BAĞLANTI DEĞİŞKENLERİ ===
        private Socket _peerSocket;
        private Socket _serverSocket;
        private string _currentRole = Constants.ROLE_CLIENT_A;
        private bool _isConnectedToPeer = false;
        private bool _handshakeComplete = false;
        private bool _isTerminating = false;
        private bool _isListening = false;

        #endregion

        #region Constructor (Yapıcı Metod)

        public Form1()
        {
            Control.CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
            
            // Servisleri oluştur
            InitializeServices();
            
            LogMessage("Secure Chat Client başlatıldı.");
            LogMessage("Adım 1: Anahtar üretin");
            LogMessage("Adım 2: CA'dan sertifika alın");
            LogMessage("Adım 3: Rol seçin ve bağlanın/dinleyin");
        }

        private void InitializeServices()
        {
            // Handshake servisi
            _handshakeService = new HandshakeService();
            _handshakeService.OnLogMessage += LogMessage;
            _handshakeService.OnHandshakeComplete += OnHandshakeCompleted;
            _handshakeService.OnSessionKeyReady += OnSessionKeyReady;

            // Messaging servisi
            _messagingService = new MessagingService();
            _messagingService.OnLogMessage += LogMessage;
            _messagingService.OnMessageReceived += OnMessageReceived;
        }

        private void OnHandshakeCompleted()
        {
            _handshakeComplete = true;

            this.Invoke(new Action(() =>
            {
                tabControl_main.SelectedTab = tabPage_chat;
                textBox_message.Enabled = true;
                button_send.Enabled = true;
                label_encryptionStatus.Text = "Şifreleme: AES-256 Aktif ✓";
                label_encryptionStatus.ForeColor = System.Drawing.Color.Green;

                AddChatMessage("Sistem", "Güvenli bağlantı kuruldu. Mesajlaşmaya başlayabilirsiniz.", true);
            }));

            // Messaging servisini güncelle
            _messagingService.Initialize(
                _peerSocket,
                _handshakeService.SessionKey,
                textBox_clientId.Text,
                _handshakeService.PeerCertificate?.SubjectID ?? "Peer"
            );
        }

        private void OnSessionKeyReady(string statusText)
        {
            this.Invoke(new Action(() =>
            {
                label_sessionKey.Text = statusText;
            }));
        }

        private void OnMessageReceived(string sender, string message, bool isSystem)
        {
            this.Invoke(new Action(() =>
            {
                AddChatMessage(sender, message, isSystem);
            }));
        }

        #endregion

        #region Step 1: RSA Key Generation (RSA Anahtar Üretimi)

        private void button_generateKeys_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox_clientId.Text))
                {
                    MessageBox.Show("Lütfen Client ID girin!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LogMessage("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                LogMessage("RSA anahtar çifti üretiliyor (2048 bit)...");

                CryptoHelper.GenerateRSAKeyPair(out _myPrivateKey, out _myPublicKey);

                label_keyStatus.Text = "Üretildi ✓";
                label_keyStatus.ForeColor = System.Drawing.Color.Green;

                button_generateKeys.Enabled = false;
                textBox_clientId.Enabled = false;
                button_getCertificate.Enabled = true;

                LogMessage("✓ RSA anahtar çifti başarıyla üretildi!");
                LogMessage(string.Format("  Client ID: {0}", textBox_clientId.Text));
                LogMessage(string.Format("  Public Key uzunluğu: {0} karakter", _myPublicKey.Length));
                LogMessage("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("HATA: Anahtar üretimi başarısız - {0}", ex.Message));
                MessageBox.Show(string.Format("Anahtar üretimi başarısız!\n\n{0}", ex.Message), 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Step 2: Get Certificate from CA (CA'dan Sertifika Alma)

        private void button_getCertificate_Click(object sender, EventArgs e)
        {
            try
            {
                string caIp = textBox_caIp.Text.Trim();
                int caPort;
                if (!int.TryParse(textBox_caPort.Text, out caPort))
                {
                    MessageBox.Show("Geçerli CA portu girin!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LogMessage("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                LogMessage(string.Format("CA'ya bağlanılıyor: {0}:{1}", caIp, caPort));

                Socket caSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                caSocket.Connect(caIp, caPort);
                LogMessage("✓ CA'ya bağlandı!");

                LogMessage("CA Public Key talep ediliyor...");
                GetCAPublicKey(caSocket);

                LogMessage("Sertifika talep ediliyor...");
                RequestCertificate(caSocket);

                caSocket.Shutdown(SocketShutdown.Both);
                caSocket.Close();

                if (_myCertificate != null)
                {
                    label_certStatus.Text = "Alındı ✓";
                    label_certStatus.ForeColor = System.Drawing.Color.Green;

                    button_getCertificate.Enabled = false;
                    textBox_caIp.Enabled = false;
                    textBox_caPort.Enabled = false;

                    UpdateRoleButtons();

                    LogMessage("✓ Sertifika başarıyla alındı ve saklandı!");
                    LogMessage(string.Format("  Seri No: {0}", _myCertificate.SerialNumber));
                    LogMessage(string.Format("  Geçerlilik: {0:yyyy-MM-dd}", _myCertificate.ValidTo));
                }
                LogMessage("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("HATA: CA bağlantısı başarısız - {0}", ex.Message));
                MessageBox.Show(string.Format("CA'ya bağlanılamadı!\n\n{0}", ex.Message), 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetCAPublicKey(Socket caSocket)
        {
            Packet request = new Packet(PacketType.CAPublicKeyRequest, textBox_clientId.Text);
            byte[] requestData = request.ToBytes();
            caSocket.Send(requestData);

            byte[] buffer = new byte[Constants.MAX_PACKET_SIZE];
            int received = caSocket.Receive(buffer);

            byte[] responseData = new byte[received];
            Array.Copy(buffer, responseData, received);

            Packet response = Packet.FromBytes(responseData);

            if (response.Type == PacketType.CAPublicKeyResponse)
            {
                _caPublicKey = response.GetPayloadAsString();
                LogMessage("✓ CA Public Key alındı!");
            }
            else
            {
                throw new Exception("CA Public Key alınamadı!");
            }
        }

        private void RequestCertificate(Socket caSocket)
        {
            CertificateRequest certRequest = new CertificateRequest(
                textBox_clientId.Text,
                _myPublicKey
            );

            Packet request = new Packet(
                PacketType.CertificateRequest,
                textBox_clientId.Text,
                certRequest.ToBytes()
            );

            byte[] requestData = request.ToBytes();
            caSocket.Send(requestData);
            LogMessage("Sertifika talebi gönderildi...");

            byte[] buffer = new byte[Constants.MAX_PACKET_SIZE];
            int received = caSocket.Receive(buffer);

            byte[] responseData = new byte[received];
            Array.Copy(buffer, responseData, received);

            Packet response = Packet.FromBytes(responseData);

            if (response.Type == PacketType.CertificateResponse)
            {
                _myCertificate = response.GetCertificateFromPayload();

                bool isValid = CryptoHelper.VerifyCertificate(_myCertificate, _caPublicKey);
                
                if (isValid)
                {
                    LogMessage("✓ Sertifika CA imzası doğrulandı!");
                }
                else
                {
                    LogMessage("⚠ UYARI: Sertifika imzası doğrulanamadı!");
                }
            }
            else if (response.Type == PacketType.Error)
            {
                string error = response.GetPayloadAsString();
                throw new Exception(string.Format("CA Hatası: {0}", error));
            }
            else
            {
                throw new Exception("Beklenmeyen yanıt türü!");
            }
        }

        #endregion

        #region Step 3: Role Selection (Rol Seçimi)

        private void radioButton_role_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_clientA.Checked)
            {
                _currentRole = Constants.ROLE_CLIENT_A;
                label_roleInfo.Text = "Rol: Initiator - Karşı tarafa bağlanır";
                
                button_connect.Visible = true;
                button_listen.Visible = false;
                
                label_peerIp.Text = "Peer IP:";
            }
            else
            {
                _currentRole = Constants.ROLE_CLIENT_B;
                label_roleInfo.Text = "Rol: Responder - Bağlantı bekler";
                
                button_connect.Visible = false;
                button_listen.Visible = true;
                
                label_peerIp.Text = "Dinlenecek IP:";
            }

            UpdateRoleButtons();
        }

        private void UpdateRoleButtons()
        {
            bool canConnect = _myCertificate != null;
            
            if (radioButton_clientA.Checked)
            {
                button_connect.Enabled = canConnect;
            }
            else
            {
                button_listen.Enabled = canConnect;
            }
        }

        #endregion

        #region Step 4: Peer Connection (Peer Bağlantısı)

        private void button_connect_Click(object sender, EventArgs e)
        {
            try
            {
                string peerIp = textBox_peerIp.Text.Trim();
                int peerPort;
                if (!int.TryParse(textBox_peerPort.Text, out peerPort))
                {
                    MessageBox.Show("Geçerli port numarası girin!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LogMessage("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                LogMessage(string.Format("Peer'a bağlanılıyor: {0}:{1}", peerIp, peerPort));

                _peerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                _peerSocket.Connect(peerIp, peerPort);

                _isConnectedToPeer = true;
                label_connectionStatus.Text = "Bağlandı!";
                label_connectionStatus.ForeColor = System.Drawing.Color.Green;

                button_connect.Enabled = false;

                LogMessage("✓ Peer'a bağlandı!");

                // Handshake servisini başlat
                InitializeHandshakeService();

                Thread receiveThread = new Thread(ReceiveFromPeer);
                receiveThread.IsBackground = true;
                receiveThread.Start();

                _handshakeService.StartHandshakeAsInitiator();
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("HATA: Peer bağlantısı başarısız - {0}", ex.Message));
                MessageBox.Show(string.Format("Peer'a bağlanılamadı!\n\n{0}", ex.Message),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_listen_Click(object sender, EventArgs e)
        {
            try
            {
                int port;
                if (!int.TryParse(textBox_peerPort.Text, out port))
                {
                    MessageBox.Show("Geçerli port numarası girin!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LogMessage("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                LogMessage(string.Format("Port {0} dinleniyor...", port));

                _serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, port);
                _serverSocket.Bind(endPoint);
                _serverSocket.Listen(1);

                _isListening = true;
                label_connectionStatus.Text = "Dinleniyor...";
                label_connectionStatus.ForeColor = System.Drawing.Color.Orange;

                button_listen.Enabled = false;

                Thread acceptThread = new Thread(AcceptPeerConnection);
                acceptThread.IsBackground = true;
                acceptThread.Start();
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("HATA: Dinleme başlatılamadı - {0}", ex.Message));
                MessageBox.Show(string.Format("Port dinlenemiyor!\n\n{0}", ex.Message),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AcceptPeerConnection()
        {
            try
            {
                _peerSocket = _serverSocket.Accept();
                
                string peerIp = ((IPEndPoint)_peerSocket.RemoteEndPoint).Address.ToString();
                
                _isConnectedToPeer = true;
                _isListening = false;

                LogMessage(string.Format("✓ Peer bağlandı: {0}", peerIp));

                this.Invoke(new Action(() =>
                {
                    label_connectionStatus.Text = "Bağlandı!";
                    label_connectionStatus.ForeColor = System.Drawing.Color.Green;
                }));

                // Handshake servisini başlat
                InitializeHandshakeService();

                Thread receiveThread = new Thread(ReceiveFromPeer);
                receiveThread.IsBackground = true;
                receiveThread.Start();
            }
            catch (Exception ex)
            {
                if (!_isTerminating)
                {
                    LogMessage(string.Format("HATA: Bağlantı kabul hatası - {0}", ex.Message));
                }
            }
        }

        private void InitializeHandshakeService()
        {
            _handshakeService.Initialize(
                _myPrivateKey,
                _myPublicKey,
                _caPublicKey,
                _myCertificate,
                textBox_clientId.Text,
                _peerSocket,
                _currentRole
            );
        }

        private void ReceiveFromPeer()
        {
            while (_isConnectedToPeer && !_isTerminating)
            {
                try
                {
                    byte[] buffer = new byte[Constants.MAX_PACKET_SIZE];
                    int received = _peerSocket.Receive(buffer);

                    if (received == 0)
                    {
                        LogMessage("Peer bağlantısı kapandı.");
                        _isConnectedToPeer = false;
                        break;
                    }

                    byte[] data = new byte[received];
                    Array.Copy(buffer, data, received);

                    ProcessPeerPacket(data);
                }
                catch (SocketException)
                {
                    if (!_isTerminating)
                    {
                        LogMessage("Peer bağlantısı kesildi.");
                        _isConnectedToPeer = false;
                    }
                    break;
                }
                catch (Exception ex)
                {
                    if (!_isTerminating)
                    {
                        LogMessage(string.Format("Veri alma hatası: {0}", ex.Message));
                    }
                }
            }
        }

        #endregion

        #region Step 5: Packet Processing (Paket İşleme)

        private void ProcessPeerPacket(byte[] data)
        {
            try
            {
                Packet packet = Packet.FromBytes(data);
                
                switch (packet.Type)
                {
                    case PacketType.CertificateExchange:
                        HandleCertificateExchange(packet);
                        break;

                    case PacketType.HandshakeStep1:
                        _handshakeService.HandleHandshakeStep1(packet);
                        break;

                    case PacketType.HandshakeStep2:
                        _handshakeService.HandleHandshakeStep2(packet);
                        break;

                    case PacketType.HandshakeStep3:
                        _handshakeService.HandleHandshakeStep3(packet);
                        break;

                    case PacketType.MasterKeyExchange:
                        _handshakeService.HandleMasterKeyExchange(packet);
                        break;

                    case PacketType.SessionKeyExchange:
                        _handshakeService.HandleSessionKeyExchange(packet);
                        break;

                    case PacketType.EncryptedMessage:
                        _messagingService.HandleEncryptedMessage(packet);
                        break;

                    default:
                        LogMessage(string.Format("Bilinmeyen paket türü: {0}", packet.Type));
                        break;
                }
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("Paket işleme hatası: {0}", ex.Message));
            }
        }

        private void HandleCertificateExchange(Packet packet)
        {
            bool isValid = _handshakeService.HandleCertificateExchange(packet);

            if (isValid)
            {
                this.Invoke(new Action(() =>
                {
                    label_peerCert.Text = string.Format("Peer: {0} ✓", _handshakeService.PeerCertificate.SubjectID);
                }));
            }
            else
            {
                _peerSocket.Close();
                _isConnectedToPeer = false;
            }
        }

        #endregion

        #region Step 6: Encrypted Messaging (Şifreli Mesajlaşma)

        private void button_send_Click(object sender, EventArgs e)
        {
            SendMessage();
        }

        private void textBox_message_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SendMessage();
                e.Handled = true;
            }
        }

        private void SendMessage()
        {
            string message = textBox_message.Text.Trim();
            if (string.IsNullOrEmpty(message))
                return;

            if (!_handshakeService.IsHandshakeComplete || _handshakeService.SessionKey == null)
            {
                MessageBox.Show("Henüz güvenli bağlantı kurulmadı!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_messagingService.SendMessage(message))
            {
                AddChatMessage("Ben", message, false);
                textBox_message.Clear();
            }
        }

        private void AddChatMessage(string sender, string message, bool isSystem)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            string formattedMessage;

            if (isSystem)
            {
                formattedMessage = string.Format("[{0}] *** {1} ***\n", timestamp, message);
            }
            else
            {
                formattedMessage = string.Format("[{0}] {1}: {2}\n", timestamp, sender, message);
            }

            richTextBox_chat.AppendText(formattedMessage);
            richTextBox_chat.ScrollToCaret();
        }

        #endregion

        #region UI Helper Methods (UI Yardımcı Metodları)

        private void LogMessage(string message)
        {
            if (richTextBox_setupLogs.InvokeRequired)
            {
                richTextBox_setupLogs.Invoke(new Action(() => LogMessage(message)));
                return;
            }

            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            richTextBox_setupLogs.AppendText(string.Format("[{0}] {1}\n", timestamp, message));
            richTextBox_setupLogs.ScrollToCaret();
        }

        #endregion

        #region Form Events (Form Olayları)

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _isTerminating = true;
            _isConnectedToPeer = false;
            _isListening = false;

            try
            {
                if (_peerSocket != null) _peerSocket.Close();
                if (_serverSocket != null) _serverSocket.Close();
            }
            catch { }
        }

        #endregion
    }
}
