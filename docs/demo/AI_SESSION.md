# Développement assisté par l'IA – Session avec Codex

## 1. Objectif

J'ai utilisé OpenAI Codex comme assistant de développement pour analyser et corriger une erreur API rencontrée lors de la création d'un employé.

L'objectif était d'améliorer les validations au niveau applicatif tout en conservant les contraintes d'intégrité déjà définies dans la base de données.

## 2. Problème soumis à Codex

Lorsqu'un employé était créé avec un département ou un poste appartenant à une autre entreprise, SQL Server rejetait l'opération en raison des contraintes de clés étrangères composites.

Cependant, l'API retournait une erreur HTTP 500 au lieu d'une réponse de validation explicite.

J'ai demandé à Codex de m'aider à identifier l'origine du problème et à proposer une correction.

## 3. Contexte fourni à Codex

Avant de commencer l'analyse, je lui ai fourni le contexte du projet, notamment son architecture actuelle, son état d'avancement et mes objectifs.

J'ai précisé plusieurs contraintes :

- Le projet ERP est encore en cours de développement et n'est pas terminé.
- Je souhaitais livrer cette démonstration technique dans un délai aussi court que possible.
- La correction devait rester ciblée et s'intégrer dans l'architecture existante.
- Il fallait privilégier la réutilisation des services, interfaces et composants déjà disponibles.
- Il fallait éviter d'introduire de nouveaux services ou abstractions qui n'étaient pas nécessaires à la résolution du problème.

Cette contextualisation avait pour objectif d'obtenir des propositions adaptées à la situation réelle du projet, sans engager une refonte disproportionnée.

Je reste néanmoins conscient que, dans un scénario nominal et pour un projet destiné à évoluer à long terme, la séparation des responsabilités est essentielle. Il faut notamment éviter les classes qui accumulent trop de responsabilités (*God Classes*).

Mon choix était donc un compromis pragmatique lié au délai de livraison et à l'état d'avancement du projet, et non une remise en question de ces principes de conception.

## 4. Proposition initiale de l'IA

Codex a proposé de vérifier l'existence du département et du poste sélectionnés avant d'enregistrer l'employé.

Cette proposition constituait un bon point de départ, mais je l'ai examinée en fonction du modèle de domaine réel.

## 5. Revue humaine et amélioration de la proposition

En inspectant le modèle de domaine, j'ai constaté que l'entité `Position` contient les deux propriétés suivantes :

- `EntrepriseId`
- `DepartementId`

Par conséquent, vérifier uniquement l'existence d'un poste n'était pas suffisant.

J'ai affiné la logique de validation afin de vérifier que :

1. Le département appartient à l'entreprise de l'utilisateur authentifié.
2. Le poste appartient à cette même entreprise et au département sélectionné.

Cette analyse a permis d'adapter la proposition initiale aux relations réelles entre les entités.

## 6. Implémentation

J'ai ajouté deux méthodes au repository :

- `DepartmentExistsAsync`
- `PositionBelongsToDepartmentAsync`

Le service exécute ces vérifications avant la création de l'entité, l'appel à `AddAsync` et l'appel à `SaveChangesAsync`.

Ainsi, les références invalides sont détectées au niveau applicatif avant l'opération d'insertion en base de données.

Lorsqu'une référence est invalide, une `BusinessException` est levée et transformée en réponse HTTP 400 par le gestionnaire centralisé des exceptions.

Les contraintes de clés étrangères composites existantes sont conservées comme protection supplémentaire de l'intégrité des données.

## 7. Vérification de la correction

J'ai vérifié la correction à travers plusieurs scénarios :

- Un test unitaire vérifiant que les opérations de persistance ne sont pas exécutées lorsque le département est invalide.
- Une requête Swagger utilisant un département appartenant à une autre entreprise, qui a retourné HTTP 400.
- Une requête Swagger utilisant un poste qui ne correspond pas au département sélectionné, qui a également retourné HTTP 400.

Le scénario de création valide d'un employé reste à vérifier.

## 8. Ce que j'ai appris

- Les suggestions générées par une IA doivent être examinées à partir du modèle de domaine réel.
- Les relations entre les entités peuvent révéler des règles de validation qui ne sont pas immédiatement évidentes à partir de l'erreur initiale.
- Les contraintes de la base de données doivent être conservées même lorsque des validations applicatives sont ajoutées.
- Le contexte fourni à un assistant IA influence la pertinence et le périmètre de ses propositions.
- Les tests et les requêtes API sont indispensables pour vérifier une correction assistée par l'IA.
- Il est important de trouver un équilibre entre rapidité de livraison, qualité technique et évolutivité du projet.

## 9. Ma contribution

Codex m'a assisté dans l'analyse du problème et a proposé une première orientation pour le corriger.

De mon côté, j'ai :

- Fourni le contexte et les contraintes du projet.
- Inspecté les entités et leurs relations.
- Analysé la proposition initiale de Codex.
- Affiné les règles de validation.
- Intégré les vérifications dans le service existant.
- Préservé les contraintes d'intégrité de la base de données.
- Vérifié les scénarios invalides avec des tests unitaires et Swagger.

L'objectif était d'utiliser l'IA comme un outil d'assistance au développement, tout en conservant la maîtrise des décisions techniques et de la validation du résultat.