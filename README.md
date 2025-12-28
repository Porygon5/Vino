# VINO - Système de Gestion de Cave à Vin

Projet collaboratif BLOC 4 - CESI DI24

## Description

Application de gestion de stock et d'inventaire pour NEGOSUD, un négociant en vin. Le système permet de gérer les articles, les fournisseurs, les clients, les commandes et les inventaires.

## Stack technique

**Backend**
- ASP.NET Core 8.0 Web API
- Entity Framework Core 9.0.11
- PostgreSQL (Npgsql)
- JWT Authentication

**Frontend**
- WPF .NET Framework 4.7.2
- MaterialDesignThemes 5.3.0
- Architecture MVVM

**Structure du projet**
- VinoApi : API REST
- VinoModel : Entités et contexte EF Core
- VinoTransverse : DTOs partagés
- VinoWpfApp : Application cliente WPF

## Prérequis

- Visual Studio 2022 (ou version supérieure)
- .NET 8.0 SDK
- .NET Framework 4.7.2 Developer Pack
- PostgreSQL 14+ installé et configuré

## Installation

### 1. Cloner le projet

```bash
git clone [URL_DU_REPO]
cd Vino
```

### 2. Configuration de la base de données

Créer une base PostgreSQL vide :

```sql
CREATE DATABASE vino_db;
```

Configurer la chaîne de connexion dans `VinoApi/appsettings.json` :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=vino_db;Username=postgres;Password=votre_mot_de_passe"
  }
}
```

### 3. Appliquer les migrations

Ouvrir le Package Manager Console dans Visual Studio et exécuter :

```bash
Update-Database
```

Ou en ligne de commande :

```bash
cd VinoApi
dotnet ef database update
```

### 4. Lancer l'application

**Option 1 : Via Visual Studio**

1. Clic droit sur la solution > Propriétés
2. Projets de démarrage multiples
3. Définir VinoApi et VinoWpfApp sur "Démarrer"
4. Appuyer sur F5

**Option 2 : Ligne de commande**

Terminal 1 (API) :
```bash
cd VinoApi
dotnet run
```

Terminal 2 (WPF) :
```bash
cd VinoWpfApp
dotnet run
```

L'API démarre sur `https://localhost:7139`

## Données de test

Un seeder est exécuté au démarrage de l'API et crée :
- Un utilisateur admin (email: admin@vino.fr / mot de passe: Admin123!)
- Des familles d'articles
- Des articles de test
- Des fournisseurs

## Connexion

Au lancement de l'application WPF :
- Email : `admin@vino.fr`
- Mot de passe : `Admin123!`

## Fonctionnalités

### Gestion des articles
- CRUD complet des articles
- Gestion des stocks
- Association aux familles et fournisseurs
- Prix d'achat et de vente

### Gestion des commandes fournisseurs
- Création de commandes
- Modification du statut
- Mise à jour automatique du stock quand une commande est livrée
- Réapprovisionnement automatique selon seuil minimum

### Gestion des commandes clients
- Création de commandes
- Suivi des statuts
- Pas de blocage si stock insuffisant

### Inventaires
- Création d'inventaires
- Comparaison stock théorique / stock physique
- Régularisation en masse

### Autres modules
- Gestion des fournisseurs
- Gestion des clients
- Gestion des familles d'articles

## Architecture

Le projet suit une architecture en couches avec séparation claire des responsabilités :

**VinoModel** : Entités EF Core et contexte de données
**VinoTransverse** : DTOs et classes partagées
**VinoApi** : Contrôleurs REST et logique métier
**VinoWpfApp** : Interface utilisateur MVVM

L'application WPF utilise le pattern MVVM strict avec un minimum de code-behind.

## Notes techniques

- Les mots de passe sont hashés avec BCrypt
- L'authentification utilise des JWT tokens
- Les dates sont stockées en UTC dans PostgreSQL
- Le réapprovisionnement automatique peut être désactivé via un flag sur l'article

## Livrables

**Premier jalon (2 janvier 2026)** : Back-office (API + application lourde)
**Deuxième jalon (3 février 2026)** : Front-office (site web de commande)

## Auteurs

Mathis & Hugo - Promotion DI24 CESI
