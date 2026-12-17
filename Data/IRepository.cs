namespace GestionFinances;

/// <summary>
/// Contrat générique de gestion d'une liste d'entités en mémoire.
/// Répond à l'exigence : Repository(CI) de gestion de liste.
/// </summary>
public interface IRepository<T>
{
    void Ajouter(T entite);
    T? ObtenirParId(int id);
    List<T> ObtenirTout();
    bool Modifier(T entite);
    bool Supprimer(int id);
}
