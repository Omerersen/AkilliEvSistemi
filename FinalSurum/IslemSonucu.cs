// CihazYoneticisi'ndeki bir işlemin başarılı olup olmadığını ve
// kullanıcıya gösterilecek mesajı taşır.
public class IslemSonucu
{
    public bool Basarili { get; }
    public string Mesaj { get; }

    private IslemSonucu(bool basarili, string mesaj)
    {
        Basarili = basarili;
        Mesaj = mesaj;
    }

    public static IslemSonucu Basari(string mesaj) => new IslemSonucu(true, mesaj);
    public static IslemSonucu Hata(string mesaj) => new IslemSonucu(false, mesaj);
}
