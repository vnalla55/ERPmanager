using Rogue.Common.DBModels;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class FieldTicketInvoiceModel
    {
        public string JobTicketNo { get; set; }
        public DateTime JobDate { get; set; }
        public string Customer { get; set; }
        public string OrderBy { get; set; }
        public string Supervisor { get; set; }
        public string ClassName { get; set; }
        public string Lease { get; set; }
        public string AFE { get; set; }
        public string YardLocation { get; set; }
        public string Gen { get; set; }
        public string BillingType { get; set; }
        public string InvocieNo { get; set; }
        public string Description { get; set; }

        public List<Labor> ListOfLabor { get; set; }
        public List<Equipment> ListOfEquipment { get; set; }
        public List<Equipment> ListOfFleet { get; set; }
        public List<Equipment> ListOfHaul { get; set; }
        public List<Equipment> ListOfService { get; set; }
        public List<Equipment> ListOfMaterial { get; set; }
        public List<JobTicketDocuments> ListOfJobTicketDocument { get; set; }
        public FieldTicketInvoiceModel()
        {
            ListOfLabor = new List<Labor>();
            ListOfEquipment = new List<Equipment>();
            ListOfFleet = new List<Equipment>();
            ListOfHaul = new List<Equipment>();
            ListOfService = new List<Equipment>();
            ListOfMaterial = new List<Equipment>();
            ListOfJobTicketDocument = new List<JobTicketDocuments>();
        }
    }

    public class Labor
    {
        public string Title { get; set; }
        public string Name { get; set; }
        public decimal Hours { get; set; }
        public decimal Rate { get; set; }
        public decimal Total { get; set; }

    }

    public class Equipment
    {
        public string Name { get; set; }
        public string RateType { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal Total { get; set; }

    }
}
