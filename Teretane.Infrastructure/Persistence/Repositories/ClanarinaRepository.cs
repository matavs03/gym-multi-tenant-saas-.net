using Teretane.Application.Interfaces;
using Teretane.Domain.Entities;

namespace Teretane.Infrastructure.Persistence.Repositories
{
    public class ClanarinaRepository : Repository<Clanarina>, IClanarinaRepository
    {
        public ClanarinaRepository(TeretaneDbContext dbContext) : base(dbContext)
        {
        }
    }
}
