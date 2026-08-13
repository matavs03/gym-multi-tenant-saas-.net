using System;
using System.Collections.Generic;
using System.Text;

namespace Teretane.Domain.Entities
{
    public class Teretana
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string Adresa { get; set; } = string.Empty;
        public string Grad { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public ICollection<Clan> Clanovi { get; set; } = new List<Clan>();
        public ICollection<TipClanarine> TipoviClanarina { get; set; } = new List<TipClanarine>();
    }
}
