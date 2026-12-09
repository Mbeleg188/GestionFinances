namespace GestionFinances;

public class TableauBord
{
    // ── Menu principal du tableau de bord ──────────────────────────────────────
    public static string AfficherMenu()
    {
        Console.Clear();
        Console.WriteLine("====== TABLEAU DE BORD FINANCIER ======");
        Console.WriteLine("1. Vue d'ensemble (solde, revenus, dépenses)");
        Console.WriteLine("2. Répartition des dépenses par catégorie");
        Console.WriteLine("3. Répartition des revenus par catégorie");
        Console.WriteLine("4. Top 5 des dépenses les plus élevées");
        Console.WriteLine("5. Évolution mensuelle (12 derniers mois)");
        Console.WriteLine("6. Statistiques du mois en cours");
        Console.WriteLine("0. Retour");
        Console.Write("Votre choix : ");
        return Console.ReadLine() ?? "";
    }

    // ── 1. Vue d'ensemble ──────────────────────────────────────────────────────
    public static void AfficherVueEnsemble(
        decimal revenus, decimal depenses, decimal solde,
        int nbTransactions, double tauxEpargne, decimal moyenneDepenses,
        decimal epargne = 0)
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════╗");
        Console.WriteLine("║        VUE D'ENSEMBLE FINANCIÈRE         ║");
        Console.WriteLine("╚══════════════════════════════════════════╝");
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  💰 Total Revenus    : {revenus,15:F2} FCFA");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  💸 Total Dépenses   : {depenses,15:F2} FCFA");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  🏦 Total Épargne    : {epargne,15:F2} FCFA");
        Console.ResetColor();

        Console.WriteLine(new string('─', 44));

        if (solde >= 0)
            Console.ForegroundColor = ConsoleColor.Cyan;
        else
            Console.ForegroundColor = ConsoleColor.Yellow;

        Console.WriteLine($"  📊 Solde            : {solde,15:F2} FCFA");
        Console.ResetColor();

        Console.WriteLine();
        Console.WriteLine($"  📋 Nb. transactions : {nbTransactions,15}");
        Console.WriteLine($"  📉 Moy. dépense     : {moyenneDepenses,15:F2} FCFA");

        string taux = $"{tauxEpargne:F1} %";
        Console.Write($"  🏦 Taux d'épargne   : {taux,15}");
        if (tauxEpargne >= 20)
        { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(" ✔ Bon"); }
        else if (tauxEpargne >= 0)
        { Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine(" ⚠ Faible"); }
        else
        { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine(" ✘ Déficit"); }
        Console.ResetColor();

        Console.WriteLine();
        Console.WriteLine("Appuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    // ── 2 & 3. Répartition (dépenses ou revenus) ──────────────────────────────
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

        Console.WriteLine($"  {"Catégorie",-25} {"Montant",15} {"Part",8}  Barre");
        Console.WriteLine(new string('─', 70));

        foreach (var (cat, montant, pct) in repartition)
        {
            int barres = (int)(pct / 2.5);
            string barre = new string('█', barres);
            Console.Write($"  {cat,-25} {montant,12:F2} FCFA {pct,6:F1}%  ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(barre);
            Console.ResetColor();
        }

        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    // ── 4. Top N dépenses ──────────────────────────────────────────────────────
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
            Console.Write($"{t.Montant,12:F2} FCFA");
            Console.ResetColor();
            Console.WriteLine($"  {t.Description,-25}  {t.Date:dd/MM/yyyy}  [{t.Categorie?.Nom ?? "Sans catégorie"}]");
        }

        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    // ── 5. Évolution mensuelle ─────────────────────────────────────────────────
    public static void AfficherEvolutionMensuelle(
        List<(string Mois, decimal Revenus, decimal Depenses, decimal Solde)> evolution)
    {
        Console.Clear();
        Console.WriteLine("====== ÉVOLUTION MENSUELLE (12 DERNIERS MOIS) ======");
        Console.WriteLine();
        Console.WriteLine($"  {"Mois",-12} {"Revenus",14} {"Dépenses",14} {"Solde",14}");
        Console.WriteLine(new string('─', 58));

        foreach (var (mois, rev, dep, sol) in evolution)
        {
            Console.Write($"  {mois,-12}");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($" {rev,12:F2}  ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($" {dep,12:F2}  ");

            Console.ForegroundColor = sol >= 0 ? ConsoleColor.Cyan : ConsoleColor.Yellow;
            Console.WriteLine($" {sol,12:F2}");
            Console.ResetColor();
        }

        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    // ── 6. Statistiques du mois en cours ──────────────────────────────────────
    public static void AfficherStatsMoisCourant(
        decimal revenus, decimal depenses, decimal solde,
        int nbTransactions, int annee, int mois)
    {
        Console.Clear();
        string nomMois = new DateTime(annee, mois, 1).ToString("MMMM yyyy");
        Console.WriteLine($"====== STATISTIQUES : {nomMois.ToUpper()} ======");
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  💰 Revenus ce mois   : {revenus,15:F2} FCFA");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  💸 Dépenses ce mois  : {depenses,15:F2} FCFA");
        Console.ResetColor();

        Console.WriteLine(new string('─', 44));

        Console.ForegroundColor = solde >= 0 ? ConsoleColor.Cyan : ConsoleColor.Yellow;
        Console.WriteLine($"  📊 Solde du mois     : {solde,15:F2} FCFA");
        Console.ResetColor();

        Console.WriteLine($"  📋 Nb. transactions  : {nbTransactions,15}");
        Console.WriteLine();

        if (nbTransactions == 0)
            Console.WriteLine("  Aucune transaction ce mois.");
        else if (solde > 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✔ Vous êtes en positif de {solde:F2} FCFA ce mois.");
        }
        else if (solde < 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ✘ Vous avez dépensé {-solde:F2} FCFA de plus que vos revenus.");
        }
        else
        {
            Console.WriteLine("  = Revenus et dépenses sont équilibrés ce mois.");
        }
        Console.ResetColor();

        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    // ── Message aucune donnée ──────────────────────────────────────────────────
    public static void AfficherAucuneDonnee()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("⚠ Aucune transaction enregistrée.");
        Console.WriteLine("  Ajoutez des transactions pour voir le tableau de bord.");
        Console.ResetColor();
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }
}
