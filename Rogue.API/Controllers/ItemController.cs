using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ItemController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ItemController> _logger;
        private readonly IItemRepo _itemRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ItemController(ILogger<ItemController> logger, IItemRepo itemRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _itemRepo = itemRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion
    }
}
