using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

using ElektronikAtikProjesi.Core.Models;
using ElektronikAtikProjesi.Core.Services;

namespace ElektronikAtikProjesi.Uygulama
{
    public partial class Form1 : Form
    {
        // Servis, geri dönüşüm merkezi ve kullanıcı listesi
        private readonly AtikYonetimServisi servis =
            new AtikYonetimServisi();

        private readonly GeriDonusumMerkezi merkez =
            new GeriDonusumMerkezi(
                "İstanbul Geri Dönüşüm Merkezi",
                "İstanbul"
            );

        // Polimorfizm: Bireysel ve işletme kullanıcıları aynı listede tutulur.
        private readonly List<Kullanici> kullanicilar =
            new List<Kullanici>();

        // Otomatik ID oluşturmak için sayaçlar
        private int kullaniciID = 1;
        private int atikID = 1;
        private int kayitID = 1;

        public Form1()
        {
            InitializeComponent();

            cmbKullaniciTuru.SelectedIndex = 0;
            cmbKategori.SelectedIndex = 0;
            cmbFiltre.SelectedIndex = 0;

            RaporuGuncelle();
        }

        // KULLANICI TÜRÜ DEĞİŞİNCE ALANLARI AYARLAMA
        private void cmbKullaniciTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isletme = cmbKullaniciTuru.SelectedIndex == 1;

            lblEkBilgi.Text = isletme ? "İşletme Adı:" : "Telefon Numarası:";
            lblVergiNo.Visible = isletme;
            txtVergiNo.Visible = isletme;
        }

        // KULLANICI EKLEME
        private void btnKullaniciEkle_Click(object sender, EventArgs e)
        {
            string ad = txtAdSoyad.Text.Trim();
            string eposta = txtEposta.Text.Trim();

            if (ad == "")
            {
                UyariGoster("Ad soyad giriniz.");
                return;
            }

            Kullanici yeniKullanici;

            if (cmbKullaniciTuru.SelectedIndex == 0)
            {
                yeniKullanici = new BireyselKullanici(
                    kullaniciID, ad, eposta, txtEkBilgi.Text.Trim());
            }
            else
            {
                yeniKullanici = new IsletmeKullanici(
                    kullaniciID, ad, eposta,
                    txtEkBilgi.Text.Trim(), txtVergiNo.Text.Trim());
            }

            kullanicilar.Add(yeniKullanici);
            kullaniciID++;

            cmbSahip.Items.Add(
                yeniKullanici.KullaniciID + " - " + yeniKullanici.AdSoyad);

            if (cmbSahip.SelectedIndex == -1)
                cmbSahip.SelectedIndex = 0;

            txtAdSoyad.Clear();
            txtEposta.Clear();
            txtEkBilgi.Clear();
            txtVergiNo.Clear();

            KullanicilariListele();
            RaporuGuncelle();

            BilgiGoster("Kullanıcı başarıyla eklendi.\n\n" +
                yeniKullanici.KullaniciBilgisiGetir());
        }

