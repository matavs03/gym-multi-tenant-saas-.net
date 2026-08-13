using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Features.Teretane.Dtos;
using Teretane.Domain.Entities;

namespace Teretane.Application.Features.Teretane.Commands
{
    public record CreateTeretanaCommand(string Naziv, string Adresa, string Grad, string Email) : IRequest<TeretanaDto>;

    public class CreateTeretanaCommandHandler : IRequestHandler<CreateTeretanaCommand, TeretanaDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateTeretanaCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TeretanaDto> Handle(CreateTeretanaCommand request, CancellationToken cancellationToken)
        {
            var teretana = new Teretana
            {
                Naziv = request.Naziv,
                Adresa = request.Adresa,
                Grad = request.Grad,
                Email = request.Email,
            };

            await _unitOfWork.Teretane.AddAsync(teretana, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new TeretanaDto(teretana.Id, teretana.Naziv, teretana.Adresa, teretana.Grad, teretana.Email);
        }
    }
}
