# SecureChat

Güvenli mesajlaşma uygulaması. Sertifika otoritesi (CA) ile kimlik doğrulama, Needham-Schroeder benzeri el sıkışma protokolü ve uçtan uca şifreli iletişim sağlar.

## Proje Hakkında

Bu proje İstemci–sunucu ve P2P güvenli iletişim, PKI (Public Key Infrastructure) ve simetrik/asimetrik şifreleme kavramlarını uygulama üzerinde gösterir.

## Özellikler

- **Sertifika Otoritesi (CA):** İstemcilere imzalı sertifika verir; kimlik ve public key doğrulaması.
- **Güvenli el sıkışma:** Needham-Schroeder tarzı nonce tabanlı karşılıklı kimlik doğrulama.
- **Uçtan uca şifreleme:** Mesajlar AES-256 ile şifrelenir; anahtar değişimi RSA-2048 ile yapılır.
- **Replay koruması:** Zaman damgası ve paket yaşı kontrolü.
- **Dijital imza:** Sertifikalar CA private key ile imzalanır; bütünlük ve doğrulama sağlanır.

## Proje Yapısı

```
BAG_bitirme/
├── SecureChat.sln          # Visual Studio solution
├── Common/                  # Ortak kütüphane
│   ├── Certificate.cs       # Sertifika modeli ve doğrulama
│   ├── CryptoHelper.cs      # RSA, AES, SHA-256, imza işlemleri
│   ├── Packet.cs            # Ağ paketleri ve protokol tipleri
│   └── Constants.cs         # Port, anahtar boyutu, timeout vb. sabitler
├── CAServer/                # Sertifika Otoritesi (Windows Forms)
│   ├── Form1.cs             # CA arayüzü ve sertifika verme mantığı
│   └── Program.cs           # Uygulama giriş noktası
└── Client/                  # Mesajlaşma istemcisi (Windows Forms)
    ├── Form1.cs             # Chat arayüzü
    ├── HandshakeService.cs  # El sıkışma protokolü
    └── MessagingService.cs  # Şifreli mesaj gönderimi/alımı
```



## Kurulum ve Çalıştırma

1. Depoyu klonlayın veya indirin.
2. `SecureChat.sln` dosyasını Visual Studio ile açın.
3. Solution’ı **Release** veya **Debug** modunda derleyin (Build → Build Solution).
4. **Önce CA sunucusunu başlatın:**
   - `CAServer` projesini başlatın (varsayılan port: **9000**).
5. **İki istemci örneği açın:**
   - `Client` projesini iki kez çalıştırın (farklı klasörden kopya veya iki Visual Studio örneği).
   - Bir istemci **Client A** (bağlantıyı başlatan), diğeri **Client B** (bağlantıyı kabul eden) olarak davranır.
6. İstemciler önce CA’dan sertifika alır, sonra birbirleriyle el sıkışıp şifreli mesajlaşabilir.

### Varsayılan Portlar

| Bileşen        | Port |
|----------------|------|
| CA Server      | 9000 |
| Client (P2P)   | 9001 |

Aynı makinede test için CA ve Client’ların farklı portlarda çalıştığından emin olun; gerekirse `Common\Constants.cs` içindeki `CA_DEFAULT_PORT` ve `CLIENT_DEFAULT_PORT` değerlerini değiştirebilirsiniz.

## Teknik Detaylar

| Özellik        | Kullanım |
|----------------|----------|
| Asimetrik şifreleme | RSA 2048 bit |
| Simetrik şifreleme  | AES 256 bit |
| Hash / İmza         | SHA-256 |
| Anahtar türetme     | PBKDF2 (10.000 iterasyon) |
| Sertifika geçerlilik| 365 gün (Constants’tan değiştirilebilir) |

Protokol paket türleri (sertifika talebi/yanıtı, el sıkışma adımları, master key değişimi, şifreli mesaj, ping/pong vb.) `Common\Packet.cs` içindeki `PacketType` enum’unda tanımlıdır.

## Lisans

Bu proje eğitim amaçlıdır; ders kapsamında kullanılmaktadır.
