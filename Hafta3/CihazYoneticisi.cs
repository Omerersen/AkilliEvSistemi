using System;
using System.Collections.Generic;

// Cihaz listesini tutar ve cihazlar üzerindeki işlemleri yönetir.
public class CihazYoneticisi
{
    private readonly List<Cihaz> _cihazlar = new List<Cihaz>();
    private readonly IBildirimServisi _bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
    }

    // Listeyi dışarıya salt okunur verir; dışarıdan Add/Remove yapılamaz.
    public IReadOnlyList<Cihaz> CihazlariListele()
    {
        return _cihazlar.AsReadOnly();
    }

    public Cihaz? CihazBul(int kimlik)
    {
        foreach (Cihaz cihaz in _cihazlar)
        {
            if (cihaz.Kimlik == kimlik)
                return cihaz;
        }
        return null;
    }

    public IslemSonucu CihazEkle(Cihaz cihaz)
    {
        if (cihaz == null)
            return IslemSonucu.Hata("Gecersiz cihaz!");

        if (CihazBul(cihaz.Kimlik) != null)
            return IslemSonucu.Hata("Bu kimlige sahip cihaz zaten var!");

        _cihazlar.Add(cihaz);
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} sisteme eklendi.");
        return IslemSonucu.Basari("Cihaz basariyla eklendi.");
    }

    public IslemSonucu CihazAc(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
            return IslemSonucu.Hata("Cihaz bulunamadi!");

        cihaz.Ac();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} acildi.");
        return IslemSonucu.Basari("Cihaz acildi.");
    }

    public IslemSonucu CihazKapat(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
            return IslemSonucu.Hata("Cihaz bulunamadi!");

        cihaz.Kapat();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatildi.");
        return IslemSonucu.Basari("Cihaz kapatildi.");
    }

    public IslemSonucu CihazAyarla(int kimlik, int deger)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
            return IslemSonucu.Hata("Cihaz bulunamadi!");

        if (cihaz is not IAyarlanabilir ayarlanabilir)
            return IslemSonucu.Hata("Bu cihaz ayarlanabilir degildir!");

        if (!cihaz.AcikMi)
            return IslemSonucu.Hata("Kapali bir cihaz ayarlanamaz! Once cihazi aciniz.");

        try
        {
            ayarlanabilir.Ayarla(deger);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            // Hata olursa bildirim gönderilmez, sadece kullanıcıya bilgi döner.
            return IslemSonucu.Hata($"Hata: {ex.Message} Mevcut ayar degistirilmedi.");
        }

        _bildirimServisi.BildirimGonder(AyarMesajiOlustur(cihaz, deger));
        return IslemSonucu.Basari("Cihaz basariyla ayarlandi.");
    }

    private static string AyarMesajiOlustur(Cihaz cihaz, int deger)
    {
        return cihaz switch
        {
            Klima => $"{cihaz.Ad} {deger} dereceye ayarlandi.",
            Lamba => $"{cihaz.Ad} parlakligi %{deger} olarak ayarlandi.",
            _ => $"{cihaz.Ad} ayari {deger} olarak degistirildi."
        };
    }
}
