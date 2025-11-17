using System.ComponentModel;

namespace Rogue.Common.Enums
{
    public enum IncomeExpenseEnum : int
    {
        [Description("Income")]
        Income = 1,
        [Description("Expense")]
        Expense = 2,
    }
}
