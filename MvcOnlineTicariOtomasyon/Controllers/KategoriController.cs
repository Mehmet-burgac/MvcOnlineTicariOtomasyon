using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcOnlineTicariOtomasyon.Models.Classes;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class KategoriController : Controller
    {
        // GET: Kategori
        Context a = new Context();
        
        public ActionResult Index()
        {
            var list = a.Kategoris.ToList();
            return View(list);
        }
        [HttpGet]
        public ActionResult KategoriEkle()
        {
           
            return View();
        }
        [HttpPost]
        public ActionResult KategoriEkle(Kategori k)
        {          
            a.Kategoris.Add(k);
            a.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult KategoriSil(int id)
        {
            var ktg = a.Kategoris.Find(id);
            a.Kategoris.Remove(ktg);
            a.SaveChanges();
            return RedirectToAction("Index");

        }

        public ActionResult KategoriGetir(int id)
        {
            var kategori = a.Kategoris.Find(id);
            return View("KategoriGetir",kategori);
        }
        public ActionResult KategoriGuncelle(Kategori k)
        {
            var ktgr = a.Kategoris.Find(k.KategoriID);
            ktgr.KategoriAd = k.KategoriAd;
            a.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}