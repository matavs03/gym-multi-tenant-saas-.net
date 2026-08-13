using MediatR;
using Microsoft.AspNetCore.Mvc;
using Teretane.Application.Features.TipoviClanarina.Commands;
using Teretane.Application.Features.TipoviClanarina.Queries;

namespace Teretane.API.Controllers
{
    [ApiController]
    [Route("api/teretane/{teretanaId:int}/tipovi-clanarina")]
    public class TipoviClanarinaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TipoviClanarinaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int teretanaId, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetAllTipoviClanarinaQuery(), cancellationToken));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int teretanaId, int id, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetTipClanarineByIdQuery(id), cancellationToken));
        }

        [HttpPost]
        public async Task<IActionResult> Create(int teretanaId, CreateTipClanarineCommand command, CancellationToken cancellationToken)
        {
            var tipClanarine = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { teretanaId, id = tipClanarine.Id }, tipClanarine);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int teretanaId, int id, UpdateTipClanarineCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command with { Id = id }, cancellationToken));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int teretanaId, int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteTipClanarineCommand(id), cancellationToken);
            return NoContent();
        }
    }
}
