using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.Clanarine.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Clanarine.Commands
{
    public record CreateClanarinaCommand(
        int ClanId,
        int TipClanarineId,
        DateOnly DatumPocetka,
        DateOnly DatumIsteka,
        bool Placena) : IRequest<ClanarinaDto>;

    public class CreateClanarinaCommandHandler : IRequestHandler<CreateClanarinaCommand, ClanarinaDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentTenantService _currentTenantService;

        public CreateClanarinaCommandHandler(IUnitOfWork unitOfWork, ICurrentTenantService currentTenantService)
        {
            _unitOfWork = unitOfWork;
            _currentTenantService = currentTenantService;
        }

        public async Task<ClanarinaDto> Handle(CreateClanarinaCommand request, CancellationToken cancellationToken)
        {

            var clan = await _unitOfWork.Clanovi.GetByIdAsync(request.ClanId, cancellationToken)
                ?? throw new NotFoundException(nameof(Clan), request.ClanId);

            var tipClanarine = await _unitOfWork.TipoviClanarina.GetByIdAsync(request.TipClanarineId, cancellationToken)
                ?? throw new NotFoundException(nameof(TipClanarine), request.TipClanarineId);

            if (clan.TeretanaId != tipClanarine.TeretanaId)
            {
                throw new ValidationException("Član i tip članarine ne pripadaju istoj teretani.");
            }

            var clanarina = new Clanarina
            {
                TeretanaId = _currentTenantService.TeretanaId,
                ClanId = clan.Id,
                TipClanarineId = tipClanarine.Id,
                DatumPocetka = request.DatumPocetka,
                DatumIsteka = request.DatumIsteka,
                Placena = request.Placena,
            };

            await _unitOfWork.Clanarine.AddAsync(clanarina, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ClanarinaDto(
                clanarina.Id,
                clanarina.TeretanaId,
                clanarina.ClanId,
                clanarina.TipClanarineId,
                clanarina.DatumPocetka,
                clanarina.DatumIsteka,
                clanarina.Placena);
        }
    }
}
