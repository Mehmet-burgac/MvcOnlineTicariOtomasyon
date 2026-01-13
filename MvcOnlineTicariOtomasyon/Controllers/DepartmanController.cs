using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class DepartmanController : Controller
    {
        // GET: Departman
        Context a = new Context();
        public ActionResult Index()
        {
            var degerler = a.Departmans.Where(x=>x.Durum==true).ToList();
            return View(degerler);
        }
        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpGet]
        public ActionResult DepartmanEkle()
        {
            return View();
        }
        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpPost] 
        public ActionResult DepartmanEkle(Departman d)
        {
           a.Departmans.Add(d);
            a.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult DepartmanSil(int id)
        {
            var dep = a.Departmans.Find(id);
            dep.Durum = false;
            a.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult DepartmanGetir(int id)
        {
            var dpt = a.Departmans.Find(id);
            return View("DepartmanGetir",dpt);
        }
        public ActionResult DepartmanGuncelle(Departman p)
        {
            var dptms = a.Departmans.Find(p.Departmmanid);
            dptms.DepartmanAd = p.DepartmanAd;
            a.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult DepartmanDetay(int id)
        {
            var degerler=a.Personels.Where(x => x.Departmmanid == id).ToList();
            var dpt=a.Departmans.Where(x => x.Departmmanid==id).Select(y=>y.DepartmanAd).FirstOrDefault();
            ViewBag.d = dpt;
            return View(degerler);
        }

        public ActionResult DepartmanPersonelSatis(int id)
        {
            var degerler=a.SatisHarekets.Where(x => x.Personelid == id).ToList();
            var per = a.Personels.Where(x => x.Personelid == id).Select(y => y.PersonelAdi + " " + y.PersonelSoyad).FirstOrDefault();
            ViewBag.dp=per;
            return View(degerler);
        }

    }
}