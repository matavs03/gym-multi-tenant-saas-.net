using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.Clanovi.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Clanovi.Commands
{
    public record CreateClanCommand(
        string Ime,
        string Prezime,
        string Email,
        DateOnly DatumRodjenja,
        DateOnly DatumUclanjenja) : IRequest<ClanDto>;

    public class CreateClanCommandHandler : IRequestHandler<CreateClanCommand, ClanDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentTenantService _currentTenantService;

        public CreateClanCommandHandler(IUnitOfWork unitOfWork, ICurrentTenantService currentTenantService)
        {
            _unitOfWork = unitOfWork;
            _currentTenantService = currentTenantService;
        }

        public async Task<ClanDto> Handle(CreateClanCommand request, CancellationToken cancellationToken)
        {
            var emailZauzet = (await _unitOfWork.Clanovi.FindAsync(c => c.Email == request.Email, cancellationToken)).Count > 0;
            if (emailZauzet)
            {
                throw new ValidationException($"Član sa email adresom '{request.Email}' već postoji u ovoj teretani.");
            }

            var clan = new Clan
            {
                TeretanaId = _currentTenantService.TeretanaId,
                Ime = request.Ime,
                Prezime = request.Prezime,
                Email = request.Email,
                DatumRodjenja = request.DatumRodjenja,
                DatumUclanjenja = request.DatumUclanjenja,
            };

            await _unitOfWork.Clanovi.AddAsync(clan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ClanDto(clan.Id, clan.TeretanaId, clan.Ime, clan.Prezime, clan.Email, clan.DatumRodjenja, clan.DatumUclanjenja);
        }
    }
}
