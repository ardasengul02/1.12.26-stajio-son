# Stajio

Stajio, öğrencilerin staj ilanlarını görüntüleyip başvuru yapabildiği; işletmelerin ilan yayınlayıp başvuruları yönetebildiği bir masaüstü uygulamasıdır.

## Özellikler

- Öğrenci ve işletme hesabı oluşturma ve giriş yapma
- Öğrenciler için staj ilanlarını görüntüleme ve başvuru gönderme
- Başvuruların durumunu takip etme ve bildirimleri görüntüleme
- İşletmeler için ilan yayınlama ve başvuruları değerlendirme
- Yönetici panelinden ilanları görüntüleme ve yayından kaldırma
- E-posta ile şifre sıfırlama

## Kullanılan teknolojiler

- C# ve .NET 10
- Windows Forms
- MySQL
- MySql.Data
- BCrypt.Net-Next

## Gereksinimler

- Windows
- .NET 10 SDK
- MySQL Server

## Kurulum ve çalıştırma

1. Projeyi bilgisayarına indir veya klonla.
2. MySQL Server’ı başlat ve `stajio` adında bir veritabanı oluştur.
3. Veritabanı bağlantı ayarlarını ortam değişkenleri olarak tanımla:

   - `STAJIO_DB_SERVER` — MySQL sunucu adresi
   - `STAJIO_DB_PORT` — MySQL portu (varsayılan: `3306`)
   - `STAJIO_DB_NAME` — veritabanı adı (varsayılan: `stajio`)
   - `STAJIO_DB_USER` — MySQL kullanıcı adı
   - `STAJIO_DB_PASSWORD` — MySQL şifresi

4. Projenin ana klasöründe terminal açıp uygulamayı çalıştır:

   ```powershell
   dotnet run --project stajio/stajio/stajio.csproj


   İlan ve başvuru tabloları uygulama tarafından gerektiğinde oluşturulur. Kullanıcı hesabı tablolarının veritabanında önceden bulunması gerekir.
E-posta ile şifre sıfırlama
Şifre sıfırlama e-postalarının gönderilebilmesi için SMTP ayarlarını da tanımla:
- STAJIO_SMTP_HOST
- STAJIO_SMTP_PORT (varsayılan: 587)
- STAJIO_SMTP_USER
- STAJIO_SMTP_PASSWORD
- STAJIO_SMTP_FROM
Bu ayarlar yapılmazsa e-posta gönderimi kullanılamaz.
