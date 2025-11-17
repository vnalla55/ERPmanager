using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class InvoiceViewModel : BaseViewModel
    {
        public Guid InvoiceId { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime InvoiceDate { get; set; }

        public Nullable<DateTime> OpenTicketDate { get; set; }

        public Nullable<DateTime> OpenInvoiceDate { get; set; }

        public Nullable<DateTime> DueDate { get; set; }

        public string Terms { get; set; }

        public int PaidStatus { get; set; }

        public Nullable<DateTime> PaymentDate { get; set; }

        public decimal SubTotal { get; set; }

        public decimal TotalTax { get; set; }

        public decimal GrandTotal { get; set; }

        public decimal AmountDueTotal { get; set; }

        public List<InvoiceDetailViewModel> InvoiceDetailViewModels { get; set; }

        public CompanyViewModel CompanyViewModel { get; set; }

        public CustomerViewModel CustomerViewModel { get; set; }

        public string OrderedByName { get; set; }

        public string LeaseLocationName { get; set; }

        public string BillingTypeName { get; set; }

        public long CustomerId { get; set; }

        public List<ViewJobTicketDetail> ViewJobTicketDetails { get; set; }

        public InvoiceViewModel()
        {
            InvoiceDetailViewModels = new List<InvoiceDetailViewModel>();
            CompanyViewModel = new CompanyViewModel();
            CustomerViewModel = new CustomerViewModel();
            ViewJobTicketDetails = new List<ViewJobTicketDetail>();
        }
    }

    #region These Models Is View Only
    public class ViewJobTicketDetail
    {
        public Guid JobTicketId { get; set; }

        public string JobTicketNo { get; set; }

        public DateTime JobDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public string CustomerName { get; set; }

        public string OrderedBy { get; set; }  //CreatedBy Name

        public string SupervisorName { get; set; }

        public string ClassName { get; set; }   //JobTicket Class Name

        public string LeaseLocationName { get; set; }

        public string AFENumber { get; set; }

        public string BranchLocation { get; set; }

        public string Gen { get; set; }//TODO: Value Not Known

        public string BillingType { get; set; }

        public decimal LaborTotal { get; set; }  //Emp+contrct Emp Total

        public decimal PerDiemRequestsTotal { get; set; }

        public decimal EquipmentTotal { get; set; }

        public decimal FleetTotal { get; set; }

        public decimal HaulTotal { get; set; }

        public decimal ServiceTotal { get; set; }

        public decimal MaterialTotal { get; set; }

        public decimal InvoiceTotal { get; set; }  //Here Job Ticket total Amount

        public string InvoiceNumber { get; set; }

        public string Description { get; set; }

        public decimal LaborTotalTax { get; set; } //Emp+contrct Emp Total Tax

        public decimal FleetTotalTax { get; set; }

        public decimal EquipmentTotalTax { get; set; }

        public decimal HaulTotalTax { get; set; }

        public decimal ServiceTotalTax { get; set; }

        public decimal MaterialTotalTax { get; set; }

        public decimal JobTicketTotalTax { get; set; }


        public List<ViewJobTicketLabour> ViewJobTicketLabours { get; set; }

        public List<ViewJobTicketPerDiemRequest> ViewJobTicketPerDiemRequests { get; set; }

        public List<ViewJobTicketEquipment> ViewJobTicketEquipments { get; set; }

        public List<ViewJobTicketFleet> ViewJobTicketFleets { get; set; }

        public List<ViewJobTicketHaul> ViewJobTicketHauls { get; set; }

        public List<ViewJobTicketService> ViewJobTicketServicies { get; set; }

        public List<ViewJobTicketMaterial> ViewJobTicketMaterials { get; set; }

        public ViewJobTicketDetail()
        {
            ViewJobTicketLabours = new List<ViewJobTicketLabour>();
            ViewJobTicketPerDiemRequests = new List<ViewJobTicketPerDiemRequest>();
            ViewJobTicketEquipments = new List<ViewJobTicketEquipment>();
            ViewJobTicketFleets = new List<ViewJobTicketFleet>();
            ViewJobTicketHauls = new List<ViewJobTicketHaul>();
            ViewJobTicketServicies = new List<ViewJobTicketService>();
            ViewJobTicketMaterials = new List<ViewJobTicketMaterial>();
        }

    }

    public class ViewJobTicketLabour
    {
        public string EmployeeTitleName { get; set; }

        public string EmployeeName { get; set; }

        public decimal Hours { get; set; }

        public decimal Rate { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal TotalAmount { get; set; }
    }

    public class ViewJobTicketPerDiemRequest
    {
        public string EmployeeName { get; set; }

        public string Date { get; set; }

        public string PerDiemName { get; set; }

        public decimal PerDiemRate { get; set; }

        public decimal BillableRate { get; set; }

        public string UOMName { get; set; }
    }

    public class ViewJobTicketEquipment
    {
        public string Name { get; set; }  //EquipmentName

        public string RateTypeName { get; set; }

        public decimal Quantity { get; set; }

        public decimal Rate { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal TotalAmount { get; set; }
    }

    public class ViewJobTicketFleet
    {
        public string Name { get; set; }  //EquipmentName

        public string RateTypeName { get; set; }

        public decimal Quantity { get; set; }

        public decimal Rate { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal TotalAmount { get; set; }
    }

    public class ViewJobTicketHaul
    {
        public string Name { get; set; }  //EquipmentName

        public string RateTypeName { get; set; }

        public decimal Quantity { get; set; }

        public decimal Rate { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal TotalAmount { get; set; }
    }

    public class ViewJobTicketService
    {
        public string Name { get; set; }  //EquipmentName

        public string RateTypeName { get; set; }

        public decimal Quantity { get; set; }

        public decimal Rate { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal TotalAmount { get; set; }
    }

    public class ViewJobTicketMaterial
    {
        public string Name { get; set; }  //EquipmentName

        public string RateTypeName { get; set; }

        public decimal Quantity { get; set; }

        public decimal Rate { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal TotalAmount { get; set; }
    }

    #endregion



}
