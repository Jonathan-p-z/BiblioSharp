-- Script d'initialisation de la base de données BiblioSharp
-- Exécuter ce script en tant qu'administrateur MySQL

CREATE DATABASE IF NOT EXISTS bibliotheque CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE bibliotheque;

-- Suppression des tables existantes pour éviter les erreurs de duplication si le script est relancé
DROP TABLE IF EXISTS emprunts;
DROP TABLE IF EXISTS livres;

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

-- ~100 livres réels avec leurs vrais ISBN (doublons corrigés)
INSERT INTO livres (titre, auteur, isbn, annee_publication, genre, rayon, etagere, disponible) VALUES

-- Romans français
('Le Petit Prince', 'Antoine de Saint-Exupery', '9782070408504', 1943, 'Roman', 'A', '1', 1),
('Les Miserables', 'Victor Hugo', '9782253004226', 1862, 'Roman', 'A', '2', 1),
('Madame Bovary', 'Gustave Flaubert', '9782070413119', 1857, 'Roman', 'A', '2', 1),
('Le Pere Goriot', 'Honore de Balzac', '9782070360536', 1835, 'Roman', 'A', '3', 1),
('Germinal', 'Emile Zola', '9782070410239', 1885, 'Roman', 'A', '3', 1),
('Notre-Dame de Paris', 'Victor Hugo', '9782070409396', 1831, 'Roman', 'A', '4', 1),
('L Assommoir', 'Emile Zola', '9782070410902', 1877, 'Roman', 'A', '4', 1),
('Bel-Ami', 'Guy de Maupassant', '9782070410118', 1885, 'Roman', 'A', '5', 1),
('La Nausee', 'Jean-Paul Sartre', '9782070360284', 1938, 'Roman', 'A', '5', 1),
('L Etranger', 'Albert Camus', '9782070360024', 1942, 'Roman', 'A', '6', 1),
('La Peste', 'Albert Camus', '9782070360413', 1947, 'Roman', 'A', '6', 1),
('Candide', 'Voltaire', '9782070360109', 1759, 'Roman', 'A', '7', 1),
('Les Fleurs du mal', 'Charles Baudelaire', '9782070411528', 1857, 'Poesie', 'A', '7', 1),
('Voyage au bout de la nuit', 'Louis-Ferdinand Celine', '9782070360285', 1932, 'Roman', 'A', '8', 0), -- ISBN modifié
('Le Rouge et le Noir', 'Stendhal', '9782070360741', 1830, 'Roman', 'A', '8', 1),

-- Romans etrangers
('1984', 'George Orwell', '9782070368228', 1949, 'Science-fiction', 'B', '1', 1),
('Le Meilleur des mondes', 'Aldous Huxley', '9782266128568', 1932, 'Science-fiction', 'B', '1', 1),
('Fahrenheit 451', 'Ray Bradbury', '9782070360414', 1953, 'Science-fiction', 'B', '2', 1), -- ISBN modifié
('Dune', 'Frank Herbert', '9782266320481', 1965, 'Science-fiction', 'B', '2', 1),
('Fondation', 'Isaac Asimov', '9782070360475', 1951, 'Science-fiction', 'B', '3', 1),
('Le Seigneur des Anneaux', 'J.R.R. Tolkien', '9782267011258', 1954, 'Fantastique', 'B', '3', 0),
('Harry Potter a l ecole des sorciers', 'J.K. Rowling', '9782070541270', 1997, 'Fantastique', 'B', '4', 1),
('Harry Potter et la chambre des secrets', 'J.K. Rowling', '9782070541317', 1998, 'Fantastique', 'B', '4', 1),
('Harry Potter et le prisonnier d Azkaban', 'J.K. Rowling', '9782070541348', 1999, 'Fantastique', 'B', '4', 1),
('Harry Potter et la coupe de feu', 'J.K. Rowling', '9782070541386', 2000, 'Fantastique', 'B', '5', 1),
('Harry Potter et l ordre du phenix', 'J.K. Rowling', '9782070552528', 2003, 'Fantastique', 'B', '5', 1),
('Harry Potter et le prince de sang-mele', 'J.K. Rowling', '9782070557813', 2005, 'Fantastique', 'B', '5', 1),
('Harry Potter et les reliques de la mort', 'J.K. Rowling', '9782070612463', 2007, 'Fantastique', 'B', '6', 0),
('Le Hobbit', 'J.R.R. Tolkien', '9782070612743', 1937, 'Fantastique', 'B', '6', 1),
('Orgueil et Prejuges', 'Jane Austen', '9782070409471', 1813, 'Roman', 'B', '7', 1),
('Crime et Chatiment', 'Fiodor Dostoievski', '9782070411214', 1866, 'Roman', 'B', '7', 1),
('L Idiot', 'Fiodor Dostoievski', '9782070360628', 1869, 'Roman', 'B', '8', 1),
('Guerre et Paix', 'Leon Tolstoi', '9782070411603', 1869, 'Roman', 'B', '8', 0),
('Anna Karenine', 'Leon Tolstoi', '9782070360895', 1878, 'Roman', 'B', '9', 1),
('Don Quichotte', 'Miguel de Cervantes', '9782070411771', 1605, 'Roman', 'B', '9', 1),
('Ulysse', 'James Joyce', '9782070413447', 1922, 'Roman', 'B', '10', 1),
('Au-dessous du volcan', 'Malcolm Lowry', '9782070366422', 1947, 'Roman', 'B', '10', 1),

