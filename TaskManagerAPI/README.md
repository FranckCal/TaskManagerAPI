# TaskManagerAPI - Test Technique

Ce projet est une API REST développée en **ASP.NET Core 8** pour la gestion de tâches (To-Do List). Elle met en œuvre les bonnes pratiques de développement : séparation des responsabilités via DTOs, persistance des données avec Entity Framework Core et tests unitaires.

## 🚀 Fonctionnalités
- **CRUD Complet** : Création, lecture, modification et suppression de tâches.
- **Gestion des Priorités** : Système d'urgence (Low, Medium, High) géré par Enum.
- **Filtrage Intelligent** : Possibilité de filtrer les tâches par statut.
- **Architecture Propre** : Utilisation de DTOs  pour découpler la base de données de l'interface API.
- **Documentation Interactive** : Swagger intégré pour tester les points de terminaison facilement.

## 🛠️ Installation et Configuration

### 1. Prérequis
- **Visual Studio 2022** (ou VS Code avec le SDK .NET).
- **SQL Server** (Instance LocalDB ou Express).

### 2. Base de données
Le projet utilise **Entity Framework Core**. Pour initialiser la base de données, vous avez deux options :

#### Option A : Via Entity Framework
Ouvrez la **Console du Gestionnaire de package** dans Visual Studio et exécutez la commande suivante pour appliquer les migrations :

PM> Update-Database

#### Option B : Via Script SQL Manuel
Le script se trouve dans le dossier Scripts. Exécutez-le dans votre instance SQL Server pour créer la base de données et les tables nécessaires.

Au premier lancement, l'application initialise automatiquement la base avec un jeu de données de test (le projet "Choucroute du week-end").
Cela vous permet de tester immédiatement les fonctionnalités de filtrage et d'affichage sans saisie manuelle

### 3. Lancement
Configurez la chaîne de connexion dans le fichier appsettings.json si nécessaire.

Appuyez sur F5 dans Visual Studio pour lancer l'API.

L'interface Swagger s'ouvrira automatiquement pour tester les endpoints.

## 🧪 Tests Unitaires
La solution inclut un projet de tests utilisant xUnit et Moq.

Pour exécuter les tests : Utilisez l'Explorateur de tests de Visual Studio ou lancez la commande dotnet test à la racine de la solution.