using System;
using System.Collections.Generic;

// Cihaz listesini tutar ve cihazlar üzerindeki işlemleri yönetir.
// Başarılı her işlemden sonra bildirim gönderir ve işlem geçmişine kayıt yazar.
public class CihazYoneticisi
{
    private readonly List<Cihaz> _cihazlar = new List<Cihaz>();
    private readonly IBildirimServisi _bildirimServisi;
    private readonly IKayitServisi _kayitServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi, IKayitServisi kayitServisi)
    {
        _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
        _kayitServisi = kayitServisi ?? throw new ArgumentNullException(nameof(kayitServisi));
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
        _kayitServisi.Kaydet($"Cihaz eklendi: {cihaz.Ad} (Kimlik: {cihaz.Kimlik})");
        return IslemSonucu.Basari("Cihaz basariyla eklendi.");
    }

    public IslemSonucu CihazAc(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
            return IslemSonucu.Hata("Cihaz bulunamadi!");

        cihaz.Ac();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} acildi.");
        _kayitServisi.Kaydet($"Cihaz acildi: {cihaz.Ad} (Kimlik: {cihaz.Kimlik})");
        return IslemSonucu.Basari("Cihaz acildi.");
    }

    public IslemSonucu CihazKapat(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
            return IslemSonucu.Hata("Cihaz bulunamadi!");

        cihaz.Kapat();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatildi.");
        _kayitServisi.Kaydet($"Cihaz kapatildi: {cihaz.Ad} (Kimlik: {cihaz.Kimlik})");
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
            // Hata olursa bildirim gönderilmez ve kayıt yazılmaz, sadece kullanıcıya bilgi döner.
            return IslemSonucu.Hata($"Hata: {ex.Message} Mevcut ayar degistirilmedi.");
        }

        string mesaj = AyarMesajiOlustur(cihaz, deger);
        _bildirimServisi.BildirimGonder(mesaj);
        _kayitServisi.Kaydet($"Cihaz ayarlandi: {mesaj}");
        return IslemSonucu.Basari("Cihaz basariyla ayarlandi.");
    }

    // Senaryo, cihazları yine bu sınıfın metotlarıyla değiştirir;
    // böylece her adım için bildirim ve kayıt otomatik oluşur.
    public IslemSonucu SenaryoCalistir(ISenaryo senaryo)
    {
        if (senaryo == null)
            return IslemSonucu.Hata("Gecersiz senaryo!");

        _kayitServisi.Kaydet($"Senaryo calistirildi: {senaryo.Ad}");
        senaryo.Calistir(this);
        _bildirimServisi.BildirimGonder($"{senaryo.Ad} senaryosu tamamlandi.");
        return IslemSonucu.Basari($"{senaryo.Ad} senaryosu basariyla uygulandi.");
    }

    public IReadOnlyList<string> IslemGecmisiniGetir()
    {
        return _kayitServisi.KayitlariGetir();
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
