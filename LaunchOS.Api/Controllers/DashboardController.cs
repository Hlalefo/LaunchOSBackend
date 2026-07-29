using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LaunchOS.Infrastructure.Data;

namespace LaunchOS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("metrics")]
        public async Task<IActionResult> GetMetrics()
        {
            var tenantId = GetTenantId();
            var today = DateTime.UtcNow.Date;
            var weekAgo = today.AddDays(-7);

            var applicationsSent = await _context.JobApplications
                .CountAsync(j => j.TenantId == tenantId && j.ApplicationDate >= weekAgo);

            var interviewsBooked = await _context.Interviews
                .CountAsync(i => i.TenantId == tenantId && i.ScheduledDate >= today);

            var tasksDueToday = await _context.JobApplications
                .CountAsync(j => j.TenantId == tenantId && j.NextFollowUp.HasValue && j.NextFollowUp.Value.Date == today);

            var followUps = await _context.JobApplications
                .CountAsync(j => j.TenantId == tenantId && j.NextFollowUp.HasValue && j.NextFollowUp.Value.Date <= today && j.Status != "Rejected");

            var metrics = new
            {
                ApplicationsSent = applicationsSent,
                InterviewsBooked = interviewsBooked,
                PipelineValue = 25000m, // Mock value
                Revenue = 15000m, // Mock value
                Leads = 12, // Mock value
                TasksDueToday = tasksDueToday,
                FollowUps = followUps,
                GithubActivity = 15, // Mock value
                LinkedInGrowth = 5, // Mock value
                WebsiteVisitors = 120 // Mock value
            };

            return Ok(metrics);
        }

        [HttpGet("activities")]
        public async Task<IActionResult> GetActivities()
        {
            var tenantId = GetTenantId();
            var activities = await _context.ActivityLogs
                .Where(a => a.TenantId == tenantId)
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .ToListAsync();

            return Ok(activities);
        }

        private Guid GetTenantId()
        {
            var claim = User.FindFirst("TenantId");
            return claim != null ? Guid.Parse(claim.Value) : Guid.Empty;
        }
    }
}