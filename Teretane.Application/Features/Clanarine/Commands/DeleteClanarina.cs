using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;

namespace Teretane.Application.Features.Clanarine.Commands
{
    public record DeleteClanarinaCommand(int Id) : IRequest;

    public class DeleteClanarinaCommandHandler : IRequestHandler<DeleteClanarinaCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteClanarinaCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteClanarinaCommand request, CancellationToken cancellationToken)
        {
            var clanarina = await _unitOfWork.Clanarine.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException("Clanarina", request.Id);

            _unitOfWork.Clanarine.Remove(clanarina);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
