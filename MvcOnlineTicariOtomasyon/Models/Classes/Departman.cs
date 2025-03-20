using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    public class Departman
    {
        [Key]
        public int Departmmanid { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(50)]
        public string DepartmanAd { get; set; }

        public bool Durum {  get; set; }
        public ICollection<Personel> Personels { get; set; }
        public ICollection<Password> Passwords { get; set; }


    }
}