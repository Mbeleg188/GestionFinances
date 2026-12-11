namespace GestionFinances;

public static class TransactionController
{
    public static void Demarrer()
    {
        bool continuer = true;
        while (continuer)
        {
            string choix = TransactionView.AfficherMenu();
            switch (choix)
            {
                case "1":
                    Ajouter();
                    break;
                case "2":
                    AfficherHistorique();
                    break;
                case "3":
                    Modifier(ref continuer);
                    break;
                case "4":
                    Supprimer(ref continuer);
                    break;
                case "5":
                    FiltrerTransactions();
                    break;
                case "0":
                case "9":
                    continuer = false;
                    break;
                default:
                    TransactionView.AfficherErreur("Choix invalide.");
                    break;
            }
        }
    }

    private static void Ajouter()
    {
        var saisie = TransactionView.SaisirTransaction();
        if (saisie == null) return;

        var (description, montant, type, categorie, date, moyen, confirmation) = saisie.Value;
        if (confirmation == "1")
        {
            GestionTransactionService.Ajouter(description, montant, type, categorie, date, moyen);
            TransactionView.AfficherSucces("Transaction enregistrée avec succès !");
        }
    }

    private static void AfficherHistorique(bool attendreTouche = true)
    {
        var liste = GestionTransactionService.ObtenirTout()
            .OrderByDescending(t => t.Date)
            .ToList();
        TransactionView.AfficherListe(liste, attendreTouche: attendreTouche);
    }

    private static void Modifier(ref bool continuer)
    {
        AfficherHistorique(attendreTouche: false);

        int id = TransactionView.DemanderIdTransaction("modifier");
        var t = GestionTransactionService.ObtenirParId(id);
        if (t == null)
        {
            TransactionView.AfficherErreur($"Aucune transaction trouvée avec l'ID {id}.");
            return;
        }

        var modif = TransactionView.SaisirModificationChampParChamp(t);
        if (modif == null) return;

        var (type, montant, date, desc, cat, moyen, confirmation) = modif.Value;
        if (confirmation == "1")
        {
            GestionTransactionService.AppliquerModification(t, type, montant, date, desc, cat, moyen);
            TransactionView.AfficherSucces("Transaction modifiée avec succès !");
        }
        else if (confirmation == "9")
        {
            continuer = false;
        }
    }

    private static void Supprimer(ref bool continuer)
    {
        AfficherHistorique(attendreTouche: false);

        int id = TransactionView.DemanderIdTransaction("supprimer");
        var t = GestionTransactionService.ObtenirParId(id);
        if (t == null)
        {
            TransactionView.AfficherErreur($"Aucune transaction trouvée avec l'ID {id}.");
            return;
        }

        string confirm = TransactionView.ConfirmerSuppression(t);
        if (confirm == "1")
        {
            GestionTransactionService.Supprimer(t);
            TransactionView.AfficherSucces("Transaction supprimée avec succès.");
        }
        else if (confirm == "9")
        {
            continuer = false;
        }
    }

    private static void FiltrerTransactions()
    {
        bool continuer = true;
        while (continuer)
        {
            string choix = TransactionView.AfficherMenuFiltres();
            switch (choix)
            {
                case "1":
                    TypeTransaction? type = TransactionView.DemanderTypeFiltre();
                    if (type == null) { TransactionView.AfficherErreur("Type invalide."); break; }
                    string titre = type == TypeTransaction.Revenu ? "REVENUS" : type == TypeTransaction.Epargne ? "ÉPARGNES" : "DÉPENSES";
                    TransactionView.AfficherListe(GestionTransactionService.ObtenirParType(type.Value), titre);
                    break;
                case "2":
                    var periode = TransactionView.DemanderPeriode();
                    if (periode != null)
                        TransactionView.AfficherListe(GestionTransactionService.ObtenirParPeriode(periode.Value.debut, periode.Value.fin), $"DU {periode.Value.debut:dd/MM/yyyy} AU {periode.Value.fin:dd/MM/yyyy}");
                    break;
                case "3":
                    int? catId = TransactionView.DemanderIdCategorieFiltre(ApplicationData.Categories);
                    var cat = catId.HasValue ? ApplicationData.Categories.FirstOrDefault(c => c.Id == catId.Value) : null;
                    if (cat == null) { TransactionView.AfficherErreur("Catégorie introuvable."); break; }
                    TransactionView.AfficherListe(GestionTransactionService.ObtenirParCategorie(cat.Id), $"CATÉGORIE : {cat.Nom.ToUpper()}");
                    break;
                case "0":
                    continuer = false;
                    break;
            }
        }
    }
}