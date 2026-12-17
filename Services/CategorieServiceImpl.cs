namespace GestionFinances;

/// <summary>
/// Implémentation concrète de IService pour Categorie.
/// Répond à l'exigence : ServiceImplement (classe) qui implémente l'interface.
/// Utilise des lambdas (Any, FirstOrDefault, Where).
/// </summary>
public class CategorieServiceImpl : IService<Categorie>
{
    private readonly CategorieRepository _repo = new();

    public bool Ajouter(Categorie entite)
    {
        // Doublon : même nom + même type
        bool existe = ApplicationData.Categories.Any(c =>
            c.Nom.Equals(entite.Nom.Trim(), StringComparison.OrdinalIgnoreCase) &&
            c.Type == entite.Type);

        if (existe) return false;
        _repo.Ajouter(entite);
        return true;
    }

    public Categorie? Rechercher(int id) =>
        _repo.ObtenirParId(id);

    public List<Categorie> ListerTout() =>
        _repo.ObtenirTout();

    public List<Categorie> ListerActives() =>
        ApplicationData.Categories.Where(c => c.Active).ToList();

    public List<Categorie> ListerParType(TypeCategorie type) =>
        ApplicationData.Categories.Where(c => c.Type == type && c.Active).ToList();

    public bool Modifier(int id, Categorie entite)
    {
        var existante = _repo.ObtenirParId(id);
        if (existante == null) return false;

        bool doublon = ApplicationData.Categories.Any(c =>
            c.Id != id &&
            c.Nom.Equals(entite.Nom.Trim(), StringComparison.OrdinalIgnoreCase) &&
            c.Type == existante.Type);

        if (doublon) return false;
        existante.ModifierNom(entite.Nom);
        return true;
    }

    public bool Supprimer(int id)
    {
        bool utilisee = ApplicationData.Transactions.Any(t => t.Categorie?.Id == id);
        if (utilisee) return false;
        return _repo.Supprimer(id);
    }
}
