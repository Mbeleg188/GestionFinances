namespace GestionFinances;

public class TableauBordController
{
    private static readonly CalculFinancierService _calcul = new();

    public static void Demarrer()
    {
        bool continuer = true;
        while (continuer)
        {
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
                    TableauBord.AfficherRepartition(_calcul.RepartitionDepenses(), "RÉPARTITION DES DÉPENSES PAR CATÉGORIE");
                    break;
                case "3":
                    TableauBord.AfficherRepartition(_calcul.RepartitionRevenus(), "RÉPARTITION DES REVENUS PAR CATÉGORIE");
                    break;
                case "4":
                    TableauBord.AfficherTopDepenses(_calcul.TopDepenses(5));
                    break;
                case "5":
                    TableauBord.AfficherEvolutionMensuelle(_calcul.EvolutionMensuelle());
                    break;
                case "6":
                    AfficherStatsMoisCourant();
                    break;
                case "0":
                case "9":
                    continuer = false;
                    break;
            }
        }
    }

    private static void AfficherVueEnsemble()
    {
        TableauBord.AfficherVueEnsemble(
            _calcul.TotalRevenus(),
            _calcul.TotalDepenses(),
            _calcul.ResultatGlobal(),
            _calcul.TotalEpargne(),
            _calcul.Solde(),
            _calcul.NombreTransactions(),
            _calcul.TauxEpargneGlobalFormate(),
            _calcul.MoyenneDepenses()
        );
    }

    private static void AfficherStatsMoisCourant()
    {
        int annee = DateTime.Today.Year;
        int mois = DateTime.Today.Month;

        TableauBord.AfficherStatsMoisCourant(
            _calcul.RevenusParMois(annee, mois),
            _calcul.DepensesParMois(annee, mois),
            _calcul.ResultatParMois(annee, mois),
            _calcul.EpargneParMois(annee, mois),
            _calcul.DisponibleParMois(annee, mois),
            _calcul.TauxEpargneParMoisFormate(annee, mois),
            annee,
            mois
        );
    }
}
