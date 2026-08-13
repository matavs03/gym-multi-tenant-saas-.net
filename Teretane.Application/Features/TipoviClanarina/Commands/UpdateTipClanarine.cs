using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.TipoviClanarina.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.TipoviClanarina.Commands
{
    public record UpdateTipClanarineCommand(int Id, string Naziv, decimal Cena, int TrajanjeDana) : IRequest<TipClanarineDto>;

    public class UpdateTipClanarineCommandHandler : IRequestHandler<UpdateTipClanarineCommand, TipClanarineDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTipClanarineCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TipClanarineDto> Handle(UpdateTipClanarineCommand request, CancellationToken cancellationToken)
        {
            var tipClanarine = await _unitOfWork.TipoviClanarina.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(TipClanarine), request.Id);

            tipClanarine.Naziv = request.Naziv;
            tipClanarine.Cena = request.Cena;
            tipClanarine.TrajanjeDana = request.TrajanjeDana;

            _unitOfWork.TipoviClanarina.Update(tipClanarine);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new TipClanarineDto(tipClanarine.Id, tipClanarine.TeretanaId, tipClanarine.Naziv, tipClanarine.Cena, tipClanarine.TrajanjeDana);
        }
    }
}
