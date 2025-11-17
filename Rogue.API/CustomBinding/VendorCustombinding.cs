using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class VendorCustombinding
    {
        public enum VendorFields
        {
            VendorId,
            VendorName,
            ItemClassName,
            LastUpdatedByName,
            PhysicalAddressState,
            PhysicalAddressCity,
            PaymentCycleName,
            PaymentTermNote,
            //ApprovedStatus,
            ApprovedStatusText,
            CreatedDate
        }

        public static IQueryable<VendorListViewModel> ApplyFiltering(this IQueryable<VendorListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<VendorListViewModel> ApplyFilter(IQueryable<VendorListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            VendorFields FilterEnum = (VendorFields)Enum.Parse(typeof(VendorFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case VendorFields.VendorId:
                    string vendorId = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorId) && o.VendorId.Contains(vendorId));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorId) && !o.VendorId.Contains(vendorId));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorId) && Equals(o.VendorId, vendorId) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorId) && Equals(o.VendorId, vendorId) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorId) && o.VendorId.StartsWith(vendorId) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorId) && o.VendorId.EndsWith(vendorId) == true);
                            break;
                    }
                    break;
                case VendorFields.VendorName:
                    string vendorName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.Contains(vendorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && !o.VendorName.Contains(vendorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && Equals(o.VendorName, vendorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && Equals(o.VendorName, vendorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.StartsWith(vendorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.EndsWith(vendorName) == true);
                            break;
                    }
                    break;
                case VendorFields.ItemClassName:
                    string itemClassName = Convert.ToString(filterDescriptor.Value);
                    var list = source.ToList();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            list = list.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.Contains(itemClassName)).ToList();
                            source = list.AsQueryable<VendorListViewModel>();
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            list = list.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && !o.ItemClassName.Contains(itemClassName)).ToList();
                            source = list.AsQueryable<VendorListViewModel>();
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            list = list.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && Equals(o.ItemClassName, itemClassName) == true).ToList();
                            source = list.AsQueryable<VendorListViewModel>();
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            list = list.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && Equals(o.ItemClassName, itemClassName) == false).ToList();
                            source = list.AsQueryable<VendorListViewModel>();
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            list = list.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.StartsWith(itemClassName) == true).ToList();
                            source = list.AsQueryable<VendorListViewModel>();
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            list = list.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.EndsWith(itemClassName) == true).ToList();
                            source = list.AsQueryable<VendorListViewModel>();
                            break;
                    }
                    break;
                case VendorFields.LastUpdatedByName:
                    string lastUpdatedByName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LastUpdatedByName) && o.LastUpdatedByName.Contains(lastUpdatedByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LastUpdatedByName) && !o.LastUpdatedByName.Contains(lastUpdatedByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LastUpdatedByName) && Equals(o.LastUpdatedByName, lastUpdatedByName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LastUpdatedByName) && Equals(o.LastUpdatedByName, lastUpdatedByName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LastUpdatedByName) && o.LastUpdatedByName.StartsWith(lastUpdatedByName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LastUpdatedByName) && o.LastUpdatedByName.EndsWith(lastUpdatedByName) == true);
                            break;
                    }
                    break;
                case VendorFields.PhysicalAddressState:
                    string physicalAddressState = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhysicalAddressState) && o.PhysicalAddressState.Contains(physicalAddressState));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhysicalAddressState) && !o.PhysicalAddressState.Contains(physicalAddressState));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhysicalAddressState) && Equals(o.PhysicalAddressState, physicalAddressState) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhysicalAddressState) && Equals(o.PhysicalAddressState, physicalAddressState) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhysicalAddressState) && o.PhysicalAddressState.StartsWith(physicalAddressState) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhysicalAddressState) && o.PhysicalAddressState.EndsWith(physicalAddressState) == true);
                            break;
                    }
                    break;
                case VendorFields.PhysicalAddressCity:
                    string physicalAddressCity = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhysicalAddressCity) && o.PhysicalAddressCity.Contains(physicalAddressCity));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhysicalAddressCity) && !o.PhysicalAddressCity.Contains(physicalAddressCity));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.PhysicalAddressCity) && Equals(o.PhysicalAddressCity, physicalAddressCity) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.PhysicalAddressCity) && Equals(o.PhysicalAddressCity, physicalAddressCity) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.PhysicalAddressCity) && o.PhysicalAddressCity.StartsWith(physicalAddressCity) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.PhysicalAddressCity) && o.PhysicalAddressCity.EndsWith(physicalAddressCity) == true));
                            break;
                    }
                    break;

                case VendorFields.PaymentCycleName:
                    string paymentCycleName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentCycleName) && o.PaymentCycleName.Contains(paymentCycleName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentCycleName) && !o.PaymentCycleName.Contains(paymentCycleName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.PaymentCycleName) && Equals(o.PaymentCycleName, paymentCycleName) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.PaymentCycleName) && Equals(o.PaymentCycleName, paymentCycleName) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.PaymentCycleName) && o.PaymentCycleName.StartsWith(paymentCycleName) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.PaymentCycleName) && o.PaymentCycleName.EndsWith(paymentCycleName) == true));
                            break;
                    }
                    break;
                case VendorFields.PaymentTermNote:
                    string paymentTermNote = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentTermNote) && o.PaymentTermNote.Contains(paymentTermNote));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentTermNote) && !o.PaymentTermNote.Contains(paymentTermNote));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentTermNote) && Equals(o.PaymentTermNote, paymentTermNote) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentTermNote) && Equals(o.PaymentTermNote, paymentTermNote) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentTermNote) && o.PaymentTermNote.StartsWith(paymentTermNote) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentTermNote) && o.PaymentTermNote.EndsWith(paymentTermNote) == true);
                            break;
                    }
                    break;
                //case VendorFields.ApprovedStatus:
                //    int approvedStatus = Convert.ToInt32(filterDescriptor.Value);
                //    int vendorStatus = -1;
                //    vendorStatus = approvedStatus;
                //    if (vendorStatus != -1)
                //        switch (filterDescriptor.OperatorType)
                //        {
                //            case (int)FilterOperatorType.IsEqualTo:
                //                source = source.Where(o => o.ApprovedStatus == approvedStatus);
                //                break;
                //        }
                //    break;
                case VendorFields.ApprovedStatusText:
                    int approvedStatus1 = Convert.ToInt32(filterDescriptor.Value);
                    int vendorStatus1 = -1;
                    vendorStatus1 = approvedStatus1;
                    if (vendorStatus1 != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == approvedStatus1);
                                break;
                        }
                    break;

                case VendorFields.CreatedDate:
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
            }
            return source;
        }

        public static IQueryable<VendorListViewModel> ApplyPaging(this IQueryable<VendorListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<VendorListViewModel> ApplySorting(this IQueryable<VendorListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<VendorListViewModel> AddSortExpression(IQueryable<VendorListViewModel> data, int sortDirection, string memberName)
        {
            VendorFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case VendorFields.VendorId:
                        data = data.OrderBy(order => order.VendorId);
                        break;
                    case VendorFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case VendorFields.ItemClassName:
                        var list = data.ToList();
                        list = list.OrderBy(order => order.ItemClassName).ToList();
                        data = list.AsQueryable<VendorListViewModel>();
                        break;
                    case VendorFields.LastUpdatedByName:
                        data = data.OrderBy(order => order.LastUpdatedByName);
                        break;
                    case VendorFields.PhysicalAddressState:
                        data = data.OrderBy(order => order.PhysicalAddressState);
                        break;
                    case VendorFields.PhysicalAddressCity:
                        data = data.OrderBy(order => order.PhysicalAddressCity);
                        break;
                    case VendorFields.PaymentCycleName:
                        data = data.OrderBy(order => order.PaymentCycleName);
                        break;
                    case VendorFields.PaymentTermNote:
                        data = data.OrderBy(order => order.PaymentTermNote);
                        break;
                    //case VendorFields.ApprovedStatus:
                    //    data = data.OrderBy(order => order.ApprovedStatus);
                    //    break;
                    case VendorFields.ApprovedStatusText:
                        data = data.OrderBy(order => order.ApprovedStatusText);
                        break;
                    case VendorFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case VendorFields.VendorId:
                        data = data.OrderByDescending(order => order.VendorId);
                        break;
                    case VendorFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case VendorFields.ItemClassName:
                        var list = data.ToList();
                        list = list.OrderByDescending(order => order.ItemClassName).ToList();
                        data = list.AsQueryable<VendorListViewModel>();
                        break;
                    case VendorFields.LastUpdatedByName:
                        data = data.OrderByDescending(order => order.LastUpdatedByName);
                        break;
                    case VendorFields.PhysicalAddressState:
                        data = data.OrderByDescending(order => order.PhysicalAddressState);
                        break;
                    case VendorFields.PhysicalAddressCity:
                        data = data.OrderByDescending(order => order.PhysicalAddressCity);
                        break;
                    case VendorFields.PaymentCycleName:
                        data = data.OrderByDescending(order => order.PaymentCycleName);
                        break;
                    case VendorFields.PaymentTermNote:
                        data = data.OrderByDescending(order => order.PaymentTermNote);
                        break;
                    //case VendorFields.ApprovedStatus:
                    //    data = data.OrderByDescending(order => order.ApprovedStatus);
                    //    break;
                    case VendorFields.ApprovedStatusText:
                        data = data.OrderBy(order => order.ApprovedStatusText);
                        break;
                    case VendorFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                }
            }
            return data;
        }

        private static VendorFields GetFieldEnum(string FieldValue)
        {
            return (VendorFields)Enum.Parse(typeof(VendorFields), FieldValue);
        }
    }
}
