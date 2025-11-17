using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class FieldTicketBillingTypeCustomBinding
    {
        public enum FieldTicketBillingTypeFields
        {
            BillingTypeName,
            CodeName,
            Note,
            BranchesName
        }

        public static IQueryable<FieldTicketBillingTypeViewModel> ApplyFiltering(this IQueryable<FieldTicketBillingTypeViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<FieldTicketBillingTypeViewModel> ApplyFilter(IQueryable<FieldTicketBillingTypeViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            FieldTicketBillingTypeFields FilterEnum = (FieldTicketBillingTypeFields)Enum.Parse(typeof(FieldTicketBillingTypeFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case FieldTicketBillingTypeFields.BillingTypeName:
                    string BillingTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && o.BillingTypeName.Contains(BillingTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && !o.BillingTypeName.Contains(BillingTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && Equals(o.BillingTypeName, BillingTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && Equals(o.BillingTypeName, BillingTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && o.BillingTypeName.StartsWith(BillingTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && o.BillingTypeName.EndsWith(BillingTypeName) == true);
                            break;
                    }
                    break;

                case FieldTicketBillingTypeFields.BranchesName:
                    string BranchesName = Convert.ToString(filterDescriptor.Value);
                    source = source.ToList().AsQueryable();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && o.BranchesName.Contains(BranchesName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && !o.BranchesName.Contains(BranchesName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && Equals(o.BranchesName, BranchesName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && Equals(o.BranchesName, BranchesName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && o.BranchesName.StartsWith(BranchesName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && o.BranchesName.EndsWith(BranchesName) == true);
                            break;
                    }
                    break;
                case FieldTicketBillingTypeFields.CodeName:
                    string codeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CodeName) && o.CodeName.Contains(codeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CodeName) && !o.CodeName.Contains(codeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CodeName) && Equals(o.CodeName, codeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CodeName) && Equals(o.CodeName, codeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CodeName) && o.CodeName.StartsWith(codeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CodeName) && o.CodeName.EndsWith(codeName) == true);
                            break;
                    }
                    break;
                case FieldTicketBillingTypeFields.Note:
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
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && Equals(o.Note, note) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && Equals(o.Note, note) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.StartsWith(note) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.EndsWith(note) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<FieldTicketBillingTypeViewModel> ApplyPaging(this IQueryable<FieldTicketBillingTypeViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<FieldTicketBillingTypeViewModel> ApplySorting(this IQueryable<FieldTicketBillingTypeViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<FieldTicketBillingTypeViewModel> AddSortExpression(IQueryable<FieldTicketBillingTypeViewModel> data, int sortDirection, string memberName)
        {
            FieldTicketBillingTypeFields expressionFields = GetUserFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case FieldTicketBillingTypeFields.BillingTypeName:
                        data = data.OrderBy(order => order.BillingTypeName);
                        break;
                    case FieldTicketBillingTypeFields.CodeName:
                        data = data.OrderBy(order => order.CodeName);
                        break;
                    case FieldTicketBillingTypeFields.Note:
                        data = data.OrderBy(order => order.Note);
                        break;
                    case FieldTicketBillingTypeFields.BranchesName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderBy(order => order.BranchesName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case FieldTicketBillingTypeFields.BillingTypeName:
                        data = data.OrderByDescending(order => order.BillingTypeName);
                        break;
                    case FieldTicketBillingTypeFields.CodeName:
                        data = data.OrderByDescending(order => order.CodeName);
                        break;
                    case FieldTicketBillingTypeFields.Note:
                        data = data.OrderByDescending(order => order.Note);
                        break;
                    case FieldTicketBillingTypeFields.BranchesName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderByDescending(order => order.BranchesName);
                        break;
                }
            }
            return data;
        }

        private static FieldTicketBillingTypeFields GetUserFieldEnum(string FieldValue)
        {
            return (FieldTicketBillingTypeFields)Enum.Parse(typeof(FieldTicketBillingTypeFields), FieldValue);
        }


    }
}
