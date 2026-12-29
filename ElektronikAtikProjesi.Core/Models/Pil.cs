namespace ElektronikAtikProjesi.Core.Models
{
    public class Pil : ElektronikAtik
    {
        public string PilTuru { get; private set; }

        public Pil(
            int id,
            string ad,
            decimal agirlik,
            string pilTuru)
            : base(id, ad, agirlik)
        {
            PilTuru = pilTuru;
        }

        public override decimal GeriDonusumDegeriHesapla()
        {
            return Agirlik * 40;
        }

        public override int PuanHesapla()
        {
            return (int)(Agirlik * 30);
        }
    }
}
