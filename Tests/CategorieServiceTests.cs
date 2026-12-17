using GestionFinances;

namespace GestionFinances.Tests;

public class CategorieServiceTests
{
    // ── Ajouter ───────────────────────────────────────────────────────────────

    [Fact]
    public void Ajouter_NouvelleCategorie_EstDansLaListe()
    {
        ApplicationData.Categories.Clear();

        GestionCategorieService.AjouterCategorie("Alimentation", TypeCategorie.Depense);

        Assert.Contains(ApplicationData.Categories, c => c.Nom == "Alimentation");
    }

    [Fact]
    public void Ajouter_DoublonMemeNomMemeType_LeveException()
    {
        ApplicationData.Categories.Clear();
        GestionCategorieService.AjouterCategorie("Salaire", TypeCategorie.Revenu);

        Assert.Throws<CategorieInvalideException>(() =>
            GestionCategorieService.AjouterCategorie("Salaire", TypeCategorie.Revenu));
    }

    [Fact]
    public void Ajouter_MemeNomTypesDifferents_Accepte()
    {
        ApplicationData.Categories.Clear();
        GestionCategorieService.AjouterCategorie("Prime", TypeCategorie.Revenu);

        // Ne doit pas lever d'exception
        GestionCategorieService.AjouterCategorie("Prime", TypeCategorie.Depense);

        Assert.Equal(2, ApplicationData.Categories.Count(c => c.Nom == "Prime"));
    }

    [Fact]
    public void Ajouter_NomVide_LeveException()
    {
        ApplicationData.Categories.Clear();

        Assert.Throws<CategorieInvalideException>(() =>
            GestionCategorieService.AjouterCategorie("   ", TypeCategorie.Depense));
    }

    // ── RechercherCategorie ───────────────────────────────────────────────────

    [Fact]
    public void RechercherCategorie_IdInexistant_LeveException()
    {
        ApplicationData.Categories.Clear();

        Assert.Throws<CategorieIntrouvableException>(() =>
            GestionCategorieService.RechercherCategorie(9999));
    }

    // ── Désactiver / Réactiver ────────────────────────────────────────────────

    [Fact]
    public void Desactiver_CategorieActive_PasseInactive()
    {
        ApplicationData.Categories.Clear();
        GestionCategorieService.AjouterCategorie("Transport", TypeCategorie.Depense);
        int id = ApplicationData.Categories.First(c => c.Nom == "Transport").Id;

        GestionCategorieService.DesactiverCategorie(id);

        Assert.False(ApplicationData.Categories.First(c => c.Id == id).Active);
    }

    [Fact]
    public void Desactiver_CategorieDejaInactive_LeveException()
    {
        ApplicationData.Categories.Clear();
        GestionCategorieService.AjouterCategorie("Loisirs", TypeCategorie.Depense);
        int id = ApplicationData.Categories.First(c => c.Nom == "Loisirs").Id;
        GestionCategorieService.DesactiverCategorie(id);

        Assert.Throws<CategorieInvalideException>(() =>
            GestionCategorieService.DesactiverCategorie(id));
    }

    [Fact]
    public void Reactiver_CategorieInactive_RepasseActive()
    {
        ApplicationData.Categories.Clear();
        GestionCategorieService.AjouterCategorie("Loisirs", TypeCategorie.Depense);
        int id = ApplicationData.Categories.First(c => c.Nom == "Loisirs").Id;
        GestionCategorieService.DesactiverCategorie(id);

        GestionCategorieService.ReactiverCategorie(id);

        Assert.True(ApplicationData.Categories.First(c => c.Id == id).Active);
    }

    // ── Supprimer ─────────────────────────────────────────────────────────────

    [Fact]
    public void Supprimer_NonUtilisee_Reussit()
    {
        ApplicationData.Categories.Clear();
        ApplicationData.Transactions.Clear();
        GestionCategorieService.AjouterCategorie("ASupprimer", TypeCategorie.Depense);
        int id = ApplicationData.Categories.First(c => c.Nom == "ASupprimer").Id;

        GestionCategorieService.SupprimerCategorie(id);

        Assert.DoesNotContain(ApplicationData.Categories, c => c.Id == id);
    }

    [Fact]
    public void Supprimer_UtiliseeParTransaction_LeveException()
    {
        ApplicationData.Categories.Clear();
        ApplicationData.Transactions.Clear();
        GestionCategorieService.AjouterCategorie("Utilisee", TypeCategorie.Depense);
        var cat = ApplicationData.Categories.First(c => c.Nom == "Utilisee");

        ApplicationData.Transactions.Add(new Transaction(
            ApplicationData.ProchainIdTransaction(),
            "Test", 1000, TypeTransaction.Depense, cat, DateTime.Today, MoyenPaiement.Especes));

        Assert.Throws<CategorieSupprimerException>(() =>
            GestionCategorieService.SupprimerCategorie(cat.Id));
    }
}
