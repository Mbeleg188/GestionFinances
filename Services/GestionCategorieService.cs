using System;
using System.Collections.Generic;
using System.Linq;

namespace GestionFinances;

public class GestionCategorieService
{
    private static void ValiderNom(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new CategorieInvalideException("Le nom de la catégorie ne peut pas être vide.");

        if (nom.Any(char.IsControl))
            throw new CategorieInvalideException("Le nom contient des caractères non autorisés.");
    }

    // ── Ajouter ───────────────────────────────────────────────────────────────
    public static bool AjouterCategorie(string nom, TypeCategorie type)
    {
        ValiderNom(nom);

        bool existe = ApplicationData.Categories.Any(c =>
            c.Nom.Equals(nom.Trim(), StringComparison.OrdinalIgnoreCase) && c.Type == type);

        if (existe)
            throw new CategorieInvalideException($"Une catégorie \"{nom.Trim()}\" de type {type} existe déjà.");

        ApplicationData.Categories.Add(new Categorie(
            ApplicationData.ProchainIdCategorie(), nom.Trim(), type));

        return true;
    }

    // ── Lire ──────────────────────────────────────────────────────────────────
    public static List<Categorie> ObtenirCategories() => ApplicationData.Categories;

    public static Categorie RechercherCategorie(int id) =>
        ApplicationData.Categories.FirstOrDefault(c => c.Id == id)
        ?? throw new CategorieIntrouvableException(id);

    // ── Modifier ──────────────────────────────────────────────────────────────
    public static bool ModifierCategorie(int id, string nouveauNom)
    {
        ValiderNom(nouveauNom);

        Categorie categorie = RechercherCategorie(id); // lève CategorieIntrouvableException si absent

        bool existe = ApplicationData.Categories.Any(c =>
            c.Id != id &&
            c.Nom.Equals(nouveauNom.Trim(), StringComparison.OrdinalIgnoreCase) &&
            c.Type == categorie.Type);

        if (existe)
            throw new CategorieInvalideException($"Une catégorie \"{nouveauNom.Trim()}\" de type {categorie.Type} existe déjà.");

        categorie.ModifierNom(nouveauNom);
        return true;
    }

    // ── Supprimer ─────────────────────────────────────────────────────────────
    public static bool SupprimerCategorie(int id)
    {
        Categorie categorie = RechercherCategorie(id); // lève CategorieIntrouvableException si absent

        bool estUtilisee = ApplicationData.Transactions.Any(t => t.Categorie?.Id == id);
        if (estUtilisee)
            throw new CategorieSupprimerException(categorie.Nom);

        ApplicationData.Categories.Remove(categorie);
        return true;
    }

    // ── Désactiver ────────────────────────────────────────────────────────────
    public static bool DesactiverCategorie(int id)
    {
        Categorie categorie = RechercherCategorie(id);

        if (!categorie.Active)
            throw new CategorieInvalideException($"La catégorie \"{categorie.Nom}\" est déjà désactivée.");

        categorie.Desactiver();
        return true;
    }

    // ── Réactiver ─────────────────────────────────────────────────────────────
    public static bool ReactiverCategorie(int id)
    {
        Categorie categorie = RechercherCategorie(id);

        if (categorie.Active)
            throw new CategorieInvalideException($"La catégorie \"{categorie.Nom}\" est déjà active.");

        categorie.Reactiver();
        return true;
    }
}
