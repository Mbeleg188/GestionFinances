namespace GestionFinances;

public static class CategoryView
{
    public static string AfficherMenu()
    {
        Console.Clear();
        Console.WriteLine("====== GESTION DES CATÉGORIES ======");
        Console.WriteLine("1. Ajouter une catégorie");
        Console.WriteLine("2. Afficher les catégories");
        Console.WriteLine("3. Modifier une catégorie");
        Console.WriteLine("4. Supprimer une catégorie");
        Console.WriteLine("5. Désactiver une catégorie");
        Console.WriteLine("6. Réactiver une catégorie");
        Console.WriteLine("0. Retour");
        Console.WriteLine("9. Menu principal");
        Console.Write("Votre choix : ");

        return Console.ReadLine() ?? "";
    }

    public static void AfficherListe(List<Categorie> categories, bool attendreTouche = true)
    {
        if (categories.Count == 0)
        {
            Console.WriteLine("\nAucune catégorie enregistrée.");
            if (attendreTouche) Console.ReadKey();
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

        if (attendreTouche)
        {
            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
        }
    }

    public static (string nom, string choixType) SaisirAjout()
    {
        Console.Write("Entrez le nom de la catégorie : ");
        string nom = Console.ReadLine() ?? "";

        Console.WriteLine("Choisissez le type de catégorie :");
        Console.WriteLine("1. Revenu");
        Console.WriteLine("2. Dépense");
        Console.Write("Votre choix : ");
        string choixType = Console.ReadLine() ?? "";

        return (nom, choixType);
    }

    public static string SaisirId(string action)
    {
        Console.Write($"\nEntrez l'ID de la catégorie à {action} : ");
        return Console.ReadLine() ?? "";
    }

    public static string SaisirNouveauNom()
    {
        Console.Write("Entrez le nouveau nom : ");
        return Console.ReadLine() ?? "";
    }

    public static bool ConfirmerSuppression(Categorie categorie)
    {
        Console.Write($"Voulez-vous vraiment supprimer « {categorie.Nom} » ? (O/N) : ");
        string confirmation = Console.ReadLine() ?? "";
        return confirmation.Trim().ToUpper() == "O";
    }

    public static void AfficherMessage(string message)
    {
        Console.WriteLine($"\n{message}");
        Console.ReadKey();
    }

    public static void AfficherErreur(string message)
    {
        Console.WriteLine($"\n[Erreur] {message}");
        Console.ReadKey();
    }
}
