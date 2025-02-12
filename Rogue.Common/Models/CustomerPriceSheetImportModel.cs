using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class CustomerPriceSheetImportModel
    {
        public long customerId { get; set; }
        public Guid customerPriceSheetId { get; set; }
        public List<CustomerPriceSheetDetailListViewModel> customerPriceSheetList { get; set; }
    }
}
