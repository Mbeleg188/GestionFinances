
namespace GestionFinances;

public class CategorieController
{
    private GestionCategorieService service;

    public CategorieController()
    {
        service = new GestionCategorieService();
    }

    public void Demarrer()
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
                    AfficherCategories();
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
                    Console.WriteLine("Choix invalide !");
                    break;
            }
        }
    }

    private void AjouterCategorie()
    {
        Console.Write("Entrez le nom de la catégorie : ");
        string nom = Console.ReadLine() ?? "";

        Console.WriteLine("Choisissez le type de catégorie :");
        Console.WriteLine("1. Revenu");
        Console.WriteLine("2. Dépense");
        Console.Write("Votre choix : ");

        string choixType = Console.ReadLine() ?? "";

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
            Console.WriteLine("Type invalide !");
            return;
        }

        bool resultat = service.AjouterCategorie(nom, type);

        if (resultat)
        {
            Console.WriteLine("Catégorie ajoutée avec succès !");
        }
        else
        {
            Console.WriteLine("Impossible d'ajouter cette catégorie.");
        }
    }

    private void AfficherCategories()
    {
        List<Categorie> categories = service.ObtenirCategories();

        if (categories.Count == 0)
        {
            Console.WriteLine("Aucune catégorie enregistrée.");
            return;
        }

        foreach (Categorie categorie in categories)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine($"ID : {categorie.Id}");
            Console.WriteLine($"Nom : {categorie.Nom}");
            Console.WriteLine($"Type : {categorie.Type}");
            Console.WriteLine($"Statut : {(categorie.Active ? "Active" : "Inactive")}");
        }
    }

    private void ModifierCategorie()
    {
        AfficherCategories();

        Console.Write("Entrez l'ID de la catégorie à modifier : ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Identifiant invalide !");
            return;
        }

        Console.Write("Entrez le nouveau nom : ");
        string nouveauNom = Console.ReadLine() ?? "";

        bool resultat = service.ModifierCategorie(id, nouveauNom);

        if (resultat)
        {
            Console.WriteLine("Catégorie modifiée avec succès !");
        }
        else
        {
            Console.WriteLine("Modification impossible. Vérifiez l'ID ou le nom.");
        }
    }

    private void SupprimerCategorie()
    {
        AfficherCategories();

        Console.Write("Entrez l'ID de la catégorie à supprimer : ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Identifiant invalide !");
            return;
        }

        Categorie? categorie = service.RechercherCategorie(id);

        if (categorie == null)
        {
            Console.WriteLine("Catégorie introuvable !");
            return;
        }

        Console.Write("Voulez-vous vraiment supprimer cette catégorie ? (O/N) : ");
        string confirmation = Console.ReadLine() ?? "";

        if (confirmation.Trim().ToUpper() != "O")
        {
            Console.WriteLine("Suppression annulée.");
            return;
        }

        bool resultat = service.SupprimerCategorie(id);

        if (resultat)
        {
            Console.WriteLine("Catégorie supprimée avec succès !");
        }
        else
        {
            Console.WriteLine("Impossible de supprimer cette catégorie : elle est utilisée dans une transaction.");
        }
    }

    private void DesactiverCategorie()
    {
        AfficherCategories();

        Console.Write("Entrez l'ID de la catégorie à désactiver : ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Identifiant invalide !");
            return;
        }

        bool resultat = service.DesactiverCategorie(id);

        if (resultat)
        {
            Console.WriteLine("Catégorie désactivée avec succès !");
        }
        else
        {
            Console.WriteLine("Désactivation impossible. Vérifiez l'ID ou le statut.");
        }
    }

    private void ReactiverCategorie()
    {
        AfficherCategories();

        Console.Write("Entrez l'ID de la catégorie à réactiver : ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Identifiant invalide !");
            return;
        }

        bool resultat = service.ReactiverCategorie(id);

        if (resultat)
        {
            Console.WriteLine("Catégorie réactivée avec succès !");
        }
        else
        {
            Console.WriteLine("Réactivation impossible. Vérifiez l'ID ou le statut.");
        }
    }
}
