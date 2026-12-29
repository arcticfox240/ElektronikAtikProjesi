using System;
using System.Collections.Generic;
using System.Linq;
using ElektronikAtikProjesi.Core.Models;

namespace ElektronikAtikProjesi.Core.Services
{
    public class AtikYonetimServisi
    {
        
        private List<AtikKaydi> kayitlar;

        public AtikYonetimServisi()
        {
            kayitlar = new List<AtikKaydi>();
        }

        
        public bool AtikEkle(
            int kayitID,
            Kullanici kullanici,
            ElektronikAtik atik)
        {
            
            if (kayitlar.Any(x => x.KayitID == kayitID))
            {
                return false;
            }

            AtikKaydi yeniKayit =
                new AtikKaydi(kayitID, kullanici, atik);

            kayitlar.Add(yeniKayit);

            return true;
        }

        
        public List<AtikKaydi> KayitlariListele()
        {
            
            return kayitlar.ToList();
        }

        
        public List<AtikKaydi> KategoriyeGoreFiltrele(string kategori)
        {
            List<AtikKaydi> sonuc = new List<AtikKaydi>();

            foreach (AtikKaydi kayit in kayitlar)
            {
                string atikTuru = kayit.Atik.GetType().Name;

                if (atikTuru.Equals(
                    kategori,
                    StringComparison.OrdinalIgnoreCase))
                {
                    sonuc.Add(kayit);
                }
            }

            return sonuc;
        }

        
        public string AtikTeslimEt(
            int kayitID,
            GeriDonusumMerkezi merkez)
        {
            AtikKaydi kayit = kayitlar.Find(
                x => x.KayitID == kayitID);

            if (kayit == null)
                return "Atık kaydı bulunamadı.";

            if (kayit.TeslimEdildi)
                return "Bu atık zaten teslim edilmiş.";

            string sonuc = merkez.AtigiIsle(kayit.Atik);

            int puan = kayit.Atik.PuanHesapla();

            kayit.Kullanici.PuanEkle(puan);

            kayit.TeslimDurumunuGuncelle();

            return sonuc + "\nKullanıcı " +
                   puan + " puan kazandı.";
        }

        
        public decimal ToplamAtikAgirligi()
        {
            return kayitlar
                .Where(x => x.TeslimEdildi)
                .Sum(x => x.Atik.Agirlik);
        }

        
        public int ToplamKayitSayisi()
        {
            return kayitlar.Count;
        }

        
        public int TeslimEdilenKayitSayisi()
        {
            return kayitlar.Count(x => x.TeslimEdildi);
        }

       
        public AtikKaydi KayitBul(int kayitID)
        {
            return kayitlar.Find(x => x.KayitID == kayitID);
        }
    }
}
