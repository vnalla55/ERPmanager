using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Rogue.Common.DBModels;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Rogue.API.Helpers
{
    public interface IJwtHelper
    {
        /// <summary>
        /// Generates a JSON Web Token (JWT) for the specified user.
        /// </summary>
        /// <param name="userInfo">The user information to include in the JWT claims. This includes the user's ID, first name, last name, and email address.</param>
        /// <returns>A JWT as a string. The token contains claims for user identity and is signed using the specified security key.</returns>
        /// <remarks>
        /// The method retrieves the secret key for signing the JWT from the application settings. 
        /// The token is issued with a 24-hour expiration time and includes claims such as the user's ID, first name, last name, and email address.
        /// The token is signed using HMAC SHA-256 and is intended to be used for authenticating the user in subsequent requests.
        /// </remarks>
        string GenerateJSONWebToken(UserModel userInfo);

        /// <summary>
        /// Generates a JSON Web Token (JWT) for the specified vendor.
        /// </summary>
        /// <param name="vendorMasterViewModel">The vendor information to include in the JWT claims, such as the vendor's ID, name, and email address.</param>
        /// <returns>A JWT as a string. The token includes claims for vendor identity and is signed using the specified security key.</returns>
        /// <remarks>
        /// The method retrieves the secret key for signing the JWT from the application settings. 
        /// The token is issued with a 24-hour expiration time and includes claims such as the vendor's ID, name, and email address.
        /// The token is signed using HMAC SHA-256 and is issued with a specific issuer and audience defined in the code.
        /// </remarks>
        string GenerateJSONWebTokenForVendor(VendorMaster vendorMasterViewModel);
    }

    public class JwtHelper : IJwtHelper
    {
        private readonly IConfiguration _config;

        public JwtHelper(IConfiguration config)
        {
            _config = config;
        }

        /// <summary>  
        /// Generate Json Web Token Method  
        /// </summary>  
        /// <param name="userInfo"></param>  
        /// <returns></returns>  
        //public string GenerateJSONWebToken(UserModel userInfo)
        //{
        //    var Key = _config.GetValue<string>("AppSettings:Secret");
        //    var Issuer = _config.GetValue<string>("BaseAPIURL");
        //    var audience = _config.GetValue<string>("WebBaseUrl");
        //    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
        //    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        //    var permClaims = new List<Claim>();
        //    permClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
        //    permClaims.Add(new Claim("UserId", userInfo.ID.ToString()));
        //    permClaims.Add(new Claim("FirstName", userInfo.FirstName));
        //    permClaims.Add(new Claim("LastName", userInfo.LastName));
        //    permClaims.Add(new Claim("EmailId", userInfo.EmailId.ToLower()));

        //    var token = new JwtSecurityToken(Issuer,
        //      audience,
        //      permClaims,
        //      expires: DateTime.Now.AddMinutes(!string.IsNullOrEmpty(_config.GetSection("TokenExpirationTimeout").Value) ?
        //        double.Parse(_config.GetSection("TokenExpirationTimeout").Value) :
        //        60),
        //      signingCredentials: credentials);

        //    return new JwtSecurityTokenHandler().WriteToken(token);
        //}
        public string GenerateJSONWebToken(UserModel userInfo)
        {
            var Key = _config.GetValue<string>("AppSettings:Secret");
            var Issuer = _config.GetValue<string>("BaseAPIURL");
            var audience = _config.GetValue<string>("WebBaseUrl");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var permClaims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim("UserId", userInfo.ID.ToString()),
        new Claim("FirstName", userInfo.FirstName ?? string.Empty),
        new Claim("LastName", userInfo.LastName ?? string.Empty),
        new Claim("EmailId", userInfo.EmailId?.ToLower() ?? string.Empty)
    };

            //Multi‑tenancy claims
            if (userInfo.TenantId.HasValue)
                permClaims.Add(new Claim("TenantId", userInfo.TenantId.Value.ToString()));

            if (!string.IsNullOrEmpty(userInfo.TenantName))
                permClaims.Add(new Claim("TenantName", userInfo.TenantName));

            //Add Roles
            if (userInfo.userRoles != null)
            {
                foreach (var role in userInfo.userRoles)
                {
                    permClaims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            var token = new JwtSecurityToken(
                issuer: Issuer,
                audience: audience,
                claims: permClaims,
                expires: DateTime.Now.AddMinutes(!string.IsNullOrEmpty(_config["TokenExpirationTimeout"])? double.Parse(_config["TokenExpirationTimeout"])
                        : 60),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateJSONWebTokenForVendor(VendorMaster vendorMasterViewModel)
        {
            var Key = _config.GetValue<string>("AppSettings:Secret");
            var Issuer = _config.GetValue<string>("BaseAPIURL");
            var audience = _config.GetValue<string>("WebBaseUrl");
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var permClaims = new List<Claim>();
            permClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            permClaims.Add(new Claim("VendorId", vendorMasterViewModel.Id.ToString()));
            permClaims.Add(new Claim("VendorName", vendorMasterViewModel.VendorName));
            permClaims.Add(new Claim("Email", vendorMasterViewModel.Email));

            var token = new JwtSecurityToken(Issuer,
              audience,
              permClaims,
             expires: DateTime.Now.AddMinutes(!string.IsNullOrEmpty(_config.GetSection("TokenExpirationTimeout").Value) ?
                double.Parse(_config.GetSection("TokenExpirationTimeout").Value) :
                60),
              signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
