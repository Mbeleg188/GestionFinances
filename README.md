# GestionFinances

Application console de gestion des finances personnelles développée en **C# .NET 9**, suivant une architecture **MVC** (Model – View – Controller).

---

## Table des matières

1. [Prérequis](#prérequis)
2. [Installation et lancement](#installation-et-lancement)
3. [Architecture du projet](#architecture-du-projet)
4. [Flux d'exécution global](#flux-dexécution-global)
5. [Couche Models](#couche-models)
6. [Couche Data](#couche-data)
7. [Couche Services](#couche-services)
8. [Couche Views](#couche-views)
9. [Couche Controllers](#couche-controllers)
10. [Fonctionnalités implémentées](#fonctionnalités-implémentées)
11. [Workflow Git du groupe](#workflow-git-du-groupe)

---

## Prérequis

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Git

---

## Installation et lancement

```bash
# Cloner le dépôt
git clone https://github.com/Mbeleg188/GestionFinances.git
cd GestionFinances

# Se placer sur la branche de développement
git checkout develop

# Lancer l'application
dotnet run
```

> **Important :** le travail du groupe se trouve sur la branche `develop`, pas `main`.  
> `git pull` ne montre rien de nouveau si vous êtes sur `main`.

---

## Architecture du projet

```
GestionFinances/
│
├── Program.cs                        ← Point d'entrée
│
├── Models/                           ← Données métier pures
│   ├── TypeTransactions.cs           ← Enum Revenu / Dépense
│   ├── Categorie.cs                  ← Modèle d'une catégorie
│   └── Transaction.cs                ← Modèle d'une transaction
│
├── Data/
│   └── ApplicationData.cs            ← Stockage en mémoire (session)
│
├── Services/                         ← Logique métier
│   ├── GestionTransactionService.cs  ← CRUD et requêtes sur les transactions
│   ├── CalculFinancierService.cs     ← Agrégats et statistiques financières
│   ├── GestionCategorieService.cs    ← (à implémenter)
│   └── ExportCsvService.cs           ← (à implémenter)
│
├── Views/                            ← Affichage console et saisies
│   ├── MenuView.cs
│   ├── TransactionView.cs
│   ├── TableauBordView.cs
│   ├── CategoryView.cs
│   ├── BilanView.cs
│   └── ExportView.cs
│
└── Controllers/                      ← Orchestration (relie View ↔ Service)
    ├── MenuController.cs
    ├── TransactionController.cs
    ├── TableauBordController.cs
    ├── CategoryController.cs
    ├── BilanController.cs
    └── ExportController.cs
```

---

## Flux d'exécution global

```
Program.cs
   └─► MenuController.Demarrer()          ← boucle principale
           │
           ├─ choix "2" ──► TransactionController.Demarrer()
           │                     └─ GestionTransactionService
           │                     └─ TransactionView
           │
           ├─ choix "3" ──► TableauBordController.Demarrer()
           │                     └─ CalculFinancierService
           │                     └─ TableauBord (View)
           │
           ├─ choix "4" ──► BilanView (à brancher sur BilanController)
           └─ ...
```

Le `MenuController` est le chef d'orchestre : il lit le choix de l'utilisateur via `MenuView` et délègue à chaque contrôleur spécialisé. Chaque contrôleur instancie son service, effectue les calculs, et passe les résultats à la vue pour l'affichage.

---

## Couche Models

### `TypeTransactions.cs`

```csharp
public enum TypeTransaction
{
    Revenu,
    Depense
}
```

Énumération simple qui qualifie chaque transaction. Utilisée comme discriminant dans tous les calculs et filtres.

---

### `Categorie.cs`

```csharp
public class Categorie
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public TypeTransaction Type { get; set; }

    public Categorie(int id, string nom, TypeTransaction type) { ... }
}
```

Une catégorie est toujours liée à un type (`Revenu` ou `Depense`). Cela empêche d'associer une transaction de type Revenu à une catégorie de type Dépense lors de la saisie.

---

### `Transaction.cs`

```csharp
public class Transaction
{
    public int Id { get; set; }
    public string Description { get; set; }
    public decimal Montant { get; set; }
    public TypeTransaction Type { get; set; }
    public Categorie? Categorie { get; set; }
    public DateTime Date { get; set; }

    public Transaction(int id, string description, decimal montant,
                       TypeTransaction type, Categorie? categorie, DateTime date) { ... }

    public override string ToString() => $"[{Id}] {Date:dd/MM/yyyy} | {Description,-25} | ...";
}
```

Le modèle central. `Montant` est un `decimal` (précision monétaire exacte, contrairement à `double`). `Categorie` est nullable : une transaction peut exister sans catégorie.

---

## Couche Data

### `ApplicationData.cs`

```csharp
public static class ApplicationData
{
    public static List<Transaction> Transactions { get; } = new();
    public static List<Categorie> Categories { get; } = new();

    static ApplicationData()
    {
        // 8 catégories par défaut au démarrage
        Categories.Add(new Categorie(..., "Alimentation", TypeTransaction.Depense));
        Categories.Add(new Categorie(..., "Salaire",      TypeTransaction.Revenu));
        // ...
    }

    public static int ProchainIdTransaction() => _nextTransactionId++;
    public static int ProchainIdCategorie()   => _nextCategorieId++;
}
```

**Logique :** classe statique qui centralise toutes les données en mémoire pour la durée de la session. Les deux compteurs auto-incrémentés garantissent que chaque transaction et chaque catégorie ont un ID unique. Les 8 catégories par défaut évitent à l'utilisateur de tout créer à la main avant de pouvoir saisir une transaction.

> Les données ne sont pas persistées sur disque entre deux sessions (fonctionnalité prévue via `ExportCsvService`).

---

## Couche Services

### `GestionTransactionService.cs`

Contient toute la logique CRUD sur les transactions.

| Méthode | Description |
|---|---|
| `Ajouter(...)` | Crée une transaction, lui attribue un ID, l'ajoute à `ApplicationData` |
| `ObtenirTout()` | Retourne toutes les transactions |
| `ObtenirParType(type)` | Filtre par `Revenu` ou `Depense` |
| `ObtenirParPeriode(debut, fin)` | Filtre entre deux dates, trié par date croissante |
| `ObtenirParCategorie(id)` | Filtre par catégorie |
| `ObtenirParId(id)` | Recherche par ID |
| `Modifier(id, ...)` | Mise à jour partielle : seuls les champs non-null sont modifiés |
| `Supprimer(id)` | Suppression directe de la liste |
| `TotalRevenus()` | Somme de tous les revenus |
| `TotalDepenses()` | Somme de toutes les dépenses |
| `Solde()` | Revenus − Dépenses |
| `DepensesParCategorie()` | Dictionnaire `{nomCatégorie → montant}` |

**Exemple — modification partielle :**
```csharp
public bool Modifier(int id, string? description, decimal? montant, ...)
{
    var t = ObtenirParId(id);
    if (t == null) return false;

    if (description != null) t.Description = description;  // modifié seulement si fourni
    if (montant.HasValue) t.Montant = montant.Value;        // idem
    // ...
    return true;
}
```
Ce pattern permet à l'utilisateur de ne changer qu'un seul champ sans écraser les autres.

---

### `CalculFinancierService.cs`

Service dédié aux calculs d'agrégation pour le tableau de bord.

| Méthode | Description |
|---|---|
| `TotalRevenus()` / `TotalDepenses()` / `Solde()` | Totaux globaux |
| `RevenusParMois(annee, mois)` | Total revenus d'un mois précis |
| `DepensesParMois(annee, mois)` | Total dépenses d'un mois précis |
| `SoldeParMois(annee, mois)` | Solde d'un mois précis |
| `RepartitionDepenses()` | Liste `(catégorie, montant, pourcentage)` triée par montant desc |
| `RepartitionRevenus()` | Même logique côté revenus |
| `TopDepenses(n)` | Les N transactions de dépense les plus élevées |
| `EvolutionMensuelle()` | Résumé des 12 derniers mois |
| `MoyenneDepenses()` | Montant moyen d'une dépense |
| `TauxEpargne()` | `(Solde / TotalRevenus) × 100` en % |

**Exemple — répartition avec pourcentage :**
```csharp
public List<(string, decimal, double)> RepartitionDepenses()
{
    decimal total = TotalDepenses();
    if (total == 0) return new();

    return ApplicationData.Transactions
        .Where(t => t.Type == TypeTransaction.Depense)
        .GroupBy(t => t.Categorie?.Nom ?? "Sans catégorie")
        .Select(g => {
            decimal montant = g.Sum(t => t.Montant);
            double pct = (double)(montant / total) * 100;
            return (g.Key, montant, pct);
        })
        .OrderByDescending(x => x.montant)
        .ToList();
}
```

---

## Couche Views

Les vues ne contiennent **aucune logique métier**. Elles :
1. Affichent des données reçues en paramètre
2. Lisent les saisies clavier et les retournent au contrôleur

### `MenuView.cs`

Affiche le menu principal et retourne le choix de l'utilisateur sous forme de `string`.

### `TransactionView.cs`

| Méthode | Rôle |
|---|---|
| `AfficherMenu()` | Menu CRUD des transactions |
| `AfficherMenuFiltres()` | Sous-menu des filtres |
| `SaisirTransaction()` | Saisie guidée et validée d'une nouvelle transaction |
| `SaisirModification(t)` | Saisie partielle pour modifier une transaction existante |
| `AfficherListe(liste, titre)` | Tableau coloré (vert = revenu, rouge = dépense) |
| `DemanderIdTransaction(action)` | Demande un ID avec message contextuel |
| `DemanderTypeFiltre()` | Demande Revenu ou Dépense |
| `DemanderPeriode()` | Demande deux dates JJ/MM/AAAA |
| `AfficherSucces(msg)` | Message vert avec ✔ |
| `AfficherErreur(msg)` | Message rouge avec ✘ |

**Validation dans `SaisirTransaction()` :**
- Description vide → erreur
- Montant non numérique ou ≤ 0 → erreur
- Date au mauvais format → erreur
- Chaque erreur retourne `null` : le contrôleur abandonne l'opération proprement

### `TableauBordView.cs` (classe `TableauBord`)

| Méthode | Ce qu'elle affiche |
|---|---|
| `AfficherMenu()` | Menu à 6 options |
| `AfficherVueEnsemble(...)` | Revenus, dépenses, solde, taux d'épargne, moyenne |
| `AfficherRepartition(...)` | Tableau avec barre ASCII proportionnelle au % |
| `AfficherTopDepenses(...)` | Classement des 5 plus grosses dépenses |
| `AfficherEvolutionMensuelle(...)` | Tableau 12 lignes mois par mois |
| `AfficherStatsMoisCourant(...)` | Résumé du mois en cours avec message d'évaluation |
| `AfficherAucuneDonnee()` | Message si aucune transaction n'existe |

---

## Couche Controllers

### `MenuController.cs`

```csharp
public static void Demarrer()
{
    bool continuer = true;
    while (continuer)
    {
        string saisie = MenuView.AfficherMenu();
        switch (saisie)
        {
            case "2": TransactionController.Demarrer(); break;
            case "3": TableauBordController.Demarrer(); break;
            // ...
            case "0": /* confirmation + exit */ break;
        }
    }
}
```

Boucle principale de l'application. Tourne jusqu'à ce que l'utilisateur confirme la sortie.

---

### `TransactionController.cs`

Orchestre le CRUD complet :

```
Demarrer()
  ├─ "1" ──► Ajouter()
  │           SaisirTransaction() → si null, abandon
  │           _service.Ajouter(...)
  │           AfficherSucces()
  │
  ├─ "2" ──► AfficherHistorique()
  │           _service.ObtenirTout() trié par date desc
  │           AfficherListe()
  │
  ├─ "3" ──► FiltrerTransactions()
  │           ├─ "1" FiltrerParType()
  │           ├─ "2" FiltrerParPeriode()
  │           └─ "3" FiltrerParCategorie()
  │
  ├─ "4" ──► Modifier()
  │           AfficherHistorique() → DemanderIdTransaction()
  │           ObtenirParId() → SaisirModification()
  │           _service.Modifier(...)
  │
  └─ "5" ──► Supprimer()
              AfficherHistorique() → DemanderIdTransaction()
              ObtenirParId() → confirmation
              _service.Supprimer(...)
```

---

### `TableauBordController.cs`

```csharp
public static void Demarrer()
{
    if (ApplicationData.Transactions.Count == 0)
    {
        TableauBord.AfficherAucuneDonnee();
        return;
    }

    // boucle sur le menu du tableau de bord
    switch (choix)
    {
        case "1": AfficherVueEnsemble();        break;
        case "2": AfficherRepartitionDepenses(); break;
        case "3": AfficherRepartitionRevenus();  break;
        case "4": AfficherTopDepenses();         break;
        case "5": AfficherEvolutionMensuelle();  break;
        case "6": AfficherStatsMoisCourant();    break;
    }
}
```

Chaque méthode privée appelle `CalculFinancierService` pour obtenir les données calculées, puis les passe à `TableauBord` (View) pour l'affichage.

---

## Fonctionnalités implémentées

### ✅ Gestion des transactions
- Ajouter une transaction (description, montant, type, catégorie, date)
- Afficher l'historique complet (trié par date, coloré)
- Filtrer par type / période / catégorie
- Modifier n'importe quel champ (modification partielle)
- Supprimer avec confirmation

### ✅ Tableau de bord financier
- Vue d'ensemble : revenus, dépenses, solde, taux d'épargne, moyenne des dépenses
- Répartition des dépenses par catégorie avec barre visuelle ASCII
- Répartition des revenus par catégorie
- Top 5 des dépenses les plus élevées
- Évolution mensuelle sur 12 mois glissants
- Statistiques du mois en cours avec évaluation automatique

### 🔲 À implémenter
- Gestion des catégories (CRUD)
- Bilan mensuel détaillé
- Export CSV

---

## Workflow Git du groupe

```
main       ──── commit initial
               └─► develop  ←── branche de travail commune
                       └─► feature/xxx  ←── branches par fonctionnalité (optionnel)
```

**Récupérer le travail du groupe :**
```bash
git checkout develop
git pull origin develop
```

**Pousser ses modifications :**
```bash
git add .
git commit -m "feat: description de ce que tu as fait"
git push origin develop
```

> Ne jamais travailler directement sur `main`. Toujours partir de `develop`.
