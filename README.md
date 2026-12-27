# ERP Web API

**API backend ERP multi-entreprise développée avec .NET 10 et ASP.NET Core.**

Ce projet personnel a pour objectif de concevoir progressivement une API ERP modulaire, avec une architecture organisée, une gestion des utilisateurs et des entreprises, ainsi que plusieurs modules métier.

Le dépôt contient également une démonstration technique du module **Employee Management**, illustrant le développement backend, la validation des données, le débogage et l'utilisation d'un assistant IA dans le processus de développement.

---

## 1. Technologies utilisées

| Catégorie | Technologies |
|---|---|
| Backend | C#, .NET 10, ASP.NET Core Web API |
| ORM | Entity Framework Core |
| Base de données | SQL Server |
| Architecture | Clean Architecture |
| Authentification | JWT Bearer |
| Tests | xUnit, Moq |
| Documentation API | Swagger / OpenAPI |
| Assistance au développement | OpenAI Codex |
| Gestion de versions | Git, GitHub |

## 2. Architecture du projet

Le projet suit une organisation inspirée de la Clean Architecture afin de séparer les responsabilités :

```text
ERP_WebAPI/
│
├── ERP_WebAPI.API/
│   ├── Controllers/
│   └── Program.cs
│
├── ERP_WebAPI.Application/
│   ├── Abstractions/
│   ├── DTOs/
│   └── Services/
│
├── ERP_WebAPI.Domain/
│   ├── Entities/
│   ├── Enums/
│   └── Abstraction/
│
├── ERP_WebAPI.Infrastructure/
│   ├── Persistence/
|   ├── Identity/
│   └── Repositories/
│
├── tests/
│   └── ERP_WebAPI.Tests/
│
└── docs/
    └── demo/
```

### Responsabilités des couches

- **API :** expose les endpoints HTTP, reçoit les requêtes et gère les réponses.
- **Application :** contient les services métier, les validations et les abstractions nécessaires.
- **Domain :** regroupe les entités, les règles métier et les contrats du domaine.
- **Infrastructure :** implémente l'accès aux données et les mécanismes de persistance.
- **Tests :** contient les tests automatisés des services applicatifs.

## 3. Démonstration technique : Employee Management

Une démonstration ciblée est disponible autour de la création d'employés dans un environnement multi-entreprise.

Elle met en évidence un cas concret de débogage : la validation des références entre employés, départements et postes.

### Problème initial

Lorsqu'un utilisateur sélectionnait un département ou un poste qui ne correspondait pas à son entreprise, les contraintes de clés étrangères composites de SQL Server rejetaient l'insertion.

L'API retournait alors une erreur HTTP 500 au lieu d'un message métier explicite.

### Correction apportée

Des validations applicatives ont été ajoutées avant l'opération de persistance :

- Vérifier que le département appartient à l'entreprise de l'utilisateur authentifié.
- Vérifier que le poste appartient à la même entreprise et au département sélectionné.
- Retourner une erreur HTTP 400 avec un message explicite lorsque les références sont invalides.
- Conserver les contraintes de clés étrangères composites en base de données pour garantir l'intégrité des données.

### Scénarios vérifiés

| Scénario | Résultat attendu | Vérification |
|---|---:|---|
| Département appartenant à une autre entreprise | HTTP 400 | Validé |
| Poste ne correspondant pas au département | HTTP 400 | Validé |
| Département et poste valides | HTTP 201 | Validé |
| Test unitaire de validation | Test réussi | Validé |

## 4. Développement assisté par IA

Codex a été utilisé comme assistant de développement pour analyser une erreur, examiner le contexte technique et proposer une première approche de correction.

Le travail a notamment consisté à :

- Fournir le contexte métier et technique à l'assistant.
- Examiner les propositions générées.
- Vérifier les relations entre les entités et les contraintes existantes.
- Adapter la solution à l'architecture du projet.
- Vérifier le comportement à l'aide de tests unitaires et de scénarios Swagger.

L'assistant IA intervient comme un outil d'aide au développement. Les propositions ont été examinées et validées avant leur intégration.

## 5. Documentation de la démonstration

La documentation détaillée est disponible dans [`docs/demo/`](./docs/demo/).

| Document | Description |
|---|---|
| [Présentation de la démonstration](./docs/demo/EMPLOYEE_MANAGEMENT_DEMO.md) | Vue d'ensemble et déroulement de la démonstration |
| [Architecture et flux d'une requête](./docs/demo/EMPLOYEE_REQUEST_FLOW.md) | Parcours d'une requête HTTP dans l'application |
| [Cas de débogage](./docs/demo/DEBUGGING_CASE.md) | Analyse du problème et correction technique |
| [Session assistée par IA](./docs/demo/AI_SESSION.md) | Utilisation de Codex et validation des suggestions |

Des captures d'écran illustrent les erreurs initiales, les corrections, les tests et les résultats obtenus dans `docs/demo/screenshots/`.

## 6. Exécution du projet

### Prérequis

- .NET 10 SDK
- SQL Server ou SQL Server LocalDB
- Visual Studio Code ou Visual Studio

### Cloner le dépôt

```bash
git clone https://github.com/LHARIMEahmed/ERP_WebAPI_Klicky.gi
cd erp_webapi_klicky
```

### Configurer la connexion à la base de données

Configurer la chaîne de connexion SQL Server dans les paramètres locaux de l'application.

Ne jamais publier de mots de passe ou de chaînes de connexion contenant des informations sensibles.

### Lancer l'API

```bash
dotnet restore
dotnet build
dotnet run --project ERP_WebAPI.API
```

L'URL de Swagger dépend de la configuration de lancement de l'application.

## 7. Exécuter les tests

Pour lancer les tests automatisés :

```bash
dotnet test ERP_WebAPI.slnx
```

Les tests du module Employee Management permettent notamment de vérifier le comportement du service lorsque les références sélectionnées ne sont pas valides.

---

## 8. État du projet

Ce dépôt correspond à un projet personnel en cours de développement. La démonstration Employee Management présente un périmètre fonctionnel ciblé et vérifié ; elle ne représente pas un ERP complet prêt pour une mise en production.

L'objectif est de faire évoluer progressivement le projet tout en conservant une séparation claire des responsabilités, une intégrité des données et une approche de développement vérifiable.

---

**Auteur :** Ahmed L'harime  
**Projet :** ERP Web API  
**Branche de démonstration :** `demo/klicky-employee`
