using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LaunchOS.Application.Interfaces
{
    public interface IAIService
    {
        Task<string> GenerateProposalAsync(ProposalRequest request);
        Task<string> DraftEmailAsync(EmailDraftRequest request);
        Task<MeetingSummary> SummarizeMeetingAsync(string meetingNotes);
        Task<List<Recommendation>> GetDailyRecommendationsAsync(Guid userId);
        Task<float> ScoreJobMatchAsync(JobMatchRequest request);
        Task<string> ChatAsync(string query, Dictionary<string, object> context);
    }

    public class ProposalRequest
    {
        public string CompanyName { get; set; }
        public string Position { get; set; }
        public List<string> Requirements { get; set; }
        public string UserExperience { get; set; }
        public decimal? Budget { get; set; }
        public DateTime? StartDate { get; set; }
    }

    public class EmailDraftRequest
    {
        public string Type { get; set; }
        public string CompanyName { get; set; }
        public string ContactName { get; set; }
        public string Context { get; set; }
        public string Tone { get; set; } = "Professional";
    }

    public class MeetingSummary
    {
        public string Summary { get; set; }
        public List<string> KeyPoints { get; set; }
        public List<string> ActionItems { get; set; }
        public List<string> Decisions { get; set; }
        public string NextSteps { get; set; }
    }

    public class Recommendation
    {
        public string Type { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Action { get; set; }
        public int Priority { get; set; }
        public Dictionary<string, object> Metadata { get; set; }
    }

    public class JobMatchRequest
    {
        public string JobDescription { get; set; }
        public string UserProfile { get; set; }
        public List<string> UserSkills { get; set; }
        public int UserExperience { get; set; }
    }
}