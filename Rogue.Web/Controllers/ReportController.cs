using Microsoft.AspNetCore.Mvc;
using Rogue.Web.Common;
using Rogue.Web.Helpers;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ReportController : Controller
    {
        /// <summary>
        /// Displays the main view for the specified location.
        /// </summary>
        /// <param name="location">The location for which the view is to be displayed.</param>
        /// <returns>
        /// The view for the specified location.<br />
        /// The location is stored in `TempData` for use in the view or subsequent requests.<br />
        /// </returns>
        /// <remarks>
        /// This method sets the location parameter in `TempData`, which can be accessed in the view or other actions.<br />
        /// The `TempData` dictionary is used to store data that needs to be retained for the duration of the current and subsequent requests.<br />
        /// This method does not perform any operations on the data beyond setting it in `TempData` and returning the view.<br />
        /// </remarks>
        [ValidateUserPermission("View")]
        public IActionResult Index(string location)
        {
            TempData["location"] = location;
            return View();
        }


    }
}
