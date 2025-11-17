using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Rogue.Common.Models;
using Rogue.Web.Models;
using System;
using System.Linq;
using System.Net;

namespace Rogue.Web.Helpers
{
    public class ValidateUserPermissionAttribute : TypeFilterAttribute
    {
        public ValidateUserPermissionAttribute(string act) : base(typeof(ValidateUserPermissionAttributeImpl))
        {
            Arguments = new object[] { act };
        }

        private class ValidateUserPermissionAttributeImpl : IActionFilter
        {
            private readonly string act;

            public ValidateUserPermissionAttributeImpl(string _act)
            {
                act = _act;
            }

            /// <summary>
            /// Executes the action method before the actual action method is invoked.
            /// </summary>
            /// <param name="context">The <see cref="ActionExecutingContext"/> that provides information about the current request and the action method being executed.</param>
            /// <remarks>
            /// This method performs the following checks before the action method is executed:
            /// <list type="bullet">
            /// <item>
            /// <description>If the user ID in the session is null or empty, redirects the user to the "Index" action of the "Home" controller.</description>
            /// </item>
            /// <item>
            /// <description>Checks if the user has the necessary authorization to access the current action. This is determined based on the controller name and action name from the session's menu permissions.</description>
            /// </item>
            /// <item>
            /// <description>If the user is not authorized and the request is an AJAX request (indicated by the "X-Requested-With" header), returns a JSON response with a forbidden status (403).</description>
            /// </item>
            /// <item>
            /// <description>If the user is not authorized and the request is not an AJAX request, redirects the user to the "Unauthorize" action of the "Home" controller.</description>
            /// </item>
            /// </list>
            public void OnActionExecuting(ActionExecutingContext context)
            {   
                if (UserSession.UserID == null || UserSession.UserID == Guid.Empty)
                    context.Result = new RedirectToActionResult("Index", "Home", null, false);
                else
                {

                    bool isAuthorize = false;
                    var controllerName = ((ControllerActionDescriptor)context.ActionDescriptor).ControllerName;
                    isAuthorize = UserSession.MenuPermissions.Where(m => m.MenuItemController.ToLower() == controllerName.ToLower() && m.MenuItemActionName.ToLower() == act.ToLower()).Select(p => p.IsAccess).FirstOrDefault();


                    if (!isAuthorize && context.HttpContext.Request.Headers != null && context.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        ApiResponseModel response = new ApiResponseModel
                        {
                            Message = "Forbidden",
                            Code = (int)HttpStatusCode.Forbidden
                        };
                        context.Result = new JsonResult(response);
                        return;
                    }

                    if (!isAuthorize)
                        context.Result = new RedirectToActionResult("Unauthorize", "Home", null, false);
                }
            }

            public void OnActionExecuted(ActionExecutedContext context)
            {
            }
        }



    }

}
