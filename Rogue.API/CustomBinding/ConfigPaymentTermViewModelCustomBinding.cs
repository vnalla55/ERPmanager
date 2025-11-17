using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using static Rogue.API.CustomBinding.EmployeeTitleCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class ConfigPaymentTermViewModelCustomBinding
    {
        public enum PaymentTermViewMethodFields
        {
            Name,
            NetDue,
            Id,
          
        }

        public static IQueryable<ConfigPaymentTermViewModel> ApplyFiltering(this IQueryable<ConfigPaymentTermViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ConfigPaymentTermViewModel> ApplyFilter(IQueryable<ConfigPaymentTermViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            PaymentTermViewMethodFields FilterEnum = (PaymentTermViewMethodFields)Enum.Parse(typeof(PaymentTermViewMethodFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case PaymentTermViewMethodFields.Name:
                    string Name = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && o.Name.Contains(Name));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && !o.Name.Contains(Name));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && Equals(o.Name, Name) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && Equals(o.Name, Name) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && o.Name.StartsWith(Name) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && o.Name.EndsWith(Name) == true);
                            break;
                    }
                    break;
               
                case PaymentTermViewMethodFields.NetDue:
                    int netValue = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int itemCodeStatus = -1;
                    itemCodeStatus = netValue;
                    if (itemCodeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.NetDue == netValue);
                                break;
                        }
                    break;
                
            }
            return source;
        }

        public static IQueryable<ConfigPaymentTermViewModel> ApplyPaging(this IQueryable<ConfigPaymentTermViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ConfigPaymentTermViewModel> ApplySorting(this IQueryable<ConfigPaymentTermViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ConfigPaymentTermViewModel> AddSortExpression(IQueryable<ConfigPaymentTermViewModel> data, int sortDirection, string memberName)
        {
            PaymentTermViewMethodFields ExpressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (ExpressionFields)
                {
                    case PaymentTermViewMethodFields.Name:
                        data = data.OrderBy(order => order.Name);
                        break;
                    case PaymentTermViewMethodFields.NetDue:
                        data = data.OrderBy(order => order.NetDue);
                        break;
                    
                }
            }
            else
            {
                switch (ExpressionFields)
                {
                    case PaymentTermViewMethodFields.Name:
                        data = data.OrderByDescending(order => order.Name);
                        break;
                    case PaymentTermViewMethodFields.NetDue:
                        data = data.OrderByDescending(order => order.NetDue);
                        break;
                }
            }
            return data;
        }

        private static PaymentTermViewMethodFields GetFieldEnum(string FieldValue)
        {
            return (PaymentTermViewMethodFields)Enum.Parse(typeof(PaymentTermViewMethodFields), FieldValue);
        }
    }
}
