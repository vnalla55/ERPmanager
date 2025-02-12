using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class VendorUsersListCustomBiding
    {
        public enum VendorUsersFields
        {
            FullName,
            PhoneNumber,
            Email,
            DisplayVendorUserRoleNames,
            City,
            State,
            ZipCode,
            Country,
            StatusText
        }

        public static IQueryable<VendorUsersListViewModel> ApplyFiltering(this IQueryable<VendorUsersListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
        {
            if (filterDescriptors.Any())
            {
                foreach (var filterDescriptor in filterDescriptors)
                {
                    data = ApplyFilter(data, filterDescriptor);
                }
            }
            return data;
        }

        private static IQueryable<VendorUsersListViewModel> ApplyFilter(IQueryable<VendorUsersListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            VendorUsersFields FilterEnum = (VendorUsersFields)Enum.Parse(typeof(VendorUsersFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case VendorUsersFields.FullName:
                    string fullName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FullName) && o.FullName.Contains(fullName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FullName) && !o.FullName.Contains(fullName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FullName) && Equals(o.FullName, fullName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FullName) && Equals(o.FullName, fullName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FullName) && o.FullName.StartsWith(fullName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FullName) && o.FullName.EndsWith(fullName) == true);
                            break;
                    }
                    break;

                case VendorUsersFields.PhoneNumber:
                    string phoneNumber = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.Contains(phoneNumber));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && !o.PhoneNumber.Contains(phoneNumber));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && Equals(o.PhoneNumber, phoneNumber) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && Equals(o.PhoneNumber, phoneNumber) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.StartsWith(phoneNumber) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.EndsWith(phoneNumber) == true);
                            break;
                    }
                    break;

                case VendorUsersFields.Email:
                    string email = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Email) && o.Email.Contains(email));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Email) && !o.Email.Contains(email));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Email) && Equals(o.Email, email) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Email) && Equals(o.Email, email) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Email) && o.Email.StartsWith(email) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Email) && o.Email.EndsWith(email) == true);
                            break;
                    }
                    break;

                case VendorUsersFields.DisplayVendorUserRoleNames:
                    string displayVendorUserRoleNames = Convert.ToString(filterDescriptor.Value);
                    var sourceList = source.ToList();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            sourceList = sourceList.Where(o => !string.IsNullOrEmpty(o.DisplayVendorUserRoleNames) && o.DisplayVendorUserRoleNames.Contains(displayVendorUserRoleNames)).ToList();
                            source = sourceList.AsQueryable<VendorUsersListViewModel>();
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            sourceList = sourceList.Where(o => !string.IsNullOrEmpty(o.DisplayVendorUserRoleNames) && !o.DisplayVendorUserRoleNames.Contains(displayVendorUserRoleNames)).ToList();
                            source = sourceList.AsQueryable<VendorUsersListViewModel>();
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            sourceList = sourceList.Where(o => !string.IsNullOrEmpty(o.DisplayVendorUserRoleNames) && Equals(o.DisplayVendorUserRoleNames, displayVendorUserRoleNames) == true).ToList();
                            source = sourceList.AsQueryable<VendorUsersListViewModel>();
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            sourceList = sourceList.Where(o => !string.IsNullOrEmpty(o.DisplayVendorUserRoleNames) && Equals(o.DisplayVendorUserRoleNames, displayVendorUserRoleNames) == false).ToList();
                            source = sourceList.AsQueryable<VendorUsersListViewModel>();
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            sourceList = sourceList.Where(o => !string.IsNullOrEmpty(o.DisplayVendorUserRoleNames) && o.DisplayVendorUserRoleNames.StartsWith(displayVendorUserRoleNames) == true).ToList();
                            source = sourceList.AsQueryable<VendorUsersListViewModel>();
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            sourceList = sourceList.Where(o => !string.IsNullOrEmpty(o.DisplayVendorUserRoleNames) && o.DisplayVendorUserRoleNames.EndsWith(displayVendorUserRoleNames) == true).ToList();
                            source = sourceList.AsQueryable<VendorUsersListViewModel>();
                            break;
                    }
                    break;

                case VendorUsersFields.City:
                    string city = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.City) && o.City.Contains(city));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.City) && !o.City.Contains(city));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.City) && Equals(o.City, city) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.City) && Equals(o.City, city) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.City) && o.City.StartsWith(city) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.City) && o.City.EndsWith(city) == true);
                            break;
                    }
                    break;

                case VendorUsersFields.State:
                    string state = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.State) && o.State.Contains(state));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.State) && !o.State.Contains(state));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.State) && Equals(o.State, state) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.State) && Equals(o.State, state) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.State) && o.State.StartsWith(state) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.State) && o.State.EndsWith(state) == true);
                            break;
                    }
                    break;

                case VendorUsersFields.ZipCode:
                    string zipCode = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ZipCode) && o.ZipCode.Contains(zipCode));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ZipCode) && !o.ZipCode.Contains(zipCode));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ZipCode) && Equals(o.ZipCode, zipCode) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ZipCode) && Equals(o.ZipCode, zipCode) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ZipCode) && o.ZipCode.StartsWith(zipCode) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ZipCode) && o.ZipCode.EndsWith(zipCode) == true);
                            break;
                    }
                    break;

                case VendorUsersFields.Country:
                    string country = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.County) && o.County.Contains(country));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.County) && !o.County.Contains(country));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.County) && Equals(o.County, country) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.County) && Equals(o.County, country) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.County) && o.County.StartsWith(country) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.County) && o.County.EndsWith(country) == true);
                            break;
                    }
                    break;

                case VendorUsersFields.StatusText:
                    string statusText = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StatusText) && o.StatusText.Contains(statusText));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StatusText) && !o.StatusText.Contains(statusText));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StatusText) && Equals(o.StatusText, statusText) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StatusText) && Equals(o.StatusText, statusText) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StatusText) && o.StatusText.StartsWith(statusText) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StatusText) && o.StatusText.EndsWith(statusText) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<VendorUsersListViewModel> ApplyPaging(this IQueryable<VendorUsersListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<VendorUsersListViewModel> ApplySorting(this IQueryable<VendorUsersListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
        {
            if (sortDescriptors.Any())
            {
                foreach (SortDescriptorModel sortDescriptor in sortDescriptors)
                {
                    data = AddSortExpression(data, sortDescriptor.Direction, sortDescriptor.Field);
                }
            }
            return data;
        }

        private static IQueryable<VendorUsersListViewModel> AddSortExpression(IQueryable<VendorUsersListViewModel> data, int sortDirection, string memberName)
        {
            VendorUsersFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case VendorUsersFields.FullName:
                        data = data.OrderBy(order => order.FullName);
                        break;
                    case VendorUsersFields.PhoneNumber:
                        data = data.OrderBy(order => order.PhoneNumber);
                        break;
                    case VendorUsersFields.Email:
                        data = data.OrderBy(order => order.Email);
                        break;
                    case VendorUsersFields.DisplayVendorUserRoleNames:
                        data = data.OrderBy(order => order.DisplayVendorUserRoleNames);
                        break;
                    case VendorUsersFields.City:
                        data = data.OrderBy(order => order.City);
                        break;
                    case VendorUsersFields.State:
                        data = data.OrderBy(order => order.State);
                        break;
                    case VendorUsersFields.ZipCode:
                        data = data.OrderBy(order => order.ZipCode);
                        break;
                    case VendorUsersFields.Country:
                        data = data.OrderBy(order => order.County);
                        break;
                    case VendorUsersFields.StatusText:
                        data = data.OrderBy(order => order.StatusText);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case VendorUsersFields.FullName:
                        data = data.OrderByDescending(order => order.FullName);
                        break;
                    case VendorUsersFields.PhoneNumber:
                        data = data.OrderByDescending(order => order.PhoneNumber);
                        break;
                    case VendorUsersFields.Email:
                        data = data.OrderByDescending(order => order.Email);
                        break;
                    case VendorUsersFields.DisplayVendorUserRoleNames:
                        data = data.OrderByDescending(order => order.DisplayVendorUserRoleNames);
                        break;
                    case VendorUsersFields.City:
                        data = data.OrderByDescending(order => order.City);
                        break;
                    case VendorUsersFields.State:
                        data = data.OrderByDescending(order => order.State);
                        break;
                    case VendorUsersFields.ZipCode:
                        data = data.OrderByDescending(order => order.ZipCode);
                        break;
                    case VendorUsersFields.Country:
                        data = data.OrderByDescending(order => order.County);
                        break;
                    case VendorUsersFields.StatusText:
                        data = data.OrderByDescending(order => order.StatusText);
                        break;
                }
            }
            return data;
        }

        private static VendorUsersFields GetFieldEnum(string FieldValue)
        {
            return (VendorUsersFields)Enum.Parse(typeof(VendorUsersFields), FieldValue);
        }

    }
}
