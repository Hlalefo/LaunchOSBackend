using System;
using System.Threading.Tasks;

namespace LaunchOS.Application.Interfaces
{
    public interface ITenantService
    {
        Task<Guid> GetCurrentTenantIdAsync();
        Task<bool> ValidateTenantAccessAsync(Guid tenantId);
        Task<TenantSettings> GetTenantSettingsAsync(Guid tenantId);
    }

    public class TenantSettings
    {
        public string Theme { get; set; } = "Light";
        public int MaxUsers { get; set; } = 1;
        public bool IsAIAvailable { get; set; } = false;
        public bool IsAutomationAvailable { get; set; } = false;
    }
}