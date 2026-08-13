using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.Clanovi.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Clanovi.Queries
{
    public record GetClanByIdQuery(int Id) : IRequest<ClanDto>;

    public class GetClanByIdQueryHandler : IRequestHandler<GetClanByIdQuery, ClanDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetClanByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ClanDto> Handle(GetClanByIdQuery request, CancellationToken cancellationToken)
        {
            var clan = await _unitOfWork.Clanovi.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(Clan), request.Id);

            return new ClanDto(clan.Id, clan.TeretanaId, clan.Ime, clan.Prezime, clan.Email, clan.DatumRodjenja, clan.DatumUclanjenja);
        }
    }
}
