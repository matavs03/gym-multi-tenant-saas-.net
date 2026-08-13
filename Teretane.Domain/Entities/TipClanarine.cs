using Teretane.Domain.Common;

namespace Teretane.Domain.Entities
{
    public class TipClanarine : ITenantEntity
    {
        public int Id { get; set; }
        public int TeretanaId { get; set; }
        public Teretana Teretana { get; set; } = null!;

        public string Naziv { get; set; } = string.Empty;
        public decimal Cena { get; set; }
        public int TrajanjeDana { get; set; }

        public ICollection<Clanarina> Clanarine { get; set; } = new List<Clanarina>();
    }
}
