using MediatR;
using Microsoft.AspNetCore.Mvc;
using Teretane.Application.Features.Clanovi.Commands;
using Teretane.Application.Features.Clanovi.Queries;

namespace Teretane.API.Controllers
{

    [ApiController]
    [Route("api/teretane/{teretanaId:int}/clanovi")]
    public class ClanoviController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ClanoviController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int teretanaId, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetAllClanoviQuery(), cancellationToken));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int teretanaId, int id, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetClanByIdQuery(id), cancellationToken));
        }

        [HttpPost]
        public async Task<IActionResult> Create(int teretanaId, CreateClanCommand command, CancellationToken cancellationToken)
        {
            var clan = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { teretanaId, id = clan.Id }, clan);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int teretanaId, int id, UpdateClanCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command with { Id = id }, cancellationToken));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int teretanaId, int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteClanCommand(id), cancellationToken);
            return NoContent();
        }
    }
}
