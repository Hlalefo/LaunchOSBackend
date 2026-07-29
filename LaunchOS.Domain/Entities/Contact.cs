using System;

namespace LaunchOS.Domain.Entities
{
    public class Contact : BaseEntity
    {
        public Guid CompanyId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string LinkedInUrl { get; set; }
        public string Role { get; set; }
        public bool IsDecisionMaker { get; set; }
        public string Notes { get; set; }

        public Company Company { get; set; }
    }
}