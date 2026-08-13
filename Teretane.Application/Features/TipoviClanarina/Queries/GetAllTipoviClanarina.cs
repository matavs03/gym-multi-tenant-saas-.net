using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Features.TipoviClanarina.Dtos;

namespace Teretane.Application.Features.TipoviClanarina.Queries
{
    public record GetAllTipoviClanarinaQuery : IRequest<List<TipClanarineDto>>;

    public class GetAllTipoviClanarinaQueryHandler : IRequestHandler<GetAllTipoviClanarinaQuery, List<TipClanarineDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllTipoviClanarinaQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TipClanarineDto>> Handle(GetAllTipoviClanarinaQuery request, CancellationToken cancellationToken)
        {
            var tipovi = await _unitOfWork.TipoviClanarina.GetAllAsync(cancellationToken);

            return tipovi
                .Select(t => new TipClanarineDto(t.Id, t.TeretanaId, t.Naziv, t.Cena, t.TrajanjeDana))
                .ToList();
        }
    }
}
