using MvcOnlineTicariOtomasyon.Models.Classes;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity.Validation;

public class CariController : Controller
{
    private readonly Context a = new Context();

    // LIST
    public ActionResult Index()
    {
        var list = a.Carilers.Where(x => x.Durum == true).ToList();
        return View(list);
    }

    // CREATE - GET
    [Authorize(Roles = "A,U")]
    [HttpGet]
    public ActionResult YeniCari() => View(new Cariler());

    // CREATE - POST  (locationLeafId sadece View’dan gelir, DB’ye yazmayız)
    [Authorize(Roles = "A,U")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult YeniCari(Cariler p, int? locationLeafId)
    {
        if (!ModelState.IsValid) return View(p);

        p.Durum = true;

        // hiyerarşik seçimden isimleri üret
        if (locationLeafId.HasValue)
        {
            var leaf = a.Locations.Find(locationLeafId.Value);
            var room = leaf?.ParentId != null ? a.Locations.Find(leaf.ParentId.Value) : null;
            var building = room?.ParentId != null ? a.Locations.Find(room.ParentId.Value) : null;

            p.CabinetName = leaf?.Name;      // en alt
            p.RoomName = room?.Name;      // orta
            p.BuildingName = building?.Name;  // üst
        }

        a.Carilers.Add(p);
        try
        {
            a.SaveChanges();
            TempData["ok"] = "Konum başarıyla eklendi.";
            return RedirectToAction("Index");
        }
        catch (DbEntityValidationException ex)
        {
            foreach (var ve in ex.EntityValidationErrors.SelectMany(e => e.ValidationErrors))
                ModelState.AddModelError(ve.PropertyName, ve.ErrorMessage);
            return View(p);
        }
    }

    // SOFT DELETE
    [Authorize(Roles = "A,U")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult CariSil(int id)
    {
        var cr = a.Carilers.Find(id);
        if (cr == null) return HttpNotFound();
        cr.Durum = false;
        a.SaveChanges();
        TempData["ok"] = "Kayıt pasifleştirildi.";
        return RedirectToAction("Index");
    }

    // EDIT - GET
    [Authorize(Roles = "A,U")]
    [HttpGet]
    public ActionResult CariGetir(int id)
    {
        var cari = a.Carilers.Find(id);
        if (cari == null) return HttpNotFound();
        return View("CariGetir", cari);
    }

    // EDIT - POST  (yine sadece view’dan leaf id gelebilir)
    [Authorize(Roles = "A,U")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult CariGuncelle(Cariler p, int? locationLeafId)
    {
        if (!ModelState.IsValid) return View("CariGetir", p);

        var cari = a.Carilers.Find(p.Cariid);
        if (cari == null) return HttpNotFound();

        // Konumu hiyerarşiden güncelle (seçildiyse)
        if (locationLeafId.HasValue)
        {
            var leaf = a.Locations.Find(locationLeafId.Value);
            var room = leaf?.ParentId != null ? a.Locations.Find(leaf.ParentId.Value) : null;
            var building = room?.ParentId != null ? a.Locations.Find(room.ParentId.Value) : null;

            cari.CabinetName = leaf?.Name;
            cari.RoomName = room?.Name;
            cari.BuildingName = building?.Name;
        }
        else
        {
            // elle düzenlemeyi de korumak istiyorsan:
            cari.CabinetName = p.CabinetName;
            cari.RoomName = p.RoomName;
            cari.BuildingName = p.BuildingName;
        }

        cari.Description = p.Description;
        //cari.Departmmanid = p.Departmmanid;
        cari.Durum = p.Durum;

        a.SaveChanges();
        TempData["ok"] = "Konum güncellendi.";
        return RedirectToAction("Index");
    }

    // ====== KONUM AĞACI JSON UÇLARI ======
    [Authorize(Roles = "A,U")]
    [HttpGet]
    public JsonResult LocRoots()
    {
        var roots = a.Locations
            .Where(l => !l.ParentId.HasValue || l.ParentId == 0)
            .OrderBy(l => l.Name)
            .Select(l => new {
                id = l.Id,
                text = l.Name,
                hasChildren = a.Locations.Any(c => c.ParentId == l.Id)
            }).ToList();
        return Json(roots, JsonRequestBehavior.AllowGet);
    }
    [Authorize(Roles = "A,U")]
    [HttpGet]
    public JsonResult LocChildren(int parentId)
    {
        var kids = a.Locations
            .Where(l => l.ParentId == parentId)
            .OrderBy(l => l.Name)
            .Select(l => new {
                id = l.Id,
                text = l.Name,
                hasChildren = a.Locations.Any(c => c.ParentId == l.Id)
            }).ToList();
        return Json(kids, JsonRequestBehavior.AllowGet);
    }
    [Authorize(Roles = "A,U")]
    [HttpGet]
    public ContentResult LocPath(int id)
    {
        var parts = new System.Collections.Generic.List<string>();
        var cur = a.Locations.Find(id);
        while (cur != null)
        {
            parts.Add(cur.Name);
            cur = cur.ParentId != null && cur.ParentId != 0
                ? a.Locations.Find(cur.ParentId) : null;
        }
        parts.Reverse();
        return Content(string.Join(" / ", parts));
    }
    [Authorize(Roles = "A,U")]
    [HttpGet]
    public ActionResult MusteriSatis(int id)
    {
        // İlgili cari için satışlar
        var satislar = a.SatisHarekets
                        .Where(s => s.Cariid == id)
                        .ToList();

        // Başlıkta göstermek için konum adı
        var cariAd = a.Carilers
                      .Where(c => c.Cariid == id)
                      .Select(c => c.BuildingName + " / " + c.RoomName + " / " + c.CabinetName)
                      .FirstOrDefault();

        ViewBag.cari = cariAd ?? ("Cari #" + id);

        return View(satislar); // Views/Cari/MusteriSatis.cshtml
    }

}
