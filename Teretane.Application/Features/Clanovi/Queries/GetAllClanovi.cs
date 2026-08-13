using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Features.Clanovi.Dtos;

namespace Teretane.Application.Features.Clanovi.Queries
{
    public record GetAllClanoviQuery : IRequest<List<ClanDto>>;

    public class GetAllClanoviQueryHandler : IRequestHandler<GetAllClanoviQuery, List<ClanDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllClanoviQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ClanDto>> Handle(GetAllClanoviQuery request, CancellationToken cancellationToken)
        {
            var clanovi = await _unitOfWork.Clanovi.GetAllAsync(cancellationToken);

            return clanovi
                .Select(c => new ClanDto(c.Id, c.TeretanaId, c.Ime, c.Prezime, c.Email, c.DatumRodjenja, c.DatumUclanjenja))
                .ToList();
        }
    }
}
