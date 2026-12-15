# Akıllı Ev Cihaz Yönetim Sistemi — Final Sürüm (v1.0)

Bu proje, Nesne Yönelimli Programlama dersi kapsamında hazırlanan lab çalışmasının final sürümüdür. Klasördeki kod Hafta 4 sürümünden alınmıştır ve dört hafta boyunca eklenen bütün özellikleri kapsar.

## 1. Projenin Amacı

Projede, bir evdeki akıllı cihazların (lamba, klima, güvenlik sistemi) C# ile yazılmış bir konsol uygulaması üzerinden yönetilmesi hedeflenmiştir. Kullanıcı yeni cihaz ekleyebilir, cihazları açıp kapatabilir ve ayarlarını değiştirebilir. Ayrıca birkaç işlemi tek adımda yapan otomasyon senaryoları çalıştırılabilir ve geçmişte yapılan işlemler görüntülenebilir.

Projenin asıl amacı, OOP kavramlarını ve SOLID prensiplerini gerçek bir uygulama üzerinde pratik etmektir.

## 2. Temel Özellikler

- **Cihaz yönetimi:** Cihazları listeleme, ekleme (aynı kimlik iki kez eklenemez), açma ve kapatma.
- **Cihaz ayarlama:**
  - Lamba parlaklığı **%1–100** arasında ayarlanır.
  - Klima hedef sıcaklığı **16–30 °C** arasında ayarlanır.
  - Aralık dışı bir değer girilirse hata mesajı gösterilir ve **önceki değer korunur**.
  - Kapalı bir cihaz ayarlanamaz.
  - Cihaz kapatılıp tekrar açıldığında ayarı kaybolmaz.
- **Bildirimler:** Başarılı her işlemden sonra `[BILDIRIM]` mesajı gösterilir.
- **Otomasyon senaryoları:**

  | Senaryo | Lambalar | Klimalar | Güvenlik Sistemi |
  |---|---|---|---|
  | Evden Çıkış | Kapatılır | Kapatılır | Açılır |
  | Gece | Kapatılır | Açılır, 22 °C'ye ayarlanır | Açılır |

- **İşlem geçmişi:** Ekleme, açma, kapatma, ayarlama ve senaryo işlemleri tarih-saat bilgisiyle `islem_gecmisi.txt` dosyasına kaydedilir. Kayıtlar dosyanın sonuna eklendiği için program yeniden başlatıldığında eski kayıtlar silinmez. Geçmiş, menüdeki 7. seçenekle görüntülenebilir.

### Menü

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

## 3. Kullanılan OOP Kavramları

| Kavram | Projede nerede? |
|---|---|
| **Sınıf ve nesne** | `Lamba`, `Klima`, `GuvenlikSistemi`, `CihazYoneticisi` gibi sınıflar; `Program` içinde bunlardan nesneler oluşturulur. |
| **Kapsülleme (Encapsulation)** | `Cihaz` sınıfının `Kimlik`, `Ad`, `AcikMi` özellikleri `private set` olarak tanımlıdır; durum yalnızca `Ac()`/`Kapat()` ile değişir. `Parlaklik` ve `HedefSicaklik` setter'ları geçersiz değeri reddeder. `CihazYoneticisi` cihaz listesini dışarıya salt okunur (`IReadOnlyList`) verir. |
| **Soyutlama (Abstraction)** | `Cihaz` bir `abstract` sınıftır; doğrudan nesnesi oluşturulamaz, yalnızca ortak özellikleri tanımlar. `IAyarlanabilir`, `ISenaryo`, `IBildirimServisi`, `IKayitServisi` arayüzleri davranışı, nasıl yapıldığından ayırır. |
| **Kalıtım (Inheritance)** | `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` sınıfından türer ve `base(...)` ile ortak constructor'ı kullanır. |
| **Çok biçimlilik (Polymorphism)** | `BilgiGetir()` metodu `Cihaz` sınıfında `virtual` tanımlıdır, alt sınıflarda `override` edilir. Liste dolaşılırken her cihaz kendi bilgisini yazar. Senaryolar da `ISenaryo` üzerinden çağrılır; `Program` hangi senaryonun çalıştığını bilmez. |
| **Arayüz (Interface)** | `IAyarlanabilir` arayüzünü yalnızca ayarı olan cihazlar (`Lamba`, `Klima`) uygular; `GuvenlikSistemi` uygulamaz. |
| **Enum** | `CihazTuru` (Lamba, Klima, GuvenlikSistemi). |
| **İstisna yönetimi** | Aralık dışı değerde `ArgumentOutOfRangeException` fırlatılır ve `CihazYoneticisi` içinde yakalanır. Dosya hatalarında program çökmez, yalnızca uyarı verir. |

