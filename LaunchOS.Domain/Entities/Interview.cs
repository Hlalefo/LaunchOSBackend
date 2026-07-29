using System;

namespace LaunchOS.Domain.Entities
{
    public class Interview : BaseEntity
    {
        public Guid JobApplicationId { get; set; }
        public DateTime ScheduledDate { get; set; }
        public string Type { get; set; } // Phone, Video, In-person
        public string InterviewerName { get; set; }
        public string InterviewerEmail { get; set; }
        public string Status { get; set; } = "Scheduled";
        public string Notes { get; set; }
        public string MeetingLink { get; set; }

        public JobApplication JobApplication { get; set; }
    }
}