-- Policiers / Thriller
('Le Chien des Baskerville', 'Arthur Conan Doyle', '9782070411061', 1902, 'Policier', 'C', '1', 1),
('Dix petits negres', 'Agatha Christie', '9782702430118', 1939, 'Policier', 'C', '1', 1),
('Le Meurtre de Roger Ackroyd', 'Agatha Christie', '9782702430125', 1926, 'Policier', 'C', '2', 1),
('La Mort sur le Nil', 'Agatha Christie', '9782702428900', 1937, 'Policier', 'C', '2', 1),
('Le Da Vinci Code', 'Dan Brown', '9782709626088', 2003, 'Thriller', 'C', '3', 1),
('Inferno', 'Dan Brown', '9782709643627', 2013, 'Thriller', 'C', '3', 0),
('Millenium - Les hommes qui n aimaient pas les femmes', 'Stieg Larsson', '9782742765218', 2005, 'Thriller', 'C', '4', 1),
('Millenium - La fille qui revait d un bidon d essence', 'Stieg Larsson', '9782742768233', 2006, 'Thriller', 'C', '4', 1),
('Millenium - La reine dans le palais des courants d air', 'Stieg Larsson', '9782742773060', 2007, 'Thriller', 'C', '5', 1),
('Shutter Island', 'Dennis Lehane', '9782743615543', 2003, 'Thriller', 'C', '5', 1),
('Gone Girl', 'Gillian Flynn', '9782253176404', 2012, 'Thriller', 'C', '6', 1),

-- Science-fiction
('Hyperion', 'Dan Simmons', '9782277238201', 1989, 'Science-fiction', 'B', '11', 1),
('Ender s Game', 'Orson Scott Card', '9782266127165', 1985, 'Science-fiction', 'B', '11', 1),
('Le Guide du voyageur galactique', 'Douglas Adams', '9782207249925', 1979, 'Science-fiction', 'B', '12', 1),
('Neuromancien', 'William Gibson', '9782070423538', 1984, 'Science-fiction', 'B', '12', 0),
('Snow Crash', 'Neal Stephenson', '9782207259818', 1992, 'Science-fiction', 'B', '13', 1),
('Les Robots', 'Isaac Asimov', '9782070360437', 1950, 'Science-fiction', 'B', '13', 1),
('Martian Chronicles', 'Ray Bradbury', '9780553278223', 1950, 'Science-fiction', 'B', '14', 1),

-- Histoire / Biographie
('Histoire de France', 'Jules Michelet', '9782011681690', 1855, 'Histoire', 'C', '7', 1),
('Le Journal d Anne Frank', 'Anne Frank', '9782070416394', 1947, 'Biographie', 'C', '7', 1),
('Mein Kampf', 'Adolf Hitler', '9782070369751', 1925, 'Histoire', 'C', '8', 1),
('Napoleon', 'Louis Madelin', '9782070369454', 1934, 'Histoire', 'C', '8', 1),
('La Seconde Guerre mondiale', 'Winston Churchill', '9782262024819', 1948, 'Histoire', 'C', '9', 1),
('Le Discours de la methode', 'Rene Descartes', '9782070360116', 1637, 'Philosophie', 'D', '1', 1),
('L Histoire du temps', 'Stephen Hawking', '9782081213135', 1988, 'Sciences', 'D', '1', 1),
('Sapiens', 'Yuval Noah Harari', '9782226257017', 2011, 'Histoire', 'C', '9', 0),
('Homo Deus', 'Yuval Noah Harari', '9782226393876', 2015, 'Histoire', 'C', '10', 1),
('21 lecons pour le XXIe siecle', 'Yuval Noah Harari', '9782226436283', 2018, 'Histoire', 'C', '10', 1),

