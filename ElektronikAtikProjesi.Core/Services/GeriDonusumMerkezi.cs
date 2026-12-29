using ElektronikAtikProjesi.Core.Interfaces;

namespace ElektronikAtikProjesi.Core.Services
{
    public class GeriDonusumMerkezi
    {
        public string MerkezAdi { get; private set; }
        public string Adres { get; private set; }

        public GeriDonusumMerkezi(string ad, string adres)
        {
            MerkezAdi = ad;
            Adres = adres;
        }

        
        public string AtigiIsle(IGeriDonusturulebilir atik)
        {
            return $"{atik.GeriDonusumBilgisiGetir()}\n" +
                   $"{MerkezAdi} merkezinde geri dönüşüm işlemi yapıldı.";
        }
    }
}
