# 🍰 Pastane Analitik ve Tahminleme Sistemi

Maltepe'deki pastaneniz için geliştirilmiş kapsamlı bir satış analitiği ve tahminleme sistemi.

## 🎯 Özellikler

### 📊 Analitik
- **Günlük Satış Analizi**: Hangi günlerde daha çok satış yapılıyor?
- **Aylık Trendler**: Ayın hangi dönemlerinde pasta siparişleri artıyor?
- **Mevsimsel Analiz**: Hangi mevsimde hangi ürünler daha çok satılıyor?
- **Saatlik Dağılım**: Günün hangi saatlerinde satış yoğunluğu var?
- **Ürün Performansı**: En çok satan ürünler hangileri?

### 🔮 Tahminleme (ML.NET Time Series)
- **Ürün Bazlı Tahmin**: Her ürün için gelecek satış tahminleri
- **Günlük Satış Tahmini**: Genel günlük satış tahminleri
- **Malzeme İhtiyaç Tahmini**: 2026'nın ilk 3 ayında ne kadar çikolata, tereyağı, krema gerekecek?
- **Stok Planlama**: Tahminlere göre stok ihtiyaçları

### 👥 Müşteri Segmentasyonu
- **Sadakat Skorları**: Her müşteri için 0-100 arası sadakat skoru
- **Segmentasyon**: Bronze, Silver, Gold, Platinum segmentleri
- **Müşteri Analizi**: Segment bazlı müşteri dağılımı

## 🚀 Kurulum

### Gereksinimler
- .NET 8.0 SDK
- Visual Studio 2022 veya VS Code

### Adımlar

1. Projeyi klonlayın:
```bash
git clone https://github.com/ebubekirdemirhan/PastaneAnalytics.git
cd PastaneAnalytics/PastaneAnalytics
```

2. Bağımlılıkları yükleyin:
```bash
dotnet restore
```

3. Projeyi çalıştırın:
```bash
dotnet run
```

4. Swagger UI'ya erişin:
```
https://localhost:5001/swagger
```

## 📡 Hızlı Başlangıç

### Analitik Sorularınızın Cevapları

**1. Hangi gün vişneli cheesecake daha çok satılıyor?**
```
GET /api/analytics/sales-by-day-of-week?productId=1
```

**2. 2026'nın ilk 3 ayında ne kadar malzeme gerekecek?**
```
GET /api/forecast/ingredients?startDate=2026-01-01&horizon=90
```

**3. Günlük ortalama satış adedi**
```
GET /api/analytics/average-daily-sales
```

## 🔧 Teknolojiler

- **Backend**: ASP.NET Core 8.0 (C#)
- **Veritabanı**: Entity Framework Core (In-Memory)
- **Tahminleme**: ML.NET Time Series Forecasting
- **API**: RESTful Web API
- **Dokümantasyon**: Swagger/OpenAPI

## 📝 Notlar

- Sistem başlatıldığında otomatik olarak 2025 yılı için örnek veri oluşturur
- In-Memory veritabanı kullanıldığı için uygulama kapatıldığında veriler silinir
- Production ortamı için gerçek bir veritabanı (SQL Server, PostgreSQL vb.) kullanılmalıdır

## 📄 Lisans

Bu proje eğitim amaçlıdır.

---

**Maltepe Pastanesi** için geliştirilmiştir. 🍰✨

