using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class QuickBookEventNotification
    {
        public List<EventNotification> eventNotifications { get; set; }
    }

    public class DataChangeEvent
    {
        public List<Entity> entities { get; set; }
    }

    public class Entity
    {
        public string id { get; set; }
        public string operation { get; set; }
        public string name { get; set; }
        public DateTime lastUpdated { get; set; }
    }

    public class EventNotification
    {
        public string realmId { get; set; }
        public DataChangeEvent dataChangeEvent { get; set; }
    }
}
