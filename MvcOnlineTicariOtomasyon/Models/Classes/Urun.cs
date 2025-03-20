using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    public class Urun
    {
        [Key] 
        public int Urunid { get; set; }

        [Column(TypeName="Varchar")]
        [StringLength(50)]
        
        public string UrunAdi { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(50)]
        
        public string Marka { get; set; }
        public string Model { get; set; }
        public short Stok { get; set; }
        public decimal AlisFiyati { get; set; }
        public decimal SatisFiyati { get; set; }
        public bool Durum { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(230)]
        
        public string UrunGorsel { get; set; }
        public string UrunAdres { get; set; }
        public int Kategoriid {  get; set; }
        public virtual Kategori Kategori { get; set; }
        public ICollection<SatisHareket> SatisHarekets { get; set; }


    }
}