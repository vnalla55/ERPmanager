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
                    string leaseLocationName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().Contains(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && !o.LeaseLocationName.ToLower().Contains(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower() == leaseLocationName);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower() == leaseLocationName);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().StartsWith(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().EndsWith(leaseLocationName));
                            break;
                    }
                    break;
                case LeaseLocationFields.CreatedByName:
                    string CreatedByName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower().Contains(CreatedByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && !o.CreatedByName.ToLower().Contains(CreatedByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower() == CreatedByName);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower() == CreatedByName);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower().StartsWith(CreatedByName));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower().EndsWith(CreatedByName));
                            break;
                    }
                    break;
                case LeaseLocationFields.CustomerName:
                    string customerName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().Contains(customerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.CustomerName.ToLower().Contains(customerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower() == customerName);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower() == customerName);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().StartsWith(customerName));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().EndsWith(customerName));
                            break;
                    }
                    break;
                case LeaseLocationFields.BranchName:
                    string branchName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.ToLower().Contains(branchName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && !o.BranchName.ToLower().Contains(branchName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.ToLower() == branchName);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.ToLower() == branchName);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.ToLower().StartsWith(branchName));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.ToLower().EndsWith(branchName));
                            break;
                    }
                    break;
                case LeaseLocationFields.AFENumber:
                    string afeNumber = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.ToLower().Contains(afeNumber));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && !o.AFENumber.ToLower().Contains(afeNumber));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.ToLower() == afeNumber);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.ToLower() == afeNumber);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.ToLower().StartsWith(afeNumber));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.ToLower().EndsWith(afeNumber));
                            break;
                    }
                    break;
                case LeaseLocationFields.Address:
                    string address = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Address) && o.Address.ToLower().Contains(address));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Address) && !o.Address.ToLower().Contains(address));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Address) && o.Address.ToLower() == address);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Address) && o.Address.ToLower() == address);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Address) && o.Address.ToLower().StartsWith(address));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Address) && o.Address.ToLower().EndsWith(address));
                            break;
                    }
                    break;
                case LeaseLocationFields.County:
                    string country = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.County) && o.County.ToLower().Contains(country));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.County) && !o.County.ToLower().Contains(country));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.County) && o.County.ToLower() == country);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.County) && o.County.ToLower() == country);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.County) && o.County.ToLower().StartsWith(country));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.County) && o.County.ToLower().EndsWith(country));
                            break;
                    }
                    break;
                case LeaseLocationFields.City:
                    string city = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.City) && o.City.ToLower().Contains(city));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.City) && !o.City.ToLower().Contains(city));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.City) && o.City.ToLower() == city);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.City) && o.City.ToLower() == city);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.City) && o.City.ToLower().StartsWith(city));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.City) && o.City.ToLower().EndsWith(city));
                            break;
                    }
                    break;
                case LeaseLocationFields.Latitude:
                    string latitude = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Latitude) && o.Latitude.ToLower().Contains(latitude));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Latitude) && !o.Latitude.ToLower().Contains(latitude));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Latitude) && o.Latitude.ToLower() == latitude);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Latitude) && o.Latitude.ToLower() == latitude);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Latitude) && o.Latitude.ToLower().StartsWith(latitude));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Latitude) && o.Latitude.ToLower().EndsWith(latitude));
                            break;
                    }
                    break;
                case LeaseLocationFields.Longitude:
                    string longitude = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Longitude) && o.Longitude.ToLower().Contains(longitude));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Longitude) && !o.Longitude.ToLower().Contains(longitude));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Longitude) && o.Longitude.ToLower() == longitude);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Longitude) && o.Longitude.ToLower() == longitude);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Longitude) && o.Longitude.ToLower().StartsWith(longitude));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Longitude) && o.Longitude.ToLower().EndsWith(longitude));
                            break;
                    }
                    break;
                case LeaseLocationFields.State:
                    string state = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.State) && o.State.ToLower().Contains(state));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.State) && !o.State.ToLower().Contains(state));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.State) && o.State.ToLower() == state);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.State) && o.State.ToLower() == state);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.State) && o.State.ToLower().StartsWith(state));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.State) && o.State.ToLower().EndsWith(state));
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
                    string note = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.ToLower().Contains(note));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && !o.Note.ToLower().Contains(note));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Note) && o.Note.ToLower() == note));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Note) && o.Note.ToLower() == note));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Note) && o.Note.ToLower().StartsWith(note)));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Note) && o.Note.ToLower().EndsWith(note)));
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
