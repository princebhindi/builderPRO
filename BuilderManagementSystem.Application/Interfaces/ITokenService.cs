using BuilderManagementSystem.Domain.Entities;

namespace BuilderManagementSystem.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
