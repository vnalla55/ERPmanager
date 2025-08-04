using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;

namespace Rogue.Web.Models
{
    public static class UserSession
    {
        private static IHttpContextAccessor _accessor;
        public static void Configure(IHttpContextAccessor httpContextAccessor)
        {
            _accessor = httpContextAccessor;
        }

        public static HttpContext HttpContext => _accessor.HttpContext;

        /// <summary>
        /// Gets or sets the user ID stored in the session.
        /// </summary>
        /// <remarks>
        /// The getter retrieves the user ID from the session. If the ID is not present or cannot be parsed as a valid GUID, it returns <see cref="Guid.Empty"/>.
        /// The setter stores the provided GUID value as a string in the session.
        /// </remarks>
        /// <value>
        /// The user ID as a <see cref="Guid"/>. If the ID is not set or invalid, <see cref="Guid.Empty"/> is returned.
        /// </value>
        public static Guid UserID
        {
            get
            {
                //if (HttpContext.Session.GetString("UserID") == null || Guid.Parse(HttpContext.Session.GetString("UserID")) == Guid.Empty)
                //    return Guid.Empty;
                //else
                //    return Guid.Parse(Convert.ToString(HttpContext.Session.GetString("UserID")));
                var id = HttpContext.Session.GetString("UserID");
                Guid userid = Guid.Empty;
                var isParsed = Guid.TryParse(id, out userid);
                if (!isParsed)
                    userid = Guid.Empty;
                return userid;
            }
            set
            {
                //HttpContext.Session.SetString("UserID", Convert.ToString(value));
                HttpContext.Session.SetSafeString("UserID", Convert.ToString(value));
            }
        }

        /// <summary>
        /// Gets or sets the tenant ID stored in the session.
        /// </summary>
        /// <remarks>
        /// The getter retrieves the tenant ID from the session. If the ID is not present or cannot be parsed as a valid GUID, it returns <see cref="Guid.Empty"/>.
        /// The setter stores the provided GUID value as a string in the session.
        /// </remarks>
        /// <value>
        /// The user ID as a <see cref="Guid"/>. If the ID is not set or invalid, <see cref="Guid.Empty"/> is returned.
        /// </value>
        public static Guid TenantId
        {
            get
            {
                //if (HttpContext.Session.GetString("UserID") == null || Guid.Parse(HttpContext.Session.GetString("UserID")) == Guid.Empty)
                //    return Guid.Empty;
                //else
                //    return Guid.Parse(Convert.ToString(HttpContext.Session.GetString("UserID")));
                var id = HttpContext.Session.GetString("TenantId");
                Guid tenantid = Guid.Empty;
                var isParsed = Guid.TryParse(id, out tenantid);
                if (!isParsed)
                    tenantid = Guid.Empty;
                return tenantid;
            }
            set
            {
                //HttpContext.Session.SetString("TenantId", Convert.ToString(value));
                HttpContext.Session.SetSafeString("TenantId", Convert.ToString(value));
            }
        }

