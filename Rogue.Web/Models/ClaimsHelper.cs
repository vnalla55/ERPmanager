using System.Linq;
using System.Security.Claims;

namespace Rogue.Web.Models
{
    public interface IClaimsHelper
    {
        /// <summary>
        /// Retrieves the user ID from the claims of a given <see cref="ClaimsIdentity"/>.
        /// </summary>
        /// <param name="identity">The <see cref="ClaimsIdentity"/> containing the user's claims.</param>
        /// <returns>
        /// A string representing the user ID extracted from the claims. If the identity is null or contains no claims, an empty string is returned.
        /// </returns>
        /// <remarks>
        /// This method checks if the <see cref="ClaimsIdentity"/> is not null and contains claims. It then looks for a claim with the type "UserId" and returns its value. If the claim is not found or the identity is invalid, the method returns an empty string.
        /// </remarks>
        string GetUserIdFromClaims(ClaimsIdentity identity);

        /// <summary>
        /// Retrieves the full name from the claims of a given <see cref="ClaimsIdentity"/>.
        /// </summary>
        /// <param name="identity">The <see cref="ClaimsIdentity"/> containing the user's claims.</param>
        /// <returns>
        /// A string representing the full name extracted from the claims. If the identity is null or the "FullName" claim is not found, an empty string is returned.
        /// </returns>
        /// <remarks>
        /// This method checks if the <see cref="ClaimsIdentity"/> is not null. It then attempts to find a claim with the type "FullName" and returns its value. If the claim is not found or the identity is null, the method returns an empty string.
        /// </remarks>
        string GetFullNameFromClaims(ClaimsIdentity identity);

        /// <summary>
        /// Retrieves the JWT Token from the claims of a given <see cref="ClaimsIdentity"/>.
        /// </summary>
        /// <param name="identity">The <see cref="ClaimsIdentity"/> containing the user's claims.</param>
        /// <returns>
        /// A string representing the token extracted from the claims. If the identity is null or the "Token" claim is not found, an empty string is returned.
        /// </returns>
        /// <remarks>
        /// This method checks if the <see cref="ClaimsIdentity"/> is not null. It then attempts to find a claim with the type "Token" and returns its value. If the claim is not found or the identity is null, the method returns an empty string.
        /// </remarks>
        string GetTokenFromClaims(ClaimsIdentity identity);

        /// <summary>
        /// Retrieves the Email from the claims of a given <see cref="ClaimsIdentity"/>.
        /// </summary>
        /// <param name="identity">The <see cref="ClaimsIdentity"/> containing the user's claims.</param>
        /// <returns>
        /// A string representing the full name extracted from the claims. If the identity is null or the "FullName" claim is not found, an empty string is returned.
        /// </returns>
        /// <remarks>
        /// This method checks if the <see cref="ClaimsIdentity"/> is not null. It then attempts to find a claim with the type "FullName" and returns its value. If the claim is not found or the identity is null, the method returns an empty string.
        /// </remarks>
        string GetEmailFromClaims(ClaimsIdentity identity);
    }


    public class ClaimsHelper : IClaimsHelper
    {
        public string GetUserIdFromClaims(ClaimsIdentity identity)
        {
            if (identity == null || identity.Claims.Count() <= 0)
                return string.Empty;

            return identity.FindFirst("UserId").Value;
        }

        public string GetFullNameFromClaims(ClaimsIdentity identity)
        {
            if (identity == null)
                return string.Empty;

            return identity.FindFirst("FullName").Value;
        }

        public string GetEmailFromClaims(ClaimsIdentity identity)
        {
            if (identity == null)
                return string.Empty;

            return identity.FindFirst("Email").Value;
        }

        public string GetTokenFromClaims(ClaimsIdentity identity)
        {
            if (identity == null)
                return string.Empty;

            return identity.FindFirst("Token").Value;
        }
    }
}
