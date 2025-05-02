using Newtonsoft.Json;
using Rogue.Common.Models;
using System.Collections.Generic;
using System;
using System.Linq;

namespace Rogue.API.Helpers
{
    public interface IJobTicketMapper
    {
        JobTicketViewModel MapToJobTicketViewModel(JobTicketViewModelStringContent request);
    }
    public class JobTicketMapper : IJobTicketMapper
    {

        public JobTicketViewModel MapToJobTicketViewModel(JobTicketViewModelStringContent request)
        {
            var jobTicketViewModelRequest = new JobTicketViewModel();

            jobTicketViewModelRequest.JobTicketId = Guid.Parse(request.JobTicketId);
            jobTicketViewModelRequest.JobTicketNo = request.JobTicketNo;
            jobTicketViewModelRequest.JobDate = Convert.ToDateTime(request.JobDate);
            jobTicketViewModelRequest.CustomerId = Convert.ToInt64(request.CustomerId);
            jobTicketViewModelRequest.BillingTypeId = string.IsNullOrEmpty(request.BillingTypeId) ? (Guid?)null : Guid.Parse(request.BillingTypeId);
            jobTicketViewModelRequest.AFENumber = request.AFENumber;
            jobTicketViewModelRequest.SupervisorId = string.IsNullOrEmpty(request.SupervisorId) ? (Guid?)null : Guid.Parse(request.SupervisorId);
            jobTicketViewModelRequest.CustomerForemanId = Guid.Parse(request.CustomerForemanId);
            jobTicketViewModelRequest.JobClassTypeId = string.IsNullOrEmpty(request.JobClassTypeId) ? (Guid?)null : Guid.Parse(request.JobClassTypeId);
            jobTicketViewModelRequest.LeaseLocationId = Guid.Parse(request.LeaseLocationId);
            jobTicketViewModelRequest.ItemClassIdsHeader = request.ItemClassIdsHeader;
            jobTicketViewModelRequest.ItemClassIds = jobTicketViewModelRequest.GetItemclassIdsByItemClassIdsHeader();
            jobTicketViewModelRequest.BranchLocationId = Convert.ToInt64(request.BranchLocationId);
            jobTicketViewModelRequest.Description = request.Description;
            jobTicketViewModelRequest.ApprovedBy = request.ApprovedBy;
            jobTicketViewModelRequest.ApprovedStatus = Convert.ToInt32(request.ApprovedStatus);
            jobTicketViewModelRequest.RejectReason = request.RejectReason;
            jobTicketViewModelRequest.ContractEmployeeTotalAmount = Convert.ToDecimal(request.ContractEmployeeTotalAmount);
            jobTicketViewModelRequest.EmployeeDetailTotalAmount = Convert.ToDecimal(request.EmployeeDetailTotalAmount);
            jobTicketViewModelRequest.FleetDetailTotalAmount = Convert.ToDecimal(request.FleetDetailTotalAmount);
            jobTicketViewModelRequest.EquipmentsDetailTotalAmount = Convert.ToDecimal(request.EquipmentsDetailTotalAmount);
            jobTicketViewModelRequest.HaulDetailTotalAmount = Convert.ToDecimal(request.HaulDetailTotalAmount);
            jobTicketViewModelRequest.ServiceDetailTotalAmount = Convert.ToDecimal(request.ServiceDetailTotalAmount);
            jobTicketViewModelRequest.MaterialDetailTotalAmount = Convert.ToDecimal(request.MaterialDetailTotalAmount);


            jobTicketViewModelRequest.JobTicketFleetDetailViewModels = JsonConvert.DeserializeObject<List<JobTicketFleetDetailViewModel>>(request.JobTicketFleetDetailViewModels);
            jobTicketViewModelRequest.JobTicketEquipmentsDetailViewModels = JsonConvert.DeserializeObject<List<JobTicketEquipmentsDetailViewModel>>(request.JobTicketEquipmentsDetailViewModels);
            jobTicketViewModelRequest.JobTicketHaulDetailViewModels = JsonConvert.DeserializeObject<List<JobTicketHaulDetailViewModel>>(request.JobTicketHaulDetailViewModels);
            jobTicketViewModelRequest.JobTicketServiceDetailViewModels = JsonConvert.DeserializeObject<List<JobTicketServiceDetailViewModel>>(request.JobTicketServiceDetailViewModels);
            jobTicketViewModelRequest.JobTicketMaterialDetailViewModels = JsonConvert.DeserializeObject<List<JobTicketMaterialDetailViewModel>>(request.JobTicketMaterialDetailViewModels);
            jobTicketViewModelRequest.JobTicketEmployeeDetailViewModels = JsonConvert.DeserializeObject<List<JobTicketEmployeeDetailViewModel>>(request.JobTicketEmployeeDetailViewModels);
            jobTicketViewModelRequest.JobTicketDocumentsViewModels = request.JobTicketDocumentsViewModels;

            jobTicketViewModelRequest.FleetPOListIds = jobTicketViewModelRequest.JobTicketFleetDetailViewModels.Where(x => x.PurchaseOrderId != Guid.Empty && x.IsAsset == false).Select(r => r.PurchaseOrderId.ToString()).Distinct().ToList();
            jobTicketViewModelRequest.EquipmentsPOListIds = jobTicketViewModelRequest.JobTicketEquipmentsDetailViewModels.Where(x => x.PurchaseOrderId != Guid.Empty && x.IsAsset == false).Select(r => r.PurchaseOrderId.ToString()).Distinct().ToList();
            jobTicketViewModelRequest.HaulPOListIds = jobTicketViewModelRequest.JobTicketHaulDetailViewModels.Where(x => x.PurchaseOrderId != Guid.Empty && x.IsAsset == false).Select(r => r.PurchaseOrderId.ToString()).Distinct().ToList();
            jobTicketViewModelRequest.ServicesPOListIds = jobTicketViewModelRequest.JobTicketServiceDetailViewModels.Where(x => x.PurchaseOrderId != Guid.Empty && x.IsAsset == false).Select(r => r.PurchaseOrderId.ToString()).Distinct().ToList();
            jobTicketViewModelRequest.MaterialPOListIds = jobTicketViewModelRequest.JobTicketMaterialDetailViewModels.Where(x => x.PurchaseOrderId != Guid.Empty && x.IsAsset == false).Select(r => r.PurchaseOrderId.ToString()).Distinct().ToList();

            return jobTicketViewModelRequest;
        }
    }

}
