using GestionFinances;

namespace GestionFinances.Tests;

public class TransactionServiceTests
{
    private static Categorie CatSalaire() => new Categorie(99, "Salaire", TypeCategorie.Revenu);
    private static Categorie CatAlim()    => new Categorie(100, "Alimentation", TypeCategorie.Depense);

    // ── Ajouter ───────────────────────────────────────────────────────────────

    [Fact]
    public void Ajouter_RevenuSimple_EstDansLaListe()
    {
        ApplicationData.Transactions.Clear();

        var t = GestionTransactionService.Ajouter("Salaire novembre", 500_000,
            TypeTransaction.Revenu, CatSalaire(), new DateTime(2026, 11, 1), MoyenPaiement.MobileMoney);

        Assert.Contains(t, ApplicationData.Transactions);
        Assert.Equal("Salaire novembre", t.Description);
        Assert.Equal(500_000m, t.Montant);
        Assert.Equal(TypeTransaction.Revenu, t.Type);
    }

    [Fact]
    public void Ajouter_Epargne_CategorieEstNull()
    {
        ApplicationData.Transactions.Clear();

        var t = GestionTransactionService.Ajouter("Mise de côté", 50_000,
            TypeTransaction.Epargne, CatSalaire(), DateTime.Today, MoyenPaiement.Especes);

        Assert.Null(t.Categorie);
    }

    [Fact]
    public void Ajouter_DescriptionVide_LeveException()
    {
        ApplicationData.Transactions.Clear();

        Assert.Throws<TransactionInvalideException>(() =>
            GestionTransactionService.Ajouter("   ", 1000,
                TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes));
    }

    [Fact]
    public void Ajouter_MontantNul_LeveException()
    {
        ApplicationData.Transactions.Clear();

        Assert.Throws<TransactionInvalideException>(() =>
            GestionTransactionService.Ajouter("Test", 0,
                TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes));
    }

    [Fact]
    public void Ajouter_MontantNegatif_LeveException()
    {
        ApplicationData.Transactions.Clear();

        Assert.Throws<TransactionInvalideException>(() =>
            GestionTransactionService.Ajouter("Test", -500,
                TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes));
    }

    [Fact]
    public void Ajouter_DateFuture_LeveException()
    {
        ApplicationData.Transactions.Clear();

        Assert.Throws<TransactionInvalideException>(() =>
            GestionTransactionService.Ajouter("Test", 1000,
                TypeTransaction.Depense, null, DateTime.Today.AddDays(1), MoyenPaiement.Especes));
    }

    [Fact]
    public void Ajouter_DescriptionEstTrimee()
    {
        ApplicationData.Transactions.Clear();

        var t = GestionTransactionService.Ajouter("  Courses  ", 10_000,
            TypeTransaction.Depense, CatAlim(), DateTime.Today, MoyenPaiement.Especes);

        Assert.Equal("Courses", t.Description);
    }

    // ── Totaux ────────────────────────────────────────────────────────────────

    [Fact]
    public void Totaux_CalculsCorrects()
    {
        ApplicationData.Transactions.Clear();

        GestionTransactionService.Ajouter("Rev1", 300_000, TypeTransaction.Revenu,  null, DateTime.Today, MoyenPaiement.CarteBancaire);
        GestionTransactionService.Ajouter("Dep1", 100_000, TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);
        GestionTransactionService.Ajouter("Epa1",  50_000, TypeTransaction.Epargne, null, DateTime.Today, MoyenPaiement.MobileMoney);

        Assert.Equal(300_000m, GestionTransactionService.TotalRevenus());
        Assert.Equal(100_000m, GestionTransactionService.TotalDepenses());
        Assert.Equal( 50_000m, GestionTransactionService.TotalEpargne());
    }

    [Fact]
    public void Solde_EgalRevenusMinusDepensesMinusEpargne()
    {
        ApplicationData.Transactions.Clear();

        GestionTransactionService.Ajouter("Rev",  200_000, TypeTransaction.Revenu,  null, DateTime.Today, MoyenPaiement.CarteBancaire);
        GestionTransactionService.Ajouter("Dep",   80_000, TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);
        GestionTransactionService.Ajouter("Epa",   20_000, TypeTransaction.Epargne, null, DateTime.Today, MoyenPaiement.MobileMoney);

        Assert.Equal(100_000m, GestionTransactionService.Solde());
    }

