# Gestion des employés – Démonstration technique

## 1. Présentation du projet

**Projet :** ERP Web API (projet personnel en cours de développement)
**Technologies :** .NET 10, ASP.NET Core Web API, Entity Framework Core, SQL Server
**Architecture :** Clean Architecture
**Authentification :** JWT Bearer
**Tests :** xUnit, Moq
**Assistant de développement IA :** OpenAI Codex

Je développe actuellement une solution ERP dans le cadre d'un projet personnel. L'objectif est de construire progressivement une API backend modulaire, multi-entreprise (multi-tenant), avec plusieurs modules de gestion.

Le projet est toujours en cours de développement et l'ensemble des fonctionnalités de l'ERP n'est pas encore finalisé.

Pour cette démonstration technique, j'ai isolé le module **Employee Management (Gestion des employés)** afin de présenter une fonctionnalité concrète sur laquelle j'ai travaillé, ainsi que les choix techniques et les corrections que j'ai apportés.

La démonstration se concentre notamment sur un problème de validation multi-entreprise rencontré lors de la création d'un employé.

L'objectif est de démontrer ma capacité à :

- Comprendre et faire évoluer une architecture backend existante.
- Concevoir et développer une fonctionnalité dans une solution ERP en cours de construction.
- Diagnostiquer une erreur API liée à la base de données.
- Utiliser un assistant de développement IA et examiner ses suggestions.
- Implémenter des validations métier.
- Écrire et exécuter des tests de régression.
- Vérifier le comportement de l'API à travers Swagger.

**Périmètre de cette démonstration :** le module Employee Management et les éléments de l'architecture nécessaires à son fonctionnement. Il ne s'agit pas d'une présentation de l'ERP complet.

## 2. Architecture et flux d'une requête

Le projet est organisé en quatre couches principales :

- **API :** gestion des endpoints HTTP et des requêtes.
- **Application :** règles métier et services applicatifs.
- **Domain :** entités, abstractions et concepts métier.
- **Infrastructure :** Entity Framework Core, repositories et accès à la base de données.

### Flux de création d'un employé

```text
Swagger / HTTP POST
        |
        v
EmployeesController
        |
        v
EmployeeService
        |
        v
EmployeeRepository
        |
        v
Entity Framework Core
        |
        v
SQL Server
```

L'identifiant `EntrepriseId` de l'utilisateur authentifié est récupéré à partir du contexte utilisateur courant. Il permet de rattacher la création de l'employé à la bonne entreprise et de vérifier les entités associées.

## 3. Problème initial

Lors des tests de l'endpoint de création d'un employé, j'ai reproduit un problème lié aux références entre entreprises.

Une requête de création pouvait contenir un département ou un poste appartenant à une autre entreprise.

Les clés étrangères composites définies dans SQL Server empêchaient correctement l'insertion de données invalides. Cependant, l'application ne vérifiait pas ces références avant la persistance.

Par conséquent, l'exception provenant de la base de données remontait jusqu'à l'API et provoquait une réponse HTTP 500.

```text
HTTP 500 Internal Server Error

Microsoft.EntityFrameworkCore.DbUpdateException
An error occurred while saving the entity changes.
```

Le problème ne constituait donc pas une faille d'isolation entre entreprises démontrée. Il s'agissait d'un problème de validation au niveau applicatif et de gestion des exceptions.

![Erreur HTTP 500 avant correction](./screenshots/before-fix-http-500.png)

## 4. Analyse assistée par l'IA

Avant de commencer, je lui ai fourni le contexte du projet, son architecture actuelle, son état d'avancement et l'objectif de la démonstration.

J'ai notamment précisé plusieurs contraintes :

Le projet ERP est encore en cours de développement et n'est pas terminé.

L'objectif immédiat est de livrer une démonstration technique fonctionnelle dans un délai court.

Il faut privilégier une correction ciblée, en réutilisant les services, interfaces et composants déjà existants.

Il ne faut pas introduire de nouveaux services ou de nouvelles couches inutilement pour résoudre un problème limité.

Cette contextualisation permettait de garder les propositions de Codex cohérentes avec l'état réel du projet et d'éviter une refonte disproportionnée.


![Premier prompt fourni à Codex](./screenshots/codex-prompt-1.png)

![Deuxième prompt fourni à Codex](./screenshots/codex-prompt-2.png)

4.2 Analyse et proposition initiale

La première suggestion de Codex consistait à vérifier l'existence des entités référencées avant d'enregistrer l'employé.

Après avoir examiné le modèle de domaine, j'ai affiné cette proposition :

Le département doit appartenir à l'entreprise de l'utilisateur authentifié.

Le poste sélectionné doit appartenir à cette même entreprise.

Le poste sélectionné doit également être rattaché au département choisi.

Cette adaptation a permis d'aligner les validations proposées sur les relations réelles entre les entités.

4.3 Arbitrage technique et limites de l'approche

J'ai privilégié une correction ciblée et pragmatique, adaptée au périmètre de cette démonstration et à l'état d'avancement du projet.

