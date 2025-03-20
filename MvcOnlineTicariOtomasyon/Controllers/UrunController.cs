using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class UrunController : Controller
    {
        // GET: Urun
        Context a = new Context();
        public ActionResult Index()
        {
            var urunler = a.Uruns.Where(x => x.Durum == true).ToList();
            return View(urunler);
        }
        [HttpGet]
        public ActionResult YeniUrun()
        {
            List<SelectListItem> deger1 = (from x in a.Kategoris.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.KategoriAd,
                                               Value = x.KategoriID.ToString()
                                           }).ToList();
            ViewBag.dgr1=deger1;

            return View();
        }

        [HttpPost]
        public ActionResult YeniUrun(Urun p)
        {
            a.Uruns.Add(p);
            a.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Urunsil(int id)
        {
            var deger = a.Uruns.Find(id);
            deger.Durum = false;
            a.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Urungetir(int id)
        {
            List<SelectListItem> deger1 = (from x in a.Kategoris.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.KategoriAd,
                                               Value = x.KategoriID.ToString()
                                           }).ToList();
            ViewBag.dgr1 = deger1;          
            var urundeger = a.Uruns.Find(id);
            return View("UrunGetir",urundeger);
        }
        public ActionResult UrunGuncelle(Urun p)
        {
            var urn = a.Uruns.Find(p.Urunid);
            urn.Durum = p.Durum;
            urn.AlisFiyati = p.AlisFiyati;
            urn.SatisFiyati = urn.SatisFiyati;
            urn.Kategoriid=p.Kategoriid;
            urn.Stok=p.Stok;
            urn.Marka=p.Marka;
            urn.Model = p.Model;
            urn.UrunAdi=p.UrunAdi;
            urn.UrunGorsel=p.UrunGorsel;
            a.SaveChanges();
            return RedirectToAction("Index");

        }
        public ActionResult UrunListesi()
        {
            var degerler = a.Uruns.ToList();
            return View(degerler);
        }


    }
}