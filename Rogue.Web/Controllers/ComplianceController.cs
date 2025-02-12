using Microsoft.AspNetCore.Mvc;

namespace Rogue.Web.Controllers
{
    public class ComplianceController : Controller
    {
        public IActionResult EUP()
        {
            return View();
        }

        public IActionResult PrivacyPolicy()
        {
            return View();
        }
    }
}
