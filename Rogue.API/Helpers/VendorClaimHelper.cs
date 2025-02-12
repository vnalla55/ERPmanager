using System.Security.Claims;

namespace Rogue.API.Helpers
{
    public interface IVendorClaimHelper
    {
        /// <summary>
        /// Retrieves the vendor ID from the specified claims identity.
        /// </summary>
        /// <param name="identity">The claims identity from which to retrieve the vendor ID.</param>
        /// <returns>The vendor ID extracted from the claims identity. Returns 0 if the identity is null or the ID is not found or cannot be parsed.</returns>
        /// <remarks>
        /// This method looks for a claim with the type "VendorId" and attempts to parse its value as a long. 
        /// If the claim is not present or the value cannot be parsed, it returns 0.
        /// </remarks>
        long GetVendorIdFromClaims(ClaimsIdentity identity);

        /// <summary>
        /// Retrieves the vendor name from the specified claims identity.
        /// </summary>
        /// <param name="identity">The claims identity from which to retrieve the vendor name.</param>
        /// <returns>The vendor name extracted from the claims identity. Returns an empty string if the identity is null or the vendor name claim is not found.</returns>
        /// <remarks>
        /// This method looks for a claim with the type "VendorName". 
        /// If the claim is not present or the identity is null, it returns an empty string.
        /// </remarks>
        string GetVendorNameFromClaims(ClaimsIdentity identity);

        /// <summary>
        /// Retrieves the email address from the specified claims identity.
        /// </summary>
        /// <param name="identity">The claims identity from which to retrieve the email address.</param>
        /// <returns>The email address extracted from the claims identity. Returns an empty string if the identity is null or the email claim is not found.</returns>
        /// <remarks>
        /// This method looks for a claim with the type "Email". 
        /// If the claim is not present or the identity is null, it returns an empty string.
        /// </remarks>
        string GetEmailFromClaims(ClaimsIdentity identity);
    }

    public class VendorClaimHelper : IVendorClaimHelper
    {
        public long GetVendorIdFromClaims(ClaimsIdentity identity)
        {
            if (identity == null)
                return 0;

            var Id = identity.FindFirst("VendorId").Value;
            if (!string.IsNullOrEmpty(Id))
                return long.Parse(Id);
            else
                return 0;
        }

        public string GetVendorNameFromClaims(ClaimsIdentity identity)
        {
            if (identity == null)
                return string.Empty;

            return identity.FindFirst("VendorName").Value;
        }


        public string GetEmailFromClaims(ClaimsIdentity identity)
        {
            if (identity == null)
                return string.Empty;

            return identity.FindFirst("Email").Value;
        }
    }
}
