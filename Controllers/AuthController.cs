using Finly.Dtos;
using Finly.Services;
using Microsoft.AspNetCore.Mvc;

namespace Finly.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController(IAuthService service) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<CreateResponse<Guid>>> Register(CreateUser request)
        {
            var result = await service.RegisterAsync(request);

            return result.Status switch
            {
                CreateStatus.ValidationError => BadRequest(result.Errors),

                CreateStatus.Conflict => Conflict(result.Errors),

                CreateStatus.Success => 
                    StatusCode(
                        StatusCodes.Status201Created,
                        new CreateResponse<Guid>(result.Id!.Value)
                    ),

                _ => throw new InvalidOperationException()
            };
        }
    }
}