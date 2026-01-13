using System.Linq;
using System.Web.Mvc;

public class SessionRoleAuthorize : AuthorizeAttribute
{
    protected override bool AuthorizeCore(System.Web.HttpContextBase httpContext)
    {
        var yetki = (httpContext.Session["Yetki"] ?? "").ToString();

        if (string.IsNullOrEmpty(Roles))
            return true;

        return Roles.Split(',').Contains(yetki);
    }

    protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
    {
        filterContext.Result = new RedirectResult("/Login/Index");
    }
}
