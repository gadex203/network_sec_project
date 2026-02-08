namespace Common
{
    /// Constants - Proje genelinde kullanılan sabit değerler
    /// Tüm projeler bu sabitleri Common kütüphanesinden alır
    public static class Constants
    {
        #region Network Settings (Ağ Ayarları)


        /// CA Server'ın dinlediği varsayılan port
        /// Certificate Authority bu port üzerinden sertifika taleplerini alır
        public const int CA_DEFAULT_PORT = 9000;

        /// Client-to-Client bağlantı için varsayılan port
        /// İstemciler arası P2P iletişim için kullanılır
        public const int CLIENT_DEFAULT_PORT = 9001;

        /// Maksimum bağlantı kuyruğu (backlog)
        /// Socket.Listen() için bekleme kuyruğundaki maksimum bağlantı sayısı
        public const int MAX_PENDING_CONNECTIONS = 10;

        /// Ağ üzerinden alınacak maksimum paket boyutu (byte)
        /// Bu değeri aşan paketler parçalanır veya reddedilir
        public const int MAX_PACKET_SIZE = 65536; // 64 KB

        /// Socket timeout süresi (milisaniye)
        /// Bu süre içinde yanıt gelmezse bağlantı zaman aşımına uğrar
        public const int SOCKET_TIMEOUT_MS = 30000; // 30 saniye

        #endregion

        #region Cryptography Settings (Kriptografi Ayarları)

        /// RSA anahtar boyutu (bit)
        /// 2048 bit
        public const int RSA_KEY_SIZE = 2048;


        /// AES anahtar boyutu (bit)
        /// 256 bit
        public const int AES_KEY_SIZE = 256;

        /// AES blok boyutu (bit)
        /// AES her zaman 128 bit blok kullanır
        public const int AES_BLOCK_SIZE = 128;

        /// Nonce boyutu (byte)
        public const int NONCE_SIZE = 32; // 256 bit


        /// Salt boyutu (byte)
        /// Key derivation için kullanılan tuz değeri boyutu
        /// </summary>
        public const int SALT_SIZE = 16; // 128 bit

        /// IV (Initialization Vector) boyutu (byte)
        /// gerekli başlatma vektörü

        public const int IV_SIZE = 16; // 128 bit (AES blok boyutu ile aynı)

 
        /// Key derivation için hash iterasyon sayısı
        public const int PBKDF2_ITERATIONS = 10000;

        #endregion

        #region Certificate Settings (Sertifika Ayarları)


        public const string CA_ISSUER_NAME = "SecureChat_CA";


        /// Sertifika varsayılan geçerlilik süresi

        public const int CERTIFICATE_VALIDITY_DAYS = 365;

        public const string ALGORITHM_ID = "RSA-2048-SHA256";

        #endregion

        #region Protocol Settings (Protokol Ayarları)


        /// Paket maksimum yaşı (saniye)
        /// Bu süreden eski paketler replay attack koruması için reddedilir
        public const int PACKET_MAX_AGE_SECONDS = 300; // 5 dakika

        /// Handshake timeout süresi (saniye)
        /// El sıkışma protokolü bu sürede tamamlanmazsa iptal edilir
        public const int HANDSHAKE_TIMEOUT_SECONDS = 60;

        /// Maksimum yeniden deneme sayısı
        /// Başarısız işlemler için maksimum tekrar denemesi

        public const int MAX_RETRY_COUNT = 3;

        /// Heartbeat/Ping aralığı (saniye)
        /// Bağlantı canlılık kontrolü için
        public const int HEARTBEAT_INTERVAL_SECONDS = 30;

        #endregion

        #region Message Settings (Mesaj Ayarları)

        /// Maksimum mesaj uzunluğu (karakter)
        public const int MAX_MESSAGE_LENGTH = 4096;

        /// Mesaj buffer boyutu (byte)

        public const int MESSAGE_BUFFER_SIZE = 8192;

        #endregion

        #region Client Roles (İstemci Rolleri)


        /// İstemci A rolü - İlk bağlantıyı başlatan (Initiator)
        
        public const string ROLE_CLIENT_A = "CLIENT_A";

        
        /// İstemci B rolü - Bağlantıyı bekleyen (Responder)
        public const string ROLE_CLIENT_B = "CLIENT_B";

        #endregion

        #region Error Messages (Hata Mesajları)

        public const string ERROR_CONNECTION_FAILED = "Bağlantı kurulamadı.";
        public const string ERROR_CERTIFICATE_INVALID = "Sertifika geçersiz veya doğrulanamadı.";
        public const string ERROR_CERTIFICATE_EXPIRED = "Sertifika süresi dolmuş.";
        public const string ERROR_HANDSHAKE_FAILED = "El sıkışma protokolü başarısız.";
        public const string ERROR_ENCRYPTION_FAILED = "Şifreleme hatası.";
        public const string ERROR_DECRYPTION_FAILED = "Şifre çözme hatası.";
        public const string ERROR_SIGNATURE_INVALID = "Dijital imza geçersiz.";
        public const string ERROR_NONCE_MISMATCH = "Nonce değerleri eşleşmiyor.";
        public const string ERROR_TIMEOUT = "İşlem zaman aşımına uğradı.";

        #endregion

        #region Success Messages (Başarı Mesajları)

        public const string SUCCESS_CONNECTED = "Bağlantı başarılı.";
        public const string SUCCESS_CERTIFICATE_RECEIVED = "Sertifika alındı ve doğrulandı.";
        public const string SUCCESS_HANDSHAKE_COMPLETE = "El sıkışma tamamlandı, güvenli iletişim hazır.";
        public const string SUCCESS_KEY_EXCHANGED = "Anahtar değişimi başarılı.";

        #endregion
    }
}
