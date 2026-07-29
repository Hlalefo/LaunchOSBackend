using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LaunchOS.Domain.Entities;
using LaunchOS.Infrastructure.Data;

namespace LaunchOS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class JobApplicationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public JobApplicationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetJobApplications()
        {
            var tenantId = GetTenantId();
            var applications = await _context.JobApplications
                .Where(j => j.TenantId == tenantId)
                .Include(j => j.Interviews)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
            return Ok(applications);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetJobApplication(Guid id)
        {
            var tenantId = GetTenantId();
            var application = await _context.JobApplications
                .FirstOrDefaultAsync(j => j.Id == id && j.TenantId == tenantId);

            if (application == null)
                return NotFound();

            return Ok(application);
        }

        [HttpPost]
        public async Task<IActionResult> CreateJobApplication([FromBody] JobApplication application)
        {
            application.TenantId = GetTenantId();
            application.CreatedAt = DateTime.UtcNow;

            if (!application.ApplicationDate.HasValue)
                application.ApplicationDate = DateTime.UtcNow;

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetJobApplication), new { id = application.Id }, application);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateJobApplication(Guid id, [FromBody] JobApplication application)
        {
            var tenantId = GetTenantId();
            var existing = await _context.JobApplications
                .FirstOrDefaultAsync(j => j.Id == id && j.TenantId == tenantId);

            if (existing == null)
                return NotFound();

            existing.CompanyName = application.CompanyName;
            existing.Position = application.Position;
            existing.JobDescription = application.JobDescription;
            existing.CvVersion = application.CvVersion;
            existing.RecruiterName = application.RecruiterName;
            existing.RecruiterEmail = application.RecruiterEmail;
            existing.SalaryMin = application.SalaryMin;
            existing.SalaryMax = application.SalaryMax;
            existing.Status = application.Status;
            existing.Notes = application.Notes;
            existing.NextFollowUp = application.NextFollowUp;
            existing.ApplicationUrl = application.ApplicationUrl;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJobApplication(Guid id)
        {
            var tenantId = GetTenantId();
            var application = await _context.JobApplications
                .FirstOrDefaultAsync(j => j.Id == id && j.TenantId == tenantId);

            if (application == null)
                return NotFound();

            application.IsDeleted = true;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private Guid GetTenantId()
        {
            var claim = User.FindFirst("TenantId");
            return claim != null ? Guid.Parse(claim.Value) : Guid.Empty;
        }
    }
}