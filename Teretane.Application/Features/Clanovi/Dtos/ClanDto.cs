namespace Teretane.Application.Features.Clanovi.Dtos
{
    public record ClanDto(
        int Id,
        int TeretanaId,
        string Ime,
        string Prezime,
        string Email,
        DateOnly DatumRodjenja,
        DateOnly DatumUclanjenja);
}
