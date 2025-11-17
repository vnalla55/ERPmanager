using System.ComponentModel;

namespace Rogue.Common.Enums
{
    public static class PayrollEnums
    {
        public enum Flag
        {
            Commission = 1,
            Bonus = 2
        }

        public enum WeekDay
        {
            Sunday = 1,
            Monday = 2,
            Tuesday = 3,
            Wednesday = 4,
            Thursday = 5,
            Friday = 6,
            Saturday = 7
        }

        public enum PaySchedulePayFrequency
        {
            [Description("Weekly")]
            Weekly = 1,
            [Description("Bi-Weekly")]
            BiWeekly = 2,
        }
        public enum PayFrequencyType
        {
            Weekly = 1,
            [Description("Bi/Weekly")]
            BiWeekly = 2,
            Monthly = 3
        }
        public enum ExpenseFrequencyType
        {
            Weekly = 1,
            Monthly = 2,
            Annually = 3,
        }

        public enum CommitionFrequency
        {
            Weekly = 1,
            [Description("Bi/Weekly")]
            BiWeekly = 2,
            Monthly = 3,
            Annually = 4
        }

        public enum RegularPayType
        {
            Salary = 1,
            Hourly = 2,
            [Description("Day Rate")]
            DayRate = 3,
            [Description("Hourly Contract")]
            HourlyContract = 4
        }

        public enum CommitionBonusPayType
        {
            [Description("%")]
            Percetage = 1,
            [Description("Flat Rate")]
            FlatRate = 2
        }

        public enum CommitionBonusPayRule
        {
            [Description("Total Invoice Price")]
            TotalInvoicePrice = 1,
            [Description("By Item")]
            ByItem = 2,
            [Description("Profit Margin")]
            ProfitMargin = 3
        }

        public enum CommitionBonusPOorAsset
        {
            PO = 1,
            Asset = 2
        }

        public enum PayRaiseStatus
        {
            Current = 1,
            [Description("Pay Raised")]
            PayRaised = 2
        }

        public enum PTOVacationPayRule
        {
            [Description("Beginning of the year")]
            BeginningOfTheYear = 1,
            [Description("Each pay Period")]
            EachPayPeriod = 2,
            [Description("Hours worked")]
            HoursWorked = 3,
            [Description("Anniversary hire date")]
            AnniversaryHireDate = 4,
            Unlimited = 5
        }

        public enum PayType
        {
            PTOPay = 1,
            VacationPay = 2,
            SickLeavePay = 3
        }

    }
}
