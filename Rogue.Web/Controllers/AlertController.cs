using Microsoft.AspNetCore.Mvc;
using Rogue.Web.Common;
using Rogue.Web.Helpers;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class AlertController : Controller
    {
        [ValidateUserPermission("View")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
