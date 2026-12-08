using System;

public abstract class Cihaz
{
    public int Kimlik { get; private set; }
    public string Ad { get; private set; }
    public CihazTuru Tur { get; private set; }
    public bool AcikMi { get; private set; }

    protected Cihaz(int kimlik, string ad, CihazTuru tur)
    {
        Kimlik = kimlik;
        Ad = ad;
        Tur = tur;
        AcikMi = false;
    }

    public void Ac() { AcikMi = true; }
    public void Kapat() { AcikMi = false; }

    public virtual string BilgiGetir()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        return $"Kimlik: {Kimlik} | Ad: {Ad} | Durum: {durum}";
    }
}
