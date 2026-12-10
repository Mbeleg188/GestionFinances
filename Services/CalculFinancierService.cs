namespace GestionFinances;

/// <summary>
/// Calculs financiers agrégés utilisés par le tableau de bord.
/// </summary>
public class CalculFinancierService
{
    // ── Totaux globaux ─────────────────────────────────────────────────────────
    public decimal TotalRevenus() =>
        ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Revenu)
            .Sum(t => t.Montant);

    public decimal TotalDepenses() =>
        ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Depense)
            .Sum(t => t.Montant);

    public decimal TotalEpargne() =>
        ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Epargne)
            .Sum(t => t.Montant);

    public decimal Solde() => TotalRevenus() - TotalDepenses() - TotalEpargne();

    // ── Totaux pour un mois donné ──────────────────────────────────────────────
    public decimal RevenusParMois(int annee, int mois) =>
        ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Revenu
                     && t.Date.Year == annee && t.Date.Month == mois)
            .Sum(t => t.Montant);

    public decimal DepensesParMois(int annee, int mois) =>
        ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Depense
                     && t.Date.Year == annee && t.Date.Month == mois)
            .Sum(t => t.Montant);

    public decimal SoldeParMois(int annee, int mois) =>
        RevenusParMois(annee, mois) - DepensesParMois(annee, mois);

    // ── Répartition des dépenses par catégorie ─────────────────────────────────
    public List<(string Categorie, decimal Montant, double Pourcentage)> RepartitionDepenses()
    {
        decimal total = TotalDepenses();
        if (total == 0) return new();

        return ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Depense)
            .GroupBy(t => t.Categorie?.Nom ?? "Sans catégorie")
            .Select(g =>
            {
                decimal montant = g.Sum(t => t.Montant);
                double pct = (double)(montant / total) * 100;
                return (g.Key, montant, pct);
            })
            .OrderByDescending(x => x.montant)
            .ToList();
    }

    // ── Répartition des revenus par catégorie ──────────────────────────────────
    public List<(string Categorie, decimal Montant, double Pourcentage)> RepartitionRevenus()
    {
        decimal total = TotalRevenus();
        if (total == 0) return new();

        return ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Revenu)
            .GroupBy(t => t.Categorie?.Nom ?? "Sans catégorie")
            .Select(g =>
            {
                decimal montant = g.Sum(t => t.Montant);
                double pct = (double)(montant / total) * 100;
                return (g.Key, montant, pct);
            })
            .OrderByDescending(x => x.montant)
            .ToList();
    }

    // ── Top 5 dépenses ─────────────────────────────────────────────────────────
    public List<Transaction> TopDepenses(int n = 5) =>
        ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Depense)
            .OrderByDescending(t => t.Montant)
            .Take(n)
            .ToList();

    // ── Évolution mensuelle (12 derniers mois) ─────────────────────────────────
    public List<(string Mois, decimal Revenus, decimal Depenses, decimal Solde)> EvolutionMensuelle()
    {
        var result = new List<(string, decimal, decimal, decimal)>();
        DateTime now = DateTime.Today;

        for (int i = 11; i >= 0; i--)
        {
            DateTime mois = now.AddMonths(-i);
            decimal rev = RevenusParMois(mois.Year, mois.Month);
            decimal dep = DepensesParMois(mois.Year, mois.Month);
            decimal sol = rev - dep;
            string label = mois.ToString("MMM yyyy");
            result.Add((label, rev, dep, sol));
        }

        return result;
    }

    // ── Nombre de transactions ─────────────────────────────────────────────────
    public int NombreTransactions() => ApplicationData.Transactions.Count;

    public int NombreTransactionsParMois(int annee, int mois) =>
        ApplicationData.Transactions
            .Count(t => t.Date.Year == annee && t.Date.Month == mois);

    // ── Moyenne des dépenses par transaction ───────────────────────────────────
    public decimal MoyenneDepenses()
    {
        var depenses = ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Depense)
            .ToList();
        if (depenses.Count == 0) return 0;
        return depenses.Average(t => t.Montant);
    }

    // ── Taux d'épargne ────────────────────────────────────────────────────────
    public double TauxEpargne()
    {
        decimal rev = TotalRevenus();
        if (rev == 0) return 0;
        return (double)(Solde() / rev) * 100;
    }
}
