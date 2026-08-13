using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.Treninzi.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Treninzi.Commands
{
    public record CreateTreningCommand(int ClanId, DateTime DatumVreme) : IRequest<TreningDto>;

    public class CreateTreningCommandHandler : IRequestHandler<CreateTreningCommand, TreningDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentTenantService _currentTenantService;

        public CreateTreningCommandHandler(IUnitOfWork unitOfWork, ICurrentTenantService currentTenantService)
        {
            _unitOfWork = unitOfWork;
            _currentTenantService = currentTenantService;
        }

        public async Task<TreningDto> Handle(CreateTreningCommand request, CancellationToken cancellationToken)
        {
            var clan = await _unitOfWork.Clanovi.GetByIdAsync(request.ClanId, cancellationToken)
                ?? throw new NotFoundException(nameof(Clan), request.ClanId);

            var trening = new Trening
            {
                TeretanaId = _currentTenantService.TeretanaId,
                ClanId = clan.Id,
                DatumVreme = request.DatumVreme,
            };

            await _unitOfWork.Treninzi.AddAsync(trening, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new TreningDto(trening.Id, trening.TeretanaId, trening.ClanId, trening.DatumVreme);
        }
    }
}
