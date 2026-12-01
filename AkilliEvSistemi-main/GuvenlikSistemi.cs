using system;

public class GuvenlikSistemi : Cihaz, IAyarlanabilir{

    public GuvenlikSistemi(int kimlik, string ad, CihazTuru tur) : base(kimlik, ad)
    {

    }
    public override string BilgiGetir(){
        return $"{base.BilgiGetir()} | Tür: Güvenlik Sistemi ";
    }
}