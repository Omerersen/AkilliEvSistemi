# Akıllı Ev Cihaz Yönetim Sistemi — Hafta 3

Nesne Yönelimli Programlama – 3. hafta lab ödevi: **Bildirim Sistemi**.

Hafta 2'deki tüm özellikler (cihaz ekleme, listeleme, açma, kapatma ve lamba/klima ayarlama) korunmuştur. Bu hafta, cihaz yönetimi `Program` sınıfından alınıp `CihazYoneticisi` sınıfına taşındı ve başarılı her işlemden sonra bildirim gönderen bir yapı eklendi.

Örnek bildirimler:

```
[BILDIRIM] Salon Lambasi acildi.
[BILDIRIM] Salon Klimasi 22 dereceye ayarlandi.
[BILDIRIM] Guvenlik Sistemi kapatildi.
```

## Dosyalar

| Dosya | Görevi |
|---|---|
| `Program.cs` | Yalnızca menüyü yönetir: kullanıcıdan girdi alır, `CihazYoneticisi`'ni çağırır, sonucu ekrana yazar. |
| `CihazYoneticisi.cs` | Cihaz listesini tutar; ekleme, bulma, listeleme, açma, kapatma ve ayarlama işlemlerini yapar. Başarılı işlemden sonra bildirim gönderir. |
| `IBildirimServisi.cs` | Bildirim gönderme davranışını tanımlayan arayüz. |
| `KonsolBildirimServisi.cs` | Bildirimleri konsola yazan implementasyon. |
| `IslemSonucu.cs` | Bir işlemin başarılı olup olmadığını ve kullanıcıya gösterilecek mesajı taşır. |
| `Cihaz.cs`, `Lamba.cs`, `Klima.cs`, `GuvenlikSistemi.cs`, `IAyarlanabilir.cs`, `CihazTuru.cs` | Hafta 2'den değiştirilmeden alınan cihaz yapısı. |

## Yapı

```
Program
 └── Menü

CihazYoneticisi
 ├── Cihazları yönetir
 └── IBildirimServisi kullanır
          ↑
   KonsolBildirimServisi

        Cihaz (abstract)
   ┌──────┼──────────────┐
 Lamba  Klima   GuvenlikSistemi
   └──┬──┘
 IAyarlanabilir
```

## Hafta 3 Tasarım Notları

- **`CihazYoneticisi` neden oluşturuldu?**
  Hafta 2'de `Program` sınıfı hem menüyü yönetiyor hem cihaz listesini tutuyor hem de cihazları bulma, açma, kapatma ve ayarlama işlerini yapıyordu. Yani tek bir sınıfın birden fazla sorumluluğu vardı. `CihazYoneticisi` ile cihazlarla ilgili tüm iş mantığı tek bir sınıfta toplandı, `Program` ise yalnızca kullanıcıyla konuşan menü haline geldi. Böylece cihaz işlemleri menüden bağımsız olarak yeniden kullanılabilir ve test edilebilir hale geldi.

- **`CihazYoneticisi` neden doğrudan `KonsolBildirimServisi`'ne bağlı değildir?**
  `CihazYoneticisi` somut bir sınıfı değil, `IBildirimServisi` arayüzünü tanır. Bildirimin konsola mı, SMS'e mi yoksa e-postaya mı gittiğini bilmesine gerek yoktur; sadece "bildirim gönder" der. Eğer doğrudan `KonsolBildirimServisi`'ne bağlı olsaydı, SMS'e geçmek istediğimizde `CihazYoneticisi`'nin kodunu değiştirmek zorunda kalırdık. Arayüz sayesinde yeni bir bildirim yöntemi eklemek için yalnızca `IBildirimServisi`'ni uygulayan yeni bir sınıf yazmak yeterlidir.

- **Bildirim servisi neden constructor üzerinden verilmektedir?**
  `CihazYoneticisi` bildirim servisini kendi içinde `new` ile oluştursaydı, hangi servisin kullanılacağına kendisi karar verir ve o sınıfa sıkı sıkıya bağlanırdı. Servis constructor'dan dışarıdan verildiğinde (*constructor injection*) bu karar `Program`'a, yani nesneleri oluşturan yere bırakılır. Bildirim yöntemini değiştirmek için `Program.cs`'te tek bir satırı değiştirmek yeterlidir:
  ```csharp
  IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
  // ileride: new SmsBildirimServisi();
  CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);
  ```
  Ayrıca constructor zorunlu olduğu için `CihazYoneticisi` bildirim servisi olmadan oluşturulamaz; nesne her zaman kullanıma hazır bir durumda başlar.

- **Kullanılan SOLID prensipleri nelerdir? Kullanım amaçları nedir?**
  - **S — Single Responsibility (Tek Sorumluluk):** Her sınıfın tek bir işi var. `Program` menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` bildirimi ekrana yazmayı yönetir. `Lamba`, `Klima` ve `GuvenlikSistemi` yalnızca kendi durumlarını yönetir ve bildirimle ilgilenmez. *Amaç:* Bir sınıfı değiştirmek için tek bir sebep olsun, değişiklikler diğer sınıfları etkilemesin.
  - **O — Open/Closed (Açık/Kapalı):** Sistem yeni bildirim yöntemlerine *açık*, `CihazYoneticisi` ise değişikliğe *kapalıdır*. SMS bildirimi eklemek için yeni bir sınıf yazılır, mevcut kod değiştirilmez. *Amaç:* Yeni özellik eklerken çalışan kodu bozma riskini ortadan kaldırmak.
  - **L — Liskov Substitution (Yerine Geçme):** `IBildirimServisi` bekleyen yere onu uygulayan herhangi bir sınıf verilebilir ve program doğru çalışır. Aynı şekilde `Cihaz` bekleyen listeye `Lamba`, `Klima` veya `GuvenlikSistemi` konabilir. *Amaç:* Alt türlerin, üst türün yerine sorunsuz kullanılabilmesi.
  - **I — Interface Segregation (Arayüz Ayrımı):** `IAyarlanabilir` yalnızca ayarlanabilen cihazlara (lamba, klima) uygulanır; güvenlik sistemi kullanmadığı bir metodu uygulamak zorunda kalmaz. `IBildirimServisi` de yalnızca tek bir metot içerir. *Amaç:* Sınıfları ihtiyaç duymadıkları metotlara bağımlı kılmamak.
  - **D — Dependency Inversion (Bağımlılığın Tersine Çevrilmesi):** Üst seviye modül olan `CihazYoneticisi`, alt seviye bir detay olan `KonsolBildirimServisi`'ne değil, soyutlamaya (`IBildirimServisi`) bağlıdır. Somut nesne dışarıdan constructor ile verilir. *Amaç:* Sınıflar arasındaki bağımlılığı azaltmak, parçaları kolayca değiştirebilmek ve test edebilmek.

## Hatalı Durumlar

Aşağıdaki durumlarda kullanıcıya mesaj gösterilir, bildirim **gönderilmez** ve program çalışmaya devam eder:

- Sayı olmayan veya var olmayan cihaz kimliği
- Aynı kimlikle ikinci cihaz ekleme, boş cihaz adı, geçersiz cihaz türü
- Ayarlanamayan cihazı (güvenlik sistemi) ayarlamaya çalışma
- Kapalı cihazı ayarlamaya çalışma
- Aralık dışı ayar değeri (lamba 1–100, klima 16–30)

## Çalıştırma

.NET 8 SDK ile `Hafta3` klasöründe:

```bash
dotnet run
```
