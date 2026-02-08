using System;
using System.Net.Sockets;
using Common;

namespace Client.Services
{
    /// <summary>
    /// Messaging Service - Şifreli Mesajlaşma Servisi
    /// 
    /// Bu servis şu işlemleri yönetir:
    /// 1. AES-256 ile mesaj şifreleme
    /// 2. AES-256 ile mesaj şifre çözme
    /// 3. Şifreli mesaj gönderme/alma
    /// </summary>
    public class MessagingService
    {
        #region Events

        public event Action<string> OnLogMessage;
        public event Action<string, string, bool> OnMessageReceived;

        #endregion

        #region Private Fields

        private Socket _peerSocket;
        private byte[] _sessionKey;
        private string _clientId;
        private string _peerSubjectId;

        #endregion

        #region Properties

        public bool IsReady => _sessionKey != null && _peerSocket != null && _peerSocket.Connected;

        #endregion

        #region Constructor

        public MessagingService()
        {
        }

        #endregion

        #region Initialization

        /// <summary>
        /// Servisi başlatır
        /// </summary>
        public void Initialize(Socket peerSocket, byte[] sessionKey, string clientId, string peerSubjectId)
        {
            _peerSocket = peerSocket;
            _sessionKey = sessionKey;
            _clientId = clientId;
            _peerSubjectId = peerSubjectId;
        }

        /// <summary>
        /// Session Key'i günceller
        /// </summary>
        public void UpdateSessionKey(byte[] sessionKey)
        {
            _sessionKey = sessionKey;
        }

        /// <summary>
        /// Socket referansını günceller
        /// </summary>
        public void UpdateSocket(Socket peerSocket)
        {
            _peerSocket = peerSocket;
        }

        /// <summary>
        /// Peer bilgisini günceller
        /// </summary>
        public void UpdatePeerInfo(string peerSubjectId)
        {
            _peerSubjectId = peerSubjectId;
        }

        #endregion

        #region Send Message

        /// <summary>
        /// Şifreli mesaj gönderir
        /// </summary>
        /// <param name="message">Gönderilecek düz metin mesaj</param>
        /// <returns>Başarılı ise true</returns>
        public bool SendMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
                return false;

            if (_sessionKey == null)
            {
                LogMessage("⚠ Session Key henüz oluşturulmadı!");
                return false;
            }

            if (_peerSocket == null || !_peerSocket.Connected)
            {
                LogMessage("⚠ Peer bağlantısı yok!");
                return false;
            }

            try
            {
                // AES-256 ile şifrele
                string encryptedMessage = CryptoHelper.AESEncryptWithIV(message, _sessionKey);

                // Hash değerlerini hesapla
                string plainTextHash = CryptoHelper.ComputeSHA256Hex(message);
                string encryptedHash = CryptoHelper.ComputeSHA256Hex(encryptedMessage);

                // Log'a yazdır
                LogMessage("━━━━━ MESAJ GÖNDERİLİYOR ━━━━━");
                LogMessage(string.Format("  Düz metin: {0}", message));
                LogMessage(string.Format("  Düz metin SHA-256 Hash: {0}", plainTextHash));
                LogMessage(string.Format("  Şifreli (Base64, ilk 80 karakter): {0}...", 
                    encryptedMessage.Length > 80 ? encryptedMessage.Substring(0, 80) : encryptedMessage));
                LogMessage(string.Format("  Şifreli mesaj SHA-256 Hash: {0}", encryptedHash));
                LogMessage(string.Format("  Şifreli uzunluk: {0} karakter", encryptedMessage.Length));

                // Paket oluştur ve gönder
                Packet msgPacket = new Packet(PacketType.EncryptedMessage, _clientId, encryptedMessage);
                _peerSocket.Send(msgPacket.ToBytes());

                return true;
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("Mesaj gönderme hatası: {0}", ex.Message));
                return false;
            }
        }

        #endregion

        #region Receive Message

        /// <summary>
        /// Şifreli mesajı işler
        /// </summary>
        /// <param name="packet">Alınan paket</param>
        public void HandleEncryptedMessage(Packet packet)
        {
            try
            {
                string encryptedMessage = packet.GetPayloadAsString();

                // Hash değerlerini hesapla (şifreli mesaj için)
                string encryptedHash = CryptoHelper.ComputeSHA256Hex(encryptedMessage);

                // Şifreli mesajı log'a yazdır
                LogMessage("━━━━━ MESAJ ALINDI ━━━━━");
                LogMessage(string.Format("  Şifreli (Base64, ilk 80 karakter): {0}...", 
                    encryptedMessage.Length > 80 ? encryptedMessage.Substring(0, 80) : encryptedMessage));
                LogMessage(string.Format("  Şifreli mesaj SHA-256 Hash: {0}", encryptedHash));
                LogMessage(string.Format("  Şifreli uzunluk: {0} karakter", encryptedMessage.Length));

                // AES-256 ile şifre çöz
                string decryptedMessage = CryptoHelper.AESDecryptWithIV(encryptedMessage, _sessionKey);

                // Çözülmüş mesajın hash'ini hesapla
                string decryptedHash = CryptoHelper.ComputeSHA256Hex(decryptedMessage);

                LogMessage(string.Format("  Çözülmüş metin: {0}", decryptedMessage));
                LogMessage(string.Format("  Çözülmüş metin SHA-256 Hash: {0}", decryptedHash));

                // Event tetikle
                OnMessageReceived?.Invoke(_peerSubjectId, decryptedMessage, false);
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("Mesaj çözme hatası: {0}", ex.Message));
            }
        }

        #endregion

        #region Encryption/Decryption Helpers

        /// <summary>
        /// Mesajı AES-256 ile şifreler
        /// </summary>
        /// <param name="plainText">Düz metin</param>
        /// <returns>Şifrelenmiş metin (Base64)</returns>
        public string EncryptMessage(string plainText)
        {
            if (_sessionKey == null)
                throw new InvalidOperationException("Session Key oluşturulmamış!");

            return CryptoHelper.AESEncryptWithIV(plainText, _sessionKey);
        }

        /// <summary>
        /// Şifreli mesajı çözer
        /// </summary>
        /// <param name="cipherText">Şifrelenmiş metin (Base64)</param>
        /// <returns>Düz metin</returns>
        public string DecryptMessage(string cipherText)
        {
            if (_sessionKey == null)
                throw new InvalidOperationException("Session Key oluşturulmamış!");

            return CryptoHelper.AESDecryptWithIV(cipherText, _sessionKey);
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
