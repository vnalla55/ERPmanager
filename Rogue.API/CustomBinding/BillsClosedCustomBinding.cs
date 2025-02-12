using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class BillsClosedCustomBinding
    {
        public enum BillsClosedFields
        {
            PONo,
            InvoiceNo,
            InvoiceDate,
            DueDate,
            InvoiceAmount,
            VendorName,
            InvoiceApprovedStatus,
        }

        public static IQueryable<BillsClosedViewModel> ApplyFiltering(this IQueryable<BillsClosedViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<BillsClosedViewModel> ApplyFilter(IQueryable<BillsClosedViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            BillsClosedFields FilterEnum = (BillsClosedFields)Enum.Parse(typeof(BillsClosedFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case BillsClosedFields.PONo:
                    string afenumber = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PONo) && o.PONo.Contains(afenumber));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PONo) && !o.PONo.Contains(afenumber));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PONo) && Equals(o.PONo, afenumber) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PONo) && Equals(o.PONo, afenumber) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PONo) && o.PONo.StartsWith(afenumber) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PONo) && o.PONo.EndsWith(afenumber) == true);
                            break;
                    }
                    break;
                case BillsClosedFields.InvoiceNo:
                    string InvoiceNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.Contains(InvoiceNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && !o.InvoiceNo.Contains(InvoiceNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo, InvoiceNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo, InvoiceNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.StartsWith(InvoiceNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.EndsWith(InvoiceNo) == true);
                            break;
                    }
                    break;
                case BillsClosedFields.VendorName:
                    string VendorName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.Contains(VendorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && !o.VendorName.Contains(VendorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && Equals(o.VendorName, VendorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && Equals(o.VendorName, VendorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.StartsWith(VendorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.EndsWith(VendorName) == true);
                            break;
                    }
                    break;
                case BillsClosedFields.InvoiceDate:
                    DateTime InvoiceDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.InvoiceDate.HasValue && Equals(o.InvoiceDate.Value.Date, InvoiceDate.Date) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.InvoiceDate.HasValue && Equals(o.InvoiceDate.Value.Date, InvoiceDate.Date) == false));
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => (o.InvoiceDate.HasValue && o.InvoiceDate.Value.Date > InvoiceDate.Date));
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => (o.InvoiceDate.HasValue && o.InvoiceDate.Value.Date >= InvoiceDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => (o.InvoiceDate.HasValue && o.InvoiceDate.Value.Date < InvoiceDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => (o.InvoiceDate.HasValue && o.InvoiceDate.Value.Date <= InvoiceDate.Date));
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.InvoiceDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.InvoiceDate.HasValue);
                            break;
                    }
                    break;

                case BillsClosedFields.DueDate:
                    DateTime DueDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && Equals(o.DueDate.Value.Date, DueDate.Date) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && Equals(o.DueDate.Value.Date, DueDate.Date) == false));
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => (o.DueDate.HasValue && o.DueDate.Value.Date > DueDate.Date));
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && o.DueDate.Value.Date >= DueDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => (o.DueDate.HasValue && o.DueDate.Value.Date < DueDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && o.DueDate.Value.Date <= DueDate.Date));
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.DueDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.DueDate.HasValue);
                            break;
                    }
                    break;
                case BillsClosedFields.InvoiceApprovedStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int afeStatus = -1;
                    afeStatus = status;
                    if (afeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.InvoiceApprovedStatus == status);
                                break;
                        }
                    break;
                case BillsClosedFields.InvoiceAmount:
                    decimal InvoiceAmount = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.InvoiceAmount == InvoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceAmount > InvoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceAmount >= InvoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceAmount < InvoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceAmount <= InvoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.InvoiceAmount != InvoiceAmount);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<BillsClosedViewModel> ApplyPaging(this IQueryable<BillsClosedViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<BillsClosedViewModel> ApplySorting(this IQueryable<BillsClosedViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<BillsClosedViewModel> AddSortExpression(IQueryable<BillsClosedViewModel> data, int sortDirection, string memberName)
        {
            BillsClosedFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case BillsClosedFields.PONo:
                        data = data.OrderBy(order => order.PONo);
                        break;
                    case BillsClosedFields.InvoiceNo:
                        data = data.OrderBy(order => order.InvoiceNo);
                        break;
                    case BillsClosedFields.InvoiceDate:
                        data = data.OrderBy(order => order.InvoiceDate);
                        break;
                    case BillsClosedFields.DueDate:
                        data = data.OrderBy(order => order.DueDate);
                        break;
                    case BillsClosedFields.InvoiceAmount:
                        data = data.OrderBy(order => order.InvoiceAmount);
                        break;
                    case BillsClosedFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case BillsClosedFields.InvoiceApprovedStatus:
                        data = data.OrderBy(order => order.InvoiceApprovedStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case BillsClosedFields.PONo:
                        data = data.OrderByDescending(order => order.PONo);
                        break;
                    case BillsClosedFields.InvoiceNo:
                        data = data.OrderByDescending(order => order.InvoiceNo);
                        break;
                    case BillsClosedFields.InvoiceDate:
                        data = data.OrderByDescending(order => order.InvoiceDate);
                        break;
                    case BillsClosedFields.DueDate:
                        data = data.OrderByDescending(order => order.DueDate);
                        break;
                    case BillsClosedFields.InvoiceAmount:
                        data = data.OrderByDescending(order => order.InvoiceAmount);
                        break;
                    case BillsClosedFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case BillsClosedFields.InvoiceApprovedStatus:
                        data = data.OrderByDescending(order => order.InvoiceApprovedStatus);
                        break;
                }
            }
            return data;
        }

        private static BillsClosedFields GetFieldEnum(string FieldValue)
        {
            return (BillsClosedFields)Enum.Parse(typeof(BillsClosedFields), FieldValue);
        }
    }
}
