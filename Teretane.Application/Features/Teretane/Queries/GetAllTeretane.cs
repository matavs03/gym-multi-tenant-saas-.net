using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Features.Teretane.Dtos;

namespace Teretane.Application.Features.Teretane.Queries
{
    public record GetAllTeretaneQuery : IRequest<List<TeretanaDto>>;

    public class GetAllTeretaneQueryHandler : IRequestHandler<GetAllTeretaneQuery, List<TeretanaDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllTeretaneQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TeretanaDto>> Handle(GetAllTeretaneQuery request, CancellationToken cancellationToken)
        {
            var teretane = await _unitOfWork.Teretane.GetAllAsync(cancellationToken);

            return teretane
                .Select(t => new TeretanaDto(t.Id, t.Naziv, t.Adresa, t.Grad, t.Email))
                .ToList();
        }
    }
}
