using Teretane.Application.Interfaces;

namespace Teretane.Application.Common
{
    public interface IUnitOfWork
    {
        ITeretanaRepository Teretane { get; }
        IClanRepository Clanovi { get; }
        ITipClanarineRepository TipoviClanarina { get; }
        IClanarinaRepository Clanarine { get; }
        ITreningRepository Treninzi { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
