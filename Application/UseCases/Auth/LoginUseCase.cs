using Application.DTOs.Auth;
using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Auth
{
    public class LoginUseCase
    {
        private readonly IUserRepository _repo;
        private readonly IJwtService _jwt;


        public LoginUseCase(IUserRepository repo, IJwtService jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<LoginResponse> ExecuteAsync(LoginRequest request)
        {

          
          
            //validate the user 

            var user = await _repo.GetByEmailAsync(request.Email);


            if(user == null)
            {
                throw new UnauthorizedAccessException("Invalid Credentials");
            }
            if (user.IsBlocked)
            {
                throw new UnauthorizedAccessException("Your Account is Blocked. Please Contact Support");
            }

            //validate the password

            bool isCorrectPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!isCorrectPassword)
            {
                throw new Exception("Invalid Credentials");
            }

            //generate the jwt token

            string accessToken = _jwt.GenerateAccessToken(user);

            //generate the refresh token

            string refreshToken = _jwt.GenerateRefreshToken();

            //save referesh token in the user record

            user.SetRefreshToken(refreshToken, DateTime.UtcNow.AddDays(7));

            await _repo.UpdateAsync(user);

            return new LoginResponse
            {
          
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Role = user.Role.ToString()
            };
        }
    }
}
