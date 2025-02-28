using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ItemController : Controller
    {
        private readonly ILogger<ItemController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ItemController(ILogger<ItemController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
