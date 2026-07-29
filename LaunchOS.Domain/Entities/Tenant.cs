using System;
using System.Collections.Generic;

namespace LaunchOS.Domain.Entities
{
    public class Tenant : BaseEntity
    {
        public string Name { get; set; }
        public string SubscriptionTier { get; set; } = "Free";
        public string SettingsJson { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }
        public int MaxUsers { get; set; } = 1;
        public int MaxProjects { get; set; } = 5;

        public ICollection<User> Users { get; set; }
        public ICollection<Company> Companies { get; set; }
        public ICollection<JobApplication> JobApplications { get; set; }
    }
}