namespace GestionFinances;

/// <summary>
/// Exception de base pour toutes les erreurs métier de l'application.
/// </summary>
public class GestionFinancesException : Exception
{
    public GestionFinancesException(string message) : base(message) { }
    public GestionFinancesException(string message, Exception inner) : base(message, inner) { }
}
