using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class EmployeeModel
    {
        public Guid ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string SupervisorName { get; set; }
        public int Status { get; set; }
    }

    public class EmployeeModelData
    {
        public List<EmployeeModel> Data { get; set; }
        public int Total { get; set; }
    }
}