        // KATEGORİ DEĞİŞİNCE ÖZELLİK ALANINI AYARLAMA
        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbKategori.SelectedIndex)
            {
                case 0: lblOzellik.Text = "Telefon Markası:"; break;
                case 1: lblOzellik.Text = "İşlemci Modeli:"; break;
                case 2: lblOzellik.Text = "Pil Türü:"; break;
                case 3: lblOzellik.Text = "Ürün Türü:"; break;
            }
        }

        // ATIK EKLEME
        private void btnAtikEkle_Click(object sender, EventArgs e)
        {
            if (cmbSahip.SelectedIndex == -1)
            {
                UyariGoster("Önce sisteme kullanıcı eklemelisiniz.");
                return;
            }

            string ad = txtAtikAdi.Text.Trim();
            string ozellik = txtOzellik.Text.Trim();

            if (ad == "")
            {
                UyariGoster("Atık adı giriniz.");
                return;
            }

            // Ağırlık hem 0,2 hem de 0.2 şeklinde yazılabilir
            if (!decimal.TryParse(
                txtAgirlik.Text.Trim().Replace(',', '.'),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal agirlik)
                || agirlik <= 0)
            {
                UyariGoster("Geçerli ve sıfırdan büyük bir ağırlık giriniz.");
                return;
            }

            Kullanici kullanici = kullanicilar[cmbSahip.SelectedIndex];
            ElektronikAtik yeniAtik;

            switch (cmbKategori.SelectedIndex)
            {
                case 0:
                    yeniAtik = new Telefon(atikID, ad, agirlik, ozellik);
                    break;

                case 1:
                    yeniAtik = new Bilgisayar(atikID, ad, agirlik, ozellik);
                    break;

                case 2:
                    yeniAtik = new Pil(atikID, ad, agirlik, ozellik);
                    break;

                default:
                    yeniAtik = new BeyazEsya(atikID, ad, agirlik, ozellik);
                    break;
            }

            if (!servis.AtikEkle(kayitID, kullanici, yeniAtik))
            {
                UyariGoster("Bu kayıt numarası zaten kullanılıyor.");
                return;
            }

            atikID++;
            kayitID++;

            txtAtikAdi.Clear();
            txtAgirlik.Clear();
            txtOzellik.Clear();

            AtiklariListele();
            RaporuGuncelle();

            BilgiGoster("Atık başarıyla sisteme eklendi.");
        }

        // KATEGORİ FİLTRELEME
        private void cmbFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtiklariListele();
        }

        // ATIK TESLİM ETME
        private void btnTeslimEt_Click(object sender, EventArgs e)
        {
            if (dgvAtiklar.SelectedRows.Count == 0)
            {
                UyariGoster("Listeden teslim edilecek atığı seçiniz.");
                return;
            }

            int id = Convert.ToInt32(
                dgvAtiklar.SelectedRows[0].Cells["colKayitNo"].Value);

            string sonuc = servis.AtikTeslimEt(id, merkez);

            AtiklariListele();
            KullanicilariListele();
            RaporuGuncelle();

            BilgiGoster(sonuc);
        }

        // KULLANICILARI LİSTELEME
        private void KullanicilariListele()
        {
            dgvKullanicilar.Rows.Clear();

            foreach (Kullanici kullanici in kullanicilar)
            {
                dgvKullanicilar.Rows.Add(
                    kullanici.KullaniciID,
                    kullanici.AdSoyad,
                    kullanici.KullaniciTipiGetir(),
                    kullanici.Eposta,
                    kullanici.Puan);
            }
        }

        // ATIKLARI LİSTELEME (seçili filtreye göre)
        private void AtiklariListele()
        {
            List<AtikKaydi> kayitlar;

            if (cmbFiltre.SelectedIndex <= 0)
            {
                kayitlar = servis.KayitlariListele();
            }
            else
            {
                // "Beyaz Eşya" kategorisinin sınıf adı BeyazEsya'dır.
                string kategori = cmbFiltre.Text == "Beyaz Eşya"
                    ? "BeyazEsya"
                    : cmbFiltre.Text;

                kayitlar = servis.KategoriyeGoreFiltrele(kategori);
            }

            dgvAtiklar.Rows.Clear();

            foreach (AtikKaydi kayit in kayitlar)
            {
                string kategoriAdi = kayit.Atik is BeyazEsya
                    ? "Beyaz Eşya"
                    : kayit.Atik.GetType().Name;

                // Polimorfizm: Her atık kendi hesaplama metodunu çalıştırır.
                dgvAtiklar.Rows.Add(
                    kayit.KayitID,
                    kayit.Kullanici.AdSoyad,
                    kayit.Atik.AtikAdi,
                    kategoriAdi,
                    kayit.Atik.Agirlik,
                    kayit.Atik.GeriDonusumDegeriHesapla(),
                    kayit.Atik.PuanHesapla(),
                    kayit.TeslimEdildi ? "Teslim Edildi" : "Bekliyor");
            }
        }

        // SİSTEM RAPORU
        private void RaporuGuncelle()
        {
            lblToplamKayitDeger.Text = servis.ToplamKayitSayisi().ToString();
            lblTeslimEdilenDeger.Text = servis.TeslimEdilenKayitSayisi().ToString();
            lblToplamAgirlikDeger.Text = servis.ToplamAtikAgirligi() + " kg";
            lblKullaniciSayisiDeger.Text = kullanicilar.Count.ToString();
        }

        private void BilgiGoster(string mesaj)
        {
            MessageBox.Show(mesaj, "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UyariGoster(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
