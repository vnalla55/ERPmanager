using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Rogue.Common.Models;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.Web.Controllers
{
    public class TenantController : Controller
    {
        [HttpGet]
        public IActionResult SelectTenant(List<TenantViewModel> tenants)
        {
            return View(tenants);
        }

        [HttpPost]
        public async Task<IActionResult> SetTenant(Guid tenantId)
        {
            // Add TenantId to claims
            var claims = new List<Claim>(User.Claims)
            {
                new Claim("TenantId", tenantId.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            // Save in session
            UserSession.TenantId = tenantId;

            return RedirectToAction("Index", "Dashboard");
        }
    }
}
