using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Commands.User;
using ProjetoAluguel.Application.Queries.User;
using ProjetoAluguel.Controllers.Controllers.Base;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Controllers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : BaseController
    {
        public UserController(IMediator mediator) : base(mediator) { }

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAllUsers()
        {
            var query = new GetAllUsersQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var query = new GetUserByIdQuery { Id = id };
            var User = await _mediator.Send(query);

            if (User == null)
                return NotFound();

            return Ok(User);
        }

        [HttpGet("document/{document}")]
        public async Task<IActionResult> GetUserByDocument(string document)
        { 
            var query = new GetUserByDocumentQuery { Document = document };
            var User = await _mediator.Send(query);

            if (User == null)
                return NotFound();

            return Ok(User);
        }

        [HttpGet("userType/{userType}")]
        public async Task<IActionResult> GetUserByType(UserTypeEnum userType)
        {
            var query = new GetUsersByTypeQuery { UserType = userType };
            var result = await _mediator.Send(query);

            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand user)
        { 
            var UserId = await _mediator.Send(user);

            return Ok(UserId);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserCommand user)
        {
            var result = await _mediator.Send(user);
            if (!result)
                return BadRequest(new { error = "Falha ao atualizar o usuário." });
            return NoContent();
        }
    }
}
