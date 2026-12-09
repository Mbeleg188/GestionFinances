
namespace GestionFinances;

public enum TypeCategorie
{
    Revenu,
    Depense
}

public class Categorie
{
    public int Id { get; private set; }
    public string Nom { get; private set; }
    public TypeCategorie Type { get; private set; }
    public bool Active { get; private set; }

    public Categorie(int id, string nom, TypeCategorie type)
    {
        Id = id;
        Nom = nom;
        Type = type;
        Active = true;
    }

    public void ModifierNom(string nouveauNom)
    {
        Nom = nouveauNom.Trim();
    }

    public void Desactiver()
    {
        Active = false;
    }

    public void Reactiver()
    {
        Active = true;
    }
}
