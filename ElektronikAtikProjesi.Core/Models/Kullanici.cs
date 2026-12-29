namespace ElektronikAtikProjesi.Core.Models
{
    public abstract class Kullanici
    {
        
        public int KullaniciID { get; private set; }
        public string AdSoyad { get; private set; }
        public string Eposta { get; private set; }
        public int Puan { get; private set; }

        
        protected Kullanici(int id, string adSoyad, string eposta)
        {
            KullaniciID = id;
            AdSoyad = adSoyad;
            Eposta = eposta;
            Puan = 0;
        }

        
        public void PuanEkle(int miktar)
        {
            if (miktar > 0)
            {
                Puan += miktar;
            }
        }

        
        public abstract string KullaniciTipiGetir();

        
        public virtual string KullaniciBilgisiGetir()
        {
            return $"ID: {KullaniciID} | Ad: {AdSoyad} | " +
                   $"E-posta: {Eposta} | Puan: {Puan}";
        }
    }
}
