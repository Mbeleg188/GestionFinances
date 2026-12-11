namespace GestionFinances;

public static class BilanController
{
    private static readonly CalculFinancierService _calcul = new();

    public static void Demarrer()
    {
        var periode = BilanView.DemanderPeriodeBilan();
        if (periode == null) return;

        int annee = periode.Value.annee;
        int mois = periode.Value.mois;
        bool continuer = true;

        while (continuer)
        {
            string choix = BilanView.AfficherMenu(annee, mois);
            switch (choix)
            {
                case "1":
                    string nav1 = BilanView.AfficherResumeFinancier(
                        annee,
                        mois,
                        _calcul.RevenusParMois(annee, mois),
                        _calcul.DepensesParMois(annee, mois),
                        _calcul.ResultatParMois(annee, mois),
                        _calcul.EpargneParMois(annee, mois),
                        _calcul.DisponibleParMois(annee, mois),
                        _calcul.TauxEpargneParMoisFormate(annee, mois)
                    );
                    if (nav1 == "9") continuer = false;
                    break;

                case "2":
                    var repartition = _calcul.RepartitionDepensesParMois(annee, mois);
                    decimal totalDep = _calcul.DepensesParMois(annee, mois);
                    string nav2 = BilanView.AfficherRepartitionDepenses(repartition, totalDep);
                    if (nav2 == "9") continuer = false;
                    break;

                case "3":
                    var nouvellePeriode = BilanView.DemanderPeriodeBilan();
                    if (nouvellePeriode != null)
                    {
                        annee = nouvellePeriode.Value.annee;
                        mois = nouvellePeriode.Value.mois;
                    }
                    break;

                case "0":
                case "9":
                    continuer = false;
                    break;

                default:
                    BilanView.AfficherErreur("Choix invalide.");
                    break;
            }
        }
    }
}
