using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Clanovi.Commands
{
    public record DeleteClanCommand(int Id) : IRequest;

    public class DeleteClanCommandHandler : IRequestHandler<DeleteClanCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteClanCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteClanCommand request, CancellationToken cancellationToken)
        {
            var clan = await _unitOfWork.Clanovi.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(Clan), request.Id);
            _unitOfWork.Clanovi.Remove(clan);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
