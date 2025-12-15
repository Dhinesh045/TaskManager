using System.Threading.Tasks;
using TaskManager.Application.DTOs;
using TaskManager.Domain.Common;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces
{
    public interface IAuthService
    {
        Task<DataResponse<string>> LoginAsync(LoginDto loginDto);
        Task<DataResponse<User>> RegisterAsync(RegisterDto registerDto);
    }
}
