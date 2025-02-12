using System.ComponentModel;

namespace Rogue.Common.Enums
{
    public enum TimeOffReason
    {
        [Description("PTO (Paid)")]
        PTO = 1,
        [Description("Vacation (Paid)")]
        Vacation = 2,
        [Description("Sick Leave (Paid)")]
        SickLeave = 3,
        [Description("Personal Leave (Unpaid)")]
        PersonalLeave = 4,
        [Description("Funeral / Bereavement Leave (Unpaid)")]
        FuneralLeave = 5,
        [Description("Jury Duty (Unpaid)")]
        JuryDuty = 6,
        [Description("Family Reasons (Unpaid)")]
        FamilyReasons = 7,
        [Description("Medical Leave (Unpaid)")]
        MedicalLeave = 8,
        [Description("To Vote (Unpaid)")]
        ToVote = 9,
        [Description("Other (Unpaid)")]
        Other = 10,
    }
}
