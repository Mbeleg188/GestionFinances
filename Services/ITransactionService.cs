namespace GestionFinances;

/// <summary>
/// Interface du service de gestion des transactions.
/// Répond à l'exigence : Service(CI) → minimum 1 classe d'interface.
/// </summary>
public interface ITransactionService
{
    Transaction Ajouter(string description, decimal montant, TypeTransaction type,
                        Categorie? categorie, DateTime date, MoyenPaiement moyen);

    List<Transaction> ObtenirTout();
    List<Transaction> ObtenirParType(TypeTransaction type);
    List<Transaction> ObtenirParPeriode(DateTime debut, DateTime fin);
    List<Transaction> ObtenirParCategorie(int categorieId);
    Transaction? ObtenirParId(int id);

    bool AppliquerModification(Transaction cible, TypeTransaction type, decimal montant,
                               DateTime date, string description, Categorie? categorie,
                               MoyenPaiement moyen);

    bool Supprimer(Transaction t);

    decimal TotalRevenus();
    decimal TotalDepenses();
    decimal TotalEpargne();
    decimal Solde();
}
