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
                case "1": Ajouter();                    break;
                case "2": AfficherHistorique();         break;
                case "3": Modifier(ref continuer);      break;
                case "4": Supprimer(ref continuer);     break;
                case "5": FiltrerTransactions();        break;
                case "0":
                case "9": continuer = false;            break;
                default:
                    TransactionView.AfficherErreur("Choix invalide.");
                    break;
            }
        }
    }

    // ── Ajouter ───────────────────────────────────────────────────────────────
    private static void Ajouter()
    {
        var saisie = TransactionView.SaisirTransaction();
        if (saisie == null) return;

        var (description, montant, type, categorie, date, moyen, confirmation) = saisie.Value;
        if (confirmation != "1") return;

        try
        {
            GestionTransactionService.Ajouter(description, montant, type, categorie, date, moyen);
            TransactionView.AfficherSucces("Transaction enregistrée avec succès !");
        }
        catch (TransactionInvalideException ex)
        {
            TransactionView.AfficherErreur(ex.Message);
        }
        catch (GestionFinancesException ex)
        {
            TransactionView.AfficherErreur(ex.Message);
        }
    }

    // ── Historique ────────────────────────────────────────────────────────────
    private static void AfficherHistorique(bool attendreTouche = true)
    {
        var liste = GestionTransactionService.ObtenirTout()
            .OrderByDescending(t => t.Date)
            .ToList();
        TransactionView.AfficherListe(liste, attendreTouche: attendreTouche);
    }

    // ── Modifier ──────────────────────────────────────────────────────────────
    private static void Modifier(ref bool continuer)
    {
        AfficherHistorique(attendreTouche: false);

        int id = TransactionView.DemanderIdTransaction("modifier");

        Transaction? t = null;
        try
        {
            t = GestionTransactionService.ObtenirParId(id);
        }
        catch (TransactionIntrouvableException ex)
        {
            TransactionView.AfficherErreur(ex.Message);
            return;
        }

        var modif = TransactionView.SaisirModificationChampParChamp(t);
        if (modif == null) return;

        var (type, montant, date, desc, cat, moyen, confirmation) = modif.Value;

        if (confirmation == "9") { continuer = false; return; }
        if (confirmation != "1") return;

        try
        {
            GestionTransactionService.AppliquerModification(t, type, montant, date, desc, cat, moyen);
            TransactionView.AfficherSucces("Transaction modifiée avec succès !");
        }
        catch (TransactionInvalideException ex)
        {
            TransactionView.AfficherErreur(ex.Message);
        }
    }

    // ── Supprimer ─────────────────────────────────────────────────────────────
    private static void Supprimer(ref bool continuer)
    {
        AfficherHistorique(attendreTouche: false);

        int id = TransactionView.DemanderIdTransaction("supprimer");

        Transaction? t = null;
        try
        {
            t = GestionTransactionService.ObtenirParId(id);
        }
        catch (TransactionIntrouvableException ex)
        {
            TransactionView.AfficherErreur(ex.Message);
            return;
        }

        string confirm = TransactionView.ConfirmerSuppression(t);
        if (confirm == "9") { continuer = false; return; }
        if (confirm != "1") return;

        try
        {
            GestionTransactionService.Supprimer(t);
            TransactionView.AfficherSucces("Transaction supprimée avec succès.");
        }
        catch (TransactionIntrouvableException ex)
        {
            TransactionView.AfficherErreur(ex.Message);
        }
    }

    // ── Filtres ───────────────────────────────────────────────────────────────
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
                    string titre = type switch
                    {
                        TypeTransaction.Revenu  => "REVENUS",
                        TypeTransaction.Epargne => "ÉPARGNES",
                        _                       => "DÉPENSES"
                    };
                    TransactionView.AfficherListe(
                        GestionTransactionService.ObtenirParType(type.Value), titre);
                    break;

                case "2":
                    var periode = TransactionView.DemanderPeriode();
                    if (periode == null) break;
                    try
                    {
                        var liste = GestionTransactionService.ObtenirParPeriode(
                            periode.Value.debut, periode.Value.fin);
                        TransactionView.AfficherListe(liste,
                            $"DU {periode.Value.debut:dd/MM/yyyy} AU {periode.Value.fin:dd/MM/yyyy}");
                    }
                    catch (TransactionInvalideException ex)
                    {
                        TransactionView.AfficherErreur(ex.Message);
                    }
                    break;

                case "3":
                    int? catId = TransactionView.DemanderIdCategorieFiltre(ApplicationData.Categories);
                    if (!catId.HasValue) break;
                    var cat = ApplicationData.Categories.FirstOrDefault(c => c.Id == catId.Value);
                    if (cat == null) { TransactionView.AfficherErreur("Catégorie introuvable."); break; }
                    TransactionView.AfficherListe(
                        GestionTransactionService.ObtenirParCategorie(cat.Id),
                        $"CATÉGORIE : {cat.Nom.ToUpper()}");
                    break;

                case "0":
                    continuer = false;
                    break;
            }
        }
    }
}
