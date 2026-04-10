--
-- Base de données : `lopezerine_boutique`
--
create database lopezerine_boutique;

-- --------------------------------------------------------

--
-- Structure de la table `categorie`
--

CREATE TABLE `categorie` (
  `id` int NOT NULL,
  `libelle` varchar(20) DEFAULT NULL,
  PRIMARY KEY (`id`));

--
-- Déchargement des données de la table `categorie`
--

INSERT INTO `categorie` (`id`, `libelle`) VALUES
(1, 'Telephone'),
(2, 'Tablette'),
(3, 'OrdiPortable');

-- --------------------------------------------------------

--
-- Structure de la table `client`
--

CREATE TABLE `client` (
  `id` int NOT NULL,
  `nom` varchar(30),
  `prenom` varchar(25),
  `rue` varchar(255),
  `codePostal` int ,
  `ville` varchar(255),
  `tel` varchar(10),
  `email` varchar(30),
  PRIMARY KEY (`id`)
) ;

--
-- Déchargement des données de la table `client`
--

INSERT INTO `client` (`id`, `nom`, `prenom`, `rue`, `codePostal`, `ville`, `tel`, `email`) VALUES
(1, 'Lopez ', 'Enola', '14 rue du moineau', 34510, 'Béziers', '612545618', 'lopezenola34@gmail.com'),
(2, 'Lopez', 'Erine', '14 place du moulin', 34510, 'Béziers', '725412100', 'lopezerine34@gmail.com'),
(3, 'Besson', 'Anais', '21 rue des troncs', 34510, 'Béziers', '674001563', 'bessonanais34@gmail.com'),
(4, 'Caron', 'Audrey', '15 place du buisson', 34510, 'Béziers', '774020905', 'caronaudrey34@gmail.com'),
(5, 'Lari', 'Clémence', '30 rue des cocotiers', 34510, 'Béziers', '634252627', 'lariclemence34@gmail.com'),
(6, 'Tramoy', 'Nicolas', '17 rue de la liberté', 34510, 'Béziers', '658796627', 'tramoynicolas34@gmail.com')
;

-- --------------------------------------------------------

--
-- Structure de la table `commande`
--

CREATE TABLE `commande` (
  `id` int NOT NULL,
  `date` varchar(50),
  `idClient` int ,
  PRIMARY KEY (`id`),
  KEY `idClient` (`idClient`));

--
-- Déchargement des données de la table `commande`
--

INSERT INTO `commande` (`id`, `date`, `idClient`) VALUES
(1, '25/01/2024', 2),
(2, '24/01/2024', 5),
(3, '23/01/2024', 1),
(4, '22/01/2024', 3),
(5, '21/01/2024', 5),
(6, '20/01/2024', 4);

-- --------------------------------------------------------

--
-- Structure de la table `fournisseur`
--

CREATE TABLE `fournisseur` (
  `id` int NOT NULL ,
  `nom` varchar(30),
  `rue` varchar(255),
  `codePostal` int,
  `ville` varchar(255),
  `tel` varchar(10),
  `email` varchar(30),
  PRIMARY KEY (`id`));

--
-- Déchargement des données de la table `fournisseur`
--

INSERT INTO `fournisseur` (`id`, `nom`, `rue`, `codePostal`, `ville`, `tel`, `email`) VALUES
(1, 'Amazon', '14 rue des champs', 34510, 'Béziers', '612345678', 'amazon34@gmail.com'),
(2, 'Boulanger', '24 place des moulins', 34510, 'Béziers', '765432100', 'boulanger34@gmail.com'),
(3, 'Darty', '20 rue du palmier', 34510, 'Béziers', '674002563', 'darty34@gmail.com'),
(4, 'Back_Market', '1 place voltaire', 34510, 'Béziers', '774080905', 'backMarket34@gmail.com');

-- --------------------------------------------------------

--
-- Structure de la table `lignedecommande`
--

CREATE TABLE `lignedecommande` (
  `idCommande` int ,
  `idProduit` int ,
  `quantite` int ,
  PRIMARY KEY (`idCommande`,`idProduit`),
  KEY `idProduit` (`idProduit`),
  KEY `idCommande` (`idCommande`));

