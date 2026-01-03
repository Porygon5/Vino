# VINO - Système de Gestion de Cave à Vin

Projet collaboratif BLOC 4 - CESI DI24

## Description

Application de gestion de stock et d'inventaire pour NEGOSUD, un négociant en vin. Le système permet de gérer les articles, les fournisseurs, les clients, les commandes et les inventaires.

## Stack technique

**Backend**
- ASP.NET Core 9.0 Web API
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

Configurer la chaîne de connexion dans `VinoApi/appsettings.json` :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=vino_db;Username=postgres;Password=votre_mot_de_passe"
  }
}
```

### 3. Modifier la chaîne de connexion du service WPF

Copier le port de l'URL dans `VinoApi/Properties/launchSettings.json` 

```json
{
  "applicationUrl": "https://localhost:60674;http://localhost:60675"
}
```
Remplacer le port dans `VinoWpfApp/Services/HttpClientBase.cs` 

```csharp
  private const string baseAddress = "https://localhost:60675/api/";
```

### 4. Lancer l'application

**Via Visual Studio**

1. Clic droit sur la solution > Propriétés
2. Projets de démarrage multiples
3. Définir VinoApi et VinoWpfApp sur "Démarrer"
4. Appuyer sur F5

## Données de test

Un seeder est exécuté au démarrage de l'API et crée :
- Un utilisateur admin (email: admin@admin.fr / mot de passe: Admin123)
- Des familles d'articles
- Des articles de test
- Des fournisseurs

## Connexion

Au lancement de l'application WPF :
- Email : `admin@admin.fr`
- Mot de passe : `Admin123`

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

## Diagrammes d'utilisation

Voici une représentation visuelle des principales fonctionnalités de l'application Back-Office (WPF) destinée à l'administrateur.

```mermaid
useCaseDiagram
    actor "Administrateur" as Admin

    package "Authentification" {
        usecase "Se connecter" as UC_Login
    }

    package "Gestion Catalogue" {
        usecase "Gérer les articles" as UC_Articles
        usecase "Gérer les familles" as UC_Familles
    }

    package "Gestion des Tiers" {
        usecase "Gérer les clients" as UC_Clients
        usecase "Gérer les fournisseurs" as UC_Fournisseurs
    }

    package "Gestion Commerciale" {
        usecase "Gérer commandes clients" as UC_CmdClients
        usecase "Gérer commandes fournisseurs" as UC_CmdFournisseurs
        usecase "Gérer réapprovisionnement" as UC_Reappro
    }

    package "Gestion des Stocks" {
        usecase "Réaliser un inventaire" as UC_Inventaire
        usecase "Régulariser les stocks" as UC_Regularisation
    }

    Admin --> UC_Login
    Admin --> UC_Articles
    Admin --> UC_Familles
    Admin --> UC_Clients
    Admin --> UC_Fournisseurs
    Admin --> UC_CmdClients
    Admin --> UC_CmdFournisseurs
    Admin --> UC_Inventaire

    UC_CmdFournisseurs ..> UC_Reappro : <<include>>
    UC_Inventaire ..> UC_Regularisation : <<include>>
    
    note right of Admin
        L'administrateur a accès à 
        l'ensemble des fonctionnalités
        du Back-Office.
    end note
```

### Détail des cas d'utilisation

1.  **Authentification** : Sécurisation de l'accès à l'application (réservé aux admins).
2.  **Gestion Catalogue** : CRUD complet sur les articles et leurs familles.
3.  **Gestion des Tiers** : Administration des bases clients et fournisseurs.
4.  **Gestion Commerciale** :
    *   *Clients* : Saisie et suivi des commandes de vente.
    *   *Fournisseurs* : Saisie des commandes d'achat et déclenchement du réapprovisionnement (manuel ou automatique).
5.  **Gestion des Stocks** : Suivi des quantités physiques vs théoriques via des inventaires et régularisation des écarts.
