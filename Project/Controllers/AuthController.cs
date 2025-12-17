using Application.DTOs.Auth;
using Application.UseCases.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Project.WebAPI.Controllers
{
    [ApiController]
    [Route("api/Auth")]
    public class AuthController : ControllerBase
    {
        private readonly SignupUseCase _signupUseCase;

        private readonly LoginUseCase _loginUseCase;

        public AuthController(SignupUseCase signupUseCase,LoginUseCase loginUseCase)
        {
            _signupUseCase = signupUseCase;
            _loginUseCase = loginUseCase;
        }

        [HttpPost("register")]
        public async Task<IActionResult> SignUp(SignUpRequest request)
        {
            await _signupUseCase.ExecuteAsync(request);
            return Ok(ApiResponse<string>.Success("User registered successfully"));
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _loginUseCase.ExecuteAsync(request);
            return Ok(ApiResponse<LoginResponse>.Success(result, "Login successful"));
        }

    }
}
