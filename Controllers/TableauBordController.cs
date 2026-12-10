namespace GestionFinances;

public class TableauBordController
{
    private static readonly CalculFinancierService _calcul = new();

    public static void Demarrer()
    {
        bool continuer = true;
        while (continuer)
        {
            // Vérification préalable : y a-t-il des données ?
            if (ApplicationData.Transactions.Count == 0)
            {
                TableauBord.AfficherAucuneDonnee();
                return;
            }

            string choix = TableauBord.AfficherMenu();
            switch (choix)
            {
                case "1":
                    AfficherVueEnsemble();
                    break;
                case "2":
                    AfficherRepartitionDepenses();
                    break;
                case "3":
                    AfficherRepartitionRevenus();
                    break;
                case "4":
                    AfficherTopDepenses();
                    break;
                case "5":
                    AfficherEvolutionMensuelle();
                    break;
                case "6":
                    AfficherStatsMoisCourant();
                    break;
                case "0":
                    continuer = false;
                    break;
            }
        }
    }

    // ── 1. Vue d'ensemble ──────────────────────────────────────────────────────
    private static void AfficherVueEnsemble()
    {
        decimal revenus   = _calcul.TotalRevenus();
        decimal depenses  = _calcul.TotalDepenses();
        decimal epargne   = _calcul.TotalEpargne();
        decimal solde     = _calcul.Solde();
        int nb            = _calcul.NombreTransactions();
        double taux       = _calcul.TauxEpargne();
        decimal moy       = _calcul.MoyenneDepenses();

        TableauBord.AfficherVueEnsemble(revenus, depenses, solde, nb, taux, moy, epargne);
    }

    // ── 2. Répartition dépenses ────────────────────────────────────────────────
    private static void AfficherRepartitionDepenses()
    {
        var repartition = _calcul.RepartitionDepenses();
        TableauBord.AfficherRepartition(repartition, "RÉPARTITION DES DÉPENSES PAR CATÉGORIE");
    }

    // ── 3. Répartition revenus ─────────────────────────────────────────────────
    private static void AfficherRepartitionRevenus()
    {
        var repartition = _calcul.RepartitionRevenus();
        TableauBord.AfficherRepartition(repartition, "RÉPARTITION DES REVENUS PAR CATÉGORIE");
    }

    // ── 4. Top 5 dépenses ──────────────────────────────────────────────────────
    private static void AfficherTopDepenses()
    {
        var top = _calcul.TopDepenses(5);
        TableauBord.AfficherTopDepenses(top);
    }

    // ── 5. Évolution mensuelle ─────────────────────────────────────────────────
    private static void AfficherEvolutionMensuelle()
    {
        var evolution = _calcul.EvolutionMensuelle();
        TableauBord.AfficherEvolutionMensuelle(evolution);
    }

    // ── 6. Stats mois courant ──────────────────────────────────────────────────
    private static void AfficherStatsMoisCourant()
    {
        int annee = DateTime.Today.Year;
        int mois  = DateTime.Today.Month;

        decimal revenus  = _calcul.RevenusParMois(annee, mois);
        decimal depenses = _calcul.DepensesParMois(annee, mois);
        decimal solde    = _calcul.SoldeParMois(annee, mois);
        int nb           = _calcul.NombreTransactionsParMois(annee, mois);

        TableauBord.AfficherStatsMoisCourant(revenus, depenses, solde, nb, annee, mois);
    }
}
