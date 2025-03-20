using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class CariController : Controller
    {
        // GET: Cari
        Context a = new Context();
        public ActionResult Index()
        {
            var list = a.Carilers.Where(x=>x.Durum ==true).ToList();
            return View(list);
        }
        [HttpGet]

        public ActionResult YeniCari()
        {
            return View();
        }
        [HttpPost]
        public ActionResult YeniCari(Cariler p)
        {
            p.Durum = true;
            a.Carilers.Add(p);
            a.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult CariSil(int id)
        {
            var cr = a.Carilers.Find(id);
            cr.Durum = false;
            a.SaveChanges();
            return RedirectToAction("Index");

        }
        public ActionResult CariGetir (int id)
        {
            var cari = a.Carilers.Find(id);
            return View("CariGetir",cari);
        }
        public ActionResult CariGuncelle(Cariler p)
        {
            if (!ModelState.IsValid)
            {
                return View("CariGetir");
            }
            var cari = a.Carilers.Find(p.Cariid);
            cari.CariAd=p.CariAd;
            cari.CariSoyad=p.CariSoyad;
            cari.CariSehir=p.CariSehir;
            cari.CariMail=p.CariMail;
            a.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult MusteriSatis(int id)
        {
            var degerler= a.SatisHarekets.Where(x=>x.Cariid==id).ToList();
            var cr = a.Carilers.Where(x => x.Cariid == id).Select(y => y.CariAd + " " + y.CariSoyad).FirstOrDefault();
            ViewBag.cari = cr;
            return View(degerler);
        }       
    }
}