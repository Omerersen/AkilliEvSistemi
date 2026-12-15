// Evden çıkarken: bütün lambalar ve klimalar kapatılır, güvenlik sistemi açılır.
public class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad => "Evden Cikis";

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (Cihaz cihaz in yonetici.CihazlariListele())
        {
            switch (cihaz)
            {
                case Lamba:
                case Klima:
                    if (cihaz.AcikMi)
                        yonetici.CihazKapat(cihaz.Kimlik);
                    break;
                case GuvenlikSistemi:
                    if (!cihaz.AcikMi)
                        yonetici.CihazAc(cihaz.Kimlik);
                    break;
            }
        }
    }
}
