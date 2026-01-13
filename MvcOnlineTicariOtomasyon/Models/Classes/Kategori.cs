using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    public class Kategori
    {
        public int KategoriID { get; set; }
        public string KategoriAd { get; set; }

        public int? ParentKategoriID { get; set; }
        public virtual Kategori Parent { get; set; }
        public virtual ICollection<Kategori> Children { get; set; } = new List<Kategori>();

        public virtual ICollection<Urun> Uruns { get; set; } = new List<Urun>();
    }
}
