using System;

namespace Common
{
    /// Bu sınıf, CA tarafından imzalanan ve istemciler arasında kimlik doğrulaması için kullanılan sertifikayı temsil eder.
    /// - SubjectID: Kullanıcı adı/kimliği
    /// - PublicKey: RSA Public Key (XML formatında)
    /// - ValidFrom/ValidTo: Geçerlilik süresi
    /// - SerialNumber: Benzersiz seri numarası
    /// - CASignature: CA'nın dijital imzası

    [Serializable]
    public class Certificate
    {
        #region Certificate Fields (Sertifika Alanları)


        /// Subject ID - Kullanıcı Adı/Kimliği
        /// Sertifikanın kime ait olduğunu belirtir (örn: "Client_A", "Client_B")
 
        public string SubjectID { get; set; }

        /// Subject Public Key Info - RSA Public Key
        
        public string PublicKey { get; set; }


        /// Algorithm ID - Kullanılan algoritma bilgisi
        /// Bu projede RSA-2048 ve SHA-256 kullanılıyor
        public string AlgorithmID { get; set; }


        /// Validity Period Start - Sertifika geçerlilik başlangıç tarihi

        public DateTime ValidFrom { get; set; }

        /// Validity Period End - Sertifika geçerlilik bitiş tarihi

        public DateTime ValidTo { get; set; }


        /// Serial Number - Benzersiz seri numarası
        /// Her sertifika için CA tarafından atanan benzersiz numara

        public string SerialNumber { get; set; }


        /// Issuer - Sertifikayı veren otorite
        /// Bu projede "SecureChat_CA" sabit değeri kullanılır
        public string Issuer { get; set; }


        /// CA Digital Signature - CA'nın Dijital İmzası
        /// Sertifika verilerinin SHA-256 hash'inin CA'nın Private Key'i ile şifrelenmiş hali

        public string CASignature { get; set; }

        #endregion

        #region Constructors (Yapıcı Metodlar)


        /// Varsayılan yapıcı metod - Serileştirme için gerekli
        public Certificate()
        {
            AlgorithmID = "RSA-2048-SHA256";
            Issuer = Constants.CA_ISSUER_NAME;
        }

        public Certificate(string subjectId, string publicKey, int validityDays = 365)
        {
            SubjectID = subjectId;
            PublicKey = publicKey;
            AlgorithmID = "RSA-2048-SHA256";
            ValidFrom = DateTime.Now;
            ValidTo = DateTime.Now.AddDays(validityDays);
            SerialNumber = GenerateSerialNumber();
            Issuer = Constants.CA_ISSUER_NAME;
            CASignature = null; 
        }

        #endregion

        #region Helper Methods (Yardımcı Metodlar)


        private string GenerateSerialNumber()
        {
            string datePart = DateTime.Now.ToString("yyyyMMddHHmmss");
            string guidPart = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
            return datePart + "-" + guidPart;
        }


        /// İmzalanacak veriyi oluşturur (CASignature hariç tüm alanların birleşimi)
        /// Bu veri hash'lenerek CA tarafından imzalanır
        /// İmzalanacak string veri
        public string GetDataToSign()
        {
            // Tüm alanları belirli bir sırayla birleştir
            // NOT: CASignature bu veriye dahil DEĞİL (henüz imzalanmadı)
            return string.Format("{0}|{1}|{2}|{3:O}|{4:O}|{5}|{6}", 
                SubjectID, PublicKey, AlgorithmID, ValidFrom, ValidTo, SerialNumber, Issuer);
        }


        /// Sertifikanın süresinin dolup dolmadığını kontrol eder

        /// Süresi dolmuşsa true, geçerliyse false
        public bool IsExpired()
        {
            return DateTime.Now > ValidTo;
        }


        /// Sertifikanın henüz geçerli olup olmadığını kontrol eder (başlangıç tarihi geçmiş mi)
        /// Henüz geçerli değilse true
        public bool IsNotYetValid()
        {
            return DateTime.Now < ValidFrom;
        }

 
        /// Sertifikanın geçerli olup olmadığını kontrol eder
        /// Geçerliyse true
        public bool IsValid()
        {
            return !IsExpired() && !IsNotYetValid();
        }


        /// Sertifika bilgilerini okunabilir formatta döndürür

        public override string ToString()
        {
            return string.Format("Certificate:\n  Subject ID: {0}\n  Issuer: {1}\n  Serial Number: {2}\n  Valid From: {3:yyyy-MM-dd HH:mm:ss}\n  Valid To: {4:yyyy-MM-dd HH:mm:ss}\n  Algorithm: {5}\n  Is Valid: {6}\n  Has Signature: {7}",
                SubjectID, Issuer, SerialNumber, ValidFrom, ValidTo, AlgorithmID, IsValid(), !string.IsNullOrEmpty(CASignature));
        }

        #endregion
    }
}
