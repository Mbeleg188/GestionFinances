
using System;
using System.Collections.Generic;
using System.Linq;

namespace GestionFinances;

public class GestionCategorieService
{
    private static bool EstNomValide(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom))
            return false;

        // Bloque Ctrl+X, Ctrl+Z, Tabulation, Échap, etc.
        if (nom.Any(char.IsControl))
            return false;

        return true;
    }
    // Ajouter une catégorie
    public static bool AjouterCategorie(string nom, TypeCategorie type)
    {
        if (!EstNomValide(nom))
            return false;

        bool existe = ApplicationData.Categories.Any(c =>
            c.Nom.Equals(nom.Trim(), StringComparison.OrdinalIgnoreCase)
            && c.Type == type);

        if (existe)
            return false;

        Categorie categorie = new Categorie(
            ApplicationData.ProchainIdCategorie(),
            nom.Trim(),
            type
        );

        ApplicationData.Categories.Add(categorie);

        return true;
    }

    // Afficher les catégories
    public static List<Categorie> ObtenirCategories()
    {
        return ApplicationData.Categories;
    }

    // Rechercher une catégorie par son ID
    public static Categorie? RechercherCategorie(int id)
    {
        return ApplicationData.Categories.FirstOrDefault(c => c.Id == id);
    }

    // Modifier une catégorie
    public static bool ModifierCategorie(int id, string nouveauNom)
    {
        Categorie? categorie = RechercherCategorie(id);

        if (categorie == null || !EstNomValide(nouveauNom))
            return false;

        // Vérifie qu'aucune autre catégorie (différente de celle qu'on modifie) du même type ne porte déjà ce nom.
        bool existe = ApplicationData.Categories.Any(c =>
            c.Id != id &&
            c.Nom.Equals(nouveauNom.Trim(), StringComparison.OrdinalIgnoreCase)
            && c.Type == categorie.Type);

        if (existe)
            return false;

        categorie.ModifierNom(nouveauNom);
        return true;
    }

    // Supprimer une catégorie
    public static bool SupprimerCategorie(int id)
    {
        Categorie? categorie = RechercherCategorie(id);

        if (categorie == null)
            return false;

        bool estUtilisee = ApplicationData.Transactions.Any(t =>
            t.Categorie?.Id == id);

        if (estUtilisee)
            return false;

        ApplicationData.Categories.Remove(categorie);
        return true;
    }

    // Désactiver une catégorie
    public static bool DesactiverCategorie(int id)
    {
        Categorie? categorie = RechercherCategorie(id);

        if (categorie == null || !categorie.Active)
            return false;

        categorie.Desactiver();
        return true;
    }

    // Réactiver une catégorie
    public static bool ReactiverCategorie(int id)
    {
        Categorie? categorie = RechercherCategorie(id);

        if (categorie == null || categorie.Active)
            return false;

        categorie.Reactiver();
        return true;
    }
}
