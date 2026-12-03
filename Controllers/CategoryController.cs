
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

            case "0":
                continuer = false;
                break;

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
}