--
-- Déchargement des données de la table `lignedecommande`
--

INSERT INTO `lignedecommande` (`idCommande`, `idProduit`, `quantite`) VALUES
(1, 2, 2),
(2, 1, 1),
(3, 3, 4),
(4, 3, 2),
(5, 5, 2),
(6, 4, 1);

-- --------------------------------------------------------

--
-- Structure de la table `produit`
--


CREATE TABLE `produit` (
  `id` int NOT NULL,
  `nom` varchar(50),
  `description` varchar(100),
  `prix` decimal(6,2),
  `image` varchar(100),
  `idCategorie` int,
  `idFournisseur` int,
  PRIMARY KEY (`id`),
  KEY `idCategorie` (`idCategorie`),
  KEY `idFournisseur` (`idFournisseur`));

--
-- Déchargement des données de la table `produit`
--

INSERT INTO `produit` (`id`, `nom`, `description`, `prix`, `image`, `idCategorie`, `idFournisseur`) VALUES
(1,'Xiaomi Redmi Note 10', 'Smartphone abordable avec écran AMOLED et caméra polyvalente.', 199.99, 'redminote10.jpg', 1, 2),
(2, 'Samsung Galaxy Tab A7', 'Tablette compacte avec écran WUXGA+ et haut-parleurs Dolby Atmos.', 249.99, 'galaxytaba7.jpg', 2, 2),
(3, 'Acer Aspire 5', 'Ordinateur portable abordable avec processeur AMD Ryzen et écran Full HD.', 599.99, 'aspire5.jpg', 3, 3),
(4, 'Samsung Galaxy S21', 'Smartphone phare avec un écran Dynamic AMOLED et un appareil photo pro.', 999.99, 'galaxys21.jpg', 1, 2),
(5, 'iPad Air', 'Tablette puissante avec écran Liquid Retina et compatibilité avec Apple Pencil.', 599.99, 'ipadair.jpg', 2, 1),
(6, 'Dell XPS 13', 'Ordinateur portable haut de gamme avec écran InfinityEdge et processeur Intel Core.', 1299.99, 'xps13.jpg', 3, 3),
(7, 'OnePlus Nord 2', 'Smartphone milieu de gamme avec écran AMOLED et caméra polyvalente.', 399.99, 'oneplusnord2.jpg', 1, 4),
(8, 'Amazon Fire HD 10', 'Tablette abordable avec écran Full HD et accès à l écosystème Amazon.', 149.99, 'firehd10.jpg', 2, 1),
(9,'Asus VivoBook 15', 'Ordinateur portable abordable avec processeur AMD Ryzen et écran Full HD.', 599.99, 'vivobook15.jpg', 3, 3),
(10, 'Samsung Galaxy A12', 'Smartphone abordable avec grand écran et batterie longue durée.', 179.99, 'galaxya12.jpg', 1, 2)
;

--
-- Contraintes pour les tables déchargées
--

--
-- Contraintes pour la table `commande`
--
ALTER TABLE `commande`
  ADD CONSTRAINT `commande_ibfk_1` FOREIGN KEY (`idClient`) REFERENCES `client` (`id`);

--
-- Contraintes pour la table `lignedecommande`
--
ALTER TABLE `lignedecommande`
  ADD CONSTRAINT `lignedecommande_ibfk_1` FOREIGN KEY (`idCommande`) REFERENCES `commande` (`id`),
  ADD CONSTRAINT `lignedecommande_ibfk_2` FOREIGN KEY (`idProduit`) REFERENCES `produit` (`id`);

--
-- Contraintes pour la table `produit`
--
ALTER TABLE `produit`
  ADD CONSTRAINT `produit_ibfk_1` FOREIGN KEY (`idCategorie`) REFERENCES `categorie` (`id`),
  ADD CONSTRAINT `produit_ibfk_2` FOREIGN KEY (`idFournisseur`) REFERENCES `fournisseur` (`id`);
