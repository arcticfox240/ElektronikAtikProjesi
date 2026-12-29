namespace ElektronikAtikProjesi.Core.Models
{
    public class AtikKaydi
    {
        public int KayitID { get; private set; }
        public Kullanici Kullanici { get; private set; }
        public ElektronikAtik Atik { get; private set; }
        public DateTime KayitTarihi { get; private set; }
        public bool TeslimEdildi { get; private set; }

        public AtikKaydi(
            int id,
            Kullanici kullanici,
            ElektronikAtik atik)
        {
            KayitID = id;
            Kullanici = kullanici;
            Atik = atik;
            KayitTarihi = DateTime.Now;
            TeslimEdildi = false;
        }

        public void TeslimDurumunuGuncelle()
        {
            TeslimEdildi = true;
        }

        public string KayitBilgisiGetir()
        {
            return $"Kayıt No: {KayitID} | " +
                   $"Kullanıcı: {Kullanici.AdSoyad} | " +
                   $"Atık: {Atik.AtikAdi} | " +
                   $"Teslim Durumu: {(TeslimEdildi ? "Teslim Edildi" : "Bekliyor")}";
        }
    }
}
