using Microsoft.AspNetCore.Http;
using System;

namespace Rogue.Web.Models
{
    public static class VendorSession
    {
        private static IHttpContextAccessor _accessor;
        public static void Configure(IHttpContextAccessor httpContextAccessor)
        {
            _accessor = httpContextAccessor;
        }

        public static HttpContext HttpContext => _accessor.HttpContext;


        /// <summary>
        /// Gets or sets the user ID from the session.
        /// </summary>
        /// <value>
        /// The user ID as a <see cref="long"/>. Returns 0 if the user ID is not found in the session.
        /// </value>
        /// <remarks>
        /// The user ID is stored as a string in the session and is parsed as a <see cref="long"/> when retrieved.
        /// If the session does not contain a value for "UserID", the property will return 0.
        /// Setting the property stores the value as a string in the session.
        /// </remarks>
        public static long UserID
        {
            get
            {
                if (HttpContext.Session.GetString("UserID") == null)
                    return 0;
                else
                    return long.Parse(HttpContext.Session.GetString("UserID"));
            }
            set
            {
                HttpContext.Session.SetString("UserID", Convert.ToString(value));
            }
        }

        /// <summary>
        /// Gets or sets the email address from the session.
        /// </summary>
        /// <value>
        /// The email address as a <see cref="string"/>. Returns null if the email address is not found in the session.
        /// </value>
        /// <remarks>
        /// The email address is stored as a string in the session.
        /// If the session does not contain a value for "Email", the property will return null.
        /// Setting the property stores the value as a string in the session.
        /// </remarks>
        public static string Email
        {
            get
            {
                if (HttpContext.Session.GetString("Email") == null)
                    return null;
                else
                    return HttpContext.Session.GetString("Email");
            }
            set
            {
                HttpContext.Session.SetString("Email", value);
            }
        }

        /// <summary>
        /// Gets or sets the full name from the session.
        /// </summary>
        /// <value>
        /// The full name as a <see cref="string"/>. Returns null if the full name is not found in the session.
        /// </value>
        /// <remarks>
        /// The full name is stored as a string in the session.
        /// If the session does not contain a value for "FullName", the property will return null.
        /// Setting the property stores the value as a string in the session.
        /// </remarks>
        public static string FullName
        {
            get
            {
                if (HttpContext.Session.GetString("FullName") == null)
                    return null;
                else
                    return HttpContext.Session.GetString("FullName");
            }
            set
            {
                HttpContext.Session.SetString("FullName", value);
            }
        }

        /// <summary>
        /// Gets or sets the authentication token from the session.
        /// </summary>
        /// <value>
        /// The token as a <see cref="string"/>. Returns null if the token is not found in the session.
        /// </value>
        /// <remarks>
        /// The token is stored as a string in the session.
        /// If the session does not contain a value for "Token", the property will return null.
        /// Setting the property stores the value as a string in the session.
        /// </remarks>
        public static string Token
        {
            get
            {
                if (HttpContext.Session.GetString("Token") == null)
                    return null;
                else
                    return HttpContext.Session.GetString("Token");
            }
            set
            {
                HttpContext.Session.SetString("Token", value);
            }
        }

    }
}
