using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using MiMicroservicio.Back.Application.Commands.Users;

namespace MiMicroservicio.Back.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
        {
            // Le pasamos el comando a MediatR. Él va a buscar automáticamente a su CreateUserCommandHandler
            var newUserId = await _mediator.Send(command);

            // Devolvemos un 201 Created con el ID
            return Created("", new { Id = newUserId });
        }
    }
}