using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using System.Windows.Forms;
using Common;

namespace CAServer
{
    
    /// Certificate Authority (CA) Server - Sertifika Otoritesi
    
    /// Bu sunucu şu görevleri yerine getirir:
    /// 1. RSA anahtar çifti üretir (CA'nın kendi anahtarı)
    /// 2. Client'lardan gelen sertifika taleplerini dinler (Port 9000)
    /// 3. Gelen talepleri doğrular ve sertifika imzalar
    /// 4. İmzalı sertifikayı client'a geri gönderir
    
    /// Güvenlik Notu: CA'nın Private Key'i GİZLİ tutulur ve ASLA paylaşılmaz!
   
    public partial class Form1 : Form
    {
        #region Private Fields (Özel Alanlar)

        // === CA'nın RSA Anahtar Çifti ===
        
        /// CA'nın Private Key'i - GİZLİ! 
        /// Sertifikaları imzalamak için kullanılır
        
        private string _caPrivateKey;

        
        /// CA'nın Public Key'i - Herkese açık
        /// Client'lar bu key ile CA imzalarını doğrular
        
        private string _caPublicKey;

        // === Sunucu Durumu ===
        
        /// Ana sunucu soketi - Client bağlantılarını kabul eder
        
        private Socket _serverSocket;

        
        /// Sunucunun çalışıp çalışmadığını belirtir
        
        private bool _isRunning = false;

        
        /// Uygulama kapatılırken true olur
        
        private bool _isTerminating = false;

        
        /// Bağlı olan client soketlerinin listesi
        
        private List<Socket> _clientSockets = new List<Socket>();

        // === İstatistikler ===
        
        /// Verilen sertifika sayısı
        
        private int _certificateCount = 0;

        
        /// Verilen sertifikaların listesi (SubjectID -> Certificate)
        
        private Dictionary<string, Certificate> _issuedCertificates = new Dictionary<string, Certificate>();

        #endregion

        #region Constructor (Yapıcı Metod)

        public Form1()
        {
            // Cross-thread işlemlere izin ver (UI güncellemeleri için)
            Control.CheckForIllegalCrossThreadCalls = false;
            
            InitializeComponent();
            
            // Form kapatılırken temizlik yap
            this.FormClosing += Form1_FormClosing;
            
            // Başlangıç log mesajı
            LogMessage("CA Server başlatıldı. Lütfen önce anahtar üretin.");
        }

        #endregion

        #region RSA Key Generation (RSA Anahtar Üretimi)

        
        /// "Anahtar Üret" butonuna tıklandığında çalışır
        /// CA için yeni RSA anahtar çifti üretir
        
