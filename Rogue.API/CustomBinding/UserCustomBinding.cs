using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class UserCustomBinding
    {
        public enum UserFields
        {
            UserName,
            FullName,
            RoleIds,
            PhoneNumber,
            EmailId,
            LastLoginTime,
            StatusText,
            ApprovedStatus,

        }

        public static IQueryable<UserModel> ApplyFiltering(this IQueryable<UserModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<UserModel> ApplyFilter(IQueryable<UserModel> source, FilterDescriptorModel filterDescriptor)
        {
            UserFields FilterEnum = (UserFields)Enum.Parse(typeof(UserFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case UserFields.UserName:
                    string userName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UserName) && o.UserName.Contains(userName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UserName) && !o.UserName.Contains(userName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UserName) && Equals(o.UserName, userName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UserName) && Equals(o.UserName, userName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UserName) && o.UserName.StartsWith(userName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UserName) && o.UserName.EndsWith(userName) == true);
                            break;
                    }
                    break;
                case UserFields.StatusText:
                    string status = Convert.ToString(filterDescriptor.Value);
                    int userStatus = -1;
                    if (status == "0")
                        userStatus = 0;
                    else if (status == "1")
                        userStatus = 1;
                    else if (status == "2")
                        userStatus = 2;
                    else if (status == "3")
                        userStatus = 3;
                    if (userStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.Status == userStatus);
                                break;
                        }
                    break;
                case UserFields.FullName:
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
                case UserFields.RoleIds:
                    string roleIds = Convert.ToString(filterDescriptor.Value);
                    var usermodellist = source.ToList();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            usermodellist = usermodellist.Where(o => !string.IsNullOrEmpty(o.RoleIds) && o.RoleIds.Contains(roleIds)).ToList();
                            source = usermodellist.AsQueryable<UserModel>();
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            usermodellist = usermodellist.Where(o => !string.IsNullOrEmpty(o.RoleIds) && o.RoleIds.Contains(roleIds)).ToList();
                            source = usermodellist.AsQueryable<UserModel>();
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            usermodellist = usermodellist.Where(o => !string.IsNullOrEmpty(o.RoleIds) && Equals(o.RoleIds, roleIds) == true).ToList();
                            source = usermodellist.AsQueryable<UserModel>();
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            usermodellist = usermodellist.Where(o => !string.IsNullOrEmpty(o.RoleIds) && Equals(o.RoleIds, roleIds) == false).ToList();
                            source = usermodellist.AsQueryable<UserModel>();
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            usermodellist = usermodellist.Where(o => !string.IsNullOrEmpty(o.RoleIds) && o.RoleIds.StartsWith(roleIds) == true).ToList();
                            source = usermodellist.AsQueryable<UserModel>();
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            usermodellist = usermodellist.Where(o => !string.IsNullOrEmpty(o.RoleIds) && o.RoleIds.EndsWith(roleIds) == true).ToList();
                            source = usermodellist.AsQueryable<UserModel>();
                            break;
                    }
                    break;
                case UserFields.PhoneNumber:
                    string phone = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.Contains(phone));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && !o.PhoneNumber.Contains(phone));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && Equals(o.PhoneNumber, phone) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && Equals(o.PhoneNumber, phone) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.StartsWith(phone) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.EndsWith(phone) == true);
                            break;
                    }
                    break;
                case UserFields.EmailId:
                    string email = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmailId) && o.EmailId.Contains(email));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmailId) && !o.EmailId.Contains(email));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmailId) && Equals(o.EmailId, email) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmailId) && Equals(o.EmailId, email) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmailId) && o.EmailId.StartsWith(email) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmailId) && o.EmailId.EndsWith(email) == true);
                            break;
                    }
                    break;
                case UserFields.ApprovedStatus:
                    int approvedstatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int itemCodeStatus = -1;
                    itemCodeStatus = approvedstatus;
                    if (itemCodeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == approvedstatus);
                                break;
                        }
                    break;
            }
            return source;
        }

        public static IQueryable<UserModel> ApplyPaging(this IQueryable<UserModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<UserModel> ApplySorting(this IQueryable<UserModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<UserModel> AddSortExpression(IQueryable<UserModel> data, int sortDirection, string memberName)
        {
            UserFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case UserFields.UserName:
                        data = data.OrderBy(order => order.UserName);
                        break;
                    case UserFields.FullName:
                        data = data.OrderBy(order => order.FullName);
                        break;
                    case UserFields.RoleIds:
                        var usermodellist = data.ToList();
                        usermodellist = usermodellist.OrderBy(order => order.RoleIds).ToList();
                        data = usermodellist.AsQueryable<UserModel>();
                        break;
                    case UserFields.PhoneNumber:
                        data = data.OrderBy(order => order.PhoneNumber);
                        break;
                    case UserFields.EmailId:
                        data = data.OrderBy(order => order.EmailId);
                        break;
                    case UserFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case UserFields.UserName:
                        data = data.OrderByDescending(order => order.UserName);
                        break;
                    case UserFields.FullName:
                        data = data.OrderByDescending(order => order.FullName);
                        break;
                    case UserFields.RoleIds:
                        var usermodellist = data.ToList();
                        usermodellist = usermodellist.OrderByDescending(order => order.RoleIds).ToList();
                        data = usermodellist.AsQueryable<UserModel>();
                        break;
                    case UserFields.PhoneNumber:
                        data = data.OrderByDescending(order => order.PhoneNumber);
                        break;
                    case UserFields.EmailId:
                        data = data.OrderByDescending(order => order.EmailId);
                        break;
                    case UserFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                }
            }
            return data;
        }

        private static UserFields GetFieldEnum(string FieldValue)
        {
            return (UserFields)Enum.Parse(typeof(UserFields), FieldValue);
        }
    }
}
