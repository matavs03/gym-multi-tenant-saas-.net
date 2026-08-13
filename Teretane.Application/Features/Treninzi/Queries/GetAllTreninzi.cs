using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Features.Treninzi.Dtos;

namespace Teretane.Application.Features.Treninzi.Queries
{
    public record GetAllTreninziQuery : IRequest<List<TreningDto>>;

    public class GetAllTreninziQueryHandler : IRequestHandler<GetAllTreninziQuery, List<TreningDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllTreninziQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TreningDto>> Handle(GetAllTreninziQuery request, CancellationToken cancellationToken)
        {
            var treninzi = await _unitOfWork.Treninzi.GetAllAsync(cancellationToken);

            return treninzi
                .Select(t => new TreningDto(t.Id, t.TeretanaId, t.ClanId, t.DatumVreme))
                .ToList();
        }
    }
}
