namespace ElektronikAtikProjesi.Core.Models
{
    public class Telefon : ElektronikAtik
    {
        public string Marka { get; private set; }

        public Telefon(
            int id,
            string ad,
            decimal agirlik,
            string marka)
            : base(id, ad, agirlik)
        {
            Marka = marka;
        }

        public override decimal GeriDonusumDegeriHesapla()
        {
            return Agirlik * 120;
        }

        public override int PuanHesapla()
        {
            return (int)(Agirlik * 20);
        }
    }
}
