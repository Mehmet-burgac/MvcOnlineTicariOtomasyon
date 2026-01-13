using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Helpers
{
    //[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    //public class RoleAuthorizeAttribute : AuthorizeAttribute
    //{
    //    private readonly string[] _roles;
    //    public RoleAuthorizeAttribute(params string[] roles)
    //    {
    //        _roles = roles ?? new string[0];
    //    }

    //    protected override bool AuthorizeCore(HttpContextBase httpContext)
    //    {
    //        if (!httpContext.User.Identity.IsAuthenticated) return false;

    //        var yetki = httpContext.Session?["Yetki"] as string;
    //        if (string.IsNullOrWhiteSpace(yetki)) return false;

    //        // Rol tanımlı değilse herkese izin; tanımlıysa listedeyse izin
    //        if (_roles.Length == 0) return true;
    //        return _roles.Contains(yetki);
    //    }

    //    protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
    //    {
    //        // Auth yoksa login’e, rol yoksa 401/403 yerine basitçe login’e
    //        filterContext.Result = new RedirectResult("~/Login/Index");
    //    }
    //}
}
