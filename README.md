# Bitki Hastalık Takip Sistemi

Bu proje, bitki hastalık vakalarının API tabanlı olarak kayıt altına alınmasını ve web arayüzü üzerinden yönetilmesini sağlayan bir ASP.NET Core uygulamasıdır.

Proje iki ayrı katmandan oluşmaktadır:

- **BitkiHastalikTakip.Api**: SQL Server ile haberleşen Web API katmanı
- **BitkiHastalikTakip.Web**: Kullanıcı arayüzünü sağlayan MVC Web katmanı

Web arayüzü, veritabanına doğrudan bağlanmaz. Tüm verileri `HttpClient` aracılığıyla API endpointlerinden çeker.

## Kullanılan Teknolojiler

- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- Bootstrap
- JavaScript Fetch API
- Chart.js
- Session Management

## Temel Özellikler

- Kullanıcı giriş ekranı
- Session tabanlı oturum kontrolü
- Dashboard ekranı
- Hastalık vaka listeleme
- Yeni vaka ekleme
- Vaka detay raporu
- Vaka güncelleme
- Vaka silme
- Bitki-hastalık ilişki haritası
- Seçilen bitkiye göre dinamik hastalık dropdown'ı
- Swagger üzerinden API testleri
- Web → API → SQL Server katmanlı mimari

## Veritabanı Yapısı

Projede üç temel tablo bulunmaktadır:

### Bitkiler

Bitki türlerini tutar.

Örnek:

- Buğday
- Domates
- Mısır
- Biber
- Patates

### Hastaliklar

Her hastalık bir bitkiye bağlıdır.

Örnek:

- Sarı Pas → Buğday
- Septoria → Buğday
- Erken Yanıklık → Domates
- Mildiyö → Patates

### DiseaseCases

Hastalık vaka kayıtlarını tutar.

Alanlar:

- BitkiId
- HastalikId
- SymptomDescription
- RiskLevel
- Location
- RecommendedAction
- AiConfidence
- CreatedDate

## API Endpointleri

### Bitkiler

- `GET /api/Bitkiler`
- `POST /api/Bitkiler`
- `GET /api/Bitkiler/{id}`

### Hastaliklar

- `GET /api/Hastaliklar`
- `POST /api/Hastaliklar`
- `GET /api/Hastaliklar/{id}`
- `GET /api/Hastaliklar/bitkiye-gore/{bitkiId}`

### DiseaseCases

- `GET /api/DiseaseCases`
- `POST /api/DiseaseCases`
- `GET /api/DiseaseCases/{id}`
- `PUT /api/DiseaseCases/{id}`
- `DELETE /api/DiseaseCases/{id}`

## Proje Mimarisi

Sistem katmanlı mimariyle geliştirilmiştir.

```text
SQL Server
    ↓
BitkiHastalikTakip.Api
    ↓
BitkiHastalikTakip.Web