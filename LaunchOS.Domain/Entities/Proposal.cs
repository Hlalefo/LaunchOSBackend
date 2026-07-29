using System;

namespace LaunchOS.Domain.Entities
{
    public class Proposal : BaseEntity
    {
        public Guid CompanyId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int Version { get; set; } = 1;
        public string Status { get; set; } = "Draft";
        public string PdfUrl { get; set; }
        public decimal? Budget { get; set; }
        public DateTime? SentDate { get; set; }

        public Company Company { get; set; }
    }
}