    // ── ObtenirParId ──────────────────────────────────────────────────────────

    [Fact]
    public void ObtenirParId_IdExistant_RetourneLaTransaction()
    {
        ApplicationData.Transactions.Clear();
        var t = GestionTransactionService.Ajouter("Test", 1_000,
            TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);

        var result = GestionTransactionService.ObtenirParId(t.Id);

        Assert.NotNull(result);
        Assert.Equal(t.Id, result.Id);
    }

    [Fact]
    public void ObtenirParId_IdInexistant_LeveException()
    {
        ApplicationData.Transactions.Clear();

        Assert.Throws<TransactionIntrouvableException>(() =>
            GestionTransactionService.ObtenirParId(9999));
    }

    // ── ObtenirParType ────────────────────────────────────────────────────────

    [Fact]
    public void ObtenirParType_FiltreCorrectement()
    {
        ApplicationData.Transactions.Clear();
        GestionTransactionService.Ajouter("Rev", 100_000, TypeTransaction.Revenu,  null, DateTime.Today, MoyenPaiement.CarteBancaire);
        GestionTransactionService.Ajouter("Dep",  50_000, TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);

        var revenus = GestionTransactionService.ObtenirParType(TypeTransaction.Revenu);

        Assert.Single(revenus);
        Assert.Equal(TypeTransaction.Revenu, revenus[0].Type);
    }

    // ── ObtenirParPeriode ─────────────────────────────────────────────────────

    [Fact]
    public void ObtenirParPeriode_RetourneSeulementDansLaPeriode()
    {
        ApplicationData.Transactions.Clear();
        GestionTransactionService.Ajouter("Jan", 10_000, TypeTransaction.Revenu, null, new DateTime(2026, 1, 15), MoyenPaiement.Especes);
        GestionTransactionService.Ajouter("Mar", 20_000, TypeTransaction.Revenu, null, new DateTime(2026, 3, 10), MoyenPaiement.Especes);
        GestionTransactionService.Ajouter("Dec", 30_000, TypeTransaction.Revenu, null, new DateTime(2026, 12, 1), MoyenPaiement.Especes);

        var result = GestionTransactionService.ObtenirParPeriode(new DateTime(2026, 1, 1), new DateTime(2026, 6, 30));

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void ObtenirParPeriode_DebutApresFinLeveException()
    {
        ApplicationData.Transactions.Clear();

        Assert.Throws<TransactionInvalideException>(() =>
            GestionTransactionService.ObtenirParPeriode(
                new DateTime(2026, 12, 1), new DateTime(2026, 1, 1)));
    }

    // ── Supprimer ─────────────────────────────────────────────────────────────

    [Fact]
    public void Supprimer_TransactionExistante_EstRetireeDeLaListe()
    {
        ApplicationData.Transactions.Clear();
        var t = GestionTransactionService.Ajouter("A supprimer", 5_000,
            TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);

        bool resultat = GestionTransactionService.Supprimer(t);

        Assert.True(resultat);
        Assert.DoesNotContain(t, ApplicationData.Transactions);
    }

    // ── AppliquerModification ─────────────────────────────────────────────────

    [Fact]
    public void AppliquerModification_MiseAJourCorrectement()
    {
        ApplicationData.Transactions.Clear();
        var t = GestionTransactionService.Ajouter("Ancienne desc", 10_000,
            TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);

        GestionTransactionService.AppliquerModification(t, TypeTransaction.Revenu, 25_000,
            new DateTime(2026, 6, 1), "Nouvelle desc", null, MoyenPaiement.CarteBancaire);

        Assert.Equal("Nouvelle desc", t.Description);
        Assert.Equal(25_000m, t.Montant);
        Assert.Equal(TypeTransaction.Revenu, t.Type);
        Assert.Equal(MoyenPaiement.CarteBancaire, t.Moyen);
    }

    [Fact]
    public void AppliquerModification_DescriptionVide_LeveException()
    {
        ApplicationData.Transactions.Clear();
        var t = GestionTransactionService.Ajouter("Test", 5_000,
            TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);

        Assert.Throws<TransactionInvalideException>(() =>
            GestionTransactionService.AppliquerModification(t, TypeTransaction.Depense, 5_000,
                DateTime.Today, "   ", null, MoyenPaiement.Especes));
    }
}
