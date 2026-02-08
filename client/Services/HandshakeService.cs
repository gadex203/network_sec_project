using System;
using System.Text;
using System.Net.Sockets;
using Common;

namespace Client.Services
{
    /// <summary>
    /// Handshake Service - El Sıkışma Protokolü Servisi
    /// 
    /// Bu servis şu işlemleri yönetir:
    /// 1. Sertifika değişimi
    /// 2. Nonce tabanlı el sıkışma (Needham-Schroeder benzeri)
    /// 3. Master Key değişimi (Sign-Then-Encrypt)
    /// 4. Session Key değişimi
    /// </summary>
    public class HandshakeService
    {
        #region Events

        public event Action<string> OnLogMessage;
        public event Action OnHandshakeComplete;
        public event Action<string> OnSessionKeyReady;

        #endregion

        #region Private Fields

        private string _myPrivateKey;
        private string _myPublicKey;
        private string _caPublicKey;
        private Certificate _myCertificate;
        private Certificate _peerCertificate;
        private string _clientId;

        private byte[] _nonce1;
        private byte[] _nonce2;
        private byte[] _masterKey;
        private byte[] _sessionKey;

        private Socket _peerSocket;
        private string _currentRole;

        private bool _handshakeComplete = false;

        #endregion

        #region Properties

        public byte[] MasterKey => _masterKey;
        public byte[] SessionKey => _sessionKey;
        public Certificate PeerCertificate => _peerCertificate;
        public bool IsHandshakeComplete => _handshakeComplete;

        #endregion

        #region Constructor

        public HandshakeService()
        {
        }

        #endregion

        #region Initialization

        /// <summary>
        /// Servisi başlatır ve gerekli referansları ayarlar
        /// </summary>
        public void Initialize(
            string myPrivateKey,
            string myPublicKey,
            string caPublicKey,
            Certificate myCertificate,
            string clientId,
            Socket peerSocket,
            string currentRole)
        {
            _myPrivateKey = myPrivateKey;
            _myPublicKey = myPublicKey;
            _caPublicKey = caPublicKey;
            _myCertificate = myCertificate;
            _clientId = clientId;
            _peerSocket = peerSocket;
            _currentRole = currentRole;
        }

        /// <summary>
        /// Socket referansını günceller
        /// </summary>
        public void UpdateSocket(Socket peerSocket)
        {
            _peerSocket = peerSocket;
        }

        #endregion

        #region Certificate Exchange

        /// <summary>
        /// Initiator olarak handshake başlatır
        /// </summary>
        public void StartHandshakeAsInitiator()
        {
            LogMessage("━━━━━ HANDSHAKE BAŞLADI (Initiator) ━━━━━");
            LogMessage("Sertifikamız gönderiliyor...");
            SendCertificate();
        }

        /// <summary>
        /// Kendi sertifikamızı peer'a gönderir
        /// </summary>
        public void SendCertificate()
        {
            Packet certPacket = new Packet(PacketType.CertificateExchange, _clientId);
            certPacket.SetCertificatePayload(_myCertificate);
            
            byte[] data = certPacket.ToBytes();
            _peerSocket.Send(data);
            
            LogMessage("✓ Sertifikamız gönderildi.");
        }

        /// <summary>
        /// Peer sertifikası alındığında işler
        /// </summary>
        public bool HandleCertificateExchange(Packet packet)
        {
            _peerCertificate = packet.GetCertificateFromPayload();
            
            LogMessage(string.Format("Peer sertifikası alındı: {0}", _peerCertificate.SubjectID));

            bool isValid = CryptoHelper.VerifyCertificate(_peerCertificate, _caPublicKey);

            if (isValid && _peerCertificate.IsValid())
            {
                LogMessage("✓ Peer sertifikası doğrulandı!");

                if (_currentRole == Constants.ROLE_CLIENT_A)
                {
                    // Client A: Peer sertifikasını aldık, şimdi Handshake başlat
                    SendHandshakeStep1();
                }
                else
                {
                    // Client B: Peer sertifikasını aldık, kendi sertifikamızı gönder
                    SendCertificate();
                    LogMessage("Handshake Step 1 bekleniyor...");
                }
                return true;
            }
            else
            {
                LogMessage("⚠ UYARI: Peer sertifikası geçersiz!");
                return false;
            }
        }

        #endregion

        #region Handshake Steps 1-3