Cela ne signifie pas que je considère cette organisation comme une architecture définitive pour un ERP complet.

Dans un scénario nominal, avec un projet arrivé à maturité, je suis conscient qu'il est important de mieux séparer les responsabilités, de maintenir des services cohérents et spécialisés et d'éviter les God Classes, c'est-à-dire les classes qui accumulent trop de responsabilités.

L'objectif était donc de trouver un équilibre entre la qualité de la correction, la cohérence avec l'architecture existante et le délai de livraison de la démonstration.

![Analyse et suggestions de Codex](./screenshots/codex-analysis.png)

## 5. Solution implémentée

### Validation du département

Le service vérifie que le département appartient à l'entreprise de l'utilisateur authentifié.

```csharp
if (!await _repository.DepartmentExistsAsync(
    request.DepartmentId, entrepriseId, ct))
{
    throw new BusinessException(
        "Selected department does not exist in your company.");
}
```

### Validation du poste

Le service vérifie que le poste appartient à la fois au département sélectionné et à l'entreprise de l'utilisateur authentifié.

```csharp
if (!await _repository.PositionBelongsToDepartmentAsync(
    request.PositionId,
    request.DepartmentId,
    entrepriseId,
    ct))
{
    throw new BusinessException(
        "Selected position does not belong to the selected department.");
}
```

Ces deux vérifications sont exécutées avant les appels à `AddAsync` et `SaveChangesAsync`.

Les clés étrangères composites définies dans la base de données sont conservées comme mécanisme supplémentaire de protection de l'intégrité des données.

## 6. Vérification de l'API avec Swagger

### Test A – Département appartenant à une autre entreprise

**Entreprise authentifiée :** 3

Résultat attendu :

```json
{
  "status": 400,
  "message": "Selected department does not exist in your company."
}
```

**Résultat obtenu :** HTTP 400 Bad Request.

![Validation du département - HTTP 400](./screenshots/department-validation-400.png)

### Test B – Poste appartenant à une autre entreprise ou à un autre département

**Département :** Finance – Entreprise 3
**Poste :** Software Developer – Entreprise 1

Résultat attendu :

```json
{
  "status": 400,
  "message": "Selected position does not belong to the selected department."
}
```

**Résultat obtenu :** HTTP 400 Bad Request.

![Validation du poste - HTTP 400](./screenshots/position-validation-400.png)

### Test C – Création valide d'un employé

**Département :** Finance – Entreprise 3
**Poste :** Accountant – Entreprise 3

**Résultat attendu :** HTTP 201 Created.

L'employé doit être créé et rattaché à l'entreprise de l'utilisateur authentifié.

**Résultat obtenu :** HTTP 201 Created.

![Création valide d'un employé - HTTP 201](./screenshots/valid-employee-creation-201.png)

## 7. Tests unitaires

Un test unitaire a été ajouté à l'aide de xUnit et Moq.

Ce test simule un département qui n'appartient pas à l'entreprise de l'utilisateur authentifié.

Il vérifie que :

- Le service rejette la demande de création.
- La méthode `AddAsync` du repository n'est jamais appelée.
- La méthode `SaveChangesAsync` n'est jamais appelée.

Exécution des tests :

```powershell
dotnet test tests/ERP_WebAPI.Tests/ERP_WebAPI.Tests.csproj
```

![Résultat des tests unitaires](./screenshots/unit-tests-passed.png)

**Capture d'écran :** `screenshots/unit-tests-passed.png`

## 8. Revue du code et Git

Les modifications finales ont été examinées à l'aide de Git :

```powershell
git status
git diff
```

Principaux fichiers concernés :

- `EmployeeService.cs`
- `IEmployeeRepository.cs`
- `EmployeeRepository.cs`
- `EmployeeServiceTests.cs`
- `Program.cs`

L'implémentation conserve les contraintes existantes dans la base de données et ajoute des validations au niveau applicatif avant la persistance.

![Revue des modifications Git](./screenshots/git-status.png)

## 9. Points clés à retenir

Ce travail m'a permis de mettre en pratique :

- Le traitement des requêtes avec ASP.NET Core.
- La Clean Architecture et la séparation des responsabilités.
- Le contexte multi-entreprise basé sur l'authentification JWT.
- Entity Framework Core et les clés étrangères composites.
- Les validations métier dans un environnement multi-entreprise.
- La gestion centralisée des exceptions.
- Les tests unitaires avec xUnit et Moq.
- Le développement assisté par l'IA et la revue humaine du code.

L'objectif principal était de transformer une erreur provenant de la base de données en une réponse de validation applicative prévisible, tout en préservant l'intégrité des données.

---

## Navigation

- [← Retour à la démonstration principale](./EMPLOYEE_MANAGEMENT_DEMO.md)
- [Architecture et flux](./EMPLOYEE_REQUEST_FLOW.md)
- [Cas de débogage](./DEBUGGING_CASE.md)
- [Session assistée par IA](./AI_SESSION.md)
