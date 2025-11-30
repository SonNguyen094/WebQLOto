using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TKW.Controllers
{
    public class AdminBaseController : Controller
    {
        // GET: AdminBase
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Kiểm tra session Role
            var role = Session["Role"] as string;

            if (role != "Admin")
            {
                // Nếu không phải Admin => chuyển về trang Home
                filterContext.Result = RedirectToAction("Index", "Home");
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}