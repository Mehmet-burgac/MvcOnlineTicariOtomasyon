using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class PersonelController : Controller
    {
        // GET: Personel
        Context a = new Context();
        public ActionResult Index()
        {
            var degerler = a.Personels.ToList();
            return View(degerler);
        }

        [HttpGet]
        public ActionResult PersonelEkle()
        {
            List<SelectListItem> deger1 = (from x in a.Departmans.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.DepartmanAd,
                                               Value = x.Departmmanid.ToString()
                                           }).ToList();
            ViewBag.dgr1 = deger1;
           
            return View();
        }

        [HttpPost]
        public ActionResult PersonelEkle(Personel p)
        {
            a.Personels.Add(p);
            a.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult PersonelGetir(int id)
        {
            List<SelectListItem> deger1 = (from x in a.Departmans.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.DepartmanAd,
                                               Value = x.Departmmanid.ToString()
                                           }).ToList();
            ViewBag.dgr1 = deger1;
            var prs = a.Personels.Find(id);
            return View("PersonelGetir",prs);
        }
        public ActionResult PersonelGuncelle(Personel p)
        {
            var prsn = a.Personels.Find(p.Personelid);
            prsn.PersonelAdi=p.PersonelAdi;
            prsn.PersonelSoyad=p.PersonelSoyad;
            prsn.PersonelGorsel=p.PersonelGorsel;
            prsn.Departmmanid=p.Departmmanid;
            a.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}