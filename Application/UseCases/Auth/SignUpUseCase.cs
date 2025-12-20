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

        public async Task<User> ExecuteAsync(RegisterRequest request)
        {
            if (request.Email.Contains("example@gmail.com") || request.Email == "user@gmail.com")
                throw new UnauthorizedAccessException("This is a Demo Account and Cannot be Used for Login");

            if (request.Password != request.ConfirmPassword)
                throw new Exception("Passwords do not match");

            if (await _repo.EmailExistsAsync(request.Email))
                throw new Exception("Email already registered");

            // CORRECT BCrypt usage
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User(
                firstName: request.FirstName,
                lastName: request.LastName,
                email: request.Email,
                passwordHash: passwordHash,
                role: Roles.User
            );

            await _repo.AddAsync(user);
            return user;
        }
    }
}
