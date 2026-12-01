using System;
using System.Collections.Generic;

public class Program
{
    static void Main(string[] args)
    {
        List<Cihaz> cihazlar = new List<Cihaz>();
        cihazlar.Add(new Lamba(1, "Salon Lambasi"));
        cihazlar.Add(new Klima(2, "Salon Klimasi"));
        cihazlar.Add(new GuvenlikSistemi(3, "Ev Guvenligi"));

        while (true)
        {
            Console.WriteLine("\n--- AKILLI EV SISTEMI ---");
            Console.WriteLine("1 - Cihazlari Listele");
            Console.WriteLine("2 - Yeni Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Ac");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("0 - Cikis");
            Console.Write("Seciminiz: ");
            string? secim = Console.ReadLine();
            switch (secim)
            {
                case "1": CihazlariListele(cihazlar); break;
                case "2": CihazEkle(cihazlar); break;
                case "3": CihazDurumDegistir(cihazlar, true); break;
                case "4": CihazDurumDegistir(cihazlar, false); break;
                case "5": CihazAyarla(cihazlar); break;
                case "0":
                case null: return;
                default: Console.WriteLine("Gecersiz secim!"); break;
            }
        }
    }

    static void CihazlariListele(List<Cihaz> cihazlar)
    {
        foreach (var cihaz in cihazlar)
            Console.WriteLine(cihaz.BilgiGetir());
    }

    static Cihaz? CihazBul(List<Cihaz> cihazlar, int kimlik)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz.Kimlik == kimlik)
                return cihaz;
        }
        return null;
    }

    static void CihazEkle(List<Cihaz> cihazlar)
    {
        Console.Write("Cihaz kimligi: ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Gecersiz kimlik!");
            return;
        }
        if (CihazBul(cihazlar, kimlik) != null)
        {
            Console.WriteLine("Bu kimlige sahip cihaz zaten var!");
            return;
        }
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
            1 => new Lamba(kimlik, ad),
            2 => new Klima(kimlik, ad),
            3 => new GuvenlikSistemi(kimlik, ad),
            _ => throw new ArgumentException("Geçersiz tür")
        };
        cihazlar.Add(yeniCihaz);
        Console.WriteLine("Cihaz basariyla eklendi.");
    }

    static void CihazDurumDegistir(List<Cihaz> cihazlar, bool ac)
    {
        Console.Write("Cihaz kimligi: ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Gecersiz kimlik!");
            return;
        }
        Cihaz? cihaz = CihazBul(cihazlar, kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi!");
            return;
        }
        if (ac)
        {
            cihaz.Ac();
            Console.WriteLine("Cihaz acildi.");
        }
        else
        {
            cihaz.Kapat();
            Console.WriteLine("Cihaz kapatildi.");
        }
    }

    static void CihazAyarla(List<Cihaz> cihazlar)
    {
        Console.Write("Cihaz kimligi: ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Gecersiz kimlik!");
            return;
        }
        Cihaz? cihaz = CihazBul(cihazlar, kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi!");
            return;
        }
        if (cihaz is not IAyarlanabilir ayarlanabilir)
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
        {
            Console.Write("Yeni parlaklik degeri (1-100): ");
        }
        else if (cihaz is Klima)
        {
            Console.Write("Yeni hedef sicaklik (16-30): ");
        }
        else
        {
            Console.Write("Yeni ayar degeri: ");
        }

        if (!int.TryParse(Console.ReadLine(), out int deger))
        {
            Console.WriteLine("Gecersiz deger! Mevcut ayar degistirilmedi.");
            return;
        }

        try
        {
            ayarlanabilir.Ayarla(deger);
            Console.WriteLine("Cihaz basariyla ayarlandi.");
            Console.WriteLine(cihaz.BilgiGetir());
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Hata: {ex.Message} Mevcut ayar degistirilmedi.");
        }
    }
}
