namespace GestionFinances;

/// <summary>
/// Levée quand une transaction avec l'ID demandé n'existe pas.
/// </summary>
public class TransactionIntrouvableException : GestionFinancesException
{
    public int IdRecherche { get; }

    public TransactionIntrouvableException(int id)
        : base($"Aucune transaction trouvée avec l'ID {id}.")
    {
        IdRecherche = id;
    }
}
