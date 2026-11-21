# YMH219 — İstemci-Sunucu Chat Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. **TcpListener** tabanlı bir sunucu ile
**TcpClient** kullanan istemcilerden oluşan, **Windows Forms** ile yapılmış basit bir sohbet sistemidir.
İstemciler kullanıcı adıyla sunucuya bağlanır; gönderilen mesajlar zaman bilgisiyle tüm istemcilere
iletilir. Sunucu penceresinde bağlı istemciler ve sunucu kayıtları görünür.

## Kullanılan Teknolojiler

- **C# / .NET 8** (`net8.0-windows`)
- **Windows Forms** (masaüstü arayüz)
- **System.Net.Sockets**: `TcpListener`, `TcpClient`, `NetworkStream`
- **StreamReader / StreamWriter** ile satır satır okuma-yazma
- **async / await** (bağlanma, bağlantı kabul etme, mesaj okuma ve gönderme)
- **System.Text.Json** (her mesaj tek satırlık JSON olarak gönderilir)
- Ek **NuGet paketi kullanılmamıştır** (yalnızca .NET'in yerleşik kütüphaneleri)

## Proje Yapısı

Çözüm (`ChatApp.sln`) üç projeden oluşur:

| Proje | Türü | Açıklama |
|-------|------|----------|
| `ChatCommon` | Sınıf kütüphanesi | Sunucu ve istemcinin ortak kullandığı mesaj sınıfları |
| `ChatServer` | Windows Forms | Sohbet sunucusu |
| `ChatClient` | Windows Forms | Sohbet istemcisi |

| Dosya | Sorumluluk |
|-------|------------|
| `ChatCommon/MessageType.cs` | Mesaj türleri: `Join`, `Text`, `Private`, `UserList`, `System`, `Error`, `Leave` |
| `ChatCommon/ChatMessage.cs` | Tek bir mesaj: tür, gönderen, alıcı, metin, zaman; ekrandaki görünümü (`ToString`) |
| `ChatCommon/MessageProtocol.cs` | Mesajı tek satır JSON'a çevirme ve geri okuma |
| `ChatCommon/MessageStream.cs` | Bir TCP bağlantısı üzerinden mesaj okuma (`ReadAsync`) ve gönderme (`SendAsync`) |
| `ChatServer/TcpChatServer.cs` | Portu dinler, istemcileri kabul eder, mesajları dağıtır, kullanıcı adını kontrol eder |
| `ChatServer/ConnectedClient.cs` | Sunucuya bağlı bir istemci: kullanıcı adı, adres, bağlanma zamanı |
| `ChatServer/ServerForm.cs` | Sunucu arayüzü: Başlat/Durdur, kayıt listesi, bağlı istemciler |
| `ChatClient/ChatConnection.cs` | İstemcinin bağlantısı: bağlan, mesaj gönder, dinle, bağlantıyı kes |
| `ChatClient/ChatHistoryWriter.cs` | Mesaj geçmişini `.txt` dosyasına yazar |
| `ChatClient/ClientForm.cs` | İstemci arayüzü: bağlantı bilgileri, mesaj listesi, çevrimiçi kullanıcılar |

## Temel Özellikler

- Sunucu seçilen portta (varsayılan **5000**) **Başlat / Durdur** ile çalıştırılır
- İstemci sunucu adresi, port ve **kullanıcı adı** ile bağlanır
- **Bağlan**, **Mesaj Gönder** (buton veya Enter) ve **Bağlantıyı Kes** işlevleri
- Mesajlar **zaman bilgisiyle** gösterilir: `[14:05:12] Ali: merhaba`
- **Birden fazla istemci** aynı sohbete katılabilir; katılma/ayrılma herkese bildirilir
- Sunucuda bağlı istemcilerin **kullanıcı adı, IP:port ve bağlanma saati** listelenir
- İstemcide **çevrimiçi kullanıcılar** listesi
- **Özel mesaj:** "Alıcı" listesinden bir kişi seçilirse mesaj yalnızca ona gider
- **Mesaj geçmişini kaydetme:** "Geçmişi Kaydet" ile `.txt` dosyasına
- Bağlantı durumu renkli etiketle gösterilir (● BAĞLI / ● BAĞLANIYOR... / ● BAĞLI DEĞİL)

### Hata Yönetimi

- Sunucu kapalıysa veya adres yanlışsa uygulama kapanmaz, **anlaşılır bir hata mesajı** gösterilir
- Bağlanma denemesi **5 saniyede** cevap gelmezse iptal edilir (zaman aşımı)
- Aynı kullanıcı adıyla ikinci kez bağlanılamaz; boş ad kabul edilmez
- Bağlantı koparsa (ör. sunucu durdurulursa) istemci bunu fark eder ve kullanıcıya bildirir
- Port kullanımdaysa sunucu başlatılamaz ve uyarı verir
- Dosya kaydedilemezse hata mesajı gösterilir

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows ve [.NET 8 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2022).

**Komut satırı ile** (proje klasöründe, iki ayrı terminalde):
```bash
dotnet run --project ChatServer
dotnet run --project ChatClient
```
Birden fazla istemci açmak için `ChatClient` komutunu başka terminallerde tekrar çalıştırın.

**Visual Studio ile:**
1. `ChatApp.sln` dosyasını açın.
2. Çözüme sağ tıklayın → **Configure Startup Projects** → **Multiple startup projects** ile
   `ChatServer` ve `ChatClient` projelerini **Start** yapın.
3. **F5** ile çalıştırın.

**Kullanım:**
1. Sunucu penceresinde **Başlat**'a basın.
2. İstemcide kullanıcı adını yazıp **Bağlan**'a basın (aynı bilgisayarda sunucu adresi `127.0.0.1`).
3. Aynı yerel ağdaki başka bir bilgisayardan bağlanmak için sunucu bilgisayarın IP adresini yazın
   (Windows Güvenlik Duvarı izin isteyebilir).

## Ekran Görüntüleri

**Sunucu: kayıtlar ve bağlı istemciler**
![Sunucu](screenshots/1_sunucu.png)

**İstemci (Ali): mesajlar ve özel mesaj**
![İstemci Ali](screenshots/2_istemci_ali.png)

**İstemci (Ayşe)**
![İstemci Ayşe](screenshots/3_istemci_ayse.png)

## Bilinen Sınırlamalar

- Windows Forms kullandığı için yalnızca **Windows**'ta çalışır.
- Tek bir sohbet odası vardır; mesajlar şifrelenmez (yalnızca ders amaçlı, yerel ağ için).
- Sunucu mesajları saklamaz; sonradan bağlanan kullanıcı önceki mesajları göremez.
- Mesaj geçmişi yalnızca kullanıcı **Geçmişi Kaydet** dediğinde dosyaya yazılır.

## Öğrenci

- **Ad Soyad:** Emirhan LEVENTER
- **Öğrenci No:** 250542004
