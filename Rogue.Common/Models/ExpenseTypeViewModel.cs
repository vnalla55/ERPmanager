using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ExpenseTypeViewModel : BaseViewModel
    {
        public long ExpenseTypeId { get; set; }

        public string ExpenseTypeName { get; set; }
    }

    public class ExpenseTypeViewModelData
    {
        public List<ExpenseTypeViewModel> Data { get; set; }

        public int Total { get; set; }
    }
}
