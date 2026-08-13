using Teretane.Application.Interfaces;
using Teretane.Domain.Entities;

namespace Teretane.Infrastructure.Persistence.Repositories
{
    public class TreningRepository : Repository<Trening>, ITreningRepository
    {
        public TreningRepository(TeretaneDbContext dbContext) : base(dbContext)
        {
        }
    }
}
