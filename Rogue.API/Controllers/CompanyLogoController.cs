using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Resources;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CompanyLogoController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
       
        private readonly IHostEnvironment _hostEnvironment;
        private readonly ILogger<ItemCodeController> _logger;
        public readonly IConfiguration _configuration;

        public CompanyLogoController(IHostEnvironment hostEnvironment, ILogger<ItemCodeController> logger, IConfiguration configuration)
        {
            _hostEnvironment = hostEnvironment;
            _logger = logger;
            _configuration = configuration;
        }
        #endregion

        [AllowAnonymous]
        [HttpGet("GetLogoImageUrl")]
        public IActionResult GetLogoImageUrl()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var imageFolderPath = Path.Combine(_hostEnvironment.ContentRootPath, "Resources", "CompanyProfileLogo");

                // Get the first image file
                var imageFile = Directory.GetFiles(imageFolderPath, "*.*", SearchOption.TopDirectoryOnly)
                                         .FirstOrDefault(); // Get the first file if it exists

                if (imageFile == null)
                {
                    // Return a default image URL if no files are found
                    var defaultImageUrl = Url.Content("~/images/NoImage103x52.png");
                    response.Data = defaultImageUrl;
                }

                // Get the relative URL for the file
                var imageUrl = Path.Combine(_configuration.GetSection("BaseAPIURL").Value, "Resources", "CompanyProfileLogo", Path.GetFileName(imageFile));

                response.Data = imageUrl;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CompanyLogoController GetLogoImageUrl - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
