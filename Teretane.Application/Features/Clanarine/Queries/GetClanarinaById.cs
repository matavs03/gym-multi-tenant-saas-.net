using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.Clanarine.Dtos;

namespace Teretane.Application.Features.Clanarine.Queries
{
    public record GetClanarinaByIdQuery(int Id) : IRequest<ClanarinaDto>;

    public class GetClanarinaByIdQueryHandler : IRequestHandler<GetClanarinaByIdQuery, ClanarinaDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetClanarinaByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ClanarinaDto> Handle(GetClanarinaByIdQuery request, CancellationToken cancellationToken)
        {
            var clanarina = await _unitOfWork.Clanarine.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException("Clanarina", request.Id);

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
