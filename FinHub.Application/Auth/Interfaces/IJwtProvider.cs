using FinHub.Domain.Entities;

namespace FinHub.Application.Auth.Interfaces;

public interface IJwtProvider
{
    string Generate(User user);
}