using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    public class LogController : Controller
    {
        // GET: Log
        private readonly Context _db= new Context();
        public ActionResult Index(int page=1,int size=50)
        {
            var q = _db.AuditLogs
                  .OrderByDescending(x => x.CreatedAt)
                  .Skip((page - 1) * size)
                  .Take(size)
                  .ToList();
            return View(q);
        }
    }
}