        /// <summary>
        /// Gets or sets the email address stored in the session.
        /// </summary>
        /// <remarks>
        /// The getter retrieves the email address from the session. If the email is not present, it returns <c>null</c>.
        /// The setter stores the provided email address as a string in the session.
        /// </remarks>
        /// <value>
        /// The email address as a <see cref="string"/>. If the email is not set, <c>null</c> is returned.
        /// </value>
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
                //HttpContext.Session.SetString("Email", value);
                HttpContext.Session.SetSafeString("Email", value);
            }
        }

        /// <summary>
        /// Gets or sets the full name stored in the session.
        /// </summary>
        /// <remarks>
        /// The getter retrieves the full name from the session. If the full name is not present, it returns <c>null</c>.
        /// The setter stores the provided full name as a string in the session.
        /// </remarks>
        /// <value>
        /// The full name as a <see cref="string"/>. If the full name is not set, <c>null</c> is returned.
        /// </value>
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
                //HttpContext.Session.SetString("FullName", value);
                HttpContext.Session.SetSafeString("FullName", value);
            }
        }

        /// <summary>
        /// Gets or sets the profile information stored in the session.
        /// </summary>
        /// <remarks>
        /// The getter retrieves the profile information from the session. If the profile information is not present, it returns <c>null</c>.
        /// The setter stores the provided profile information as a string in the session.
        /// </remarks>
        /// <value>
        /// The profile information as a <see cref="string"/>. If the profile is not set, <c>null</c> is returned.
        /// </value>
        public static string Profile
        {
            get
            {
                if (HttpContext.Session.GetString("Profile") == null)
                    return null;
                else
                    return HttpContext.Session.GetString("Profile");
            }
            set
            {
                //HttpContext.Session.SetString("Profile", value);
                HttpContext.Session.SetSafeString("Profile", value);
            }
        }


        /// <summary>
        /// Gets or sets the Company profile information stored in the session.
        /// </summary>
        /// <remarks>
        /// The getter retrieves the Company profile information from the session. If the profile information is not present, it returns <c>null</c>.
        /// The setter stores the provided profile information as a string in the session.
        /// </remarks>
        /// <value>
        /// The profile information as a <see cref="string"/>. If the profile is not set, <c>null</c> is returned.
        /// </value>
        public static string CompanyProfile
        {
            get
            {
                if (HttpContext.Session.GetString("CompanyProfile") == null)
                    return null;
                else
                    return HttpContext.Session.GetString("CompanyProfile");
            }
            set
            {
                //HttpContext.Session.SetString("CompanyProfile", value);
                HttpContext.Session.SetSafeString("CompanyProfile", value);
            }
        }

        /// <summary>
        /// Gets or sets the authentication token stored in the session.
        /// </summary>
        /// <remarks>
        /// The getter retrieves the authentication token from the session. If the token is not present, it returns <c>null</c>.
        /// The setter stores the provided token as a string in the session.
        /// </remarks>
        /// <value>
        /// The authentication token as a <see cref="string"/>. If the token is not set, <c>null</c> is returned.
        /// </value>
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
                //HttpContext.Session.SetString("Token", value);
                HttpContext.Session.SetSafeString("Token", value);
            }
        }

        /// <summary>
        /// Gets or sets the list of user roles stored in the session.
        /// </summary>
        /// <remarks>
        /// The getter retrieves the list of user roles from the session. If the roles are not present, it returns <c>null</c>.
        /// The setter stores the provided list of user roles as a JSON-serialized object in the session.
        /// </remarks>
        /// <value>
        /// A <see cref="List{T}"/> of <see cref="string"/> representing the user roles. If no roles are set, <c>null</c> is returned.
        /// </value>
        public static List<string> UserRoles
        {
            get
            {
                if (HttpContext.Session.GetObjectFromJson<List<string>>("UserRoles") == null)
                    return null;
                else
                    return HttpContext.Session.GetObjectFromJson<List<string>>("UserRoles");
            }
            set
            {
                HttpContext.Session.SetObjectAsJson("UserRoles", value);

            }
        }

        /// <summary>
        /// Gets or sets the list of menu item permissions stored in the session.
        /// </summary>
        /// <remarks>
        /// The getter retrieves the list of menu item permissions from the session. If the permissions are not present, it returns <c>null</c>.
        /// The setter stores the provided list of menu item permissions as a JSON-serialized object in the session.
        /// </remarks>
        /// <value>
        /// A <see cref="List{T}"/> of <see cref="MenuItemPermissions"/> representing the menu item permissions. If no permissions are set, <c>null</c> is returned.
        /// </value>
        public static List<MenuItemPermissions> MenuPermissions
        {
            get
            {
                if (HttpContext.Session.GetObjectFromJson<List<MenuItemPermissions>>("MenuPermissions") == null)
                    return null;
                else
                    return HttpContext.Session.GetObjectFromJson<List<MenuItemPermissions>>("MenuPermissions");
            }
            set
            {
                HttpContext.Session.SetObjectAsJson("MenuPermissions", value);

            }
        }


        /// <summary>
        /// Gets or sets the Application Configuration Theme Color information stored in the session.
        /// </summary>
        /// <remarks>
        /// The getter retrieves the Application Configuration Theme Color information from the session. If the Application Configuration Theme Color information is not present, it returns <c>null</c>.
        /// The setter stores the provided Application Configuration Theme Color information as a string in the session.
        /// </remarks>
        /// <value>
        /// A <see cref="MenuItemPermissions"/> representing the Application Configuration Theme Color. If no Application Configuration Theme Color are set, <c>null</c> is returned.
        /// </value>
        public static AppConfigThemeColorModel ThemeColor
        {
            get
            {
                if (HttpContext.Session.GetObjectFromJson<AppConfigThemeColorModel>("ThemeColor") == null)
                    return null;
                else
                    return HttpContext.Session.GetObjectFromJson<AppConfigThemeColorModel>("ThemeColor");
            }
            set
            {
                HttpContext.Session.SetObjectAsJson("ThemeColor", value);
            }
        }
    }

    public static class SessionExtensions
    {
        /// <summary>
        /// Serializes the specified object to JSON and stores it in the session with the given key.
        /// </summary>
        /// <param name="session">The session where the object will be stored.</param>
        /// <param name="key">The key under which the JSON-serialized object will be stored.</param>
        /// <param name="value">The object to be serialized and stored.</param>
        /// <remarks>
        /// This method converts the provided <paramref name="value"/> to a JSON string using <see cref="JsonConvert.SerializeObject"/> and saves it in the session.
        /// </remarks>
        //public static void SetObjectAsJson(this ISession session, string key, object value)
        //{
        //    session.SetString(key, JsonConvert.SerializeObject(value));
        //}
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            if (value == null)
            {
                session.Remove(key);
            }
            else
            {
                session.SetString(key, JsonConvert.SerializeObject(value));
            }
        }

        /// <summary>
        /// Retrieves an object from the session, deserializing it from JSON using the specified key.
        /// </summary>
        /// <typeparam name="T">The type of the object to be retrieved and deserialized.</typeparam>
        /// <param name="session">The session from which the object will be retrieved.</param>
        /// <param name="key">The key under which the JSON-serialized object is stored.</param>
        /// <returns>
        /// The deserialized object of type <typeparamref name="T"/> if found; otherwise, the default value for the type <typeparamref name="T"/>.
        /// </returns>
        /// <remarks>
        /// If no value is found for the specified <paramref name="key"/> in the session, the method returns <c>default(T)</c>.
        /// </remarks>
        public static T GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
        }
        public static void SetSafeString(this ISession session, string key, string value)
        {
            if (string.IsNullOrEmpty(value))
                session.Remove(key);
            else
                session.SetString(key, value);
        }
    }
}
