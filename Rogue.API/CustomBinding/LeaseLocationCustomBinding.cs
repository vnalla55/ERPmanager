using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class LeaseLocationCustomBinding
    {
        public enum LeaseLocationFields
        {
            LeaseLocationName,
            CustomerName,
            AFENumber,
            Address,
            City,
            State,
            County,
            ApprovedStatus,
            Note,
            UpdatedDate,
            CreatedByName,
            BranchName,
            Latitude,
            Longitude
        }

        public static IQueryable<LeaseLocationViewModel> ApplyFiltering(this IQueryable<LeaseLocationViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<LeaseLocationViewModel> ApplyFilter(IQueryable<LeaseLocationViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            LeaseLocationFields FilterEnum = (LeaseLocationFields)Enum.Parse(typeof(LeaseLocationFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case LeaseLocationFields.LeaseLocationName:
                    string leaseLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.Contains(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && !o.LeaseLocationName.Contains(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName, leaseLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName, leaseLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.StartsWith(leaseLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.EndsWith(leaseLocationName) == true);
                            break;
                    }
                    break;
                case LeaseLocationFields.CreatedByName:
                    string CreatedByName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.Contains(CreatedByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && !o.CreatedByName.Contains(CreatedByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && Equals(o.CreatedByName, CreatedByName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && Equals(o.CreatedByName, CreatedByName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.StartsWith(CreatedByName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.EndsWith(CreatedByName) == true);
                            break;
                    }
                    break;
                case LeaseLocationFields.CustomerName:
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
                case LeaseLocationFields.BranchName:
                    string branchName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.Contains(branchName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && !o.BranchName.Contains(branchName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && Equals(o.BranchName, branchName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && Equals(o.BranchName, branchName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.StartsWith(branchName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.EndsWith(branchName) == true);
                            break;
                    }
                    break;
                case LeaseLocationFields.AFENumber:
                    string afeNumber = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.Contains(afeNumber));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && !o.AFENumber.Contains(afeNumber));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && Equals(o.AFENumber, afeNumber) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && Equals(o.AFENumber, afeNumber) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.StartsWith(afeNumber) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.EndsWith(afeNumber) == true);
                            break;
                    }
                    break;
                case LeaseLocationFields.Address:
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
                case LeaseLocationFields.County:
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
                case LeaseLocationFields.City:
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
                case LeaseLocationFields.Latitude:
                    string latitude = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Latitude) && o.Latitude.Contains(latitude));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Latitude) && !o.Latitude.Contains(latitude));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Latitude) && Equals(o.Latitude, latitude) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Latitude) && Equals(o.Latitude, latitude) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Latitude) && o.Latitude.StartsWith(latitude) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Latitude) && o.Latitude.EndsWith(latitude) == true);
                            break;
                    }
                    break;
                case LeaseLocationFields.Longitude:
                    string longitude = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Longitude) && o.Longitude.Contains(longitude));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Longitude) && !o.Longitude.Contains(longitude));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Longitude) && Equals(o.Longitude, longitude) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Longitude) && Equals(o.Longitude, longitude) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Longitude) && o.Longitude.StartsWith(longitude) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Longitude) && o.Longitude.EndsWith(longitude) == true);
                            break;
                    }
                    break;
                case LeaseLocationFields.State:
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
                case LeaseLocationFields.ApprovedStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int leaselocationStatus = -1;
                    leaselocationStatus = status;
                    if (leaselocationStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == status);
                                break;
                        }
                    break;
                case LeaseLocationFields.Note:
                    string note = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.Contains(note));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && !o.Note.Contains(note));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Note) && Equals(o.Note, note) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Note) && Equals(o.Note, note) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Note) && o.Note.StartsWith(note) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Note) && o.Note.EndsWith(note) == true));
                            break;
                    }
                    break;
                case LeaseLocationFields.UpdatedDate:
                    DateTime updatedDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.UpdatedDate.HasValue && Equals(o.UpdatedDate.Value.Date, updatedDate.Date) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.UpdatedDate.HasValue && Equals(o.UpdatedDate.Value.Date, updatedDate.Date) == false));
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => (o.UpdatedDate.HasValue && o.UpdatedDate.Value.Date > updatedDate.Date));
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => (o.UpdatedDate.HasValue && o.UpdatedDate.Value.Date >= updatedDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => (o.UpdatedDate.HasValue && o.UpdatedDate.Value.Date < updatedDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => (o.UpdatedDate.HasValue && o.UpdatedDate.Value.Date <= updatedDate.Date));
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.UpdatedDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.UpdatedDate.HasValue);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<LeaseLocationViewModel> ApplyPaging(this IQueryable<LeaseLocationViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<LeaseLocationViewModel> ApplySorting(this IQueryable<LeaseLocationViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<LeaseLocationViewModel> AddSortExpression(IQueryable<LeaseLocationViewModel> data, int sortDirection, string memberName)
        {
            LeaseLocationFields ExpressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (ExpressionFields)
                {
                    case LeaseLocationFields.LeaseLocationName:
                        data = data.OrderBy(order => order.LeaseLocationName);
                        break;
                    case LeaseLocationFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case LeaseLocationFields.AFENumber:
                        data = data.OrderBy(order => order.AFENumber);
                        break;
                    case LeaseLocationFields.County:
                        data = data.OrderBy(order => order.County);
                        break;
                    case LeaseLocationFields.State:
                        data = data.OrderBy(order => order.State);
                        break;
                    case LeaseLocationFields.City:
                        data = data.OrderBy(order => order.City);
                        break;
                    case LeaseLocationFields.Latitude:
                        data = data.OrderBy(order => order.Latitude);
                        break;
                    case LeaseLocationFields.Longitude:
                        data = data.OrderBy(order => order.Longitude);
                        break;
                    case LeaseLocationFields.Address:
                        data = data.OrderBy(order => order.Address);
                        break;
                    case LeaseLocationFields.Note:
                        data = data.OrderBy(order => order.Note);
                        break;
                    case LeaseLocationFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case LeaseLocationFields.UpdatedDate:
                        data = data.OrderBy(order => order.UpdatedDate);
                        break;
                    case LeaseLocationFields.CreatedByName:
                        data = data.OrderBy(order => order.CreatedByName);
                        break;
                }
            }
            else
            {
                switch (ExpressionFields)
                {
                    case LeaseLocationFields.LeaseLocationName:
                        data = data.OrderByDescending(order => order.LeaseLocationName);
                        break;
                    case LeaseLocationFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case LeaseLocationFields.AFENumber:
                        data = data.OrderByDescending(order => order.AFENumber);
                        break;
                    case LeaseLocationFields.County:
                        data = data.OrderByDescending(order => order.County);
                        break;
                    case LeaseLocationFields.State:
                        data = data.OrderByDescending(order => order.State);
                        break;
                    case LeaseLocationFields.City:
                        data = data.OrderByDescending(order => order.City);
                        break;
                    case LeaseLocationFields.Latitude:
                        data = data.OrderByDescending(order => order.Latitude);
                        break;
                    case LeaseLocationFields.Longitude:
                        data = data.OrderByDescending(order => order.Longitude);
                        break;
                    case LeaseLocationFields.Address:
                        data = data.OrderByDescending(order => order.Address);
                        break;
                    case LeaseLocationFields.Note:
                        data = data.OrderByDescending(order => order.Note);
                        break;
                    case LeaseLocationFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.Status);
                        break;
                    case LeaseLocationFields.UpdatedDate:
                        data = data.OrderByDescending(order => order.UpdatedDate);
                        break;
                    case LeaseLocationFields.CreatedByName:
                        data = data.OrderByDescending(order => order.CreatedByName);
                        break;
                }
            }
            return data;
        }

        private static LeaseLocationFields GetFieldEnum(string FieldValue)
        {
            return (LeaseLocationFields)Enum.Parse(typeof(LeaseLocationFields), FieldValue);
        }
    }
}
