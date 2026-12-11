using System.Globalization;

namespace GestionFinances;

public static class BilanView
{
    // Demande le mois et l'année sans autoriser de dépasser le mois actuel
    public static (int annee, int mois)? DemanderPeriodeBilan()
    {
        Console.Clear();
        Console.WriteLine("========== SÉLECTION DE LA PÉRIODE DU BILAN ==========");
        Console.WriteLine($"(Appuyez sur Entrée pour le mois courant : {DateTime.Today:MM/yyyy})");

        Console.Write("Mois (1 à 12) : ");
        string saisieMois = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrEmpty(saisieMois))
            return (DateTime.Today.Year, DateTime.Today.Month);

        if (!int.TryParse(saisieMois, out int mois) || mois < 1 || mois > 12)
        {
            AfficherErreur("Mois invalide. Entrez un nombre entre 1 et 12.");
            return null;
        }

        Console.Write($"Année [Entrée = {DateTime.Today.Year}] : ");
        string saisieAnnee = Console.ReadLine()?.Trim() ?? "";
        int annee = DateTime.Today.Year;
        if (!string.IsNullOrEmpty(saisieAnnee) && (!int.TryParse(saisieAnnee, out annee) || annee < 2000))
        {
            AfficherErreur("Année invalide.");
            return null;
        }

        DateTime periodeChoisie = new DateTime(annee, mois, 1);
        DateTime moisActuel = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        if (periodeChoisie > moisActuel)
        {
            AfficherErreur("Impossible de consulter un bilan pour un mois futur.");
            return null;
        }

        return (annee, mois);
    }

    public static string AfficherMenu(int annee, int mois)
    {
        Console.Clear();
        string nomMois = FormaterPeriode(annee, mois);
        Console.WriteLine("========== BILAN MENSUEL ==========");
        Console.WriteLine($"Période : {nomMois}");
        Console.WriteLine("1. Afficher le résumé financier");
        Console.WriteLine("2. Consulter la répartition des dépenses");
        Console.WriteLine("3. Changer de mois");
        Console.WriteLine("0. Retour");
        Console.WriteLine("9. Menu principal");
        Console.Write("Votre choix : ");
        return Console.ReadLine() ?? "";
    }

    public static string AfficherResumeFinancier(
        int annee, int mois, decimal revenus, decimal depenses,
        decimal resultat, decimal epargne, decimal disponible, string tauxEpargne)
    {
        Console.Clear();
        string nomMois = FormaterPeriode(annee, mois).ToUpper();
        Console.WriteLine($"========== RÉSUMÉ DE {nomMois} ==========");
        Console.WriteLine($"Total des revenus  : {revenus:N0} FCFA");
        Console.WriteLine($"Total des dépenses : {depenses:N0} FCFA");
        Console.WriteLine($"Résultat financier : {resultat:N0} FCFA");
        Console.WriteLine($"Total de l'épargne : {epargne:N0} FCFA");
        Console.WriteLine($"Disponible restant : {disponible:N0} FCFA");
        Console.WriteLine($"Taux d'épargne     : {tauxEpargne}");
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("0. Retour");
        Console.WriteLine("9. Menu principal");
        Console.Write("Votre choix : ");
        return Console.ReadLine() ?? "";
    }

    public static string AfficherRepartitionDepenses(
        List<(string Categorie, decimal Montant, double Pourcentage)> repartition,
        decimal totalDepenses)
    {
        Console.Clear();
        Console.WriteLine("========== RÉPARTITION DES DÉPENSES ==========");

        if (repartition.Count == 0)
        {
            Console.WriteLine("Aucune dépense à répartir.");
        }
        else
        {
            Console.WriteLine($"{"Catégorie",-22} {"Montant",14} {"Pourcentage",14}");
            Console.WriteLine(new string('-', 52));
            foreach (var (cat, montant, pct) in repartition)
            {
                Console.WriteLine($"{cat,-22} {montant,14:N0} {pct,12:F2} %");
            }
            Console.WriteLine(new string('-', 52));
            Console.WriteLine($"{"TOTAL",-22} {totalDepenses,14:N0} {"100,00 %",14}");
        }

        Console.WriteLine("\n0. Retour");
        Console.WriteLine("9. Menu principal");
        Console.Write("Votre choix : ");
        return Console.ReadLine() ?? "";
    }

    private static string FormaterPeriode(int annee, int mois)
    {
        string brut = new DateTime(annee, mois, 1).ToString("MMMM yyyy", new CultureInfo("fr-FR"));
        return char.ToUpper(brut[0]) + brut.Substring(1);
    }

    public static void AfficherErreur(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n[Erreur] {message}");
        Console.ResetColor();
        Console.ReadKey();
    }
}
