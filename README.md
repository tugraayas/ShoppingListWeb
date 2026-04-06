# Alışveriş Listesi — Blazor WebAssembly

C# ve Blazor WebAssembly ile geliştirilmiş modern web tabanlı alışveriş listesi uygulaması.

## Özellikler

- Ürün ekleme (ad, miktar, birim)
- Alındı / alınmadı durumu güncelleme
- Filtrele: Tümü / Alınacak / Alındı
- Ürün arama
- Özet istatistik (toplam, bekleyen, tamamlanan)
- Alınanları toplu temizleme

## Kullanılan Teknolojiler

- .NET 8 / C# 12
- Blazor WebAssembly
- xUnit ile birim testler

## Proje Yapısı

```
ShoppingListWeb/
├── src/ShoppingListWeb/
│   ├── Models/
│   │   └── ShoppingItem.cs          # Veri modeli
│   ├── Services/
│   │   └── ShoppingListService.cs   # İş mantığı
│   ├── Pages/
│   │   └── Index.razor              # Ana sayfa (UI)
│   ├── Shared/
│   │   └── MainLayout.razor         # Sayfa düzeni
│   ├── wwwroot/css/
│   │   └── app.css                  # Tasarım
│   └── Program.cs                   # Giriş noktası
└── tests/ShoppingListWeb.Tests/
    └── ShoppingListServiceTests.cs  # 10 adet unit test
```

## Çalıştırma

```bash
git clone https://github.com/kullanici-adin/ShoppingListWeb.git
cd ShoppingListWeb
dotnet run --project src/ShoppingListWeb
```

Tarayıcıda `https://localhost:5001` adresini aç.

## Testleri Çalıştırma

```bash
dotnet test
```
