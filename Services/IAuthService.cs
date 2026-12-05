using Finly.Dtos;

namespace Finly.Services
{
    public interface IAuthService
    {
        Task<CreateResult<Guid>> RegisterAsync(CreateUser request);
    }
}