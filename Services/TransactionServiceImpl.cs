namespace GestionFinances;

/// <summary>
/// Implémentation concrète de ITransactionService.
/// Répond à l'exigence : ServiceImplement (classe) qui implémente l'interface.
/// Utilise des lambdas (Where, OrderBy, FirstOrDefault, Sum).
/// </summary>
public class TransactionServiceImpl : ITransactionService
{
    private readonly TransactionRepository _repo = new();

    public Transaction Ajouter(string description, decimal montant, TypeTransaction type,
                               Categorie? categorie, DateTime date, MoyenPaiement moyen)
    {
        Categorie? catValide = type == TypeTransaction.Epargne ? null : categorie;
        var t = new Transaction(
            ApplicationData.ProchainIdTransaction(),
            description.Trim(), montant, type, catValide, date, moyen);
        _repo.Ajouter(t);
        return t;
    }

    public List<Transaction> ObtenirTout() =>
        _repo.ObtenirTout();

    public List<Transaction> ObtenirParType(TypeTransaction type) =>
        ApplicationData.Transactions.Where(t => t.Type == type).ToList();

    public List<Transaction> ObtenirParPeriode(DateTime debut, DateTime fin) =>
        ApplicationData.Transactions
            .Where(t => t.Date >= debut && t.Date <= fin)
            .OrderBy(t => t.Date)
            .ToList();

    public List<Transaction> ObtenirParCategorie(int categorieId) =>
        ApplicationData.Transactions
            .Where(t => t.Categorie?.Id == categorieId)
            .ToList();

    public Transaction? ObtenirParId(int id) =>
        _repo.ObtenirParId(id);

    public bool AppliquerModification(Transaction cible, TypeTransaction type, decimal montant,
                                      DateTime date, string description, Categorie? categorie,
                                      MoyenPaiement moyen)
    {
        cible.Type        = type;
        cible.Montant     = montant;
        cible.Date        = date;
        cible.Description = description.Trim();
        cible.Categorie   = type == TypeTransaction.Epargne ? null : categorie;
        cible.Moyen       = moyen;
        return true;
    }

    public bool Supprimer(Transaction t) =>
        ApplicationData.Transactions.Remove(t);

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
}
