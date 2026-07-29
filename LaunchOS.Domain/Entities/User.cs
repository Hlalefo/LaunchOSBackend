using System;
using System.Collections.Generic;

namespace LaunchOS.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } = "User";
        public string ProfilePicture { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Notification> Notifications { get; set; }
        public ICollection<ActivityLog> ActivityLogs { get; set; }
    }
}
