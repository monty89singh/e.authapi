using e.authapi.Models.DTOs;
using e.authapi.Models.Entities;

namespace e.authapi.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> RegisterAsync(UserRegisterDto dto);
        Task<User> LoginAsync(UserLoginDto dto);
        Task<User> GetByEmailAsync(string email);
        JwtAuthResponseDto GenerateJwtToken(User user);
    }
}