using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class TaxMasterViewModel : BaseViewModel
    {
        [Key]
        public Guid TaxId { get; set; }

        public string TaxName { get; set; }
    }

    public class TaxMasterViewModelData
    {
        public List<TaxMasterViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
