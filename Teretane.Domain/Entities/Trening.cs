using Teretane.Domain.Common;

namespace Teretane.Domain.Entities
{
    public class Trening : ITenantEntity
    {
        public int Id { get; set; }
        public int TeretanaId { get; set; }
        public Teretana Teretana { get; set; } = null!;

        public int ClanId { get; set; }
        public Clan Clan { get; set; } = null!;

        public DateTime DatumVreme { get; set; }
    }
}
