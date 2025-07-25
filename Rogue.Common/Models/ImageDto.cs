using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class ImageDto
    {
        public Guid ImageId { get; set; }  // optional, for deletion
        public string Url { get; set; }    // full path to image for display
        public string FileName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
    }

}
