# Étude de cas – Diagnostic et correction d'un problème lors de la création d'un employé

## 1. Contexte

Le module de gestion des employés permet à une entreprise authentifiée de créer et de gérer ses employés.

Chaque employé peut être associé à :
- Un département.
- Un poste.
- Un responsable hiérarchique facultatif.

Ces relations doivent respecter les règles d'appartenance à l'entreprise afin de garantir la cohérence des données dans un environnement multi-entreprise.

## 2. Reproduction du problème

Lors des tests de création d'un employé avec Swagger, j'ai utilisé un département ou un poste appartenant à une autre entreprise.

La base de données a correctement rejeté l'insertion grâce aux contraintes de clés étrangères composites.

Cependant, l'API retournait une erreur HTTP 500, car l'application ne vérifiait pas ces références avant la persistance.

Le problème concernait donc l'absence de validation applicative préalable et la remontée d'une exception technique au lieu d'une réponse métier explicite.

## 3. Analyse de la cause racine

Initialement, le service effectuait déjà certaines vérifications, notamment :
- La détection des doublons.
- La validation des dates de l'employé.
- Les contrôles liés aux informations de création.

Ces vérifications auraient dû être effectuées au niveau de la couche Application, avant toute opération de persistance.

Les contraintes de la base de données protégeaient bien l'intégrité des données, mais l'application laissait SQL Server détecter en premier ces références invalides. L'exception technique remontait ensuite jusqu'à l'API sous forme d'une erreur HTTP 500.

## 4. Investigation technique

Pour identifier précisément l'origine du problème, j'ai examiné :

- L'entité `Employee`.
- Les relations entre `Employee`, `Departement` et `Position`.
- Les configurations Entity Framework Core.
- Les contraintes de clés étrangères composites.
- `EmployeeService`.
- `EmployeeRepository`.

J'ai notamment constaté que l'entité `Position` contient les deux propriétés :

- `EntrepriseId`
- `DepartementId`

Cette structure permettait de vérifier non seulement l'appartenance du poste à une entreprise, mais également son rattachement au département sélectionné.

## 5. Correction implémentée

J'ai ajouté deux méthodes au repository.

### Vérification du département

```csharp
Task<bool> DepartmentExistsAsync(
    Guid departmentId,
    int entrepriseId,
    CancellationToken ct = default);
```

Cette méthode vérifie que le département existe et appartient à l'entreprise de l'utilisateur authentifié.

### Vérification du poste

```csharp
Task<bool> PositionBelongsToDepartmentAsync(
    Guid positionId,
    Guid departmentId,
    int entrepriseId,
    CancellationToken ct = default);
```

Cette méthode vérifie simultanément que le poste appartient à l'entreprise concernée et au département sélectionné.

### Intégration dans le service

Le service `EmployeeService` exécute ces deux vérifications avant la création de l'entité et avant les appels à `AddAsync` et `SaveChangesAsync`.

Lorsqu'une référence est invalide, une `BusinessException` est levée.

Le gestionnaire centralisé des exceptions intercepte cette exception et retourne une réponse HTTP 400 avec un message explicite.

Les contraintes de clés étrangères composites dans SQL Server sont conservées.

## 6. Vérification

Les scénarios suivants ont été exécutés avec Swagger :

| Scénario | Résultat attendu | Résultat vérifié |
|---|---|---|
| Département appartenant à une autre entreprise | HTTP 400 | HTTP 400 |
| Poste appartenant à une autre entreprise ou à un autre département | HTTP 400 | HTTP 400 |
| Département et poste valides | HTTP 201 | HTTP 201 |

Les deux premiers scénarios ont été vérifiés et retournent bien HTTP 400.

Le scénario de création valide doit encore être exécuté avant de confirmer le HTTP 201.

## 7. Résultat obtenu

La correction déplace les vérifications des relations métier vers la couche Application, tout en conservant les contraintes d'intégrité de la base de données.

Elle permet :

- De détecter les références invalides avant la persistance.
- De retourner des erreurs applicatives explicites.
- D'éviter de laisser remonter une exception de base de données pour ces cas de validation.
- De conserver une protection supplémentaire au niveau SQL Server.

## 8. Prise en compte du contexte et arbitrage technique

Avant d'utiliser Codex, je lui ai fourni le contexte du projet, son architecture actuelle, son état d'avancement et mes contraintes de livraison.

J'ai notamment précisé que :

- Le projet ERP est encore en cours de développement.
- Je souhaitais livrer cette démonstration technique dans un délai aussi court que possible.
- La correction devait rester ciblée et réutiliser les services, interfaces et composants existants.
- Il fallait éviter d'ajouter des services ou des abstractions supplémentaires qui n'étaient pas indispensables à ce problème.

J'ai donc privilégié une solution pragmatique, cohérente avec l'architecture existante et adaptée au périmètre de la démonstration.

Je suis néanmoins conscient que, dans un scénario nominal et pour un projet destiné à évoluer à long terme, il est essentiel de bien séparer les responsabilités, de maintenir des services spécialisés et d'éviter les classes qui accumulent trop de responsabilités (*God Classes*).

Ce choix représente un compromis lié au délai et à l'état d'avancement du projet, et non une remise en question des principes de conception logicielle.

## 9. Enseignements tirés

- Les contraintes de la base de données et les validations applicatives ont des responsabilités complémentaires.
- Dans une architecture multi-entreprise, il faut vérifier l'appartenance des entités associées, et pas uniquement celle de l'entité principale.
- Les suggestions générées par une IA doivent être confrontées au modèle de domaine réel.
- Le contexte et les contraintes fournis à un assistant IA influencent la pertinence de ses propositions.
- Les tests de régression permettent de vérifier qu'une correction ne réintroduit pas le problème.
- Une solution pragmatique doit rester cohérente avec les objectifs et l'état d'avancement du projet.