using Rogue.Common.Enums;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using static Rogue.API.CustomBinding.ItemCodeListCustomBinding;


namespace Rogue.API.CustomBinding
{
    public static class WorkFlowApprovalListCustomBinding
    {
        public enum WorkFlowApprovalFields
        {
            ApprovalType,
            HierarchyLevel,
            ApproverName,
            AlternateApproverName,
        }

        public static IQueryable<WorkFlowApprovalListViewModel> ApplyFiltering(this IQueryable<WorkFlowApprovalListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<WorkFlowApprovalListViewModel> ApplyFilter(IQueryable<WorkFlowApprovalListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            WorkFlowApprovalFields FilterEnum = (WorkFlowApprovalFields)Enum.Parse(typeof(WorkFlowApprovalFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case WorkFlowApprovalFields.ApprovalType:
                    string approvalType = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovalType) && o.ApprovalType.Contains(approvalType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovalType) && !o.ApprovalType.Contains(approvalType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovalType) && Equals(o.ApprovalType, approvalType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovalType) && Equals(o.ApprovalType, approvalType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovalType) && o.ApprovalType.StartsWith(approvalType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovalType) && o.ApprovalType.EndsWith(approvalType) == true);
                            break;
                    }
                    break;

                case WorkFlowApprovalFields.ApproverName:
                    string approverName = Convert.ToString(filterDescriptor.Value);
                    var WorkFlowApprovals = source.ToList();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            WorkFlowApprovals = WorkFlowApprovals.Where(o => !string.IsNullOrEmpty(o.ApproverName) && o.ApproverName.Contains(approverName)).ToList();
                            source = WorkFlowApprovals.AsQueryable<WorkFlowApprovalListViewModel>();
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            WorkFlowApprovals = WorkFlowApprovals.Where(o => !string.IsNullOrEmpty(o.ApproverName) && o.ApproverName.Contains(approverName)).ToList();
                            source = WorkFlowApprovals.AsQueryable<WorkFlowApprovalListViewModel>();
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            WorkFlowApprovals = WorkFlowApprovals.Where(o => !string.IsNullOrEmpty(o.ApproverName) && Equals(o.ApproverName, approverName) == true).ToList();
                            source = WorkFlowApprovals.AsQueryable<WorkFlowApprovalListViewModel>();
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            WorkFlowApprovals = WorkFlowApprovals.Where(o => !string.IsNullOrEmpty(o.ApproverName) && Equals(o.ApproverName, approverName) == false).ToList();
                            source = WorkFlowApprovals.AsQueryable<WorkFlowApprovalListViewModel>();
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            WorkFlowApprovals = WorkFlowApprovals.Where(o => !string.IsNullOrEmpty(o.ApproverName) && o.ApproverName.StartsWith(approverName) == true).ToList();
                            source = WorkFlowApprovals.AsQueryable<WorkFlowApprovalListViewModel>();
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            WorkFlowApprovals = WorkFlowApprovals.Where(o => !string.IsNullOrEmpty(o.ApproverName) && o.ApproverName.EndsWith(approverName) == true).ToList();
                            source = WorkFlowApprovals.AsQueryable<WorkFlowApprovalListViewModel>();
                            break;
                    }
                    break;

                case WorkFlowApprovalFields.AlternateApproverName:
                    string alternateApproverName = Convert.ToString(filterDescriptor.Value);
                    var workFlowApprovalList = source.ToList();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            workFlowApprovalList = workFlowApprovalList.Where(o => !string.IsNullOrEmpty(o.AlternateApproverName) && o.AlternateApproverName.Contains(alternateApproverName)).ToList();
                            source = workFlowApprovalList.AsQueryable<WorkFlowApprovalListViewModel>();
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            workFlowApprovalList = workFlowApprovalList.Where(o => !string.IsNullOrEmpty(o.AlternateApproverName) && o.AlternateApproverName.Contains(alternateApproverName)).ToList();
                            source = workFlowApprovalList.AsQueryable<WorkFlowApprovalListViewModel>();
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            workFlowApprovalList = workFlowApprovalList.Where(o => !string.IsNullOrEmpty(o.AlternateApproverName) && Equals(o.AlternateApproverName, alternateApproverName) == true).ToList();
                            source = workFlowApprovalList.AsQueryable<WorkFlowApprovalListViewModel>();
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            workFlowApprovalList = workFlowApprovalList.Where(o => !string.IsNullOrEmpty(o.AlternateApproverName) && Equals(o.AlternateApproverName, alternateApproverName) == false).ToList();
                            source = workFlowApprovalList.AsQueryable<WorkFlowApprovalListViewModel>();
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            workFlowApprovalList = workFlowApprovalList.Where(o => !string.IsNullOrEmpty(o.AlternateApproverName) && o.AlternateApproverName.StartsWith(alternateApproverName) == true).ToList();
                            source = workFlowApprovalList.AsQueryable<WorkFlowApprovalListViewModel>();
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            workFlowApprovalList = workFlowApprovalList.Where(o => !string.IsNullOrEmpty(o.AlternateApproverName) && o.AlternateApproverName.EndsWith(alternateApproverName) == true).ToList();
                            source = workFlowApprovalList.AsQueryable<WorkFlowApprovalListViewModel>();
                            break;
                    }
                    break;

                case WorkFlowApprovalFields.HierarchyLevel:
                    int levels = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int oldlevel = -1;
                    oldlevel = levels;
                    if (oldlevel != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.HierarchyLevel == levels);
                                break;
                        }
                    break;
            }
            return source;
        }

        public static IQueryable<WorkFlowApprovalListViewModel> ApplyPaging(this IQueryable<WorkFlowApprovalListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<WorkFlowApprovalListViewModel> ApplySorting(this IQueryable<WorkFlowApprovalListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<WorkFlowApprovalListViewModel> AddSortExpression(IQueryable<WorkFlowApprovalListViewModel> data, int sortDirection, string memberName)
        {
            WorkFlowApprovalFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case WorkFlowApprovalFields.ApprovalType:
                        data = data.OrderBy(order => order.ApprovalType);
                        break;
                    case WorkFlowApprovalFields.HierarchyLevel:
                        data = data.OrderBy(order => order.HierarchyLevel);
                        break;
                    case WorkFlowApprovalFields.ApproverName:
                        data = data.OrderBy(order => order.ApproverName);
                        break;
                    case WorkFlowApprovalFields.AlternateApproverName:
                        data = data.OrderBy(order => order.AlternateApproverName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case WorkFlowApprovalFields.ApprovalType:
                        data = data.OrderByDescending(order => order.ApprovalType);
                        break;
                    case WorkFlowApprovalFields.HierarchyLevel:
                        data = data.OrderByDescending(order => order.HierarchyLevel);
                        break;
                    case WorkFlowApprovalFields.ApproverName:
                        data = data.OrderByDescending(order => order.ApproverName);
                        break;
                    case WorkFlowApprovalFields.AlternateApproverName:
                        data = data.OrderByDescending(order => order.AlternateApproverName);
                        break;
                }
            }
            return data;
        }

        private static WorkFlowApprovalFields GetFieldEnum(string FieldValue)
        {
            return (WorkFlowApprovalFields)Enum.Parse(typeof(WorkFlowApprovalFields), FieldValue);
        }
    }
}
