using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class ConvertPOsItemsToAssetCustomBinding
    {
        public enum ConvertPOsItemsToAssetFields
        {
            SrNo,
            Qty,
            ItemDescription,
            Cost,
            Year,
            Make,
            Model,
            SerialNumber,
            Warranty
        }

        public static IQueryable<ConvertPOsItemsToAssetViewModel> ApplyFiltering(this IQueryable<ConvertPOsItemsToAssetViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ConvertPOsItemsToAssetViewModel> ApplyFilter(IQueryable<ConvertPOsItemsToAssetViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            ConvertPOsItemsToAssetFields FilterEnum = (ConvertPOsItemsToAssetFields)Enum.Parse(typeof(ConvertPOsItemsToAssetFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case ConvertPOsItemsToAssetFields.ItemDescription:
                    string itemDescription = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && o.ItemDescription.Contains(itemDescription));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && !o.ItemDescription.Contains(itemDescription));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && Equals(o.ItemDescription, itemDescription) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && Equals(o.ItemDescription, itemDescription) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && o.ItemDescription.StartsWith(itemDescription) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && o.ItemDescription.EndsWith(itemDescription) == true);
                            break;
                    }
                    break;
                case ConvertPOsItemsToAssetFields.Qty:
                    decimal qty = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.Qty == qty);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Qty > qty);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Qty >= qty);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Qty < qty);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Qty <= qty);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.Qty != qty);
                            break;
                    }
                    break;
                case ConvertPOsItemsToAssetFields.Cost:
                    decimal cost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.Cost == cost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Cost > cost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Cost >= cost);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Cost < cost);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Cost <= cost);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.Cost != cost);
                            break;
                    }
                    break;
                case ConvertPOsItemsToAssetFields.Make:
                    string make = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Make) && o.Make.Contains(make));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Make) && !o.Make.Contains(make));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Make) && Equals(o.Make, make) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Make) && Equals(o.Make, make) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Make) && o.Make.StartsWith(make) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Make) && o.Make.EndsWith(make) == true);
                            break;
                    }
                    break;
                case ConvertPOsItemsToAssetFields.Model:
                    string model = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Model) && o.Model.Contains(model));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Model) && !o.Model.Contains(model));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Model) && Equals(o.Model, model) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Model) && Equals(o.Model, model) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Model) && o.Model.StartsWith(model) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Model) && o.Model.EndsWith(model) == true);
                            break;
                    }
                    break;
                //case ConvertPOsItemsToAssetFields.SerialNumber:
                //	string serialNumber = Convert.ToString(filterDescriptor.Value);
                //	switch (filterDescriptor.OperatorType)
                //	{
                //		case (int)FilterOperatorType.Contains:
                //			source = source.Where(o => !string.IsNullOrEmpty(o.SerialNumber) && o.SerialNumber.Contains(serialNumber));
                //			break;
                //		case (int)FilterOperatorType.DoesNotContain:
                //			source = source.Where(o => !string.IsNullOrEmpty(o.SerialNumber) && !o.SerialNumber.Contains(serialNumber));
                //			break;
                //		case (int)FilterOperatorType.IsEqualTo:
                //			source = source.Where(o => !string.IsNullOrEmpty(o.SerialNumber) && Equals(o.SerialNumber, serialNumber) == true);
                //			break;
                //		case (int)FilterOperatorType.IsNotEqualTo:
                //			source = source.Where(o => !string.IsNullOrEmpty(o.SerialNumber) && Equals(o.SerialNumber, serialNumber) == false);
                //			break;
                //		case (int)FilterOperatorType.StartsWith:
                //			source = source.Where(o => !string.IsNullOrEmpty(o.SerialNumber) && o.SerialNumber.StartsWith(serialNumber) == true);
                //			break;
                //		case (int)FilterOperatorType.EndsWith:
                //			source = source.Where(o => !string.IsNullOrEmpty(o.SerialNumber) && o.SerialNumber.EndsWith(serialNumber) == true);
                //			break;
                //	}
                //	break;
                case ConvertPOsItemsToAssetFields.Warranty:
                    string warranty = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Warranty) && o.Warranty.Contains(warranty));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Warranty) && !o.Warranty.Contains(warranty));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Warranty) && Equals(o.Warranty, warranty) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Warranty) && Equals(o.Warranty, warranty) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Warranty) && o.Warranty.StartsWith(warranty) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Warranty) && o.Warranty.EndsWith(warranty) == true);
                            break;
                    }
                    break;
                case ConvertPOsItemsToAssetFields.Year:
                    string year = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Year) && o.Year.Contains(year));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Year) && !o.Year.Contains(year));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Year) && Equals(o.Year, year) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Year) && Equals(o.Year, year) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Year) && o.Year.StartsWith(year) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Year) && o.Year.EndsWith(year) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<ConvertPOsItemsToAssetViewModel> ApplyPaging(this IQueryable<ConvertPOsItemsToAssetViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ConvertPOsItemsToAssetViewModel> ApplySorting(this IQueryable<ConvertPOsItemsToAssetViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ConvertPOsItemsToAssetViewModel> AddSortExpression(IQueryable<ConvertPOsItemsToAssetViewModel> data, int sortDirection, string memberName)
        {
            ConvertPOsItemsToAssetFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case ConvertPOsItemsToAssetFields.SrNo:
                        data = data.OrderBy(order => order.SrNo);
                        break;
                    case ConvertPOsItemsToAssetFields.ItemDescription:
                        data = data.OrderBy(order => order.ItemDescription);
                        break;
                    case ConvertPOsItemsToAssetFields.Year:
                        data = data.OrderBy(order => order.Year);
                        break;
                    case ConvertPOsItemsToAssetFields.Make:
                        data = data.OrderBy(order => order.Make);
                        break;
                    case ConvertPOsItemsToAssetFields.Model:
                        data = data.OrderBy(order => order.Model);
                        break;
                    //case ConvertPOsItemsToAssetFields.SerialNumber:
                    //	data = data.OrderBy(order => order.SerialNumber);
                    //	break;
                    case ConvertPOsItemsToAssetFields.Warranty:
                        data = data.OrderBy(order => order.Warranty);
                        break;
                    case ConvertPOsItemsToAssetFields.Qty:
                        data = data.OrderBy(order => order.Qty);
                        break;
                    case ConvertPOsItemsToAssetFields.Cost:
                        data = data.OrderBy(order => order.Cost);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case ConvertPOsItemsToAssetFields.SrNo:
                        data = data.OrderByDescending(order => order.SrNo);
                        break;
                    case ConvertPOsItemsToAssetFields.ItemDescription:
                        data = data.OrderByDescending(order => order.ItemDescription);
                        break;
                    case ConvertPOsItemsToAssetFields.Year:
                        data = data.OrderByDescending(order => order.Year);
                        break;
                    case ConvertPOsItemsToAssetFields.Make:
                        data = data.OrderByDescending(order => order.Make);
                        break;
                    case ConvertPOsItemsToAssetFields.Model:
                        data = data.OrderByDescending(order => order.Model);
                        break;
                    //case ConvertPOsItemsToAssetFields.SerialNumber:
                    //	data = data.OrderByDescending(order => order.SerialNumber);
                    //	break;
                    case ConvertPOsItemsToAssetFields.Warranty:
                        data = data.OrderByDescending(order => order.Warranty);
                        break;
                    case ConvertPOsItemsToAssetFields.Qty:
                        data = data.OrderByDescending(order => order.Qty);
                        break;
                    case ConvertPOsItemsToAssetFields.Cost:
                        data = data.OrderByDescending(order => order.Cost);
                        break;
                }
            }
            return data;
        }

        private static ConvertPOsItemsToAssetFields GetFieldEnum(string FieldValue)
        {
            return (ConvertPOsItemsToAssetFields)Enum.Parse(typeof(ConvertPOsItemsToAssetFields), FieldValue);
        }
    }
}
