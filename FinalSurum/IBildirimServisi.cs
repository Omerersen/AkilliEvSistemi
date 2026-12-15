// Bildirim gönderme davranışını temsil eder.
// CihazYoneticisi yalnızca bu arayüzü tanır; bildirimin konsola mı,
// SMS'e mi, e-postaya mı gittiğini bilmez.
public interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}
