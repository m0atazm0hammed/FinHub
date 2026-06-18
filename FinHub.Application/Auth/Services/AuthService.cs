using FinHub.Application.Auth.Dtos;
using FinHub.Application.Auth.Interfaces;
using FinHub.Application.Interfaces.Repositories;
using FinHub.Domain.Entities;

namespace FinHub.Application.Auth.Services;

public class AuthService(
    IUnitOfWork unitOfWork,
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtProvider jwtProvider) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var emailExists = await userRepository.EmailExistsAsync(request.Email, cancellationToken);

        if (emailExists)
        {
            throw new ArgumentException($"Email '{request.Email}' is already registered.");
        }

        var passwordHash = passwordHasher.Hash(request.Password);

        var user = new User
        {
            Email = request.Email,
            PasswordHash = passwordHash
        };

        userRepository.Add(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var token = jwtProvider.Generate(user);

        return new AuthResponse
        {
            UserId = user.Id,
            Email = user.Email,
            Token = token
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid email or password credentials.");
        }

        var isPasswordValid = passwordHasher.Verify(request.Password, user.PasswordHash);

        if (!isPasswordValid)
        {
            throw new UnauthorizedAccessException("Invalid email or password credentials.");
        }

        var token = jwtProvider.Generate(user);

        return new AuthResponse
        {
            UserId = user.Id,
            Email = user.Email,
            Token = token
        };
    }
}