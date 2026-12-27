# VelouraBeauty 💄

VelouraBeauty, makyaj ürünlerini ve makyaj rehberlerini tek yerde topladığım bir web uygulaması. ASP.NET Core MVC ve Entity Framework Core öğrenirken geliştirdim. Amacım ekleme, listeleme, güncelleme ve silme (CRUD) işlemlerini gerçek bir senaryo üzerinde uygulamaktı.

## Neler var?

- **Ana sayfa:** Tanıtım görseli, ürün kartları, ürün tablosu ve rehber kartları
- **Makyaj ürünleri:** Ad, marka, renk, tür, açıklama, fiyat ve görsel bilgisiyle ürün yönetimi
- **Makyaj rehberleri:** Başlık, açıklama, uygulama adımları ve görselle rehber yönetimi
- **Görsel yükleme:** JPG, JPEG, PNG ve WEBP
- **Form doğrulama:** Zorunlu alan, uzunluk ve karakter kontrolleri
- **Diğer sayfalar:** Bilgi, Hakkımızda ve İletişim

## Kullandığım teknolojiler

- C# / ASP.NET Core MVC (.NET 10)
- Entity Framework Core 10 (Code First ve Migrations)
- SQL Server Express
- Razor, Bootstrap, HTML, CSS ve JavaScript

## Proje yapısı

```text
VelouraBeauty/
├── Controllers/    # Home, MakeupProduct, MakeupTutorial
├── Data/           # AppDbContext
├── Migrations/     # Veritabanı değişiklik geçmişi
├── Models/         # MakeupProduct, MakeupTutorial
├── ViewModels/     # Ana sayfa modeli
├── Views/          # Razor sayfaları
├── wwwroot/        # CSS, JS ve görseller
└── Program.cs
```

## Kurulum

Gerekenler: .NET 10 SDK ve SQL Server Express.

```bash
git clone https://github.com/elf03/VelouraBeauty.git
cd VelouraBeauty/VelouraBeauty
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run --launch-profile http
```

Ardından http://localhost:5022 adresini açın.

Bağlantı cümlesi `appsettings.json` içindedir ve `.\SQLEXPRESS` sunucusunu kullanır. Farklı bir SQL Server kullanıyorsanız burayı değiştirin.

## Bilinen sorunlar

- Ürün ekleme ve düzenleme formu kaydetmiyor: `MakeupProduct.cs` içinde `Renk` alanına ait doğrulama kuralları `ImagePath` alanının üzerinde kalmış.
- `Kategori` migration'ı duruyor ama modelde bu alan yok. Bu uyumsuzluk `dotnet ef database update` adımında hata verebilir.
- Ürün listelerindeki "Renk" düğmesinin karşılığı olan bir action yok.
- İletişim formu henüz mesaj göndermiyor.
- Kullanıcı girişi olmadığı için herkes içerik ekleyip silebiliyor.

## Yapmak istediklerim

- Yukarıdaki hataları düzeltmek
- Kullanıcı girişi ve yönetici yetkisi eklemek
- Ürünlerde arama ve filtreleme
- Yüklenen görseller için boyut sınırı
