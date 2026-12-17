namespace GestionFinances;

/// <summary>
/// Levée quand une catégorie avec l'ID demandé n'existe pas.
/// </summary>
public class CategorieIntrouvableException : GestionFinancesException
{
    public int IdRecherche { get; }

    public CategorieIntrouvableException(int id)
        : base($"Aucune catégorie trouvée avec l'ID {id}.")
    {
        IdRecherche = id;
    }
}
