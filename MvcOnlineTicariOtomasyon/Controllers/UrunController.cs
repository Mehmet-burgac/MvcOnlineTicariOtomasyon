// Controllers/UrunController.cs
using Microsoft.Extensions.Options;
using MvcOnlineTicariOtomasyon.Models.Classes;
using MvcOnlineTicariOtomasyon.Models.ViewModels;
using NLog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class UrunController : Controller
    {
        [Required(ErrorMessage = "Ürün adı zorunludur")]
        public string UrunAdi { get; set; }

        [Required(ErrorMessage = "Kategori seçmelisiniz")]
        public int? Kategoriid { get; set; }   // int? önemli

        [Required(ErrorMessage = "Konum seçmelisiniz")]
        public int? LocationId { get; set; }   //int? önemli

        [Required(ErrorMessage = "Stok girilmelidir")]
        public short? Stok { get; set; }       //null olabilir hata versin

        private readonly Context _db = new Context();
        private static readonly ILogger _log = LogManager.GetCurrentClassLogger();
        private const string UploadImageRoot = "~/Uploads/Images"; // <— TEPEDE

        // ---- Sabitler ----
        private const int MaxUploadBytes = 10 * 1024 * 1024; // 10 MB
        private static readonly HashSet<string> AllowedExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { ".jpg", ".jpeg", ".png", ".gif", ".pdf", ".xlsx", ".doc" };

        private const string TempOk = "ok";
        private const string TempErr = "err";

        // ---------- LIST ----------
        public ActionResult Index()
        {
            _log.Info("UrunController.Index açıldı.");
            var urunler = _db.Uruns.Where(x => x.Durum == true).ToList();
            return View(urunler);
        }

        // ---------- CREATE (GET) ----------
        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpGet]
        public ActionResult YeniUrun()
        {
            var model = new Urun
            {
                Durum = true
            };
            ViewBag.dgr1 = GetKategoriSelectList();
            ViewBag.LocationList = GetLocationSelectList(); // 🔥 Konum listesi
            return View(model);
        }

        private dynamic GetLocationSelectList()
        {
            return _db.Locations
                          .OrderBy(x => x.Name) // ✦ Lokasyonun görünen alanı "Name"
                          .Select(x => new SelectListItem
                          {
                              Text = x.Name,          // Kullanıcıya gösterilecek ad
                              Value = x.Id.ToString() // Veritabanına kaydedilecek Id
                          })
                          .ToList();
        }


        // ---------- CREATE (POST) ----------
        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult YeniUrun(
            Urun p,
            HttpPostedFileBase UrunGorselFile,            // <— tek görsel inputu
            IEnumerable<HttpPostedFileBase> files)        // <— doküman input(ları) (name="files")

        {
            if (p.Kategoriid == null || p.Kategoriid == 0)
            {
                ModelState.AddModelError("Kategoriid", "Kategori seçmeden kayıt yapılamaz.");
            }

            if (p.LocationId == null || p.LocationId == 0)
            {
                ModelState.AddModelError("LocationId", "Konum seçmeden kayıt yapılamaz.");
            }
            try
            {
                // 1) ModelState kontrolü
                if (!ModelState.IsValid)
                {
                    var hatalar = string.Join(" | ",
                        ModelState.Values.SelectMany(v => v.Errors)
                                         .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                                                       ? (e.Exception?.Message ?? "Geçersiz alan")
                                                       : e.ErrorMessage));

                    _log.Warn("YeniUrun -> ModelState geçersiz: {Hatalar}", hatalar);
                    TempData[TempErr] = "Form hatalı: " + hatalar;

                    ViewBag.dgr1 = GetKategoriSelectList();
                    ViewBag.LocationList = GetLocationSelectList(); // 🔥 Konum listesi
                    return View(p);
                }

                // 2) Doküman (opsiyonel): ilk geçerli dosyayı oku
                byte[] docBytes = null; string docName = null;
                if (TryGetSingleFileBytes(files, out var fileBytes, out var fileName, out var fileError))
                {
                    docBytes = fileBytes;
                    docName = Path.GetFileName(fileName);
                    p.Documents = docBytes; // DB'ye varbinary olarak yazmak istiyorsan kalsın
                    _log.Info("YeniUrun -> Doküman alındı: {FileName}", docName);
                }
                else if (!string.IsNullOrEmpty(fileError))
                {
                    _log.Warn("YeniUrun -> Doküman doğrulama uyarısı: {Warn}", fileError);
                    TempData[TempErr] = "Doküman yüklenemedi: " + fileError;



                    ViewBag.dgr1 = GetKategoriSelectList();
                    ViewBag.LocationList = GetLocationSelectList(); // 🔥 Konum listesi
                    return View(p);
                }

                // 3) Ürünü kaydet -> Id oluşsun
                _db.Uruns.Add(p);
                _db.SaveChanges();
                _log.Info("YeniUrun -> Ürün kaydedildi (ID={Id}, Ad={Ad})", p.Urunid, p.UrunAdi);

                // 4) Dokümanı DISKE yaz (Index klasörden listeliyorsan gerekli)
                if (docBytes != null && !string.IsNullOrEmpty(docName))
                {
                    var docFolder = Server.MapPath($"~/Uploads/Documents/{p.Urunid}");
                    if (!Directory.Exists(docFolder)) Directory.CreateDirectory(docFolder);

                    var targetPath = GetNonConflictingPath(docFolder, docName);
                    System.IO.File.WriteAllBytes(targetPath, docBytes);

                    _log.Info("YeniUrun -> Doküman diske kaydedildi: {Path}", targetPath);
                }

                // 5) Görsel (opsiyonel): diske yaz ve UrunGorsel yolunu ayarla
                if (UrunGorselFile != null && UrunGorselFile.ContentLength > 0)
                {
                    var imgExt = Path.GetExtension(UrunGorselFile.FileName)?.ToLowerInvariant();
                    var allowedImg = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                    if (!allowedImg.Contains(imgExt))
                    {
                        TempData[TempErr] = "Görsel için izin verilmeyen uzantı: " + imgExt;

                        ViewBag.dgr1 = GetKategoriSelectList();
                        ViewBag.LocationList = GetLocationSelectList(); // 🔥 Konum listesi
                        return View(p);
                    }
                    if (UrunGorselFile.ContentLength > MaxUploadBytes)
                    {
                        TempData[TempErr] = "Görsel 10 MB sınırını aşıyor.";
                        ViewBag.dgr1 = GetKategoriSelectList();
                        ViewBag.LocationList = GetLocationSelectList(); // 🔥 Konum listesi
                        return View(p);
                    }

                    var imgFolder = Server.MapPath($"{UploadImageRoot}/{p.Urunid}");
                    if (!Directory.Exists(imgFolder)) Directory.CreateDirectory(imgFolder);

                    var imgSafeName = Path.GetFileName(UrunGorselFile.FileName);
                    var imgTarget = GetNonConflictingPath(imgFolder, imgSafeName);

                    UrunGorselFile.SaveAs(imgTarget);

                    // Razor'da @Url.Content ile çözülecek sanal yol
                    p.UrunGorsel = $"{UploadImageRoot}/{p.Urunid}/{Path.GetFileName(imgTarget)}";
                    _db.SaveChanges();

                    _log.Info("YeniUrun -> Görsel kaydedildi: {Path}", imgTarget);
                }

                TempData[TempOk] = $"Ürün kaydedildi. ID={p.Urunid}, Ad={p.UrunAdi}"
                                 + (string.IsNullOrEmpty(docName) ? "" : $" | Doküman: {docName}");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _log.Error(ex, "YeniUrun -> Beklenmeyen hata");
                TempData[TempErr] = "Kayıt sırasında hata: " + FlattenException(ex);

                ViewBag.dgr1 = GetKategoriSelectList();
                var locationList = GetLocationSelectList(); // 🔥 Konum listesi
                return View(p);
            }
        }

        // ----------------- yardımcılar -----------------

        /// <summary> Aynı isim varsa (1), (2)... ekleyerek benzersiz dosya yolu üretir. </summary>
        private static string GetNonConflictingPath(string folder, string fileName)
        {
            var safe = Path.GetFileName(fileName);
            var path = Path.Combine(folder, safe);

            if (!System.IO.File.Exists(path)) return path;

            var name = Path.GetFileNameWithoutExtension(safe);
            var ext = Path.GetExtension(safe);
            int i = 1;
            do
            {
                path = Path.Combine(folder, $"{name}({i++}){ext}");
            } while (System.IO.File.Exists(path));

            return path;
        }

        /// <summary> Exception + InnerException mesajlarını tek satır birleştirir. </summary>
        private static string FlattenException(Exception e)
        {
            var msgs = new List<string>();
            for (var cur = e; cur != null; cur = cur.InnerException)
                if (!string.IsNullOrWhiteSpace(cur.Message)) msgs.Add(cur.Message);
            return string.Join(" | ", msgs.Distinct());
        }

        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpGet]
        public ActionResult UrunGuncelle(int id)
        {
            var urun = _db.Uruns.Find(id);
            if (urun == null)
            {
                TempData["err"] = "Ürün bulunamadı.";
                return RedirectToAction("Index");
            }

            var vm = new UrunGuncelleVM
            {
                Urun = urun,
                LocationId = urun.LocationId,   // ürünün seçili konumu
                LocationList = _db.Locations
                                  .OrderBy(x => x.Name)
                                  .Select(x => new SelectListItem
                                  {
                                      Value = x.Id.ToString(),
                                      Text = x.Name
                                  }).ToList()
            };

            return View(vm);

        }

        [SessionRoleAuthorize(Roles = "A,U")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UrunGuncelle(UrunGuncelleVM model)
        {
            if (!ModelState.IsValid)
            {
                // Tekrar doldurulmalı ki sayfa hata durumunda çökmemeli
                model.LocationList = _db.Locations
                                       .OrderBy(x => x.Name)
                                       .Select(x => new SelectListItem
                                       {
                                           Value = x.Id.ToString(),
                                           Text = x.Name
                                       }).ToList();
                return View(model);
            }

            if (model.Urun == null)
            {
                TempData["err"] = "Urun null geldi!";
                return RedirectToAction("Index");
            }

            var entity = _db.Uruns.Find(model.Urun.Urunid);
            if (entity == null)
            {
                TempData["err"] = "Ürün bulunamadı.";
                return RedirectToAction("Index");
            }

            // Güncelle
            entity.UrunAdi = model.Urun.UrunAdi;
            entity.Marka = model.Urun.Marka;
            entity.Model = model.Urun.Model;
            entity.Stok = model.Urun.Stok;
            entity.Kategoriid = model.Urun.Kategoriid;
            entity.SeriNo = model.Urun.SeriNo;
            entity.UrunAdres = model.Urun.UrunAdres;
            entity.Description = model.Urun.Description;


            // Konum güncelle
            entity.LocationId = model.LocationId;

            _db.SaveChanges();

            TempData["ok"] = "Ürün güncellendi.";
            return RedirectToAction("Index");
        }
        [SessionRoleAuthorize(Roles = "A,U")]
        public ActionResult Urunsil(int id)
        {
            try
            {
                var u = _db.Uruns.Find(id);
                if (u == null)
                {
                    _log.Warn("Urunsil -> Ürün bulunamadı. Id={Id}", id);
                    TempData[TempErr] = "Silinecek ürün bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                u.Durum = false;
                _db.SaveChanges();

                _log.Info("Urunsil -> Ürün pasife alındı. Id={Id}", id);
                TempData[TempOk] = "Ürün silindi.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Urunsil -> Hata.");
                TempData[TempErr] = "Silme işlemi sırasında hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }

        // ---------- Helpers ----------
        private List<SelectListItem> GetKategoriSelectList()
        {
            return _db.Kategoris
                      .OrderBy(x => x.KategoriAd)
                      .Select(x => new SelectListItem
                      {
                          Text = x.KategoriAd,
                          Value = x.KategoriID.ToString()
                      })
                      .ToList();
        }

        /// <summary>
        /// Yalnızca ilk geçerli dosyayı okur. Geçerli değilse hata mesajını döndürür.
        /// </summary>
        private bool TryGetSingleFileBytes(IEnumerable<HttpPostedFileBase> files,
                                           out byte[] bytes,
                                           out string fileName,
                                           out string error)
        {
            bytes = null;
            fileName = null;
            error = null;

            var f = files?.FirstOrDefault(x => x != null && x.ContentLength > 0);
            if (f == null) return false; // Dosya zorunlu değilse false dönmek normal

            fileName = f.FileName;

            if (f.ContentLength > MaxUploadBytes)
            {
                error = $"Dosya 10 MB sınırını aşıyor: {f.FileName}";
                return false;
            }

            var ext = Path.GetExtension(f.FileName) ?? string.Empty;
            if (!AllowedExts.Contains(ext))
            {
                error = $"İzin verilmeyen uzantı: {ext}";
                return false;
            }

            using (var ms = new MemoryStream())
            {
                f.InputStream.CopyTo(ms);
                bytes = ms.ToArray();
            }

            return true;
        }

        // DbContext yaşam döngüsü
        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
        public FileResult Dokuman(int id)
        {
            var u = _db.Uruns.Find(id);
            if (u?.Documents == null) return null;
            return File(u.Documents, "application/octet-stream", $"Urun_{id}_Dokuman");
        }

        [HttpGet] // GET ile çağrılacak
        public ActionResult UrunGetir(int id)       // parametre adı 'id' olmalı
        {
            var urun = _db.Uruns.Find(id);
            if (urun == null) return HttpNotFound(); // 404 yerine kendi kontrolünüz
            return View(urun);                       // Views/Urun/UrunGetir.cshtml
        }
        public ActionResult Movements(int id)
        {
            var urun = _db.Uruns.Find(id);
            if (urun == null)
            {
                TempData["err"] = "Ürün bulunamadı.";
                return RedirectToAction("Index");
            }

            // Bu ürüne ait tüm hareketleri çek
            var hareketler = _db.ProductMovements
                                .Where(x => x.Urunid == id)
                                .OrderByDescending(x => x.Tarih)
                                .ToList();

            var vm = new ProductMovementDetailVM
            {
                UrunId = urun.Urunid,
                UrunAdi = urun.UrunAdi,
                Marka = urun.Marka,
                Model = urun.Model,
                Kategori = urun.Kategori?.KategoriAd,  // ilişkili kategori varsa
                GirisToplam = hareketler.Where(x => x.Tip == HareketTip.Giris).Sum(x => x.Adet),
                CikisToplam = hareketler.Where(x => x.Tip == HareketTip.Cikis).Sum(x => x.Adet),
                Movements = hareketler

            };

            return View(vm);
        }
        [HttpGet]
        public ActionResult ProductExit(int? id) // id = Urunid
        {
            var urun = _db.Uruns.FirstOrDefault(x => x.Urunid == id);
            if (urun == null) return HttpNotFound();

            var move = new ProductMovement
            {
                Urunid = urun.Urunid,
                Urun = urun,                // 🔴 BURADA Urun nesnesi set edildi
                Tarih = DateTime.Now,
                Tip = HareketTip.Cikis
            };

            ViewBag.Urunid = urun.Urunid;   // 🔴 Burada set edilmeli
            return View(move);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProductExit(ProductMovement movement)
        {
            var kullaniciAdi = Session["KullaniciAdi"]?.ToString();
            try
            {

                movement.Tip = HareketTip.Cikis;
                if (movement.Tarih == DateTime.MinValue)
                {
                    movement.Tarih = DateTime.Now;
                }
                movement.KullaniciAdi = Session["KullaniciAdi"]?.ToString(); // Giriş yapan kullanıcıyı otomatik al

                // 1) movement kaydını ekle
                _db.ProductMovements.Add(movement);

                // 2) Stok güncelleme
                var urun = _db.Uruns.FirstOrDefault(x => x.Urunid == movement.Urunid);
                if (urun != null)
                {
                    urun.Stok = (short)(urun.Stok - movement.Adet);

                    // Negatif stok kontrolü
                    if (urun.Stok < 0)
                        urun.Stok = 0;
                }

                // 3) Kaydet
                _db.SaveChanges();

                TempData["ok"] = "Ürün çıkışı kaydedildi, stok güncellendi.";
                return RedirectToAction("Movements", new { id = movement.Urunid });
            }
            catch (Exception ex)
            {
                TempData["err"] = "Hata oluştu: " + ex.Message;
                return RedirectToAction("Movements", new { id = movement.Urunid });
            }
        }

        [HttpGet]
        public ActionResult ProductEntry(int id)
        {
            var urun = _db.Uruns.Find(id);
            if (urun == null)
                return HttpNotFound();

            var vm = new ProductEntryVM
            {
                UrunId = urun.Urunid,
                UrunAdi = urun.UrunAdi,
                Marka = urun.Marka,
                Model = urun.Model,
                Tarih = DateTime.Today,
                Adet = 1
            };
            ModelState.Clear();

            ViewBag.RootLocations = _db.Locations
                .Where(x => x.ParentId == null)
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToList();

            return View(vm);
        }


        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult ProductEntry(ProductEntryVM m)
        {
            if (!ModelState.IsValid)
                return View(m);

            var urun = _db.Uruns.Find(m.UrunId);
            if (urun == null)
                return HttpNotFound();

            // 📌 TARİH KARARI BURADA VERİLİR
            DateTime ProductDate;

            if (m.ChangedDate && m.Tarih.HasValue)
            {
                // Kullanıcı tarih seçti → gün ondan, saat bizden
                ProductDate = m.Tarih.Value.Date;
            }
            else
            {
                // Kullanıcı hiç dokunmadı
                ProductDate = DateTime.Now;
            }

            // Hareket tablosuna kayıt
            var hareket = new ProductMovement
            {
                Urunid = m.UrunId,
                Tarih = ProductDate,
                Adet = m.Adet,
                Konum = m.Konum,
                Aciklama = m.Aciklama,
                Tip = HareketTip.Giris, // enum'u düzgün kullan
                KullaniciAdi = (string)Session["KullaniciAdi"],
                LocationId = m.LocationId // 🔥 Yeni alan
            };

            _db.ProductMovements.Add(hareket);

            // stok güncelle
            urun.Stok = (short)(urun.Stok + m.Adet);

            _db.SaveChanges();

            TempData["ok"] = "Ürün girişi başarıyla kaydedildi.";
            return RedirectToAction("Movements", new { id = m.UrunId });
        }

        [HttpGet]
        public JsonResult MarkaOner(string term)
        {
            var markalar = _db.Uruns
                .Where(x => x.Marka.Contains(term))
                .Select(x => x.Marka)
                .Distinct()
                .OrderBy(x => x)
                .Take(10)
                .ToList();

            return Json(markalar, JsonRequestBehavior.AllowGet);
        }


        public ActionResult Move(
          int id,
    DateTime? baslangic,
    DateTime? bitis,
    string tip)
        {
            var urun = _db.Uruns.Find(id);
            if (urun == null)
            {
                TempData["err"] = "Ürün bulunamadı.";
                return RedirectToAction("Index");
            }

            var rows = new List<MoveHistoryRowVM>();
            bool tipFiltreAktif = !string.IsNullOrEmpty(tip);

            // ===============================
            // 1️⃣ PRODUCT MOVEMENTS (ENTRY / EXIT)
            // ===============================
            var movementQuery = _db.ProductMovements
                .Where(x => x.Urunid == id);

            if (baslangic.HasValue)
                movementQuery = movementQuery.Where(x => x.Tarih >= baslangic.Value);

            if (bitis.HasValue)
            {
                var bitisSonu = bitis.Value.Date.AddDays(1).AddTicks(-1);
                movementQuery = movementQuery.Where(x => x.Tarih <= bitisSonu);
            }

            if (tipFiltreAktif && Enum.TryParse<HareketTip>(tip, out var hareketTip))
            {
                movementQuery = movementQuery.Where(x => x.Tip == hareketTip);
            }

            foreach (var m in movementQuery.ToList())
            {
                rows.Add(new MoveHistoryRowVM
                {
                    Tarih = m.Tarih,
                    Islem = m.Tip == HareketTip.Giris ? "ENTRY" : "EXIT",
                    Kaynak = "Movement",
                    Kullanici = m.KullaniciAdi,
                    Detay = $"Adet: {m.Adet}, Konum: {m.Konum}"
                });
            }

            // ===============================
            // 2️⃣ AUDIT LOGS (UPDATE / DELETE)
            // ===============================
            var auditQuery = _db.AuditLogs
                .Where(x => x.EntityName == "Urun" && x.EntityKey == id.ToString());

            if (baslangic.HasValue)
                auditQuery = auditQuery.Where(x => x.CreatedAt >= baslangic.Value);

            if (bitis.HasValue)
                auditQuery = auditQuery.Where(x => x.CreatedAt <= bitis.Value);

            var audits = auditQuery.ToList();

            foreach (var a in audits)
            {
                rows.Add(new MoveHistoryRowVM
                {
                    Tarih = a.CreatedAt,
                    Islem = a.Action.ToUpper(),   // UPDATE / DELETE / ADDED
                    Kaynak = "Audit",
                    Kullanici = a.UserName,
                    Ip = a.IpAddress,
                    Detay = a.Changes
                });
            }

            // ===============================
            // 3️⃣ TEK ZAMAN ÇİZELGESİ
            // ===============================
            var vm = new MoveHistoryVM
            {
                UrunId = urun.Urunid,
                UrunAdi = urun.UrunAdi,
                Rows = rows
                    .OrderByDescending(x => x.Tarih)
                    .ToList()
            };

            return View(vm);
        }
    }
}
