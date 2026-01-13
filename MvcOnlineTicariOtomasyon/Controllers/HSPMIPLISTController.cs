using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Linq;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class HSPMIPLISTController : Controller
    {
        private readonly Context c = new Context();

        // Listeleme
        public ActionResult Index(string Locations)
        {
            var list = c.Iplists.AsQueryable();

            if (!string.IsNullOrEmpty(Locations))
            {
                list = list.Where(x => x.Locations.ToUpper() == Locations.ToUpper());
                ViewBag.CurrentLocation = Locations;
            }

            return View(list.ToList());
        }

        // Yeni IP GET
        [HttpGet]
        public ActionResult YeniIP(string Locations)
        {
            // location parametresini ViewBag ile gönderelim
            ViewBag.CurrentLocation = Locations;
            return View();
        }

        // Yeni IP POST
        [HttpPost]
        public ActionResult YeniIP(IPlist p, string Locations)
        {
            if (!ModelState.IsValid)
            {
                TempData["popupTitle"] = "Hata";
                TempData["popupMessage"] = "Lütfen gerekli alanları doldurunuz!";
                TempData["popupType"] = "error";
                return View(p);
            }

            p.Tarih = DateTime.Now;
            // Konumu parametreye göre set et
            if (!string.IsNullOrEmpty(Locations))
                p.Locations = Locations;

            c.Iplists.Add(p);
            c.SaveChanges();

            TempData["popupTitle"] = "Başarılı";
            TempData["popupMessage"] = $"{p.Locations} IP başarıyla kaydedildi!";
            TempData["popupType"] = "success";

            return RedirectToAction("Index", new { Locations = p.Locations });
        }

        // IP getir GET
        public ActionResult IPGetir(int id)
        {
            var ip = c.Iplists.Find(id);
            if (ip == null)
            {
                TempData["popupTitle"] = "Hata";
                TempData["popupMessage"] = "IP bulunamadı!";
                TempData["popupType"] = "error";
                return RedirectToAction("Index");
            }
            return View("IPGetir", ip);
        }

        // IP getir POST (güncelleme)
        [HttpPost]
        public ActionResult IPGetir(IPlist p)
        {
            var ip = c.Iplists.Find(p.ID);
            if (ip == null)
            {
                TempData["popupTitle"] = "Hata";
                TempData["popupMessage"] = "Kayıt bulunamadı!";
                TempData["popupType"] = "error";
                return RedirectToAction("Index");
            }
            ip.Locations = p.Locations;
            ip.Equipment_Name = p.Equipment_Name;
            ip.IP_Adress = p.IP_Adress;
            ip.Device_Name = p.Device_Name;
            ip.Description = p.Description;
            ip.VLan_List = p.VLan_List;
            ip.Tarih = DateTime.Now; // güncelleme tarihini de yenileyebilirsin

            c.SaveChanges();

            TempData["popupTitle"] = "Başarılı";
            TempData["popupMessage"] = $"{ip.Locations} IP bilgileri güncellendi!";
            TempData["popupType"] = "success";

            return RedirectToAction("Index", new { location = ip.Locations });
        }
    }
}
