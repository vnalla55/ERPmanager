using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.DBModels
{
    public partial class Setting
    {
        public long SettingId { get; set; }
        public string SettingOption { get; set; }
        public string DisplayLabel { get; set; }
        public string Value { get; set; }
    }
}

