using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class CustomerAttachment
    {
        [Key]
        public Guid Id { get; set; }    
        public long CustomerId { get; set; }    
        public string DocumentName { get; set; }    
        public string DocumentPath { get; set; }    
        public string DisplayName { get; set; }    
        public DateTime CreatedDate { get; set; }    
    }
}
