# YMH219-ChatApp

Windows Forms ile yapılmış basit bir sohbet uygulaması. Bir sunucu ve ona bağlanan istemcilerden oluşuyor. İstemciler kullanıcı adıyla sunucuya bağlanıyor, gönderilen mesaj sunucu üzerinden diğer bağlı istemcilere iletiliyor. Her mesaj gönderen adı ve saatiyle gösteriliyor.

Bağlantı TCP ile kuruluyor (`TcpListener`, `TcpClient`). Uygulama aynı bilgisayarda ya da aynı yerel ağdaki bilgisayarlar arasında çalışacak şekilde hazırlandı, mesajlar kaydedilmiyor.

YMH219 Nesne Tabanlı Programlama dersi ödevi olarak hazırlandı.

## Kullanılan Teknolojiler

- C#
- .NET 8 (Windows Forms)
- Visual Studio 2022
- System.Net.Sockets (`TcpListener`, `TcpClient`)
- NuGet paketi kullanılmadı.

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/cernline/YMH219-ChatApp.git
   ```
2. `ChatApp.sln` dosyasını Visual Studio ile açın.
3. Önce ChatServer projesini çalıştırın ve **Sunucuyu Başlat** butonuna basın (varsayılan port 5000).
4. ChatClient projesini birden fazla kez çalıştırın. Her istemcide kullanıcı adı girip **Bağlan** butonuna basın.

Komut satırından çalıştırmak için (.NET 8 SDK gerekli, her komut ayrı pencerede):
```
cd YMH219-ChatApp
dotnet run --project ChatServer
dotnet run --project ChatClient
```

Farklı bilgisayardan bağlanmak için istemcide sunucu adresi olarak sunucunun yerel IP adresi yazılmalı. Windows Güvenlik Duvarı ilk çalıştırmada izin isteyebilir.

## Özellikler

- Sunucu seçilen portta bağlantı bekliyor, Başlat/Durdur butonu ile açılıp kapatılıyor
- İstemci sunucu adresi, port ve kullanıcı adı ile bağlanıyor
- Sunucuda bağlı istemciler adı, adresi ve bağlanma saatiyle listeleniyor
- Gönderilen mesaj sunucuda gösteriliyor ve diğer bağlı istemcilere iletiliyor
- Mesajlar `[saat] gönderen: mesaj` biçiminde gösteriliyor
- Bağlantıyı Kes butonu ile istemci sunucudan ayrılıyor, sunucu listesinden de çıkarılıyor
- Sunucuya bağlanılamazsa, sunucu kapanırsa ya da mesaj gönderilemezse kullanıcıya uyarı gösteriliyor
- Enter tuşu ile mesaj gönderilebiliyor

Mesajlar satır satır gönderiliyor. İstemci bağlanınca ilk satırda kullanıcı adını yolluyor, sonraki her satır `gönderen|saat|mesaj` biçiminde bir mesaj oluyor.

Sınıflar:

| Sınıf | Görevi |
|---|---|
| `ChatMessage` | Mesajın göndereni, metni ve saati; satıra çevirme ve satırdan okuma. İki projede ortak kullanılıyor (`Ortak` klasörü) |
| `BagliIstemci` | Sunucuya bağlı bir istemcinin bağlantısı, adı, adresi ve bağlanma saati |
| `Form1` (ChatServer) | Sunucuyu başlatma/durdurma, bağlantıları kabul etme, mesajları diğer istemcilere iletme |
| `Form1` (ChatClient) | Sunucuya bağlanma, mesaj gönderme ve gelen mesajları gösterme, bağlantıyı kesme |

## Ekran Görüntüleri

Program ilk açıldığında sunucu ve istemci:

![Sunucu](<screenshots/Sunucu 2.png>)

![İstemci](<screenshots/İstemci Deneme.png>)

Sunucu, iki istemci bağlıyken:

![Sunucu iki istemci](<screenshots/Deneme (3).png>)

![İstemci bağlı](<screenshots/Deneme (1).png>)

Sunucu ve üç istemci birlikte:

![Ekranlar birlikte](<screenshots/Ekranlar birlikte.png>)

Sunucu kapatıldığında istemcide:

![Bağlantı koptu](<screenshots/Deneme (2).png>)

## Bilinen Sınırlamalar

- Mesajlar kaydedilmiyor, program kapanınca siliniyor. Sonradan bağlanan istemci önceki mesajları görmüyor.
- Aynı kullanıcı adıyla birden fazla istemci bağlanabiliyor.
- Kullanıcı adında `|` karakteri kullanılamıyor. Mesaj metninde kullanılabiliyor.
- Özel mesaj (sadece bir kişiye) gönderme yok, mesajlar herkese gidiyor.
- Bağlantı şifrelenmiyor, sadece yerel ağda kullanım için düşünüldü.
- Sunucunun port numarası çalışırken değiştirilemiyor, önce durdurmak gerekiyor.

## Geliştirici

Ceren Çam – 250541073
