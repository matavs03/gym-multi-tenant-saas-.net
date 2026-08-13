using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Features.Clanarine.Dtos;

namespace Teretane.Application.Features.Clanarine.Queries
{
    public record GetAllClanarineQuery : IRequest<List<ClanarinaDto>>;

    public class GetAllClanarineQueryHandler : IRequestHandler<GetAllClanarineQuery, List<ClanarinaDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllClanarineQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ClanarinaDto>> Handle(GetAllClanarineQuery request, CancellationToken cancellationToken)
        {
            var clanarine = await _unitOfWork.Clanarine.GetAllAsync(cancellationToken);

            return clanarine
                .Select(c => new ClanarinaDto(c.Id, c.TeretanaId, c.ClanId, c.TipClanarineId, c.DatumPocetka, c.DatumIsteka, c.Placena))
                .ToList();
        }
    }
}
