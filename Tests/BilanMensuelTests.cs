using GestionFinances;

namespace GestionFinances.Tests;

public class BilanMensuelTests
{
    [Fact]
    public void Resultat_EgalRevenusMinusDepenses()
    {
        var bilan = new BilanMensuel(2026, 11, Revenus: 300_000, Depenses: 120_000, Epargne: 30_000);

        Assert.Equal(180_000m, bilan.Resultat);
    }

    [Fact]
    public void Disponible_EgalResultatMinusEpargne()
    {
        var bilan = new BilanMensuel(2026, 11, Revenus: 300_000, Depenses: 120_000, Epargne: 30_000);

        Assert.Equal(150_000m, bilan.Disponible);
    }

    [Fact]
    public void TauxEpargne_RevenusNuls_RetourneNull()
    {
        var bilan = new BilanMensuel(2026, 11, Revenus: 0, Depenses: 0, Epargne: 0);

        Assert.Null(bilan.TauxEpargne);
    }

    [Fact]
    public void TauxEpargne_CalculCorrect()
    {
        // 50 000 épargne / 200 000 revenus = 25 %
        var bilan = new BilanMensuel(2026, 11, Revenus: 200_000, Depenses: 100_000, Epargne: 50_000);

        Assert.Equal(25m, bilan.TauxEpargne);
    }
}
