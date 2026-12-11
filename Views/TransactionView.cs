using System.Globalization;

namespace GestionFinances;

public static class TransactionView
{
    public static string AfficherMenu()
    {
        Console.Clear();
        Console.WriteLine("========== GESTION DES TRANSACTIONS ==========");
        Console.WriteLine("1. Ajouter une transaction");
        Console.WriteLine("2. Afficher l'historique");
        Console.WriteLine("3. Modifier une transaction");
        Console.WriteLine("4. Supprimer une transaction");
        Console.WriteLine("5. Filtrer les transactions");
        Console.WriteLine("0. Retour");
        Console.WriteLine("9. Menu principal");
        Console.Write("Votre choix : ");
        return Console.ReadLine() ?? "";
    }

    public static string AfficherMenuFiltres()
    {
        Console.Clear();
        Console.WriteLine("====== FILTRER LES TRANSACTIONS ======");
        Console.WriteLine("1. Par type (Revenu / Dépense / Épargne)");
        Console.WriteLine("2. Par période (dates)");
        Console.WriteLine("3. Par catégorie");
        Console.WriteLine("0. Retour");
        Console.Write("Votre choix : ");
        return Console.ReadLine() ?? "";
    }

    public static (string description, decimal montant, TypeTransaction type, Categorie? categorie, DateTime date, MoyenPaiement moyen, string confirmation)? SaisirTransaction()
    {
        Console.Clear();
        Console.WriteLine("========== NOUVELLE TRANSACTION ==========");

        TypeTransaction? type = DemanderType();
        if (type == null) return null;

        decimal? montant = DemanderMontant();
        if (montant == null) return null;

        DateTime? date = DemanderDate();
        if (date == null) return null;

        string? description = DemanderDescription();
        if (description == null) return null;

        Categorie? categorie = null;
        if (type != TypeTransaction.Epargne)
        {
            categorie = ChoisirCategorieObligatoire(type.Value);
            if (categorie == null) return null;
        }

        MoyenPaiement? moyen = DemanderMoyenPaiement();
        if (moyen == null) return null;

        string confirmation = AfficherRecapitulatifEtConfirmer(type.Value, montant.Value, date.Value, description, categorie, moyen.Value);
        return (description, montant.Value, type.Value, categorie, date.Value, moyen.Value, confirmation);
    }

