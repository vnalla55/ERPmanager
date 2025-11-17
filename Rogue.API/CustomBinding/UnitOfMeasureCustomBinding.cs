using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rogue.API.CustomBinding
{
    public static class UnitOfMeasureCustomBinding
    {
		public enum UnitOfMeasureMasterFields
		{
			MeasureTypeName,
			BaseUnitOfMeasureName,
			UnitOfMeasureName
		}

		public static IQueryable<UnitOfMeasureMasterViewModel> ApplyFiltering(this IQueryable<UnitOfMeasureMasterViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

		private static IQueryable<UnitOfMeasureMasterViewModel> ApplyFilter(IQueryable<UnitOfMeasureMasterViewModel> source, FilterDescriptorModel filterDescriptor)
		{
			UnitOfMeasureMasterFields FilterEnum = (UnitOfMeasureMasterFields)Enum.Parse(typeof(UnitOfMeasureMasterFields), filterDescriptor.Field);
			switch (FilterEnum)
			{
				case UnitOfMeasureMasterFields.MeasureTypeName:
					string measureTypeName = Convert.ToString(filterDescriptor.Value);
					switch (filterDescriptor.OperatorType)
					{
						case (int)FilterOperatorType.Contains:
							source = source.Where(o => !string.IsNullOrEmpty(o.MeasureTypeName) && o.MeasureTypeName.Contains(measureTypeName));
							break;
						case (int)FilterOperatorType.DoesNotContain:
							source = source.Where(o => !string.IsNullOrEmpty(o.MeasureTypeName) && !o.MeasureTypeName.Contains(measureTypeName));
							break;
						case (int)FilterOperatorType.IsEqualTo:
							source = source.Where(o => !string.IsNullOrEmpty(o.MeasureTypeName) && Equals(o.MeasureTypeName, measureTypeName) == true);
							break;
						case (int)FilterOperatorType.IsNotEqualTo:
							source = source.Where(o => !string.IsNullOrEmpty(o.MeasureTypeName) && Equals(o.MeasureTypeName, measureTypeName) == false);
							break;
						case (int)FilterOperatorType.StartsWith:
							source = source.Where(o => !string.IsNullOrEmpty(o.MeasureTypeName) && o.MeasureTypeName.StartsWith(measureTypeName) == true);
							break;
						case (int)FilterOperatorType.EndsWith:
							source = source.Where(o => !string.IsNullOrEmpty(o.MeasureTypeName) && o.MeasureTypeName.EndsWith(measureTypeName) == true);
							break;
					}
					break;
				case UnitOfMeasureMasterFields.BaseUnitOfMeasureName:
					string baseUnitOfMeasureName = Convert.ToString(filterDescriptor.Value);
					switch (filterDescriptor.OperatorType)
					{
						case (int)FilterOperatorType.Contains:
							source = source.Where(o => !string.IsNullOrEmpty(o.BaseUnitOfMeasureName) && o.BaseUnitOfMeasureName.Contains(baseUnitOfMeasureName));
							break;
						case (int)FilterOperatorType.DoesNotContain:
							source = source.Where(o => !string.IsNullOrEmpty(o.BaseUnitOfMeasureName) && !o.BaseUnitOfMeasureName.Contains(baseUnitOfMeasureName));
							break;
						case (int)FilterOperatorType.IsEqualTo:
							source = source.Where(o => !string.IsNullOrEmpty(o.BaseUnitOfMeasureName) && Equals(o.BaseUnitOfMeasureName, baseUnitOfMeasureName) == true);
							break;
						case (int)FilterOperatorType.IsNotEqualTo:
							source = source.Where(o => !string.IsNullOrEmpty(o.BaseUnitOfMeasureName) && Equals(o.BaseUnitOfMeasureName, baseUnitOfMeasureName) == false);
							break;
						case (int)FilterOperatorType.StartsWith:
							source = source.Where(o => !string.IsNullOrEmpty(o.BaseUnitOfMeasureName) && o.BaseUnitOfMeasureName.StartsWith(baseUnitOfMeasureName) == true);
							break;
						case (int)FilterOperatorType.EndsWith:
							source = source.Where(o => !string.IsNullOrEmpty(o.BaseUnitOfMeasureName) && o.BaseUnitOfMeasureName.EndsWith(baseUnitOfMeasureName) == true);
							break;
					}
					break;
				case UnitOfMeasureMasterFields.UnitOfMeasureName:
					string unitOfMeasureName = Convert.ToString(filterDescriptor.Value);
					switch (filterDescriptor.OperatorType)
					{
						case (int)FilterOperatorType.Contains:
							source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && o.UnitOfMeasureName.Contains(unitOfMeasureName));
							break;
						case (int)FilterOperatorType.DoesNotContain:
							source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && !o.UnitOfMeasureName.Contains(unitOfMeasureName));
							break;
						case (int)FilterOperatorType.IsEqualTo:
							source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && Equals(o.UnitOfMeasureName, unitOfMeasureName) == true);
							break;
						case (int)FilterOperatorType.IsNotEqualTo:
							source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && Equals(o.UnitOfMeasureName, unitOfMeasureName) == false);
							break;
						case (int)FilterOperatorType.StartsWith:
							source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && o.UnitOfMeasureName.StartsWith(unitOfMeasureName) == true);
							break;
						case (int)FilterOperatorType.EndsWith:
							source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && o.UnitOfMeasureName.EndsWith(unitOfMeasureName) == true);
							break;
					}
					break;
			}
			return source;
		}

		public static IQueryable<UnitOfMeasureMasterViewModel> ApplyPaging(this IQueryable<UnitOfMeasureMasterViewModel> data, int currentPage, int pageSize)
		{
			if (pageSize > 0 && currentPage > 0)
			{
				data = data.Skip((currentPage - 1) * pageSize);
			}
			data = data.Take(pageSize);
			return data;
		}

		public static IQueryable<UnitOfMeasureMasterViewModel> ApplySorting(this IQueryable<UnitOfMeasureMasterViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

		private static IQueryable<UnitOfMeasureMasterViewModel> AddSortExpression(IQueryable<UnitOfMeasureMasterViewModel> data, int sortDirection, string memberName)
		{
			UnitOfMeasureMasterFields expressionFields = GetFieldEnum(memberName);
			if (sortDirection == (int)SortDirectionType.Ascending)
			{
				switch (expressionFields)
				{
					case UnitOfMeasureMasterFields.MeasureTypeName:
						data = data.OrderBy(order => order.MeasureTypeName);
						break;
					case UnitOfMeasureMasterFields.BaseUnitOfMeasureName:
						data = data.OrderBy(order => order.BaseUnitOfMeasureName);
						break;
					case UnitOfMeasureMasterFields.UnitOfMeasureName:
						data = data.OrderBy(order => order.UnitOfMeasureName);
						break;
				}
			}
			else
			{
				switch (expressionFields)
				{
					case UnitOfMeasureMasterFields.MeasureTypeName:
						data = data.OrderByDescending(order => order.MeasureTypeName);
						break;
					case UnitOfMeasureMasterFields.BaseUnitOfMeasureName:
						data = data.OrderByDescending(order => order.BaseUnitOfMeasureName);
						break;
					case UnitOfMeasureMasterFields.UnitOfMeasureName:
						data = data.OrderByDescending(order => order.UnitOfMeasureName);
						break;
				}
			}
			return data;
		}

		private static UnitOfMeasureMasterFields GetFieldEnum(string FieldValue)
		{
			return (UnitOfMeasureMasterFields)Enum.Parse(typeof(UnitOfMeasureMasterFields), FieldValue);
		}
	}
}
