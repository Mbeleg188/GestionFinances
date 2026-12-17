using GestionFinances;

namespace GestionFinances.Tests;

public class CategorieServiceTests
{
    private static CategorieServiceImpl CreerService()
    {
        ApplicationData.Categories.Clear();
        return new CategorieServiceImpl();
    }

    // ── Ajouter ───────────────────────────────────────────────────────────────

    [Fact]
    public void Ajouter_NouvelleCategorie_EstDansLaListe()
    {
        var svc = CreerService();
        var cat = new Categorie(ApplicationData.ProchainIdCategorie(), "Alimentation", TypeCategorie.Depense);

        bool resultat = svc.Ajouter(cat);

        Assert.True(resultat);
        Assert.Contains(ApplicationData.Categories, c => c.Nom == "Alimentation");
    }

    [Fact]
    public void Ajouter_DoublonMemeNomMemeType_Echoue()
    {
        var svc = CreerService();
        var cat1 = new Categorie(ApplicationData.ProchainIdCategorie(), "Salaire", TypeCategorie.Revenu);
        var cat2 = new Categorie(ApplicationData.ProchainIdCategorie(), "Salaire", TypeCategorie.Revenu);

        svc.Ajouter(cat1);
        bool resultat = svc.Ajouter(cat2);

        Assert.False(resultat);
        Assert.Single(ApplicationData.Categories.Where(c => c.Nom == "Salaire"));
    }

    [Fact]
    public void Ajouter_MemeNomTypesDifferents_Accepte()
    {
        var svc = CreerService();
        var cat1 = new Categorie(ApplicationData.ProchainIdCategorie(), "Prime", TypeCategorie.Revenu);
        var cat2 = new Categorie(ApplicationData.ProchainIdCategorie(), "Prime", TypeCategorie.Depense);

        svc.Ajouter(cat1);
        bool resultat = svc.Ajouter(cat2);

        Assert.True(resultat);
    }

    // ── Désactiver / Réactiver ────────────────────────────────────────────────

    [Fact]
    public void Desactiver_CategorieActive_PasseInactive()
    {
        ApplicationData.Categories.Clear();
        int id = ApplicationData.ProchainIdCategorie();
        ApplicationData.Categories.Add(new Categorie(id, "Transport", TypeCategorie.Depense));

        bool resultat = GestionCategorieService.DesactiverCategorie(id);
        var cat = ApplicationData.Categories.First(c => c.Id == id);

        Assert.True(resultat);
        Assert.False(cat.Active);
    }

    [Fact]
    public void Reactiver_CategorieInactive_RepasseActive()
    {
        ApplicationData.Categories.Clear();
        int id = ApplicationData.ProchainIdCategorie();
        var cat = new Categorie(id, "Loisirs", TypeCategorie.Depense);
        ApplicationData.Categories.Add(cat);
        cat.Desactiver();

        bool resultat = GestionCategorieService.ReactiverCategorie(id);

        Assert.True(resultat);
        Assert.True(cat.Active);
    }

    // ── Supprimer ─────────────────────────────────────────────────────────────

    [Fact]
    public void Supprimer_NonUtilisee_Reussit()
    {
        ApplicationData.Categories.Clear();
        ApplicationData.Transactions.Clear();
        int id = ApplicationData.ProchainIdCategorie();
        ApplicationData.Categories.Add(new Categorie(id, "ASupprimer", TypeCategorie.Depense));

        bool resultat = GestionCategorieService.SupprimerCategorie(id);

        Assert.True(resultat);
        Assert.DoesNotContain(ApplicationData.Categories, c => c.Id == id);
    }

    [Fact]
    public void Supprimer_UtiliseeParTransaction_Echoue()
    {
        ApplicationData.Categories.Clear();
        ApplicationData.Transactions.Clear();
        int id = ApplicationData.ProchainIdCategorie();
        var cat = new Categorie(id, "Utilisee", TypeCategorie.Depense);
        ApplicationData.Categories.Add(cat);

        // Ajouter une transaction qui utilise cette catégorie
        ApplicationData.Transactions.Add(new Transaction(
            ApplicationData.ProchainIdTransaction(),
            "Test", 1000, TypeTransaction.Depense, cat, DateTime.Today, MoyenPaiement.Especes));

        bool resultat = GestionCategorieService.SupprimerCategorie(id);

        Assert.False(resultat);
        Assert.Contains(ApplicationData.Categories, c => c.Id == id);
    }
}