        /// <summary>
        /// Handshake Step 1: A→B: E(PU_b, [N1 || ID_A])
        /// </summary>
        private void SendHandshakeStep1()
        {
            LogMessage("Handshake Step 1 gönderiliyor...");
            LogMessage("  → E(PU_b, [N1 || ID_A])");

            _nonce1 = CryptoHelper.GenerateNonce();

            HandshakeData hsData = new HandshakeData
            {
                N1 = _nonce1,
                SenderID = _clientId
            };

            byte[] hsBytes = hsData.ToBytes();
            string encrypted = CryptoHelper.HybridEncrypt(hsBytes, _peerCertificate.PublicKey);

            Packet packet = new Packet(PacketType.HandshakeStep1, _clientId, encrypted);
            _peerSocket.Send(packet.ToBytes());

            LogMessage("✓ Step 1 gönderildi (N1 şifreli)");
        }

        /// <summary>
        /// Handshake Step 1'i işler ve Step 2'yi gönderir
        /// B→A: E(PU_a, [N1 || N2])
        /// </summary>
        public void HandleHandshakeStep1(Packet packet)
        {
            LogMessage("━━━━━ HANDSHAKE BAŞLADI (Responder) ━━━━━");
            LogMessage("Handshake Step 1 alındı.");
            LogMessage("  ← E(PU_b, [N1 || ID_A])");

            string encryptedData = packet.GetPayloadAsString();
            byte[] decrypted = CryptoHelper.HybridDecrypt(encryptedData, _myPrivateKey);
            HandshakeData hsData = HandshakeData.FromBytes(decrypted);

            _nonce1 = hsData.N1;
            LogMessage(string.Format("  N1 alındı, gönderen: {0}", hsData.SenderID));

            _nonce2 = CryptoHelper.GenerateNonce();

            LogMessage("Handshake Step 2 gönderiliyor...");
            LogMessage("  → E(PU_a, [N1 || N2])");

            HandshakeData responseData = new HandshakeData
            {
                N1 = _nonce1,
                N2 = _nonce2
            };

            byte[] responseBytes = responseData.ToBytes();
            string encryptedResponse = CryptoHelper.HybridEncrypt(responseBytes, _peerCertificate.PublicKey);

            Packet responsePacket = new Packet(PacketType.HandshakeStep2, _clientId, encryptedResponse);
            _peerSocket.Send(responsePacket.ToBytes());

            LogMessage("✓ Step 2 gönderildi (N1 + N2 şifreli)");
        }

        /// <summary>
        /// Handshake Step 2'yi işler ve Step 3'ü gönderir
        /// A→B: E(PU_b, N2)
        /// </summary>
        public void HandleHandshakeStep2(Packet packet)
        {
            LogMessage("Handshake Step 2 alındı.");
            LogMessage("  ← E(PU_a, [N1 || N2])");

            string encryptedData = packet.GetPayloadAsString();
            byte[] decrypted = CryptoHelper.HybridDecrypt(encryptedData, _myPrivateKey);
            HandshakeData hsData = HandshakeData.FromBytes(decrypted);

            if (!CryptoHelper.SecureCompare(_nonce1, hsData.N1))
            {
                LogMessage("⚠ HATA: N1 doğrulaması başarısız! (Replay attack?)");
                return;
            }

            LogMessage("✓ N1 doğrulandı!");
            _nonce2 = hsData.N2;

            LogMessage("Handshake Step 3 gönderiliyor...");
            LogMessage("  → E(PU_b, N2)");

            string encryptedN2 = CryptoHelper.HybridEncrypt(_nonce2, _peerCertificate.PublicKey);
            Packet step3Packet = new Packet(PacketType.HandshakeStep3, _clientId, encryptedN2);
            _peerSocket.Send(step3Packet.ToBytes());

            LogMessage("✓ Step 3 gönderildi (N2 şifreli)");

            SendMasterKey();
        }

        /// <summary>
        /// Handshake Step 3'ü işler - N2 doğrulaması
        /// </summary>
        public void HandleHandshakeStep3(Packet packet)
        {
            LogMessage("Handshake Step 3 alındı.");
            LogMessage("  ← E(PU_b, N2)");

            string encryptedData = packet.GetPayloadAsString();
            byte[] decryptedN2 = CryptoHelper.HybridDecrypt(encryptedData, _myPrivateKey);

            if (!CryptoHelper.SecureCompare(_nonce2, decryptedN2))
            {
                LogMessage("⚠ HATA: N2 doğrulaması başarısız!");
                return;
            }

            LogMessage("✓ N2 doğrulandı! Peer kimliği kanıtlandı.");
        }

        #endregion

        #region Master Key Exchange

