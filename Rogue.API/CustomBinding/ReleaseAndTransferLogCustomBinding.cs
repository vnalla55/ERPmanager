using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class ReleaseAndTransferLogCustomBinding
    {
        public enum ReleaseAndTransferLogFields
        {
            //Name,
            //Date,

            LogDate,
            ReleaseTransferDate,
            PoNumber,
            CreatedByName,
            GLCode,
            ReleasedTransferredType,
            HaulerName,
            RecipientName,
            BillingType,
            ProjectName
        }

        public static IQueryable<ReleaseAndTransferLogViewModel> ApplyFiltering(this IQueryable<ReleaseAndTransferLogViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ReleaseAndTransferLogViewModel> ApplyFilter(IQueryable<ReleaseAndTransferLogViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            ReleaseAndTransferLogFields FilterEnum = (ReleaseAndTransferLogFields)Enum.Parse(typeof(ReleaseAndTransferLogFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case ReleaseAndTransferLogFields.LogDate:
                    DateTime logDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.LogDate.Date, logDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.LogDate.Date, logDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.LogDate.Date > logDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.LogDate.Date >= logDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.LogDate.Date < logDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.LogDate.Date <= logDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.LogDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.LogDate != null);
                            break;
                    }
                    break;

                case ReleaseAndTransferLogFields.ReleaseTransferDate:
                    DateTime releaseTransferDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.ReleaseTransferDate.HasValue && Equals(o.ReleaseTransferDate.Value.Date, releaseTransferDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.ReleaseTransferDate.HasValue && Equals(o.ReleaseTransferDate.Value.Date, releaseTransferDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ReleaseTransferDate.HasValue && o.ReleaseTransferDate.Value.Date > releaseTransferDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ReleaseTransferDate.HasValue && o.ReleaseTransferDate.Value.Date >= releaseTransferDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ReleaseTransferDate.HasValue && o.ReleaseTransferDate.Value.Date < releaseTransferDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ReleaseTransferDate.HasValue && o.ReleaseTransferDate.Value.Date <= releaseTransferDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ReleaseTransferDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ReleaseTransferDate != null);
                            break;
                    }
                    break;



                case ReleaseAndTransferLogFields.PoNumber:
                    string poNumber = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PoNumber) && o.PoNumber.Contains(poNumber));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PoNumber) && !o.PoNumber.Contains(poNumber));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PoNumber) && Equals(o.PoNumber, poNumber) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PoNumber) && Equals(o.PoNumber, poNumber) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PoNumber) && o.PoNumber.StartsWith(poNumber) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PoNumber) && o.PoNumber.EndsWith(poNumber) == true);
                            break;
                    }
                    break;
                case ReleaseAndTransferLogFields.CreatedByName:
                    string createdByName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.Contains(createdByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && !o.CreatedByName.Contains(createdByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && Equals(o.CreatedByName, createdByName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && Equals(o.CreatedByName, createdByName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.StartsWith(createdByName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.EndsWith(createdByName) == true);
                            break;
                    }
                    break;
                case ReleaseAndTransferLogFields.GLCode:
                    string gLCode = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && o.GLCode.Contains(gLCode));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && !o.GLCode.Contains(gLCode));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && Equals(o.GLCode, gLCode) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && Equals(o.GLCode, gLCode) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && o.GLCode.StartsWith(gLCode) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && o.GLCode.EndsWith(gLCode) == true);
                            break;
                    }
                    break;
                case ReleaseAndTransferLogFields.BillingType:
                    string BillingType = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingType) && o.BillingType.Contains(BillingType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingType) && !o.BillingType.Contains(BillingType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingType) && Equals(o.BillingType, BillingType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingType) && Equals(o.BillingType, BillingType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingType) && o.BillingType.StartsWith(BillingType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingType) && o.BillingType.EndsWith(BillingType) == true);
                            break;
                    }
                    break;

                case ReleaseAndTransferLogFields.ProjectName:
                    string ProjectName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && o.ProjectName.Contains(ProjectName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && !o.ProjectName.Contains(ProjectName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && Equals(o.ProjectName, ProjectName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && Equals(o.ProjectName, ProjectName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && o.ProjectName.StartsWith(ProjectName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && o.ProjectName.EndsWith(ProjectName) == true);
                            break;
                    }
                    break;
                case ReleaseAndTransferLogFields.ReleasedTransferredType:
                    string releasedTransferredType = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReleasedTransferredType) && o.ReleasedTransferredType.Contains(releasedTransferredType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReleasedTransferredType) && !o.ReleasedTransferredType.Contains(releasedTransferredType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReleasedTransferredType) && Equals(o.ReleasedTransferredType, releasedTransferredType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReleasedTransferredType) && Equals(o.ReleasedTransferredType, releasedTransferredType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReleasedTransferredType) && o.ReleasedTransferredType.StartsWith(releasedTransferredType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReleasedTransferredType) && o.ReleasedTransferredType.EndsWith(releasedTransferredType) == true);
                            break;
                    }
                    break;
                case ReleaseAndTransferLogFields.HaulerName:
                    string haulerName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.HaulerName) && o.HaulerName.Contains(haulerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.HaulerName) && !o.HaulerName.Contains(haulerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.HaulerName) && Equals(o.HaulerName, haulerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.HaulerName) && Equals(o.HaulerName, haulerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.HaulerName) && o.HaulerName.StartsWith(haulerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.HaulerName) && o.HaulerName.EndsWith(haulerName) == true);
                            break;
                    }
                    break;
                case ReleaseAndTransferLogFields.RecipientName:
                    string recipientName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RecipientName) && o.RecipientName.Contains(recipientName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RecipientName) && !o.RecipientName.Contains(recipientName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RecipientName) && Equals(o.RecipientName, recipientName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RecipientName) && Equals(o.RecipientName, recipientName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RecipientName) && o.RecipientName.StartsWith(recipientName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RecipientName) && o.RecipientName.EndsWith(recipientName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<ReleaseAndTransferLogViewModel> ApplyPaging(this IQueryable<ReleaseAndTransferLogViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ReleaseAndTransferLogViewModel> ApplySorting(this IQueryable<ReleaseAndTransferLogViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ReleaseAndTransferLogViewModel> AddSortExpression(IQueryable<ReleaseAndTransferLogViewModel> data, int sortDirection, string memberName)
        {
            ReleaseAndTransferLogFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case ReleaseAndTransferLogFields.LogDate:
                        data = data.OrderBy(order => order.LogDate);
                        break;
                    case ReleaseAndTransferLogFields.ReleaseTransferDate:
                        data = data.OrderBy(order => order.ReleaseTransferDate);
                        break;
                    case ReleaseAndTransferLogFields.PoNumber:
                        data = data.OrderBy(order => order.PoNumber);
                        break;
                    case ReleaseAndTransferLogFields.CreatedByName:
                        data = data.OrderBy(order => order.CreatedByName);
                        break;
                    case ReleaseAndTransferLogFields.GLCode:
                        data = data.OrderBy(order => order.GLCode);
                        break;
                    case ReleaseAndTransferLogFields.ReleasedTransferredType:
                        data = data.OrderBy(order => order.ReleasedTransferredType);
                        break;
                    case ReleaseAndTransferLogFields.HaulerName:
                        data = data.OrderBy(order => order.HaulerName);
                        break;
                    case ReleaseAndTransferLogFields.RecipientName:
                        data = data.OrderBy(order => order.RecipientName);
                        break;
                    case ReleaseAndTransferLogFields.BillingType:
                        data = data.OrderBy(order => order.BillingType);
                        break;
                    case ReleaseAndTransferLogFields.ProjectName:
                        data = data.OrderBy(order => order.BillingType);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case ReleaseAndTransferLogFields.LogDate:
                        data = data.OrderByDescending(order => order.LogDate);
                        break;
                    case ReleaseAndTransferLogFields.ReleaseTransferDate:
                        data = data.OrderByDescending(order => order.ReleaseTransferDate);
                        break;
                    case ReleaseAndTransferLogFields.PoNumber:
                        data = data.OrderByDescending(order => order.PoNumber);
                        break;
                    case ReleaseAndTransferLogFields.CreatedByName:
                        data = data.OrderByDescending(order => order.CreatedByName);
                        break;
                    case ReleaseAndTransferLogFields.GLCode:
                        data = data.OrderByDescending(order => order.GLCode);
                        break;
                    case ReleaseAndTransferLogFields.ReleasedTransferredType:
                        data = data.OrderByDescending(order => order.ReleasedTransferredType);
                        break;
                    case ReleaseAndTransferLogFields.HaulerName:
                        data = data.OrderByDescending(order => order.HaulerName);
                        break;
                    case ReleaseAndTransferLogFields.RecipientName:
                        data = data.OrderByDescending(order => order.RecipientName);
                        break;
                    case ReleaseAndTransferLogFields.BillingType:
                        data = data.OrderByDescending(order => order.BillingType);
                        break;
                    case ReleaseAndTransferLogFields.ProjectName:
                        data = data.OrderByDescending(order => order.BillingType);
                        break;

                }
            }
            return data;
        }

        private static ReleaseAndTransferLogFields GetFieldEnum(string FieldValue)
        {
            return (ReleaseAndTransferLogFields)Enum.Parse(typeof(ReleaseAndTransferLogFields), FieldValue);
        }
    }
}
