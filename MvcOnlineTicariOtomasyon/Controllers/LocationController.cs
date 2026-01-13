using System;
using System.Linq;
using System.Web.Mvc;
using MvcOnlineTicariOtomasyon.Models.Classes;
using NLog; // <-- NLog eklendi

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class LocationController : Controller
    {
        private readonly Context _db = new Context();
        private static readonly ILogger _log = LogManager.GetCurrentClassLogger();

        public ActionResult Index()
        {
            var roots = _db.Locations
               .AsNoTracking()
               .Where(x => x.ParentId == null)
               .OrderBy(x => x.Name)
               .ToList();
            return View(roots);
        }

        [HttpGet]
        public ActionResult Create(int? parentId)
        {
            ViewBag.ParentList = _db.Locations
       .Select(l => new SelectListItem
       {
           Value = l.Id.ToString(),
           Text = l.Name
       })
       .ToList();

            return View(new Location { ParentId = parentId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Location location, string saveAndNew)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _log.Warn("Konum ekleme başarısız! Hatalı veya eksik veri girildi. | Name: {0}, ParentId: {1}",
                               location?.Name, location?.ParentId);

                    TempData["err"] = "Konum eklenemedi, alanları kontrol edin.";
                    LoadParentList(); // ✅ tekrar doldur
                    return View(location);
                }

                _db.Locations.Add(location);
                _db.SaveChanges();

                _log.Info("Yeni konum eklendi. | Id: {0}, Name: {1}, ParentId: {2}",
                          location.Id, location.Name, location.ParentId);

                TempData["ok"] = "Konum başarıyla eklendi.";

                // Eğer Kaydet & Yeni seçilmişse tekrar Create sayfasına yönlendir
                if (!string.IsNullOrEmpty(saveAndNew))
                    return RedirectToAction("Create");

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Konum ekleme sırasında hata oluştu.");
                TempData["err"] = "Bir hata oluştu, lütfen tekrar deneyiniz.";

                LoadParentList(); // ✅ hata durumunda da doldur
                return View(location);
            }
        }

        private void LoadParentList()
        {
            ViewBag.ParentList = _db.Locations
                            .OrderBy(x => x.Name)
                            .Select(x => new SelectListItem
                            {
                                Value = x.Id.ToString(),
                                Text = x.Name
                            })
                            .ToList();
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var loc = _db.Locations.Find(id);
            if (loc == null) return HttpNotFound();
            return View(loc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Location location)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _log.Warn("Konum güncelleme başarısız! Eksik veri. | Id: {0}, Name: {1}",
                               location?.Id, location?.Name);
                    TempData["err"] = "Konum güncellenemedi, alanları kontrol edin.";
                    return View(location);
                }

                _db.Entry(location).State = System.Data.Entity.EntityState.Modified;
                _db.SaveChanges();

                _log.Info("Konum güncellendi. | Id: {0}, Name: {1}", location.Id, location.Name);

                TempData["ok"] = "Konum güncellendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Konum güncelleme sırasında hata oluştu. | Id: {0}", location.Id);
                TempData["err"] = "Bir hata oluştu, lütfen tekrar deneyiniz.";
                return View(location);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var loc = _db.Locations.Find(id);
                if (loc == null)
                {
                    _log.Warn("Silinmek istenen konum bulunamadı! Id: {0}", id);
                    return HttpNotFound();
                }

                _db.Locations.Remove(loc);
                _db.SaveChanges();

                _log.Info("Konum silindi. | Id: {0}, Name: {1}", loc.Id, loc.Name);

                TempData["ok"] = "Konum silindi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Konum silme sırasında hata oluştu. | Id: {0}", id);
                TempData["err"] = "Bir hata oluştu, lütfen tekrar deneyiniz.";
                return RedirectToAction("Index");
            }
        }
        public ActionResult Children(int parentId, int level)
        {
            var children = _db.Locations
                  .AsNoTracking()
                  .Where(x => x.ParentId == parentId)
                  .OrderBy(x => x.Name)
                  .ToList();

            ViewBag.Level = level; // kaçıncı seviye olduğunu gönderebilirsin
            return PartialView("_LocationChildren", children);
        }
        // --- Kök konumlar (parent null olanlar) ---
        public JsonResult LocRoots()
        {
            var roots = _db.Locations
                .Where(x => x.ParentId == null)
                .OrderBy(x => x.Name)
                .Select(x => new { id = x.Id, text = x.Name })
                .ToList();

            return Json(roots, JsonRequestBehavior.AllowGet);
        }

        // --- Alt konumlar ---
        public JsonResult LocChildren(int parentId)
        {
            var kids = _db.Locations
                .Where(x => x.ParentId == parentId)
                .OrderBy(x => x.Name)
                .Select(x => new { id = x.Id, text = x.Name })
                .ToList();

            return Json(kids, JsonRequestBehavior.AllowGet);
        }

        // --- Seçilen konumun yolunu string olarak döndür (örn: Fabrika > Depo > Raf 3) ---
        public string LocPath(int id)
        {
            var loc = _db.Locations.Find(id);
            if (loc == null) return "";

            var path = new System.Collections.Generic.List<string>();
            while (loc != null)
            {
                path.Insert(0, loc.Name);
                loc = loc.Parent;
            }

            return string.Join(" > ", path);
        }

    }
}
