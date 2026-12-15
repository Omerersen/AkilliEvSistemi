using System;
using System.Collections.Generic;

// Hafta 4: Program menüyü yönetir; senaryoları ISenaryo arayüzü üzerinden çalıştırır.
// Kullanıcıdan girdi alır, CihazYoneticisi'ni çağırır ve sonucu ekrana yazar.
public class Program
{
    static void Main(string[] args)
    {
        // Hangi bildirim servisinin ve kayıt yönteminin kullanılacağına burada karar verilir.
        // SMS'e geçmek istersek yalnızca bu satır değişir:
        //   IBildirimServisi bildirimServisi = new SmsBildirimServisi();
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        IKayitServisi kayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, kayitServisi);

        // Yeni senaryo eklemek için yalnızca bu listeye eklemek yeterlidir.
        List<ISenaryo> senaryolar = new List<ISenaryo>
        {
            new EvdenCikisSenaryosu(),
            new GeceSenaryosu()
        };

        yonetici.CihazEkle(new Lamba(1, "Salon Lambasi"));
        yonetici.CihazEkle(new Klima(2, "Salon Klimasi"));
        yonetici.CihazEkle(new GuvenlikSistemi(3, "Guvenlik Sistemi"));

        while (true)
        {
            Console.WriteLine("\n--- AKILLI EV SISTEMI ---");
            Console.WriteLine("1 - Cihazlari Listele");
            Console.WriteLine("2 - Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Ac");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("6 - Senaryo Calistir");
            Console.WriteLine("7 - Islem Gecmisini Goster");
            Console.WriteLine("0 - Cikis");
            Console.Write("Seciminiz: ");
            string? secim = Console.ReadLine();
            switch (secim)
            {
                case "1": CihazlariListele(yonetici); break;
                case "2": CihazEkle(yonetici); break;
                case "3": CihazAc(yonetici); break;
                case "4": CihazKapat(yonetici); break;
                case "5": CihazAyarla(yonetici); break;
                case "6": SenaryoCalistir(yonetici, senaryolar); break;
                case "7": IslemGecmisiniGoster(yonetici); break;
                case "0":
                case null: return;
                default: Console.WriteLine("Gecersiz secim!"); break;
            }
        }
    }

    static void CihazlariListele(CihazYoneticisi yonetici)
    {
        var cihazlar = yonetici.CihazlariListele();
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Kayitli cihaz yok.");
            return;
        }
        foreach (Cihaz cihaz in cihazlar)
            Console.WriteLine(cihaz.BilgiGetir());
    }

    static void CihazEkle(CihazYoneticisi yonetici)
    {
        int? kimlik = KimlikOku();
        if (kimlik == null)
            return;

        Console.Write("Cihaz adi: ");
        string? ad = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Gecersiz cihaz adi!");
            return;
        }

        Console.WriteLine("1 - Lamba");
        Console.WriteLine("2 - Klima");
        Console.WriteLine("3 - Guvenlik Sistemi");
        Console.Write("Cihaz turu: ");
        if (!int.TryParse(Console.ReadLine(), out int tur) || tur < 1 || tur > 3)
        {
            Console.WriteLine("Gecersiz cihaz turu!");
            return;
        }

        Cihaz yeniCihaz = tur switch
        {
            1 => new Lamba(kimlik.Value, ad.Trim()),
            2 => new Klima(kimlik.Value, ad.Trim()),
            _ => new GuvenlikSistemi(kimlik.Value, ad.Trim())
        };

        SonucuYaz(yonetici.CihazEkle(yeniCihaz));
    }

    static void CihazAc(CihazYoneticisi yonetici)
    {
        int? kimlik = KimlikOku();
        if (kimlik != null)
            SonucuYaz(yonetici.CihazAc(kimlik.Value));
    }

    static void CihazKapat(CihazYoneticisi yonetici)
    {
        int? kimlik = KimlikOku();
        if (kimlik != null)
            SonucuYaz(yonetici.CihazKapat(kimlik.Value));
    }

    static void CihazAyarla(CihazYoneticisi yonetici)
    {
        int? kimlik = KimlikOku();
        if (kimlik == null)
            return;

        // Değer sormadan önce cihazın uygun olup olmadığını kontrol edelim;
        // kullanıcı boşuna değer girmesin.
        Cihaz? cihaz = yonetici.CihazBul(kimlik.Value);
        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi!");
            return;
        }
        if (cihaz is not IAyarlanabilir)
        {
            Console.WriteLine("Bu cihaz ayarlanabilir degildir!");
            return;
        }
        if (!cihaz.AcikMi)
        {
            Console.WriteLine("Kapali bir cihaz ayarlanamaz! Once cihazi aciniz.");
            return;
        }

        if (cihaz is Lamba)
            Console.Write("Yeni parlaklik degeri (1-100): ");
        else if (cihaz is Klima)
            Console.Write("Yeni hedef sicaklik (16-30): ");
        else
            Console.Write("Yeni ayar degeri: ");

        if (!int.TryParse(Console.ReadLine(), out int deger))
        {
            Console.WriteLine("Gecersiz deger! Mevcut ayar degistirilmedi.");
            return;
        }

        IslemSonucu sonuc = yonetici.CihazAyarla(kimlik.Value, deger);
        SonucuYaz(sonuc);
        if (sonuc.Basarili)
            Console.WriteLine(cihaz.BilgiGetir());
    }

    static void SenaryoCalistir(CihazYoneticisi yonetici, List<ISenaryo> senaryolar)
    {
        Console.WriteLine("Mevcut senaryolar:");
        for (int i = 0; i < senaryolar.Count; i++)
            Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}");
        Console.Write("Senaryo secimi: ");

        if (!int.TryParse(Console.ReadLine(), out int secim) || secim < 1 || secim > senaryolar.Count)
        {
            Console.WriteLine("Gecersiz senaryo secimi!");
            return;
        }

        // Program hangi senaryo olduğunu bilmez; yalnızca ISenaryo üzerinden çalıştırır.
        ISenaryo senaryo = senaryolar[secim - 1];
        SonucuYaz(yonetici.SenaryoCalistir(senaryo));
    }

    static void IslemGecmisiniGoster(CihazYoneticisi yonetici)
    {
        var kayitlar = yonetici.IslemGecmisiniGetir();
        if (kayitlar.Count == 0)
        {
            Console.WriteLine("Henuz kayit bulunmamaktadir.");
            return;
        }
        Console.WriteLine("--- ISLEM GECMISI ---");
        foreach (string kayit in kayitlar)
            Console.WriteLine(kayit);
    }

    // Yardımcı metotlar

    static int? KimlikOku()
    {
        Console.Write("Cihaz kimligi: ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Gecersiz kimlik!");
            return null;
        }
        return kimlik;
    }

    static void SonucuYaz(IslemSonucu sonuc)
    {
        Console.WriteLine(sonuc.Mesaj);
    }
}
