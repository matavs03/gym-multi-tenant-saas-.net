using Teretane.Application.Common;
using Teretane.Application.Interfaces;
using Teretane.Infrastructure.Persistence.Repositories;

namespace Teretane.Infrastructure.Persistence
{

    public class UnitOfWork : IUnitOfWork
    {
        private readonly TeretaneDbContext _dbContext;

        private ITeretanaRepository? _teretane;
        private IClanRepository? _clanovi;
        private ITipClanarineRepository? _tipoviClanarina;
        private IClanarinaRepository? _clanarine;
        private ITreningRepository? _treninzi;

        public UnitOfWork(TeretaneDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public ITeretanaRepository Teretane =>
            _teretane ??= new TeretanaRepository(_dbContext);

        public IClanRepository Clanovi =>
            _clanovi ??= new ClanRepository(_dbContext);

        public ITipClanarineRepository TipoviClanarina =>
            _tipoviClanarina ??= new TipClanarineRepository(_dbContext);

        public IClanarinaRepository Clanarine =>
            _clanarine ??= new ClanarinaRepository(_dbContext);

        public ITreningRepository Treninzi =>
            _treninzi ??= new TreningRepository(_dbContext);

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
