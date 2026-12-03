using System;
using System.Collections.Generic;
using System.Linq;


namespace GestionFinances;

public class GestionCategorieService
{
    private List<Categorie> categories = new List<Categorie>();
    private int prochainId = 1;

    // Ajouter une catégorie
    public bool AjouterCategorie(string nom, TypeCategorie type)
    {
        if (string.IsNullOrWhiteSpace(nom))
            return false;

        bool existe = categories.Any(c =>
            c.Nom.Equals(nom.Trim(), StringComparison.OrdinalIgnoreCase)
            && c.Type == type);

        if (existe)
            return false;

        Categorie categorie = new Categorie(prochainId++, nom.Trim(), type);
        categories.Add(categorie);

        return true;
    }

    // Afficher les catégories
    public List<Categorie> ObtenirCategories()
    {
        return categories;
    }

    // Rechercher une catégorie par son ID
    public Categorie? RechercherCategorie(int id)
    {
        return categories.FirstOrDefault(c => c.Id == id);
    }

    // Modifier une catégorie
    public bool ModifierCategorie(int id, string nouveauNom)
    {
        Categorie? categorie = RechercherCategorie(id);

        if (categorie == null || string.IsNullOrWhiteSpace(nouveauNom))
            return false;

        bool existe = categories.Any(c =>
            c.Id != id &&
            c.Nom.Equals(nouveauNom.Trim(), StringComparison.OrdinalIgnoreCase)
            && c.Type == categorie.Type);

        if (existe)
            return false;

        categorie.ModifierNom(nouveauNom);
        return true;
    }

    // Supprimer une catégorie
    public bool SupprimerCategorie(int id, bool estUtilisee)
    {
        Categorie? categorie = RechercherCategorie(id);

        if (categorie == null || estUtilisee)
            return false;

        categories.Remove(categorie);
        return true;
    }

    // Désactiver une catégorie
    public bool DesactiverCategorie(int id)
    {
        Categorie? categorie = RechercherCategorie(id);

        if (categorie == null || !categorie.Active)
            return false;

        categorie.Desactiver();
        return true;
    }
}
