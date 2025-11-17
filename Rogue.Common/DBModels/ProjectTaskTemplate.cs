using System;

namespace Rogue.Common.DBModels
{
    public class ProjectTaskTemplate
    {
        public Guid Id { get; set; }

        public Guid ProjectId { get; set; }

        public string TemplateName { get; set; }
    }
}
