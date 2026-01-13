using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Models.ViewModels
{
    public class ProductMovementDetailVM
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public string Kategori { get; set; }
        public HareketTip Tip { get; set; } // Giris / Cikis

        public int GirisToplam { get; set; }
        public int CikisToplam { get; set; }

        public int NetHareket => GirisToplam - CikisToplam;
        public string TipText => Tip == HareketTip.Giris ? "Ürün Giriş" : "Ürün Çıkış";
        public string RowClass => Tip == HareketTip.Giris ? "table-success" : "table-danger";
        public List<ProductMovement> Movements { get; set; }
        // 🔥 Yeni alan
        public int? LocationId { get; set; }
        public IEnumerable<SelectListItem> LocationList { get; set; }
    }
}