using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.Clanovi.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Clanovi.Commands
{
    public record UpdateClanCommand(
        int Id,
        string Ime,
        string Prezime,
        string Email,
        DateOnly DatumRodjenja,
        DateOnly DatumUclanjenja) : IRequest<ClanDto>;

    public class UpdateClanCommandHandler : IRequestHandler<UpdateClanCommand, ClanDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateClanCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ClanDto> Handle(UpdateClanCommand request, CancellationToken cancellationToken)
        {
            var clan = await _unitOfWork.Clanovi.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(Clan), request.Id);

            var emailZauzet = (await _unitOfWork.Clanovi.FindAsync(
                c => c.Email == request.Email && c.Id != request.Id,
                cancellationToken)).Count > 0;
            if (emailZauzet)
            {
                throw new ValidationException($"Član sa email adresom '{request.Email}' već postoji u ovoj teretani.");
            }

            clan.Ime = request.Ime;
            clan.Prezime = request.Prezime;
            clan.Email = request.Email;
            clan.DatumRodjenja = request.DatumRodjenja;
            clan.DatumUclanjenja = request.DatumUclanjenja;

            _unitOfWork.Clanovi.Update(clan);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ClanDto(clan.Id, clan.TeretanaId, clan.Ime, clan.Prezime, clan.Email, clan.DatumRodjenja, clan.DatumUclanjenja);
        }
    }
}
