using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillComCustomerListResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public List<BillComCustomer> response_data { get; set; }
    }

    public class BillComCustomer
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string isActive { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string name { get; set; }
        public string shortName { get; set; }
        public string parentCustomerId { get; set; }
        public string companyName { get; set; }
        public string contactFirstName { get; set; }
        public string contactLastName { get; set; }
        public object accNumber { get; set; }
        public string billAddress1 { get; set; }
        public string billAddress2 { get; set; }
        public string billAddress3 { get; set; }
        public string billAddress4 { get; set; }
        public string billAddressCity { get; set; }
        public string billAddressState { get; set; }
        public string billAddressCountry { get; set; }
        public string billAddressZip { get; set; }
        public string shipAddress1 { get; set; }
        public string shipAddress2 { get; set; }
        public string shipAddress3 { get; set; }
        public string shipAddress4 { get; set; }
        public string shipAddressCity { get; set; }
        public string shipAddressState { get; set; }
        public string shipAddressCountry { get; set; }
        public string shipAddressZip { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string altPhone { get; set; }
        public string fax { get; set; }
        public string description { get; set; }
        public string invoiceCurrency { get; set; }
        public string printAs { get; set; }
        public string mergedIntoId { get; set; }
        public bool hasAuthorizedToCharge { get; set; }
        public string accountType { get; set; }
        public string paymentTermId { get; set; }
        public double balance { get; set; }
        public double availCredit { get; set; }
        public object taxId { get; set; }
        public bool hasBankAccount { get; set; }
        public bool hasNetBankAccount { get; set; }
        public bool hasBankAccountAutoPay { get; set; }
        public bool hasCreditCard { get; set; }
        public bool hasCreditCardAutoPay { get; set; }
        public object defaultDeliveryMethod { get; set; }
        public bool isAutoChargeDismissed { get; set; }
        public bool isTaxLiable { get; set; }
        public string creationSource { get; set; }
        public bool enabledInvoiceFinancing { get; set; }
        public bool hasCustomerCard { get; set; }
        public bool enabledAutoInvoiceFinancing { get; set; }


        public string error_code { get; set; }
        public string error_message { get; set; }
    }


    public class BillComCustomerAddUpdateResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public BillComCustomer response_data { get; set; }
    }

    public class BillComCustomerDeleteResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public BillComCustomer response_data { get; set; }
    }

}
