# BiblioSharp — Application de gestion de bibliothèque

Application de bureau Windows Forms (.NET 6) connectée à MySQL pour gérer un fond documentaire : livres, recherche multicritère, emprunts.

---

## Prérequis

| Outil | Version minimale |
|---|---|
| Visual Studio | 2022 |
| .NET SDK | 6.0 |
| MySQL Server | 8.0 |

---

## Installation et configuration

### 1. Cloner le dépôt

```bash
git clone <url-du-dépôt>
cd BiblioSharp
```

### 2. Initialiser la base de données

Connectez-vous à MySQL et exécutez le script fourni :

```bash
mysql -u root -p < database.sql
```

Cela crée la base `bibliotheque`, les tables `livres` et `emprunts`, et insère quelques données de test.

### 3. Configurer la chaîne de connexion

Ouvrez `BibliothequeApp/App.config` et renseignez vos identifiants MySQL :

```xml
<connectionStrings>
  <add name="BibliothequeDB"
       connectionString="Server=localhost;Port=3306;Database=bibliotheque;Uid=root;Pwd=VotreMotDePasse;"
       providerName="MySql.Data.MySqlClient" />
</connectionStrings>
```

### 4. Restaurer les paquets NuGet et compiler

```bash
cd BibliothequeApp
dotnet restore
dotnet build
```

Ou ouvrez `BibliothequeApp.csproj` dans Visual Studio et appuyez sur **F5**.

---

## Structure du projet

```
BiblioSharp/
├── database.sql                    ← Script SQL d'initialisation
├── BibliothequeApp/
│   ├── BibliothequeApp.csproj
│   ├── App.config                  ← Chaîne de connexion (à adapter)
│   ├── Program.cs                  ← Point d'entrée
│   ├── Forms/
│   │   ├── FormMain.cs             ← Fenêtre principale
│   │   ├── FormMain.Designer.cs
│   │   ├── FormAjouterLivre.cs     ← Ajout / modification d'un livre
│   │   ├── FormAjouterLivre.Designer.cs
│   │   ├── FormEmprunt.cs          ← Gestion des emprunts
│   │   └── FormEmprunt.Designer.cs
│   ├── Models/
│   │   ├── Livre.cs
│   │   └── Emprunt.cs
│   ├── Services/
│   │   ├── DatabaseService.cs      ← Connexion MySQL
│   │   ├── LivreService.cs         ← CRUD livres
│   │   └── EmpruntService.cs       ← CRUD emprunts
│   └── Helpers/
│       └── ValidationHelper.cs     ← Validation des formulaires
```

---

## Fonctionnalités

### Gestion des livres
- Affichage de la liste complète dans une grille triable
- Recherche multicritère : titre, auteur, genre, ISBN
- Filtrage « disponibles uniquement »
- Tri par titre / auteur / année / genre
- Ajout, modification (double-clic ou bouton), suppression avec confirmation
- Affichage de la couverture du livre sélectionné

### Formulaire livre
- Validation complète avant enregistrement
  - Champs obligatoires : titre, auteur, ISBN
  - Format ISBN : 10 ou 13 chiffres
  - Unicité de l'ISBN en base
  - Année : entier entre 1000 et 2025
- Chargement d'une image de couverture (JPG, PNG, BMP)

### Gestion des emprunts
- Si le livre est **disponible** : saisie du nom de l'emprunteur et de la date de retour prévue
- Si le livre est **emprunté** : affichage de l'emprunteur, alerte si en retard, bouton de retour
- Toutes les opérations sont transactionnelles (cohérence livre ↔ emprunt garantie)

---

## Sécurité

- Toutes les requêtes SQL utilisent des **paramètres nommés** (aucune concaténation de chaîne).
- Les noms de colonnes pour le tri sont contrôlés par une **whitelist**.
- Les credentials de base de données ne sont **jamais hardcodés** dans le code source.

---

## Dépannage

| Symptôme | Cause probable | Solution |
|---|---|---|
| "La chaîne de connexion est introuvable" | `App.config` absent ou mal nommé | Vérifier que le fichier est bien copié dans le répertoire de sortie |
| "Access denied for user" | Mauvais identifiant MySQL | Corriger `Uid`/`Pwd` dans `App.config` |
| "Unknown database 'bibliotheque'" | Script SQL non exécuté | Relancer `database.sql` |
| L'application ne démarre pas | Windows Forms nécessite Windows | Compiler et exécuter sur Windows |
