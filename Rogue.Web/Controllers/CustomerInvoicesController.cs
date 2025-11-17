using Microsoft.AspNetCore.Mvc;
using Rogue.Web.Common;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class CustomerInvoicesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
