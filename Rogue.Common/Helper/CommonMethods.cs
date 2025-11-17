using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TimeZoneConverter;

namespace Rogue.Common.Helper
{
    public static class CommonMethods
    {
        public static string Key = "mySecretkey@123";
        public static readonly int NotificationCount = 30;

        /// <summary>
        /// Encrypts the provided password by appending a key and converting it to a Base64 string.
        /// </summary>
        /// <param name="password">The password to encrypt.</param>
        /// <returns>A <see cref="string"/> representing the encrypted password in Base64 format. Returns an empty string if the provided password is null or empty.</returns>
        /// <remarks>
        /// The method appends a key (specified by the <see cref="Key"/> field) to the password, 
        /// then converts the resulting string to a byte array using UTF-8 encoding.
        /// The byte array is then converted to a Base64-encoded string.
        /// </remarks>
        public static string Encrypt(string password)
        {
            if (string.IsNullOrEmpty(password))
                return "";
            password += Key;
            var passwordBytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(passwordBytes);
        }

        /// <summary>
        /// Decrypts the provided Base64-encoded string by removing the appended key and returning the original password.
        /// </summary>
        /// <param name="base64EncodeData">The Base64-encoded string to decrypt.</param>
        /// <returns>A <see cref="string"/> representing the decrypted password. Returns an empty string if the provided data is null or empty.</returns>
        /// <remarks>
        /// The method converts the Base64-encoded string to a byte array using UTF-8 encoding,
        /// then decodes it back to a string. It then removes the key (specified by the <see cref="Key"/> field) 
        /// that was appended during encryption, and returns the original password.
        /// </remarks>
        public static string Decrypt(string base64EncodeData)
        {
            if (string.IsNullOrEmpty(base64EncodeData))
                return "";
            var base64EncodeBytes = Convert.FromBase64String(base64EncodeData);
            var result = Encoding.UTF8.GetString(base64EncodeBytes);
            result = result.Substring(0, result.Length - Key.Length);
            return result;
        }

        /// <summary>
        /// Retrieves a list of time zones and formats them as <see cref="SelectListItem"/> objects.
        /// </summary>
        /// <returns>A <see cref="List{SelectListItem}"/> containing time zone display names and their corresponding identifiers. 
        /// On Windows, the display name is shown as is, while on non-Windows platforms, it includes the time zone ID.</returns>
        /// <remarks>
        /// The method uses <see cref="TimeZoneInfo.GetSystemTimeZones"/> to get all system time zones and creates a list of 
        /// <see cref="SelectListItem"/> objects where each item represents a time zone. The <see cref="SelectListItem.Text"/> property 
        /// is formatted based on the platform: for Windows, it shows the full display name, and for other platforms, it shows 
        /// the display name followed by the time zone ID.
        /// </remarks>
        public static List<SelectListItem> TimezoneList()
        {
            return (from tx in TimeZoneInfo.GetSystemTimeZones()
                    select new SelectListItem()
                    {
                        Text = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? tx.DisplayName : $"{tx.DisplayName.Split(' ')[0]} {tx.Id}",
                        Value = tx.Id
                    }).ToList();
        }

        /// <summary>
        /// Creates a list of <see cref="SelectListItem"/> objects for a yes/no dropdown list.
        /// </summary>
        /// <returns>A <see cref="List{SelectListItem}"/> with two items: "Yes" and "No", with corresponding values "Yes" and "No".</returns>
        /// <remarks>
        /// This method generates a dropdown list with two options: "Yes" and "No". Each option is represented by a <see cref="SelectListItem"/> 
        /// where both the <see cref="SelectListItem.Text"/> and <see cref="SelectListItem.Value"/> properties are set to the respective 
        /// option values.
        /// </remarks>
        public static List<SelectListItem> YesNoDropDownList()
        {
            return new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
        }

