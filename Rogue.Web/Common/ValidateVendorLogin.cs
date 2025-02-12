using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using System.Linq;
using System.Security.Claims;

namespace Rogue.Web.Common
{
    public class ValidateVendorLogin : ActionFilterAttribute
    {
        /// <summary>
        /// Executes before the action method is invoked. Checks if the current user has claims and clears the session if no claims are present, redirecting to the login page in the "Vendor" area.
        /// </summary>
        /// <param name="filterContext">The context for the action method, including information about the request and response.</param>
        /// <remarks>
        /// This method overrides the <see cref="OnActionExecuting"/> method to perform custom logic before the action method executes.
        /// It checks if the current user, as represented by <see cref="ClaimsIdentity"/>, has any claims. If no claims are found, the session is cleared, and the user is redirected to the "Index" action of the "LogIn" controller in the "Vendor" area.
        /// The redirection includes the current URL as a return URL parameter. If claims are present, the base class's <see cref="OnActionExecuting"/> method is called to execute any additional logic defined in the base class.
        /// </remarks>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var currentId = (filterContext.HttpContext.User.Identity as ClaimsIdentity);
            if (currentId.Claims.Count() <= 0 || currentId.FindFirst("Role").Value != "Vendor")
            {
                //filterContext.HttpContext.Session.Clear();
                //filterContext.Result = new RedirectResult("~/Home/Index");
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                 {
                    { "area" , "Vendor" },
                    { "action", "Index" },
                    { "controller", "LogIn" },
                    { "returnUrl", filterContext.HttpContext.Request.GetEncodedUrl() }
                        });
                return;
            }
            base.OnActionExecuting(filterContext);
        }
    }
}
