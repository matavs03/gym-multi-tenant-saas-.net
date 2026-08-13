using MediatR;
using Microsoft.AspNetCore.Mvc;
using Teretane.Application.Features.Teretane.Commands;
using Teretane.Application.Features.Teretane.Queries;

namespace Teretane.API.Controllers
{
    [ApiController]
    [Route("api/teretane")]
    public class TeretaneController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TeretaneController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetAllTeretaneQuery(), cancellationToken));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetTeretanaByIdQuery(id), cancellationToken));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTeretanaCommand command, CancellationToken cancellationToken)
        {
            var teretana = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = teretana.Id }, teretana);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateTeretanaCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command with { Id = id }, cancellationToken));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteTeretanaCommand(id), cancellationToken);
            return NoContent();
        }
    }
}
