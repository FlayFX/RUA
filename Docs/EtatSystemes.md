# RUA · Ce que tu peux essayer et ce qui reste à construire

**21 décembre 2026 · Windows · 40 systèmes du plan de Tiago**

[Télécharger Atelier pour Windows](https://github.com/FlayFX/RUA/releases/tag/atelier-2026.12.21-serres) · [Guide du binôme](Equipe.md)

Sur le PC des essais, [ouvrir Atelier](../Builds/Atelier/RUA.exe) · [Visiter la ville en images](../Builds/RUA%20-%20Visite.html) · [Modifier le plan](../Builds/Plan%20de%20RUA%20-%20Ville.html) · [Journal des essais](VILLE.md)

**La première boucle jouable va du parc au réveil dans ton studio.** Tu peux monter au 12, créer ton organisation, acheter des meubles, les faire livrer, aménager la pièce, déposer de l’argent, dormir et retrouver ta partie. Il reste à te permettre de gagner cet argent, de livrer une première commande et d’acheter ton deuxième logement.

![Le centre-ville de RUA dans la version Windows](Apercus/ville-centre.png)

**Pour votre premier essai à deux**, testez chacun la même archive sur votre PC. Comparez votre première balade, la facilité à trouver la gare et les Serres, les commandes et le rendu. La coopération par invitation Steam reste à développer.

[Les étapes](#avancement-par-étape) · [Les 40 systèmes](#les-40-systèmes) · [Tests et limites](#ce-qui-a-réellement-été-contrôlé)

## Deux façons de visiter

- **Partie normale** · Lance `Builds/Atelier/RUA.exe`. Le studio de 96 m² se trouve sous le toit de la gare, une rue après le jardin. Escalier extérieur à droite. L’ancien lecteur Preview montre encore le studio de 48 m².
- **Essai séparé** · Le raccourci [RUA - Toit et fût](../RUA%20-%20Toit%20et%20f%C3%BBt.lnk) lance le même lecteur avec `-ruaVrac`. Ses mondes restent dans `Mondes-Essai-Vrac`, séparés de `Mondes-Ville`. Sur **P**, sélectionne La Passerelle pour le toit ou Les Roches pour la maison classique. Aux Serres, l’échantillon de 10,8 g sert à tester le retrait en grammes entiers et la conservation de la fraction. Les maisons restent à visiter et les six bacs de la terrasse sont décoratifs.

**Commandes utiles** · **E** ou **F** pour interagir, **Tab** pour le sac, **M** pour le téléphone, **P** pour la carte, **F5** pour les vues, **F6** pour sauvegarder chez l’hôte. **F7** compare les ambiances, **F9** compare les interfaces. **F8** est un raccourci de test de l’hôte pour avancer à 22 h.

### Les Serres · sélection D118

**Dans une partie normale**, le comptoir des Serres du Canal vend cinq articles. Le téléphone affiche les offres et permet de rejoindre la caisse. Les prix et les associations sont provisoires.

| Pot | Silhouette | Seul | Avec Voûte |
|---|---|---:|---:|
| P01 Silex | V01 Flèche | 12 $ | 20 $ |
| P03 Schiste | V07 Émeraude | 16 $ | 24 $ |

Le support **S09 Voûte** coûte 8 $ seul. Dans le sac, sélectionne le support puis le pot. L’ensemble occupe une case et reste assemblé. Les plantes sont décoratives. Les trois têtes **T05, T01 et T07** sont exposées et utilisées pour la représentation du vrac. Leur aspect reste provisoire jusqu’à ta demande de nouveaux essais.

**Dans le profil séparé**, les six emplacements du toit utilisent les deux silhouettes. La bassine ouverte **F02** remplace le fût précédent. Son niveau et sa jauge suivent le stock. Le retrait porte sur des grammes entiers et laisse la fraction dans la cuve.

![Comptoir des Serres avec les cinq articles et le panier](Apercus/serres-panier.png)

[Voûte dans le studio](Apercus/serres-studio.png) · [Têtes 5, 1 et 7](Apercus/toit-echantillons.png) · [Bassine ouverte F02](Apercus/fut-04.png)

Les mondes sans les nouveaux articles conservent leur format. L’ajout d’un article des Serres utilise le format de disque 3 pour éviter qu’un ancien lecteur ne remplace la partie par un secours antérieur. Tous les joueurs ont besoin du même lecteur, protocole local 4.

## Avancement par étape

Les tickets indiquent les résultats attendus. Les derniers choix priment sur les premières descriptions du plan. L’état **jouable** concerne les fonctions citées sur ce PC. Une **visite** donne accès au lieu. Un **essai** utilise un profil ou un prototype distinct. Les contrôles portent sur plusieurs versions, détaillées en fin de rapport.

| Étape | Résultat actuel | Ce qui manque pour valider l’étape |
|---|---|---|
| P0-01 · Cible technique | Unity 6000.6.12f1, C#, URP, Windows, un hôte. | Raccordement Steam, essai sur PC courant et règle définitive du patron après import. |
| P0-02 · Projet et reprise | Dépôt et scène en place. Réouverture et compilation sur copie propre déjà réalisées sur une base antérieure. Import et reprise par un autre hôte testés en local. | Reconstruire le projet actuel depuis Unity, relancer les tests de l’éditeur et essayer entre PC. |
| P0-03 · Contrôle | Marche, course, saut, accroupissement, interactions et trois vues jouables. | Valider les sensations, les collisions de caméra et les objets volumineux avec toi. |
| P0-04 · Logement | Jardin, clé, gare, studio, vestiaire, chaise, table, lit et horloge. Quatre seuils de sommeil testés. | Valider le confort du studio agrandi et les accès en groupe lors de ton essai. |
| P0-05 · Inventaire et pose | 9 poches rapides et 9 cases de sac dans le studio. Deux cases pour l’armoire. Placement libre ou sur grille, rangement et reprise. | Vérifier les angles à chaque ajout de meuble ou de logement. |
| P0-06 · Rue et boutiques | F-Market, Décorative et les Serres accessibles à pied, vendeur, panier, paiement, livraison et dernières ventes à la fermeture. | Poursuivre le contrôle des passages serrés chez Décorative et arrêter l’offre de départ. |
| P0-07 · Organisation | Identité, droits, argent, tablette, mobilier et contenu des étagères relus après sauvegarde. | Activer les vrais appels du fixe, les applications métier et confirmer le parcours entre PC. |
| P0-08 · Version à essayer | Atelier rassemble le quartier, le HUD, les menus, les options et la coopération locale. | Ton essai des commandes, de l’image, du son et du rythme. Le rendu final et la diffusion Steam restent ouverts. |
| P1-01 · Prologue | Six objectifs d’initiation sur le téléphone. | Journal narratif, dette, présentation des trois contacts, départ de Pablo. |
| P1-02 · Commerces | Les cinq commerces de base et Décorative sont localisables. Les offres jouables sont détaillées plus bas. | Compléter les catalogues de branche et de matériel, vérifier vendeurs, prix et équipement de départ. |
| P1-03 · Première mission de chaque branche | Parcours des passants et premiers objectifs communs en place. | Missions et récompenses uniques, XP, crédibilité, habitants persistants, poursuite, combat, cellule, réanimation, deux quêtes simultanées et reprise. |
| P1-04 · Première progression | Maquette web de génétique, essais du vrac et des maisons T2. | Porter la maquette dans le jeu, réaliser une vente et une collecte, recruter un dealer, acheter une maison et y transférer le QG. Mesurer la cible de 1 à 2 h en solo et en groupe. |
| P2 · Organisation à l’échelle de la ville | Plusieurs bâtiments de service se visitent. | Logements 2 et 3, bras droit, employés et CV, machines, véhicules, entreprises, banque, tribunal, activités secondaires. Vérifier environ 100 habitants et 4 joueurs éloignés. |
| P3 · Extension et sortie | Premiers lieux nocturnes et décoration dans la ville de départ. | Densification, deuxième ville, expéditions et retour, fin de l’histoire par plusieurs voies, succès, contenus de fin de jeu, alpha, optimisation, tests externes, démo et sortie Steam. |

**Repère pour la suite** · La cible de P1 est une première session de 30 à 60 minutes avec un quartier, des habitants, une voiture utilisable, un cycle jour/nuit et une sauvegarde à quatre. La durée reste à mesurer quand les premières missions et la progression seront jouables.

## Les 40 systèmes

### Jouer, sauvegarder et habiter

| Système | Ce qui existe | Suite prévue |
|---|---|---|
| SYS-01 · Architecture | Projet Unity et lecteur Windows local. L’hôte vérifie les changements du monde. | Refaire une compilation complète à partir des sources actuelles. Valider la distribution et le réseau pour Steam. |
| SYS-02 · Sauvegardes | Cinq emplacements de mondes, enregistrement périodique, sommeil, fermeture, F6, secours, archivage, export et import distincts. Erreur d’écriture et récupération testées. | Tester les migrations avec chaque nouveau système et préserver les identités lors d’un transfert entre machines. |
| SYS-03 · Coopération | 1 à 4 joueurs simulés sur **un même PC**. Arrivée après le départ solo, reconnexion, personnage, solde et inventaire retrouvés. Dans l’essai d’import, le patron initial conserve ses droits. | Confirmer cette règle avec toi. Identités, invitations et connexions Steam entre PC, latence, coupures et reprise sur réseau réel. |
| SYS-04 · Personnage | Sprint sans endurance, saut, accroupissement, assise et vestiaire à six catégories, de la tête au sac. | Affiner les poses et les tenues, ajouter escalade et dégâts de chute. |
| SYS-05 · Caméra | Première personne, vue de dos et de face. Caméra rapprochée devant un obstacle. Champ de vision réglable de 55 à 110°. | Vérifier le cadrage dans les espaces étroits avec les nouveaux équipements. |
| SYS-06 · Interactions | Indications ancrées sur les objets, distance et accès contrôlés. Portes, vendeurs, meubles, lit, bureau et tablette utilisables. | Étendre les actions aux nouveaux objets, habitants et services. |
| SYS-07 · Inventaire | 18 places dans les mondes du studio. Modèles 3D dans les vignettes et en main, aperçu rotatif en boutique. Les anciens mondes de plain-pied conservent 36 places. | Rendre les emplacements de gilet et d’armes utilisables. Définir revente, don et abandon. |
| SYS-08 · Aménagement | Poser, tourner, annuler, reprendre et ranger. Angles libres du 12 testés, accès protégés. Une étagère se déplace avec ses caisses. Il faut la vider pour la remettre dans le sac. | Vérifier les nouvelles pièces et les autres logements. |
| SYS-09 · Immobilier | Studio débloqué une seule fois. Deux séjours T2 et toit de La Passerelle dans l’essai séparé. | Fixer adresses et prix, aménager les étages, acheter pour l’organisation et choisir la résidence commune et le QG actif. |
| SYS-10 · Table et tablette | Première création à la table, puis espèces communes et fixe. Au mur, nom, emblème par calques, droits, finitions et comptage des luminaires posés. | Relier les appels, les ventes, le personnel, les opérations financières et la progression réelle des machines et des plants. |

### Explorer, rencontrer et progresser

| Système | Ce qui existe | Suite prévue |
|---|---|---|
| SYS-11 · Téléphone | Plan, guidage, six objectifs, messages contextuels, répertoire local et aperçu des offres. Le fixe présente les trois familles de contacts. | Appels aux fournisseurs, personnages principaux et dealers. Messages de mission et commandes. |
| SYS-12 · Ville | Jardin central, gare, quartiers, quais, rues, jardins secondaires et 22 adresses guidées. Radar, carte P, plan du mobile et repère libre. Deux adresses T2 supplémentaires dans l’essai. | Étendre les îlots, sélectionner les logements accessibles et reporter dans le jeu les modifications retenues du plan. Les exports JSON, SVG et PNG restent indépendants de la partie. |
| SYS-13 · Véhicules | Visite de Véla, quatre véhicules sur le parvis, coupé et fourgon dans le hall, 4×4 d’exposition. Halle des taxis et bus à quai. | Achat, conduite, coffre, stockage, sauvegarde, gamme blindée et service de taxi. |
| SYS-14 · Habitants | Passants sur des trajets horaires et présences en magasin. | Environ 100 habitants hors histoire, un par étage résidentiel, noms, logements, métiers, déplacements, préférences, mémoire et retour la nuit suivante. |
| SYS-15 · Dialogues | Actions de comptoir et messages liés aux objectifs. | Discussions, salutations, ventes et relation commune de l’organisation avec chaque habitant. Définir les avantages associés. |
| SYS-16 · Quêtes | « Premiers pas » suit l’ouverture, l’organisation, l’achat, la pose, le dépôt et le sommeil. | Journal de quêtes partagé, branches simultanées, récompenses uniques et reprise si un personnage requis disparaît. |
| SYS-17 · Niveau et crédibilité | Règles écrites. | XP et crédibilité communes, gains et pénalités, déblocage des dealers. Clarifier le niveau 100, son dépassement et le succès correspondant. |
| SYS-18 · Économie | 100 $ provisoires au premier joueur, 0 $ au nouvel invité. Achats en espèces, dépôts et retraits autorisés sur la table, pile d’argent visible. | Revenus, prix, banque commune distincte, distributeurs et suivi des fonds en transit. Comparer équipement fourni et budget d’achat initial. |
| SYS-19 · Génétique et production | Maquette web V4 avec 25 gènes et 100 recettes officielles. Modèles 3D et essai de stock dans Unity. | Porter les trois machines en C#, contrôler les rangs et les prix, simuler la croissance, la récolte, les formats, les commandes et leur suivi mural. |
| SYS-20 · Dealers | Rubrique du fixe et règles de conception. | Premier recrutement lié au niveau, attribution des clients, ventes et collecte manuelle. Cible de dix dealers avec dix clients chacun. |

### Activités, risques et histoire

| Système | Ce qui existe | Suite prévue |
|---|---|---|
| SYS-21 · Vol et braquage | Visite de la boutique Le Casse. | Activités libres, missions éventuelles, butin, échecs, partage et retour au QG. |
| SYS-22 · Armes et protection | Armurerie visitable. Cases du gilet et des armes longue et courte visibles. | Équipement, combat, trois plaques, fabrication et vente fictives, quêtes propres à cette branche. |
| SYS-23 · Police | Accueil du commissariat visitable. | Témoins, patrouilles, contrôles et recherche individuelle de 1 à 5 étoiles. Définir la baisse des étoiles. Réserver les perquisitions aux propriétés de fin de jeu. |
| SYS-24 · Justice | Règles de la cellule établies. | Garde, paiement personnel ou attente d’un jour, sortie anticipée, tribunal et avocat. Préciser la saisie en cas d’arrestation sans décès. |
| SYS-25 · Entreprises | Le Silo, Bellevue et Velours ouvrent leurs accueils de 23 h à 5 h. | Acheter et gérer des commerces, utiliser le PC d’entreprise, traiter les fonds en jeu et créditer la banque. Fixer le palier du casino et les achats tardifs du bar et de la boîte. |
| SYS-26 · Bras droit | Rôle prévu autour des logements 2 et 3. | Recrutement, tournées, collecte physique, dépôt unique au retour au QG actif, missions et reprise après sauvegarde. |
| SYS-27 · Personnel | Compétences et spécialités définies sur papier. | Salaires, tâches, horaires, progression sur 10, affectation, polyvalence et travail pendant le sommeil sans activité hors session. |
| SYS-28 · Expéditions | Principe de déplacement hors de la première ville. | Deuxième ville, départ et retour, pertes éventuelles, mort, déconnexion et restauration de la partie. |
| SYS-29 · Vie et mort | Règles de perte corrigées dans le plan. | Vie, régénération différée, mise à terre, réanimation et réapparition. Argent conservé. Tout l’inventaire est gardé hors police. Seuls les objets illégaux sont perdus si la police tue le joueur. Destination à préciser dans ce dernier cas. |
| SYS-30 · Scénario | Ouverture provisoire avec la clé du 12. | Écrire avec toi la dette, les trois rencontres, le départ et le retour commercial de Pablo. Permettre de finir par une voie ou un mélange des trois. |

### Image, son, rythme et commerces

| Système | Ce qui existe | Suite prévue |
|---|---|---|
| SYS-31 · Direction artistique | Studio usé, cuisine, salle d’eau, charpente, maisons variées, végétation, vitrines et murs neutres. F7 propose l’origine et cinq essais d’ambiance. | Choisir l’ambiance avec toi, reprendre les objets encore facettés et le mobilier de Décorative. Les futurs essais de têtes attendent ton signal. |
| SYS-32 · Audio | Ambiances locales, rue, canal, intérieur, oiseaux, pas selon les surfaces et sons d’interaction. | Évaluer le mix à l’écoute et sonoriser les systèmes à venir. |
| SYS-33 · Temps | 24 minutes réelles par jour. Coucher à partir de 22 h et réveil à 7 h. Seuils de sommeil de 1/1, 2/2, 2/3 et 2/4. Horaires de jour et de nuit. | Bloquer le sommeil en poursuite, à terre ou en mission importante. Calculer le travail pendant la nuit selon les ressources et la place disponible. |
| SYS-34 · Interfaces | Accueil, pause, options persistantes, Courier Prime, radar, objectifs et barre rapide. F9 alterne Signal, Acier, Carbone, Minuit et Transit. | Retenir une direction après ton essai et compléter les écrans métiers. |
| SYS-35 · Performances | Mesures sur ce PC, objets simplifiés au loin et priorité aux sources lumineuses proches. | Tester un PC plus modeste, de longues parties et quatre joueurs éloignés avec habitants, véhicules et machines actifs. |
| SYS-36 · F-Market et Décorative | Cinq articles chacun. Dernier panier à 22 h, refus sans débit, retrait ou livraison. Les luminaires éclairent réellement après pose et reprise. | Affiner les accessoires de Décorative, contrôler le guidage au bord des îlots, valider gamme et tarifs. |
| SYS-37 · Boutiques spécialisées et matériel | Les Serres du Canal, l’Armurerie, Le Casse et Outillage se visitent de 7 h à 22 h. Vente aux Serres de deux pots, deux ensembles et un support. | Compléter les gammes, les machines et les transactions propres aux activités. |
| SYS-38 · Garage | Hall et atelier visitables. | Personnalisation des véhicules possédés et conservation des modifications. |
| SYS-39 · Agence immobilière | Accueil visitable. | Liste des biens, visites liées à une offre, paiement collectif, déblocage et déménagement. |
| SYS-40 · Centre d’emploi | Accueil visitable. | CV individuels, spécialité, forces et faiblesses, notes sur 10, embauche et renouvellement. Le quota de dix profils par jour reste une piste. |

## Points à garder pour la suite

- **Chez F-Market**, tu peux acheter l’étagère, la caisse, la chaise, le lampadaire et l’armoire. Les bouteilles et produits des rayons servent au décor. **Chez Décorative**, tu trouves le cactus, le tube néon, l’enceinte, la sculpture et la borne d’arcade. Les achats ne rendent pas automatiquement chaque appareil interactif.
- **Dans le studio**, la tablette propose cinq variantes pour chacun des cinq postes de rénovation, soit 3 125 combinaisons. Les murs, le sol, le plafond, le plafonnier et la lumière se règlent séparément. L’entrée, la douche, la zone de livraison et les passages indispensables restent dégagés.
- **Pour la production fictive**, le plan distingue pot, châssis grillagé individuel et tente ventilée. Restent à équilibrer la durée, l’éclairage et la quantité en grammes par plant. La référence T2 est de 10 $/g en moyenne. Les formats prévus sont 1 et 5 g, un bocal d’environ 10 g, puis 100 g pour les revendeurs et 1 kg pour les contrats spéciaux. Le poids total doit compter, y compris lorsque les formats sont mélangés.
- **Pour la fin du jeu**, quatre succès sont envisagés autour du milliard, du niveau de l’organisation, du partenariat international avec Pablo et de la domination de la ville. Définir les conditions, l’attribution aux invités et le dénouement avant le raccordement Steam. Prévoir aussi secrets, objets amusants et loisirs.

## Ce qui a réellement été contrôlé

Les liens de preuves vers `Logs` et `Builds` désignent le PC de Tiago. Les essais ci-dessous portent sur des versions successives d’Atelier du 21 décembre. Ils documentent un parcours ou un échantillon précis. Ils ne garantissent ni tous les cas possibles ni les performances sur un autre PC.

| Contrôle | Preuve et résultat |
|---|---|
| [Serres et sauvegarde](../Logs/Choix-20261221-1119/Preuves/ruaFut.log) · [Achat en duo](../Logs/Choix-20261221-1119/Preuves/drum-2-p2.log) | Cinq achats au comptoir, articles dans la main à 55° et 110°, assemblage, pose et rechargement. Achat de l’invité validé chez l’hôte après reconnexion au monde. |
| [Ville](../Logs/Choix-20261221-1119/Preuves/ruaVille.log) · [Studio](../Logs/Choix-20261221-1119/Preuves/ruaStation.log) · [Quatre joueurs](../Logs/Choix-20261221-1119/Preuves/coop-4-p1.log) | Version des Serres. Circulation, lumière, entrées, angles, tablette, escalier et transfert de partie vérifiés sur ce PC. |
| [Studio, sauvegarde et tablette](../Logs/Tablette-20261221-1041/Preuves/ruaCheck.log) | Rangement, incident d’écriture simulé, archive, rénovation, cuisine, salle d’eau, tablette, pose dans les angles et accès au palier. |
| [Groupe de quatre](../Logs/Tablette-20261221-1041/Preuves/coop-4-p1.log) | Montée au studio, objet tenu visible, transfert de la partie et passage à un autre hôte, sur le même ordinateur. |
| [Ville, magasins et lumière](../Logs/Rayons-20261221-1101/Preuves/1920x1080/ruaVille.log) | Circuit de 919 m, accès, horaires, repères du plan, achats, lumières et tablette. Après correction, aucun trajet bloqué sur les 142 départs essayés près des rayons F-Market. |
| [Maisons et fût](../Logs/Rayons-20261221-1101/Preuves/1920x1080/ruaFut.log) · [Duo](../Logs/Tablette-20261221-1041/Preuves/drum-2-p1.log) | Profil d’essai isolé, deux séjours, accès au toit et transfert du vrac. Ces essais antérieurs à D118 couvrent le retrait sur échantillon. |
| [Rendu et limites](VILLE.md) | Sur la RTX 4070 locale devant les boissons, la médiane était de 11,1 ms par image et le 95e centile de 21,5 ms sur 120 images en 1080p sous Direct3D 12. La configuration minimale reste à déterminer. |

**Limites de la version.** Les dernières corrections C# ont été compilées dans un lecteur Unity Windows existant. La licence de l’éditeur reste à réactiver pour reconstruire l’ensemble et relancer les tests de l’éditeur. Les essais de coopération se limitent à ce PC. Le jeu n’a été ni qualifié sur Internet ni publié sur Steam.

**Repères de lecture** · Plan de référence dans Obsidian sous `Projet Unity Steam/Direction/ROADMAP.md`, décisions D01 à D118 et note de tâches. Les fonctions ont été recoupées avec le [monde](../Assets/Porto/World.cs), le [réseau local](../Assets/Porto/LocalParty.cs), les [sauvegardes](../Assets/Porto/Storage.cs), le [guidage](../Assets/Porto/Rua.Navigation.cs), les [passants](../Assets/Porto/Rua.Walkers.cs), la [tablette](../Assets/Porto/Rua.Tablet.cs), le [vrac](../Assets/Porto/World.Drum.cs) et le [journal de la ville](VILLE.md).
