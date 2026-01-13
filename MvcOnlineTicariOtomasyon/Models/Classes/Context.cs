using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    public class Context : DbContext, IObjectContextAdapter
    {
        public DbSet<ProductMovement> ProductMovements { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Cariler> Carilers { get; set; }
        public DbSet<Departman> Departmans { get; set; }
        public DbSet<FaturaKalem> FaturaKalem { get; set; }
        public DbSet<Faturalar> Faturalars { get; set; }
        public DbSet<Gider> Giders { get; set; }
        public DbSet<Kategori> Kategoris { get; set; }
        public DbSet<Personel> Personels { get; set; }
        public DbSet<SatisHareket> SatisHarekets { get; set; }
        public DbSet<Urun> Uruns { get; set; }
        public DbSet<Password> Passwords { get; set; }
        public DbSet<IPlist> Iplists { get; set; }
        public DbSet<PasswordReset> PasswordResets { get; set; }
        public DbSet<Message> Messages { get; set; }


        public override int SaveChanges()
        {
            // Önce audit logları hazırla
            var logs = BuildAuditLogs();

            // Asıl verileri kaydet
            var result = base.SaveChanges();

            // Logları ekle (ikinci save)
            if (logs != null && logs.Any())
            {
                AuditLogs.AddRange(logs);
                base.SaveChanges();
            }

            return result;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken ct)
        {
            // Önce audit logları hazırla
            var logs = BuildAuditLogs();

            // Asıl verileri kaydet
            var result = await base.SaveChangesAsync(ct);

            // Logları ekle (ikinci save)
            if (logs != null && logs.Any())
            {
                AuditLogs.AddRange(logs);
                await base.SaveChangesAsync(ct);
            }

            return result;
        }

        private IEnumerable<AuditLog> BuildAuditLogs()
        {
            var http = HttpContext.Current;
            var user = http?.User?.Identity?.Name ?? "anonymous";
            var ip = http?.Request?.UserHostAddress;
            var ua = http?.Request?.UserAgent;
            var url = http?.Request?.RawUrl;

            var now = DateTime.Now;
            var list = new List<AuditLog>();
            var objectCtx = ((IObjectContextAdapter)this).ObjectContext;

            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity != null
                         && !(e.Entity is AuditLog)   // AuditLog kendi kendini loglamasın
                         && e.State != EntityState.Unchanged
                         && e.State != EntityState.Detached)
                .ToList();

            foreach (var entry in entries)
            {
                var entity = entry.Entity;
                var entityType = ObjectContext.GetObjectType(entity.GetType());
                var entityName = entityType.Name;

                // PK bilgisi
                string key = null;
                try
                {
                    var ose = objectCtx.ObjectStateManager.GetObjectStateEntry(entity);
                    if (ose?.EntityKey?.EntityKeyValues != null)
                        key = string.Join(",", ose.EntityKey.EntityKeyValues.Select(k => Convert.ToString(k.Value)));
                }
                catch
                {
                    // Added state için key olmayabilir, sorun değil
                }

                // property isimlerini seç
                IEnumerable<string> propNames =
                    entry.State == EntityState.Deleted
                        ? entry.OriginalValues.PropertyNames
                        : entry.CurrentValues.PropertyNames;

                var payload = new Dictionary<string, object>();

                switch (entry.State)
                {
                    case EntityState.Added:
                        // Yeni kayıt -> sadece current
                        var newVals = propNames.ToDictionary(p => p, p => entry.CurrentValues[p]);
                        payload["New"] = newVals;
                        break;

                    case EntityState.Deleted:
                        // Silme -> sadece original
                        var oldVals = propNames.ToDictionary(p => p, p => entry.OriginalValues[p]);
                        payload["Old"] = oldVals;
                        break;

                    case EntityState.Modified:
                        // Güncelleme -> değişen alanları yakala
                        var changes = new Dictionary<string, object>();
                        foreach (var p in propNames)
                        {
                            var o = entry.OriginalValues[p];
                            var n = entry.CurrentValues[p];
                            if (!Equals(o, n))
                                changes[p] = new { Old = o, New = n };
                        }
                        if (changes.Count == 0) continue; // gereksiz log atlama
                        foreach (var kv in changes)
                            payload[kv.Key] = kv.Value;
                        break;
                }

                list.Add(new AuditLog
                {
                    UserName = user,
                    IpAddress = ip,
                    UserAgent = ua,
                    Url = url,
                    Action = entry.State.ToString(),    // Added / Modified / Deleted
                    EntityName = entityName,
                    EntityKey = key,
                    Changes = JsonConvert.SerializeObject(payload, Formatting.Indented),
                    CreatedAt = now
                });
            }

            return list;
        }
    }
}
