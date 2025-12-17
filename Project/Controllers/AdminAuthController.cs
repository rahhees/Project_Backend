using Application.DTOs.Auth;
using Application.UseCases.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Project.WebAPI.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminAuthController : ControllerBase
    {
        private readonly AdminLoginUseCase _adminLoginUseCase;

        public AdminAuthController(AdminLoginUseCase adminLoginUseCase)
        {
            _adminLoginUseCase = adminLoginUseCase;
        }

        [HttpPost("login")]
        public async Task<IActionResult> AdminLogin(
            [FromBody] AdminLoginRequest request)
        {
            var result = await _adminLoginUseCase.ExecuteAsync(request);
            return Ok(ApiResponse<AdminLoginResponse>.Success(
                result, "Admin login successful"));
        }
    }
}
