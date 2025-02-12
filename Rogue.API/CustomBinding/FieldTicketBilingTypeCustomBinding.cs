using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class FieldTicketBilingTypeCustomBinding
    {
        public enum FieldTicketBilingTypeFields
        {
            BilingTypeName,
            CodeName,
            Note,
            BranchesName
        }

        public static IQueryable<FieldTicketBilingTypeViewModel> ApplyFiltering(this IQueryable<FieldTicketBilingTypeViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<FieldTicketBilingTypeViewModel> ApplyFilter(IQueryable<FieldTicketBilingTypeViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            FieldTicketBilingTypeFields FilterEnum = (FieldTicketBilingTypeFields)Enum.Parse(typeof(FieldTicketBilingTypeFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case FieldTicketBilingTypeFields.BilingTypeName:
                    string bilingTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BilingTypeName) && o.BilingTypeName.Contains(bilingTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BilingTypeName) && !o.BilingTypeName.Contains(bilingTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BilingTypeName) && Equals(o.BilingTypeName, bilingTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BilingTypeName) && Equals(o.BilingTypeName, bilingTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BilingTypeName) && o.BilingTypeName.StartsWith(bilingTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BilingTypeName) && o.BilingTypeName.EndsWith(bilingTypeName) == true);
                            break;
                    }
                    break;

                case FieldTicketBilingTypeFields.BranchesName:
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
                case FieldTicketBilingTypeFields.CodeName:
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
                case FieldTicketBilingTypeFields.Note:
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

        public static IQueryable<FieldTicketBilingTypeViewModel> ApplyPaging(this IQueryable<FieldTicketBilingTypeViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<FieldTicketBilingTypeViewModel> ApplySorting(this IQueryable<FieldTicketBilingTypeViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<FieldTicketBilingTypeViewModel> AddSortExpression(IQueryable<FieldTicketBilingTypeViewModel> data, int sortDirection, string memberName)
        {
            FieldTicketBilingTypeFields expressionFields = GetUserFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case FieldTicketBilingTypeFields.BilingTypeName:
                        data = data.OrderBy(order => order.BilingTypeName);
                        break;
                    case FieldTicketBilingTypeFields.CodeName:
                        data = data.OrderBy(order => order.CodeName);
                        break;
                    case FieldTicketBilingTypeFields.Note:
                        data = data.OrderBy(order => order.Note);
                        break;
                    case FieldTicketBilingTypeFields.BranchesName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderBy(order => order.BranchesName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case FieldTicketBilingTypeFields.BilingTypeName:
                        data = data.OrderByDescending(order => order.BilingTypeName);
                        break;
                    case FieldTicketBilingTypeFields.CodeName:
                        data = data.OrderByDescending(order => order.CodeName);
                        break;
                    case FieldTicketBilingTypeFields.Note:
                        data = data.OrderByDescending(order => order.Note);
                        break;
                    case FieldTicketBilingTypeFields.BranchesName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderByDescending(order => order.BranchesName);
                        break;
                }
            }
            return data;
        }

        private static FieldTicketBilingTypeFields GetUserFieldEnum(string FieldValue)
        {
            return (FieldTicketBilingTypeFields)Enum.Parse(typeof(FieldTicketBilingTypeFields), FieldValue);
        }


    }
}
