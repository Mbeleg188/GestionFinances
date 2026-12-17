using GestionFinances;

namespace GestionFinances.Tests;

public class RepositoryTests
{
    // ── TransactionRepository ─────────────────────────────────────────────────

    [Fact]
    public void TransactionRepository_ObtenirParId_Fonctionne()
    {
        ApplicationData.Transactions.Clear();
        var repo = new TransactionRepository();
        var t = new Transaction(ApplicationData.ProchainIdTransaction(),
            "Test repo", 1000, TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);
        repo.Ajouter(t);

        var result = repo.ObtenirParId(t.Id);

        Assert.NotNull(result);
        Assert.Equal("Test repo", result!.Description);
    }

    [Fact]
    public void TransactionRepository_Supprimer_RetireDeLaListe()
    {
        ApplicationData.Transactions.Clear();
        var repo = new TransactionRepository();
        var t = new Transaction(ApplicationData.ProchainIdTransaction(),
            "A supprimer", 500, TypeTransaction.Depense, null, DateTime.Today, MoyenPaiement.Especes);
        repo.Ajouter(t);

        bool ok = repo.Supprimer(t.Id);

        Assert.True(ok);
        Assert.Null(repo.ObtenirParId(t.Id));
    }

    // ── CategorieRepository ───────────────────────────────────────────────────

    [Fact]
    public void CategorieRepository_AjouterEtObtenirTout_Fonctionne()
    {
        ApplicationData.Categories.Clear();
        var repo = new CategorieRepository();
        int id = ApplicationData.ProchainIdCategorie();
        var cat = new Categorie(id, "Test cat", TypeCategorie.Depense);
        repo.Ajouter(cat);

        var liste = repo.ObtenirTout();

        Assert.Contains(liste, c => c.Nom == "Test cat");
    }

    [Fact]
    public void CategorieRepository_SupprimerIdInexistant_RetourneFalse()
    {
        ApplicationData.Categories.Clear();
        var repo = new CategorieRepository();

        bool ok = repo.Supprimer(9999);

        Assert.False(ok);
    }
}
