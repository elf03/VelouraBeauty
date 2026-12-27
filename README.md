# VelouraBeauty

VelouraBeauty, makyaj ürünlerini ve makyaj rehberlerini tek yerde sunan bir web uygulamasıdır. ASP.NET Core MVC ve Entity Framework Core kullanılarak geliştirilmiştir. Uygulama; ürün ve rehber içeriklerinin eklenmesi, listelenmesi, görüntülenmesi, güncellenmesi ve silinmesi işlemlerini destekler.

## Özellikler

- **Ana sayfa:** Tanıtım alanı, ürün kartları ve makyaj rehberleri
- **Makyaj ürünleri:** Ürün adı, marka, renk, ürün türü, açıklama, fiyat ve görsel bilgileriyle CRUD işlemleri
- **Makyaj rehberleri:** Başlık, açıklama, uygulama adımları ve görsel bilgileriyle CRUD işlemleri
- **Görsel yükleme:** JPG, JPEG, PNG ve WEBP dosyaları
- **Form doğrulama:** Zorunlu alan, uzunluk ve karakter kontrolleri
- **Diğer sayfalar:** Bilgi, Hakkımızda ve İletişim

## Kullanılan teknolojiler

- C# ve ASP.NET Core MVC (.NET 10)
- Entity Framework Core 10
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
├── wwwroot/        # CSS, JavaScript ve görseller
└── Program.cs
```

## Kurulum

Gerekenler: .NET 10 SDK ve SQL Server Express.

Projeyi klonlayın:

```bash
git clone https://github.com/elf03/VelouraBeauty.git
cd VelouraBeauty/VelouraBeauty
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run --launch-profile http
```

Uygulama başlatıldıktan sonra terminalde belirtilen yerel adresi tarayıcıda açın.

Veritabanı bağlantı ayarı `appsettings.json` dosyasındadır. Varsayılan yapılandırma `.\SQLEXPRESS` SQL Server örneğini kullanır. Farklı bir SQL Server kullanıyorsanız bağlantı cümlesini kendi ortamınıza göre düzenleyin.

## Proje hakkında

Ürünlerde renk bilgisi ürün alanı olarak tutulur. Ayrı bir kategori alanı kullanılmamaktadır. İletişim formu henüz mesaj gönderme işlevine sahip değildir. Kullanıcı girişi ve yönetici yetkilendirmesi bulunmadığından yönetim işlemleri herkese açıktır.

## Geliştirmek için sonraki adımlar

- Kullanıcı girişi ve yönetici yetkilendirmesi eklemek
- Ürünlerde arama ve filtreleme geliştirmek
- Yüklenen görseller için dosya boyutu sınırı belirlemek
- İletişim formunu mesaj gönderir hâle getirmek
