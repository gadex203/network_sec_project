using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Common
{

    /// CryptoHelper - Kriptografik işlemler için yardımcı sınıf
    /// Sadece System.Security.Cryptography kullanılır (harici kütüphane yok)
  
    /// Sağladığı Özellikler:
    /// - RSA anahtar üretimi ve şifreleme/şifre çözme
    /// - SHA-256 hash hesaplama
    /// - AES şifreleme/şifre çözme
    /// - Dijital imza oluşturma ve doğrulama
    /// - Nonce (rastgele sayı) üretimi
    public static class CryptoHelper
    {
        #region RSA Operations (RSA İşlemleri)


        /// Yeni RSA anahtar çifti üretir
        /// Private Key ve Public Key
        public static void GenerateRSAKeyPair(out string privateKeyXml, out string publicKeyXml)
        {
            // RSA anahtar üretici oluştur (2048 bit)
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(Constants.RSA_KEY_SIZE))
            {
                // Private Key 
                privateKeyXml = rsa.ToXmlString(true);

                // Public Key
                publicKeyXml = rsa.ToXmlString(false);
            }
        }

    
        /// RSA ile veri şifreler (Public Key kullanarak)
        /// Sadece karşı tarafın Private Key'i ile çözülebilir
        
        
        
        public static string RSAEncrypt(byte[] data, string publicKeyXml)
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(Constants.RSA_KEY_SIZE))
            {
                // Public Key'i yükle
                rsa.FromXmlString(publicKeyXml);

                // Şifrele 
                byte[] encrypted = rsa.Encrypt(data, true);

                // Base64 olarak döndür (ağ üzerinden göndermek için)
                return Convert.ToBase64String(encrypted);
            }
        }

      
        /// RSA ile veri şifreler (string veri)
       
        public static string RSAEncrypt(string plainText, string publicKeyXml)
        {
            byte[] data = Encoding.UTF8.GetBytes(plainText);
            return RSAEncrypt(data, publicKeyXml);
        }

    
        /// RSA ile şifrelenmiş veriyi çözer (Private Key kullanarak)
    
        public static byte[] RSADecrypt(string encryptedBase64, string privateKeyXml)
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(Constants.RSA_KEY_SIZE))
            {
                // Private Key'i yükle
                rsa.FromXmlString(privateKeyXml);

                // Base64'ten byte array'e dönüştür
                byte[] encrypted = Convert.FromBase64String(encryptedBase64);

                // Şifreyi çöz
                return rsa.Decrypt(encrypted, true);
            }
        }

       
        /// RSA ile şifrelenmiş veriyi string olarak çözer
      
        public static string RSADecryptToString(string encryptedBase64, string privateKeyXml)
        {
            byte[] decrypted = RSADecrypt(encryptedBase64, privateKeyXml);
            return Encoding.UTF8.GetString(decrypted);
        }

       
        /// Hibrit şifreleme: Büyük veri için AES kullan, AES anahtarını RSA ile şifrele

        public static string HybridEncrypt(byte[] data, string publicKeyXml)
        {
            // 1. Rastgele AES anahtarı ve IV üret
            byte[] aesKey = GenerateAESKey();
            byte[] iv = GenerateIV();

            // 2. Veriyi AES ile şifrele
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = Constants.AES_KEY_SIZE;
                aes.BlockSize = Constants.AES_BLOCK_SIZE;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = aesKey;
                aes.IV = iv;

                byte[] encryptedData;
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(data, 0, data.Length);
                        cs.FlushFinalBlock();
                    }
                    encryptedData = ms.ToArray();
                }

                // 3. AES anahtarını RSA ile şifrele (32 byte = RSA için uygun)
                using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(Constants.RSA_KEY_SIZE))
                {
                    rsa.FromXmlString(publicKeyXml);
                    byte[] encryptedAesKey = rsa.Encrypt(aesKey, true);

                    // 4. Tüm parçaları birleştir: [EncKeyLen(4)] + [EncKey] + [IV(16)] + [EncData]
                    byte[] encKeyLenBytes = BitConverter.GetBytes(encryptedAesKey.Length);
                    
                    byte[] result = new byte[4 + encryptedAesKey.Length + iv.Length + encryptedData.Length];
                    int offset = 0;
                    
                    Buffer.BlockCopy(encKeyLenBytes, 0, result, offset, 4);
                    offset += 4;
                    
                    Buffer.BlockCopy(encryptedAesKey, 0, result, offset, encryptedAesKey.Length);
                    offset += encryptedAesKey.Length;
                    
                    Buffer.BlockCopy(iv, 0, result, offset, iv.Length);
                    offset += iv.Length;
                    
                    Buffer.BlockCopy(encryptedData, 0, result, offset, encryptedData.Length);

                    return Convert.ToBase64String(result);
                }
            }
        }

      
        /// Hibrit şifre çözme
       
        
        public static byte[] HybridDecrypt(string encryptedBase64, string privateKeyXml)
        {
            byte[] fullData = Convert.FromBase64String(encryptedBase64);
            int offset = 0;

            // 1. Şifrelenmiş AES anahtar uzunluğunu al
            int encKeyLen = BitConverter.ToInt32(fullData, offset);
            offset += 4;

            // Geçerlilik kontrolü - RSA 2048 bit = 256 byte encrypted key
            if (encKeyLen <= 0 || encKeyLen > 512)
            {
                throw new Exception(string.Format("Geçersiz şifreli anahtar uzunluğu: {0}. Veri bozuk olabilir.", encKeyLen));
            }

            if (fullData.Length < 4 + encKeyLen + Constants.IV_SIZE)
            {
                throw new Exception(string.Format("Veri çok kısa. Beklenen minimum: {0}, Gelen: {1}", 
                    4 + encKeyLen + Constants.IV_SIZE, fullData.Length));
            }

            // 2. Şifrelenmiş AES anahtarını al
            byte[] encryptedAesKey = new byte[encKeyLen];
            Buffer.BlockCopy(fullData, offset, encryptedAesKey, 0, encKeyLen);
            offset += encKeyLen;

            // 3. IV'yi al
            byte[] iv = new byte[Constants.IV_SIZE];
            Buffer.BlockCopy(fullData, offset, iv, 0, Constants.IV_SIZE);
            offset += Constants.IV_SIZE;

            // 4. Şifrelenmiş veriyi al
            byte[] encryptedData = new byte[fullData.Length - offset];
            Buffer.BlockCopy(fullData, offset, encryptedData, 0, encryptedData.Length);

            // 5. RSA ile AES anahtarını çöz
            byte[] aesKey;
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(Constants.RSA_KEY_SIZE))
            {
                rsa.FromXmlString(privateKeyXml);
                try
                {
                    aesKey = rsa.Decrypt(encryptedAesKey, true);
                }
                catch (CryptographicException ex)
                {
                    throw new Exception(string.Format(
                        "RSA çözme hatası (OAEP). EncKeyLen={0}, FullDataLen={1}, Detay: {2}",
                        encKeyLen, fullData.Length, ex.Message));
                }
            }

            // 6. AES ile veriyi çöz
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = Constants.AES_KEY_SIZE;
                aes.BlockSize = Constants.AES_BLOCK_SIZE;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = aesKey;
                aes.IV = iv;

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(encryptedData, 0, encryptedData.Length);
                        cs.FlushFinalBlock();
                    }
                    return ms.ToArray();
                }
            }
        }

        #endregion

        #region Digital Signature (Dijital İmza)

        /// Veriyi Private Key ile imzalar (SHA-256 hash + RSA)
        /// Bu imza, verinin bütünlüğünü ve gönderenin kimliğini doğrular
       
        public static string SignData(byte[] data, string privateKeyXml)
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(Constants.RSA_KEY_SIZE))
            {
                rsa.FromXmlString(privateKeyXml);

                // SHA-256 ile hash'le ve Private Key ile imzala
                byte[] signature = rsa.SignData(data, new SHA256CryptoServiceProvider());

                return Convert.ToBase64String(signature);
            }
        }

      
        /// String veriyi imzalar
       
        public static string SignData(string data, string privateKeyXml)
        {
            return SignData(Encoding.UTF8.GetBytes(data), privateKeyXml);
        }

       
        /// Dijital imzayı doğrular (Public Key kullanarak)
        /// Verinin değiştirilmediğini ve doğru kişi tarafından imzalandığını onaylar
        public static bool VerifySignature(byte[] data, string signatureBase64, string publicKeyXml)
        {
            try
            {
                using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(Constants.RSA_KEY_SIZE))
                {
                    rsa.FromXmlString(publicKeyXml);

                    byte[] signature = Convert.FromBase64String(signatureBase64);

                    // İmzayı doğrula
                    return rsa.VerifyData(data, new SHA256CryptoServiceProvider(), signature);
                }
            }
            catch
            {
                // Herhangi bir hata durumunda imza geçersiz sayılır
                return false;
            }
        }

        
        /// String veri için imza doğrulama
        
        public static bool VerifySignature(string data, string signatureBase64, string publicKeyXml)
        {
            return VerifySignature(Encoding.UTF8.GetBytes(data), signatureBase64, publicKeyXml);
        }

        #endregion

        #region Hash Operations (Hash İşlemleri)

       
        /// SHA-256 hash hesaplar
       
        public static byte[] ComputeSHA256(byte[] data)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(data);
            }
        }

        
        /// SHA-256 hash hesaplar (string veri)
      
        public static byte[] ComputeSHA256(string data)
        {
            return ComputeSHA256(Encoding.UTF8.GetBytes(data));
        }

        
        /// SHA-256 hash'i Base64 string olarak döndürür
        
        public static string ComputeSHA256Base64(string data)
        {
            byte[] hash = ComputeSHA256(data);
            return Convert.ToBase64String(hash);
        }

        
        /// SHA-256 hash'i Hex string olarak döndürür
       
        public static string ComputeSHA256Hex(string data)
        {
            byte[] hash = ComputeSHA256(data);
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        #endregion

        #region AES Operations (AES İşlemleri)

        
        /// Rastgele AES anahtarı üretir (256 bit)
        /// Session Key olarak kullanılır
    
        public static byte[] GenerateAESKey()
        {
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = Constants.AES_KEY_SIZE;
                aes.GenerateKey();
                return aes.Key;
            }
        }

        
        /// Rastgele IV (Initialization Vector) üretir
        /// Her şifreleme işlemi için yeni IV kullanılmalı
        
        public static byte[] GenerateIV()
        {
            using (Aes aes = Aes.Create())
            {
                aes.GenerateIV();
                return aes.IV;
            }
        }

        
        /// AES ile şifreler (CBC modu)
        /// Mesajları şifrelemek için kullanılır
        
        public static byte[] AESEncrypt(string plainText, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = Constants.AES_KEY_SIZE;
                aes.BlockSize = Constants.AES_BLOCK_SIZE;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;
                aes.IV = iv;

                ICryptoTransform encryptor = aes.CreateEncryptor();

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                        cs.Write(plainBytes, 0, plainBytes.Length);
                        cs.FlushFinalBlock();
                    }
                    return ms.ToArray();
                }
            }
        }

        
        /// AES ile şifreler ve IV'yi sonucun başına ekler
        /// Bu sayede IV ayrıca gönderilmek zorunda kalmaz
        
        public static string AESEncryptWithIV(string plainText, byte[] key)
        {
            byte[] iv = GenerateIV();
            byte[] encrypted = AESEncrypt(plainText, key, iv);

            // IV + Şifrelenmiş veriyi birleştir
            byte[] result = new byte[iv.Length + encrypted.Length];
            Buffer.BlockCopy(iv, 0, result, 0, iv.Length);
            Buffer.BlockCopy(encrypted, 0, result, iv.Length, encrypted.Length);

            return Convert.ToBase64String(result);
        }

        
        /// AES ile şifre çözer
        public static string AESDecrypt(byte[] cipherBytes, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = Constants.AES_KEY_SIZE;
                aes.BlockSize = Constants.AES_BLOCK_SIZE;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;
                aes.IV = iv;

                ICryptoTransform decryptor = aes.CreateDecryptor();

                using (MemoryStream ms = new MemoryStream(cipherBytes))
                {
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }

       
        /// AES ile şifre çözer (IV başta eklenmiş)
        
        public static string AESDecryptWithIV(string encryptedBase64, byte[] key)
        {
            byte[] fullData = Convert.FromBase64String(encryptedBase64);

            // İlk 16 byte IV, geri kalanı şifrelenmiş veri
            byte[] iv = new byte[Constants.IV_SIZE];
            byte[] cipherBytes = new byte[fullData.Length - Constants.IV_SIZE];

            Buffer.BlockCopy(fullData, 0, iv, 0, Constants.IV_SIZE);
            Buffer.BlockCopy(fullData, Constants.IV_SIZE, cipherBytes, 0, cipherBytes.Length);

            return AESDecrypt(cipherBytes, key, iv);
        }

        #endregion

        #region Nonce and Random Generation (Nonce ve Rastgele Üretim)

        
        /// Kriptografik olarak güvenli rastgele nonce üretir
        /// El sıkışma protokolünde kullanılır (N1, N2)
        
        
        public static byte[] GenerateNonce()
        {
            byte[] nonce = new byte[Constants.NONCE_SIZE];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(nonce);
            }
            return nonce;
        }

        
        /// Nonce'u Base64 string olarak döndürür
       
        public static string GenerateNonceBase64()
        {
            return Convert.ToBase64String(GenerateNonce());
        }

       
        /// Nonce değerini 1 artırır (f(N) = N + 1 fonksiyonu)
        /// Session Key protokolünde f(N1) ve f(N2) hesaplaması için kullanılır
        
        public static byte[] IncrementNonce(byte[] nonce)
        {
            if (nonce == null || nonce.Length == 0)
                throw new ArgumentNullException("nonce", "Nonce değeri null veya boş olamaz!");

            // Nonce'un bir kopyasını oluştur (orijinali değiştirme)
            byte[] result = (byte[])nonce.Clone();

            for (int i = result.Length - 1; i >= 0; i--)
            {
                if (result[i] < 255)
                {
                    result[i]++;
                    break; 
                }
                else
                {
                    result[i] = 0; 
                }
            }

            return result;
        }

        
        /// İki nonce değerinin f() fonksiyonu ilişkisini doğrular
        /// expectedResult = IncrementNonce(originalNonce) olmalı
        
        public static bool VerifyIncrementedNonce(byte[] originalNonce, byte[] expectedResult)
        {
            if (originalNonce == null || expectedResult == null)
                return false;

            byte[] calculated = IncrementNonce(originalNonce);
            return SecureCompare(calculated, expectedResult);
        }

       
        /// İki byte array'in eşit olup olmadığını kontrol eder
        /// Nonce karşılaştırmalarında kullanılır
        /// Timing attack'lara karşı sabit zamanlı karşılaştırma yapar
        
        public static bool SecureCompare(byte[] a, byte[] b)
        {
            if (a == null || b == null)
                return false;
            if (a.Length != b.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }

        #endregion

        #region Certificate Operations (Sertifika İşlemleri)

       
        /// Sertifikayı CA'nın Private Key'i ile imzalar
        public static void SignCertificate(Certificate certificate, string caPrivateKeyXml)
        {
            // İmzalanacak veriyi al (CASignature hariç)
            string dataToSign = certificate.GetDataToSign();

            // SHA-256 hash'le ve Private Key ile imzala
            certificate.CASignature = SignData(dataToSign, caPrivateKeyXml);
        }

        /// Sertifikanın CA imzasını doğrular
        
        public static bool VerifyCertificate(Certificate certificate, string caPublicKeyXml)
        {
            if (string.IsNullOrEmpty(certificate.CASignature))
                return false;

            // İmzalanmış veriyi al
            string signedData = certificate.GetDataToSign();

            // İmzayı doğrula
            return VerifySignature(signedData, certificate.CASignature, caPublicKeyXml);
        }

        #endregion

        #region Utility Methods (Yardımcı Metodlar)

      
        /// Byte array'i hexadecimal string'e dönüştürür
        
        public static string BytesToHex(byte[] bytes)
        {
            if (bytes == null)
                return string.Empty;
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }

        /// Hexadecimal string'i byte array'e dönüştürür
       
        public static byte[] HexToBytes(string hex)
        {
            if (string.IsNullOrEmpty(hex))
                return new byte[0];

            int length = hex.Length;
            byte[] bytes = new byte[length / 2];
            for (int i = 0; i < length; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            }
            return bytes;
        }

        #endregion

        #region Sign-Then-Encrypt (İmzala-Sonra-Şifrele) - PDF Protokol Uyumu

       
        /// Sign-Then-Encrypt: Veriyi önce imzalar, sonra şifreler
        /// PDF protokolündeki E(PU_b, E(PR_a, Km)) adımı için
        /// 
        /// İşlem Sırası:
        /// 1. Veriyi gönderenin Private Key'i ile imzala (dijital imza)
        /// 2. Veri + İmza paketini alıcının Public Key'i ile şifrele
        /// 
        /// Bu yöntem:
        /// - Verinin bütünlüğünü garanti eder (imza)
        /// - Verinin gizliliğini sağlar (şifreleme)
        /// - Gönderenin kimliğini doğrular (imza)
        public static string SignThenEncrypt(byte[] data, string senderPrivateKey, string receiverPublicKey)
        {
            // ADIM 1: Veriyi gönderenin Private Key'i ile imzala
            // E(PR_a, Km) - Dijital imza oluştur
            string signature = SignData(data, senderPrivateKey);

            // ADIM 2: Veri ve imzayı birleştir
            // Format: [DataLength(4 bytes)] + [Data] + [Signature]
            byte[] signatureBytes = Encoding.UTF8.GetBytes(signature);
            byte[] dataLengthBytes = BitConverter.GetBytes(data.Length);

            byte[] combined = new byte[4 + data.Length + signatureBytes.Length];
            int offset = 0;

            // Data length (4 byte)
            Buffer.BlockCopy(dataLengthBytes, 0, combined, offset, 4);
            offset += 4;

            // Data
            Buffer.BlockCopy(data, 0, combined, offset, data.Length);
            offset += data.Length;

            // Signature
            Buffer.BlockCopy(signatureBytes, 0, combined, offset, signatureBytes.Length);

            // ADIM 3: Birleşik veriyi alıcının Public Key'i ile şifrele
            // E(PU_b, [Data || Signature])
            return HybridEncrypt(combined, receiverPublicKey);
        }

        
        /// Decrypt-Then-Verify: Şifreyi çözer, sonra imzayı doğrular
        /// Sign-Then-Encrypt ile şifrelenmiş veriyi açar
        /// 
        /// İşlem Sırası:
        /// 1. Alıcının Private Key'i ile şifreyi çöz
        /// 2. Veriyi ve imzayı ayır
        /// 3. Gönderenin Public Key'i ile imzayı doğrula
        
        public static byte[] DecryptThenVerify(string encryptedPackage, string receiverPrivateKey, 
            string senderPublicKey, out bool isSignatureValid)
        {
            isSignatureValid = false;

            // ADIM 1: Alıcının Private Key'i ile şifreyi çöz
            byte[] combined = HybridDecrypt(encryptedPackage, receiverPrivateKey);

            // ADIM 2: Veri ve imzayı ayır
            int offset = 0;

            // Data length (4 byte)
            int dataLength = BitConverter.ToInt32(combined, offset);
            offset += 4;

            // Geçerlilik kontrolü
            if (dataLength <= 0 || dataLength > combined.Length - 4)
            {
                throw new Exception(string.Format("Geçersiz veri uzunluğu: {0}", dataLength));
            }

            // Data
            byte[] data = new byte[dataLength];
            Buffer.BlockCopy(combined, offset, data, 0, dataLength);
            offset += dataLength;

            // Signature
            int signatureLength = combined.Length - offset;
            byte[] signatureBytes = new byte[signatureLength];
            Buffer.BlockCopy(combined, offset, signatureBytes, 0, signatureLength);
            string signature = Encoding.UTF8.GetString(signatureBytes);

            // ADIM 3: Gönderenin Public Key'i ile imzayı doğrula
            isSignatureValid = VerifySignature(data, signature, senderPublicKey);

            return data;
        }

        #endregion
    }
}
