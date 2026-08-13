using MediatR;
using Microsoft.AspNetCore.Mvc;
using Teretane.Application.Features.Treninzi.Commands;
using Teretane.Application.Features.Treninzi.Queries;

namespace Teretane.API.Controllers
{
    [ApiController]
    [Route("api/teretane/{teretanaId:int}/treninzi")]
    public class TreninziController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TreninziController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int teretanaId, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetAllTreninziQuery(), cancellationToken));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int teretanaId, int id, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetTreningByIdQuery(id), cancellationToken));
        }

        [HttpPost]
        public async Task<IActionResult> Create(int teretanaId, CreateTreningCommand command, CancellationToken cancellationToken)
        {
            var trening = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { teretanaId, id = trening.Id }, trening);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int teretanaId, int id, UpdateTreningCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command with { Id = id }, cancellationToken));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int teretanaId, int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteTreningCommand(id), cancellationToken);
            return NoContent();
        }
    }
}
