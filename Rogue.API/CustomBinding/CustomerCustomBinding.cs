using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.VendorCustombinding;

namespace Rogue.API.CustomBinding
{
    public static class CustomerCustomBinding
    {
        public enum CustomerFields
        {
            CustomerName,
            Phone,
            Email,
            Address,
            CreatedDate,
            BranchNames,
            ParentCustomerName
        }

        public static IQueryable<CustomerViewModel> ApplyFiltering(this IQueryable<CustomerViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<CustomerViewModel> ApplyFilter(IQueryable<CustomerViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            CustomerFields FilterEnum = (CustomerFields)Enum.Parse(typeof(CustomerFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case CustomerFields.CustomerName:
                    string customerName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.CustomerName.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.StartsWith(customerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.EndsWith(customerName) == true);
                            break;
                    }
                    break;
                case CustomerFields.Phone:
                    string phone = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Phone) && o.Phone.Contains(phone));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Phone) && !o.Phone.Contains(phone));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Phone) && Equals(o.Phone, phone) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Phone) && Equals(o.Phone, phone) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Phone) && o.Phone.StartsWith(phone) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Phone) && o.Phone.EndsWith(phone) == true);
                            break;
                    }
                    break;
                case CustomerFields.Email:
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
                case CustomerFields.Address:
                    string address = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Address) && o.Address.Contains(address));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Address) && !o.Address.Contains(address));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Address) && Equals(o.Address, address) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Address) && Equals(o.Address, address) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Address) && o.Address.StartsWith(address) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Address) && o.Address.EndsWith(address) == true);
                            break;
                    }
                    break;
                case CustomerFields.CreatedDate:
                    DateTime createdDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, createdDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, createdDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CreatedDate.Date > createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date >= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CreatedDate.Date < createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date <= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.CreatedDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.CreatedDate != null);
                            break;
                    }
                    break;

                case CustomerFields.BranchNames:
                    string branchname = Convert.ToString(filterDescriptor.Value);
                    var list = source.ToList();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            list = list.Where(o => !string.IsNullOrEmpty(o.BranchNames) && o.BranchNames.Contains(branchname)).ToList();
                            source = list.AsQueryable<CustomerViewModel>();
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            list = list.Where(o => !string.IsNullOrEmpty(o.BranchNames) && !o.BranchNames.Contains(branchname)).ToList();
                            source = list.AsQueryable<CustomerViewModel>();
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            list = list.Where(o => !string.IsNullOrEmpty(o.BranchNames) && Equals(o.BranchNames, branchname) == true).ToList();
                            source = list.AsQueryable<CustomerViewModel>();
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            list = list.Where(o => !string.IsNullOrEmpty(o.BranchNames) && Equals(o.BranchNames, branchname) == false).ToList();
                            source = list.AsQueryable<CustomerViewModel>();
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            list = list.Where(o => !string.IsNullOrEmpty(o.BranchNames) && o.BranchNames.StartsWith(branchname) == true).ToList();
                            source = list.AsQueryable<CustomerViewModel>();
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            list = list.Where(o => !string.IsNullOrEmpty(o.BranchNames) && o.BranchNames.EndsWith(branchname) == true).ToList();
                            source = list.AsQueryable<CustomerViewModel>();
                            break;
                    }
                    break;

                case CustomerFields.ParentCustomerName:
                    string parentcustName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ParentCustomerName) && o.ParentCustomerName.Contains(parentcustName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ParentCustomerName) && !o.ParentCustomerName.Contains(parentcustName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ParentCustomerName) && Equals(o.ParentCustomerName, parentcustName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ParentCustomerName) && Equals(o.ParentCustomerName, parentcustName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ParentCustomerName) && o.ParentCustomerName.StartsWith(parentcustName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ParentCustomerName) && o.ParentCustomerName.EndsWith(parentcustName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<CustomerViewModel> ApplyPaging(this IQueryable<CustomerViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<CustomerViewModel> ApplySorting(this IQueryable<CustomerViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<CustomerViewModel> AddSortExpression(IQueryable<CustomerViewModel> data, int sortDirection, string memberName)
        {
            CustomerFields ExpressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (ExpressionFields)
                {
                    case CustomerFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case CustomerFields.Phone:
                        data = data.OrderBy(order => order.Phone);
                        break;
                    case CustomerFields.Email:
                        data = data.OrderBy(order => order.Email);
                        break;
                    case CustomerFields.Address:
                        data = data.OrderBy(order => order.Email);
                        break;
                    case CustomerFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                    case CustomerFields.BranchNames:
                        var list = data.ToList();
                        list = list.OrderBy(order => order.BranchNames).ToList();
                        data = list.AsQueryable<CustomerViewModel>();
                        break;
                    case CustomerFields.ParentCustomerName:
                        data = data.OrderBy(order => order.ParentCustomerName);
                        break;
                }
            }
            else
            {
                switch (ExpressionFields)
                {
                    case CustomerFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case CustomerFields.Phone:
                        data = data.OrderByDescending(order => order.Phone);
                        break;
                    case CustomerFields.Email:
                        data = data.OrderByDescending(order => order.Email);
                        break;
                    case CustomerFields.Address:
                        data = data.OrderByDescending(order => order.Address);
                        break;
                    case CustomerFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                    case CustomerFields.BranchNames:
                        var list = data.ToList();
                        list = list.OrderByDescending(order => order.BranchNames).ToList();
                        data = list.AsQueryable<CustomerViewModel>();
                        break;
                    case CustomerFields.ParentCustomerName:
                        data = data.OrderByDescending(order => order.ParentCustomerName);
                        break;
                }
            }
            return data;
        }

        private static CustomerFields GetFieldEnum(string FieldValue)
        {
            return (CustomerFields)Enum.Parse(typeof(CustomerFields), FieldValue);
        }
    }
}
