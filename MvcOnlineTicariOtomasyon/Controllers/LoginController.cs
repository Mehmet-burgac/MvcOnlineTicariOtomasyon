using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using MvcOnlineTicariOtomasyon.Models.Classes;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class LoginController : Controller
    {
        private readonly Context _db = new Context();

        private static string NormalizeUser(string u)
            => (u ?? "").Trim();

        // ===================== GİRİŞ =====================
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Index(string returnUrl)
        {
            var locations = _db.Locations.ToList();
            return View(locations);
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string kullaniciAdi, string sifre, string returnUrl)
        {
            kullaniciAdi = NormalizeUser(kullaniciAdi);

            var user = _db.Admins.FirstOrDefault(x => x.KullaniciAdi == kullaniciAdi);

            if (user == null || user.Sifre != sifre)
            {
                ModelState.AddModelError("", "Hatalı kullanıcı adı veya şifre.");
                return View();
            }

            FormsAuthentication.SetAuthCookie(user.KullaniciAdi, false);
            Session["KullaniciAdi"] = user.KullaniciAdi;
            Session["Yetki"] = user.Yetki;

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "istatistik");
        }

        // ===================== KAYIT (SADECE ADMIN) =====================
        [SessionRoleAuthorize(Roles = "A")]
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [SessionRoleAuthorize(Roles = "A")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(string kullaniciAdi, string sifre, string sifreTekrar, string yetki)
        {
            try
            {
                string currentRole = Session["Yetki"]?.ToString();

                // Güvenlik - Admin değilse kayıt yapamaz
                if (currentRole != "A")
                {
                    TempData["error"] = "Bu işlem için yetkiniz yok.";
                    return RedirectToAction("Index", "istatistik");
                }

                kullaniciAdi = NormalizeUser(kullaniciAdi);

                if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                    string.IsNullOrWhiteSpace(sifre) ||
                    string.IsNullOrWhiteSpace(sifreTekrar) ||
                    string.IsNullOrWhiteSpace(yetki))
                {
                    TempData["error"] = "Tüm alanlar zorunludur.";
                    return RedirectToAction("Register");
                }

                if (sifre != sifreTekrar)
                {
                    TempData["error"] = "Şifreler eşleşmiyor.";
                    return RedirectToAction("Register");
                }

                if (_db.Admins.Any(a => a.KullaniciAdi == kullaniciAdi))
                {
                    TempData["error"] = "Bu kullanıcı adı zaten kayıtlı.";
                    return RedirectToAction("Register");
                }

                // Sadece A/U/R kabul ediliyor
                var izinli = new[] { "A", "U", "R" };
                if (!izinli.Contains(yetki))
                {
                    TempData["error"] = "Yetki sadece A, U veya R olabilir.";
                    return RedirectToAction("Register");
                }

                var admin = new Admin
                {
                    KullaniciAdi = kullaniciAdi,
                    Sifre = sifre,
                    Yetki = yetki
                };

                _db.Admins.Add(admin);
                _db.SaveChanges();

                TempData["success"] = "✅ Kullanıcı başarıyla eklendi.";
            }
            catch (Exception ex)
            {
                TempData["error"] = "❌ Kayıt sırasında hata oluştu: " + ex.Message;
            }

            return RedirectToAction("Register");
        }

        // ===================== ŞİFREMİ UNUTTUM =====================
        [AllowAnonymous]
        [HttpGet]
        public ActionResult ForgotPassword() => RedirectToAction("Forgot");

        [AllowAnonymous]
        [HttpGet]
        public ActionResult Forgot() => View();

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Forgot(string kullaniciAdi)
        {
            kullaniciAdi = NormalizeUser(kullaniciAdi);
            TempData["ok"] = "Eğer kullanıcı bulunursa sıfırlama bağlantısı oluşturulacaktır.";
            return RedirectToAction("ForgotSent");
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult ForgotSent() => View();

        // ===================== RESET =====================
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Reset(string token)
        {
            return Content("Şifre sıfırlama bu modda desteklenmiyor (hash yok).");
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reset(string token, string yeniSifre, string yeniSifreTekrar)
        {
            return Content("Şifre sıfırlama bu modda desteklenmiyor (hash yok).");
        }

        // ===================== ÇIKIŞ =====================
        [Authorize]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
