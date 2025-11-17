using System;

namespace Rogue.Common.Models
{
    public class EmployeePerformanceListViewModel
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; } //EmployeeId

        public DateTime DateReviewed { get; set; } //CreatedDate

        public string ReviewedBy { get; set; } //Supervisor Name

        public string ReportsTo { get; set; } //FOR NOW=Supervisor Name

        public decimal PerformanceRating { get; set; }

        public int Status { get; set; }

    }
}
