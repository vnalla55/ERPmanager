using Rogue.Common.Enums;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using static Rogue.API.CustomBinding.ItemCodeListCustomBinding;
using static Rogue.API.CustomBinding.AFENumberCustomBinding;
using static Rogue.API.CustomBinding.BidClassCustomBinding;


namespace Rogue.API.CustomBinding
{
    public static class ApprovalsHistorysListCustomBinding
    {
        public enum WorkFlowApprovalFields
        {
            ApprovalType,
            CreatedDate,
            ApproverName,
            ActionTakenDate,
            ApprovedStatus,
        }

        public static IQueryable<ApprovalsHistoryListViewModel> ApplyFiltering(this IQueryable<ApprovalsHistoryListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ApprovalsHistoryListViewModel> ApplyFilter(IQueryable<ApprovalsHistoryListViewModel> source, FilterDescriptorModel filterDescriptor)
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
                            source = WorkFlowApprovals.AsQueryable<ApprovalsHistoryListViewModel>();
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            WorkFlowApprovals = WorkFlowApprovals.Where(o => !string.IsNullOrEmpty(o.ApproverName) && o.ApproverName.Contains(approverName)).ToList();
                            source = WorkFlowApprovals.AsQueryable<ApprovalsHistoryListViewModel>();
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            WorkFlowApprovals = WorkFlowApprovals.Where(o => !string.IsNullOrEmpty(o.ApproverName) && Equals(o.ApproverName, approverName) == true).ToList();
                            source = WorkFlowApprovals.AsQueryable<ApprovalsHistoryListViewModel>();
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            WorkFlowApprovals = WorkFlowApprovals.Where(o => !string.IsNullOrEmpty(o.ApproverName) && Equals(o.ApproverName, approverName) == false).ToList();
                            source = WorkFlowApprovals.AsQueryable<ApprovalsHistoryListViewModel>();
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            WorkFlowApprovals = WorkFlowApprovals.Where(o => !string.IsNullOrEmpty(o.ApproverName) && o.ApproverName.StartsWith(approverName) == true).ToList();
                            source = WorkFlowApprovals.AsQueryable<ApprovalsHistoryListViewModel>();
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            WorkFlowApprovals = WorkFlowApprovals.Where(o => !string.IsNullOrEmpty(o.ApproverName) && o.ApproverName.EndsWith(approverName) == true).ToList();
                            source = WorkFlowApprovals.AsQueryable<ApprovalsHistoryListViewModel>();
                            break;
                    }
                    break;
                case WorkFlowApprovalFields.CreatedDate:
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
                case WorkFlowApprovalFields.ActionTakenDate:
                    DateTime actionTakenDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.ActionTakenDate.Value.Date, actionTakenDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.ActionTakenDate.Value.Date, actionTakenDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ActionTakenDate.Value.Date > actionTakenDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ActionTakenDate.Value.Date >= actionTakenDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ActionTakenDate.Value.Date < actionTakenDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ActionTakenDate.Value.Date <= actionTakenDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ActionTakenDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ActionTakenDate != null);
                            break;
                    }
                    break;
                case WorkFlowApprovalFields.ApprovedStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int afeStatus = -1;
                    afeStatus = status;
                    if (afeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == status);
                                break;
                        }
                    break;
            }
            return source;
        }

        public static IQueryable<ApprovalsHistoryListViewModel> ApplyPaging(this IQueryable<ApprovalsHistoryListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ApprovalsHistoryListViewModel> ApplySorting(this IQueryable<ApprovalsHistoryListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ApprovalsHistoryListViewModel> AddSortExpression(IQueryable<ApprovalsHistoryListViewModel> data, int sortDirection, string memberName)
        {
            WorkFlowApprovalFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case WorkFlowApprovalFields.ApprovalType:
                        data = data.OrderBy(order => order.ApprovalType);
                        break;
                    case WorkFlowApprovalFields.ApproverName:
                        data = data.OrderBy(order => order.ApproverName);
                        break;
                    case WorkFlowApprovalFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                    case WorkFlowApprovalFields.ActionTakenDate:
                        data = data.OrderBy(order => order.ActionTakenDate);
                        break;
                    case WorkFlowApprovalFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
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
                    case WorkFlowApprovalFields.ApproverName:
                        data = data.OrderByDescending(order => order.ApproverName);
                        break;
                    case WorkFlowApprovalFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                    case WorkFlowApprovalFields.ActionTakenDate:
                        data = data.OrderByDescending(order => order.ActionTakenDate);
                        break;
                    case WorkFlowApprovalFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ActionTakenDate);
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
