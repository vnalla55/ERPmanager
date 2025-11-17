namespace Rogue.Common.Models
{
    public class EmailNoticeRecipientsViewModel
    {
        public long Id { get; set; }
        public string Emails { get; set; }
        public string DisplayName { get; set; }
        public string Action { get; set; }


        public string AFEreview { get; set; }
        public string Databasebackup { get; set; }
        public string ExcessiveHours { get; set; }
        public string FieldTicketReview { get; set; }
        public string POArchived { get; set; }
        public string PORequestReview { get; set; }
        public string POUnbilled { get; set; }

        public string ManageVendors { get; set; }
        public string ExpenseManagement { get; set; }
        public string LeaseLocation { get; set; }
        public string POTransferRequests { get; set; }
        public string ItemCodes { get; set; }
        public string BatchBills { get; set; }
        public string POBills { get; set; }
        public string TimeOffRequest { get; set; }
        public string ClockInClockOut { get; set; }
        public string PerDiemSetting { get; set; }
        public string PerDiemRequest { get; set; }
        public string MileageSetting { get; set; }
        public string MileageRequest { get; set; }
        public string DriverManagement { get; set; }
        public string UnitofMeasure { get; set; }
        public string ProjectsQuotes { get; set; }
        public string ChangeOrders { get; set; }
        public string ProjectsQuotesCustomer { get; set; }
        public string ChangeOrdersCustomer { get; set; }

    }
}
