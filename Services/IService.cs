namespace GestionFinances;

/// <summary>
/// Interface générique de service métier.
/// Répond à l'exigence : Service(CI) → minimum 1 classe d'interface.
/// </summary>
public interface IService<T>
{
    bool Ajouter(T entite);
    T? Rechercher(int id);
    List<T> ListerTout();
    bool Modifier(int id, T entite);
    bool Supprimer(int id);
}
