namespace GestionFinances;

/// <summary>
/// Levée quand une catégorie est invalide (nom vide, caractères interdits, doublon).
/// </summary>
public class CategorieInvalideException : GestionFinancesException
{
    public CategorieInvalideException(string message) : base(message) { }
}
