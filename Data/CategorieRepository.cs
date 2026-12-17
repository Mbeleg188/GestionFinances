namespace GestionFinances;

/// <summary>
/// Implémentation concrète de IRepository pour Categorie.
/// Répond à l'exigence : RepositoryImplement (classe).
/// </summary>
public class CategorieRepository : IRepository<Categorie>
{
    private readonly List<Categorie> _categories = ApplicationData.Categories;

    public void Ajouter(Categorie entite)
    {
        _categories.Add(entite);
    }

    public Categorie? ObtenirParId(int id) =>
        _categories.FirstOrDefault(c => c.Id == id);

    public List<Categorie> ObtenirTout() =>
        _categories.ToList();

    public bool Modifier(Categorie entite)
    {
        var existante = ObtenirParId(entite.Id);
        if (existante == null) return false;
        existante.ModifierNom(entite.Nom);
        return true;
    }

    public bool Supprimer(int id)
    {
        var cat = ObtenirParId(id);
        if (cat == null) return false;
        _categories.Remove(cat);
        return true;
    }
}
