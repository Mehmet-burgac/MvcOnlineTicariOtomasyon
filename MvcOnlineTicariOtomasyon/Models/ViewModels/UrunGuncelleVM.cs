using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Models.ViewModels
{
    public class UrunGuncelleVM
    {
        public Urun Urun { get; set; }

        // ✦ Yeni ekle
        public int? LocationId { get; set; }

        // Dropdown için
        public List<SelectListItem> LocationList { get; set; }
        public HttpPostedFileBase UrunGorselFile { get; set; }
        public IEnumerable<HttpPostedFileBase> Files { get; set; }
    }
}