    public static (TypeTransaction type, decimal montant, DateTime date, string desc, Categorie? cat, MoyenPaiement moyen, string confirmation)? SaisirModificationChampParChamp(Transaction t)
    {
        TypeTransaction typeTmp = t.Type;
        decimal montantTmp = t.Montant;
        DateTime dateTmp = t.Date;
        string descTmp = t.Description;
        Categorie? catTmp = t.Categorie;
        MoyenPaiement moyenTmp = t.Moyen;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("========== MODIFIER UNE TRANSACTION ==========");
            Console.WriteLine("Transaction sélectionnée :");
            Console.WriteLine($"Type        : {LibelleType(typeTmp)}");
            Console.WriteLine($"Description : {descTmp}");
            Console.WriteLine($"Montant     : {montantTmp:N0} FCFA");
            Console.WriteLine($"Date        : {dateTmp:dd/MM/yyyy}");
            Console.WriteLine($"Catégorie   : {catTmp?.Nom ?? "Aucune"}");
            Console.WriteLine($"Moyen       : {LibelleMoyen(moyenTmp)}");
            Console.WriteLine("\nQue voulez-vous modifier ?");
            Console.WriteLine("1. Type de transaction");
            Console.WriteLine("2. Montant");
            Console.WriteLine("3. Date");
            Console.WriteLine("4. Description");
            Console.WriteLine("5. Catégorie");
            Console.WriteLine("6. Moyen de paiement/encaissement");
            Console.WriteLine("7. Terminer et confirmer");
            Console.WriteLine("0. Retour");
            Console.WriteLine("9. Menu principal");
            Console.Write("Votre choix : ");

            string choix = Console.ReadLine() ?? "";
            switch (choix)
            {
                case "1":
                    var nouveauType = DemanderType();
                    if (nouveauType != null)
                    {
                        typeTmp = nouveauType.Value;
                        if (typeTmp == TypeTransaction.Epargne)
                        {
                            catTmp = null;
                        }
                        else if (catTmp == null || !CategorieCorrespondAuType(catTmp, typeTmp))
                        {
                            Console.WriteLine("Ce type exige une catégorie correspondante :");
                            var nouvelleCat = ChoisirCategorieObligatoire(typeTmp);
                            if (nouvelleCat != null) catTmp = nouvelleCat;
                        }
                    }
                    break;
                case "2":
                    var m = DemanderMontant();
                    if (m != null) montantTmp = m.Value;
                    break;
                case "3":
                    var d = DemanderDate();
                    if (d != null) dateTmp = d.Value;
                    break;
                case "4":
                    var desc = DemanderDescription();
                    if (desc != null) descTmp = desc;
                    break;
                case "5":
                    if (typeTmp == TypeTransaction.Epargne)
                        AfficherErreur("Une épargne ne possède pas de catégorie.");
                    else
                    {
                        var c = ChoisirCategorieObligatoire(typeTmp);
                        if (c != null) catTmp = c;
                    }
                    break;
                case "6":
                    var moy = DemanderMoyenPaiement();
                    if (moy != null) moyenTmp = moy.Value;
                    break;
                case "7":
                    string confirm = AfficherRecapitulatifEtConfirmer(typeTmp, montantTmp, dateTmp, descTmp, catTmp, moyenTmp);
                    return (typeTmp, montantTmp, dateTmp, descTmp, catTmp, moyenTmp, confirm);
                case "0":
                case "9":
                    return (typeTmp, montantTmp, dateTmp, descTmp, catTmp, moyenTmp, choix);
                default:
                    AfficherErreur("Choix invalide.");
                    break;
            }
        }
    }

    private static string AfficherRecapitulatifEtConfirmer(TypeTransaction type, decimal montant, DateTime date, string desc, Categorie? cat, MoyenPaiement moyen)
    {
        Console.WriteLine("\nRÉCAPITULATIF");
        Console.WriteLine($"Type        : {LibelleType(type)}");
        Console.WriteLine($"Montant     : {montant:N0} FCFA");
        Console.WriteLine($"Date        : {date:dd/MM/yyyy}");
        Console.WriteLine($"Description : {desc}");
        if (type != TypeTransaction.Epargne)
            Console.WriteLine($"Catégorie   : {cat?.Nom}");
        Console.WriteLine($"Moyen       : {LibelleMoyen(moyen)}");

        while (true)
        {
            Console.WriteLine("\nConfirmer ?");
            Console.WriteLine("1. Oui");
            Console.WriteLine("2. Non");
            Console.WriteLine("0. Retour");
            Console.WriteLine("9. Menu principal");
            Console.Write("Votre choix : ");
            string c = Console.ReadLine() ?? "";
            if (c is "1" or "2" or "0" or "9") return c;
            Console.WriteLine("[Erreur] Choix invalide.");
        }
    }

    private static TypeTransaction? DemanderType()
    {
        Console.WriteLine("Type :");
        Console.WriteLine("1. Revenu");
        Console.WriteLine("2. Dépense");
        Console.WriteLine("3. Épargne");
        Console.Write("Votre choix : ");
        string choix = Console.ReadLine() ?? "";
        if (choix == "1") return TypeTransaction.Revenu;
        if (choix == "2") return TypeTransaction.Depense;
        if (choix == "3") return TypeTransaction.Epargne;

        AfficherErreur("Type invalide. Choisissez 1, 2 ou 3.");
        return null;
    }

    private static decimal? DemanderMontant()
    {
        Console.Write("Montant (FCFA) : ");
        string brut = (Console.ReadLine() ?? "").Replace(" ", "").Replace(",", ".");
        if (!decimal.TryParse(brut, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal montant) || montant <= 0)
        {
            AfficherErreur("Montant invalide. Entrez un nombre strictement positif.");
            return null;
        }
        return montant;
    }

    private static DateTime? DemanderDate()
    {
        Console.Write("Date (JJ/MM/AAAA) [Entrée = aujourd'hui] : ");
        string dateSaisie = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(dateSaisie)) return DateTime.Today;

        if (!DateTime.TryParseExact(dateSaisie.Trim(), "dd/MM/yyyy", null, DateTimeStyles.None, out DateTime date))
        {
            AfficherErreur("Format de date invalide. Utilisez JJ/MM/AAAA.");
            return null;
        }
        return date;
    }

    private static string? DemanderDescription()
    {
        Console.Write("Description : ");
        string desc = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(desc) || desc.Any(char.IsControl))
        {
            AfficherErreur("La description est obligatoire et ne doit pas contenir de caractères invalides.");
            return null;
        }
        return desc;
    }

    private static MoyenPaiement? DemanderMoyenPaiement()
    {
        Console.WriteLine("Moyen :");
        Console.WriteLine("1. Espèces");
        Console.WriteLine("2. Carte bancaire");
        Console.WriteLine("3. Mobile Money");
        Console.Write("Votre choix : ");
        string choix = Console.ReadLine() ?? "";
        if (choix == "1") return MoyenPaiement.Especes;
        if (choix == "2") return MoyenPaiement.CarteBancaire;
        if (choix == "3") return MoyenPaiement.MobileMoney;
        AfficherErreur("Moyen de paiement invalide.");
        return null;
    }
