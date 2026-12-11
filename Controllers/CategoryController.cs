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
                case "1":
                    AjouterCategorie();
                    break;

                case "2":
                    CategoryView.AfficherListe(GestionCategorieService.ObtenirCategories());
                    break;

                case "3":
                    ModifierCategorie();
                    break;

                case "4":
                    SupprimerCategorie();
                    break;

                case "5":
                    DesactiverCategorie();
                    break;

                case "6":
                    ReactiverCategorie();
                    break;

                case "0":
                case "9":
                    continuer = false;
                    break;

                default:
                    CategoryView.AfficherErreur("Choix invalide !");
                    break;
            }
        }
    }

    private static void AjouterCategorie()
    {
        var (nom, choixType) = CategoryView.SaisirAjout();

        TypeCategorie type;

        if (choixType == "1")
        {
            type = TypeCategorie.Revenu;
        }
        else if (choixType == "2")
        {
            type = TypeCategorie.Depense;
        }
        else
        {
            CategoryView.AfficherErreur("Type invalide !");
            return;
        }

        if (GestionCategorieService.AjouterCategorie(nom, type))
            CategoryView.AfficherMessage("Catégorie ajoutée avec succès !");
        else
            CategoryView.AfficherErreur("Impossible d'ajouter cette catégorie (nom vide ou doublon).");
    }

    private static void ModifierCategorie()
    {
        CategoryView.AfficherListe(GestionCategorieService.ObtenirCategories(), attendreTouche: false);

        if (!int.TryParse(CategoryView.SaisirId("modifier"), out int id))
        {
            CategoryView.AfficherErreur("Identifiant invalide !");
            return;
        }

        string nouveauNom = CategoryView.SaisirNouveauNom();

        if (GestionCategorieService.ModifierCategorie(id, nouveauNom))
            CategoryView.AfficherMessage("Catégorie modifiée avec succès !");
        else
            CategoryView.AfficherErreur("Modification impossible. Vérifiez l'ID ou le nom.");
    }

    private static void SupprimerCategorie()
    {
        CategoryView.AfficherListe(GestionCategorieService.ObtenirCategories(), attendreTouche: false);

        if (!int.TryParse(CategoryView.SaisirId("supprimer"), out int id))
        {
            CategoryView.AfficherErreur("Identifiant invalide !");
            return;
        }

        Categorie? categorie = GestionCategorieService.RechercherCategorie(id);

        if (categorie == null)
        {
            CategoryView.AfficherErreur("Catégorie introuvable !");
            return;
        }

        if (!CategoryView.ConfirmerSuppression(categorie))
        {
            CategoryView.AfficherMessage("Suppression annulée.");
            return;
        }

        if (GestionCategorieService.SupprimerCategorie(id))
            CategoryView.AfficherMessage("Catégorie supprimée avec succès !");
        else
            CategoryView.AfficherErreur("Impossible de supprimer : cette catégorie est utilisée dans une transaction.");
    }

    private static void DesactiverCategorie()
    {
        CategoryView.AfficherListe(GestionCategorieService.ObtenirCategories(), attendreTouche: false);

        if (!int.TryParse(CategoryView.SaisirId("désactiver"), out int id))
        {
            CategoryView.AfficherErreur("Identifiant invalide !");
            return;
        }

        if (GestionCategorieService.DesactiverCategorie(id))
            CategoryView.AfficherMessage("Catégorie désactivée avec succès !");
        else
            CategoryView.AfficherErreur("Désactivation impossible. Vérifiez l'ID ou le statut.");
    }

    private static void ReactiverCategorie()
    {
        CategoryView.AfficherListe(GestionCategorieService.ObtenirCategories(), attendreTouche: false);

        if (!int.TryParse(CategoryView.SaisirId("réactiver"), out int id))
        {
            CategoryView.AfficherErreur("Identifiant invalide !");
            return;
        }

        if (GestionCategorieService.ReactiverCategorie(id))
            CategoryView.AfficherMessage("Catégorie réactivée avec succès !");
        else
            CategoryView.AfficherErreur("Réactivation impossible. Vérifiez l'ID ou le statut.");
    }
}
