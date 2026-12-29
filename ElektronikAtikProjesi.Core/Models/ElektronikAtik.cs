using ElektronikAtikProjesi.Core.Interfaces;

namespace ElektronikAtikProjesi.Core.Models
{
    public abstract class ElektronikAtik : IGeriDonusturulebilir
    {
        public int AtikID { get; private set; }
        public string AtikAdi { get; private set; }
        public decimal Agirlik { get; private set; }
        public DateTime KayitTarihi { get; private set; }

        protected ElektronikAtik(
            int id,
            string ad,
            decimal agirlik)
        {
            if (agirlik <= 0)
                throw new ArgumentException("Ağırlık sıfırdan büyük olmalıdır.");

            AtikID = id;
            AtikAdi = ad;
            Agirlik = agirlik;
            KayitTarihi = DateTime.Now;
        }

        
        public abstract decimal GeriDonusumDegeriHesapla();

        
        public virtual int PuanHesapla()
        {
            return (int)(Agirlik * 10);
        }

        
        public virtual string GeriDonusumBilgisiGetir()
        {
            return $"Atık: {AtikAdi} | " +
                   $"Ağırlık: {Agirlik} kg | " +
                   $"Geri dönüşüm değeri: {GeriDonusumDegeriHesapla()} TL | " +
                   $"Kazanılacak puan: {PuanHesapla()}";
        }
    }
}
