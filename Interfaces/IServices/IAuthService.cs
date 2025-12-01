using Models.DTOs;

namespace Interfaces.IServices
{
    public interface IAuthService
    {
        Task<Result<string>> RegisterAsync(Register registerDto);
        Task<Result<string>> LoginAsync(Login loginDto);
        Task<Result> SignOut(string userId);
    }
}
