namespace GestionFinances;

public static class CategorieController
{
    public static void Demarrer()
    {
        bool continuer = true;
        while (continuer)
        {
            string choix = CategoryView.AfficherMenu();
            switch (choix)
            {
                case "1": AjouterCategorie();                                                   break;
                case "2": CategoryView.AfficherListe(GestionCategorieService.ObtenirCategories()); break;
                case "3": ModifierCategorie();                                                  break;
                case "4": SupprimerCategorie();                                                 break;
                case "5": DesactiverCategorie();                                                break;
                case "6": ReactiverCategorie();                                                 break;
                case "0":
                case "9": continuer = false;                                                    break;
                default:  CategoryView.AfficherErreur("Choix invalide !");                     break;
            }
        }
    }

    // ── Ajouter ───────────────────────────────────────────────────────────────
    private static void AjouterCategorie()
    {
        var (nom, choixType) = CategoryView.SaisirAjout();

        TypeCategorie type;
        if      (choixType == "1") type = TypeCategorie.Revenu;
        else if (choixType == "2") type = TypeCategorie.Depense;
        else { CategoryView.AfficherErreur("Type invalide !"); return; }

        try
        {
            GestionCategorieService.AjouterCategorie(nom, type);
            CategoryView.AfficherMessage("Catégorie ajoutée avec succès !");
        }
        catch (CategorieInvalideException ex)
        {
            CategoryView.AfficherErreur(ex.Message);
        }
    }

    // ── Modifier ──────────────────────────────────────────────────────────────
    private static void ModifierCategorie()
    {
        CategoryView.AfficherListe(GestionCategorieService.ObtenirCategories(), attendreTouche: false);

        if (!int.TryParse(CategoryView.SaisirId("modifier"), out int id))
        {
            CategoryView.AfficherErreur("Identifiant invalide !");
            return;
        }

        string nouveauNom = CategoryView.SaisirNouveauNom();

        try
        {
            GestionCategorieService.ModifierCategorie(id, nouveauNom);
            CategoryView.AfficherMessage("Catégorie modifiée avec succès !");
        }
        catch (CategorieIntrouvableException ex)
        {
            CategoryView.AfficherErreur(ex.Message);
        }
        catch (CategorieInvalideException ex)
        {
            CategoryView.AfficherErreur(ex.Message);
        }
    }

    // ── Supprimer ─────────────────────────────────────────────────────────────
    private static void SupprimerCategorie()
    {
        CategoryView.AfficherListe(GestionCategorieService.ObtenirCategories(), attendreTouche: false);

        if (!int.TryParse(CategoryView.SaisirId("supprimer"), out int id))
        {
            CategoryView.AfficherErreur("Identifiant invalide !");
            return;
        }

        Categorie? categorie;
        try
        {
            categorie = GestionCategorieService.RechercherCategorie(id);
        }
        catch (CategorieIntrouvableException ex)
        {
            CategoryView.AfficherErreur(ex.Message);
            return;
        }

        if (!CategoryView.ConfirmerSuppression(categorie))
        {
            CategoryView.AfficherMessage("Suppression annulée.");
            return;
        }

        try
        {
            GestionCategorieService.SupprimerCategorie(id);
            CategoryView.AfficherMessage("Catégorie supprimée avec succès !");
        }
        catch (CategorieSupprimerException ex)
        {
            CategoryView.AfficherErreur(ex.Message);
        }
    }

    // ── Désactiver ────────────────────────────────────────────────────────────
    private static void DesactiverCategorie()
    {
        CategoryView.AfficherListe(GestionCategorieService.ObtenirCategories(), attendreTouche: false);

        if (!int.TryParse(CategoryView.SaisirId("désactiver"), out int id))
        {
            CategoryView.AfficherErreur("Identifiant invalide !");
            return;
        }

        try
        {
            GestionCategorieService.DesactiverCategorie(id);
            CategoryView.AfficherMessage("Catégorie désactivée avec succès !");
        }
        catch (CategorieIntrouvableException ex) { CategoryView.AfficherErreur(ex.Message); }
        catch (CategorieInvalideException ex)    { CategoryView.AfficherErreur(ex.Message); }
    }

    // ── Réactiver ─────────────────────────────────────────────────────────────
    private static void ReactiverCategorie()
    {
        CategoryView.AfficherListe(GestionCategorieService.ObtenirCategories(), attendreTouche: false);

        if (!int.TryParse(CategoryView.SaisirId("réactiver"), out int id))
        {
            CategoryView.AfficherErreur("Identifiant invalide !");
            return;
        }

        try
        {
            GestionCategorieService.ReactiverCategorie(id);
            CategoryView.AfficherMessage("Catégorie réactivée avec succès !");
        }
        catch (CategorieIntrouvableException ex) { CategoryView.AfficherErreur(ex.Message); }
        catch (CategorieInvalideException ex)    { CategoryView.AfficherErreur(ex.Message); }
    }
}
