using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    public enum HareketTip { Giris = 1, Cikis = 2 }
    public class ProductMovement
    {
        [Key] // 👈 EF bu alanı PK olarak kullanır
        public int UrunHareketId { get; set; }

        // İlişki
        public int Urunid { get; set; }

        public virtual Urun Urun { get; set; }
        public string KullaniciAdi { get; set; }  // 👈 kullanıcı bilgisi
        public string Konum { get; set; }         // 👈 kullanıldığı yer
        public HareketTip Tip { get; set; }   // Giris / Cikis
        public int Adet { get; set; }
        public decimal? BirimFiyat { get; set; }
        public DateTime? Tarih { get; set; }

        [NotMapped]
        public bool ChangedDate { get; set; }
        public string Aciklama { get; set; }
        // 🔥 Yeni alan
        public int? LocationId { get; set; }   // nullable yapabilirsin
        public virtual Location Location { get; set; }

    }
}