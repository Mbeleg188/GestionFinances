namespace GestionFinances;

public static class GestionTransactionService
{
    // ── Ajouter ───────────────────────────────────────────────────────────────
    public static Transaction Ajouter(string description, decimal montant, TypeTransaction type,
                                      Categorie? categorie, DateTime date, MoyenPaiement moyen)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new TransactionInvalideException("La description ne peut pas être vide.");

        if (montant <= 0)
            throw new TransactionInvalideException("Le montant doit être strictement positif.");

        if (date > DateTime.Today)
            throw new TransactionInvalideException("La date ne peut pas être dans le futur.");

        Categorie? catValide = type == TypeTransaction.Epargne ? null : categorie;
        var t = new Transaction(ApplicationData.ProchainIdTransaction(),
                                description.Trim(), montant, type, catValide, date, moyen);
        ApplicationData.Transactions.Add(t);
        return t;
    }

    // ── Lire ──────────────────────────────────────────────────────────────────
    public static List<Transaction> ObtenirTout() => ApplicationData.Transactions;

    public static List<Transaction> ObtenirParType(TypeTransaction type) =>
        ApplicationData.Transactions.Where(t => t.Type == type).ToList();

    public static List<Transaction> ObtenirParPeriode(DateTime debut, DateTime fin)
    {
        if (debut > fin)
            throw new TransactionInvalideException("La date de début doit être antérieure ou égale à la date de fin.");

        return ApplicationData.Transactions
            .Where(t => t.Date >= debut && t.Date <= fin)
            .OrderBy(t => t.Date)
            .ToList();
    }

    public static List<Transaction> ObtenirParCategorie(int categorieId) =>
        ApplicationData.Transactions.Where(t => t.Categorie?.Id == categorieId).ToList();

    public static Transaction ObtenirParId(int id) =>
        ApplicationData.Transactions.FirstOrDefault(t => t.Id == id)
        ?? throw new TransactionIntrouvableException(id);

    // ── Modifier ──────────────────────────────────────────────────────────────
    public static bool AppliquerModification(Transaction cible, TypeTransaction nouveauType,
                                             decimal nouveauMontant, DateTime nouvelleDate,
                                             string nouvelleDesc, Categorie? nouvelleCat,
                                             MoyenPaiement nouveauMoyen)
    {
        if (string.IsNullOrWhiteSpace(nouvelleDesc))
            throw new TransactionInvalideException("La description ne peut pas être vide.");

        if (nouveauMontant <= 0)
            throw new TransactionInvalideException("Le montant doit être strictement positif.");

        if (nouvelleDate > DateTime.Today)
            throw new TransactionInvalideException("La date ne peut pas être dans le futur.");

        cible.Type        = nouveauType;
        cible.Montant     = nouveauMontant;
        cible.Date        = nouvelleDate;
        cible.Description = nouvelleDesc.Trim();
        cible.Categorie   = nouveauType == TypeTransaction.Epargne ? null : nouvelleCat;
        cible.Moyen       = nouveauMoyen;
        return true;
    }

    // ── Supprimer ─────────────────────────────────────────────────────────────
    public static bool Supprimer(Transaction t)
    {
        if (!ApplicationData.Transactions.Contains(t))
            throw new TransactionIntrouvableException(t.Id);

        return ApplicationData.Transactions.Remove(t);
    }

    // ── Statistiques ──────────────────────────────────────────────────────────
    public static decimal TotalRevenus() =>
        ApplicationData.Transactions.Where(t => t.Type == TypeTransaction.Revenu).Sum(t => t.Montant);

    public static decimal TotalDepenses() =>
        ApplicationData.Transactions.Where(t => t.Type == TypeTransaction.Depense).Sum(t => t.Montant);

    public static decimal TotalEpargne() =>
        ApplicationData.Transactions.Where(t => t.Type == TypeTransaction.Epargne).Sum(t => t.Montant);

    public static decimal Solde() => TotalRevenus() - TotalDepenses() - TotalEpargne();

    public static Dictionary<string, decimal> DepensesParCategorie() =>
        ApplicationData.Transactions
            .Where(t => t.Type == TypeTransaction.Depense)
            .GroupBy(t => t.Categorie?.Nom ?? "Sans catégorie")
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Montant));
}
