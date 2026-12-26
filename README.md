# Görev ve Proje Takip Uygulaması

C# Nesne Yönelimli Programlama dönem ödevi kapsamında geliştirilen konsol uygulamasıdır. Seçilen konu **Görev ve Proje Takip Uygulaması** olarak belirlenmiştir.

Uygulama, bir yazılım ekibinin tek bir projedeki iş kalemlerini yönetmesini, çalışanlara iş atamasını, işleri tamamlamasını ve geciken işleri raporlamasını sağlar.

## Geliştirici Bilgileri

- **Ad Soyad:** Osman ARIK
- **Öğrenci Numarası:** 251109003
- **GitHub:** https://github.com/osman-ARIK
- **Çalışma Şekli:** Bireysel proje, tüm modüller Osman ARIK tarafından geliştirilmektedir.

## Gereksinimler

- .NET 8 veya üzeri SDK

## Çalıştırma Adımları

```bash
dotnet build
dotnet run
```

## Proje Yapısı

```text
GorevTakipUygulamasi/
├── Modeller/
├── Arayuzler/
├── Hatalar/
├── Servisler/
├── Program.cs
├── README.md
└── .gitignore
```

## Mevcut Sınıflar

- `IAranabilir`: Metin bazlı arama için kullanılan arayüz.
- `IsDurumu`: İş kalemlerinin durumlarını tutan enum yapısı.
- `GecersizIslemException`: İş kuralları ihlal edildiğinde fırlatılan özel hata sınıfı.
- `Calisan`: Çalışan bilgilerini ve kendisine atanan işleri tutan sınıf.
- `IsKalemi`: Tüm iş kalemi türleri için ortak özellikleri barındıran soyut temel sınıf.
