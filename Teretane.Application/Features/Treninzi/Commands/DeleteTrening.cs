using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Treninzi.Commands
{
    public record DeleteTreningCommand(int Id) : IRequest;

    public class DeleteTreningCommandHandler : IRequestHandler<DeleteTreningCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTreningCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteTreningCommand request, CancellationToken cancellationToken)
        {
            var trening = await _unitOfWork.Treninzi.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(Trening), request.Id);

            _unitOfWork.Treninzi.Remove(trening);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
