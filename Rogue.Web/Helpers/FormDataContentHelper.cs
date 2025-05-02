using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Rogue.Common.Models;
using System.IO;
using System;
using System.Net.Http.Headers;

namespace Rogue.Web.Helpers
{
    using System.Net.Http;

    public interface IFormDataContentHelper
    {
        void AddStringContent(MultipartFormDataContent content, string key, object value);
        void AddJsonContent(MultipartFormDataContent content, string key, object value);
        void AddDocumentContent(MultipartFormDataContent content, JobTicketDocumentsViewModel doc, int index);
        MultipartFormDataContent JobTicketMapper(JobTicketViewModel request);
    }

    public class FormDataContentHelper : IFormDataContentHelper
    {
        private byte[] GetFileBytes(IFormFile file)
        {
            Stream sr = file.OpenReadStream();
            BinaryReader br = new BinaryReader(sr);
            return br.ReadBytes((Int32)sr.Length);
        }
        public MultipartFormDataContent JobTicketMapper(JobTicketViewModel request)
        {
            var multiContent = new MultipartFormDataContent();

            AddStringContent(multiContent, "AFENumber", request.AFENumber);
            AddStringContent(multiContent, "ApprovedBy", request.ApprovedBy);
            AddStringContent(multiContent, "ApprovedStatus", request.ApprovedStatus);
            AddStringContent(multiContent, "BillingTypeId", request.BillingTypeId);
            AddStringContent(multiContent, "BranchLocationId", request.BranchLocationId);
            AddStringContent(multiContent, "ChangeOrderId", request.ChangeOrderId);
            AddStringContent(multiContent, "ContractEmployeeTotalAmount", request.ContractEmployeeTotalAmount);
            AddStringContent(multiContent, "CreatedBy", request.CreatedBy);
            AddStringContent(multiContent, "CreatedDate", request.CreatedDate.ToString("yyyy-MM-dd"));
            AddStringContent(multiContent, "CustomTaxRatesId", request.CustomTaxRatesId);
            AddStringContent(multiContent, "CustomerForemanId", request.CustomerForemanId);
            AddStringContent(multiContent, "CustomerId", request.CustomerId);
            AddStringContent(multiContent, "CustomerSalesTaxTypeId", request.CustomerSalesTaxTypeId);
            AddStringContent(multiContent, "Description", request.Description);
            AddStringContent(multiContent, "EmployeeDetailTotalAmount", request.EmployeeDetailTotalAmount);
            AddStringContent(multiContent, "EquipmentsDetailTotalAmount", request.EquipmentsDetailTotalAmount);
            AddStringContent(multiContent, "FleetDetailTotalAmount", request.FleetDetailTotalAmount);
            AddStringContent(multiContent, "HaulDetailTotalAmount", request.HaulDetailTotalAmount);
            AddStringContent(multiContent, "IsSaveAsDraft", request.IsSaveAsDraft);
            AddStringContent(multiContent, "IsViewOnly", request.IsViewOnly);
            AddStringContent(multiContent, "ItemClassId", request.ItemClassId);
            AddStringContent(multiContent, "ItemClassIdsHeader", string.Join(",", request.ItemClassIds));
            AddStringContent(multiContent, "JobClassTypeId", request.JobClassTypeId);
            AddStringContent(multiContent, "JobDate", request.JobDate.ToString("yyyy-MM-dd"));
            AddStringContent(multiContent, "JobTicketId", request.JobTicketId);
            AddStringContent(multiContent, "JobTicketNo", request.JobTicketNo);
            AddStringContent(multiContent, "LeaseLocationId", request.LeaseLocationId);
            AddStringContent(multiContent, "MaterialDetailTotalAmount", request.MaterialDetailTotalAmount);
            AddStringContent(multiContent, "TaxPercentage", request.TaxPercentage);
            AddStringContent(multiContent, "TotalJobTicketAmount", request.TotalJobTicketAmount);
            AddStringContent(multiContent, "PreviousRecordId", request.PreviousRecordId);
            AddStringContent(multiContent, "NextRecordId", request.NextRecordId);
            AddStringContent(multiContent, "ProjectBidClassId", request.ProjectBidClassId);
            AddStringContent(multiContent, "ProjectBidItemId", request.ProjectBidItemId);
            AddStringContent(multiContent, "ProjectId", request.ProjectId);
            AddStringContent(multiContent, "SupervisorId", request.SupervisorId);
            AddStringContent(multiContent, "UpdatedBy", request.UpdatedBy);
            AddStringContent(multiContent, "UpdatedDate", request.UpdatedDate?.ToString("yyyy-MM-dd"));

            AddJsonContent(multiContent, "EquipmentsPOListIds", request.EquipmentsPOListIds);
            AddJsonContent(multiContent, "FleetPOListIds", request.FleetPOListIds);
            AddJsonContent(multiContent, "HaulPOListIds", request.HaulPOListIds);
            AddJsonContent(multiContent, "MaterialPOListIds", request.MaterialPOListIds);
            AddJsonContent(multiContent, "ServicesPOListIds", request.ServicesPOListIds);
            AddJsonContent(multiContent, "FillPurchaseOrderNo", request.FillPurchaseOrderNo);

            AddJsonContent(multiContent, "JobTicketEmployeeDetailViewModels", request.JobTicketEmployeeDetailViewModels);
            AddJsonContent(multiContent, "JobTicketEquipmentsDetailViewModels", request.JobTicketEquipmentsDetailViewModels);
            AddJsonContent(multiContent, "JobTicketFleetDetailViewModels", request.JobTicketFleetDetailViewModels);
            AddJsonContent(multiContent, "JobTicketHaulDetailViewModels", request.JobTicketHaulDetailViewModels);
            AddJsonContent(multiContent, "JobTicketHistoryViewModels", request.JobTicketHistoryViewModels);
            AddJsonContent(multiContent, "JobTicketMaterialDetailViewModels", request.JobTicketMaterialDetailViewModels);
            AddJsonContent(multiContent, "JobTicketServiceDetailViewModels", request.JobTicketServiceDetailViewModels);

            AddJsonContent(multiContent, "ListChangeOrderRequest", request.ListChangeOrderRequest);
            AddJsonContent(multiContent, "ListOfBilingType", request.ListOfBilingType);
            AddJsonContent(multiContent, "ListOfBranchLocation", request.ListOfBranchLocation);
            AddJsonContent(multiContent, "ListOfClass", request.ListOfClass);
            AddJsonContent(multiContent, "ListOfCustomTaxRates", request.ListOfCustomTaxRates);
            AddJsonContent(multiContent, "ListOfCustomer", request.ListOfCustomer);
            AddJsonContent(multiContent, "ListOfCustomerForeman", request.ListOfCustomerForeman);
            AddJsonContent(multiContent, "ListOfJobClassType", request.ListOfJobClassType);
            AddJsonContent(multiContent, "ListOfLeaselocations", request.ListOfLeaselocations);
            AddJsonContent(multiContent, "ListOfPONumbers", request.ListOfPONumbers);
            AddJsonContent(multiContent, "ListOfProjectBidClass", request.ListOfProjectBidClass);
            AddJsonContent(multiContent, "ListOfProjectBidItems", request.ListOfProjectBidItems);
            AddJsonContent(multiContent, "ListOfProjects", request.ListOfProjects);
            AddJsonContent(multiContent, "ListOfSupervisor", request.ListOfSupervisor);
            if (request.JobTicketDocumentsViewModels != null)
            {
                for (int i = 0; i < request.JobTicketDocumentsViewModels.Count; i++)
                {
                    AddDocumentContent(multiContent, request.JobTicketDocumentsViewModels[i], i);
                }
            }

            return multiContent;
        }
        public void AddStringContent(MultipartFormDataContent content, string key, object value)
        {
            content.Add(new StringContent(value?.ToString() ?? string.Empty), key);
        }

        public void AddJsonContent(MultipartFormDataContent content, string key, object value)
        {
            content.Add(new StringContent(JsonConvert.SerializeObject(value ?? new object())), key);
        }

        public void AddDocumentContent(MultipartFormDataContent content, JobTicketDocumentsViewModel doc, int index)
        {
            string prefix = $"JobTicketDocumentsViewModels[{index}]";

            if (doc.file != null)
            {
                var fileBytes = GetFileBytes(doc.file);
                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data");
                content.Add(fileContent, $"{prefix}.file", doc.file.FileName);
                content.Add(new StringContent(""), $"{prefix}.FileName");
            }
            else
            {
                AddStringContent(content, $"{prefix}.DocumentId", doc.DocumentId);
                AddStringContent(content, $"{prefix}.FileName", doc.FileName);
            }

            AddStringContent(content, $"{prefix}.Latitude", doc.Latitude);
            AddStringContent(content, $"{prefix}.Longitude", doc.Longitude);
        }
    }
}
