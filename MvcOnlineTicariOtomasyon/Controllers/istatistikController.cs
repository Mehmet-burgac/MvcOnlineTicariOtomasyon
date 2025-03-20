using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class istatistikController : Controller
    {
        // GET: istatistik
        Context c = new Context();
        public ActionResult Index()
        {
            var deger1 = c.Uruns.Sum(x => x.Stok).ToString();
            ViewBag.d1 = deger1;
            var deger2 = c.Uruns.Count(x => x.UrunAdi == "Switch").ToString();
            ViewBag.d2 = deger2;
            var deger3 = c.Uruns.Where(x => x.UrunAdi == "Askı Aparatı").Sum(x => x.Stok).ToString();
            ViewBag.d3 = deger3;
            var deger4 = c.Uruns.Count(x => x.UrunAdi == "KVM").ToString();
            ViewBag.d4 = deger4;
            var deger5 = c.Uruns.Where(x => x.UrunAdi == "Monitör")
                                .Select(x => (int?)x.Stok) // Nullable tür ile çalış
                                .Sum() ?? 0; // Eğer sonuç null ise 0 döner
            ViewBag.d5 = deger5;
            var deger6 = c.Uruns.Where(x => x.UrunAdi == "Desktop")
                                .Select(x => (int?)x.Stok) // Nullable tür ile çalış
                                .Sum() ?? 0; // Eğer sonuç null ise 0 döner
            ViewBag.d6 = deger6;
            var deger7 = c.Uruns.Where(x => x.UrunAdi == "Moxa Switch")
                                .Select(x => (int?)x.Stok)
                                .Sum() ?? 0;
            ViewBag.d7 = deger7;

            var deger8 = c.Uruns.Where(x => x.UrunAdi == "Klavye-Mouse Set")
                    .Select(x => (int?)x.Stok)
                    .Sum() ?? 0;
            ViewBag.d8 = deger8;

            var deger9 = c.Uruns.Where(x => x.UrunAdi == "Power Supply")
                                 .Select(x => (int?)x.Stok)
                                 .Sum() ?? 0;
            ViewBag.d9 = deger9;

            var deger10 = c.Uruns.Where(x => x.UrunAdi == "Server Güç Kaynağı")
                     .Select(x => (int?)x.Stok)
                     .Sum() ?? 0;
            ViewBag.d10 = deger10;

            var deger11 = c.Uruns.Where(x => x.UrunAdi == "Server Ram")
                     .Select(x => (int?)x.Stok)
                     .Sum() ?? 0;
            ViewBag.d11 = deger11;

            var deger12 = c.Uruns.Where(x => x.UrunAdi == "Server Ram")
                                 .Select(x => (int?)x.Stok)
                                 .Sum() ?? 0;
            ViewBag.d12 = deger12;

            var deger13 = c.Uruns.Where(x => x.UrunAdi == "El Terminali")
                                 .Select(x => (int?)x.Stok)
                                 .Sum() ?? 0;
            ViewBag.d13 = deger13;

            var deger14 = c.Uruns.Where(x => x.UrunAdi == "Accesponint")
                     .Select(x => (int?)x.Stok)
                     .Sum() ?? 0;
            ViewBag.d14 = deger14;

            var deger15 = c.Uruns.Where(x => x.UrunAdi == "HDMI Kablo")
                                 .Select(x => (int?)x.Stok)
                                    .Sum() ?? 0;
            ViewBag.d15 = deger15;

            var deger16 = c.Uruns.Where(x => x.UrunAdi == "Pachtcord Kablo")
                     .Select(x => (int?)x.Stok)
                        .Sum() ?? 0;
            ViewBag.d16 = deger16;

            var deger17 = c.Uruns.Where(x => x.UrunAdi == "Fiber Kablo")
                                 .Select(x => (int?)x.Stok)
                                 .Sum() ?? 0;
            ViewBag.d17 = deger17;

            var deger18 = c.Uruns.Where(x => x.UrunAdi == "Tablet")
                                 .Select(x => (int?)x.Stok)
                                 .Sum() ?? 0;
            ViewBag.d18 = deger18;


            return View();
        }
        public ActionResult ToplamDesktop()
        {
            var desktopList = c.Uruns.Where(x => x.Kategoriid == 3).ToList(); // KategoriID = 1 olanları getir
            return View(desktopList);
        }

    }
}