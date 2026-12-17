namespace GestionFinances;

/// <summary>
/// Levée quand on tente de supprimer une catégorie utilisée par au moins une transaction.
/// </summary>
public class CategorieSupprimerException : GestionFinancesException
{
    public CategorieSupprimerException(string nomCategorie)
        : base($"Impossible de supprimer la catégorie \"{nomCategorie}\" : elle est utilisée dans une ou plusieurs transactions.") { }
}
