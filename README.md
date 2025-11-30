# VendorRisk – Kurulum ve Çalıştırma Rehberi

## Gereksinimler
- .NET 8 SDK
- Docker ve Docker Compose

## Hızlı Başlangıç (Docker Compose)
1. Depoyu klonlayın ve kök dizine geçin:
   ```bash
   git clone https://github.com/melihcantosun/VendorRiskScoringApp.git
   cd VendorRisk
   ```
2. Docker servislerini başlatın (API + Postgres + Elasticsearch + Kibana + Redis):
   ```bash
   docker-compose up --build
   ```
   - API: http://localhost:5180
   - PostgreSQL: localhost:5432 (kullanıcı/parola: postgres/postgres, DB: vendorrisk_db)
   - Elasticsearch: http://localhost:9200
- Kibana: http://localhost:5601
- Redis: localhost:6379

3. Geliştirme ortamı connection string’leri (varsayılan):
   - `src/VendorRisk.Api/appsettings.Development.json`
     ```json
     "ConnectionStrings": {
       "VendorDb": "Host=localhost;Port=5432;Database=vendor_risk;Username=postgres;Password=postgres",
       "Redis": "localhost:6379"
     }
     ```
   Docker Compose içindeki API servisi, environment ile Postgres ve Redis adreslerini `postgres` / `redis` host isimleriyle alır.

## Veritabanı ve Migration
- API `Development` ortamında açılırken otomatik olarak EF Core migration’larını çalıştırır ve örnek veriyi seed eder (bkz. `Program.cs` ve `DatabaseSeeder`).
- Manuel migration eklemek isterseniz:
  ```bash
  dotnet ef migrations add <Name> -p src/VendorRisk.Infrastructure -s src/VendorRisk.Api
  dotnet ef database update -p src/VendorRisk.Infrastructure -s src/VendorRisk.Api
  ```
  (EF CLI için `dotnet tool install --global dotnet-ef` gerekebilir.)

## Uygulamayı Yerelde Çalıştırma (Docker olmadan)
1. Postgres ve Redis’i yerelde çalıştırın (veya connection string’leri kendi ortamınıza göre güncelleyin).
2. API’yi başlatın:
   ```bash
   cd src/VendorRisk.Api
  dotnet run
  ```
   API `http://localhost:5180` üzerinde açılır.

## Mimari ve Özellikler
- Katmanlar: Domain (kurallar, risk motoru), Application (CQRS, cache), Infrastructure (EF Core, Redis, Serilog), Api (MediatR + FluentValidation).
- Risk motoru: Kural bazlı, ağırlıklı formül `0.4*financial + 0.3*operational + 0.3*((security+compliance)/2)`, similarity boost (max +30%).
- Kurallar: Finansal (düşük/strong health), Operasyonel (SLA drop, major incident), Güvenlik/Compliance (ISO27001 eksik, failed pentest, expired privacy policy, expired contract).
- Similarity Matrix: `RiskSimilarity/Data/RiskFactorMatrix.json`, açıklamalar ve similarity boost için kullanılır.
- Cache: Redis; Vendor DTO (5 dk), Risk history (15 dk); update/risk evaluate sonrası invalidation.
- Logging: Serilog (console + Elasticsearch), CorrelationId middleware, request logging enrichment, structured exception logları.
- Seeding: `Persistence/Seed/SampleVendorData.json` otomatik yüklenir (Development).

## Sağlanan Servisler ve Logging
- Serilog logları konsola ve Elasticsearch’e gönderilir. Kibana ile logları görselleştirebilirsiniz.
- CorrelationId middleware (X-Correlation-ID) ve request logging diagnostic alanları devrededir.

## Önemli Portlar
- API: 5180
- PostgreSQL: 5432
- Elasticsearch: 9200
- Kibana: 5601
- Redis: 6379

## Testler
Tüm birim ve entegrasyon testlerini çalıştırmak için:
```bash
dotnet test
```

## Özet API Uçları
- `POST /api/vendors` – Vendor oluştur
- `GET /api/vendors/{id}` – Vendor detay (5 dk TTL cache)
- `PUT /api/vendors/{id}` – Vendor güncelle (cache invalidation)
- `POST /api/vendors/{id}/risk/assess` – Risk hesapla ve kaydet (cache invalidation)
- `GET /api/vendors/{id}/risk` – Son risk
- `GET /api/vendors/{id}/risk-history` – Risk geçmişi (15 dk TTL cache)
- `GET /api/vendors` – Vendor listesi

### Örnek İstek/Response
**Vendor oluşturma**
```http
POST /api/vendors
{
  "name": "TechPlus Solutions",
  "financialHealth": 78,
  "slaUptime": 93,
  "majorIncidentsLast12M": 1,
  "securityCerts": ["ISO27001"],
  "contractValid": true,
  "privacyPolicyValid": false,
  "pentestReportValid": true
}
```

**Risk değerlendirme**
```http
POST /api/vendors/1/risk/assess
```
Örnek çıktı:
```json
{
  "success": true,
  "value": {
    "vendorId": 1,
    "score": 0.78,
    "level": "High",
    "dimensions": [
      { "dimension": "Financial", "score": 0.6, "level": "High", "reasons": ["Financial health below 50."] }
    ],
    "similarityReasons": [
      "missingISO27001 correlates with: weakAccessControl, noEncryptionPolicy, failedAudit"
    ]
  }
}
```

## Kullanım ve Beklenen Davranış
- Risk hesaplama akışı: Vendor profili kurallar üzerinden puanlanır, boyut skorları ağırlıklandırılır, similarity eşleşmeleri toplam skoru en fazla %30 artırabilir, sonuç 0-1 aralığında normalizasyonla verilir (Low/Medium/High/Critical).
- Swagger: `http://localhost:5180/swagger` (Development) üzerinden uçları deneyebilirsiniz.
- Sağlık/log: Container loglarında Serilog çıktıları, Elasticsearch/Kibana ile JSON log sorguları yapılabilir; X-Correlation-ID header’ı istek/yanıt ve loglarda taşınır.

## Sorun Giderme
- **“relation ... already exists” migration hatası**: Kalıcı Postgres volume eski şemayla doluysa `docker-compose down -v` ile volume’ı temizleyip yeniden `up --build` çalıştırın.
- **Seed çalışmadı mı?** API loglarında “Sample vendor data seeded.” mesajını kontrol edin. Postgres’e bağlanıp `select count(*) from "Vendors";` ile doğrulayın.
- **Redis bağlantı hatası**: Docker’da Redis servisi ayakta mı? `docker ps` ile kontrol edin, gerekirse `ConnectionStrings:Redis` ayarını gözden geçirin.
- **Elasticsearch health**: Compose healthcheck ekli; yine de `curl http://localhost:9200/_cluster/health` ile doğrulayın.

Bu adımları takip ederek projeyi baştan sorunsuz ayağa kaldırabilirsiniz. Sorun yaşarsanız bağlantı string’lerini ve Docker servislerinin sağlık durumunu kontrol edin.
