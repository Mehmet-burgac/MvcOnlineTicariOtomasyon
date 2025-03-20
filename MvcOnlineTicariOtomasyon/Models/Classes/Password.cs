namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Password")]
    public partial class Password
    {
        [Key]
        public int SifreID { get; set; }

        [Required(ErrorMessage = "Cihaz IP Adresi boþ býrakýlamaz.")]
        [StringLength(20)]
        public string CihazIPAdress { get; set; }

        [Required(ErrorMessage = "Departman boþ býrakýlamaz.")]
        [StringLength(50)]
        public string Departman { get; set; }

        [Required(ErrorMessage = "Kullanýcý adý boþ býrakýlamaz.")]
        [StringLength(50)]
        public string KullaniciAdi { get; set; }

        [Required(ErrorMessage = "Parola boþ býrakýlamaz.")]
        [StringLength(15)]
        public string Parola { get; set; }

       
        [StringLength(50)]
        public string RadminKullaniciAdi { get; set; }

        
        [StringLength(50)]
        public string RadminSifre { get; set; }

        
        [StringLength(150)]
        public string Aciklama { get; set; }

        public bool Durum { get; set; }
    }
}
