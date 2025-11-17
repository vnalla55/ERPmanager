using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class CustomerDataViewModel
    {
        public string AFENumber { get; set; }

        public int CustomerSalesTaxTypeId { get; set; }

        public string CustomerSalesTaxName
        {
            get
            {
                if (CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation)
                    return Common.Helper.CommonMethods.GetEnumDescription<CustomerSalesTaxTypeEnum>((int)CustomerSalesTaxTypeEnum.CustomerLocation);// CustomerSalesTaxTypeEnum.CustomerLocation.ToString();
                else if (CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation)
                    return Common.Helper.CommonMethods.GetEnumDescription<CustomerSalesTaxTypeEnum>((int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation);
                else if (CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
                    return Common.Helper.CommonMethods.GetEnumDescription<CustomerSalesTaxTypeEnum>((int)CustomerSalesTaxTypeEnum.BranchLocation);
                else if (CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
                    return Common.Helper.CommonMethods.GetEnumDescription<CustomerSalesTaxTypeEnum>((int)CustomerSalesTaxTypeEnum.CustomTax);
                else
                    return "";
            }
        }

        public decimal TaxPercentage { get; set; }

        public bool IsCustomTax { get; set; }

        public string CustomTaxName { get; set; }
        public Guid LeaseLocationId { get; set; }

        public Guid? CustomTaxId { get; set; }

        public List<SelectListItem> ListOfLeaseLocation { get; set; }

        public List<SelectListItem> ListOfCustomerForeman { get; set; }

        public CustomerDataViewModel()
        {
            ListOfLeaseLocation = new List<SelectListItem>();
            ListOfCustomerForeman = new List<SelectListItem>();
        }

    }
}
