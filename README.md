# BiblioSharp | Application de gestion de bibliothèque

Application de bureau Windows Forms (.NET 10) connectée à MySQL.  
Interface moderne avec couvertures et résumés récupérés automatiquement depuis Open Library.

---

## Prérequis

| Outil | Version |
|---|---|
| Visual Studio | 2022 |
| .NET SDK | 6.0 ou supérieur |
| XAMPP (ou MySQL Server) | MySQL 8.0 |

---

## Lancer le projet | étape par étape

### 1. Cloner le dépôt

```bash
git clone https://github.com/Jonathan-p-z/BiblioSharp.git
cd BiblioSharp
```

Ou télécharge le ZIP depuis GitHub et extrais-le.

---

### 2. Démarrer MySQL avec XAMPP

1. Ouvre **XAMPP Control Panel**
2. Clique **Start** à côté de **MySQL**
3. Clique **Start** à côté de **Apache** (pour phpMyAdmin)
4. Ouvre ton navigateur → `http://localhost/phpmyadmin`

---

### 3. Créer la base de données

Dans phpMyAdmin :

1. Clique sur l'onglet **SQL** (page d'accueil, pas dans une base)
2. Colle le contenu du fichier `database.sql`
3. Clique **Exécuter**

La base `bibliotheque` avec les tables `livres` et `emprunts` est créée.

---

### 4. Configurer la connexion

Copie `App.config.example` et renomme-le en `App.config`.  
Ouvre-le et renseigne ton mot de passe MySQL (vide par défaut avec XAMPP) :

```xml
<add name="BibliothequeDB"
     connectionString="Server=localhost;Port=3306;Database=bibliotheque;Uid=root;Pwd=;"
     providerName="MySql.Data.MySqlClient" />
```

> `App.config` est dans le `.gitignore` — il ne sera jamais commité.

---

### 5. Ouvrir et lancer dans Visual Studio

1. Double-clique sur `BiblioSharp.sln`
2. Visual Studio s'ouvre et restaure les paquets NuGet automatiquement (1-2 min la première fois)
3. Appuie sur **F5** (ou le bouton ▶ vert)

---

## Ajouter des livres facilement

### Méthode recommandée | Import par ISBN

1. Lance l'application
2. Clique sur **⬇ Importer ISBN** en bas
3. Colle une liste d'ISBN (un par ligne) dans la fenêtre qui s'ouvre
4. Clique **Importer** — l'app va chercher chaque livre sur Open Library et l'insère en base tout seul

Exemple d'ISBN à coller :
```
9782070408504
9782070368228
9782266320481
9782070541270
9780132350884
```

### Trouver des ISBN

- **Open Library** : `https://openlibrary.org` → cherche un livre → l'ISBN est dans l'URL ou sur la fiche
- **Amazon** : cherche un livre → l'ISBN-13 est dans les détails du produit

---

## Utilisation

| Action | Comment |
|---|---|
| Voir tous les livres | La grille se charge au démarrage |
| Filtrer par genre | Clique sur un bouton de genre en haut |
| Rechercher | Tape dans la barre de recherche → Entrée |
| Voir le résumé | Double-clique sur une couverture |
| Ajouter un livre | Bouton **+ Ajouter** |
| Modifier | Sélectionne une carte (1 clic) → **Modifier** |
| Supprimer | Sélectionne une carte → **Supprimer** |
| Gérer un emprunt | Sélectionne une carte → **Emprunt** |
| Import en masse | Bouton **⬇ Importer ISBN** |

---

## Structure du projet

```
BiblioSharp/
├── database.sql              ← Script SQL à exécuter dans phpMyAdmin
├── App.config.example        ← Modèle de config (copier → App.config)
├── BiblioSharp.sln           ← Ouvrir avec Visual Studio
├── BibliothequeApp.csproj
├── Program.cs
├── Forms/
│   ├── FormMain              ← Fenêtre principale
│   ├── FormAjouterLivre      ← Ajout / modification
│   ├── FormEmprunt           ← Gestion des emprunts
│   ├── FormDetailLivre       ← Détail + résumé Open Library
│   ├── FormImportMasse       ← Import par liste d'ISBN
│   └── BookCard              ← Carte visuelle d'un livre
├── Models/
│   ├── Livre.cs
│   └── Emprunt.cs
├── Services/
│   ├── DatabaseService.cs    ← Connexion MySQL
│   ├── LivreService.cs       ← CRUD livres
│   ├── EmpruntService.cs     ← CRUD emprunts
│   └── OpenLibraryService.cs ← API Open Library (couvertures, résumés, infos)
└── Helpers/
    └── ValidationHelper.cs
```

---

## Dépannage

| Problème | Solution |
|---|---|
| "Impossible de se connecter à la base" | Vérifier que MySQL est démarré dans XAMPP |
| "La chaîne de connexion est introuvable" | Vérifier que `App.config` existe (pas seulement `.example`) |
| Pas de couvertures | Vérifier la connexion internet — elles sont chargées depuis Open Library |
| "Unknown database 'bibliotheque'" | Relancer `database.sql` dans phpMyAdmin |
| Le `.sln` n'ouvre pas Visual Studio | Clic droit → Ouvrir avec → Visual Studio 2022 |
