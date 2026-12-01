using system;

public class Lamba : Cihaz, IAyarlanabilir{

    private int _parlaklik;

    public int Parlaklik{
        get => _parlaklik;
        set{
            if (value < 1 || value > 100){
                throw new ArgumentOutOfRangeException(nameof(parlaklik), "Parlaklık değeri 1 ile 100 arasında olmalıdır.")
            }
            _parlaklik = value;
        }
    }
    public Lamba(int kimlik, string ad, CihazTuru tur) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }
    public void Ayarla(int deger){
        Parlaklik = deger;
    }
    public override string BilgiGetir(){
        return $"{base.BilgiGetir()} | Tür: Lamba | Parlaklık : %{Parlaklik}";
    }
}