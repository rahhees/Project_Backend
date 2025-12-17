using Application.DTOs.Auth;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.UseCases.Auth
{
    public class SignupUseCase
    {
        private readonly IUserRepository _repo;

        public SignupUseCase(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<User> ExecuteAsync(SignUpRequest request)
        {
            //if (request.Password != request.ConfirmPassword)
            //    throw new Exception("Passwords do not match");

            if (await _repo.EmailExistsAsync(request.Email))
                throw new Exception("Email already registered");

            // CORRECT BCrypt usage
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User(
                name: request.Name,
                email: request.Email,
                passwordHash: passwordHash,
                role: Roles.User
            );

            await _repo.AddAsync(user);
            return user;
        }
    }
}