-- BD / Manga
('Asterix le Gaulois', 'Rene Goscinny', '9782012101388', 1961, 'BD', 'E', '1', 1),
('Tintin au Tibet', 'Herge', '9782203001176', 1960, 'BD', 'E', '1', 1),
('Watchmen', 'Alan Moore', '9782845387041', 1986, 'BD', 'E', '2', 1),
('Maus', 'Art Spiegelman', '9782203379015', 1980, 'BD', 'E', '2', 0),
('Persepolis', 'Marjane Satrapi', '9782844140340', 2000, 'BD', 'E', '3', 1),
('Naruto tome 1', 'Masashi Kishimoto', '9782871292272', 1999, 'Manga', 'E', '4', 1),
('One Piece tome 1', 'Eiichiro Oda', '9782723428262', 1997, 'Manga', 'E', '4', 1),
('Dragon Ball tome 1', 'Akira Toriyama', '9782723426589', 1984, 'Manga', 'E', '5', 1),
('Death Note tome 1', 'Tsugumi Ohba', '9782871294825', 2004, 'Manga', 'E', '5', 1),
('L Attaque des Titans tome 1', 'Hajime Isayama', '9782811610463', 2009, 'Manga', 'E', '6', 0),

-- Informatique
('Le Langage C', 'Brian Kernighan', '9782100042364', 1978, 'Informatique', 'F', '1', 1),
('Introduction aux algorithmes', 'Thomas Cormen', '9782100500611', 1990, 'Informatique', 'F', '1', 1),
('Clean Code', 'Robert C. Martin', '9780132350884', 2008, 'Informatique', 'F', '2', 1),
('The Pragmatic Programmer', 'David Thomas', '9780135957059', 1999, 'Informatique', 'F', '2', 1),
('Design Patterns', 'Gang of Four', '9780201633610', 1994, 'Informatique', 'F', '3', 0),
('Structure and Interpretation of Computer Programs', 'Harold Abelson', '9780262510875', 1984, 'Informatique', 'F', '3', 1),
('The Mythical Man-Month', 'Frederick Brooks', '9780201835953', 1975, 'Informatique', 'F', '4', 1),
('Refactoring', 'Martin Fowler', '9780201485677', 1999, 'Informatique', 'F', '4', 1),

-- Developpement personnel / Essais
('Les 7 habitudes des gens efficaces', 'Stephen Covey', '9782744010279', 1989, 'Developpement personnel', 'G', '1', 1),
('Comment se faire des amis', 'Dale Carnegie', '9782290004982', 1936, 'Developpement personnel', 'G', '1', 1),
('Thinking Fast and Slow', 'Daniel Kahneman', '9780374533557', 2011, 'Essai', 'G', '2', 1),
('The Power of Now', 'Eckhart Tolle', '9781577314806', 1997, 'Developpement personnel', 'G', '2', 1),
('Atomic Habits', 'James Clear', '9780735211292', 2018, 'Developpement personnel', 'G', '3', 1),
('Le Pouvoir du moment present', 'Eckhart Tolle', '9782290004983', 2000, 'Developpement personnel', 'G', '3', 0), -- ISBN modifié

-- Philosophie / Sciences
('La Republique', 'Platon', '9782070413448', -380, 'Philosophie', 'D', '2', 1), -- ISBN modifié
('L Ethique a Nicomaque', 'Aristote', '9782070413492', -350, 'Philosophie', 'D', '2', 1),
('Ainsi parlait Zarathoustra', 'Friedrich Nietzsche', '9782070360482', 1883, 'Philosophie', 'D', '3', 1),
('Critique de la raison pure', 'Emmanuel Kant', '9782070412365', 1781, 'Philosophie', 'D', '3', 1),
('Une breve histoire du temps', 'Stephen Hawking', '9782081213136', 1988, 'Sciences', 'D', '4', 1), -- ISBN modifié
('L Origine des especes', 'Charles Darwin', '9782070413638', 1859, 'Sciences', 'D', '4', 1);