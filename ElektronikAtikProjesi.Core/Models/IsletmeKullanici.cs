namespace ElektronikAtikProjesi.Core.Models
{
    public class IsletmeKullanici : Kullanici
    {
        public string IsletmeAdi { get; private set; }
        public string VergiNumarasi { get; private set; }

        public IsletmeKullanici(
            int id,
            string adSoyad,
            string eposta,
            string isletmeAdi,
            string vergiNumarasi)
            : base(id, adSoyad, eposta)
        {
            IsletmeAdi = isletmeAdi;
            VergiNumarasi = vergiNumarasi;
        }

        public override string KullaniciTipiGetir()
        {
            return "İşletme Kullanıcısı";
        }

        public override string KullaniciBilgisiGetir()
        {
            return base.KullaniciBilgisiGetir() +
                   $" | İşletme: {IsletmeAdi}" +
                   $" | Vergi No: {VergiNumarasi}";
        }
    }
}
