# Akıllı Ev Cihaz Yönetim Sistemi — Hafta 4

Nesne Yönelimli Programlama – 4. hafta lab ödevi: **Otomasyon Senaryoları ve Final Sürüm**.

Hafta 3'teki tüm özellikler (cihaz ekleme, listeleme, açma, kapatma, ayarlama ve bildirimler) korunmuştur. Bu hafta iki şey eklendi:

1. **Otomasyon senaryoları:** Birden fazla işlemi tek seferde yapan hazır senaryolar (`ISenaryo`).
2. **İşlem geçmişi:** Önemli işlemler `islem_gecmisi.txt` dosyasına kaydedilir ve menüden görüntülenebilir.

## Menü

```
1 - Cihazlari Listele
2 - Cihaz Ekle
3 - Cihaz Ac
4 - Cihaz Kapat
5 - Cihaz Ayarla
6 - Senaryo Calistir
7 - Islem Gecmisini Goster
0 - Cikis
```

## Senaryolar

| Senaryo | Lambalar | Klimalar | Güvenlik Sistemi |
|---|---|---|---|
| **Evden Çıkış** | Kapatılır | Kapatılır | Açılır |
| **Gece** | Kapatılır | Açılır ve 22 °C'ye ayarlanır | Açılır |

Zaten istenen durumda olan cihazlara dokunulmaz (örneğin kapalı lamba tekrar kapatılmaz), böylece gereksiz bildirim ve kayıt oluşmaz.

## İşlem Geçmişi

Şu işlemler başarılı olduğunda dosyaya yazılır: cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma. Örnek:

```
2026-12-15 11:27:08 | Senaryo calistirildi: Gece
2026-12-15 11:27:08 | Cihaz acildi: Salon Klimasi (Kimlik: 2)
2026-12-15 11:27:08 | Cihaz ayarlandi: Salon Klimasi 22 dereceye ayarlandi.
```

Yeni kayıtlar dosyanın **sonuna eklenir** (`File.AppendAllText`); program yeniden başlatıldığında önceki kayıtlar silinmez. Dosya, programın çalıştırıldığı klasörde oluşturulur. Dosyaya yazılamazsa program çökmez, yalnızca uyarı gösterir.

## Dosyalar

| Dosya | Görevi |
|---|---|
| `Program.cs` | Menüyü yönetir; senaryo listesini tutar ve seçilen senaryoyu `ISenaryo` üzerinden çalıştırır. |
| `CihazYoneticisi.cs` | Cihaz işlemlerini yapar; başarılı işlemden sonra bildirim gönderir ve işlem geçmişine kayıt yazar. `SenaryoCalistir` metodu eklendi. |
| `ISenaryo.cs` | Otomasyon senaryosu arayüzü (`Ad`, `Calistir`). **Yeni** |
| `EvdenCikisSenaryosu.cs` | Evden çıkış senaryosu. **Yeni** |
| `GeceSenaryosu.cs` | Gece senaryosu. **Yeni** |
| `IKayitServisi.cs` | Kayıt yazma ve geçmiş okuma davranışını tanımlayan arayüz. **Yeni** |
| `DosyaKayitServisi.cs` | Kayıtları metin dosyasına ekleyen ve okuyan implementasyon. **Yeni** |
| `IBildirimServisi.cs`, `KonsolBildirimServisi.cs`, `IslemSonucu.cs` | Hafta 3'ten değiştirilmeden alındı. |
| `Cihaz.cs`, `Lamba.cs`, `Klima.cs`, `GuvenlikSistemi.cs`, `IAyarlanabilir.cs`, `CihazTuru.cs` | Hafta 2'den değiştirilmeden alınan cihaz yapısı. |

## Yapı

```
Program
 ├── Menü
 └── List<ISenaryo>
          ↑
   ┌──────┴──────────┐
EvdenCikisSenaryosu  GeceSenaryosu

CihazYoneticisi
 ├── Cihazları yönetir
 ├── IBildirimServisi kullanır  ← KonsolBildirimServisi
 └── IKayitServisi kullanır     ← DosyaKayitServisi
```

## Hafta 4 Tasarım Notları

- **Senaryolar neden `ISenaryo` arayüzü ile tanımlandı?**
  `Program` hangi senaryonun çalıştığını bilmez; yalnızca `senaryo.Calistir(...)` çağırır. Yeni bir senaryo (örneğin "Eve Geliş") eklemek için `ISenaryo`'yu uygulayan yeni bir sınıf yazıp listeye eklemek yeterlidir; menü kodu değişmez (Open/Closed).

- **Senaryolar cihazları neden doğrudan değil, `CihazYoneticisi` üzerinden değiştiriyor?**
  Senaryo `cihaz.Kapat()` yerine `yonetici.CihazKapat(kimlik)` çağırır. Böylece senaryo içindeki her adım için bildirim gönderilmesi ve işlem geçmişine kayıt yazılması kendiliğinden olur; bu mantık iki yerde tekrar yazılmaz.

- **Kayıt servisi neden `IKayitServisi` arayüzü ile verildi?**
  Hafta 3'teki bildirim servisiyle aynı mantık (Dependency Inversion): `CihazYoneticisi` kayıtların dosyaya mı, veritabanına mı gittiğini bilmez. Somut sınıf `Program`'da seçilir ve constructor ile verilir.

## Çalıştırma

.NET 8 SDK ile `Hafta4` klasöründe:

```bash
dotnet run
```
