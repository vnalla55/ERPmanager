using Microsoft.AspNetCore.Mvc;
using Rogue.Web.Common;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ProjectsController : Controller
    {
        /// <summary>
        /// Returns the main view for the Project Quotes page.
        /// </summary>
        /// <returns>
        /// A ViewResult representing the main view for the Project Quotes page.
        /// </returns>
        public IActionResult Index()
        {
            return View();
        }
    }
}
