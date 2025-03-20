using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class PasswordController : Controller
    {
        // GET: Password
       Model1 a = new Model1();
        public ActionResult Index()
        {
            var degerler = a.Password.ToList();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult YeniParola()
        {
            return View();
        }
        [HttpPost]
        public ActionResult YeniParola(Password d)
        {
            if (!ModelState.IsValid)
            {
                return View(d); // Eğer ModelState geçerli değilse, hata mesajlarını View'da gösterecek
            }

            try
            {
                a.Password.Add(d);
                a.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Hata oluşursa bir şeyler yapabilirsin
                return Content("Hata: " + ex.Message);
            }
        }
        public ActionResult PasswordSil(int id)
        {
            var par = a.Password.Find(id);
            a.Password.Remove(par);
            a.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult PasswordGetir(int id)
        {
            var pr = a.Password.Find(id);
            return View("PasswordGetir", pr);
        }
        public ActionResult PasswordGuncelle(Password p)
        {
            if (!ModelState.IsValid)
            {
                return View("PasswordGetir", p);
            }

            var pr = a.Password.Find(p.SifreID);

            if (pr == null)
            {
                return HttpNotFound();
            }

            pr.CihazIPAdress = p.CihazIPAdress;
            pr.Departman = p.Departman;
            pr.KullaniciAdi = p.KullaniciAdi;
            pr.Parola = p.Parola;
            pr.RadminKullaniciAdi = p.RadminKullaniciAdi;
            pr.RadminSifre = p.RadminSifre;
            pr.Aciklama = p.Aciklama;
            pr.Durum = p.Durum;

            try
            {
                a.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(e => e.ValidationErrors)
                    .Select(e => $"Alan: {e.PropertyName}, Hata: {e.ErrorMessage}")
                    .ToList();

                return Content("Veri güncellenirken doğrulama hatası oluştu: " + string.Join(", ", errorMessages));
            }
        }


    }
}