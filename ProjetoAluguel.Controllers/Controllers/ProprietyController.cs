using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Commands.Property;
using ProjetoAluguel.Application.Queries.Property;
using ProjetoAluguel.Controllers.Controllers.Base;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Controllers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProprietyController : BaseController
    {
        public ProprietyController(IMediator mediator) : base(mediator) { }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateProperty([FromBody] CreatePropertyCommand command)
        {
            var propertyId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetProperty), new { id = propertyId }, propertyId);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Property), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProperty(Guid id)
        {
            var query = new GetPropertyByIdQuery { Id = id };
            var property = await _mediator.Send(query);

            if (property == null)
                return NotFound();

            return Ok(property);
        }

        [HttpGet("landlord/{landlordId}")]
        [ProducesResponseType(typeof(List<Property>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPropertiesByLandlord(Guid landlordId)
        {
            var query = new GetPropertiesByLandlordQuery { LandlordId = landlordId };
            var properties = await _mediator.Send(query);
            return Ok(properties);
        }

        // TODO: Refatorar para retornar apenas um imóvel, já que a relação é 1:1
        [HttpGet("contract/{contractId}")]
        [ProducesResponseType(typeof(List<Property>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPropertyByContract(Guid contractId)
        {
            var query = new GetPropertyByContractQuery { ContractId = contractId };
            var property = await _mediator.Send(query);

            if (property == null)
                return NotFound();
            return Ok(property);
        }

        [HttpGet("getAll")]
        [ProducesResponseType(typeof(List<Property>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllProperties()
        {
            var query = new GetAllPropertiesQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPut("update")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> UpdateProperty([FromBody] UpdatePropertyCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result)
                return BadRequest(new { error = "Falha ao atualizar o imóvel." });
            return NoContent();
        }
    }
}
