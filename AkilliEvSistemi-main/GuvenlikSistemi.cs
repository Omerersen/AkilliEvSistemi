public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
    {
    }

    public override string BilgiGetir()
    {
        return $"{base.BilgiGetir()} | Tür: Güvenlik Sistemi";
    }
}
