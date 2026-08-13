using Teretane.Application.Interfaces;
using Teretane.Domain.Entities;

namespace Teretane.Infrastructure.Persistence.Repositories
{
    public class TeretanaRepository : Repository<Teretana>, ITeretanaRepository
    {
        public TeretanaRepository(TeretaneDbContext dbContext) : base(dbContext)
        {
        }
    }
}
