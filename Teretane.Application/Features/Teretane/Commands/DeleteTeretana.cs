using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Teretane.Commands
{
    public record DeleteTeretanaCommand(int Id) : IRequest;

    public class DeleteTeretanaCommandHandler : IRequestHandler<DeleteTeretanaCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTeretanaCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteTeretanaCommand request, CancellationToken cancellationToken)
        {
            var teretana = await _unitOfWork.Teretane.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(Teretana), request.Id);

            _unitOfWork.Teretane.Remove(teretana);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
