using Finly.Dtos;
using Finly.Errors;
using Finly.Services;
using Microsoft.AspNetCore.Mvc;

namespace Finly.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController(IAuthService service) : ControllerBase
    {
        [HttpPost("register")]
        [ProducesResponseType(typeof(ReadUser), 201)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(ProblemDetails), 409)]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        public async Task<ActionResult<ReadUser>> Register(
            CreateUser request, 
            CancellationToken cancellationToken)
        {
            var result = await service.RegisterAsync(request, cancellationToken);

            return result.Status switch
            {
                CreateStatus.Success when result.Data is not null => 
                    StatusCode(
                        StatusCodes.Status201Created,
                        result.Data
                    ),

                CreateStatus.ValidationError when result.Errors is not null =>
                    CreateValidationError(result.Errors),

                CreateStatus.Conflict when result.ErrorCode == ErrorCodes.EmailAlreadyExists =>
                    Problem(
                        statusCode: StatusCodes.Status409Conflict,
                        title: "Email already exists",
                        detail: "A user with this email already exists.",
                        extensions: new Dictionary<string, object?>
                        {
                            ["code"] = ErrorCodes.EmailAlreadyExists
                        }
                    ),

                _ => throw new InvalidOperationException("Unexpected registration result.")
            };
        }

        private ActionResult CreateValidationError(Dictionary<string, string[]> errors)
        {
            foreach (var (field, messages) in errors)
            {
                foreach (var message in messages)
                {
                    ModelState.AddModelError(field, message);
                }
            }

            return ValidationProblem(ModelState);
        }
    }
}