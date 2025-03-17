using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class JobClassTypeGLCodeMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid JobClassTypeId { get; set; }

        public Guid EquipmentGLCodeId { get; set; }
    }
}
