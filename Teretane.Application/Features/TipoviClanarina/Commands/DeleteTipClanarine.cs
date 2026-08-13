using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.TipoviClanarina.Commands
{
    public record DeleteTipClanarineCommand(int Id) : IRequest;

    public class DeleteTipClanarineCommandHandler : IRequestHandler<DeleteTipClanarineCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTipClanarineCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteTipClanarineCommand request, CancellationToken cancellationToken)
        {
            var tipClanarine = await _unitOfWork.TipoviClanarina.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(TipClanarine), request.Id);

            _unitOfWork.TipoviClanarina.Remove(tipClanarine);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
