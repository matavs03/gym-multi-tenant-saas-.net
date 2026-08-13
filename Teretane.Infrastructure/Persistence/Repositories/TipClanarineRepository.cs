using Teretane.Application.Interfaces;
using Teretane.Domain.Entities;

namespace Teretane.Infrastructure.Persistence.Repositories
{
    public class TipClanarineRepository : Repository<TipClanarine>, ITipClanarineRepository
    {
        public TipClanarineRepository(TeretaneDbContext dbContext) : base(dbContext)
        {
        }
    }
}
