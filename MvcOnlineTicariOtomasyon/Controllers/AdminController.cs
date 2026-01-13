using MvcOnlineTicariOtomasyon.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [SessionRoleAuthorize(Roles = "A")]   // sadece admin görsün
    public class AdminController : Controller
    {
        // GET: Admin

        private readonly Context db=new Context();
        public ActionResult Index()
        {
            var users = db.Admins.ToList();
            return View(users);
        }
    }
}