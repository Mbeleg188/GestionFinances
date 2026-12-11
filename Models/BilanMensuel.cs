namespace GestionFinances;

public sealed record BilanMensuel(
    int Annee,
    int Mois,
    decimal Revenus,
    decimal Depenses,
    decimal Epargne)
{
    public decimal Resultat => Revenus - Depenses;
    public decimal Disponible => Resultat - Epargne;
    public decimal? TauxEpargne => Revenus == 0 ? null : Epargne / Revenus * 100;
}
