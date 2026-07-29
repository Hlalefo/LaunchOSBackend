using System;

namespace LaunchOS.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public Guid UserId { get; set; }
        public string Type { get; set; } // Info, Warning, Success, Error
        public string Title { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public string ActionUrl { get; set; }
        public string MetadataJson { get; set; }
        public DateTime? ReadAt { get; set; }

        public User User { get; set; }
    }
}