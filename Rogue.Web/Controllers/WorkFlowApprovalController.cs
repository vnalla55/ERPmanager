using Microsoft.AspNetCore.Mvc;
using Rogue.Web.Common;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]

    public class WorkFlowApprovalController : Controller
    {
        /// <summary>
        /// Returns the main view for the Work Flow Approvals page.
        /// </summary>
        /// <returns>
        /// A ViewResult representing the main view for the Work Flow Approvals page.
        /// </returns>
        public IActionResult Index()
        {
            return View();
        }
    }
}