private static Categorie? ChoisirCategorieObligatoire(TypeTransaction type)
    {
        TypeCategorie typeCat = type == TypeTransaction.Revenu ? TypeCategorie.Revenu : TypeCategorie.Depense;
        var cats = ApplicationData.Categories.Where(c => c.Type == typeCat && c.Active).ToList();

        if (cats.Count == 0)
        {
            AfficherErreur("Aucune catégorie active disponible pour ce type. Créez-en une d'abord.");
            return null;
        }

        Console.WriteLine(type == TypeTransaction.Revenu ? "Catégorie de revenu :" : "Catégorie de dépense :");
        foreach (var c in cats)
            Console.WriteLine($"{c.Id}. {c.Nom}");
        Console.Write("Votre choix (ID) : ");

        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var choisie = cats.FirstOrDefault(c => c.Id == id);
            if (choisie != null) return choisie;
        }

        AfficherErreur("Catégorie invalide ou inactive.");
        return null;
    }

    private static bool CategorieCorrespondAuType(Categorie c, TypeTransaction t) =>
        (t == TypeTransaction.Revenu && c.Type == TypeCategorie.Revenu) ||
        (t == TypeTransaction.Depense && c.Type == TypeCategorie.Depense);

    public static void AfficherListe(List<Transaction> transactions, string titre = "HISTORIQUE DES TRANSACTIONS", bool attendreTouche = true)
    {
        Console.Clear();
        Console.WriteLine($"========== {titre} ==========");

        if (transactions.Count == 0)
        {
            Console.WriteLine("Aucune transaction à afficher.");
        }
        else
        {
            Console.WriteLine($"{"ID",-4} {"DATE",-12} {"TYPE",-10} {"DESCRIPTION",-22} {"MONTANT",14} {"CATÉGORIE",-16} {"MOYEN",-15}");
            Console.WriteLine(new string('-', 98));
            foreach (var t in transactions)
            {
                Console.ForegroundColor = t.Type == TypeTransaction.Revenu
                    ? ConsoleColor.Green
                    : t.Type == TypeTransaction.Epargne
                        ? ConsoleColor.Cyan
                        : ConsoleColor.Red;

                Console.WriteLine($"{t.Id,-4} {t.Date:dd/MM/yyyy}   {LibelleType(t.Type),-10} {t.Description,-22} {t.Montant,10:N0} FCFA {t.Categorie?.Nom ?? "-",-16} {t.LibelleMoyen(),-15}");
                Console.ResetColor();
            }
            Console.WriteLine(new string('-', 98));
        }

        if (attendreTouche)
        {
            Console.WriteLine("\n0. Retour | 9. Menu principal (ou appuyez sur Entrée)");
            Console.ReadKey();
        }
    }

    public static int DemanderIdTransaction(string action)
    {
        Console.Write($"\nID de la transaction à {action} : ");
        return int.TryParse(Console.ReadLine(), out int id) ? id : -1;
    }

    public static string ConfirmerSuppression(Transaction t)
    {
        Console.WriteLine("\nTransaction :");
        Console.WriteLine($"{LibelleType(t.Type)} - {t.Description} - {t.Montant:N0} FCFA");
        while (true)
        {
            Console.WriteLine("Confirmer la suppression ?");
            Console.WriteLine("1. Oui\n2. Non\n0. Retour\n9. Menu principal");
            Console.Write("Votre choix : ");
            string c = Console.ReadLine() ?? "";
            if (c is "1" or "2" or "0" or "9") return c;
        }
    }

    public static TypeTransaction? DemanderTypeFiltre()
    {
        Console.WriteLine("1. Revenus   2. Dépenses   3. Épargne");
        Console.Write("Votre choix : ");
        return Console.ReadLine() switch
        {
            "1" => TypeTransaction.Revenu,
            "2" => TypeTransaction.Depense,
            "3" => TypeTransaction.Epargne,
            _   => null
        };
    }

    public static int? DemanderIdCategorieFiltre(List<Categorie> categories)
    {
        Console.Clear();
        Console.WriteLine("====== FILTRER PAR CATÉGORIE ======");
        foreach (var c in categories)
            Console.WriteLine($"  {c.Id}. {c.Nom} ({c.Type})");
        Console.Write("ID de la catégorie : ");
        return int.TryParse(Console.ReadLine(), out int id) ? id : null;
    }

    public static (DateTime debut, DateTime fin)? DemanderPeriode()
    {
        Console.Write("Date de début (JJ/MM/AAAA) : ");
        if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, DateTimeStyles.None, out DateTime debut))
        {
            AfficherErreur("Date de début invalide.");
            return null;
        }

        Console.Write("Date de fin   (JJ/MM/AAAA) : ");
        if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, DateTimeStyles.None, out DateTime fin))
        {
            AfficherErreur("Date de fin invalide.");
            return null;
        }

        return (debut, fin);
    }

    private static string LibelleType(TypeTransaction t) => t switch
    {
        TypeTransaction.Revenu => "Revenu",
        TypeTransaction.Depense => "Dépense",
        TypeTransaction.Epargne => "Épargne",
        _ => t.ToString()
    };

    private static string LibelleMoyen(MoyenPaiement m) => m switch
    {
        MoyenPaiement.Especes => "Espèces",
        MoyenPaiement.CarteBancaire => "Carte bancaire",
        MoyenPaiement.MobileMoney => "Mobile Money",
        _ => m.ToString()
    };

    public static void AfficherSucces(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n✔ {message}");
        Console.ResetColor();
        Console.ReadKey();
    }

    public static void AfficherErreur(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n✘ Erreur : {message}");
        Console.ResetColor();
        Console.ReadKey();
    }
}