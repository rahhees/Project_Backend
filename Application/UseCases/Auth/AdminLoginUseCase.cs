using Application.DTOs.Auth;
using Application.Interfaces;
using Domain.Entities;

using Domain.Enums;


public class AdminLoginUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public AdminLoginUseCase(
        IUserRepository userRepository,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<AdminLoginResponse> ExecuteAsync(AdminLoginRequest request)
    {
        var admin = await _userRepository.GetByEmailAsync(request.AdminEmail);

        if (admin == null)
            throw new UnauthorizedAccessException("Invalid credentials");

        if (admin.Role != Roles.Admin)
            throw new UnauthorizedAccessException("Not an admin");

        var passwordValid = BCrypt.Net.BCrypt.Verify(
            request.AdminPassword, admin.PasswordHash);

        if (!passwordValid)
            throw new UnauthorizedAccessException("Invalid credentials");

        var token = _jwtService.GenerateAccessToken(admin);

        return new AdminLoginResponse
        {
            AccessToken = token,
            Role = admin.Role.ToString()
        };
    }
}
