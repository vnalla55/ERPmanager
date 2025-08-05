using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Rogue.Web.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace Rogue.Web.Common
{
    public class ValidateLogin : ActionFilterAttribute
    {
        private readonly RequestDelegate _next;
        public static  ConcurrentDictionary<string, DateTime> UserActivity = new ConcurrentDictionary<string, DateTime>();
        //public ValidateLogin(RequestDelegate next)
        //{
        //    _next = next;
        //}
        /// <summary>
        /// Executes before the action method is invoked. Checks if the current user has claims and clears the session if no claims are present, redirecting to the login page.
        /// </summary>
        /// <param name="filterContext">The context for the action method, including information about the request and response.</param>
        /// <remarks>
        /// This method overrides the <see cref="OnActionExecuting"/> method to perform custom logic before the action method executes.
        /// It checks if the current user, as represented by <see cref="ClaimsIdentity"/>, has any claims. If no claims are found, the session is cleared, and the user is redirected to the "Index" action of the "Home" controller.
        /// The redirection includes the current URL as a return URL parameter. If claims are present, the base class's <see cref="OnActionExecuting"/> method is called to execute any additional logic defined in the base class.
        /// </remarks>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var currentId = (filterContext.HttpContext.User.Identity as ClaimsIdentity);
            if (UserSession.MenuPermissions == null || UserSession.HttpContext == null || currentId.Claims.Count() <= 0 || !currentId.Claims.Any(c => c.Type == ClaimTypes.Role))
            {
                var controller = filterContext.Controller as Controller;
                if (controller != null)
                {
                    UserActivity = new ConcurrentDictionary<string, DateTime>();
                    controller.TempData["SignOutMessage"] = "The session has timed out. Please login again.";
                }
                //filterContext.HttpContext.Session.Clear();
                //filterContext.Result = new RedirectResult("~/Home/Index");
                if (IsAjaxRequest(filterContext.HttpContext.Request))
                {
                    filterContext.Result = new UnauthorizedResult();
                }
                else
                {
                    filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                    {
                        { "action", "Index" },
                        { "controller", "Home" },
                        { "returnUrl", filterContext.HttpContext.Request.GetEncodedUrl()}
                    });
                    return;
                }
            }

            string userId = "";

            if (currentId != null && currentId.IsAuthenticated)
            {

                if (currentId.Claims != null && currentId.Claims.Count() >0)
                {
                    userId = currentId.Claims.ElementAt(0).Value;
                    if (!string.IsNullOrEmpty(userId))
                    {
                        UserActivity[userId] = DateTime.Now;
                    }
                }
            }


            base.OnActionExecuting(filterContext);
        }
        public static IReadOnlyDictionary<string, DateTime> GetUserActivity() => UserActivity;

        public bool IsAjaxRequest(HttpRequest request)
        {
            if (request.Headers != null)
                return request.Headers["X-Requested-With"] == "XMLHttpRequest";
            return false;
        }
    }
}
