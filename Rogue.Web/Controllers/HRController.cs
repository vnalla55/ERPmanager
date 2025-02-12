using Microsoft.AspNetCore.Mvc;
using Rogue.Web.Common;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class HRController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
