using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using LaunchOS.Application.Interfaces;
using LaunchOS.Infrastructure.Data;
using System;
using System.Threading.Tasks;

namespace LaunchOS.Infrastructure.Services
{
    public class TenantService : ITenantService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDbContext _context;

        public TenantService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        public async Task<Guid> GetCurrentTenantIdAsync()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return Guid.Empty;

            // Try from header
            if (context.Request.Headers.TryGetValue("X-Tenant-ID", out var tenantIdHeader))
            {
                if (Guid.TryParse(tenantIdHeader, out var tenantId))
                    return tenantId;
            }

            // Try from user claims
            var user = context.User;
            if (user != null)
            {
                var claim = user.FindFirst("TenantId");
                if (claim != null && Guid.TryParse(claim.Value, out var tenantId))
                    return tenantId;
            }

            return Guid.Empty;
        }

        public async Task<bool> ValidateTenantAccessAsync(Guid tenantId)
        {
            var currentTenantId = await GetCurrentTenantIdAsync();
            return currentTenantId == tenantId;
        }

        public async Task<TenantSettings> GetTenantSettingsAsync(Guid tenantId)
        {
            var tenant = await _context.Tenants.FindAsync(tenantId);
            if (tenant == null) return new TenantSettings();

            return new TenantSettings
            {
                Theme = "Light",
                MaxUsers = tenant.MaxUsers,
                IsAIAvailable = tenant.SubscriptionTier != "Free",
                IsAutomationAvailable = tenant.SubscriptionTier != "Free"
            };
        }
    }
}