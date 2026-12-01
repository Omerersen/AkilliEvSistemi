# Akıllı Ev Cihaz Yönetim Sistemi

Nesne Yönelimli Programlama – 1. ve 2. hafta lab ödevi.

C# konsol uygulaması ile lamba, klima ve güvenlik sistemi cihazları listelenebilir, eklenebilir, açılıp kapatılabilir ve ayarlanabilir cihazların (lamba parlaklığı ve klima hedef sıcaklığı) ayarları değiştirilebilir. Aynı kimlik iki kez eklenemez.

## Hafta 2 Tasarım Notları

- **Hafta 1'deki `Cihaz` sınıfı Hafta 2'de nasıl değişti?**
  Somut (concrete) olan `Cihaz` sınıfı, tüm cihazların ortak özelliklerini (`Kimlik`, `Ad`, `AcikMi`) ve ortak davranışlarını (`Ac`, `Kapat`, `BilgiGetir`) barındıran soyut (`abstract`) bir temel sınıfa dönüştürüldü. `BilgiGetir()` metodu alt sınıfların kendi özel bilgilerini ekleyebilmesi için `virtual` yapıldı.
- **Neden `Lamba`, `Klima` ve `GuvenlikSistemi` ayrı sınıflara ayrıldı?**
  Her cihaz türünün kendine özgü özellikleri ve doğrulama kuralları vardır (`Lamba` için 1–100 arası `Parlaklik`, `Klima` için 16–30 °C arası `HedefSicaklik`, `GuvenlikSistemi` için yalnızca açık/kapalı durumu). Ayrı sınıflara ayırmak sorumlulukları netleştirir, kapsüllemeyi güçlendirir ve yeni cihaz türleri eklemeyi kolaylaştırır.
- **`IAyarlanabilir` neden yalnızca lamba ve klimada kullanıldı?**
  Yalnızca lamba (parlaklık) ve klima (hedef sıcaklık) sayısal bir ayar değerine sahiptir. Güvenlik sistemi yalnızca açılıp kapatılabilen bir cihaz olduğu için bu arayüzü uygulamaz; böylece arayüz ayrımı korunur ve güvenlik sistemi seçildiğinde ayarlanabilir olmadığı net bir şekilde belirlenebilir.

## Çalıştırma

.NET 8 SDK ile proje klasöründe:

```bash
dotnet run
```
