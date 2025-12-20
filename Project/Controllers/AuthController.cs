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

        [HttpPost("Register")]
        public async Task<IActionResult> SignUp([FromBody]RegisterRequest request)
        {
            await _signupUseCase.ExecuteAsync(request);
            return Ok(ApiResponse<string>.Success("Login registered successfully"));
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody]LoginRequest request)
        {
            var result = await _loginUseCase.ExecuteAsync(request);
            return Ok(new { ApiResponse = result, message = "Login Successfull" });
        }

    }
}
