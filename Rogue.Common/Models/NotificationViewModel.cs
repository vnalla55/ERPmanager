using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.Models
{
    public class NotificationViewModel
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string Title { get; set; }

        public string Message { get; set; }

        public string MessageHtml { get; set; }

        public Nullable<int> Type { get; set; }

        public string TypeId { get; set; }

        public bool IsRead { get; set; }

        public Nullable<DateTime> ReadDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public int Status { get; set; }
    }

    public class NotificationViewModelData
    {
        public List<NotificationViewModel> Data { get; set; }
        public int Total { get; set; }  //Unread Count
    }
}
