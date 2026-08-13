using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.Treninzi.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Treninzi.Queries
{
    public record GetTreningByIdQuery(int Id) : IRequest<TreningDto>;

    public class GetTreningByIdQueryHandler : IRequestHandler<GetTreningByIdQuery, TreningDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTreningByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TreningDto> Handle(GetTreningByIdQuery request, CancellationToken cancellationToken)
        {
            var trening = await _unitOfWork.Treninzi.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(Trening), request.Id);

            return new TreningDto(trening.Id, trening.TeretanaId, trening.ClanId, trening.DatumVreme);
        }
    }
}
