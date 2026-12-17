using GestionFinances;

namespace GestionFinances.Tests;

public class TransactionServiceTests
{
    // Helper : crée un service avec une liste vide isolée pour chaque test
    private static TransactionServiceImpl CreerService() => new TransactionServiceImpl();

    private static Categorie CatSalaire() =>
        new Categorie(99, "Salaire", TypeCategorie.Revenu);

    private static Categorie CatAlim() =>
        new Categorie(100, "Alimentation", TypeCategorie.Depense);

    // ── Ajouter ───────────────────────────────────────────────────────────────

    [Fact]
    public void Ajouter_RevenuSimple_EstDansLaListe()
    {
        ApplicationData.Transactions.Clear();
        var svc = CreerService();

        var t = svc.Ajouter("Salaire novembre", 500_000, TypeTransaction.Revenu,
                            CatSalaire(), new DateTime(2026, 11, 1), MoyenPaiement.MobileMoney);

        Assert.Contains(t, ApplicationData.Transactions);
        Assert.Equal("Salaire novembre", t.Description);
        Assert.Equal(500_000m, t.Montant);
        Assert.Equal(TypeTransaction.Revenu, t.Type);
    }

    [Fact]
    public void Ajouter_Epargne_CategorieEstNull()
    {
        ApplicationData.Transactions.Clear();
        var svc = CreerService();

        var t = svc.Ajouter("Mise de côté", 50_000, TypeTransaction.Epargne,
                            CatSalaire(), DateTime.Today, MoyenPaiement.Especes);

        Assert.Null(t.Categorie);
    }

    [Fact]
    public void Ajouter_DescriptionEstTrimee()
    {
        ApplicationData.Transactions.Clear();
        var svc = CreerService();

        var t = svc.Ajouter("  Courses  ", 10_000, TypeTransaction.Depense,
                            CatAlim(), DateTime.Today, MoyenPaiement.Especes);

        Assert.Equal("Courses", t.Description);
    }

    // ── TotalRevenus / TotalDepenses / TotalEpargne ───────────────────────────

    [Fact]
    public void Totaux_CalculsCorrects()
    {
        ApplicationData.Transactions.Clear();
        var svc = CreerService();

        svc.Ajouter("Rev1", 300_000, TypeTransaction.Revenu,  null, DateTime.Today, MoyenPaiement.CarteBancaire);
        svc.Ajouter("Dep1", 100_000, TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);
        svc.Ajouter("Epa1",  50_000, TypeTransaction.Epargne, null, DateTime.Today, MoyenPaiement.MobileMoney);

        Assert.Equal(300_000m, svc.TotalRevenus());
        Assert.Equal(100_000m, svc.TotalDepenses());
        Assert.Equal( 50_000m, svc.TotalEpargne());
    }

    [Fact]
    public void Solde_EgalRevenusMinusDepensesMinusEpargne()
    {
        ApplicationData.Transactions.Clear();
        var svc = CreerService();

        svc.Ajouter("Rev",  200_000, TypeTransaction.Revenu,  null, DateTime.Today, MoyenPaiement.CarteBancaire);
        svc.Ajouter("Dep",   80_000, TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);
        svc.Ajouter("Epa",   20_000, TypeTransaction.Epargne, null, DateTime.Today, MoyenPaiement.MobileMoney);

        // Solde attendu : 200 000 - 80 000 - 20 000 = 100 000
        Assert.Equal(100_000m, svc.Solde());
    }

    // ── ObtenirParId ──────────────────────────────────────────────────────────

    [Fact]
    public void ObtenirParId_IdExistant_RetourneLaTransaction()
    {
        ApplicationData.Transactions.Clear();
        var svc = CreerService();
        var t = svc.Ajouter("Test", 1_000, TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);

        var result = svc.ObtenirParId(t.Id);

        Assert.NotNull(result);
        Assert.Equal(t.Id, result!.Id);
    }

    [Fact]
    public void ObtenirParId_IdInexistant_RetourneNull()
    {
        ApplicationData.Transactions.Clear();
        var svc = CreerService();

        var result = svc.ObtenirParId(9999);

        Assert.Null(result);
    }

    // ── ObtenirParType ────────────────────────────────────────────────────────

    [Fact]
    public void ObtenirParType_FiltreCorrectement()
    {
        ApplicationData.Transactions.Clear();
        var svc = CreerService();
        svc.Ajouter("Rev", 100_000, TypeTransaction.Revenu,  null, DateTime.Today, MoyenPaiement.CarteBancaire);
        svc.Ajouter("Dep",  50_000, TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);

        var revenus = svc.ObtenirParType(TypeTransaction.Revenu);

        Assert.Single(revenus);
        Assert.Equal(TypeTransaction.Revenu, revenus[0].Type);
    }

    // ── ObtenirParPeriode ─────────────────────────────────────────────────────

    [Fact]
    public void ObtenirParPeriode_RetourneSeulementDansLaPeriode()
    {
        ApplicationData.Transactions.Clear();
        var svc = CreerService();
        svc.Ajouter("Jan", 10_000, TypeTransaction.Revenu, null, new DateTime(2026, 1, 15), MoyenPaiement.Especes);
        svc.Ajouter("Mar", 20_000, TypeTransaction.Revenu, null, new DateTime(2026, 3, 10), MoyenPaiement.Especes);
        svc.Ajouter("Dec", 30_000, TypeTransaction.Revenu, null, new DateTime(2026, 12, 1), MoyenPaiement.Especes);

        var result = svc.ObtenirParPeriode(new DateTime(2026, 1, 1), new DateTime(2026, 6, 30));

        Assert.Equal(2, result.Count);
    }

    // ── Supprimer ─────────────────────────────────────────────────────────────

    [Fact]
    public void Supprimer_TransactionExistante_EstRetireeDeLaListe()
    {
        ApplicationData.Transactions.Clear();
        var svc = CreerService();
        var t = svc.Ajouter("A supprimer", 5_000, TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);

        bool resultat = svc.Supprimer(t);

        Assert.True(resultat);
        Assert.DoesNotContain(t, ApplicationData.Transactions);
    }

    // ── AppliquerModification ─────────────────────────────────────────────────

    [Fact]
    public void AppliquerModification_MiseAJourCorrectement()
    {
        ApplicationData.Transactions.Clear();
        var svc = CreerService();
        var t = svc.Ajouter("Ancienne desc", 10_000, TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);

        svc.AppliquerModification(t, TypeTransaction.Revenu, 25_000,
            new DateTime(2026, 6, 1), "Nouvelle desc", null, MoyenPaiement.CarteBancaire);

        Assert.Equal("Nouvelle desc", t.Description);
        Assert.Equal(25_000m, t.Montant);
        Assert.Equal(TypeTransaction.Revenu, t.Type);
        Assert.Equal(MoyenPaiement.CarteBancaire, t.Moyen);
    }
}
