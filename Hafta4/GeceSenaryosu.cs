// Gece uyurken: lambalar kapatılır, klimalar açık kalıp uyku sıcaklığına ayarlanır,
// güvenlik sistemi açılır.
public class GeceSenaryosu : ISenaryo
{
    private const int UykuSicakligi = 22;

    public string Ad => "Gece";

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (Cihaz cihaz in yonetici.CihazlariListele())
        {
            switch (cihaz)
            {
                case Lamba:
                    if (cihaz.AcikMi)
                        yonetici.CihazKapat(cihaz.Kimlik);
                    break;
                case Klima:
                    if (!cihaz.AcikMi)
                        yonetici.CihazAc(cihaz.Kimlik);
                    yonetici.CihazAyarla(cihaz.Kimlik, UykuSicakligi);
                    break;
                case GuvenlikSistemi:
                    if (!cihaz.AcikMi)
                        yonetici.CihazAc(cihaz.Kimlik);
                    break;
            }
        }
    }
}
