using Finly.Dtos;

namespace Finly.Services
{
    public interface ITokenService
    {
        LoginResponse GenerateToken(Guid userId);
    }
}