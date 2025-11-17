using Microsoft.AspNetCore.Mvc;
using Rogue.Web.Common;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class AssetsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
