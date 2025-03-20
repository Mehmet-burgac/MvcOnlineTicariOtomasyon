using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    public class Cariler
    {
        [Key]
        public int Cariid { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(30,ErrorMessage ="En Fazla 30 Karekte Yazabilirisin")]

        public string CariAd { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        [Required (ErrorMessage ="Bu Alan Boş Geçilemez!")]

        public string CariSoyad { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        

        public string CariSehir { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        

        public string CariMail { get; set; }

        public bool Durum {  get; set; }
        public ICollection<SatisHareket> SatisHarekets { get; set; }
    }
}