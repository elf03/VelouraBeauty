# VelouraBeauty

## Proje Hakkında

VelouraBeauty, ASP.NET Core MVC kullanılarak geliştirdiğim makyaj ürünleri ve makyaj rehberleri web projesidir. Bu projeyi geliştirirken C#, MVC mimarisi, Entity Framework Core ve SQL Server kullanarak web uygulaması geliştirme konusundaki bilgilerimi uygulamaya dökmeyi amaçladım.

Uygulama üzerinden makyaj ürünleri görüntülenebilir, yeni ürün eklenebilir, mevcut ürünler düzenlenebilir veya silinebilir. Ayrıca makyaj rehberleri de listelenebilir ve yönetilebilir.

## Projenin Amacı

Bu projedeki amacım, temel web programlama bilgilerini kullanarak veritabanı bağlantısı olan, kullanıcı etkileşimi sağlayan ve yönetilebilir bir web uygulaması geliştirmektir. Geliştirme sürecinde MVC yapısını, verilerin modellenmesini, form işlemlerini ve veritabanı işlemlerini öğrenerek pekiştirdim.

## Kullanılan Teknolojiler

- **C#** – Uygulamanın sunucu tarafı programlama dili
- **ASP.NET Core MVC (.NET 10)** – Web uygulamasının geliştirilmesi
- **Entity Framework Core 10** – Veritabanı işlemleri ve ORM
- **SQL Server Express** – Verilerin saklanması
- **Razor** – Dinamik sayfaların oluşturulması
- **HTML ve CSS** – Sayfa yapısı ve tasarımı
- **Bootstrap** – Responsive arayüz bileşenleri
- **JavaScript** – Sayfa üzerindeki etkileşimler

## Uygulama Özellikleri

### Makyaj Ürünleri
- Ürün ekleme, listeleme, detay görüntüleme, düzenleme ve silme (CRUD)
- Ürün adı, marka, renk, ürün türü, açıklama ve fiyat bilgilerinin tutulması
- Ürün görseli yükleme
- Form alanlarında zorunluluk, uzunluk ve karakter doğrulaması

### Makyaj Rehberleri
- Makyaj rehberlerini listeleme ve görüntüleme
- Rehber başlığı, açıklaması, uygulama adımları ve görsel bilgilerinin tutulması
- Rehber içeriklerini ekleme, düzenleme ve silme

### Diğer Özellikler
- Ana sayfa ve tanıtım alanı
- Hakkımızda, bilgi ve iletişim sayfaları
- Farklı ekran boyutlarına uyumlu arayüz

## Proje Yapısı

```text
VelouraBeauty/
├── Controllers/    # İstekleri karşılayan controller sınıfları
├── Data/           # Entity Framework veritabanı bağlamı
├── Migrations/     # Veritabanı migration dosyaları
├── Models/         # Ürün ve makyaj rehberi modelleri
├── ViewModels/     # Görünümlerde kullanılan modeller
├── Views/          # Razor sayfaları
├── wwwroot/        # CSS, JavaScript ve görsel dosyaları
└── Program.cs      # Uygulama başlangıç ve servis yapılandırmaları
```

## Kurulum ve Çalıştırma

Projeyi bilgisayarınızda çalıştırmak için aşağıdaki araçların yüklü olması gerekir:

- .NET 10 SDK
- SQL Server Express

### 1. Depoyu klonlayın

```bash
git clone https://github.com/elf03/VelouraBeauty.git
cd VelouraBeauty/VelouraBeauty
```

### 2. Bağımlılıkları yükleyin

```bash
dotnet restore
```

### 3. Entity Framework Core aracını yükleyin

Aracınız yüklü değilse:

```bash
dotnet tool install --global dotnet-ef
```

### 4. Veritabanını oluşturun veya güncelleyin

```bash
dotnet ef database update
```

### 5. Projeyi çalıştırın

```bash
dotnet run
```

Uygulamanın çalıştığı adres terminal ekranında görüntülenir. Bu adresi tarayıcıda açarak projeyi kullanabilirsiniz.

### Veritabanı Bağlantısı

Veritabanı bağlantı ayarı `appsettings.json` dosyasında yer alır. Mevcut yapılandırma SQL Server Express üzerindeki `SQLEXPRESS` örneğini kullanır. Kendi bilgisayarınızda farklı bir SQL Server örneği kullanıyorsanız bağlantı bilgisini güncellemeniz gerekir.

## Güvenlik ve Geliştirme Notları

Bilişim Güvenliği öğrencisi olarak uygulama geliştirirken güvenlik kontrollerinin de önemli olduğunu dikkate aldım. Projede form alanları için sunucu tarafında veri doğrulaması bulunmaktadır. Görsel yükleme işleminde de kabul edilen dosya uzantıları sınırlandırılmıştır.

Bununla birlikte bu proje eğitim ve geliştirme amaçlıdır; üretim ortamında kullanıma hazır bir güvenlik altyapısı olarak değerlendirilmemelidir. Mevcut sürümde kullanıcı girişi ve rol bazlı yetkilendirme bulunmadığı için yönetim işlemleri herkese açıktır. Gerçek bir kullanım senaryosunda kimlik doğrulama ve yetkilendirme eklenmeli, dosya yüklemelerinde dosya boyutu ve gerçek dosya türü kontrol edilmeli, CSRF ve diğer web güvenliği risklerine karşı kontroller gözden geçirilmelidir. Veritabanı bağlantı bilgileri de kaynak kodunda paylaşılmamalı; güvenli yapılandırma yöntemleriyle saklanmalıdır.

## Öğrendiklerim

Bu projeyi geliştirirken MVC mimarisinin çalışma mantığını, Controller-Model-View ilişkisini, Entity Framework Core ile veritabanı işlemlerini, migration kullanımını ve ASP.NET Core üzerinde form doğrulama süreçlerini uygulamalı olarak deneyimledim. Ayrıca dosya yükleme ve web uygulamalarında temel güvenlik kontrollerinin neden gerekli olduğunu daha iyi anladım.

## Geliştirmeyi Planladığım Alanlar

- Kullanıcı girişi ve rol bazlı yetkilendirme eklemek
- Ürün arama ve filtreleme özelliklerini geliştirmek
- Görsel yükleme işlemlerine dosya boyutu ve içerik kontrolleri eklemek
- İletişim formunu aktif olarak mesaj gönderecek şekilde geliştirmek
- Uygulamanın güvenlik kontrollerini genişletmek
