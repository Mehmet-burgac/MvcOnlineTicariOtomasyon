using MvcOnlineTicariOtomasyon.Models.Classes;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using System.Collections.Generic;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize]
    public class istatistikController : Controller
    {
        private readonly Context c = new Context();

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.d1 = c.Uruns.Count(u => u.Durum);
            // Örnek sayaçlar:
            ViewBag.d2 = c.Uruns.Include(u => u.Kategori)
                                .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "SWİTCH");
            ViewBag.d3 = c.Uruns.Include(u => u.Kategori)
                                .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "ASKI APARATI");
            ViewBag.d4 = c.Uruns.Include(u => u.Kategori)
                                .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "KVM");
            ViewBag.d5 = c.Uruns.Include(u => u.Kategori)
                                .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "MONİTÖR");
            ViewBag.d6 = c.Uruns.Include(u => u.Kategori)
                                .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "DESKTOP");
            ViewBag.d7 = c.Uruns.Include(u => u.Kategori)
                                .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "POWER SUPPLY");
            ViewBag.d8 = c.Uruns.Include(u => u.Kategori)
                                .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "KABLO");
            ViewBag.d9 = c.Uruns.Include(u => u.Kategori)
                                .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "CLIENT");
            ViewBag.d10 = c.Uruns.Include(u => u.Kategori)
                                .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "STORAGE");
            ViewBag.d11 = c.Uruns.Include(u => u.Kategori)
                               .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "SERVER RAM");
            ViewBag.d12 = c.Uruns.Include(u => u.Kategori)
                              .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "SERVER DİSK");
            ViewBag.d13 = c.Uruns.Include(u => u.Kategori)
                              .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "EL TERMİNALİ");
            ViewBag.d14 = c.Uruns.Include(u => u.Kategori)
                              .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "ACCESPOİNT");
            ViewBag.d15 = c.Uruns.Include(u => u.Kategori)
                              .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "HDMI KABLO");
            ViewBag.d16 = c.Uruns.Include(u => u.Kategori)
                              .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "PATCHCORD KABLO");
            ViewBag.d17 = c.Uruns.Include(u => u.Kategori)
                              .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "FİBER KABLO");
            ViewBag.d18 = c.Uruns.Include(u => u.Kategori)
                              .Count(u => u.Durum && u.Kategori.KategoriAd.ToUpper() == "TABLET");
            return View();
        }

        // >>> BURASI: Hem ürün adına hem kategori adına göre filtre
        [HttpGet]
        public ActionResult ToplamDesktop(int? kategoriId = null, string urunAdi = null)
        {
            urunAdi = (urunAdi ?? "").Trim();

            var q = c.Uruns
                     .Include(u => u.Kategori)
                     .Where(u => u.Durum);

            if (!string.IsNullOrWhiteSpace(urunAdi))
                q = q.Where(u => u.UrunAdi.Contains(urunAdi) ||
                                 u.Marka.Contains(urunAdi) ||
                                 u.Model.Contains(urunAdi) ||
                                 u.SeriNo.Contains(urunAdi));

            if (kategoriId.HasValue)
            {
                // parent + tüm descendants
                var ids = GetDescendantIds(kategoriId.Value);
                q = q.Where(u => ids.Contains(u.Kategoriid));
                ViewBag.KategoriAd = c.Kategoris.Where(k => k.KategoriID == kategoriId)
                                                .Select(k => k.KategoriAd).FirstOrDefault();
            }
            else
            {
                ViewBag.KategoriAd = null; // d1: tüm ürünler
            }

            ViewBag.UrunAdi = urunAdi;
            return View(q.OrderBy(u => u.UrunAdi).ToList());
        }
        // Yardımcı: ağaçtaki tüm alt ID'leri topla (basit ve hızlı)
        private List<int> GetDescendantIds(int rootId)
        {
            // tek çekim — küçük/mid datasetlerde çok pratik
            var all = c.Kategoris.Select(k => new { k.KategoriID, k.ParentKategoriID }).ToList();

            var ids = new List<int> { rootId };
            var stack = new Stack<int>();
            stack.Push(rootId);

            while (stack.Count > 0)
            {
                var pid = stack.Pop();
                var children = all.Where(k => k.ParentKategoriID == pid).Select(k => k.KategoriID);
                foreach (var cid in children)
                {
                    if (!ids.Contains(cid)) { ids.Add(cid); stack.Push(cid); }
                }
            }

            return ids;

        }
    }
}
