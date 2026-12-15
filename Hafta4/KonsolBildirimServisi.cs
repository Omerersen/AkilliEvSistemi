using System;

// IBildirimServisi'nin ilk implementasyonu: bildirimleri ekrana yazar.
public class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"[BILDIRIM] {mesaj}");
    }
}
