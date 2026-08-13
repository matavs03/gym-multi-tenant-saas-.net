using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.Teretane.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Teretane.Queries
{
    public record GetTeretanaByIdQuery(int Id) : IRequest<TeretanaDto>;

    public class GetTeretanaByIdQueryHandler : IRequestHandler<GetTeretanaByIdQuery, TeretanaDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTeretanaByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TeretanaDto> Handle(GetTeretanaByIdQuery request, CancellationToken cancellationToken)
        {
            var teretana = await _unitOfWork.Teretane.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(Teretana), request.Id);

            return new TeretanaDto(teretana.Id, teretana.Naziv, teretana.Adresa, teretana.Grad, teretana.Email);
        }
    }
}
