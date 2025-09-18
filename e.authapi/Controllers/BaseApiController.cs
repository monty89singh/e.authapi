using Microsoft.AspNetCore.Mvc;

namespace e.authapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult ApiResponse<T>(T data, string message = "Success")
        {
            return Ok(Models.DTOs.ApiResponse<T>.Ok(data, message));
        }

        protected IActionResult ApiError(string message, int statusCode = 400)
        {
            return StatusCode(statusCode, Models.DTOs.ApiResponse<object>.Fail(message));
        }
    }
}