        /// <summary>
        /// Master Key üretir ve gönderir
        /// E(PU_b, E(PR_a, Km)) - Sign-Then-Encrypt
        /// </summary>
        private void SendMasterKey()
        {
            LogMessage("Master Key üretiliyor...");
            LogMessage("  → E(PU_b, E(PR_a, Km)) - Sign-Then-Encrypt");

            _masterKey = CryptoHelper.GenerateAESKey();
            string masterKeyHash = CryptoHelper.ComputeSHA256Hex(Convert.ToBase64String(_masterKey));
            LogMessage(string.Format("  Master Key üretildi: {0} byte", _masterKey.Length));
            LogMessage(string.Format("  Master Key (ilk 16 byte hex): {0}...", 
                CryptoHelper.BytesToHex(_masterKey).Substring(0, 32)));
            LogMessage(string.Format("  Master Key SHA-256 Hash: {0}", masterKeyHash));

            string encryptedPackage = CryptoHelper.SignThenEncrypt(
                _masterKey,
                _myPrivateKey,
                _peerCertificate.PublicKey
            );

            LogMessage("  ✓ Master Key imzalandı (PR_a ile)");
            LogMessage("  ✓ İmzalı Master Key şifrelendi (PU_b ile)");

            Packet mkPacket = new Packet(PacketType.MasterKeyExchange, _clientId, encryptedPackage);
            _peerSocket.Send(mkPacket.ToBytes());

            LogMessage("✓ Master Key gönderildi (Sign-Then-Encrypt)");

            SendSessionKeyWithProtocol();
        }

        /// <summary>
        /// Master Key alır ve doğrular
        /// Decrypt-Then-Verify
        /// </summary>
        public void HandleMasterKeyExchange(Packet packet)
        {
            LogMessage("Master Key alındı.");
            LogMessage("  ← E(PU_b, E(PR_a, Km)) - Decrypt-Then-Verify");

            string encryptedPackage = packet.GetPayloadAsString();

            bool isSignatureValid;
            byte[] receivedMasterKey;

            try
            {
                receivedMasterKey = CryptoHelper.DecryptThenVerify(
                    encryptedPackage,
                    _myPrivateKey,
                    _peerCertificate.PublicKey,
                    out isSignatureValid
                );
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("⚠ HATA: Master Key şifre çözme başarısız - {0}", ex.Message));
                return;
            }

            if (!isSignatureValid)
            {
                LogMessage("⚠ HATA: Master Key imzası doğrulanamadı!");
                LogMessage("  Olası nedenler: Man-in-the-Middle saldırısı, veri bozulması");
                return;
            }

            _masterKey = receivedMasterKey;
            string receivedMasterKeyHash = CryptoHelper.ComputeSHA256Hex(Convert.ToBase64String(_masterKey));
            LogMessage("✓ Master Key şifresi çözüldü (PR_b ile)");
            LogMessage("✓ Master Key imzası doğrulandı (PU_a ile)");
            LogMessage(string.Format("  Master Key (ilk 16 byte hex): {0}...", 
                CryptoHelper.BytesToHex(_masterKey).Substring(0, 32)));
            LogMessage(string.Format("  Master Key SHA-256 Hash: {0}", receivedMasterKeyHash));
            LogMessage("✓ Master Key alındı ve saklandı!");
        }

        #endregion

        #region Session Key Exchange (AŞAMA 3)

        /// <summary>
        /// AŞAMA 3 - Adım 1: A→B: ID_A || N1
        /// </summary>
        private void SendSessionKeyWithProtocol()
        {
            LogMessage("");
            LogMessage("━━━━━ SESSION KEY DEĞİŞİMİ (AŞAMA 3) ━━━━━");
            LogMessage("Adım 1: A→B: ID_A || N1");

            string n1Base64 = Convert.ToBase64String(_nonce1);
            string sessionRequest = _clientId + "||" + n1Base64;

            Packet requestPacket = new Packet(PacketType.SessionKeyExchange, _clientId, sessionRequest);
            requestPacket.ExtraData = "STEP1_REQUEST";
            _peerSocket.Send(requestPacket.ToBytes());

            LogMessage(string.Format("  ID_A: {0}", _clientId));
            LogMessage(string.Format("  N1 (ilk 8 byte hex): {0}...", CryptoHelper.BytesToHex(_nonce1).Substring(0, 16)));
            LogMessage("✓ Session Key talebi gönderildi");
        }

