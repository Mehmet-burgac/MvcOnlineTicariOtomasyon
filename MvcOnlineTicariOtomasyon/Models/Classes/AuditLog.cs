using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    public class AuditLog
    {
        public int Id { get; set; }

        public string UserName { get; set; }      // kim
        public string IpAddress { get; set; }     // isteğin IP'si
        public string UserAgent { get; set; }     // tarayıcı bilgisi
        public string Url { get; set; }           // isteğin URL'i

        public string Action { get; set; }        // Added / Modified / Deleted
        public string EntityName { get; set; }    // Urun, Kategori, ...
        public string EntityKey { get; set; }     // PK değeri (string)
        public string Changes { get; set; }       // JSON (alan bazlı değişimler)
        public DateTime CreatedAt { get; set; }   // zaman damgası (UTC/yerel)

    }
}