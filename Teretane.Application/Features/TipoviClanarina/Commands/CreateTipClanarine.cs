using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Features.TipoviClanarina.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.TipoviClanarina.Commands
{
    public record CreateTipClanarineCommand(string Naziv, decimal Cena, int TrajanjeDana) : IRequest<TipClanarineDto>;

    public class CreateTipClanarineCommandHandler : IRequestHandler<CreateTipClanarineCommand, TipClanarineDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentTenantService _currentTenantService;

        public CreateTipClanarineCommandHandler(IUnitOfWork unitOfWork, ICurrentTenantService currentTenantService)
        {
            _unitOfWork = unitOfWork;
            _currentTenantService = currentTenantService;
        }

        public async Task<TipClanarineDto> Handle(CreateTipClanarineCommand request, CancellationToken cancellationToken)
        {
            var tipClanarine = new TipClanarine
            {
                TeretanaId = _currentTenantService.TeretanaId,
                Naziv = request.Naziv,
                Cena = request.Cena,
                TrajanjeDana = request.TrajanjeDana,
            };

            await _unitOfWork.TipoviClanarina.AddAsync(tipClanarine, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new TipClanarineDto(tipClanarine.Id, tipClanarine.TeretanaId, tipClanarine.Naziv, tipClanarine.Cena, tipClanarine.TrajanjeDana);
        }
    }
}