        /// <summary>
        /// AŞAMA 3 - Adım 2: B→A: E(Ks, [Ksession || ID_A || ID_B || f(N1) || N2])
        /// </summary>
        public void HandleSessionKeyStep1(string payload)
        {
            LogMessage("Session Key talebi alındı (Adım 1).");
            LogMessage("  ← ID_A || N1");

            string[] parts = payload.Split(new string[] { "||" }, StringSplitOptions.None);
            if (parts.Length != 2)
            {
                LogMessage("⚠ HATA: Geçersiz Session Key talebi!");
                return;
            }

            string receivedIdA = parts[0];
            byte[] receivedN1 = Convert.FromBase64String(parts[1]);

            _nonce1 = receivedN1;

            LogMessage(string.Format("  ID_A: {0}", receivedIdA));
            LogMessage(string.Format("  N1 (ilk 8 byte hex): {0}...", CryptoHelper.BytesToHex(receivedN1).Substring(0, 16)));

            _sessionKey = CryptoHelper.GenerateAESKey();
            string sessionKeyHash = CryptoHelper.ComputeSHA256Hex(Convert.ToBase64String(_sessionKey));
            LogMessage(string.Format("✓ Session Key üretildi: {0} byte", _sessionKey.Length));
            LogMessage(string.Format("  Session Key SHA-256 Hash: {0}", sessionKeyHash));

            byte[] fN1 = CryptoHelper.IncrementNonce(receivedN1);
            LogMessage(string.Format("  f(N1) hesaplandı = N1 + 1"));

            LogMessage("");
            LogMessage("Adım 2: B→A: E(Ks, [Ksession || ID_A || ID_B || f(N1) || N2])");

            byte[] idABytes = Encoding.UTF8.GetBytes(receivedIdA);
            byte[] idBBytes = Encoding.UTF8.GetBytes(_clientId);

            int totalLength = 32 + 4 + idABytes.Length + 4 + idBBytes.Length + 32 + 32;
            byte[] responseData = new byte[totalLength];
            int offset = 0;

            Buffer.BlockCopy(_sessionKey, 0, responseData, offset, 32);
            offset += 32;

            byte[] idALenBytes = BitConverter.GetBytes(idABytes.Length);
            Buffer.BlockCopy(idALenBytes, 0, responseData, offset, 4);
            offset += 4;
            Buffer.BlockCopy(idABytes, 0, responseData, offset, idABytes.Length);
            offset += idABytes.Length;

            byte[] idBLenBytes = BitConverter.GetBytes(idBBytes.Length);
            Buffer.BlockCopy(idBLenBytes, 0, responseData, offset, 4);
            offset += 4;
            Buffer.BlockCopy(idBBytes, 0, responseData, offset, idBBytes.Length);
            offset += idBBytes.Length;

            Buffer.BlockCopy(fN1, 0, responseData, offset, 32);
            offset += 32;

            Buffer.BlockCopy(_nonce2, 0, responseData, offset, 32);

            string encrypted = CryptoHelper.AESEncryptWithIV(
                Convert.ToBase64String(responseData), _masterKey);

            Packet responsePacket = new Packet(PacketType.SessionKeyExchange, _clientId, encrypted);
            responsePacket.ExtraData = "STEP2_RESPONSE";
            _peerSocket.Send(responsePacket.ToBytes());

            LogMessage("✓ Session Key yanıtı gönderildi (Master Key ile şifreli)");

            OnSessionKeyReady?.Invoke("Session Key: Aktif ✓");
        }

