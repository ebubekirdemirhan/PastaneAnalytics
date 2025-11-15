# 🍰 API Kullanım Kılavuzu

## Hızlı Başlangıç

### 1. Projeyi Çalıştırma
```bash
cd PastaneAnalytics
dotnet restore
dotnet run
```

Swagger UI: `https://localhost:5001/swagger`

---

## 📊 Analitik Sorularınızın Cevapları

### 1. Hangi gün vişneli cheesecake daha çok satılıyor?

**Adım 1:** Ürün ID'sini bulun
```
GET /api/products
```
Vişneli Cheesecake ID'si genellikle `1` olacaktır.

**Adım 2:** Günlere göre satış analizi
```
GET /api/analytics/sales-by-day-of-week?productId=1
```

**Yanıt Örneği:**
```json
{
  "Monday": 45,
  "Tuesday": 38,
  "Wednesday": 42,
  "Thursday": 50,
  "Friday": 65,
  "Saturday": 120,
  "Sunday": 115
}
```
→ **Cevap:** Cumartesi ve Pazar günleri en çok satış yapılıyor!

---

### 2. Ayın hangi döneminde pasta siparişleri artıyor?

**Adım 1:** Pasta kategorisindeki ürünlerin ID'lerini bulun
```
GET /api/products
```
Çikolatalı Pasta ID: `4`, Meyveli Pasta ID: `5`

**Adım 2:** Aylık satış analizi
```
GET /api/analytics/sales-by-month?productId=4
```

**Yanıt Örneği:**
```json
{
  "1": 120,   // Ocak
  "2": 135,   // Şubat
  "3": 150,   // Mart
  "4": 145,   // Nisan
  ...
  "12": 180   // Aralık
}
```
→ **Cevap:** Aralık ayında (tatil sezonu) pasta siparişleri en yüksek!

---

### 3. Hafta sonu brownie neden iki kat gidiyor?

```
GET /api/analytics/sales-by-day-of-week?productId=3
```

**Yanıt Örneği:**
```json
{
  "Monday": 25,
  "Tuesday": 22,
  "Wednesday": 28,
  "Thursday": 24,
  "Friday": 35,
  "Saturday": 65,   // 2.6x daha fazla!
  "Sunday": 70      // 2.8x daha fazla!
}
```

**Analiz:**
- Hafta içi ortalama: ~26 adet/gün
- Hafta sonu ortalama: ~67 adet/gün
- **Fark:** 2.6x daha fazla satış!

**Neden?**
- Hafta sonu müşteri trafiği artıyor
- Brownie daha uygun fiyatlı, toplu alım yapılıyor
- Aile ziyaretleri ve sosyal etkinlikler

---

### 4. 2026'nın ilk 3 ayında ne kadar malzeme gerekecek?

```
GET /api/forecast/ingredients?startDate=2026-01-01&horizon=90
```

**Yanıt Örneği:**
```json
{
  "ingredientForecasts": {
    "Çikolata": [
      { "date": "2026-01-01", "quantity": 12.5, "unit": "kg" },
      { "date": "2026-01-02", "quantity": 13.2, "unit": "kg" },
      ...
    ],
    "Tereyağı": [
      { "date": "2026-01-01", "quantity": 8.3, "unit": "kg" },
      ...
    ],
    "Krema": [
      { "date": "2026-01-01", "quantity": 9.5, "unit": "lt" },
      ...
    ]
  },
  "totalNeeded": {
    "Çikolata": 1125.5,    // kg
    "Tereyağı": 745.8,     // kg
    "Krema": 855.3         // lt
  }
}
```

→ **Cevap:** 
- **Çikolata:** ~1,125 kg
- **Tereyağı:** ~746 kg
- **Krema:** ~855 lt

---

### 5. Günlük ortalama satış adedi ne olacak?

```
GET /api/analytics/average-daily-sales
```

**Yanıt:**
```json
{
  "averageDailySales": 45.7
}
```

→ **Cevap:** Günlük ortalama **~46 adet** satış yapılıyor.

**Gelecek tahmini için:**
```
GET /api/forecast/daily?startDate=2026-01-01&horizon=90
```

---

## 🔮 Tahminleme Endpoint'leri

### Ürün Bazlı Tahmin
```
GET /api/forecast/product/1?startDate=2026-01-01&horizon=90
```
- `productId`: Ürün ID'si
- `startDate`: Tahmin başlangıç tarihi
- `horizon`: Kaç gün ileriye tahmin (varsayılan: 90)

**Yanıt:**
```json
{
  "forecasts": [
    {
      "date": "2026-01-01",
      "forecastedValue": 12.5,
      "lowerBound": 8.2,
      "upperBound": 16.8
    },
    ...
  ],
  "averageForecast": 13.2,
  "confidenceLower": 7.5,
  "confidenceUpper": 18.9
}
```

### Tüm Ürünler İçin Tahmin
```
GET /api/forecast/all-products?startDate=2026-01-01&horizon=90
```

### Günlük Toplam Satış Tahmini
```
GET /api/forecast/daily?startDate=2026-01-01&horizon=90
```

---

## 👥 Müşteri Segmentasyonu

### Sadakat Skorlarını Hesapla
```
POST /api/customer/calculate-loyalty
```

### Müşteri Segmentasyonu
```
POST /api/customer/segment
```

### Segment Dağılımı
```
GET /api/customer/segment-distribution
```

**Yanıt:**
```json
{
  "Bronze": 25,
  "Silver": 15,
  "Gold": 7,
  "Platinum": 3
}
```

### Segment Bazlı Müşteriler
```
GET /api/customer/segment/Platinum
```

---

## 📈 Diğer Analitik Endpoint'leri

### Saate Göre Satışlar
```
GET /api/analytics/sales-by-hour?productId=1
```

### Mevsime Göre Satışlar
```
GET /api/analytics/sales-by-season?productId=1
```

### En Çok Satan Ürünler
```
GET /api/analytics/top-products?top=10
```

### Dönem Bazlı Gelir
```
GET /api/analytics/revenue-by-period?startDate=2025-01-01&endDate=2025-12-31
```

---

## 💡 İpuçları

1. **Tahminleme için:** En az 30 günlük geçmiş veri gereklidir
2. **ProductId parametresi:** Opsiyonel, belirtilmezse tüm ürünler için analiz yapılır
3. **Horizon:** Tahmin süresi (gün cinsinden), genellikle 30-90 gün arası önerilir
4. **Tarih formatı:** `YYYY-MM-DD` formatında (örn: `2026-01-01`)

---

## 🎯 Örnek Senaryolar

### Senaryo 1: Hafta Sonu Stok Planlaması
```bash
# Cuma günü için cumartesi-pazar tahmini
GET /api/forecast/product/3?startDate=2026-01-04&horizon=2
```

### Senaryo 2: Aylık Rapor
```bash
# Ocak ayı analizi
GET /api/analytics/revenue-by-period?startDate=2025-01-01&endDate=2025-01-31
```

### Senaryo 3: VIP Müşteri Yönetimi
```bash
# Platinum müşterileri listele
GET /api/customer/segment/Platinum
```

---

**Not:** Tüm endpoint'ler Swagger UI üzerinden test edilebilir! 🚀