        /// <summary>
        /// Creates a list of <see cref="SelectListItem"/> objects for a dropdown list with weekly and bi-weekly options.
        /// </summary>
        /// <returns>A <see cref="List{SelectListItem}"/> with two items: "Weekly" and "Bi-Weekly", with corresponding values "Weekly" and "Bi-Weekly".</returns>
        /// <remarks>
        /// This method generates a dropdown list with two options: "Weekly" and "Bi-Weekly". Each option is represented by a <see cref="SelectListItem"/> 
        /// where both the <see cref="SelectListItem.Text"/> and <see cref="SelectListItem.Value"/> properties are set to the respective 
        /// option values.
        /// </remarks>
        public static List<SelectListItem> WeeklyBiWeeklyDropDownList()
        {
            return new List<SelectListItem>
                {
                    new SelectListItem{ Text="Weekly", Value = "Weekly" },
                    new SelectListItem{ Text="Bi-Weekly", Value = "Bi-Weekly" },
                };
        }

        /// <summary>
        /// Creates a list of <see cref="SelectListItem"/> objects for a dropdown list with various payroll type options.
        /// </summary>
        /// <returns>A <see cref="List{SelectListItem}"/> with four items representing different payroll types: "Salary", "Hourly", "DayRate", and "HourlyContract", each with corresponding values.</returns>
        /// <remarks>
        /// This method generates a dropdown list with four payroll type options. Each option is represented by a <see cref="SelectListItem"/> 
        /// where both the <see cref="SelectListItem.Text"/> and <see cref="SelectListItem.Value"/> properties are set to the respective 
        /// payroll type values.
        /// </remarks>
        public static List<SelectListItem> PayrollTypeDropDownList()
        {
            return new List<SelectListItem>
                {
                    new SelectListItem{ Text="Salary", Value = "Salary" },
                    new SelectListItem{ Text="Hourly", Value = "Hourly" },
                    new SelectListItem{ Text="DayRate", Value = "DayRate" },
                    new SelectListItem{ Text="HourlyContract", Value = "HourlyContract" },
                };
        }

        /// <summary>
        /// Gets the end of the day for the specified <see cref="DateTime"/> instance.
        /// </summary>
        /// <param name="date">The <see cref="DateTime"/> instance for which the end of the day is calculated.</param>
        /// <returns>A new <see cref="DateTime"/> instance representing the last moment of the day (23:59:59.999) for the given date.</returns>
        /// <remarks>
        /// This extension method adjusts the time component of the <see cref="DateTime"/> instance to represent the end of the day.
        /// The returned <see cref="DateTime"/> will have the time set to 23:59:59.999, effectively representing the last millisecond of the day.
        /// </remarks>
        public static DateTime EndOfDay(this DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 23, 59, 59, 999);
        }

