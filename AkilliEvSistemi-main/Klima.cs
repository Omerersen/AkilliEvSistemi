using System;

public class Klima : Cihaz, IAyarlanabilir
{
    private int _hedefSicaklik;

    public int HedefSicaklik
    {
        get => _hedefSicaklik;
        set
        {
            if (value < 16 || value > 30)
            {
                throw new ArgumentOutOfRangeException(nameof(HedefSicaklik), "Hedef sıcaklık değeri 16 ile 30 °C arasında olmalıdır.");
            }
            _hedefSicaklik = value;
        }
    }

    public Klima(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Klima)
    {
        HedefSicaklik = 24;
    }

    public void Ayarla(int deger)
    {
        HedefSicaklik = deger;
    }

    public override string BilgiGetir()
    {
        return $"{base.BilgiGetir()} | Tür: Klima | Hedef Sıcaklık: {HedefSicaklik} °C";
    }
}
