namespace GestionFinances;

public class ExportController
{
    public static void Demarrer()
    {
        bool continuer = true;

        while (continuer)
        {
            string saisie = MenuView.AfficherMenu();
            switch (saisie)
            {
                case "1":
                    CategorieController.Demarrer();
                    break;
                case "2":
                    TransactionController.Demarrer();
                    break;
                case "3":
                    TableauBordController.Demarrer();
                    break;
                case "4":
                    BilanController.Demarrer();
                    break;
                case "5":
                    ExportController.Demarrer();
                    break;
                case "0":
                    if (MenuView.ConfirmerQuitterMenu())
                    {
                        continuer = false;
                    }
                    break;
                default:
                    MenuView.AfficherErreur("Choix invalide, veuillez réessayer.");
                    break;
            }
        }
    }
}
