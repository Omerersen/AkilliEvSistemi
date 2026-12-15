// Bir otomasyon senaryosunu temsil eder.
// Program hangi senaryonun çalıştığını bilmez; yalnızca bu arayüz üzerinden Calistir'i çağırır.
public interface ISenaryo
{
    string Ad { get; }
    void Calistir(CihazYoneticisi yonetici);
}