        private void button_generateKeys_Click(object sender, EventArgs e)
        {
            try
            {
                LogMessage("RSA anahtar çifti üretiliyor (2048 bit)...");

                // CryptoHelper kullanarak RSA anahtar çifti üret
                // Private Key: Sadece CA'da kalır, sertifika imzalamak için
                // Public Key: Client'lara verilir, imza doğrulamak için
                CryptoHelper.GenerateRSAKeyPair(out _caPrivateKey, out _caPublicKey);

                // Public Key'i GUI'de göster (kısaltılmış)
                string shortPublicKey = _caPublicKey.Length > 200 
                    ? _caPublicKey.Substring(0, 200) + "..." 
                    : _caPublicKey;
                textBox_caPublicKey.Text = shortPublicKey;

                // Durum güncelle
                label_caStatus.Text = "Anahtar hazır ✓";
                label_caStatus.ForeColor = System.Drawing.Color.Green;

                // Sunucu başlatma butonunu aktif et
                button_startServer.Enabled = true;
                button_generateKeys.Enabled = false;

                LogMessage("RSA anahtar çifti başarıyla üretildi!");
                LogMessage(string.Format("Public Key uzunluğu: {0} karakter", _caPublicKey.Length));
                LogMessage("Artık sunucuyu başlatabilirsiniz.");
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("HATA: Anahtar üretimi başarısız - {0}", ex.Message));
                MessageBox.Show(string.Format("Anahtar üretimi başarısız!\n\n{0}", ex.Message), 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Server Start/Stop (Sunucu Başlat/Durdur)

        
        /// "Başlat" butonuna tıklandığında sunucuyu başlatır
        /// Belirtilen portu dinlemeye başlar
        
        private void button_startServer_Click(object sender, EventArgs e)
        {
            try
            {
                // Port numarasını al ve doğrula
                int port;
                if (!int.TryParse(textBox_port.Text, out port) || port < 1 || port > 65535)
                {
                    MessageBox.Show("Geçerli bir port numarası girin (1-65535)!", 
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Sunucu soketini oluştur
                _serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                
                // IP ve Port'u bağla
                IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, port);
                _serverSocket.Bind(endPoint);
                
                // Dinlemeye başla (maksimum 10 bekleyen bağlantı)
                _serverSocket.Listen(Constants.MAX_PENDING_CONNECTIONS);

                _isRunning = true;

                // UI güncellemeleri
                button_startServer.Enabled = false;
                button_stopServer.Enabled = true;
                textBox_port.Enabled = false;

                // Bağlantı kabul thread'ini başlat
                Thread acceptThread = new Thread(AcceptClients);
                acceptThread.IsBackground = true;
                acceptThread.Start();

                LogMessage("========================================");
                LogMessage("CA Server başlatıldı!");
                LogMessage(string.Format("Dinlenen Port: {0}", port));
                LogMessage("Sertifika talepleri bekleniyor...");
                LogMessage("========================================");
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("HATA: Sunucu başlatılamadı - {0}", ex.Message));
                MessageBox.Show(string.Format("Sunucu başlatılamadı!\n\n{0}", ex.Message), 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        /// "Durdur" butonuna tıklandığında sunucuyu durdurur
        
        private void button_stopServer_Click(object sender, EventArgs e)
        {
            StopServer();
            LogMessage("Sunucu durduruldu.");
        }

        
        /// Sunucuyu güvenli şekilde kapatır
        
        private void StopServer()
        {
            _isRunning = false;

            // Tüm client bağlantılarını kapat
            foreach (Socket client in _clientSockets)
            {
                try
                {
                    client.Shutdown(SocketShutdown.Both);
                    client.Close();
                }
                catch { }
            }
            _clientSockets.Clear();

            // Sunucu soketini kapat
            if (_serverSocket != null)
            {
                try
                {
                    _serverSocket.Close();
                }
                catch { }
            }

            // UI güncellemeleri
            button_startServer.Enabled = true;
            button_stopServer.Enabled = false;
            textBox_port.Enabled = true;
        }

        #endregion

        #region Client Connection Handling (İstemci Bağlantı Yönetimi)

        
        /// Yeni client bağlantılarını kabul eder
        /// Ayrı bir thread'de çalışır
        
        private void AcceptClients()
        {
            while (_isRunning && !_isTerminating)
            {
                try
                {
                    // Yeni bağlantı bekle (Blocking call)
                    Socket clientSocket = _serverSocket.Accept();
                    
                    // Client listesine ekle
                    _clientSockets.Add(clientSocket);
                    
                    // Client IP'sini al
                    string clientIP = ((IPEndPoint)clientSocket.RemoteEndPoint).Address.ToString();
                    LogMessage(string.Format("Yeni bağlantı: {0}", clientIP));

                    // Her client için ayrı bir thread başlat
                    Thread clientThread = new Thread(() => HandleClient(clientSocket));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
                catch (SocketException)
                {
                    // Sunucu kapatıldığında normal
                    if (!_isTerminating)
                    {
                        LogMessage("Socket hatası oluştu.");
                    }
                }
                catch (Exception ex)
                {
                    if (!_isTerminating)
                    {
                        LogMessage(string.Format("Bağlantı kabul hatası: {0}", ex.Message));
                    }
                }
            }
        }

        
        /// Tek bir client ile iletişimi yönetir
        /// Client'tan gelen talepleri işler
        
        /// <param name="clientSocket">Client soketi</param>
        private void HandleClient(Socket clientSocket)
        {
            string clientIP = "";
            try
            {
                clientIP = ((IPEndPoint)clientSocket.RemoteEndPoint).Address.ToString();
                
                while (_isRunning && !_isTerminating && clientSocket.Connected)
                {
                    // Veri gelene kadar bekle
                    byte[] buffer = new byte[Constants.MAX_PACKET_SIZE];
                    int received = clientSocket.Receive(buffer);

                    if (received == 0)
                    {
                        // Bağlantı kapandı
                        break;
                    }

                    // Alınan veriyi boyutuna göre kes
                    byte[] data = new byte[received];
                    Array.Copy(buffer, data, received);

                    // Paketi deserialize et
                    Packet packet = Packet.FromBytes(data);

                    LogMessage(string.Format("[{0}] Paket alındı: {1}", clientIP, packet.Type));

                    // Paket türüne göre işle
                    switch (packet.Type)
                    {
                        case PacketType.CAPublicKeyRequest:
                            // CA'nın Public Key'ini gönder
                            HandlePublicKeyRequest(clientSocket);
                            break;

                        case PacketType.CertificateRequest:
                            // Sertifika talebini işle
                            HandleCertificateRequest(clientSocket, packet);
                            break;

                        default:
                            LogMessage(string.Format("[{0}] Bilinmeyen paket türü: {1}", clientIP, packet.Type));
                            break;
                    }
                }
            }
            catch (SocketException)
            {
                // Client bağlantısı koptu
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("[{0}] İstemci hatası: {1}", clientIP, ex.Message));
            }
            finally
            {
                // Temizlik
                LogMessage(string.Format("[{0}] Bağlantı kapandı.", clientIP));
                _clientSockets.Remove(clientSocket);
                try
                {
                    clientSocket.Close();
                }
                catch { }
            }
        }

        #endregion

        #region Certificate Operations (Sertifika İşlemleri)

        
        /// CA Public Key talebini işler
        /// Client'ın CA imzalarını doğrulayabilmesi için Public Key gönderir
        
        private void HandlePublicKeyRequest(Socket clientSocket)
        {
            try
            {
                LogMessage("CA Public Key talebi alındı, gönderiliyor...");

                // Yanıt paketi oluştur
                Packet response = new Packet(
                    PacketType.CAPublicKeyResponse,
                    Constants.CA_ISSUER_NAME,
                    _caPublicKey  // CA'nın public key'i payload olarak
                );

                // Paketi gönder
                byte[] responseData = response.ToBytes();
                clientSocket.Send(responseData);

                LogMessage("CA Public Key gönderildi.");
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("HATA: Public Key gönderilemedi - {0}", ex.Message));
            }
        }

        
        /// Sertifika talebini işler ve imzalı sertifika gönderir
        /// 
        /// İşlem Adımları:
        /// 1. CertificateRequest'i deserialize et
        /// 2. Talep bilgilerini doğrula
        /// 3. Yeni Certificate nesnesi oluştur
        /// 4. CA'nın Private Key'i ile imzala
        /// 5. İmzalı sertifikayı geri gönder
        
        private void HandleCertificateRequest(Socket clientSocket, Packet packet)
        {
            try
            {
                // 1. Talep verisini deserialize et
                CertificateRequest certRequest = CertificateRequest.FromBytes(packet.Payload);
                
                LogMessage("Sertifika talebi alındı:");
                LogMessage(string.Format("  - Subject ID: {0}", certRequest.SubjectID));
                int pkLen = certRequest.PublicKey != null ? certRequest.PublicKey.Length : 0;
                LogMessage(string.Format("  - Public Key uzunluğu: {0}", pkLen));

                // 2. Talep doğrulama
                if (string.IsNullOrEmpty(certRequest.SubjectID))
                {
                    SendError(clientSocket, "Subject ID boş olamaz!");
                    return;
                }

                if (string.IsNullOrEmpty(certRequest.PublicKey))
                {
                    SendError(clientSocket, "Public Key boş olamaz!");
                    return;
                }

                // Aynı ID ile daha önce sertifika verilmiş mi kontrol et
                if (_issuedCertificates.ContainsKey(certRequest.SubjectID))
                {
                    LogMessage(string.Format("UYARI: {0} için zaten sertifika verilmiş!", certRequest.SubjectID));
                    // Mevcut sertifikayı tekrar gönder
                    Certificate existingCert = _issuedCertificates[certRequest.SubjectID];
                    SendCertificate(clientSocket, existingCert);
                    return;
                }

                // 3. Yeni sertifika oluştur
                Certificate newCert = new Certificate(
                    certRequest.SubjectID,
                    certRequest.PublicKey,
                    Constants.CERTIFICATE_VALIDITY_DAYS
                );

                LogMessage("Sertifika oluşturuldu:");
                LogMessage(string.Format("  - Seri No: {0}", newCert.SerialNumber));
                LogMessage(string.Format("  - Geçerlilik: {0:yyyy-MM-dd} - {1:yyyy-MM-dd}", newCert.ValidFrom, newCert.ValidTo));

                // 4. CA'nın Private Key'i ile imzala
                // Bu adım kritik! İmza, sertifikanın CA tarafından onaylandığını kanıtlar
                LogMessage("Sertifika imzalanıyor (SHA-256 + RSA)...");
                CryptoHelper.SignCertificate(newCert, _caPrivateKey);
                LogMessage("Sertifika imzalandı!");

                // 5. Sertifikayı kaydet
                _issuedCertificates.Add(certRequest.SubjectID, newCert);
                _certificateCount++;

                // UI güncelle
                UpdateCertificateList(certRequest.SubjectID);

                // 6. İmzalı sertifikayı gönder
                SendCertificate(clientSocket, newCert);

                LogMessage(string.Format("✓ Sertifika başarıyla verildi: {0}", certRequest.SubjectID));
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("HATA: Sertifika işleme hatası - {0}", ex.Message));
                SendError(clientSocket, ex.Message);
            }
        }

        
        /// İmzalı sertifikayı client'a gönderir
        
        private void SendCertificate(Socket clientSocket, Certificate cert)
        {
            try
            {
                // Yanıt paketi oluştur
                Packet response = new Packet(
                    PacketType.CertificateResponse,
                    Constants.CA_ISSUER_NAME
                );

                // Certificate nesnesini payload olarak ekle
                response.SetCertificatePayload(cert);

                // Paketi gönder
                byte[] responseData = response.ToBytes();
                clientSocket.Send(responseData);

                LogMessage(string.Format("Sertifika gönderildi: {0}", cert.SubjectID));
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("HATA: Sertifika gönderilemedi - {0}", ex.Message));
            }
        }

        
        /// Hata paketi gönderir
        
        private void SendError(Socket clientSocket, string errorMessage)
        {
            try
            {
                Packet errorPacket = new Packet(
                    PacketType.Error,
                    Constants.CA_ISSUER_NAME,
                    errorMessage
                );

                byte[] data = errorPacket.ToBytes();
                clientSocket.Send(data);

                LogMessage(string.Format("Hata gönderildi: {0}", errorMessage));
            }
            catch { }
        }

        #endregion

        #region UI Helper Methods (UI Yardımcı Metodları)

        
        /// Log mesajı ekler (thread-safe)
        
        private void LogMessage(string message)
        {
            if (richTextBox_logs.InvokeRequired)
            {
                richTextBox_logs.Invoke(new Action(() => LogMessage(message)));
                return;
            }

            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            richTextBox_logs.AppendText(string.Format("[{0}] {1}\n", timestamp, message));
            richTextBox_logs.ScrollToCaret();
        }

        
        /// Sertifika listesini günceller
        
        private void UpdateCertificateList(string subjectId)
        {
            if (listBox_issuedCerts.InvokeRequired)
            {
                listBox_issuedCerts.Invoke(new Action(() => UpdateCertificateList(subjectId)));
                return;
            }

            listBox_issuedCerts.Items.Add(string.Format("{0} ({1:HH:mm})", subjectId, DateTime.Now));
            label_certCount.Text = string.Format("Toplam: {0} sertifika", _certificateCount);
        }

        #endregion

        #region Form Events (Form Olayları)

        
        /// Form kapatılırken temizlik yapar
        
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _isTerminating = true;
            StopServer();
        }

        #endregion
    }
}
