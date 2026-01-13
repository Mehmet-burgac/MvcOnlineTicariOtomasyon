using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    [Table("IPlist")]
    public class IPlist
    {
        public int ID { get; set; }

         public string Locations { get; set; }

        [Required(ErrorMessage = "Ekipman adı boş geçilemez!")]
        public string Equipment_Name { get; set; }

        [Required(ErrorMessage = "IP adresi boş geçilemez!")]
        public string IP_Adress { get; set; }

        [Required(ErrorMessage = "Cihaz adı boş geçilemez!")]
        public string Device_Name { get; set; }

        public string Description { get; set; }

        public DateTime Tarih { get; set; }

        public string VLan_List { get; set; }
    }
}