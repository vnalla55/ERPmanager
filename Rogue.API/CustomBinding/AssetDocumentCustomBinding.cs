using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class AssetDocumentCustomBinding
    {
        public enum AssetDocumentFields
        {
            Description,
            DisplayName,
            FileExtension,
            DocumentTypeName,
            StartDate,
            ExpirationDate,
            AddedByName,
            CreatedDate
        }

        public static IQueryable<AssetDocumentViewModel> ApplyFiltering(this IQueryable<AssetDocumentViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<AssetDocumentViewModel> ApplyFilter(IQueryable<AssetDocumentViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            AssetDocumentFields FilterEnum = (AssetDocumentFields)Enum.Parse(typeof(AssetDocumentFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case AssetDocumentFields.Description:
                    string description = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && o.Description.Contains(description));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && !o.Description.Contains(description));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && Equals(o.Description, description) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && Equals(o.Description, description) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && o.Description.StartsWith(description) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && o.Description.EndsWith(description) == true);
                            break;
                    }
                    break;
                case AssetDocumentFields.DisplayName:
                    string displayName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DisplayName) && o.DisplayName.Contains(displayName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DisplayName) && !o.DisplayName.Contains(displayName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DisplayName) && Equals(o.DisplayName, displayName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DisplayName) && Equals(o.DisplayName, displayName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DisplayName) && o.DisplayName.StartsWith(displayName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DisplayName) && o.DisplayName.EndsWith(displayName) == true);
                            break;
                    }
                    break;
                case AssetDocumentFields.FileExtension:
                    string fileExtension = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FileExtension) && o.FileExtension.Contains(fileExtension));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FileExtension) && !o.FileExtension.Contains(fileExtension));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FileExtension) && Equals(o.FileExtension, fileExtension) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FileExtension) && Equals(o.FileExtension, fileExtension) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FileExtension) && o.FileExtension.StartsWith(fileExtension) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FileExtension) && o.FileExtension.EndsWith(fileExtension) == true);
                            break;
                    }
                    break;
                case AssetDocumentFields.DocumentTypeName:
                    string documentTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentTypeName) && o.DocumentTypeName.Contains(documentTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentTypeName) && !o.DocumentTypeName.Contains(documentTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentTypeName) && Equals(o.DocumentTypeName, documentTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentTypeName) && Equals(o.DocumentTypeName, documentTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentTypeName) && o.DocumentTypeName.StartsWith(documentTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentTypeName) && o.DocumentTypeName.EndsWith(documentTypeName) == true);
                            break;
                    }
                    break;
                case AssetDocumentFields.AddedByName:
                    string addedByName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AddedByName) && o.AddedByName.Contains(addedByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AddedByName) && !o.AddedByName.Contains(addedByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AddedByName) && Equals(o.AddedByName, addedByName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AddedByName) && Equals(o.AddedByName, addedByName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AddedByName) && o.AddedByName.StartsWith(addedByName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AddedByName) && o.AddedByName.EndsWith(addedByName) == true);
                            break;
                    }
                    break;
                case AssetDocumentFields.ExpirationDate:
                    DateTime expirationDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.ExpirationDate.Date, expirationDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.ExpirationDate.Date, expirationDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ExpirationDate.Date > expirationDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ExpirationDate.Date >= expirationDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ExpirationDate.Date < expirationDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ExpirationDate.Date <= expirationDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ExpirationDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ExpirationDate != null);
                            break;
                    }
                    break;
                case AssetDocumentFields.StartDate:
                    DateTime startDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.StartDate.Date, startDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.StartDate.Date, startDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.StartDate.Date > startDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.StartDate.Date >= startDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.StartDate.Date < startDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.StartDate.Date <= startDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.StartDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.StartDate != null);
                            break;
                    }
                    break;
                case AssetDocumentFields.CreatedDate:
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

        public static IQueryable<AssetDocumentViewModel> ApplyPaging(this IQueryable<AssetDocumentViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<AssetDocumentViewModel> ApplySorting(this IQueryable<AssetDocumentViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<AssetDocumentViewModel> AddSortExpression(IQueryable<AssetDocumentViewModel> data, int sortDirection, string memberName)
        {
            AssetDocumentFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case AssetDocumentFields.Description:
                        data = data.OrderBy(order => order.Description);
                        break;
                    case AssetDocumentFields.DisplayName:
                        data = data.OrderBy(order => order.DisplayName);
                        break;
                    case AssetDocumentFields.FileExtension:
                        data = data.OrderBy(order => order.FileExtension);
                        break;
                    case AssetDocumentFields.DocumentTypeName:
                        data = data.OrderBy(order => order.DocumentTypeName);
                        break;
                    case AssetDocumentFields.AddedByName:
                        data = data.OrderBy(order => order.AddedByName);
                        break;
                    case AssetDocumentFields.StartDate:
                        data = data.OrderBy(order => order.StartDate);
                        break;
                    case AssetDocumentFields.ExpirationDate:
                        data = data.OrderBy(order => order.ExpirationDate);
                        break;
                    case AssetDocumentFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case AssetDocumentFields.Description:
                        data = data.OrderByDescending(order => order.Description);
                        break;
                    case AssetDocumentFields.DisplayName:
                        data = data.OrderByDescending(order => order.DisplayName);
                        break;
                    case AssetDocumentFields.FileExtension:
                        data = data.OrderByDescending(order => order.FileExtension);
                        break;
                    case AssetDocumentFields.DocumentTypeName:
                        data = data.OrderByDescending(order => order.DocumentTypeName);
                        break;
                    case AssetDocumentFields.AddedByName:
                        data = data.OrderByDescending(order => order.AddedByName);
                        break;
                    case AssetDocumentFields.StartDate:
                        data = data.OrderByDescending(order => order.StartDate);
                        break;
                    case AssetDocumentFields.ExpirationDate:
                        data = data.OrderByDescending(order => order.ExpirationDate);
                        break;
                    case AssetDocumentFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                }
            }
            return data;
        }

        private static AssetDocumentFields GetFieldEnum(string FieldValue)
        {
            return (AssetDocumentFields)Enum.Parse(typeof(AssetDocumentFields), FieldValue);
        }
    }
}
