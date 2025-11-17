using Microsoft.AspNetCore.Mvc;
using Rogue.Web.Common;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class PayablesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
