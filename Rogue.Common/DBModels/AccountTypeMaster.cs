using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class AccountTypeMaster
    {
        [Key]
        public Guid AccountTypeId { get; set; }

        public string AccountTypeName { get; set; }

        public Nullable<int> IncomeTypeOrExpenseType { get; set; }

        public bool IsSubType { get; set; }

        public Nullable<Guid> ParentAccountTypeId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
        public string AccountSystemName { get; set; }

        public string BillComId { get; set; }
        
    }
}
