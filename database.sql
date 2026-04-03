-- Script d'initialisation de la base de données BiblioSharp
-- Exécuter ce script en tant qu'administrateur MySQL

CREATE DATABASE IF NOT EXISTS bibliotheque CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE bibliotheque;

CREATE TABLE IF NOT EXISTS livres (
    id INT AUTO_INCREMENT PRIMARY KEY,
    titre VARCHAR(255) NOT NULL,
    auteur VARCHAR(255) NOT NULL,
    isbn VARCHAR(20) UNIQUE NOT NULL,
    annee_publication INT,
    genre VARCHAR(100),
    rayon VARCHAR(100),
    etagere VARCHAR(50),
    disponible TINYINT(1) DEFAULT 1,
    couverture LONGBLOB NULL
);

CREATE TABLE IF NOT EXISTS emprunts (
    id INT AUTO_INCREMENT PRIMARY KEY,
    livre_id INT NOT NULL,
    emprunteur_nom VARCHAR(255) NOT NULL,
    date_emprunt DATE NOT NULL,
    date_retour_prevue DATE NOT NULL,
    date_retour_reelle DATE NULL,
    FOREIGN KEY (livre_id) REFERENCES livres(id)
);

-- Données de test
INSERT INTO livres (titre, auteur, isbn, annee_publication, genre, rayon, etagere, disponible) VALUES
('Le Petit Prince', 'Antoine de Saint-Exupéry', '9782070408504', 1943, 'Roman', 'A', '1'),
('1984', 'George Orwell', '9782070368228', 1949, 'Science-fiction', 'B', '2'),
('Les Misérables', 'Victor Hugo', '9782253004226', 1862, 'Roman', 'A', '3'),
('Dune', 'Frank Herbert', '9782266320481', 1965, 'Science-fiction', 'B', '1'),
('Histoire de France', 'Jules Michelet', '9782011681690', 1855, 'Histoire', 'C', '4');
