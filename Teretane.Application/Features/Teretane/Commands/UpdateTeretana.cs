using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.Teretane.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Teretane.Commands
{
    public record UpdateTeretanaCommand(int Id, string Naziv, string Adresa, string Grad, string Email) : IRequest<TeretanaDto>;

    public class UpdateTeretanaCommandHandler : IRequestHandler<UpdateTeretanaCommand, TeretanaDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTeretanaCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TeretanaDto> Handle(UpdateTeretanaCommand request, CancellationToken cancellationToken)
        {
            var teretana = await _unitOfWork.Teretane.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(Teretana), request.Id);

            teretana.Naziv = request.Naziv;
            teretana.Adresa = request.Adresa;
            teretana.Grad = request.Grad;
            teretana.Email = request.Email;

            _unitOfWork.Teretane.Update(teretana);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new TeretanaDto(teretana.Id, teretana.Naziv, teretana.Adresa, teretana.Grad, teretana.Email);
        }
    }
}
