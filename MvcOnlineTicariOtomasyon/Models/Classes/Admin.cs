using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    public class Admin
    {
        [Key]
        public int Adminid { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(10)]
        [Required(ErrorMessage = "Bu Alan Boş Geçilemez!")]
        public string KullaniciAdi { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(100)]
        [Required(ErrorMessage = "Bu Alan Boş Geçilemez!")]
        public string Sifre { get; set; }
        [Column(TypeName = "char")]
        [StringLength(1)]
        [Required(ErrorMessage = "Bu Alan Boş Geçilemez!")]
        public string Yetki { get; set; }

    }
}