using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    public class Personel
    {
        [Key]
        public int Personelid { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        
        public string PersonelAdi { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        
        public string PersonelSoyad { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(230)]
        
        public string PersonelGorsel { get; set; }
        public ICollection<SatisHareket> SatisHarekets { get; set; }

        public int Departmmanid {  get; set; }
        public virtual Departman Departman { get; set; }
    }
}