using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace Common
{
   
    /// Packet Types - Ağ üzerinden gönderilen paket türleri
    /// Her paket türü farklı bir işlem için kullanılır
   
    public enum PacketType
    {
        // === CA İLE İLETİŞİM PAKETLERİ ===
        
       
        /// Sertifika talebi - Client -> CA
        /// İçerik: SubjectID ve PublicKey

        CertificateRequest = 1,


        /// İmzalanmış sertifika yanıtı - CA -> Client
        /// İçerik: İmzalanmış Certificate nesnesi

        CertificateResponse = 2,

  
        /// CA'nın public key'ini talep etme - Client -> CA
        /// İçerik: Boş
    
        CAPublicKeyRequest = 3,

       
        /// CA'nın public key yanıtı - CA -> Client
        /// İçerik: CA'nın public key'i
        
        CAPublicKeyResponse = 4,

        // === İSTEMCİLER ARASI EL SIKIŞMA PAKETLERİ (Needham-Schroeder benzeri) ===

        
        /// Handshake Adım 1: A -> B
        /// E(PU_b, [N1 || ID_A])
        /// A, B'nin Public Key'i ile N1 nonce'unu ve kendi ID'sini şifreler
       
        HandshakeStep1 = 10,

        /// Handshake Adım 2: B -> A
        /// E(PU_a, [N1 || N2])
        /// B, A'nın N1'ini ve kendi N2 nonce'unu A'nın Public Key'i ile şifreler
   
        HandshakeStep2 = 11,

        
        /// Handshake Adım 3: A -> B
        /// E(PU_b, N2)
        /// A, B'nin N2'sini şifreler (B'nin gerçekten A ile konuştuğunu doğrular)
        
        HandshakeStep3 = 12,

        
        /// Handshake Adım 4: A -> B
        /// E(PU_b, E(PR_a, K_m))
        /// A, Master Key'i önce kendi Private Key'i ile imzalar, sonra B'nin Public Key'i ile şifreler
        
        MasterKeyExchange = 13,

       
        /// Session Key türetme/değişimi
        /// Master Key kullanılarak Session Key türetilir
       
        SessionKeyExchange = 14,

        // === SERTIFIKA DEĞIŞIMI ===

       
        /// Sertifika gönderimi - İstemciler arası
        /// Karşı tarafın public key'ini doğrulamak için sertifika paylaşımı
        
        CertificateExchange = 20,

       
        /// Sertifika doğrulama başarılı
     
        CertificateVerified = 21,

        
        /// Sertifika doğrulama başarısız
     
        CertificateInvalid = 22,

        //  MESAJLAŞMA PAKETLERİ 

        
        /// Şifreli mesaj - AES ile şifrelenmiş chat mesajı
       
        EncryptedMessage = 30,

        
        /// Mesaj alındı onayı
        
        MessageAck = 31,

        //  KONTROL PAKETLERİ 

        
        /// Bağlantı kesme bildirimi
      
        Disconnect = 40,

    
        /// Hata paketi
    
        Error = 41,

       
        /// Bağlantı canlılık kontrolü
     
        Ping = 42,

     
        /// Ping yanıtı
     
        Pong = 43
    }

    
    /// Packet - Ağ üzerinden gönderilen veri paketi
    /// Tüm iletişim bu yapı üzerinden gerçekleşir
    /// Binary serileştirme kullanılır

    [Serializable]
    public class Packet
    {
        #region Packet Fields (Paket Alanları)

        
        /// Paket türü - İşlem tipini belirtir
       
        public PacketType Type { get; set; }

        
        /// Gönderen ID - Paketi gönderenin kimliği

        public string SenderID { get; set; }

        
        /// Alıcı ID - Paketin hedeflendiği alıcının kimliği
       
        public string ReceiverID { get; set; }

        
        /// Zaman damgası - Paketin oluşturulduğu an
        /// Replay attack'lara karşı koruma sağlar
        
        public DateTime Timestamp { get; set; }

        
        /// Sequence Number - Paket sıra numarası
        /// Paketlerin sırasını takip etmek için kullanılır
        
        public int SequenceNumber { get; set; }

        
        /// Payload - Asıl veri (byte array)
        /// Şifreli veya düz veri içerebilir
        
        public byte[] Payload { get; set; }

        
        /// Ek veri alanı - String formatında ek bilgi
        /// Örneğin: Hata mesajları, durum bilgileri
        
        public string ExtraData { get; set; }

        #endregion

        #region Constructors (Yapıcı Metodlar)

        
        /// Varsayılan yapıcı - Serileştirme için gerekli
        
        public Packet()
        {
            Timestamp = DateTime.Now;
            SequenceNumber = 0;
        }

        
        /// Parametreli yapıcı - Yeni paket oluşturmak için
        
        /// <param name="type">Paket türü</param>
        /// <param name="senderId">Gönderen kimliği</param>
        /// <param name="payload">Veri içeriği</param>
        public Packet(PacketType type, string senderId, byte[] payload = null)
        {
            Type = type;
            SenderID = senderId;
            Payload = payload;
            Timestamp = DateTime.Now;
            SequenceNumber = 0;
        }

        
        /// String payload ile paket oluşturma
        
        public Packet(PacketType type, string senderId, string stringPayload)
            : this(type, senderId, Encoding.UTF8.GetBytes(stringPayload ?? string.Empty))
        {
        }

        #endregion

        #region Serialization Methods (Serileştirme Metodları)

        
        /// Paketi byte array'e dönüştürür (Binary Serialization)
        /// Ağ üzerinden göndermek için kullanılır
        
        /// <returns>Serileştirilmiş byte array</returns>
        public byte[] ToBytes()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(ms, this);
                return ms.ToArray();
            }
        }

        
        /// Byte array'den Packet nesnesine dönüştürür (Deserialization)
        /// Ağdan alınan veriyi okumak için kullanılır
        
        /// <param name="data">Serileştirilmiş byte array</param>
        /// <returns>Packet nesnesi</returns>
        public static Packet FromBytes(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream(data))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                return (Packet)formatter.Deserialize(ms);
            }
        }

        #endregion

        #region Helper Methods (Yardımcı Metodlar)

        
        /// Payload'ı string olarak döndürür
        
        public string GetPayloadAsString()
        {
            if (Payload == null || Payload.Length == 0)
                return string.Empty;
            return Encoding.UTF8.GetString(Payload);
        }

        
        /// Payload içine Certificate nesnesi koyar
        
        public void SetCertificatePayload(Certificate cert)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(ms, cert);
                Payload = ms.ToArray();
            }
        }

        
        /// Payload'dan Certificate nesnesi çıkarır
        
        public Certificate GetCertificateFromPayload()
        {
            if (Payload == null || Payload.Length == 0)
                return null;

            using (MemoryStream ms = new MemoryStream(Payload))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                return (Certificate)formatter.Deserialize(ms);
            }
        }

        
        /// Paketin geçerlilik süresini kontrol eder
        /// Replay attack'lara karşı koruma (varsayılan: 5 dakika)
        
        /// <param name="maxAgeSeconds">Maksimum geçerlilik süresi (saniye)</param>
        public bool IsExpired(int maxAgeSeconds = 300)
        {
            return (DateTime.Now - Timestamp).TotalSeconds > maxAgeSeconds;
        }

        
        /// Paket bilgilerini okunabilir formatta döndürür
        
        public override string ToString()
        {
            return string.Format("Packet[Type={0}, From={1}, To={2}, Seq={3}, PayloadSize={4}]",
                Type, SenderID, ReceiverID, SequenceNumber, Payload != null ? Payload.Length : 0);
        }

        #endregion
    }

    
    /// Certificate Request - Sertifika talep yapısı
    /// Client'ın CA'ya gönderdiği sertifika talebi
    
    [Serializable]
    public class CertificateRequest
    {
        
        /// Talep eden kullanıcının kimliği
        
        public string SubjectID { get; set; }

        
        /// Kullanıcının RSA Public Key'i (XML format)
        
        public string PublicKey { get; set; }

        
        /// Talep zamanı
        
        public DateTime RequestTime { get; set; }

        public CertificateRequest()
        {
            RequestTime = DateTime.Now;
        }

        public CertificateRequest(string subjectId, string publicKey)
        {
            SubjectID = subjectId;
            PublicKey = publicKey;
            RequestTime = DateTime.Now;
        }

        
        /// Byte array'e dönüştürür
        
        public byte[] ToBytes()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(ms, this);
                return ms.ToArray();
            }
        }

        
        /// Byte array'den oluşturur
        
        public static CertificateRequest FromBytes(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream(data))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                return (CertificateRequest)formatter.Deserialize(ms);
            }
        }
    }

    
    /// Handshake Data - El sıkışma verisi
    /// Nonce ve ID bilgilerini taşır
    
    [Serializable]
    public class HandshakeData
    {
        
        /// Nonce 1 - İlk rastgele sayı
        
        public byte[] N1 { get; set; }

        
        /// Nonce 2 - İkinci rastgele sayı
        
        public byte[] N2 { get; set; }

        
        /// Gönderenin kimliği
        
        public string SenderID { get; set; }

        public HandshakeData() { }

        
        /// Byte array'e dönüştürür
        
        public byte[] ToBytes()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(ms, this);
                return ms.ToArray();
            }
        }

        
        /// Byte array'den oluşturur
        
        public static HandshakeData FromBytes(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream(data))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                return (HandshakeData)formatter.Deserialize(ms);
            }
        }
    }
}
