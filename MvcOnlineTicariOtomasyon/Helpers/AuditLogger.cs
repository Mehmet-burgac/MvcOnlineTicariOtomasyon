using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Helpers
{
    public static class AuditLogger
    {

        public static void Log(string action, string entity, string entityKey, string detail)
        {
            try
            {
                using (var db = new Context())
                {
                    var log = new AuditLog
                    {
                        CreatedAt = DateTime.Now,
                        Action = action,
                        EntityName = entity,
                        EntityKey = entityKey,
                        Changes = detail,
                        IpAddress = HttpContext.Current?.Request?.UserHostAddress ?? "unknown",
                        UserName = HttpContext.Current?.User?.Identity?.Name ?? "anonim"
                    };

                    db.AuditLogs.Add(log);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                // Hata olursa sessiz geçebilir veya dosyaya yazılabilir.
                // Bu hata loglama işlemini bozmasın diye burada swallow edilir.
            }
        }
    }
}
