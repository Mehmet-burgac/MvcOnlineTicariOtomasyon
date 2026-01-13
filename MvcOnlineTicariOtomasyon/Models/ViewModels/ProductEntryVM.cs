using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.ViewModels
{
    public class ProductEntryVM
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }

        [Required]
        public DateTime? Tarih { get; set; }
        public bool ChangedDate { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int Adet { get; set; }

        public string Konum { get; set; }
        public string Aciklama { get; set; }
        // 🔥 Yeni alan
        public int? LocationId { get; set; }   // nullable yapabilirsin
        public virtual Location Location { get; set; }
    }
}