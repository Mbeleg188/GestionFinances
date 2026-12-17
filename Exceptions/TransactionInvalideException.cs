namespace GestionFinances;

/// <summary>
/// Levée quand une transaction est invalide (montant nul, description vide, etc.).
/// </summary>
public class TransactionInvalideException : GestionFinancesException
{
    public TransactionInvalideException(string message) : base(message) { }
}
