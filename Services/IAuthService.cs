using Finly.Dtos;

namespace Finly.Services
{
    public interface IAuthService
    {
        Task<CreateResult<ReadUser>> RegisterAsync(CreateUser request, CancellationToken cancellationToken);
    }
}