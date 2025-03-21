using Intuit.Ipp.Data;
using Microsoft.EntityFrameworkCore;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.JobClassTypeCustomBinding;
using static Rogue.API.CustomBinding.JobTicketCustomBinding;
using static Rogue.API.CustomBinding.POOpenListViewModelCustomBinding;
using static Rogue.API.CustomBinding.VendorCustombinding;

namespace Rogue.API.CustomBinding
{
    public static class JobTicketInvoiceListCustomBinding
    {
        public enum InvoiceTrackerListFields
        {
            InvoiceNo,
            InvoiceDate,
            JobTicketNo,
            CreatedDate,
            CustomerName,
            Total,
            DueDate,
            ApprovedStatusText,
            PaymentStatusText,
            EnteredInOT,
            EnteredInOI,
            EmailedToCustomer,
            ApprovedInOI,
            ApprovedInOT,
            EmailedToAP,
            IsCustomerSignedYesNo
        }

        public static IQueryable<JobTicketInvoiceListViewModel> ApplyFiltering(this IQueryable<JobTicketInvoiceListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<JobTicketInvoiceListViewModel> ApplyFilter(IQueryable<JobTicketInvoiceListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            InvoiceTrackerListFields FilterEnum = (InvoiceTrackerListFields)Enum.Parse(typeof(InvoiceTrackerListFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case InvoiceTrackerListFields.IsCustomerSignedYesNo:
                    var isCustomerSignedYesNo = Convert.ToString(filterDescriptor.Value) == "Yes" ? true : false;
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => isCustomerSignedYesNo == o.IsCustomerSigned);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.InvoiceNo:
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
                case InvoiceTrackerListFields.InvoiceDate:
                    DateTime InvoiceDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.InvoiceDate.Date, InvoiceDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.InvoiceDate.Date, InvoiceDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceDate.Date > InvoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceDate.Date >= InvoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceDate.Date < InvoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceDate.Date <= InvoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.InvoiceDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.InvoiceDate != null);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.EnteredInOT:
                    DateTime enteredInOT = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.EnteredInOT.Value.Date, enteredInOT.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.EnteredInOT.Value.Date, enteredInOT.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.EnteredInOT.Value.Date > enteredInOT.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.EnteredInOT.Value.Date >= enteredInOT.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.EnteredInOT.Value.Date < enteredInOT.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.EnteredInOT.Value.Date <= enteredInOT.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.EnteredInOT.Value == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.EnteredInOT.Value != null);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.EnteredInOI:
                    DateTime enteredInOI = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.EnteredInOI.Value.Date, enteredInOI.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.EnteredInOI.Value.Date, enteredInOI.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.EnteredInOI.Value.Date > enteredInOI.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.EnteredInOI.Value.Date >= enteredInOI.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.EnteredInOI.Value.Date < enteredInOI.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.EnteredInOI.Value.Date <= enteredInOI.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.EnteredInOI.Value == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.EnteredInOI.Value != null);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.EmailedToCustomer:
                    DateTime emailedToCustomer = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.EmailedToCustomer.Value.Date, emailedToCustomer.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.EmailedToCustomer.Value.Date, emailedToCustomer.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.EmailedToCustomer.Value.Date > emailedToCustomer.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.EmailedToCustomer.Value.Date >= emailedToCustomer.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.EmailedToCustomer.Value.Date < emailedToCustomer.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.EmailedToCustomer.Value.Date <= emailedToCustomer.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.EmailedToCustomer.Value == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.EmailedToCustomer.Value != null);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.ApprovedInOI:
                    DateTime approvedInOI = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.ApprovedInOI.Value.Date, approvedInOI.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.ApprovedInOI.Value.Date, approvedInOI.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ApprovedInOI.Value.Date > approvedInOI.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ApprovedInOI.Value.Date >= approvedInOI.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ApprovedInOI.Value.Date < approvedInOI.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ApprovedInOI.Value.Date <= approvedInOI.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ApprovedInOI.Value == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ApprovedInOI.Value != null);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.ApprovedInOT:
                    DateTime approvedInOT = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.ApprovedInOT.Value.Date, approvedInOT.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.ApprovedInOT.Value.Date, approvedInOT.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ApprovedInOT.Value.Date > approvedInOT.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ApprovedInOT.Value.Date >= approvedInOT.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ApprovedInOT.Value.Date < approvedInOT.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ApprovedInOT.Value.Date <= approvedInOT.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ApprovedInOT.Value == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ApprovedInOT.Value != null);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.EmailedToAP:
                    DateTime emailedToAP = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.EmailedToAP.Value.Date, emailedToAP.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.EmailedToAP.Value.Date, emailedToAP.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.EmailedToAP.Value.Date > emailedToAP.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.EmailedToAP.Value.Date >= emailedToAP.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.EmailedToAP.Value.Date < emailedToAP.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.EmailedToAP.Value.Date <= emailedToAP.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.EmailedToAP.Value == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.EmailedToAP.Value != null);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.JobTicketNo:
                    string JobTicketNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && o.JobTicketNo.Contains(JobTicketNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && !o.JobTicketNo.Contains(JobTicketNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && Equals(o.JobTicketNo, JobTicketNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && Equals(o.JobTicketNo, JobTicketNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && o.JobTicketNo.StartsWith(JobTicketNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && o.JobTicketNo.EndsWith(JobTicketNo) == true);
                            break;
                    }
                    break;

                case InvoiceTrackerListFields.CreatedDate:
                    DateTime CreatedDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, CreatedDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, CreatedDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CreatedDate.Date > CreatedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date >= CreatedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CreatedDate.Date < CreatedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date <= CreatedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.CreatedDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.CreatedDate != null);
                            break;
                    }
                    break;

                case InvoiceTrackerListFields.CustomerName:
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
                case InvoiceTrackerListFields.Total:
                    decimal Total = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.Total == Total);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Total > Total);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Total >= Total);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Total < Total);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Total <= Total);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.Total != Total);
                            break;
                    }
                    break;

                case InvoiceTrackerListFields.DueDate:
                    DateTime DueDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && Equals(o.DueDate.Value.Date, DueDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && Equals(o.DueDate.Value.Date, DueDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date > DueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date >= DueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date < DueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date <= DueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.DueDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.DueDate != null);
                            break;
                    }
                    break;
                //case InvoiceTrackerListFields.ApprovedStatus:
                //    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                //    int jobTicketStatus = -1;
                //    jobTicketStatus = status;
                //    if (jobTicketStatus != -1)
                //        switch (filterDescriptor.OperatorType)
                //        {
                //            case (int)FilterOperatorType.IsEqualTo:
                //                source = source.Where(o => o.ApprovedStatus == status);
                //                break;
                //        }
                //    break;

                case InvoiceTrackerListFields.ApprovedStatusText:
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

                //case InvoiceTrackerListFields.PaymentStatus:
                //    int paymentStatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                //    int invPaymentStatus = -1;
                //    invPaymentStatus = paymentStatus;
                //    if (invPaymentStatus != -1)
                //        switch (filterDescriptor.OperatorType)
                //        {
                //            case (int)FilterOperatorType.IsEqualTo:
                //                source = source.Where(o => o.PaymentStatus == paymentStatus);
                //                break;
                //        }
                //    break;

                case InvoiceTrackerListFields.PaymentStatusText:
                    int paymentStatus = Convert.ToInt32(filterDescriptor.Value);
                    int invPaymentStatus = -1;
                    invPaymentStatus = paymentStatus;
                    if (invPaymentStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.PaymentStatus == paymentStatus);
                                break;
                        }
                    break;
            }
            return source;
        }

        public static IQueryable<JobTicketInvoiceListViewModel> ApplyPaging(this IQueryable<JobTicketInvoiceListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<JobTicketInvoiceListViewModel> ApplySorting(this IQueryable<JobTicketInvoiceListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
        {
            if (sortDescriptors.Any())
            {
                foreach (SortDescriptorModel sortDescriptor in sortDescriptors)
                {
                    data = AddSortExpression(data, sortDescriptor.Direction, sortDescriptor.Field);
                }
            }
            else
            {
                data = data.AsEnumerable().Where(order => CommonMethods.ExtractNumericPart(order.InvoiceNo) != null)
                   .OrderByDescending(order => CommonMethods.ExtractNumericPart(order.InvoiceNo))
                   .ThenByDescending(order => order.InvoiceNo).AsQueryable();
            }
            return data;
        }

        private static IQueryable<JobTicketInvoiceListViewModel> AddSortExpression(IQueryable<JobTicketInvoiceListViewModel> data, int sortDirection, string memberName)
        {
            InvoiceTrackerListFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case InvoiceTrackerListFields.InvoiceNo:
                        data = data.Select(p => new
                        {
                            original = p,
                            ParsedValue = EF.Functions.Like(p.InvoiceNo, "%[^0-9]%") ? (int?)null : (int?)Convert.ToInt32(p.InvoiceNo)
                        })
                                .OrderBy(order => order.ParsedValue.HasValue ? 0 : 1)
                                .ThenBy(x => x.ParsedValue)
                                .ThenBy(m => m.original.InvoiceNo).Select(y => y.original);
                        break;
                    case InvoiceTrackerListFields.InvoiceDate:
                        data = data.OrderBy(order => order.InvoiceDate);
                        break;
                    case InvoiceTrackerListFields.IsCustomerSignedYesNo:
                        data = data.OrderBy(order => order.IsCustomerSigned);
                        break;
                    case InvoiceTrackerListFields.EnteredInOT:
                        data = data.OrderBy(order => order.EnteredInOT);
                        break;
                    case InvoiceTrackerListFields.EnteredInOI:
                        data = data.OrderBy(order => order.EnteredInOI);
                        break;
                    case InvoiceTrackerListFields.EmailedToCustomer:
                        data = data.OrderBy(order => order.EmailedToCustomer);
                        break;
                    case InvoiceTrackerListFields.ApprovedInOI:
                        data = data.OrderBy(order => order.ApprovedInOI);
                        break;
                    case InvoiceTrackerListFields.ApprovedInOT:
                        data = data.OrderBy(order => order.ApprovedInOT);
                        break;
                    case InvoiceTrackerListFields.EmailedToAP:
                        data = data.OrderBy(order => order.EmailedToAP);
                        break;
                    case InvoiceTrackerListFields.JobTicketNo:
                        data = data.OrderBy(order => order.JobTicketNo);
                        break;
                    case InvoiceTrackerListFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                    case InvoiceTrackerListFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case InvoiceTrackerListFields.Total:
                        data = data.OrderBy(order => order.Total);
                        break;
                    case InvoiceTrackerListFields.DueDate:
                        data = data.OrderBy(order => order.DueDate);
                        break;
                    //case InvoiceTrackerListFields.ApprovedStatus:
                    //    data = data.OrderBy(order => order.ApprovedStatus);
                    //    break;
                    case InvoiceTrackerListFields.ApprovedStatusText:
                        data = data.OrderBy(order => order.ApprovedStatusText);
                        break;
                    case InvoiceTrackerListFields.PaymentStatusText:
                        data = data.OrderBy(order => order.PaymentStatusText);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case InvoiceTrackerListFields.InvoiceNo:
                        data = data.Select(p => new
                        {
                            original = p,
                            ParsedValue = EF.Functions.Like(p.InvoiceNo, "%[^0-9]%") ? (int?)null : (int?)Convert.ToInt32(p.InvoiceNo)
                        }).OrderByDescending(order => order.ParsedValue.HasValue ? 0 : 1)
                            .ThenByDescending(x => x.ParsedValue)
                            .ThenByDescending(m => m.original.InvoiceNo)
                            .Select(y => y.original);
                        break;
                    case InvoiceTrackerListFields.InvoiceDate:
                        data = data.OrderByDescending(order => order.InvoiceDate);
                        break;
                    case InvoiceTrackerListFields.IsCustomerSignedYesNo:
                        data = data.OrderByDescending(order => order.IsCustomerSigned);
                        break;
                    case InvoiceTrackerListFields.EnteredInOT:
                        data = data.OrderByDescending(order => order.EnteredInOT);
                        break;
                    case InvoiceTrackerListFields.EnteredInOI:
                        data = data.OrderByDescending(order => order.EnteredInOI);
                        break;
                    case InvoiceTrackerListFields.EmailedToCustomer:
                        data = data.OrderByDescending(order => order.EmailedToCustomer);
                        break;
                    case InvoiceTrackerListFields.ApprovedInOI:
                        data = data.OrderByDescending(order => order.ApprovedInOI);
                        break;
                    case InvoiceTrackerListFields.ApprovedInOT:
                        data = data.OrderByDescending(order => order.ApprovedInOT);
                        break;
                    case InvoiceTrackerListFields.EmailedToAP:
                        data = data.OrderByDescending(order => order.EmailedToAP);
                        break;
                    case InvoiceTrackerListFields.JobTicketNo:
                        data = data.OrderByDescending(order => order.JobTicketNo);
                        break;
                    case InvoiceTrackerListFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                    case InvoiceTrackerListFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case InvoiceTrackerListFields.Total:
                        data = data.OrderByDescending(order => order.Total);
                        break;
                    case InvoiceTrackerListFields.DueDate:
                        data = data.OrderByDescending(order => order.DueDate);
                        break;
                    //case InvoiceTrackerListFields.ApprovedStatus:
                    //    data = data.OrderBy(order => order.ApprovedStatus);
                    //    break;
                    case InvoiceTrackerListFields.ApprovedStatusText:
                        data = data.OrderBy(order => order.ApprovedStatusText);
                        break;
                    case InvoiceTrackerListFields.PaymentStatusText:
                        data = data.OrderBy(order => order.PaymentStatusText);
                        break;
                }
            }
            return data;
        }

        private static InvoiceTrackerListFields GetFieldEnum(string FieldValue)
        {
            return (InvoiceTrackerListFields)Enum.Parse(typeof(InvoiceTrackerListFields), FieldValue);
        }
    }
}
