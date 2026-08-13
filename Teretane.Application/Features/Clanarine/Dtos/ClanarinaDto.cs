namespace Teretane.Application.Features.Clanarine.Dtos
{
    public record ClanarinaDto(
        int Id,
        int TeretanaId,
        int ClanId,
        int TipClanarineId,
        DateOnly DatumPocetka,
        DateOnly DatumIsteka,
        bool Placena);
}
