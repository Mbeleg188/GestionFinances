using System.Globalization;

namespace GestionFinances;

public class TableauBord
{
    public static string AfficherMenu()
    {
        Console.Clear();
        Console.WriteLine("====== TABLEAU DE BORD FINANCIER ======");
        Console.WriteLine("1. Vue d'ensemble (solde, revenus, dépenses)");
        Console.WriteLine("2. Répartition des dépenses par catégorie");
        Console.WriteLine("3. Répartition des revenus par catégorie");
        Console.WriteLine("4. Top 5 des dépenses les plus élevées");
        Console.WriteLine("5. Évolution mensuelle (12 derniers mois)");
        Console.WriteLine("6. Synthèse du mois en cours");
        Console.WriteLine("0. Retour");
        Console.WriteLine("9. Menu principal");
        Console.Write("Votre choix : ");
        return Console.ReadLine() ?? "";
    }

    public static void AfficherVueEnsemble(
        decimal revenus, decimal depenses, decimal resultat, decimal epargne,
        decimal disponible, int nbTransactions, string tauxEpargneFormate, decimal moyenneDepenses)
    {
        Console.Clear();
        Console.WriteLine("========== VUE D'ENSEMBLE FINANCIÈRE ==========");
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  Revenus totaux      : {revenus,15:N0} FCFA");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  Dépenses totales    : {depenses,15:N0} FCFA");
        Console.ResetColor();

        Console.WriteLine($"  Résultat financier  : {resultat,15:N0} FCFA");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  Épargne totale      : {epargne,15:N0} FCFA");
        Console.ResetColor();

        Console.WriteLine(new string('-', 46));

        Console.ForegroundColor = disponible >= 0 ? ConsoleColor.Cyan : ConsoleColor.Yellow;
        Console.WriteLine($"  Disponible restant  : {disponible,15:N0} FCFA");
        Console.ResetColor();

        Console.WriteLine();
        Console.WriteLine($"  Nb. transactions    : {nbTransactions,15}");
        Console.WriteLine($"  Moyenne dépense     : {moyenneDepenses,15:N0} FCFA");
        Console.WriteLine($"  Taux d'épargne      : {tauxEpargneFormate,15}");

        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    public static void AfficherRepartition(
        List<(string Categorie, decimal Montant, double Pourcentage)> repartition,
        string titre)
    {
        Console.Clear();
        Console.WriteLine($"====== {titre} ======");
        Console.WriteLine();

        if (repartition.Count == 0)
        {
            Console.WriteLine("Aucune donnée disponible.");
            Console.WriteLine("\nAppuyez sur une touche...");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"  {"Catégorie",-25} {"Montant",15} {"Part",8}  Progression");
        Console.WriteLine(new string('-', 70));

        foreach (var (cat, montant, pct) in repartition)
        {
            int barres = (int)(pct / 2.5);
            string barre = new string('#', barres);
            Console.Write($"  {cat,-25} {montant,12:N0} FCFA {pct,6:F2}%  ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(barre);
            Console.ResetColor();
        }

        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    public static void AfficherTopDepenses(List<Transaction> transactions)
    {
        Console.Clear();
        Console.WriteLine("====== TOP 5 DES DÉPENSES LES PLUS ÉLEVÉES ======");
        Console.WriteLine();

        if (transactions.Count == 0)
        {
            Console.WriteLine("Aucune dépense enregistrée.");
            Console.WriteLine("\nAppuyez sur une touche...");
            Console.ReadKey();
            return;
        }

        int rang = 1;
        foreach (var t in transactions)
        {
            Console.Write($"  #{rang++}  ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"{t.Montant,12:N0} FCFA");
            Console.ResetColor();
            Console.WriteLine($"  {t.Description,-25}  {t.Date:dd/MM/yyyy}  [{t.Categorie?.Nom ?? "Sans catégorie"}]");
        }

        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    public static void AfficherEvolutionMensuelle(
        List<(string Mois, decimal Revenus, decimal Depenses, decimal Solde)> evolution)
    {
        Console.Clear();
        Console.WriteLine("====== ÉVOLUTION MENSUELLE (12 DERNIERS MOIS) ======");
        Console.WriteLine();
        Console.WriteLine($"  {"Mois",-12} {"Revenus",14} {"Dépenses",14} {"Résultat",14}");
        Console.WriteLine(new string('-', 58));

        foreach (var (mois, rev, dep, sol) in evolution)
        {
            Console.Write($"  {mois,-12}");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($" {rev,12:N0}  ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($" {dep,12:N0}  ");

            Console.ForegroundColor = sol >= 0 ? ConsoleColor.Cyan : ConsoleColor.Yellow;
            Console.WriteLine($" {sol,12:N0}");
            Console.ResetColor();
        }

        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    public static void AfficherStatsMoisCourant(
        decimal revenus, decimal depenses, decimal resultat, decimal epargne,
        decimal disponible, string tauxEpargneFormate, int annee, int mois)
    {
        Console.Clear();
        string nomMois = new DateTime(annee, mois, 1).ToString("MMMM yyyy", new CultureInfo("fr-FR"));
        Console.WriteLine($"========== TABLEAU DE BORD : {nomMois.ToUpper()} ==========");
        Console.WriteLine($"Revenus totaux     : {revenus:N0} FCFA");
        Console.WriteLine($"Dépenses totales   : {depenses:N0} FCFA");
        Console.WriteLine($"Résultat financier : {resultat:N0} FCFA");
        Console.WriteLine($"Épargne            : {epargne:N0} FCFA");
        Console.WriteLine($"Disponible restant : {disponible:N0} FCFA");
        Console.WriteLine($"Taux d'épargne     : {tauxEpargneFormate}");
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    public static void AfficherAucuneDonnee()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[Attention] Aucune transaction enregistrée.");
        Console.WriteLine("Ajoutez des transactions pour consulter le tableau de bord.");
        Console.ResetColor();
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }
}
