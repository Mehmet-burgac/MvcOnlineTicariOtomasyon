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
            var degerler = a.Password.Where(x => x.Durum == true).ToList();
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
                return View(d);
            }

            try
            {
                d.Durum = true; // Yeni kayıt default aktif
                a.Password.Add(d);
                a.SaveChanges();

                TempData["popupTitle"] = "Başarılı";
                TempData["popupMessage"] = "Parola başarıyla eklendi!";
                TempData["popupType"] = "success";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["popupTitle"] = "Hata";
                TempData["popupMessage"] = "Hata: " + ex.Message;
                TempData["popupType"] = "error";

                return RedirectToAction("Index");
            }
        }

        public ActionResult PasswordSil(int id)
        {
            var par = a.Password.Find(id);
            if (par != null)
            {
                par.Durum = false;
                a.SaveChanges();

                TempData["popupTitle"] = "Silindi";
                TempData["popupMessage"] = "Parola başarıyla silindi!";
                TempData["popupType"] = "warning";
            }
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
            pr.Durum = true; // Güncellenince aktif kalsın

            try
            {
                a.SaveChanges();

                TempData["popupTitle"] = "Başarılı";
                TempData["popupMessage"] = "Parola başarıyla güncellendi!";
                TempData["popupType"] = "success";

                return RedirectToAction("Index");
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(e => e.ValidationErrors)
                    .Select(e => $"Alan: {e.PropertyName}, Hata: {e.ErrorMessage}")
                    .ToList();

                TempData["popupTitle"] = "Hata";
                TempData["popupMessage"] = "Doğrulama hatası: " + string.Join(", ", errorMessages);
                TempData["popupType"] = "error";

                return RedirectToAction("Index");
            }
        }


    }
}