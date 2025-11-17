using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.JobClassTypeCustomBinding;
using static Rogue.API.CustomBinding.VendorCustombinding;

namespace Rogue.API.CustomBinding
{
    public static class JobTicketCustomBinding
    {
        public enum JobTicketFields
        {
            CustomerName,
            CreatedByName,
            UpdatedByName,
            SupervisorName,
            LeaseLocationName,
            AFENumber,
            JobTicketNo,
            BillingTypeName,
            JobClassTypeName,
            InvoiceNo,
            InvoiceTotal,
            //ApprovedStatus,
            ApprovedStatusText,
            CreatedDate,
            UpdatedDate,
            InvoiceNos,
            CustomerRepresentativeName,
            GrandTotal

        }

        public static IQueryable<JobTicketListViewModel> ApplyFiltering(this IQueryable<JobTicketListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<JobTicketListViewModel> ApplyFilter(IQueryable<JobTicketListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            JobTicketFields FilterEnum = (JobTicketFields)Enum.Parse(typeof(JobTicketFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case JobTicketFields.InvoiceTotal:
                    decimal invoiceTotal = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.InvoiceTotal == invoiceTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceTotal > invoiceTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceTotal >= invoiceTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceTotal < invoiceTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceTotal <= invoiceTotal);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.InvoiceTotal != invoiceTotal);
                            break;
                    }
                    break;
                //case JobTicketFields.ApprovedStatus:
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

                case JobTicketFields.ApprovedStatusText:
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

                case JobTicketFields.JobTicketNo:
                    string jobTicketNo = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(jobTicketNo))
                    {
                        jobTicketNo = jobTicketNo.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && o.JobTicketNo.ToLower().Contains(jobTicketNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && !o.JobTicketNo.ToLower().Contains(jobTicketNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && Equals(o.JobTicketNo.ToLower(), jobTicketNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && Equals(o.JobTicketNo.ToLower(), jobTicketNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && o.JobTicketNo.ToLower().StartsWith(jobTicketNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && o.JobTicketNo.ToLower().EndsWith(jobTicketNo) == true);
                            break;
                    }
                    break;
                case JobTicketFields.CustomerName:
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
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName.ToLower(), customerName) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName.ToLower(), customerName) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().StartsWith(customerName) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().EndsWith(customerName) == true));
                            break;
                    }
                    break;
                case JobTicketFields.InvoiceNos:
                    string InvoiceNos = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNos) && o.InvoiceNos.ToLower().Contains(InvoiceNos));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNos) && !o.InvoiceNos.ToLower().Contains(InvoiceNos));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.InvoiceNos) && Equals(o.InvoiceNos.ToLower(), InvoiceNos) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.InvoiceNos) && Equals(o.InvoiceNos.ToLower(), InvoiceNos) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.InvoiceNos) && o.InvoiceNos.ToLower().StartsWith(InvoiceNos) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.InvoiceNos) && o.InvoiceNos.ToLower().EndsWith(InvoiceNos) == true));
                            break;
                    }
                    break;
                case JobTicketFields.CreatedByName:
                    string createdByName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower().Contains(createdByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && !o.CreatedByName.ToLower().Contains(createdByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && Equals(o.CreatedByName.ToLower(), createdByName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && Equals(o.CreatedByName.ToLower(), createdByName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower().StartsWith(createdByName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower().EndsWith(createdByName) == true);
                            break;
                    }
                    break;
                case JobTicketFields.UpdatedByName:
                    string updatedByName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UpdatedByName) && o.UpdatedByName.ToLower().Contains(updatedByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UpdatedByName) && !o.UpdatedByName.ToLower().Contains(updatedByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UpdatedByName) && Equals(o.UpdatedByName.ToLower(), updatedByName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UpdatedByName) && Equals(o.UpdatedByName.ToLower(), updatedByName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UpdatedByName) && o.UpdatedByName.ToLower().StartsWith(updatedByName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UpdatedByName) && o.UpdatedByName.ToLower().EndsWith(updatedByName) == true);
                            break;
                    }
                    break;
                case JobTicketFields.SupervisorName:
                    string supervisorName = Convert.ToString(filterDescriptor.Value).ToLower();
                   
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.ToLower().Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && !o.SupervisorName.ToLower().Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName.ToLower(), supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName.ToLower(), supervisorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.ToLower().StartsWith(supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.ToLower().EndsWith(supervisorName) == true);
                            break;
                    }
                    break;
                case JobTicketFields.LeaseLocationName:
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
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName.ToLower(), leaseLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName.ToLower(), leaseLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().StartsWith(leaseLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().EndsWith(leaseLocationName) == true);
                            break;
                    }
                    break;
                case JobTicketFields.AFENumber:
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
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && Equals(o.AFENumber.ToLower(), afeNumber) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && Equals(o.AFENumber.ToLower(), afeNumber) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.ToLower().StartsWith(afeNumber) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.ToLower().EndsWith(afeNumber) == true);
                            break;
                    }
                    break;
                case JobTicketFields.BillingTypeName:
                    string BillingTypeName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && o.BillingTypeName.ToLower().Contains(BillingTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && !o.BillingTypeName.ToLower().Contains(BillingTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && Equals(o.BillingTypeName.ToLower(), BillingTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && Equals(o.BillingTypeName.ToLower(), BillingTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && o.BillingTypeName.ToLower().StartsWith(BillingTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && o.BillingTypeName.ToLower().EndsWith(BillingTypeName) == true);
                            break;
                    }
                    break;
                case JobTicketFields.JobClassTypeName:
                    string jobClassTypeName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && o.JobClassTypeName.ToLower().Contains(jobClassTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && !o.JobClassTypeName.ToLower().Contains(jobClassTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && Equals(o.JobClassTypeName.ToLower(), jobClassTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && Equals(o.JobClassTypeName.ToLower(), jobClassTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && o.JobClassTypeName.ToLower().StartsWith(jobClassTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && o.JobClassTypeName.ToLower().EndsWith(jobClassTypeName) == true);
                            break;
                    }
                    break;
                //case JobTicketFields.InvoiceNo:
                //    string invoiceNo = Convert.ToString(filterDescriptor.Value);
                //    switch (filterDescriptor.OperatorType)
                //    {
                //        case (int)FilterOperatorType.Contains:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.Contains(invoiceNo));
                //            break;
                //        case (int)FilterOperatorType.DoesNotContain:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && !o.InvoiceNo.Contains(invoiceNo));
                //            break;
                //        case (int)FilterOperatorType.IsEqualTo:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo, invoiceNo) == true);
                //            break;
                //        case (int)FilterOperatorType.IsNotEqualTo:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo, invoiceNo) == false);
                //            break;
                //        case (int)FilterOperatorType.StartsWith:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.StartsWith(invoiceNo) == true);
                //            break;
                //        case (int)FilterOperatorType.EndsWith:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.EndsWith(invoiceNo) == true);
                //            break;
                //    }
                //    break;

                case JobTicketFields.InvoiceNo:
                    string invoiceNo = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(invoiceNo))
                    {
                        invoiceNo = invoiceNo.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.ToLower().Contains(invoiceNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && !o.InvoiceNo.ToLower().Contains(invoiceNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo.ToLower(), invoiceNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo.ToLower(), invoiceNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.ToLower().StartsWith(invoiceNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.ToLower().EndsWith(invoiceNo) == true);
                            break;
                    }
                    break;
                case JobTicketFields.UpdatedDate:
                    DateTime updatedDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.UpdatedDate.HasValue && Equals(o.UpdatedDate.Value.Date, updatedDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.UpdatedDate.HasValue && Equals(o.UpdatedDate.Value.Date, updatedDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.UpdatedDate.HasValue && o.UpdatedDate.Value.Date > updatedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.UpdatedDate.HasValue && o.UpdatedDate.Value.Date >= updatedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.UpdatedDate.HasValue && o.UpdatedDate.Value.Date < updatedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.UpdatedDate.HasValue && o.UpdatedDate.Value.Date <= updatedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.UpdatedDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.UpdatedDate != null);
                            break;
                    }
                    break;
                case JobTicketFields.CreatedDate:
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

        public static IQueryable<JobTicketListViewModel> ApplyPaging(this IQueryable<JobTicketListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<JobTicketListViewModel> ApplySorting(this IQueryable<JobTicketListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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
                data = data.Where(order => CommonMethods.ExtractNumericPart(order.JobTicketNo) != null)
                   .OrderByDescending(order => CommonMethods.ExtractNumericPart(order.JobTicketNo))
                   .ThenByDescending(order => order.JobTicketNo);
            }
            return data;
        }

        private static IQueryable<JobTicketListViewModel> AddSortExpression(IQueryable<JobTicketListViewModel> data, int sortDirection, string memberName)
        {
            JobTicketFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case JobTicketFields.JobTicketNo:
                        data = data.Where(order => CommonMethods.ExtractNumericPart(order.JobTicketNo) != null)
                  .OrderBy(order => CommonMethods.ExtractNumericPart(order.JobTicketNo))
                  .ThenBy(order => order.JobTicketNo);
                        break;
                    case JobTicketFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case JobTicketFields.CreatedByName:
                        data = data.OrderBy(order => order.CreatedByName);
                        break;
                    case JobTicketFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                    case JobTicketFields.UpdatedByName:
                        data = data.OrderBy(order => order.UpdatedByName);
                        break;
                    case JobTicketFields.SupervisorName:
                        data = data.OrderBy(order => order.SupervisorName);
                        break;
                    case JobTicketFields.LeaseLocationName:
                        data = data.OrderBy(order => order.LeaseLocationName);
                        break;
                    case JobTicketFields.AFENumber:
                        data = data.OrderBy(order => order.AFENumber);
                        break;
                    case JobTicketFields.BillingTypeName:
                        data = data.OrderBy(order => order.BillingTypeName);
                        break;
                    case JobTicketFields.JobClassTypeName:
                        data = data.OrderBy(order => order.JobClassTypeName);
                        break;
                    case JobTicketFields.InvoiceNo:
                        data = data.OrderBy(order => order.InvoiceNo);
                        break;
                    case JobTicketFields.InvoiceNos:
                        data = data.OrderBy(order => order.InvoiceNos);
                        break;
                    //case JobTicketFields.ApprovedStatus:
                    //    data = data.OrderBy(order => order.ApprovedStatus);
                    //    break;
                    case JobTicketFields.ApprovedStatusText:
                        data = data.OrderBy(order => order.ApprovedStatusText);
                        break;
                    case JobTicketFields.CustomerRepresentativeName:
                        data = data.OrderBy(order => order.CustomerRepresentativeName);
                        break;
                    case JobTicketFields.GrandTotal:
                        data = data.OrderBy(order => order.GrandTotal);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case JobTicketFields.JobTicketNo:
                        data = data.Where(order => CommonMethods.ExtractNumericPart(order.JobTicketNo) != null)
                    .OrderByDescending(order => CommonMethods.ExtractNumericPart(order.JobTicketNo))
                    .ThenByDescending(order => order.JobTicketNo);
                        break;
                    case JobTicketFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case JobTicketFields.CreatedByName:
                        data = data.OrderByDescending(order => order.CreatedByName);
                        break;
                    case JobTicketFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                    case JobTicketFields.UpdatedByName:
                        data = data.OrderByDescending(order => order.UpdatedByName);
                        break;
                    case JobTicketFields.SupervisorName:
                        data = data.OrderByDescending(order => order.SupervisorName);
                        break;
                    case JobTicketFields.LeaseLocationName:
                        data = data.OrderByDescending(order => order.LeaseLocationName);
                        break;
                    case JobTicketFields.AFENumber:
                        data = data.OrderByDescending(order => order.AFENumber);
                        break;
                    case JobTicketFields.BillingTypeName:
                        data = data.OrderByDescending(order => order.BillingTypeName);
                        break;
                    case JobTicketFields.JobClassTypeName:
                        data = data.OrderByDescending(order => order.JobClassTypeName);
                        break;
                    case JobTicketFields.InvoiceNo:
                        data = data.OrderByDescending(order => order.InvoiceNo);
                        break;
                    case JobTicketFields.InvoiceNos:
                        data = data.OrderByDescending(order => order.InvoiceNos);
                        break;
                    case JobTicketFields.CustomerRepresentativeName:
                        data = data.OrderByDescending(order => order.CustomerRepresentativeName);
                        break;
                    case JobTicketFields.GrandTotal:
                        data = data.OrderByDescending(order => order.GrandTotal);
                        break;
                    //case JobTicketFields.ApprovedStatus:
                    //    data = data.OrderBy(order => order.ApprovedStatus);
                    //    break;
                    case JobTicketFields.ApprovedStatusText:
                        data = data.OrderBy(order => order.ApprovedStatusText);
                        break;
                }
            }
            return data;
        }

        private static JobTicketFields GetFieldEnum(string FieldValue)
        {
            return (JobTicketFields)Enum.Parse(typeof(JobTicketFields), FieldValue);
        }
    }
}
