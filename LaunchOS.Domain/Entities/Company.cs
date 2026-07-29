using System;
using System.Collections.Generic;

namespace LaunchOS.Domain.Entities
{
    public class Company : BaseEntity
    {
        public string Name { get; set; }
        public string Industry { get; set; }
        public string Website { get; set; }
        public string LinkedInUrl { get; set; }
        public string Size { get; set; }
        public string Status { get; set; } = "Lead";
        public string Notes { get; set; }

        public ICollection<Contact> Contacts { get; set; }
        public ICollection<PipelineEntry> PipelineEntries { get; set; }
        public ICollection<Proposal> Proposals { get; set; }
    }
}