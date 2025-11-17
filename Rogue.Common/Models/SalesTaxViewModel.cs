using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class SalesTaxViewModel : BaseViewModel
    {
        public Guid SalesTaxId { get; set; }
        public string SalesTaxName { get; set; }
        public decimal Tax { get; set; }
    }

    public class SalesRViewModelData
    {
        public List<SalesTaxViewModel> Data { get; set; }

        public int Total { get; set; }
    }
}
