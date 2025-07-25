using Kendo.Mvc;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace Rogue.Web.Common
{
    public static class CommonHelper
    {
        public static int PageSize = 10;
        public static int ImportPageSize = 15;
        public static int[] RecordPerPageList = new[] { 5, 10, 20, 50, 100, 200, 500 };

        /// <summary>
        /// Converts a <see cref="DataSourceRequest"/> to a <see cref="DataSourceRequestModel"/>.
        /// </summary>
        /// <param name="request">The <see cref="DataSourceRequest"/> object containing pagination, sorting, and filtering information.</param>
        /// <returns>A <see cref="DataSourceRequestModel"/> object that represents the same pagination, sorting, and filtering information as the input <paramref name="request"/>.</returns>
        /// <remarks>
        /// This method extracts sorting and filtering details from the provided <paramref name="request"/> object and creates a new <see cref="DataSourceRequestModel"/> object.
        /// It uses the <see cref="GetSortDescriptors"/> and <see cref="GetFilterDescriptors"/> methods to process sorting and filtering details respectively.
        /// The resulting <see cref="DataSourceRequestModel"/> object contains the current page number, page size, list of sort descriptors, and list of filter descriptors.
        /// </remarks>
        public static DataSourceRequestModel GetDataSourceRequestModel(DataSourceRequest request)
        {
            List<SortDescriptorModel> Sorts = GetSortDescriptors(request);
            List<FilterDescriptorModel> Filters = GetFilterDescriptors(new List<FilterDescriptorModel>(), request.Filters);
            return new DataSourceRequestModel
            {
                Page = request.Page,
                PageSize = request.PageSize,
                Sorts = Sorts,
                Filters = Filters
            };
        }

        /// <summary>
        /// Converts a list of <see cref="SortDescriptor"/> objects from a <see cref="DataSourceRequest"/> to a list of <see cref="SortDescriptorModel"/> objects.
        /// </summary>
        /// <param name="request">The <see cref="DataSourceRequest"/> object containing sorting information.</param>
        /// <returns>A list of <see cref="SortDescriptorModel"/> objects representing the sorting information extracted from the <paramref name="request"/>.</returns>
        /// <remarks>
        /// This method checks if the provided <paramref name="request"/> is not null and contains sorting information. It then iterates through each <see cref="SortDescriptor"/> in the <paramref name="request"/> and maps it to a <see cref="SortDescriptorModel"/>.
        /// The resulting list contains <see cref="SortDescriptorModel"/> objects, each representing a sorting criterion with the field name and sort direction.
        /// If the <paramref name="request"/> does not contain sorting information or is null, an empty list is returned.
        /// </remarks>
        public static List<SortDescriptorModel> GetSortDescriptors(DataSourceRequest request)
        {
            List<SortDescriptorModel> sortDescriptors = new List<SortDescriptorModel>();

            if (request != null && request.Sorts != null && request.Sorts.Count > 0)
            {
                foreach (SortDescriptor sortDescriptor in request.Sorts)
                {
                    SortDescriptorModel objsortDescriptor = new SortDescriptorModel();
                    objsortDescriptor.Direction = (int)sortDescriptor.SortDirection;
                    objsortDescriptor.Field = sortDescriptor.Member;
                    sortDescriptors.Add(objsortDescriptor);
                }
            }
            return sortDescriptors;
        }

        /// <summary>
        /// Recursively converts a collection of <see cref="IFilterDescriptor"/> objects into a list of <see cref="FilterDescriptorModel"/> objects.
        /// </summary>
        /// <param name="output">The list of <see cref="FilterDescriptorModel"/> objects to which the converted filter descriptors will be added.</param>
        /// <param name="filters">The collection of <see cref="IFilterDescriptor"/> objects to be converted.</param>
        /// <returns>A list of <see cref="FilterDescriptorModel"/> objects representing the filter descriptors extracted from the <paramref name="filters"/> collection.</returns>
        /// <remarks>
        /// This method processes each <see cref="IFilterDescriptor"/> in the <paramref name="filters"/> collection. If the filter descriptor is a <see cref="CompositeFilterDescriptor"/>, the method is called recursively to process its nested filters.
        /// If the filter descriptor is a <see cref="FilterDescriptor"/>, it is converted into a <see cref="FilterDescriptorModel"/> and added to the <paramref name="output"/> list.
        /// The resulting list contains <see cref="FilterDescriptorModel"/> objects, each representing a filter criterion with the field name, operator type, and value.
        /// If the <paramref name="filters"/> collection contains nested composite filters, the method ensures that all nested filters are processed appropriately.
        /// </remarks>
        public static List<FilterDescriptorModel> GetFilterDescriptors(List<FilterDescriptorModel> output, IEnumerable<IFilterDescriptor> filters)
        {
            if (filters == null)
                return output;

            foreach (var filterDescriptor in filters)
            {
                if (filterDescriptor is CompositeFilterDescriptor composite)
                {
                    output = GetFilterDescriptors(output, composite.FilterDescriptors);
                }
                else
                {
                    var descriptor = ((FilterDescriptor)filterDescriptor);
                    output.Add(new FilterDescriptorModel
                    {
                        Field = descriptor.Member,
                        OperatorType = (int)descriptor.Operator,
                        Value = descriptor.Value
                    });
                }
            }

            return output;
        }

        /// <summary>
        /// Retrieves the description attribute of an enumeration value, if available. Otherwise, returns the string representation of the enumeration value.
        /// </summary>
        /// <param name="value">The enumeration value for which the description is to be retrieved.</param>
        /// <returns>
        /// A string containing the description attribute of the enumeration value if it is defined. If no description attribute is found, returns the string representation of the enumeration value.
        /// </returns>
        /// <remarks>
        /// This method uses reflection to obtain the field information for the provided <paramref name="value"/>. It then checks if the field has a <see cref="DescriptionAttribute"/> applied.
        /// If the description attribute is present, its description is returned. If no description attribute is found, the method returns the enumeration value's string representation.
        /// If the provided <paramref name="value"/> is not a valid enumeration value or if the field information cannot be retrieved, the method returns an empty string.
        /// </remarks>
        public static string GetEnumDescription(Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());
            if (fi == null)
                return string.Empty;
            DescriptionAttribute[] attributes = fi.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];
            if (attributes != null && attributes.Any())
            {
                return attributes.First().Description;
            }
            return value.ToString();
        }

        /// <summary>
        /// Retrieves a list of <see cref="EnumModel"/> objects representing the values and descriptions of an enumeration type.
        /// </summary>
        /// <typeparam name="T">The enumeration type to retrieve values and descriptions for. It must be an enumeration.</typeparam>
        /// <returns>A list of <see cref="EnumModel"/> objects, each representing an enumeration value and its associated description, sorted by the enumeration value.</returns>
        /// <remarks>
        /// This method first checks if the type parameter <typeparamref name="T"/> is an enumeration. If it is not, an empty list is returned.
        /// For each value in the enumeration, the method uses reflection to get the field information and the description attribute if it is present.
        /// It creates an <see cref="EnumModel"/> for each enumeration value, setting the `Value` property to the integer value of the enumeration and the `Name` property to the description or the enumeration value's name if no description is found.
        /// The resulting list is sorted by the enumeration value and returned. In case of any exceptions, an empty list is returned.
        /// </remarks>
        public static List<EnumModel> GetEnumList<T>()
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
                    foreach (var e in Enum.GetValues(typeof(T)))
                    {
                        var fi = e.GetType().GetField(e.ToString());
                        var attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
                        EnumModel TV = new EnumModel();
                        TV.Value = (int)e;
                        TV.Name = (attributes.Length > 0) ? attributes[0].Description : e.ToString();
                        MyEnumLst.Add(TV);
                    }
                    return MyEnumLst.OrderBy(e => e.Value).ToList();
                }
            }
            catch
            {
                MyEnumLst = new List<EnumModel>();
            }
            return MyEnumLst;
        }

        /// <summary>
        /// Retrieves a list of <see cref="SelectListItem"/> objects representing the values and descriptions of an enumeration type.
        /// </summary>
        /// <typeparam name="T">The enumeration type to retrieve values and descriptions for. It must be an enumeration.</typeparam>
        /// <returns>A list of <see cref="SelectListItem"/> objects, each representing an enumeration value and its associated description, sorted by the enumeration value.</returns>
        /// <remarks>
        /// This method first checks if the type parameter <typeparamref name="T"/> is an enumeration. If it is not, an empty list is returned.
        /// For each value in the enumeration, the method uses reflection to get the field information and the description attribute if it is present.
        /// It creates a <see cref="SelectListItem"/> for each enumeration value, setting the `Value` property to the string representation of the integer value of the enumeration and the `Text` property to the description or the enumeration value's name if no description is found.
        /// The resulting list is sorted by the enumeration value and returned. In case of any exceptions, an empty list is returned.
        /// </remarks>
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
                        SelectListItem TV = new SelectListItem();
                        TV.Value = Convert.ToString((int)e);
                        TV.Text = (attributes.Length > 0) ? attributes[0].Description : e.ToString();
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
    }
}
