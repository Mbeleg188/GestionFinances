# GestionFinances — Documentation personnelle complète

Application console de gestion des finances personnelles en **C# .NET 9**, architecture **MVC**.  
Dépôt : https://github.com/Mbeleg188/GestionFinances  
Branche de travail : **develop**

---

## Lancer le projet

```bash
git checkout develop
git pull origin develop
dotnet run
```

Lancer les tests :
```bash
dotnet test Tests/GestionFinances.Tests.csproj
```

---

## Exigences du cahier des charges satisfaites

| Exigence | Fichier(s) |
|---|---|
| Application en MVC, dépôt public | Architecture complète + GitHub |
| `Repository<T>` interface de gestion de liste | `Data/IRepository.cs` |
| `RepositoryImplement` (classe) | `Data/TransactionRepository.cs`, `Data/CategorieRepository.cs` |
| `Model` (classe) | `Models/Transaction.cs`, `Models/Categorie.cs`, `Models/BilanMensuel.cs` |
| `Service<T>` interface | `Services/IService.cs`, `Services/ITransactionService.cs` |
| `ServiceImplement` (classe qui implémente l'interface) | `Services/TransactionServiceImpl.cs`, `Services/CategorieServiceImpl.cs` |
| Controller, View, interface console | Dossiers `Controllers/` et `Views/` |
| Au moins 4 fonctions | Chaque service en a bien plus de 4 |
| Au moins 5 classes | Transaction, Categorie, BilanMensuel, TransactionRepository, CategorieRepository, ... |
| Utilise des lambdas | `Where`, `FirstOrDefault`, `OrderBy`, `Sum`, `Any`, `GroupBy`, `Select` partout |

---

## Structure des fichiers

```
GestionFinances/
│
├── Program.cs                              Point d'entrée
│
├── Models/
│   ├── TypeTransactions.cs                 Enum : Revenu | Depense | Epargne
│   ├── TypeCategorie.cs                    Enum : Revenu | Depense
│   ├── Categorie.cs                        Classe catégorie
│   ├── Transaction.cs                      Classe transaction
│   ├── MoyenPaiement.cs                    Enum : Especes | CarteBancaire | MobileMoney
│   └── BilanMensuel.cs                     Record immuable résumé mensuel
│
├── Data/
│   ├── ApplicationData.cs                  Stockage central en mémoire
│   ├── IRepository.cs                      Interface générique Repository<T>
│   ├── TransactionRepository.cs            Implémentation Repository pour Transaction
│   └── CategorieRepository.cs             Implémentation Repository pour Categorie
│
├── Services/
│   ├── IService.cs                         Interface générique Service<T>
│   ├── ITransactionService.cs              Interface spécifique transactions
│   ├── TransactionServiceImpl.cs           Implémentation ITransactionService
│   ├── CategorieServiceImpl.cs             Implémentation IService<Categorie>
│   ├── GestionTransactionService.cs        Service statique (utilisé par les controllers)
│   ├── GestionCategorieService.cs          Service statique (utilisé par les controllers)
│   ├── CalculFinancierService.cs           Agrégats et statistiques
│   └── ExportCsvService.cs                 (vide — à implémenter)
│
├── Views/
│   ├── MenuView.cs
│   ├── TransactionView.cs
│   ├── CategoryView.cs
│   ├── TableauBordView.cs
│   ├── BilanView.cs
│   └── ExportView.cs
│
├── Controllers/
│   ├── MenuController.cs
│   ├── TransactionController.cs
│   ├── CategorieController.cs
│   ├── TableauBordController.cs
│   ├── BilanController.cs
│   └── ExportController.cs
│
├── Tests/
│   ├── TransactionServiceTests.cs          13 tests sur TransactionServiceImpl
│   ├── CategorieServiceTests.cs            6 tests sur CategorieServiceImpl + GestionCategorieService
│   ├── BilanMensuelTests.cs                4 tests sur le record BilanMensuel
│   └── RepositoryTests.cs                 4 tests sur les repositories
│
└── Exports/                                Fichiers CSV générés
```

---

## Les modèles

### TypeTransaction
Trois valeurs : `Revenu`, `Depense`, `Epargne`.  
Utilisé uniquement sur les **transactions**. Ne pas confondre avec `TypeCategorie`.

### TypeCategorie
Deux valeurs : `Revenu`, `Depense`.  
Utilisé uniquement sur les **catégories**. L'épargne n'a pas de catégorie.

### Categorie
Champs : `Id`, `Nom`, `TypeCategorie`, `Active` (bool).  
Méthodes : `ModifierNom(string)`, `Desactiver()`, `Reactiver()`.  
Une catégorie désactivée reste visible mais ne peut plus être assignée. Elle ne peut pas être supprimée si une transaction l'utilise.

### Transaction
Champs : `Id`, `Description`, `Montant`, `TypeTransaction`, `Categorie?`, `Date`, `MoyenPaiement`.  
Si le type est `Epargne`, la catégorie est automatiquement mise à `null` à la création et à la modification.  
Méthode `LibelleMoyen()` retourne le label lisible du moyen de paiement.

### MoyenPaiement
Trois valeurs : `Especes`, `CarteBancaire`, `MobileMoney`.  
Chaque transaction a obligatoirement un moyen de paiement.

### BilanMensuel
Record immuable (sealed record) avec propriétés calculées :
- `Resultat` = Revenus − Dépenses
- `Disponible` = Résultat − Épargne
- `TauxEpargne` = Épargne / Revenus × 100 (retourne `null` si Revenus = 0)

---

## Les interfaces

### IRepository\<T\>
Contrat générique de gestion d'une liste en mémoire.  
Méthodes : `Ajouter(T)`, `ObtenirParId(int)`, `ObtenirTout()`, `Modifier(T)`, `Supprimer(int)`.

### IService\<T\>
Contrat générique de service métier.  
Méthodes : `Ajouter(T)`, `Rechercher(int)`, `ListerTout()`, `Modifier(int, T)`, `Supprimer(int)`.

### ITransactionService
Contrat spécifique aux transactions.  
Méthodes : `Ajouter(...)`, `ObtenirTout()`, `ObtenirParType(...)`, `ObtenirParPeriode(...)`, `ObtenirParCategorie(...)`, `ObtenirParId(...)`, `AppliquerModification(...)`, `Supprimer(...)`, `TotalRevenus()`, `TotalDepenses()`, `TotalEpargne()`, `Solde()`.

---

## Les services

### GestionTransactionService (static — utilisé par les controllers)
- `Ajouter(description, montant, type, categorie, date, moyen)`
- `ObtenirTout()`, `ObtenirParType(type)`, `ObtenirParPeriode(debut, fin)`, `ObtenirParCategorie(id)`, `ObtenirParId(id)`
- `AppliquerModification(cible, ...)` — modifie tous les champs en une fois
- `Supprimer(transaction)`
- `TotalRevenus()`, `TotalDepenses()`, `TotalEpargne()`, `Solde()`

### GestionCategorieService (static — utilisé par les controllers)
- `AjouterCategorie(nom, type)` — vérifie doublon et caractères de contrôle
- `ObtenirCategories()`, `RechercherCategorie(id)`
- `ModifierCategorie(id, nouveauNom)` — refuse les doublons
- `SupprimerCategorie(id)` — refuse si utilisée par une transaction
- `DesactiverCategorie(id)`, `ReactiverCategorie(id)`

### TransactionServiceImpl (instance — implémente ITransactionService)
Même logique que `GestionTransactionService` mais en instance, via `TransactionRepository`.

### CategorieServiceImpl (instance — implémente IService\<Categorie\>)
Même logique que `GestionCategorieService` mais en instance, via `CategorieRepository`.  
Méthodes supplémentaires : `ListerActives()`, `ListerParType(TypeCategorie)`.

### CalculFinancierService (instance — pour tableau de bord et bilan)
Totaux globaux : `TotalRevenus()`, `TotalDepenses()`, `TotalEpargne()`, `ResultatGlobal()`, `Solde()`.  
Par mois : `RevenusParMois(a,m)`, `DepensesParMois(a,m)`, `EpargneParMois(a,m)`, `ResultatParMois(a,m)`, `DisponibleParMois(a,m)`.  
Taux : `TauxEpargneParMoisFormate(a,m)`, `TauxEpargneGlobalFormate()`.  
Répartitions : `RepartitionDepenses()`, `RepartitionDepensesParMois(a,m)`, `RepartitionRevenus()`.  
Autres : `TopDepenses(n)`, `EvolutionMensuelle()`, `NombreTransactions()`, `MoyenneDepenses()`.

---

## Les fonctionnalités (menu principal)

### 1 — Gestion des catégories
- Ajouter (Revenu ou Dépense, doublon bloqué, caractères de contrôle bloqués)
- Afficher toutes avec statut Active/Inactive
- Modifier le nom
- Supprimer (bloqué si utilisée dans une transaction)
- Désactiver / Réactiver

### 2 — Gestion des transactions
- Ajouter : description, montant, type (Revenu/Dépense/Épargne), catégorie, date, moyen de paiement
- Récapitulatif affiché avant confirmation
- Historique coloré : vert = revenu, rouge = dépense, cyan = épargne
- Filtres : par type, par période (deux dates), par catégorie
- Modifier champ par champ avec confirmation
- Supprimer avec confirmation

### 3 — Tableau de bord financier
- Vue d'ensemble : revenus, dépenses, épargne, résultat, solde disponible, taux d'épargne, moyenne dépenses
- Répartition des dépenses par catégorie avec barre visuelle proportionnelle
- Répartition des revenus par catégorie
- Top 5 des dépenses les plus élevées
- Évolution mensuelle sur 12 mois glissants
- Statistiques du mois en cours

### 4 — Bilan mensuel
- Choix libre du mois/année (mois futur bloqué, Entrée = mois courant)
- Résumé : revenus, dépenses, résultat, épargne, disponible restant, taux d'épargne
- Répartition des dépenses par catégorie pour le mois sélectionné
- Changer de mois sans quitter le menu

### 5 — Export CSV
- Dossier de sortie : `Exports/`
- `ExportCsvService` vide — à implémenter

---

## Les tests (27 tests, 0 échec)

| Classe de test | Nb | Ce qui est testé |
|---|---|---|
| `TransactionServiceTests` | 13 | Ajout, totaux, solde, filtres par type/période, modification, suppression |
| `CategorieServiceTests` | 6 | Ajout, doublon, désactivation, réactivation, suppression libre/bloquée |
| `BilanMensuelTests` | 4 | Résultat, Disponible, TauxEpargne nul, TauxEpargne calculé |
| `RepositoryTests` | 4 | ObtenirParId, Supprimer, AjouterEtLister, ID inexistant |

Lancer les tests :
```bash
dotnet test Tests/GestionFinances.Tests.csproj
```

---

## Données en mémoire

Tout est stocké dans `ApplicationData` pendant la session. À la fermeture, les données sont perdues.

Catégories créées au démarrage : Alimentation, Logement, Transport, Loisirs, Santé (Dépense) — Salaire, Freelance, Autre revenu (Revenu).

---

## Points importants

- `TypeTransaction` ≠ `TypeCategorie` : deux enums séparés. `TypeCategorie` n'a pas `Epargne`.
- Une transaction `Epargne` n'a jamais de catégorie, le code l'ignore automatiquement.
- `GestionTransactionService` et `GestionCategorieService` sont **static** : pas besoin de `new`.
- `CalculFinancierService`, `TransactionServiceImpl`, `CategorieServiceImpl` sont des **instances** : il faut faire `new`.
- Solde = Revenus − Dépenses − Épargne (l'épargne réduit le disponible).
- `ExportController` contient une copie de la boucle du menu principal — bug à corriger.

---

## Workflow Git

```bash
# Récupérer le travail des autres
git checkout develop
git pull origin develop

# Pousser ses modifications
git add .
git commit -m "feat: description"
git push origin develop

# Corriger le message du dernier commit (après push)
git commit --amend -m "nouveau message"
git push origin develop --force
```

Ne jamais travailler directement sur `main`.
