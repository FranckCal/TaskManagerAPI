# TaskManager API - Test Technique Cyberjet

Ce projet est une API REST développée en **ASP.NET Core 8** pour la gestion de tâches (To-Do List). L'architecture a été pensée pour être robuste, testable et conforme aux standards professionnels .NET.

## 🚀 Fonctionnalités implémentées
- **CRUD complet** : Création, lecture, modification et suppression de tâches.
- **Filtre par statut** : Endpoint dédié pour filtrer les tâches (terminées ou en cours).
- **Validation des données** : Utilisation des Data Annotations pour garantir l'intégrité des entrées.
- **Gestion des Priorités** : Système d'urgence géré par Enums (Low, Medium, High).

## 🏗️ Architecture et Bonnes Pratiques
- **Injection de Dépendances (DI)** : Utilisation du moteur natif de .NET pour injecter les services (`ITaskService`) dans les contrôleurs. Cela permet un découplage fort et facilite la maintenance.
- **Modèle DTO (Data Transfer Objects)** : Utilisation de DTOs pour isoler la couche de persistance de la couche de présentation.
- **Architecture Propre** : Séparation nette entre les contrôleurs, la logique métier (Services) et l'accès aux données (EF Core).

## 🗄️ Base de données (SQL Server)
Conformément au challenge, la persistance est gérée via SQL Server :
- **Script SQL** : Un script de création complet avec historique des migrations est disponible dans le dossier `/Scripts/init_db.sql`.
- **Automatisation** : L'application utilise `EnsureCreated()` au démarrage pour initialiser la base et injecter un jeu de données de test (Seed Data) automatiquement.
- **Configuration** : La chaîne de connexion pointe par défaut vers **(localdb)\MSSQLLocalDB** (configuré dans `appsettings.json`).

## 🧪 Tests Unitaires (Bonus)
Le projet inclut une suite de tests unitaires pour valider les règles métier :
- **Frameworks** : xUnit & Moq.
- **Exécution** : Via l'Explorateur de tests de Visual Studio ou la commande `dotnet test`.

## 🛠️ Lancement du projet
1. Ouvrir **TaskManagerAPI.sln** avec Visual Studio 2022.
2. Appuyer sur **F5**.
3. L'interface **Swagger** s'ouvre automatiquement pour tester les endpoints.