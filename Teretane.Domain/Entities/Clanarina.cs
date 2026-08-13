using Teretane.Domain.Common;

namespace Teretane.Domain.Entities
{
    public class Clanarina : ITenantEntity
    {
        public int Id { get; set; }
        public int TeretanaId { get; set; }
        public Teretana Teretana { get; set; } = null!;

        public int ClanId { get; set; }
        public Clan Clan { get; set; } = null!;

        public int TipClanarineId { get; set; }
        public TipClanarine TipClanarine { get; set; } = null!;

        public DateOnly DatumPocetka { get; set; }
        public DateOnly DatumIsteka { get; set; }
        public bool Placena { get; set; }
    }
}
