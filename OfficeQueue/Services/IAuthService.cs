using OfficeQueue.DTOs;

namespace OfficeQueue.Services
{ 
    public interface IAuthService
    {
        Task<LoginResult> LoginAsync(LoginDto dto);
        Task LogoutAsync();
    }
}
