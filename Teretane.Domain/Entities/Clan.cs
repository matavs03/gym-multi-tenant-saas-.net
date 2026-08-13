using Teretane.Domain.Common;

namespace Teretane.Domain.Entities
{
    public class Clan : ITenantEntity
    {
        public int Id { get; set; }
        public int TeretanaId { get; set; }
        public Teretana Teretana { get; set; } = null!;

        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly DatumRodjenja { get; set; }
        public DateOnly DatumUclanjenja { get; set; }

        public ICollection<Clanarina> Clanarine { get; set; } = new List<Clanarina>();
        public ICollection<Trening> Treninzi { get; set; } = new List<Trening>();
    }
}
