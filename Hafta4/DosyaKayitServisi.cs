using System;
using System.Collections.Generic;
using System.IO;

// IKayitServisi'nin dosya implementasyonu: her kaydı tarih/saat ile birlikte
// metin dosyasının sonuna ekler. Program yeniden başlatıldığında eski kayıtlar korunur.
public class DosyaKayitServisi : IKayitServisi
{
    private readonly string _dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
    {
        _dosyaYolu = dosyaYolu;
    }

    public void Kaydet(string islem)
    {
        string satir = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {islem}";
        try
        {
            // AppendAllText dosya yoksa oluşturur, varsa sonuna ekler.
            File.AppendAllText(_dosyaYolu, satir + Environment.NewLine);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            // Kayıt yazılamasa bile program çalışmaya devam etmeli.
            Console.WriteLine($"[UYARI] Islem gecmisine yazilamadi: {ex.Message}");
        }
    }

    public IReadOnlyList<string> KayitlariGetir()
    {
        try
        {
            if (!File.Exists(_dosyaYolu))
                return Array.Empty<string>();
            return File.ReadAllLines(_dosyaYolu);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Console.WriteLine($"[UYARI] Islem gecmisi okunamadi: {ex.Message}");
            return Array.Empty<string>();
        }
    }
}
