using e.authapi.Models.DTOs;
using e.authapi.Models.Entities;
using e.authapi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace e.authapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseApiController
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            try
            {
                var user = await _userService.RegisterAsync(dto);
                return ApiResponse(user, "Registration successful");
            }
            catch (Exception ex)
            {
                return ApiError(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            try
            {
                var user = await _userService.LoginAsync(dto);
                var jwt = _userService.GenerateJwtToken(user);
                return ApiResponse(jwt, "Login successful");
            }
            catch (Exception ex)
            {
                return ApiError(ex.Message);
            }
        }
    }
}