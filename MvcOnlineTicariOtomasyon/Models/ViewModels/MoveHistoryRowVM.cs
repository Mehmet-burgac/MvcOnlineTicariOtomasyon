using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.ViewModels
{
    public class MoveHistoryRowVM
    {
        public DateTime? Tarih { get; set; }
        public string Islem { get; set; }     // ENTRY / EXIT / UPDATE / DELETE
        public string Kaynak { get; set; }    // Movement / Audit
        public string Kullanici { get; set; }
        public string Ip { get; set; }
        public string Detay { get; set; }
    }
}