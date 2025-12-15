using System.Threading.Tasks;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Common;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services
{
    public class AuthService : IAuthService
    {
        public Task<DataResponse<string>> LoginAsync(LoginDto loginDto)
        {
            return Task.FromResult(new DataResponse<string>());
        }

        public Task<DataResponse<User>> RegisterAsync(RegisterDto registerDto)
        {
             return Task.FromResult(new DataResponse<User>());
        }
    }
}
