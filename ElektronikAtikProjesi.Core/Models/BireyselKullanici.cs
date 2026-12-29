namespace ElektronikAtikProjesi.Core.Models
{
    public class BireyselKullanici : Kullanici
    {
        public string TelefonNumarasi { get; private set; }

        public BireyselKullanici(
            int id,
            string adSoyad,
            string eposta,
            string telefon)
            : base(id, adSoyad, eposta)
        {
            TelefonNumarasi = telefon;
        }

        public override string KullaniciTipiGetir()
        {
            return "Bireysel Kullanıcı";
        }

        public override string KullaniciBilgisiGetir()
        {
            return base.KullaniciBilgisiGetir() +
                   $" | Telefon: {TelefonNumarasi}";
        }
    }
}
