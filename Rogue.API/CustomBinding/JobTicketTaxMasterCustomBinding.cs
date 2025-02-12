using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class JobTicketTaxMasterCustomBinding
    {
        public enum JobTicketTaxMasterFields
        {
            StateName,
            CountyName,
            CityName,
            StateAgencyName
        }

        public static IQueryable<JobTicketTaxMasterViewModel> ApplyFiltering(this IQueryable<JobTicketTaxMasterViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<JobTicketTaxMasterViewModel> ApplyFilter(IQueryable<JobTicketTaxMasterViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            JobTicketTaxMasterFields FilterEnum = (JobTicketTaxMasterFields)Enum.Parse(typeof(JobTicketTaxMasterFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case JobTicketTaxMasterFields.StateName:
                    string stateName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateName) && o.StateName.Contains(stateName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateName) && !o.StateName.Contains(stateName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.StateName) && Equals(o.StateName, stateName) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.StateName) && Equals(o.StateName, stateName) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.StateName) && o.StateName.StartsWith(stateName) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.StateName) && o.StateName.EndsWith(stateName) == true));
                            break;
                    }
                    break;
                case JobTicketTaxMasterFields.StateAgencyName:
                    string StateAgencyName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgencyName) && o.StateAgencyName.Contains(StateAgencyName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgencyName) && !o.StateAgencyName.Contains(StateAgencyName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.StateAgencyName) && Equals(o.StateAgencyName, StateAgencyName) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.StateAgencyName) && Equals(o.StateAgencyName, StateAgencyName) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.StateAgencyName) && o.StateAgencyName.StartsWith(StateAgencyName) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.StateAgencyName) && o.StateAgencyName.EndsWith(StateAgencyName) == true));
                            break;
                    }
                    break;
                case JobTicketTaxMasterFields.CountyName:
                    string countyName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CountyName) && o.CountyName.Contains(countyName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CountyName) && !o.CountyName.Contains(countyName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CountyName) && Equals(o.CountyName, countyName) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CountyName) && Equals(o.CountyName, countyName) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CountyName) && o.CountyName.StartsWith(countyName) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CountyName) && o.CountyName.EndsWith(countyName) == true));
                            break;
                    }
                    break;
                case JobTicketTaxMasterFields.CityName:
                    string cityName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CityName) && o.CityName.Contains(cityName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CityName) && !o.CityName.Contains(cityName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CityName) && Equals(o.CityName, cityName) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CityName) && Equals(o.CityName, cityName) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CityName) && o.CityName.StartsWith(cityName) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CityName) && o.CityName.EndsWith(cityName) == true));
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<JobTicketTaxMasterViewModel> ApplyPaging(this IQueryable<JobTicketTaxMasterViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<JobTicketTaxMasterViewModel> ApplySorting(this IQueryable<JobTicketTaxMasterViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<JobTicketTaxMasterViewModel> AddSortExpression(IQueryable<JobTicketTaxMasterViewModel> data, int sortDirection, string memberName)
        {
            JobTicketTaxMasterFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case JobTicketTaxMasterFields.StateName:
                        data = data.OrderBy(order => order.StateName);
                        break;
                    case JobTicketTaxMasterFields.CountyName:
                        data = data.OrderBy(order => order.CountyName);
                        break;
                    case JobTicketTaxMasterFields.CityName:
                        data = data.OrderBy(order => order.CityName);
                        break;
                    case JobTicketTaxMasterFields.StateAgencyName:
                        data = data.OrderBy(order => order.StateAgencyName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case JobTicketTaxMasterFields.StateName:
                        data = data.OrderByDescending(order => order.StateName);
                        break;
                    case JobTicketTaxMasterFields.CountyName:
                        data = data.OrderByDescending(order => order.CountyName);
                        break;
                    case JobTicketTaxMasterFields.CityName:
                        data = data.OrderByDescending(order => order.CityName);
                        break;
                    case JobTicketTaxMasterFields.StateAgencyName:
                        data = data.OrderByDescending(order => order.StateAgencyName);
                        break;
                }
            }
            return data;
        }

        private static JobTicketTaxMasterFields GetFieldEnum(string FieldValue)
        {
            return (JobTicketTaxMasterFields)Enum.Parse(typeof(JobTicketTaxMasterFields), FieldValue);
        }
    }
}
