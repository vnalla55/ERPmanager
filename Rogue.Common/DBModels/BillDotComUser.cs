using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class BillDotComUser
    {
        [Key]
        public Guid Id { get; set; }
        public string BillComId { get; set; }
        public string BillComEntity { get; set; }

        public string BillComFirstName { get; set; }

        public string BillComLastName { get; set; }
        public int BillComIsActive { get; set; }
        public string BillComLoginId { get; set; }
        public string BillComProfileId { get; set; }
        public string BillComEmail { get; set; }
        public string BillComTimezoneId { get; set; }
        public string BillComPartnerUserGroupType { get; set; }
        public DateTime BillComCreatedTime { get; set; }
        public DateTime BillComUpdatedTime { get; set; }
    }
}
