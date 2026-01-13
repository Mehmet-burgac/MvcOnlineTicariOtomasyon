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
        public string SeriNo{ get; set; }
        public decimal SatisFiyati { get; set; }
        public bool Durum { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(230)]
        
        public string Description { get; set; }
        public string UrunGorsel { get; set; }
        public string UrunAdres { get; set; }
        public byte[] Documents { get; set; }
        public int? KritikStok { get; set; }

        public int Kategoriid {  get; set; }
        public virtual Kategori Kategori { get; set; }

        // --- Yeni: Location ile ilişki ---
        public int? LocationId { get; set; }
        public virtual Location Location { get; set; }


        public ICollection<SatisHareket> SatisHarekets { get; set; }


    }
}