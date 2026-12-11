namespace GestionFinances;

public class Transaction
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Montant { get; set; }
    public TypeTransaction Type { get; set; }
    public Categorie? Categorie { get; set; }
    public DateTime Date { get; set; }
    public MoyenPaiement Moyen { get; set; }

    public Transaction(int id, string description, decimal montant, TypeTransaction type, Categorie? categorie, DateTime date, MoyenPaiement moyen)
    {
        Id = id;
        Description = description;
        Montant = montant;
        Type = type;
        Categorie = type == TypeTransaction.Epargne ? null : categorie;
        Date = date;
        Moyen = moyen;
    }

    public string LibelleMoyen() => Moyen switch
    {
        MoyenPaiement.Especes => "Espèces",
        MoyenPaiement.CarteBancaire => "Carte bancaire",
        MoyenPaiement.MobileMoney => "Mobile Money",
        _ => Moyen.ToString()
    };

    public override string ToString()
    {
        string cat = Categorie?.Nom ?? "Sans catégorie";
        string signe = Type == TypeTransaction.Revenu ? "+" : Type == TypeTransaction.Epargne ? "~" : "-";
        return $"[{Id}] {Date:dd/MM/yyyy} | {Description,-22} | {signe}{Montant,10:N0} FCFA | {cat} | {LibelleMoyen()}";
    }
}
