using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.TipoviClanarina.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.TipoviClanarina.Queries
{
    public record GetTipClanarineByIdQuery(int Id) : IRequest<TipClanarineDto>;

    public class GetTipClanarineByIdQueryHandler : IRequestHandler<GetTipClanarineByIdQuery, TipClanarineDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTipClanarineByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TipClanarineDto> Handle(GetTipClanarineByIdQuery request, CancellationToken cancellationToken)
        {
            var tipClanarine = await _unitOfWork.TipoviClanarina.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(TipClanarine), request.Id);

            return new TipClanarineDto(tipClanarine.Id, tipClanarine.TeretanaId, tipClanarine.Naziv, tipClanarine.Cena, tipClanarine.TrajanjeDana);
        }
    }
}
