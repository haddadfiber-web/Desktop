# DepotPro — Gestion de dépôt (Windows Forms)

Application de bureau Windows en **C# / Windows Forms (.NET 8)**, avec interface inspirée de Microsoft Dynamics NAV / Navision.

## Fonctionnalités
- Fenêtre principale avec barre latérale de navigation.
- Tableau de bord et accès aux modules.
- Module Clients : création, modification, suppression et recherche.
- Entity Framework Core 8 avec SQLite.
- Vérification de l'unicité du code client.

## Champs client
Code, nom, prénom, société, téléphone, e-mail, adresse et ville.

## Base de données
La base SQLite est créée automatiquement au premier lancement dans :

`%LOCALAPPDATA%\DepotPro\depotpro.db`

Le contexte EF Core est dans `Data/DepotDbContext.cs`, et l'entité dans `Models/Client.cs`.

## Prérequis
- Windows 10 ou Windows 11
- .NET 8 SDK

## Lancer
```powershell
dotnet restore
dotnet run
```
Ou ouvrez `Desktop.csproj` dans Visual Studio 2022.

## Structure
- `Program.cs` : démarrage WinForms.
- `Forms/MainForm.cs` : fenêtre principale et navigation latérale.
- `Forms/ClientsForm.cs` : gestion des clients.
- `Models/Client.cs` : entité Client.
- `Data/DepotDbContext.cs` : contexte EF Core SQLite.
