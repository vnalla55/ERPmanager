using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class UserLoginHistoryCustomBinding
    {
        public enum UserLoginHistoryFields
        {
            Email,
            IPAddress
        }

        public static IQueryable<UserLoginHistoryViewModel> ApplyFiltering(this IQueryable<UserLoginHistoryViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<UserLoginHistoryViewModel> ApplyFilter(IQueryable<UserLoginHistoryViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            UserLoginHistoryFields FilterEnum = (UserLoginHistoryFields)Enum.Parse(typeof(UserLoginHistoryFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case UserLoginHistoryFields.Email:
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
                case UserLoginHistoryFields.IPAddress:
                    string ipAddress = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IPAddress) && o.IPAddress.Contains(ipAddress));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IPAddress) && !o.IPAddress.Contains(ipAddress));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IPAddress) && Equals(o.IPAddress, ipAddress) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IPAddress) && Equals(o.IPAddress, ipAddress) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IPAddress) && o.IPAddress.StartsWith(ipAddress) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IPAddress) && o.IPAddress.EndsWith(ipAddress) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<UserLoginHistoryViewModel> ApplyPaging(this IQueryable<UserLoginHistoryViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<UserLoginHistoryViewModel> ApplySorting(this IQueryable<UserLoginHistoryViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<UserLoginHistoryViewModel> AddSortExpression(IQueryable<UserLoginHistoryViewModel> data, int sortDirection, string memberName)
        {
            UserLoginHistoryFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case UserLoginHistoryFields.Email:
                        data = data.OrderBy(order => order.Email);
                        break;
                    case UserLoginHistoryFields.IPAddress:
                        data = data.OrderBy(order => order.IPAddress);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case UserLoginHistoryFields.Email:
                        data = data.OrderByDescending(order => order.Email);
                        break;
                    case UserLoginHistoryFields.IPAddress:
                        data = data.OrderByDescending(order => order.IPAddress);
                        break;
                }
            }
            return data;
        }

        private static UserLoginHistoryFields GetFieldEnum(string FieldValue)
        {
            return (UserLoginHistoryFields)Enum.Parse(typeof(UserLoginHistoryFields), FieldValue);
        }

    }
}
