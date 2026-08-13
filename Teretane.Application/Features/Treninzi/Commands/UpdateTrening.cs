using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.Treninzi.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Treninzi.Commands
{
    public record UpdateTreningCommand(int Id, DateTime DatumVreme) : IRequest<TreningDto>;

    public class UpdateTreningCommandHandler : IRequestHandler<UpdateTreningCommand, TreningDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTreningCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TreningDto> Handle(UpdateTreningCommand request, CancellationToken cancellationToken)
        {
            var trening = await _unitOfWork.Treninzi.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(Trening), request.Id);

            trening.DatumVreme = request.DatumVreme;

            _unitOfWork.Treninzi.Update(trening);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new TreningDto(trening.Id, trening.TeretanaId, trening.ClanId, trening.DatumVreme);
        }
    }
}
