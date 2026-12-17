namespace GestionFinances;

public class CalculFinancierService
{
    // Totaux globaux
    public decimal TotalRevenus() =>
        ApplicationData.Transactions.Where(t => t.Type == TypeTransaction.Revenu).Sum(t => t.Montant);

    public decimal TotalDepenses() =>
        ApplicationData.Transactions.Where(t => t.Type == TypeTransaction.Depense).Sum(t => t.Montant);

    public decimal TotalEpargne() =>
        ApplicationData.Transactions.Where(t => t.Type == TypeTransaction.Epargne).Sum(t => t.Montant);

    public decimal ResultatGlobal() => TotalRevenus() - TotalDepenses();

    public decimal Solde() => TotalRevenus() - TotalDepenses() - TotalEpargne();

    // Totaux pour un mois et une année donnés
    public decimal RevenusParMois(int annee, int mois) =>
        ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Revenu && t.Date.Year == annee && t.Date.Month == mois)
            .Sum(t => t.Montant);

    public decimal DepensesParMois(int annee, int mois) =>
        ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Depense && t.Date.Year == annee && t.Date.Month == mois)
            .Sum(t => t.Montant);

    public decimal EpargneParMois(int annee, int mois) =>
        ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Epargne && t.Date.Year == annee && t.Date.Month == mois)
            .Sum(t => t.Montant);

    public decimal ResultatParMois(int annee, int mois) =>
        RevenusParMois(annee, mois) - DepensesParMois(annee, mois);

    public decimal DisponibleParMois(int annee, int mois) =>
        RevenusParMois(annee, mois) - DepensesParMois(annee, mois) - EpargneParMois(annee, mois);

    public string TauxEpargneParMoisFormate(int annee, int mois)
    {
        decimal rev = RevenusParMois(annee, mois);
        if (rev <= 0) return "non calculable";
        double taux = (double)(EpargneParMois(annee, mois) / rev) * 100;
        return $"{taux:F2} %";
    }

    public string TauxEpargneGlobalFormate()
    {
        decimal rev = TotalRevenus();
        if (rev <= 0) return "non calculable";
        double taux = (double)(TotalEpargne() / rev) * 100;
        return $"{taux:F2} %";
    }

    // Répartition des dépenses par catégorie (global et par mois)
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

    public List<(string Categorie, decimal Montant, double Pourcentage)> RepartitionDepensesParMois(int annee, int mois)
    {
        var depensesMois = ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Depense && t.Date.Year == annee && t.Date.Month == mois)
            .ToList();

        decimal total = depensesMois.Sum(t => t.Montant);
        if (total == 0) return new();

        return depensesMois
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

    public List<Transaction> TopDepenses(int n = 5) =>
        ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Depense)
            .OrderByDescending(t => t.Montant)
            .Take(n)
            .ToList();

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

    public int NombreTransactions() => ApplicationData.Transactions.Count;

    public int NombreTransactionsParMois(int annee, int mois) =>
        ApplicationData.Transactions.Count(t => t.Date.Year == annee && t.Date.Month == mois);

    public decimal MoyenneDepenses()
    {
        var depenses = ApplicationData.Transactions.Where(t => t.Type == TypeTransaction.Depense).ToList();
        return depenses.Count == 0 ? 0 : depenses.Average(t => t.Montant);
    }
}
