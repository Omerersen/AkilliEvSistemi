using system;

public class Klima : Cihaz, IAyarlanabilir{

    private int _hedefSicaklik;
    public int HedefSicaklik{
        get => _hedefSicaklik;
        set{
            if (value < 16 || value > 30){
                throw new ArgumentOutOfRangeException(nameof(HedefSicaklik), "Hedef sıcaklık değeri 16 ile 30 arasında olmalıdır.")
            }
            _hedefSicaklik = value;
        }
    }
    public Klima(int kimlik, string ad, CihazTuru tur) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }
    public void Ayarla(int deger){
        HedefSicaklik = deger;
    }
    public override string BilgiGetir(){
        return $" {base.BilgiGetir()d} | Tür: Klima | Hedef Sıcaklık: {HedefSicaklik} C";
    }
}