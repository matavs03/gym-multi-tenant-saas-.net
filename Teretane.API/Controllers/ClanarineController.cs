using MediatR;
using Microsoft.AspNetCore.Mvc;
using Teretane.Application.Features.Clanarine.Commands;
using Teretane.Application.Features.Clanarine.Queries;

namespace Teretane.API.Controllers
{
    [ApiController]
    [Route("api/teretane/{teretanaId:int}/clanarine")]
    public class ClanarineController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ClanarineController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int teretanaId, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetAllClanarineQuery(), cancellationToken));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int teretanaId, int id, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetClanarinaByIdQuery(id), cancellationToken));
        }

        [HttpPost]
        public async Task<IActionResult> Create(int teretanaId, CreateClanarinaCommand command, CancellationToken cancellationToken)
        {
            var clanarina = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { teretanaId, id = clanarina.Id }, clanarina);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int teretanaId, int id, UpdateClanarinaCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command with { Id = id }, cancellationToken));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int teretanaId, int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteClanarinaCommand(id), cancellationToken);
            return NoContent();
        }
    }
}
