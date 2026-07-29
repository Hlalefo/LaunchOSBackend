using System;
using System.Threading.Tasks;
using LaunchOS.Domain.Entities;

namespace LaunchOS.Application.Interfaces
{
    public interface IAuthService
    {
        Task<User> AuthenticateAsync(string email, string password);
        Task<User> RegisterAsync(User user, string password);
        Task<string> GenerateJwtTokenAsync(User user);
        Task<bool> ValidateTokenAsync(string token);
    }
}