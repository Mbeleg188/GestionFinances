# GestionFinances

Application console de gestion des finances personnelles développée en **C# .NET 9**, suivant une architecture **MVC** (Model – View – Controller).

---

## Prérequis

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Git

---

## Installation et lancement

```bash
git clone https://github.com/Mbeleg188/GestionFinances.git
cd GestionFinances
git checkout develop
dotnet run
```

> Le travail du groupe se trouve sur la branche `develop`, pas `main`. Un `git pull` sur `main` ne montre rien de nouveau.

---

## Architecture du projet

Le projet suit le patron MVC : les **Models** définissent les données, les **Services** contiennent la logique métier, les **Views** gèrent l'affichage console, et les **Controllers** font le lien entre les deux.

```
GestionFinances/
├── Program.cs
├── Models/          → TypeTransactions, Categorie, Transaction
├── Data/            → ApplicationData (stockage en mémoire)
├── Services/        → GestionTransactionService, CalculFinancierService
├── Views/           → MenuView, TransactionView, TableauBordView, ...
└── Controllers/     → MenuController, TransactionController, TableauBordController, ...
```

---

## Fonctionnalités

### ✅ Gestion des transactions
- Ajouter une transaction (description, montant, type, catégorie, date)
- Afficher l'historique complet, trié par date et coloré (vert = revenu, rouge = dépense)
- Filtrer par type (revenu/dépense), par période ou par catégorie
- Modifier un ou plusieurs champs d'une transaction existante
- Supprimer une transaction avec confirmation

### ✅ Tableau de bord financier
- Vue d'ensemble : revenus totaux, dépenses, solde, taux d'épargne, moyenne des dépenses
- Répartition des dépenses par catégorie avec barre visuelle proportionnelle
- Répartition des revenus par catégorie
- Top 5 des dépenses les plus élevées
- Évolution mensuelle sur les 12 derniers mois
- Statistiques du mois en cours avec évaluation automatique (positif / déficit)

### 🔲 À implémenter
- Gestion des catégories (CRUD)
- Bilan mensuel détaillé
- Export CSV

---

## Données

Les données sont stockées **en mémoire** pendant la session. Elles sont perdues à la fermeture de l'application (la persistance via export CSV est prévue).

8 catégories sont créées par défaut au démarrage : Alimentation, Logement, Transport, Loisirs, Santé, Salaire, Freelance, Autre revenu.

---

## Workflow Git du groupe

Le travail se fait sur la branche `develop`. Ne jamais committer directement sur `main`.

**Récupérer les modifications du groupe :**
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
