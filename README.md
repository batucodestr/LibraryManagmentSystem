# Library Management System

.NET 10 ve ASP.NET Core kullanılarak geliştirilmiş kütüphane yönetim sistemi API'sidir. Uygulama; kitap, yazar, kategori ve üye kayıtlarının yönetilmesini sağlar.

## Teknolojiler

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- Microsoft SQL Server / LocalDB
- Swagger / OpenAPI
- C# nullable reference types

## Proje Yapısı

- `Controllers` — HTTP API uç noktaları
- `Services` — uygulama iş mantığı
- `Models` — Entity Framework Core modelleri
- `DTOs` — İstek ve cevap modelleri
- `Data` — `LibraryDBContext` ve veritabanı yapılandırması
- `Migrations` — Entity Framework Core migration dosyaları
- `Middleware` — merkezi hata yönetimi
- `Exceptions` — uygulamaya özel istisnalar

## Yönetilen Varlıklar

- Kitaplar
- Yazarlar
- Kategoriler
- Üyeler
- Kitap-üye ödünç ilişkileri

## Gereksinimler

- .NET 10 SDK
- SQL Server veya SQL Server LocalDB
- Visual Studio 2026 ya da .NET CLI

## Yapılandırma

Varsayılan veritabanı bağlantısı `LibraryManagmentSystem/appsettings.json` dosyasında bulunur:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Kendi ortamınızda bağlantı bilgisini değiştirmek için `appsettings.Development.json` dosyasını veya kullanıcı gizli ayarlarını kullanmanız önerilir.

## Kurulum ve Çalıştırma

Repository'yi klonladıktan sonra proje dizininde aşağıdaki komutları çalıştırın:

```powershell
dotnet restore
dotnet ef database update
dotnet run --project .\LibraryManagmentSystem\LibraryManagmentSystem.csproj
```

Uygulama çalıştırıldıktan sonra terminalde gösterilen HTTPS adresi üzerinden API'ye erişilebilir.

## Swagger / OpenAPI

Swagger arayüzü yalnızca Development ortamında etkinleştirilir. Uygulamayı Development ortamında çalıştırmak için:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project .\LibraryManagmentSystem\LibraryManagmentSystem.csproj
```

Ardından Swagger arayüzünü aşağıdaki adresten açabilirsiniz:

```text
https://localhost:<port>/swagger
```

OpenAPI belgesi ise şu uç noktadan sunulur:

```text
https://localhost:<port>/openapi/v1.json
```

## API Uç Noktaları

Controller'lar aşağıdaki temel CRUD rotalarını sunar:

- `GET /api/Authors`
- `GET /api/Authors/{id}`
- `POST /api/Authors`
- `PUT /api/Authors/{id}`
- `DELETE /api/Authors/{id}`
- `GET /api/Books`
- `GET /api/Books/{id}`
- `POST /api/Books`
- `PUT /api/Books/{id}`
- `DELETE /api/Books/{id}`
- `GET /api/Category`
- `GET /api/Category/{id}`
- `POST /api/Category`
- `PUT /api/Category/{id}`
- `DELETE /api/Category/{id}`
- `GET /api/Member`
- `GET /api/Member/{id}`
- `POST /api/Member`
- `PUT /api/Member/{id}`
- `DELETE /api/Member/{id}`
- `GET /api/Loans` — tüm ödünç kayıtlarını listeler
- `GET /api/Loans/member/{memberId}` — belirli bir üyenin ödünç kayıtlarını listeler
- `GET /api/Loans/overdue` — iade tarihi geçmiş aktif ödünçleri listeler
- `POST /api/Loans` — kitap ödünç verme işlemi gerçekleştirir
- `POST /api/Loans/{id}/return` — ödünç alınan kitabı iade alır

Kesin istek gövdeleri ve cevap modelleri için Swagger/OpenAPI tanımını kullanabilirsiniz.

## Veritabanı Migration İşlemleri

Yeni bir migration oluşturmak için:

```powershell
dotnet ef migrations add MigrationName --project .\LibraryManagmentSystem\LibraryManagmentSystem.csproj
```

Migration'ları veritabanına uygulamak için:

```powershell
dotnet ef database update --project .\LibraryManagmentSystem\LibraryManagmentSystem.csproj
```

## Hata Yönetimi

`ExceptionMiddleware`, aşağıdaki hata türlerini merkezi olarak işler:

- `KeyNotFoundException` — HTTP 404
- `BusinessException` — HTTP 400
- Diğer beklenmeyen hatalar — HTTP 500

## Yetkilendirme Notu

Bu proje bir **yönetim paneli** olarak tasarlanmıştır. Bu nedenle rol bazlı yetkilendirme uygulanmamıştır.
