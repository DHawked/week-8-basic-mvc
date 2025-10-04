# Basic MVC - Müşteri ve Sipariş Bilgileri Uygulaması

Bu proje, ASP.NET Core MVC kullanarak müşteri ve sipariş bilgilerini görüntülemek için geliştirilmiş bir web uygulamasıdır.

## Proje Yapısı

```
BasicMVC/
├── Controllers/
│   └── CustomerOrdersController.cs
├── Models/
│   ├── Customer.cs
│   └── Order.cs
├── ViewModels/
│   └── CustomerOrderViewModel.cs
├── Views/
│   ├── CustomerOrders/
│   │   └── Index.cshtml
│   ├── Shared/
│   │   └── _Layout.cshtml
│   ├── _ViewStart.cshtml
│   └── _ViewImports.cshtml
├── Program.cs
├── BasicMVC.csproj
└── README.md
```

## Özellikler

### 1. Model Sınıfları

#### Customer Modeli
- **Id**: Müşterinin benzersiz kimliği (int)
- **FirstName**: Müşterinin adı (string)
- **LastName**: Müşterinin soyadı (string)
- **Email**: Müşterinin e-posta adresi (string)

#### Order Modeli
- **Id**: Siparişin benzersiz kimliği (int)
- **ProductName**: Ürünün adı (string)
- **Price**: Ürünün fiyatı (decimal)
- **Quantity**: Sipariş edilen ürün miktarı (int)

### 2. ViewModel

#### CustomerOrderViewModel
- **Customer**: Bir Customer nesnesi
- **Orders**: Order nesnelerinin listesi

### 3. Controller

#### CustomerOrdersController
- **Index**: Müşteri ve sipariş bilgilerini görüntüleyen ana sayfa
- Örnek veri oluşturur ve ViewModel'e aktarır

### 4. View

#### Index.cshtml
- Müşteri bilgilerini kart formatında gösterir
- Siparişleri tablo formatında listeler
- Toplam tutarı hesaplar ve gösterir
- Bootstrap kullanarak responsive tasarım

## Kurulum ve Çalıştırma

### Gereksinimler
- .NET 8.0 SDK
- Visual Studio 2022 veya Visual Studio Code

### Adımlar

1. **Projeyi klonlayın veya indirin**
   ```bash
   git clone [repository-url]
   cd BasicMVC
   ```

2. **Bağımlılıkları yükleyin**
   ```bash
   dotnet restore
   ```

3. **Uygulamayı çalıştırın**
   ```bash
   dotnet run
   ```

4. **Tarayıcıda açın**
   ```
   https://localhost:5001
   ```

## Kullanım

1. Uygulama çalıştırıldığında ana sayfa otomatik olarak yüklenir
2. Müşteri bilgileri üst kısımda kart formatında görüntülenir
3. Sipariş bilgileri alt kısımda tablo formatında listelenir
4. Her sipariş için toplam tutar hesaplanır
5. Tüm siparişlerin genel toplamı tablonun altında gösterilir

## Teknik Detaylar

### Kullanılan Teknolojiler
- **ASP.NET Core 8.0**: Web framework
- **MVC Pattern**: Model-View-Controller mimarisi
- **Bootstrap 5**: Frontend CSS framework
- **C# 12**: Programlama dili

### Önemli Özellikler
- **Data Annotations**: Model validasyonu için
- **ViewModels**: View ve Model arasında veri aktarımı
- **Razor Views**: Dinamik HTML oluşturma
- **Responsive Design**: Mobil uyumlu tasarım

### Örnek Veri
Uygulama şu örnek verileri içerir:

**Müşteri:**
- ID: 1
- Ad: Ahmet
- Soyad: Yılmaz
- E-posta: ahmet.yilmaz@email.com

**Siparişler:**
1. Laptop - 15.000,00 TL (1 adet)
2. Mouse - 150,50 TL (2 adet)
3. Klavye - 300,75 TL (1 adet)
4. Monitör - 2.500,00 TL (1 adet)

## Geliştirme Notları

### Model Validasyonları
- Tüm alanlar zorunludur
- E-posta formatı kontrol edilir
- Fiyat ve miktar pozitif değerler olmalıdır

### View Özellikleri
- Türkçe karakter desteği
- Para birimi formatlaması (TL)
- Responsive tablo tasarımı
- Bootstrap kartları kullanımı

### Controller Mantığı
- Örnek veri oluşturma
- ViewModel ile veri aktarımı
- Temiz kod prensipleri

## Gelecek Geliştirmeler

- Veritabanı entegrasyonu (Entity Framework)
- CRUD operasyonları (Create, Read, Update, Delete)
- Kullanıcı kimlik doğrulama
- API endpoint'leri
- Unit testler
- Logging sistemi

## Lisans

Bu proje eğitim amaçlı geliştirilmiştir ve açık kaynak kodludur.

## İletişim

Proje hakkında sorularınız için lütfen iletişime geçin.
