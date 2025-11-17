using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public  class ConfigPaymentTermViewModel:BaseViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Nullable<int> NetDue { get; set; }
    }
    public class ConfigPaymentTermViewModelData
    {
        public List<ConfigPaymentTermViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