## 4. Kullanılan SOLID Prensipleri

- **S — Single Responsibility (Tek Sorumluluk):** Her sınıfın tek bir görevi vardır.
  - `Program`: yalnızca menü ve kullanıcı girdisi.
  - `CihazYoneticisi`: cihaz işlemleri.
  - `KonsolBildirimServisi`: bildirim gösterme.
  - `DosyaKayitServisi`: dosyaya kayıt.
  - Senaryo sınıfları: yalnızca kendi senaryo kuralları.
  - `IslemSonucu`: işlemin sonucunu taşıma.
- **O — Open/Closed (Açık/Kapalı):** Yeni bir senaryo (örneğin "Eve Geliş") eklemek için `ISenaryo`'yu uygulayan yeni bir sınıf yazıp `Program`'daki listeye eklemek yeterlidir; menü ve `CihazYoneticisi` kodu değişmez. Yeni bir ayarlanabilir cihaz eklemek için de `IAyarlanabilir`'i uygulamak yeterlidir.
- **L — Liskov Substitution (Yerine Geçme):** `Lamba`, `Klima` ve `GuvenlikSistemi`, `Cihaz` beklenen her yerde (liste, açma/kapatma, bilgi gösterme) sorunsuz kullanılabilir.
- **I — Interface Segregation (Arayüz Ayrımı):** Ayarlama davranışı `Cihaz` sınıfına konmadı, ayrı ve küçük `IAyarlanabilir` arayüzüne konuldu. Böylece güvenlik sistemi kullanmadığı bir `Ayarla` metodunu taşımak zorunda kalmaz. Bildirim ve kayıt da ayrı arayüzlerdir.
- **D — Dependency Inversion (Bağımlılığın Tersine Çevrilmesi):** `CihazYoneticisi` somut sınıflara değil, `IBildirimServisi` ve `IKayitServisi` arayüzlerine bağımlıdır. Bu servisler constructor ile verilir. Bildirimi SMS'e veya kaydı veritabanına taşımak için yalnızca `Program`'da tek bir satır değişir.

## 5. Programın Çalıştırılması

Gereksinim: **.NET 8 SDK**

```bash
cd FinalSurum
dotnet run
```

Program başlatıldığında denemeye hazır olması için üç örnek cihaz otomatik eklenir: Salon Lambası (1), Salon Kliması (2) ve Güvenlik Sistemi (3). İşlem geçmişi dosyası (`islem_gecmisi.txt`), programın çalıştırıldığı klasörde oluşturulur.

## 6. Dosya Yapısı

```
FinalSurum/
├── Program.cs                 Menü ve kullanıcı girdisi
├── CihazYoneticisi.cs         Cihaz işlemleri, bildirim ve kayıt çağrıları
├── IslemSonucu.cs             İşlem sonucu (başarılı mı, mesaj)
├── Cihaz.cs                   Soyut temel cihaz sınıfı
├── Lamba.cs, Klima.cs, GuvenlikSistemi.cs
├── CihazTuru.cs               Cihaz türü enum'u
├── IAyarlanabilir.cs          Ayarlanabilir cihaz arayüzü
├── ISenaryo.cs                Senaryo arayüzü
├── EvdenCikisSenaryosu.cs, GeceSenaryosu.cs
├── IBildirimServisi.cs, KonsolBildirimServisi.cs
└── IKayitServisi.cs, DosyaKayitServisi.cs
```
