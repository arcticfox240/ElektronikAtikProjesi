namespace ElektronikAtikProjesi.Core.Models
{
    public class Bilgisayar : ElektronikAtik
    {
        public string IslemciModeli { get; private set; }

        public Bilgisayar(
            int id,
            string ad,
            decimal agirlik,
            string islemci)
            : base(id, ad, agirlik)
        {
            IslemciModeli = islemci;
        }

        public override decimal GeriDonusumDegeriHesapla()
        {
            return Agirlik * 80;
        }

        public override int PuanHesapla()
        {
            return (int)(Agirlik * 15);
        }
    }
}