        /// <summary>
        /// AŞAMA 3 - Adım 2 Alımı ve Adım 3: A→B: E(Ksession, f(N2))
        /// </summary>
        public void HandleSessionKeyStep2(string encryptedPayload)
        {
            LogMessage("Session Key yanıtı alındı (Adım 2).");
            LogMessage("  ← E(Ks, [Ksession || ID_A || ID_B || f(N1) || N2])");

            string decryptedBase64 = CryptoHelper.AESDecryptWithIV(encryptedPayload, _masterKey);
            byte[] responseData = Convert.FromBase64String(decryptedBase64);

            int offset = 0;

            _sessionKey = new byte[32];
            Buffer.BlockCopy(responseData, offset, _sessionKey, 0, 32);
            offset += 32;
            string receivedSessionKeyHash = CryptoHelper.ComputeSHA256Hex(Convert.ToBase64String(_sessionKey));
            LogMessage(string.Format("✓ Session Key alındı: {0} byte", _sessionKey.Length));
            LogMessage(string.Format("  Session Key SHA-256 Hash: {0}", receivedSessionKeyHash));

            int idALen = BitConverter.ToInt32(responseData, offset);
            offset += 4;
            string receivedIdA = Encoding.UTF8.GetString(responseData, offset, idALen);
            offset += idALen;

            int idBLen = BitConverter.ToInt32(responseData, offset);
            offset += 4;
            string receivedIdB = Encoding.UTF8.GetString(responseData, offset, idBLen);
            offset += idBLen;

            LogMessage(string.Format("  ID_A: {0}, ID_B: {1}", receivedIdA, receivedIdB));

            byte[] receivedFN1 = new byte[32];
            Buffer.BlockCopy(responseData, offset, receivedFN1, 0, 32);
            offset += 32;

            bool fN1Valid = CryptoHelper.VerifyIncrementedNonce(_nonce1, receivedFN1);
            if (!fN1Valid)
            {
                LogMessage("⚠ HATA: f(N1) doğrulaması başarısız! (Replay attack?)");
                return;
            }
            LogMessage("✓ f(N1) doğrulandı (N1 + 1 = alınan değer)");

            _nonce2 = new byte[32];
            Buffer.BlockCopy(responseData, offset, _nonce2, 0, 32);
            LogMessage(string.Format("  N2 alındı (ilk 8 byte hex): {0}...", 
                CryptoHelper.BytesToHex(_nonce2).Substring(0, 16)));

            LogMessage("");
            LogMessage("Adım 3: A→B: E(Ksession, f(N2))");

            byte[] fN2 = CryptoHelper.IncrementNonce(_nonce2);
            LogMessage("  f(N2) hesaplandı = N2 + 1");

            string encryptedFN2 = CryptoHelper.AESEncryptWithIV(
                Convert.ToBase64String(fN2), _sessionKey);

            Packet confirmPacket = new Packet(PacketType.SessionKeyExchange, _clientId, encryptedFN2);
            confirmPacket.ExtraData = "STEP3_CONFIRM";
            _peerSocket.Send(confirmPacket.ToBytes());

            LogMessage("✓ f(N2) onayı gönderildi (Session Key ile şifreli)");

            OnSessionKeyReady?.Invoke("Session Key: Aktif ✓");

            CompleteHandshake();
        }

        /// <summary>
        /// AŞAMA 3 - Adım 3 Alımı: B, f(N2)'yi doğrular
        /// </summary>
        public void HandleSessionKeyStep3(string encryptedPayload)
        {
            LogMessage("Session Key onayı alındı (Adım 3).");
            LogMessage("  ← E(Ksession, f(N2))");

            string decryptedBase64 = CryptoHelper.AESDecryptWithIV(encryptedPayload, _sessionKey);
            byte[] receivedFN2 = Convert.FromBase64String(decryptedBase64);

            bool fN2Valid = CryptoHelper.VerifyIncrementedNonce(_nonce2, receivedFN2);
            if (!fN2Valid)
            {
                LogMessage("⚠ HATA: f(N2) doğrulaması başarısız!");
                return;
            }

            LogMessage("✓ f(N2) doğrulandı (N2 + 1 = alınan değer)");
            LogMessage("✓ Peer kimliği kesin olarak doğrulandı!");

            CompleteHandshake();
        }

        /// <summary>
        /// Session Key Exchange paketlerini işler
        /// </summary>
        public void HandleSessionKeyExchange(Packet packet)
        {
            string extraData = packet.ExtraData ?? "";
            string payload = packet.GetPayloadAsString();

            if (extraData == "STEP1_REQUEST")
            {
                HandleSessionKeyStep1(payload);
            }
            else if (extraData == "STEP2_RESPONSE")
            {
                HandleSessionKeyStep2(payload);
            }
            else if (extraData == "STEP3_CONFIRM")
            {
                HandleSessionKeyStep3(payload);
            }
            else
            {
                LogMessage("⚠ Eski protokol Session Key paketi alındı (uyumluluk modu)");
                try
                {
                    string decrypted = CryptoHelper.AESDecryptWithIV(payload, _sessionKey);
                    if (decrypted == "SESSION_KEY_CONFIRMED")
                    {
                        LogMessage("✓ Session Key onayı alındı (eski protokol).");
                        CompleteHandshake();
                    }
                }
                catch
                {
                    LogMessage("⚠ Session Key paketi işlenemedi.");
                }
            }
        }

        #endregion

        #region Handshake Completion

        /// <summary>
        /// Handshake'i tamamlar
        /// </summary>
        private void CompleteHandshake()
        {
            _handshakeComplete = true;

            LogMessage("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            LogMessage("✓✓✓ HANDSHAKE TAMAMLANDI! ✓✓✓");
            LogMessage("Güvenli iletişim hazır (AES-256 şifreleme)");
            LogMessage("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

            OnHandshakeComplete?.Invoke();
        }

        #endregion

        #region Helper Methods

        private void LogMessage(string message)
        {
            OnLogMessage?.Invoke(message);
        }

        #endregion
    }
}
