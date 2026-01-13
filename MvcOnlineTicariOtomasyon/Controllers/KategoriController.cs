using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize]
    public class KategoriController : Controller
    {
        private readonly Context a = new Context();

        // ===== Helpers =====
        private IEnumerable<SelectListItem> BuildParentList(int? selected = null, int? excludeId = null)
        {
            return a.Kategoris.AsNoTracking()
                .Where(k => excludeId == null || k.KategoriID != excludeId.Value)
                .OrderBy(k => k.KategoriAd)
                .Select(k => new SelectListItem
                {
                    Text = k.KategoriAd,
                    Value = k.KategoriID.ToString(),
                    Selected = (selected != null && k.KategoriID == selected.Value)
                })
                .ToList();
        }

        private bool HasChildren(int id, Dictionary<int, int> childLookup) =>
            childLookup.ContainsKey(id);

        private bool HasProducts(int id, Dictionary<int, int> productLookup) =>
            productLookup.ContainsKey(id);

        private bool IsDescendantOf(int id, int possibleAncestorId)
        {
            var allCats = a.Kategoris.AsNoTracking()
                .Select(x => new { x.KategoriID, x.ParentKategoriID })
                .ToList();

            var lookup = allCats.ToDictionary(x => x.KategoriID, x => x.ParentKategoriID);
            int? current = lookup.ContainsKey(id) ? lookup[id] : null;

            while (current != null)
            {
                if (current.Value == possibleAncestorId) return true;
                current = lookup.ContainsKey(current.Value) ? lookup[current.Value] : null;
            }
            return false;
        }

        // ===== List =====
        public ActionResult Index(int? parentId = null)
        {
            var list = a.Kategoris.AsNoTracking()
                        .Where(k => k.ParentKategoriID == parentId)
                        .OrderBy(k => k.KategoriAd)
                        .ToList();

            ViewBag.ParentId = parentId;
            ViewBag.ParentAd = parentId == null
                ? "Kategoriler"
                : a.Kategoris.Where(x => x.KategoriID == parentId)
                             .Select(x => x.KategoriAd).FirstOrDefault();

            return View(list);
        }

        // ===== Create =====
        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpGet]
        public ActionResult KategoriEkle(int? parentId = null)
        {
            ViewBag.Parents = BuildParentList(parentId);
            return View(new Kategori { ParentKategoriID = parentId });
        }

        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult KategoriEkle(Kategori k, string go)
        {
            if (string.IsNullOrWhiteSpace(k.KategoriAd))
            {
                ModelState.AddModelError("", "Kategori adı zorunlu.");
                ViewBag.Parents = BuildParentList(k.ParentKategoriID);
                return View(k);
            }

            a.Kategoris.Add(k);
            a.SaveChanges();
            TempData["popupTitle"] = "Başarılı";
            TempData["popupMessage"] = "Kategori Eklendi.";
            TempData["popupType"] = "success"; 

            return (go == "saveAndNew")
                ? RedirectToAction("KategoriEkle", new { parentId = k.ParentKategoriID })
                : RedirectToAction("Index", new { parentId = k.ParentKategoriID });
        }

        // ===== Edit =====
        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpGet]
        public ActionResult KategoriGetir(int id)
        {
            var kategori = a.Kategoris.Find(id);
            if (kategori == null) return HttpNotFound();

            ViewBag.Parents = BuildParentList(kategori.ParentKategoriID, excludeId: id);
            return View(kategori);
        }
        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult KategoriGuncelle(Kategori k)
        {
            var ktgr = a.Kategoris.Find(k.KategoriID);
            if (ktgr == null) return HttpNotFound();

            if (k.ParentKategoriID != null && IsDescendantOf(k.ParentKategoriID.Value, k.KategoriID))
            {
                ModelState.AddModelError("", "Bir kategori kendi altına taşınamaz.");
            }

            bool duplicate = a.Kategoris.Any(x =>
                x.KategoriID != k.KategoriID &&
                x.ParentKategoriID == k.ParentKategoriID &&
                x.KategoriAd == k.KategoriAd);

            if (duplicate)
                ModelState.AddModelError("", "Bu üst kategori altında aynı isim zaten var.");

            if (!ModelState.IsValid)
            {
                ViewBag.Parents = BuildParentList(k.ParentKategoriID, excludeId: k.KategoriID);
                return View("KategoriGetir", k);
            }

            ktgr.KategoriAd = k.KategoriAd;
            ktgr.ParentKategoriID = k.ParentKategoriID;
            a.SaveChanges();

            TempData["popupTitle"] = "Başarılı";
            TempData["popupMessage"] = "Kategori guncellendi.";
            TempData["popupType"] = "success";
            return RedirectToAction("Index", new { parentId = ktgr.ParentKategoriID });
        }

        // ===== Delete =====
        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult KategoriSil(int id)
        {
            var kat = a.Kategoris.Find(id);
            if (kat == null) return HttpNotFound();

            var childLookup = a.Kategoris
                .GroupBy(c => c.ParentKategoriID)
                .ToDictionary(g => g.Key ?? 0, g => g.Count());

            var productLookup = a.Uruns.Where(u => u.Durum)
                .GroupBy(u => u.Kategoriid)
                .ToDictionary(g => g.Key, g => g.Count());

            if (HasChildren(id, childLookup))
            {
                TempData["err"] = "Alt kategorileri olan bir kategori silinemez.";
                return RedirectToAction("Index", new { parentId = kat.ParentKategoriID });
            }
            if (HasProducts(id, productLookup))
            {
                TempData["err"] = "Bu kategoriye bağlı aktif ürünler var. Önce ürünleri taşıyın/silin.";
                return RedirectToAction("Index", new { parentId = kat.ParentKategoriID });
            }

            a.Kategoris.Remove(kat);
            a.SaveChanges();

            TempData["popupTitle"] = "Başarılı";
            TempData["popupMessage"] = "Kategori silindi.";
            TempData["popupType"] = "success";

            return RedirectToAction("Index", new { parentId = kat.ParentKategoriID });
        }

        // KÖKLER
        
        [HttpGet]
        public ActionResult Index()
        {
            var roots = a.Kategoris.AsNoTracking()
                .Where(k => k.ParentKategoriID == null)
                .OrderBy(k => k.KategoriAd)
                .ToList();

            return View(roots);
        }


        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpGet]
        public ActionResult Children(int parentId, int level = 1)
        {
            var kids = a.Kategoris.AsNoTracking()
                .Where(k => k.ParentKategoriID == parentId)
                .OrderBy(k => k.KategoriAd)
                .ToList();

            ViewBag.Level = level;
            return PartialView("_KategoriRows", kids);
        }

        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpGet]
        [AllowAnonymous]
        public JsonResult CatRoots()
        {
            var childLookup = a.Kategoris
                .GroupBy(c => c.ParentKategoriID)
                .ToDictionary(g => g.Key ?? 0, g => g.Count());

            var roots = a.Kategoris
                .Where(k => !k.ParentKategoriID.HasValue || k.ParentKategoriID == 0)
                .OrderBy(k => k.KategoriAd)
                .AsEnumerable()   // 🔴 buradan sonra sorgu SQL değil, bellek LINQ
                .Select(k => new
                {
                    id = k.KategoriID,
                    text = k.KategoriAd,
                    hasChildren = childLookup.ContainsKey(k.KategoriID)
                })
                .ToList();

            return Json(roots, JsonRequestBehavior.AllowGet);
        }
        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpGet]
        [AllowAnonymous]
        public JsonResult CatChildren(int parentId)
        {
            var childLookup = a.Kategoris
                .GroupBy(c => c.ParentKategoriID)
                .ToDictionary(g => g.Key ?? 0, g => g.Count());

            var kids = a.Kategoris
                .Where(k => k.ParentKategoriID == parentId)
                .OrderBy(k => k.KategoriAd)
                .AsEnumerable()   // 🔴 buradan sonra sorgu SQL değil, bellek LINQ
                .Select(k => new
                {
                    id = k.KategoriID,
                    text = k.KategoriAd,
                    hasChildren = childLookup.ContainsKey(k.KategoriID)
                })
                .ToList();

            return Json(kids, JsonRequestBehavior.AllowGet);
        }
        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpGet]
        [AllowAnonymous]
        public ContentResult CatPath(int id)
        {
            var parts = new List<string>();
            var cur = a.Kategoris.Find(id);
            while (cur != null)
            {
                parts.Add(cur.KategoriAd);
                cur = (cur.ParentKategoriID.HasValue && cur.ParentKategoriID != 0)
                    ? a.Kategoris.Find(cur.ParentKategoriID)
                    : null;
            }
            parts.Reverse();
            return Content(string.Join(" / ", parts));
        }
    }
}