        /// <summary>
        /// Gets the start of the day for the specified <see cref="DateTime"/> instance.
        /// </summary>
        /// <param name="date">The <see cref="DateTime"/> instance for which the start of the day is calculated.</param>
        /// <returns>A new <see cref="DateTime"/> instance representing the first moment of the day (00:00:00.000) for the given date.</returns>
        /// <remarks>
        /// This extension method adjusts the time component of the <see cref="DateTime"/> instance to represent the start of the day.
        /// The returned <see cref="DateTime"/> will have the time set to 00:00:00.000, effectively representing the first millisecond of the day.
        /// </remarks>
        public static DateTime StartOfDay(this DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, 0);
        }

        /// <summary>
        /// Gets the start of the day (12:00 AM) for the specified <see cref="DateTime"/> instance.
        /// </summary>
        /// <param name="date">The <see cref="DateTime"/> instance for which the start of the day is calculated.</param>
        /// <returns>A new <see cref="DateTime"/> instance representing midnight (00:00:00.000) for the given date.</returns>
        /// <remarks>
        /// This extension method sets the time component of the <see cref="DateTime"/> instance to 12:00 AM.
        /// The returned <see cref="DateTime"/> represents midnight of the day, which is the first moment of the day.
        /// </remarks>
        public static DateTime EndOfDay12AM(this DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, 0);
        }

        public static DateTime ToPacificTime(this DateTime dateTime)
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(dateTime, TZConvert.GetTimeZoneInfo("Pacific Standard Time").Id);
        }

        public static async Task<string> ImageUrlToBase64(string imageUrl)
        {
            // Create HttpClient handler to bypass SSL validation
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true
            };
            var httClient = new HttpClient(handler);
            var imageBytes = await httClient.GetByteArrayAsync(imageUrl);

            // Convert the image byte array to Base64 string
            string base64Image = Convert.ToBase64String(imageBytes);

            // Optionally, prepend the Base64 string with the correct format for displaying in HTML
            return $"data:image/png;base64,{base64Image}";
        }

        public static long ExtractNumbers(string input)
        {
            long result = 0;
            if (!string.IsNullOrEmpty(input))
            {
                Match match = Regex.Match(input, @"\d+$");
                string value = match.Success ? match.Value : string.Empty;
                long.TryParse(value, out result);
            }
            return result;
        }

        public static int? ExtractNumericPart(string purchaseOrderNo)
        {
            if(string.IsNullOrWhiteSpace(purchaseOrderNo))
                return 0;
            // Regular expression to match numeric part in the string
            var match = Regex.Match(purchaseOrderNo, @"\d+");

            // If a numeric part is found, return it as an integer
            return match.Success ? int.Parse(match.Value) : (int?)null;
        }


        #region Enums functions

        /// <summary>
        /// Retrieves a list of <see cref="EnumModel"/> objects representing the values and descriptions of an enum type.
        /// </summary>
        /// <typeparam name="T">The enum type for which the values and descriptions are retrieved.</typeparam>
        /// <returns>A list of <see cref="EnumModel"/> objects, each containing the value and description of an enum member. Returns an empty list if the type <typeparamref name="T"/> is not an enum or if an error occurs.</returns>
        /// <remarks>
        /// This method uses reflection to get the enum values and their associated <see cref="DescriptionAttribute"/> attributes.
        /// The <see cref="EnumModel"/> objects are populated with the integer value and description of each enum member.
        /// If the enum type does not have a <see cref="DescriptionAttribute"/> for a member, the member's name is used as the description.
        /// </remarks>
        public static List<EnumModel> GetEnumLst<T>()
        {
            List<EnumModel> MyEnumLst = new List<EnumModel>();
            try
            {
                Type enumType = typeof(T);
                if (enumType.BaseType != typeof(Enum))
                {
                    MyEnumLst = new List<EnumModel>();
                }
                else
                {
                    foreach (dynamic e in Enum.GetValues(typeof(T)))
                    {
                        var fi = e.GetType().GetField(e.ToString());
                        var attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
                        EnumModel TV = new EnumModel()
                        {
                            Value = (int)e,
                            Name = attributes.Length > 0 ? attributes[0].Description : e.ToString()
                        };
                        MyEnumLst.Add(TV);
                    }
                }
            }
            catch
            {
                MyEnumLst = new List<EnumModel>();
            }
            return MyEnumLst;
        }

        /// <summary>
        /// Retrieves the description attribute of an enum value, or the enum value's name if no description attribute is found.
        /// </summary>
        /// <param name="value">The enum value for which the description is retrieved.</param>
        /// <returns>The description of the enum value if a <see cref="DescriptionAttribute"/> is present; otherwise, the name of the enum value.</returns>
        /// <remarks>
        /// This method uses reflection to get the <see cref="DescriptionAttribute"/> applied to the enum value.
        /// If the <see cref="DescriptionAttribute"/> is not present, the method returns the name of the enum value.
        /// </remarks>
        public static string GetDescriptionFromEnumValue(Enum value)
        {
            return value.GetType()
                .GetField(value.ToString())
                .GetCustomAttributes(typeof(DescriptionAttribute), false)
                .SingleOrDefault() is DescriptionAttribute attribute ? Convert.ToString(attribute.Description) : value.ToString();
        }

        /// <summary>
        /// Retrieves the enum value that corresponds to the specified description attribute.
        /// </summary>
        /// <param name="description">The description or name of the enum value to retrieve.</param>
        /// <returns>The enum value that matches the given description attribute.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the type <typeparamref name="T"/> is not an enum.</exception>
        /// <exception cref="ArgumentException">Thrown when no enum value matches the given description.</exception>
        /// <remarks>
        /// This method searches the enum type <typeparamref name="T"/> for a field with a <see cref="DescriptionAttribute"/>
        /// that matches the specified description. If no such attribute is found, it compares the field name directly.
        /// If no matching value is found, an <see cref="ArgumentException"/> is thrown.
        /// </remarks>
        public static T GetValueFromDescription<T>(string description)
        {
            var type = typeof(T);
            if (!type.IsEnum) throw new InvalidOperationException();
            foreach (var field in type.GetFields())
            {
                if (Attribute.GetCustomAttribute(field,
                  typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
                {
                    if (attribute.Description == description)
                        return (T)field.GetValue(null);
                }
                else
                {
                    if (field.Name == description)
                        return (T)field.GetValue(null);
                }
            }
            throw new ArgumentException("Not found.", nameof(description));
        }

        /// <summary>
        /// Retrieves the description attribute of the enum value associated with the specified integer value.
        /// </summary>
        /// <typeparam name="TEnum">The enum type to retrieve the description from.</typeparam>
        /// <param name="value">The integer value representing the enum value.</param>
        /// <returns>
        /// The description of the enum value if it exists; otherwise, an empty string.
        /// </returns>
        /// <exception cref="ArgumentException">Thrown when the specified value does not correspond to a valid enum value.</exception>
        /// <remarks>
        /// This method converts the integer value to the corresponding enum type <typeparamref name="TEnum"/> and
        /// retrieves the description from the <see cref="DescriptionAttribute"/> if available. If the value is null
        /// or an error occurs during the conversion or description retrieval, an empty string is returned.
        /// </remarks>
        public static string GetEnumDescription<TEnum>(int? value)
        {
            try
            {
                if (value != null)
                {
                    return GetDescription((Enum)(object)(TEnum)(object)value);
                }
                else
                {
                    return string.Empty;
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Retrieves the description attribute of the specified enum value.
        /// </summary>
        /// <param name="input">The enum value to retrieve the description from.</param>
        /// <returns>
        /// The description of the enum value if it exists; otherwise, the string representation of the enum value.
        /// </returns>
        /// <remarks>
        /// This method uses reflection to retrieve the <see cref="DescriptionAttribute"/> of the enum value if available.
        /// If the description attribute is not found, it returns the enum value's string representation.
        /// </remarks>
        public static string GetDescription(Enum input)
        {
            Type type = input.GetType();
            MemberInfo[] memInfo = type.GetMember(input.ToString());
            if (memInfo != null && memInfo.Length > 0)
            {
                object[] attrs = memInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attrs != null && attrs.Length > 0)
                {
                    return ((DescriptionAttribute)attrs[0]).Description;
                }
            }
            return Convert.ToString(input);
        }

        /// <summary>
        /// Generates a list of <see cref="SelectListItem"/> for the specified enum type.
        /// </summary>
        /// <typeparam name="T">The enum type to generate the list for.</typeparam>
        /// <returns>
        /// A list of <see cref="SelectListItem"/> where each item represents an enum value.
        /// The <see cref="SelectListItem.Value"/> is set to the enum's integer value, and the <see cref="SelectListItem.Text"/> 
        /// is set to the description attribute if present, or the enum name if not.
        /// </returns>
        /// <remarks>
        /// This method uses reflection to create a list of <see cref="SelectListItem"/> for the given enum type. Each list item 
        /// represents an enum value with its integer value as the <see cref="SelectListItem.Value"/> and its description 
        /// (from the <see cref="DescriptionAttribute"/>) as the <see cref="SelectListItem.Text"/>. If the description attribute 
        /// is not present, the enum's name is used as the text.
        /// The resulting list is ordered by the enum value.
        /// </remarks>
        /// <exception cref="ArgumentException">Thrown when the type parameter is not an enum.</exception>
        public static List<SelectListItem> GetEnumLists<T>()
        {
            List<SelectListItem> MyEnumLst = new List<SelectListItem>();
            try
            {
                Type enumType = typeof(T);
                if (enumType.BaseType != typeof(Enum))
                {
                    MyEnumLst = new List<SelectListItem>();
                }
                else
                {
                    foreach (var e in Enum.GetValues(typeof(T)))
                    {
                        var fi = e.GetType().GetField(e.ToString());
                        var attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
                        SelectListItem TV = new SelectListItem
                        {
                            Value = Convert.ToString((int)e),
                            Text = (attributes.Length > 0) ? attributes[0].Description : e.ToString()
                        };
                        MyEnumLst.Add(TV);
                    }
                    return MyEnumLst.OrderBy(e => e.Value).ToList();
                }
            }
            catch
            {
                MyEnumLst = new List<SelectListItem>();
            }
            return MyEnumLst;
        }
        #endregion
    }
}
