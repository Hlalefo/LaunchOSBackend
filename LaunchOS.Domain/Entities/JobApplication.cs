using System;
using System.Collections.Generic;

namespace LaunchOS.Domain.Entities
{
    public class JobApplication : BaseEntity
    {
        public string CompanyName { get; set; }
        public string Position { get; set; }
        public string JobDescription { get; set; }
        public string CvVersion { get; set; }
        public string RecruiterName { get; set; }
        public string RecruiterEmail { get; set; }
        public DateTime? ApplicationDate { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public string Status { get; set; } = "Applied";
        public string Notes { get; set; }
        public DateTime? NextFollowUp { get; set; }
        public string ApplicationUrl { get; set; }

        public ICollection<Interview> Interviews { get; set; }
    }
}