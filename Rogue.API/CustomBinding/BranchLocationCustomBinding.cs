using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.ItemClassCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class BranchLocationCustomBinding
    {
        public enum BranchLocationFields
        {
            BranchProfileName,
            Address,
            City,
            State,
            ZipCode,
            NoOfUsers,
            CreatedDate,
            CustomerName,
            BillingTypeName,
            JobTypeName,
            ItemClassName
        }

        public static IQueryable<BranchLocationViewModel> ApplyFiltering(this IQueryable<BranchLocationViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<BranchLocationViewModel> ApplyFilter(IQueryable<BranchLocationViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            BranchLocationFields FilterEnum = (BranchLocationFields)Enum.Parse(typeof(BranchLocationFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case BranchLocationFields.BranchProfileName:
                    string BranchLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchProfileName) && o.BranchProfileName.Contains(BranchLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchProfileName) && !o.BranchProfileName.Contains(BranchLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchProfileName) && Equals(o.BranchProfileName, BranchLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchProfileName) && Equals(o.BranchProfileName, BranchLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchProfileName) && o.BranchProfileName.StartsWith(BranchLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchProfileName) && o.BranchProfileName.EndsWith(BranchLocationName) == true);
                            break;
                    }
                    break;

                case BranchLocationFields.Address:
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
                case BranchLocationFields.City:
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
                case BranchLocationFields.State:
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
                            source = source.Where(o => (!string.IsNullOrEmpty(o.State) && Equals(o.State, state) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.State) && Equals(o.State, state) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.State) && o.State.StartsWith(state) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.State) && o.State.EndsWith(state) == true));
                            break;
                    }
                    break;
                case BranchLocationFields.ZipCode:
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
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ZipCode) && Equals(o.ZipCode, zipCode) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ZipCode) && Equals(o.ZipCode, zipCode) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ZipCode) && o.ZipCode.StartsWith(zipCode) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ZipCode) && o.ZipCode.EndsWith(zipCode) == true));
                            break;
                    }
                    break;
                case BranchLocationFields.NoOfUsers:
                    long noOfUsers = long.Parse(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.NoOfUsers == noOfUsers);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.NoOfUsers > noOfUsers);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.NoOfUsers >= noOfUsers);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.NoOfUsers < noOfUsers);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.NoOfUsers <= noOfUsers);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.NoOfUsers != noOfUsers);
                            break;
                    }
                    break;
                case BranchLocationFields.CreatedDate:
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
                case BranchLocationFields.CustomerName:
                    string custName = Convert.ToString(filterDescriptor.Value);
                    source = source.ToList().AsQueryable();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.Contains(custName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.CustomerName.Contains(custName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, custName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, custName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.StartsWith(custName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.EndsWith(custName) == true);
                            break;
                    }
                    break;
                case BranchLocationFields.BillingTypeName:
                    string btName = Convert.ToString(filterDescriptor.Value);
                    source = source.ToList().AsQueryable();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && o.BillingTypeName.Contains(btName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && !o.BillingTypeName.Contains(btName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && Equals(o.BillingTypeName, btName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && Equals(o.BillingTypeName, btName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && o.BillingTypeName.StartsWith(btName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && o.BillingTypeName.EndsWith(btName) == true);
                            break;
                    }
                    break;
                case BranchLocationFields.JobTypeName:
                    string jtName = Convert.ToString(filterDescriptor.Value);
                    source = source.ToList().AsQueryable();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTypeName) && o.JobTypeName.Contains(jtName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTypeName) && !o.JobTypeName.Contains(jtName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTypeName) && Equals(o.JobTypeName, jtName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTypeName) && Equals(o.JobTypeName, jtName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTypeName) && o.JobTypeName.StartsWith(jtName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTypeName) && o.JobTypeName.EndsWith(jtName) == true);
                            break;
                    }
                    break;
                case BranchLocationFields.ItemClassName:
                    string itcName = Convert.ToString(filterDescriptor.Value);
                    source = source.ToList().AsQueryable();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.Contains(itcName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && !o.ItemClassName.Contains(itcName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && Equals(o.ItemClassName, itcName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && Equals(o.ItemClassName, itcName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.StartsWith(itcName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.EndsWith(itcName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<BranchLocationViewModel> ApplyPaging(this IQueryable<BranchLocationViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<BranchLocationViewModel> ApplySorting(this IQueryable<BranchLocationViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<BranchLocationViewModel> AddSortExpression(IQueryable<BranchLocationViewModel> data, int sortDirection, string memberName)
        {
            BranchLocationFields ExpressionFields = GetUserFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (ExpressionFields)
                {
                    case BranchLocationFields.BranchProfileName:
                        data = data.OrderBy(order => order.BranchProfileName);
                        break;
                    case BranchLocationFields.Address:
                        data = data.OrderBy(order => order.Address);
                        break;
                    case BranchLocationFields.City:
                        data = data.OrderBy(order => order.City);
                        break;
                    case BranchLocationFields.State:
                        data = data.OrderBy(order => order.State);
                        break;
                    case BranchLocationFields.ZipCode:
                        data = data.OrderBy(order => order.State);
                        break;
                    case BranchLocationFields.NoOfUsers:
                        data = data.OrderBy(order => order.NoOfUsers);
                        break;
                    case BranchLocationFields.CustomerName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case BranchLocationFields.BillingTypeName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderBy(order => order.BillingTypeName);
                        break;
                    case BranchLocationFields.JobTypeName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderBy(order => order.JobTypeName);
                        break;
                    case BranchLocationFields.ItemClassName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderBy(order => order.ItemClassName);
                        break;
                }
            }
            else
            {
                switch (ExpressionFields)
                {
                    case BranchLocationFields.BranchProfileName:
                        data = data.OrderByDescending(order => order.BranchProfileName);
                        break;
                    case BranchLocationFields.Address:
                        data = data.OrderByDescending(order => order.Address);
                        break;
                    case BranchLocationFields.City:
                        data = data.OrderByDescending(order => order.City);
                        break;
                    case BranchLocationFields.State:
                        data = data.OrderByDescending(order => order.State);
                        break;
                    case BranchLocationFields.ZipCode:
                        data = data.OrderByDescending(order => order.ZipCode);
                        break;
                    case BranchLocationFields.NoOfUsers:
                        data = data.OrderByDescending(order => order.NoOfUsers);
                        break;
                    case BranchLocationFields.CustomerName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case BranchLocationFields.BillingTypeName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderByDescending(order => order.BillingTypeName);
                        break;
                    case BranchLocationFields.JobTypeName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderByDescending(order => order.JobTypeName);
                        break;
                    case BranchLocationFields.ItemClassName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderByDescending(order => order.ItemClassName);
                        break;
                }
            }
            return data;
        }

        private static BranchLocationFields GetUserFieldEnum(string FieldValue)
        {
            return (BranchLocationFields)Enum.Parse(typeof(BranchLocationFields), FieldValue);
        }
    }
}
