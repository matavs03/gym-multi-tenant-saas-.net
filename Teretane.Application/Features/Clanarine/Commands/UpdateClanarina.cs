using MediatR;
using Teretane.Application.Common;
using Teretane.Application.Common.Exceptions;
using Teretane.Application.Features.Clanarine.Dtos;

namespace Teretane.Application.Features.Clanarine.Commands
{
    public record UpdateClanarinaCommand(
        int Id,
        DateOnly DatumPocetka,
        DateOnly DatumIsteka,
        bool Placena) : IRequest<ClanarinaDto>;

    public class UpdateClanarinaCommandHandler : IRequestHandler<UpdateClanarinaCommand, ClanarinaDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateClanarinaCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ClanarinaDto> Handle(UpdateClanarinaCommand request, CancellationToken cancellationToken)
        {
            var clanarina = await _unitOfWork.Clanarine.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException("Clanarina", request.Id);

            clanarina.DatumPocetka = request.DatumPocetka;
            clanarina.DatumIsteka = request.DatumIsteka;
            clanarina.Placena = request.Placena;

            _unitOfWork.Clanarine.Update(clanarina);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ClanarinaDto(
                clanarina.Id,
                clanarina.TeretanaId,
                clanarina.ClanId,
                clanarina.TipClanarineId,
                clanarina.DatumPocetka,
                clanarina.DatumIsteka,
                clanarina.Placena);
        }
    }
}
