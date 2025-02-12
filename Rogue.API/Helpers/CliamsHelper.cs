using System.Security.Claims;

namespace Rogue.API.Helpers
{
    public interface IClaimsHelper
    {
        /// <summary>
        /// Retrieves the user ID from the specified claims identity.
        /// </summary>
        /// <param name="identity">The claims identity from which to retrieve the user ID.</param>
        /// <returns>
        /// The user ID if the claims identity is not null and contains a claim with the name "UserId"; otherwise, an empty string.
        /// </returns>
        /// <remarks>
        /// This method searches the claims in the provided <paramref name="identity"/> for a claim with the name "UserId" and returns its value.
        /// If the <paramref name="identity"/> is null or the claim is not found, an empty string is returned.
        /// </remarks>
        string GetUserIdFromClaims(ClaimsIdentity identity);

        /// <summary>
        /// Retrieves the first name from the specified claims identity.
        /// </summary>
        /// <param name="identity">The claims identity from which to retrieve the first name.</param>
        /// <returns>
        /// The first name if the claims identity is not null and contains a claim with the name "FirstName"; otherwise, an empty string.
        /// </returns>
        /// <remarks>
        /// This method searches the claims in the provided <paramref name="identity"/> for a claim with the name "FirstName" and returns its value.
        /// If the <paramref name="identity"/> is null or the claim is not found, an empty string is returned.
        /// </remarks>
        string GetFirstNameFromClaims(ClaimsIdentity identity);

        /// <summary>
        /// Retrieves the last name from the specified claims identity.
        /// </summary>
        /// <param name="identity">The claims identity from which to retrieve the last name.</param>
        /// <returns>
        /// The last name if the claims identity is not null and contains a claim with the name "LastName"; otherwise, an empty string.
        /// </returns>
        /// <remarks>
        /// This method searches the claims in the provided <paramref name="identity"/> for a claim with the name "LastName" and returns its value.
        /// If the <paramref name="identity"/> is null or the claim is not found, an empty string is returned.
        /// </remarks>
        string GetLastNameFromClaims(ClaimsIdentity identity);

        /// <summary>
        /// Retrieves the email address from the specified claims identity.
        /// </summary>
        /// <param name="identity">The claims identity from which to retrieve the email address.</param>
        /// <returns>
        /// The email address if the claims identity is not null and contains a claim with the name "EmailId"; otherwise, an empty string.
        /// </returns>
        /// <remarks>
        /// This method searches the claims in the provided <paramref name="identity"/> for a claim with the name "EmailId" and returns its value.
        /// If the <paramref name="identity"/> is null or the claim is not found, an empty string is returned.
        /// </remarks>
        string GetEmailIdFromClaims(ClaimsIdentity identity);

    }

    public class ClaimsHelper : IClaimsHelper
    {
        public string GetUserIdFromClaims(ClaimsIdentity identity)
        {
            if (identity == null)
                return string.Empty;

            return identity.FindFirst("UserId").Value;
        }

        public string GetFirstNameFromClaims(ClaimsIdentity identity)
        {
            if (identity == null)
                return string.Empty;

            return identity.FindFirst("FirstName").Value;
        }

        public string GetLastNameFromClaims(ClaimsIdentity identity)
        {
            if (identity == null)
                return string.Empty;

            return identity.FindFirst("LastName").Value;
        }

        public string GetEmailIdFromClaims(ClaimsIdentity identity)
        {
            if (identity == null)
                return string.Empty;

            return identity.FindFirst("EmailId").Value;
        }
    }
}
