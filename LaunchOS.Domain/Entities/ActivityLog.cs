using System;

namespace LaunchOS.Domain.Entities
{
    public class ActivityLog : BaseEntity
    {
        public Guid UserId { get; set; }
        public string Action { get; set; }
        public string EntityType { get; set; }
        public string EntityId { get; set; }
        public string DetailsJson { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }

        public User User { get; set; }
    }
}