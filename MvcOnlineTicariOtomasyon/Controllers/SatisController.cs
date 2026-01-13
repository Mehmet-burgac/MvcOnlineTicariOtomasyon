using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class SatisController : Controller
    {
        // GET: Satis
        Context a = new Context();
        public ActionResult Index()
        {
            var degerler = a.SatisHarekets.ToList();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult Yenisatis()
        {
            List<SelectListItem> deger1 = (from x in a.Uruns.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.UrunAdi,
                                               Value = x.Urunid.ToString()
                                           }).ToList();

            List<SelectListItem> deger2 = (from x in a.Carilers.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.CabinetName+ " " + x.RoomName,
                                               Value = x.Cariid.ToString()
                                           }).ToList();

            List<SelectListItem> deger3 = (from x in a.Personels.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.PersonelAdi+ " " + x.PersonelSoyad,
                                               Value = x.Personelid.ToString()
                                           }).ToList();
            ViewBag.dgr1 = deger1;
            ViewBag.dgr2 = deger2;
            ViewBag.dgr3 = deger3;
            return View();
        }
        [HttpPost]
        public ActionResult Yenisatis(SatisHareket s)
        {
            s.Tarih=DateTime.Parse(DateTime.Now.ToShortDateString());
            a.SatisHarekets.Add(s);
            a.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult SatisGetir(int id)
        {
            List<SelectListItem> deger1 = (from x in a.Uruns.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.UrunAdi,
                                               Value = x.Urunid.ToString()
                                           }).ToList();

            List<SelectListItem> deger2 = (from x in a.Carilers.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.CabinetName + " " + x.RoomName,
                                               Value = x.Cariid.ToString()
                                           }).ToList();

            List<SelectListItem> deger3 = (from x in a.Personels.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.PersonelAdi + " " + x.PersonelSoyad,
                                               Value = x.Personelid.ToString()
                                           }).ToList();
            ViewBag.dgr1 = deger1;
            ViewBag.dgr2 = deger2;
            ViewBag.dgr3 = deger3;
            var deger = a.SatisHarekets.Find(id);
            return View("SatisGetir",deger);
        }
        public ActionResult SatisGuncelle(SatisHareket p)
        {
            var deger = a.SatisHarekets.Find(p.Satisid);
            deger.Cariid = p.Cariid;
            deger.Adet = p.Adet;
            deger.SeriNo = p.SeriNo;
            deger.Personelid = p.Personelid;
            deger.Tarih = p.Tarih;
            deger.ToplamTutar = p.ToplamTutar;
            deger.Urunid = p.Urunid;
            a.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult SatisDetay(int id)
        {
            var degerler = a.SatisHarekets.Where(x => x.Satisid == id).ToList();
            return View(degerler);
        }
        // SatisController.cs
        public ActionResult Yazdir(int id)
        {
            var s = a.SatisHarekets
                     .Include("Urun").Include("Personel").Include("Cari")
                     .FirstOrDefault(x => x.Satisid == id);
            if (s == null) return HttpNotFound();
            return View("SatisYazdir", s); // sade bir yazdırma şablonu
        }

    }
}