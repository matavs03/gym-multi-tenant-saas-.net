using Teretane.Application.Interfaces;
using Teretane.Domain.Entities;

namespace Teretane.Infrastructure.Persistence.Repositories
{
    public class ClanRepository : Repository<Clan>, IClanRepository
    {
        public ClanRepository(TeretaneDbContext dbContext) : base(dbContext)
        {
        }
    }
}
