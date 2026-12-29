namespace ElektronikAtikProjesi.Core.Models
{
    public class BeyazEsya : ElektronikAtik
    {
        public string UrunTuru { get; private set; }

        public BeyazEsya(
            int id,
            string ad,
            decimal agirlik,
            string urunTuru)
            : base(id, ad, agirlik)
        {
            UrunTuru = urunTuru;
        }

        public override decimal GeriDonusumDegeriHesapla()
        {
            return Agirlik * 50;
        }

        public override int PuanHesapla()
        {
            return (int)(Agirlik * 12);
        }
    }
}
