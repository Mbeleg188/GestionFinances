namespace GestionFinances;

/// <summary>
/// Implémentation concrète de IRepository pour Transaction.
/// Répond à l'exigence : RepositoryImplement (classe).
/// Utilise des lambdas (FirstOrDefault, Where, RemoveAll).
/// </summary>
public class TransactionRepository : IRepository<Transaction>
{
    private readonly List<Transaction> _transactions = ApplicationData.Transactions;

    public void Ajouter(Transaction entite)
    {
        _transactions.Add(entite);
    }

    public Transaction? ObtenirParId(int id) =>
        _transactions.FirstOrDefault(t => t.Id == id);

    public List<Transaction> ObtenirTout() =>
        _transactions.ToList();

    public bool Modifier(Transaction entite)
    {
        var existante = ObtenirParId(entite.Id);
        if (existante == null) return false;

        existante.Description = entite.Description;
        existante.Montant     = entite.Montant;
        existante.Type        = entite.Type;
        existante.Categorie   = entite.Categorie;
        existante.Date        = entite.Date;
        existante.Moyen       = entite.Moyen;
        return true;
    }

    public bool Supprimer(int id)
    {
        int nb = _transactions.RemoveAll(t => t.Id == id);
        return nb > 0;
    }
}
