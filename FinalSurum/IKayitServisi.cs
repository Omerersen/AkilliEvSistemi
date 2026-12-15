using System.Collections.Generic;

// Yapılan önemli işlemlerin kaydını tutar.
// CihazYoneticisi kayıtların dosyaya mı, veritabanına mı gittiğini bilmez.
public interface IKayitServisi
{
    void Kaydet(string islem);
    IReadOnlyList<string> KayitlariGetir();
}
