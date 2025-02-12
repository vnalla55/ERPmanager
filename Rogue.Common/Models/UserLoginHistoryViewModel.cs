using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class UserLoginHistoryViewModel
    {
        public Guid Id { get; set; }

        public DateTime Timestamp { get; set; }

        public string Email { get; set; }

        public bool IsAuthenticationSuceessful { get; set; }

        public string IPAddress { get; set; }

        public string StrLastLogInTime
        {
            get
            {
                if (Timestamp != null)
                    return Timestamp.ToString(("MMM dd,yyyy hh:mm tt"));
                else
                    return string.Empty;
            }
        }
    }

    public class UserLoginHistoryViewModelData
    {
        public List<UserLoginHistoryViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
