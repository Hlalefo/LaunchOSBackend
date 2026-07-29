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
    public class CompaniesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CompaniesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanies()
        {
            var tenantId = GetTenantId();
            var companies = await _context.Companies
                .Where(c => c.TenantId == tenantId)
                .Include(c => c.Contacts)
                .ToListAsync();
            return Ok(companies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompany(Guid id)
        {
            var tenantId = GetTenantId();
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);

            if (company == null)
                return NotFound();

            return Ok(company);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompany([FromBody] Company company)
        {
            company.TenantId = GetTenantId();
            company.CreatedAt = DateTime.UtcNow;

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCompany), new { id = company.Id }, company);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCompany(Guid id, [FromBody] Company company)
        {
            var tenantId = GetTenantId();
            var existing = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);

            if (existing == null)
                return NotFound();

            existing.Name = company.Name;
            existing.Industry = company.Industry;
            existing.Website = company.Website;
            existing.LinkedInUrl = company.LinkedInUrl;
            existing.Size = company.Size;
            existing.Status = company.Status;
            existing.Notes = company.Notes;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompany(Guid id)
        {
            var tenantId = GetTenantId();
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);

            if (company == null)
                return NotFound();

            company.IsDeleted = true;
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