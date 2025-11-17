using Microsoft.AspNetCore.Mvc;
using Rogue.Web.Common;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class PurchasesController : Controller
    {
        /// <summary>
        /// Displays the main view for the Purchases section.
        /// </summary>
        /// <returns>
        /// The view associated with the Index action.<br />
        /// This method returns the default view for the Purchases section, typically used to display the main page of the PurchasesController.<br />
        /// </returns>
        public IActionResult Index()
        {
            return View();
        }
    }
}
