using Microsoft.AspNetCore.Mvc;
using Rogue.Web.Common;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class EquipmentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AddEquipment()
        {
            return View();
        }


    }
}
