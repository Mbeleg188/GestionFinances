namespace GestionFinances;

public class MenuView
{
    public static string AfficherMenu()
    {
        Console.Clear(); // Nettoie la console à chaque retour au menu
        Console.WriteLine("====== GESTION FINANCES ======");
        Console.WriteLine("1. Gestion des catégories");
        Console.WriteLine("2. Gestion des transactions");
        Console.WriteLine("3. Tableau de bord financier");
        Console.WriteLine("4. Bilan mensuel");
        Console.WriteLine("5. Exporter les données");
        Console.WriteLine("0. Quitter l'application");
        Console.Write("Votre choix : _");
        return Console.ReadLine() ?? ""; // Renvoie la saisie au contrôleur
        
    }
    public static bool ConfirmerQuitterMenu(){
        Console.WriteLine("Quitter l'application ?");
        Console.WriteLine("1. Oui");
        Console.WriteLine("2. Non");

        string? confirmation = Console.ReadLine();

        if(confirmation == "1")
        {
            Console.WriteLine("Fermeture de l'application...");
            Console.ReadKey();
            return true;
        }
        return false;
    }

    public static void AfficherErreur(string message)
    {
        Console.WriteLine($"\n[Erreur] {message}");
        Console.ReadKey();
        
    }
}