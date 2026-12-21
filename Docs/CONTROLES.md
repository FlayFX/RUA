# Contrôles du projet

Ouvre PowerShell dans le dossier du jeu. La compilation et les tests de l’éditeur nécessitent Unity 6000.6.12f1. Ferme l’éditeur de ce projet avant ces commandes. Une seule session Unity doit modifier Library. La première ouverture peut prendre quelques minutes.

## Vérifier le lecteur Preview existant

- `./Tools/Surface.ps1 -Player Preview -Role ruaStation -Size '1280 720' -Graphics Auto` parcourt le jardin, la gare et le studio. Le contrôle couvre notamment la porte, le radiateur, le sommeil, la rénovation, le placement sur deux niveaux et les escaliers à 30, 60 et 120 Hz.
- `./Tools/Styles.ps1 -Player Preview` produit les 42 vues comparables dans `Builds/RUA-Styles.html`.
- `./Tools/Qualify.ps1 -ReusePlayer -Player Preview -ScreenMatrix -Graphics Auto` vérifie le lecteur disponible, sans reconstruction ni tests de l’éditeur. Vérifier que le lecteur correspond aux sources avant d’interpréter les résultats.
- `./Tools/Verify.ps1 -Mode Coop -Players 4 -Player Preview -Graphics Auto` fait monter les invités au studio. Choisir aussi 2 puis 3 pour couvrir les trois effectifs. Chaque profil doit indiquer `RUA_ASCENT_OK`, `RUA_STUDIO_COOP_OK` et `RUA_NET_OK`. L’hôte et P2 doivent aussi indiquer `RUA_TRANSFER_OK`.
- `./Tools/Apercu.ps1 -Controle Logs/Controle-AAAAmmjj-HHmmss` crée une visite autonome à partir du dossier de contrôle choisi. Si la série va jusqu’à `90-caisse`, la visite présente le studio, le trajet et les interfaces. Les captures disponibles dans `Logs/Avant-Patine` activent les vues comparées. Le script préserve les visites déjà exportées.
- Le plan autonome est dans `Tools/PlanVille.html`. Copier le fichier dans Builds puis exporter JSON, SVG et PNG depuis la page. Les croquis de Tiago n’altèrent pas le monde Unity.

## En une commande

`./Tools/Qualify.ps1 -ScreenMatrix` lance les suites Unity, produit le lecteur Windows puis vérifie le parcours, les différentes résolutions, la coopération à deux, trois et quatre et les temps de rendu en 1080p. Les mesures et captures de cette passe se trouvent dans un nouveau dossier de Logs dont le nom commence par Controle. Le marqueur de réussite est RUA_SUITE_OK. Pour vérifier uniquement le lecteur déjà compilé, ajoute `-ReusePlayer`.

Pour reproduire le choix du pilote au lancement normal, ajoute `-Graphics Auto`. Le journal de chaque fenêtre indique l’API choisie dans la ligne Version de Direct3D. `D3D11` reste le réglage par défaut des scripts pour la comparaison avec les premières mesures. `D3D12` permet un essai ciblé sur une machine compatible.

## Par étape

| Commande PowerShell | Résultat attendu |
| --- | --- |
| `./Tools/Tests.ps1 -Mode EditMode` | Rapport NUnit de simulation, sérialisation, ressources et démarrage |
| `./Tools/Tests.ps1 -Mode PlayMode` | Rapport NUnit des collisions, portes, modèles et poses en scène |
| `./Tools/Build.ps1 -Mode Windows` | RUA_CHECKS_OK et RUA_BUILD_OK dans le journal de compilation |
| `./Tools/Verify.ps1 -Mode Visual -Size "1920 1080"` | RUA_ROUTE_OK, RUA_DISK_OK, RUA_ARCHIVE_OK, RUA_RACK_OK et RUA_CAPTURE_OK dans Logs/ruaCheck.log |
| `./Tools/Verify.ps1 -Mode Coop -Players 4` | RUA_NET_OK par processus et RUA_TRANSFER_OK pour les deux premiers profils |
| `./Tools/Verify.ps1 -Player Atelier -Mode Bench -Size "1920 1080" -Graphics Auto` | Vingt et une scènes sur Atelier, dont les quais, le feuillage, la piste du Silo, le Bar du Port, le Bellevue, le Velours, les deux boutiques et Véla de jour et de nuit dans Logs/ruaBench.log, valeur médiane et percentiles en millisecondes |
| `./Tools/Verify.ps1 -Mode Cycle -Players 4 -Days 1` | Une journée de jeu en 24 minutes et RUA_CYCLE_OK pour chaque profil |
| `./Tools/Endurance.ps1 -Players 1,2,3,4 -Days 6 -Accelerate -Graphics Auto` | Quatre sessions successives, six jours accélérés chacune. Journaux par profil et bilan JSON dans un dossier Endurance. |
| `py -3 Tools/InstallTeam.py --check` | Vérification des entrées de Codex et Claude sans changement |

## Ce que ces essais mesurent

**Parcours.** Le lecteur crée des mondes temporaires et une surface graphique isolée du bureau de Tiago. Les clics sont des événements IMGUI internes au jeu. Le trajet utilise la capsule et les collisions, les interactions de proximité et les commandes de la simulation. Les captures de détail placent aussi la caméra à des points connus. Le test bloque son propre fichier pour vérifier le refus d’ouverture et la reprise. Seuls les deux avertissements RUA_SAVE_EXPECTED correspondants sont attendus. Aucun contrôle de la souris de l’utilisateur.

**Magasin et mondes.** Le scénario vérifie la transparence et le sens du logo, deux clics identiques suivis d’un achat distinct, la fin du guidage à l’arrivée et l’impossibilité de placer une étagère derrière la cloison. Il annule puis confirme un archivage, restaure le monde et le rouvre. La compilation `./Tools/Build.ps1 -Mode Preview` crée un lecteur de travail séparé pour les essais avec `-Player Preview`. Cette option laisse intacte la version Windows.

**Interface et étagère.** Pour la comparaison avec les maquettes de Tiago, utiliser d’abord les captures 1280 × 720. Les vues utiles sont 42 (disque), 28 (vestiaire), 20 (touches), 40 et 36 (plan et quêtes), 15 et 30 (organisation), 21 (emblème), 34 (pose) et 48 (interaction). La planche 07 fournit les styles communs. Les valeurs de la partie et l’angle de vue varient. Les vues 49 et 50 montrent le rangement puis le déplacement. Le test modifie la caisse entre la pression et le relâchement du bouton, annule un premier déplacement, fait pivoter le meuble et vérifie la caisse après restauration.

**Comparatif local.** Après une passe avec `-ScreenMatrix`, lance `./Tools/Apercu.ps1 -Controle "Logs/Controle-20261220-185044"` en indiquant le dossier voulu. L’option `-Sources` permet d’indiquer le dossier des dix maquettes si le coffre a changé de place. Le fichier HTML créé dans Builds réunit les références de Tiago et les images du jeu à leur résolution d’origine. Ouvre-le directement, choisis une vue et passe en mode **Comparer**. Fais glisser la séparation ou utilise les flèches du clavier. Ce fichier de revue interne contient les originaux et reste hors du dossier Windows.

**Session.** Le test utilise des connexions TCP sur la boucle locale. Les ports sont 43872 pour la partie normale, 43873 pour le test de coopération et 43874 pour l’endurance. Le propriétaire de l’organisation accorde ou retire des droits. Un invité paie, quitte et revient. Après la nuit, une deuxième instance récupère une copie, héberge et reçoit le joueur initial. L’ancien fichier est vérifié séparément. Cette méthode ne mesure ni la latence Internet ni l’authentification Steam.

**Durée.** Les contrôles d’endurance lancent des fenêtres masquées à 20 images par seconde. En coopération, le deuxième profil déplace le meuble chargé, puis le même déplacement est refusé quand le patron coupe l’accès. Les deux journaux doivent contenir RUA_SHARED_RACK_OK. Chaque heure de jeu, ils contrôlent espèces, objets, organisation et enregistrement. Le deuxième profil rejoint de nouveau la partie une fois par journée. L’option `-Accelerate` sert uniquement à contrôler rapidement l’enchaînement des étapes. La cadence de rendu se mesure avec Bench, sur le matériel indiqué dans le rapport.

**Continuité.** Dans EditMode, les quatre cas de `ContinuityTests` passent la même étagère d’un membre à l’autre. Chaque cas enchaîne 24 commandes, 24 rotations et 72 relectures JSON en mémoire. Les bourses, la table, les achats et les cases des sacs sont rapprochés d’une liste indépendante. Le budget de ce test est fictif. Le passage réel sur disque est contrôlé par les essais du lecteur.

Pour rejouer les cycles à vitesse réelle, retire `-Accelerate`. Compte environ 24 minutes par jour et par groupe. Évite de lancer une deuxième endurance pendant celle-ci. Le script copie les journaux avant de passer au groupe suivant. Le résumé indique les lectures après transfert, les exports, les déplacements de caisse et les reconnexions de P2.

**Validation humaine.** Le confort des commandes, l’écoute du mixage, le style définitif et le rythme de découverte restent à apprécier sur le parcours du [guide](../README.md). Les tests ne modifient pas les mondes de jeu. Les journaux et les captures restent locaux.

## Atelier · fournisseurs et accès des magasins

Vérifier que personne ne joue. Lancer en série les contrôles ville puis duo du paragraphe suivant. Le parcours ville doit retrouver `RUA_SUPPLIER_HALLS_OK`, `RUA_STORE_THRESHOLDS_OK`, `RUA_STORES_OK` et `RUA_VILLE_OK`. Les lignes `RUA_OFFICE_AUDIT` 6, 10, 11 et 12 concernent la quincaillerie, les Serres, l’Armurerie et Le Casse.

À 6 h 59, chacun des quatre rideaux doit bloquer la capsule. À 7 h, traverser la porte puis rejoindre les rayons. À 22 h, sortir et tenter de faire demi-tour alors que la capsule est encore sous le rideau. Ce retour doit être refusé. Le même cas doit passer chez Décorative et F-Market sans casser le dernier achat à la caisse.

Comparer `ville-radar-bagagerie.png`, `ville-radar-fermeture.png` et `ville-radar-horaires.png`. Après 22 h la boutique quitte les suggestions et le trajet vers le garage reste en place. Le guidage explicite vers la boutique fermée reste possible. La carte P doit afficher les heures de visite. Dans chacun des deux journaux du duo, vérifier `RUA_SUPPLIER_COOP_OK` après `RUA_NIGHT_COOP_OK`.

## Atelier · quartier du port

Après avoir vérifié que personne ne joue, lancer `./Tools/Surface.ps1 -Player Atelier -Role ruaVille -Size "1920 1080" -Graphics Auto` sur la copie Atelier mise à jour. Dans `Logs/ruaVille.log`, vérifier `RUA_SILO_OK`, `RUA_NIGHT_HALLS_OK` puis `RUA_VILLE_OK`. Les lignes `RUA_OFFICE_AUDIT` 13, 14, 15 et 21 couvrent respectivement le Bellevue, le Silo, le Velours et le Bar du Port. Vérifier que le nombre de départs bloqués vaut zéro.

Le parcours pousse la capsule contre chacune des trois grilles avant 23 h, entre à l’ouverture et ressort à 5 h. Le Silo couvre en plus minuit, la dernière minute, le changement de rendu sur le seuil et le refus du demi-tour. Dans `Logs/Captures`, regarder les images `ville-atrium.png`, `ville-piste.png`, `ville-foyer.png` et `ville-marine.png`. Le Bar du Port reste accessible en journée.

Une fois le lecteur fermé, lancer `./Tools/Verify.ps1 -Player Atelier -Mode Coop -Players 2 -Graphics Auto`. Après le transfert du monde de test, le premier joueur ressort pendant que le second attend à l’intérieur du Silo. La grille se ferme pour chacun après son passage. Contrôler `RUA_NIGHT_COOP_OK` dans les deux journaux `Logs/coop-2-p*.log`, puis `RUA_NET_OK`. Vérifier que P2 retrouve les éclairages au rechargement. Il s’agit de deux processus sur le même PC.

## Véla et guidage du parvis

Sur Atelier, le parcours `ruaVille` contourne le 4×4 puis rejoint l’accueil depuis le passage piéton. Vérifier `RUA_VELA_OK`, `RUA_PARKING_AUDIT` avec zéro trajet bloqué et `RUA_OFFICE_AUDIT 5` pour le hall. Contrôler le conseiller le jour, son absence la nuit, puis le tracé entre les places dans `ville-radar-vela.png`. Les essais de trajet utilisent des positions libres pour une capsule de 31,3 cm de rayon. Vérifier séparément `RUA_TIGHT_AUDIT tests 96 / bloqués 0`. Cette série comprend des départs après avoir poussé le contrôleur sur chaque face, chaque coin et les deux rétroviseurs du 4×4, puis des points serrés le long du trottoir et dans la ruelle. Contrôler `RUA_CABINS vitres 7` après rechargement. Examiner `ville-sieges-terrain.png`, `ville-cabine-break.png`, `ville-cabine-sport.png`, `ville-cabine-fourgon.png`, `ville-pont.png` et `ville-coupe-nuit.png` pour la position des sièges et le raccord des fenêtres. La carte HTML de travail inclut les places de la concession dans les alertes de chevauchement.

Sur la grande carte, attendre `RUA_MAP_DOOR_OK`. À la porte du garage, la flèche reste à au moins 23 unités du centre du pictogramme. Le contrôle clique sur le symbole, place un point sur la rue voisine puis clique sur l’entrée. Un zoom et un glissement conservent la destination, puis les trois clics sont rejoués. Examiner `ville-carte-seuil.png` et vérifier sur `ville-guide-auto.png` que le bouton Carte laisse le nom entier.

## Maisons et jardins du canal

Dans le parcours `ruaVille` sur Atelier, vérifier `RUA_QUAYS_OK 8 sentiers` et `RUA_RIVES_OK entrées=18 murs=72`. Le contrôle des maisons compte les quatre maillages de façade par adresse. Il teste trois couloirs vers la porte, à l’axe et à 48 cm de part et d’autre, puis fait marcher le personnage depuis le trottoir jusqu’au seuil et retour. Les logements privés restent fermés.

Examiner `ville-lucarnes.png`, `ville-arcades.png`, `ville-arcades-nuit.png`, `ville-belvedere.png`, `ville-entree-marees.png` et `ville-verriere.png`. Vérifier la jonction entre les pignons et les toitures, le dégagement des portes et le passage de la lumière derrière les baies. Sur `ville-graminees.png`, `ville-soleils.png` et `ville-parvis.png`, contrôler les pieds d’arbre, le débouché des sentiers et la vue vers la concession.

Après la passe 1080p puis `Tools/VisiteVille.py`, sélectionner Les Arcades dans le plan modifiable. Le lien vers la visite ouvre la façade de jour. Flèche droite montre la même maison de nuit, flèche gauche revient au jour. Même enchaînement pour La Verrière.

## Quai de la Traverse et boulevard sud

Dans le parcours `ruaVille`, attendre `RUA_CROSSINGS 21`, `RUA_DOCKS_OK bâtiments=3 portes=6 traversées=2` et `RUA_VILLE_OK`. Chaque livraison est contrôlée depuis la chaussée au centre et sur les deux bords, puis à pied jusqu’aux butoirs et retour. Le passage le long des trois façades et le guidage depuis les passages piétons du boulevard vers le quai sont parcourus avec le personnage. Les sites industriels restent fermés.

Comparer les vues `ville-docks`, `ville-sheds` et `ville-regie` avec leurs versions `-nuit` dans `Logs/Captures`. La fourgonnette rouge ne doit masquer ni le portail bleu ni le passage piéton. Vérifier le raccord des bandes d’enrobé sur `ville-portillon.png`, le trajet entre les Ateliers et les Entrepôts sur `ville-radar-docks.png` et l’autre accès sur `ville-plan-docks.png`.

Sur le plan modifiable, sélectionner les Entrepôts et faire pivoter leur façade. Les trois aires grises et leurs traits jaunes doivent tourner avec le bâtiment. Déplacer une autre parcelle sur une aire doit déclencher une alerte. Vérifier aussi les deux accès du dépôt, le portail de l’atelier, les liens vers les façades et la présence des six aires dans l’export SVG.

## Maison de quartier et deux raccourcis des Forges

Sur Atelier, attendre `RUA_FORGES_OK`, deux lignes `RUA_FORGES_ROUTE`, `RUA_OFFICE_AUDIT 22` sans départ bloqué et `RUA_VILLE_OK`. La marche part du quai nord puis du Grand Jardin. Elle emprunte respectivement la venelle du martin-pêcheur et le passage entre La Rotonde et le Centre d’emploi. Les deux circuits entrent par le porche, longent le coin lecture puis les céramiques et ressortent avec les Archives comme destination. Contrôler la présence du bénévole en journée et son absence le soir. Les objets exposés restent décoratifs.

Sur la carte P, vérifier le clic sur la Maison et la dernière ligne de la liste. Sur le téléphone, ouvrir la huitième page avec un repère libre. Une seule ligne doit apparaître avec « Maison de quartier » et le bouton du repère libre doit rester utilisable. Vérifier le lancement et l’arrêt du guidage puis le retour aux essentiels. Sur le plan modifiable, le lien de la Maison mène à la façade. Une parcelle déplacée sur l’un des deux raccourcis doit déclencher une alerte. Vérifier leur présence dans l’export SVG.

## Salle d’eau et sortie du studio

Dans `ruaStation`, vérifier `RUA_VASQUE_OK`, `RUA_STUDIO_SORTIES départs=1623 bloqués=0` et les deux `RUA_BAINS_OK` avant et après rénovation. Depuis la douche, suivre F-Market sur le radar et sur la carte. Le joueur doit contourner la vasque, traverser la porte et rejoindre le palier. Les prises `bains-*` montrent les équipements et les itinéraires. Comparer la vue de la vasque dans la visite. Les sanitaires sont décoratifs.

## Toit de La Passerelle, fût 3D et barre rapide dans Atelier

Pour un essai manuel, lancer `./Builds/Atelier/RUA.exe -ruaVrac`, créer une partie dans cette copie isolée et rejoindre les Serres du Canal de jour. À droite de la caisse, appuyer sur E près du fût. Déplacer le curseur, retirer 8 g puis rouvrir le monde. Vérifier les 8 g en poche, les 2,8 g restants et le blocage après un dernier retrait de 2 g. Pour la terrasse, **P** puis **La Passerelle**, ou la dernière page du téléphone. Suivre le tracé jusqu’au porche bleu au nord du parc. **E** au porche pour entrer dans le séjour. Traverser la pièce et utiliser la porte de service au fond à gauche sous la lampe verte pour atteindre le palier. Monter à pied entre les deux rampes. Parcourir l’allée entre les deux rangées, redescendre et utiliser la porte sud du palier pour retrouver le séjour. Suivre le guidage vers Les Roches, sortir par la porte bleue et essayer l’autre séjour avec **E**. Vérifier qu’il ne donne pas accès au toit. Revenir à La Passerelle. Enregistrer sur la terrasse, quitter et reprendre. La partie reprend au jardin. En partie ordinaire, la porte reste fermée et le repère de la terrasse doit être absent.

```powershell
& ./Tools/Surface.ps1 -Player Atelier -Role ruaFut -Size '1920 1080' -Graphics Auto
& ./Tools/Verify.ps1 -Player Atelier -Mode Drum -Players 2 -Graphics Auto
```

Exiger `RUA_ROCHES_OK`, `RUA_PASSERELLE_OK`, `RUA_ROOF_OK` et `RUA_DRUM_OK` dans `ruaFut.log`, puis `RUA_DRUM_PAIR_OK` pour chaque profil du duo. L’essai contrôle le guidage du jardin jusqu’au porche, les deux butées de porte, le saut en descente, l’enregistrement en hauteur et le retour au parc. Dans les deux séjours, vérifier que le guidage reste actif entre la table basse et le canapé. Vérifier les images `fut-*`, `maison-*`, `serres-*`, `toit-*` et `objet-*`. Relever `RUA_PRODUCTS_OK`, `RUA_SERRES_ACHAT_OK` et cinq `RUA_INSPECT_OK` (chaise, lampadaire, borne, Silex et Schiste sur Voûte). Contrôler le support assemblé et la version 3 sur disque après reprise. Dans le duo du fût, confirmer le paiement des Serres chez P2 et l’objet chez P1 après reprise. Examiner les aperçus tournés, les poignets et les bords aux deux champs de vision. Dans la coopération à deux, contrôler la caisse au comptoir puis le lampadaire à l’étage après transfert. Conserver la même résolution que les autres images de la visite.

## Maquette du fût

Ouvrir [Retrait](Retrait.html). Prendre 8 g sur 10,8 g. Vérifier 8 g dans la première case et 2,8 g dans le fût. Prendre les 2 g restants autorisés, contrôler le blocage à 0,8 g et la case à 10 g. Recommencer et comparer avec un retrait maximal direct.

## Cuisine du studio

Sur Atelier, lancer `./Tools/Surface.ps1 -Player Atelier -Role ruaStation -Size '1920 1080' -Graphics Auto`. Le scénario reconstruit le quartier. Chercher `RUA_CUVE_OK`, deux occurrences de `RUA_CUISINE_OK` puis `RUA_STATION_OK`. Le premier contrôle sonde les triangles en trois points dans le bac et deux autour avant l’envoi au GPU. Les deux suivants vérifient les hauteurs des obstacles et l’approche à pied du réfrigérateur, de l’évier et du four avant puis après rénovation. Le volume physique du plan reste plein.

Comparer `85-cuisine.png` et `cuisine-renovee.png` au même endroit. Vérifier les raccords des carreaux et les ancrages des équerres avec les deux revêtements. Dans les autres prises `cuisine-*.png`, regarder les anses, le trop-plein, le joint de cuve et le dégagement des commandes du four.

Pour la visite, conserver si disponible une ancienne prise du même point de vue sous `Logs/Captures/cuisine-avant.png`. Terminer les deux scénarios `ruaVille` et `ruaStation` dans la même résolution avant d’exécuter `Tools/VisiteVille.py`. Dans **Studio 12 → Cuisine**, le curseur superpose l’ancienne vue à gauche et la nouvelle à droite. Les boutons **Avant** et **Actuel** affichent les vues entières. Une comparaison absente ou de dimensions différentes laisse la nouvelle vue seule.

## Jardin, vitrines et rénovation

Le parcours en PlayMode traverse le jardin entre le 12 et le comptoir de Décorative. Le contrôle de pose inclut les dix objets. En EditMode, RenovationTests parcourt les 3 125 combinaisons de finitions et contrôle aussi les droits et les modifications concurrentes. La passe Windows doit retrouver RUA_DECOR_OK dans chaque journal visuel.

Le comparatif ajoute **Visite du centre** quand le dossier de contrôle contient les scènes du jardin. Sur **Devant le 12** et **La rénovation**, déplace le curseur de comparaison. Pour les dix maquettes et le symbole F-Market, sélectionne **Interface**. Les flèches parcourent les vues. Les contrôles d’avant le jardin gardent uniquement la revue d’interface.

## Galerie des Serres

Sur la copie Atelier libre, procéder dans cet ordre.

```powershell
& ./Tools/Surface.ps1 -Player Atelier -Role ruaSerres -Size '1280 720' -Graphics D3D12 -Timeout 180
python Tools/ChoixSerres.py
```

Contrôler `RUA_SERRES_OK`, 40 entrées `RUA_MODEL` dont dix gros plans, puis 70 vues carrées de 1 080 pixels dans `Logs/Captures/Serres`. Ouvrir `Builds/RUA - Les Serres.html` hors ligne. Une tête et sa plante partagent le même choix. Vérifier le remplacement d’un choix, le sixième support refusé, la conservation des codes après actualisation si le navigateur permet le stockage et la copie. Les liens `?planche=tout`, `?planche=V`, `?planche=T`, `?planche=P`, `?planche=S`, `?planche=F` montrent les grilles à capturer en largeur 1 800. Les valeurs du stock des planches sont des poses de comparaison.

## D113 et D114 · boutiques et angles du studio

Lancer `ruaStation` sur Atelier. Comparer les mêmes cotes de la pièce en 16/9 et 4/3. Après le contrôle de la cuisine et des sanitaires, relever `RUA_PLACEMENT_GRID`. L’échantillon couvre les dix types de meubles, quatre orientations et un pas de 25 cm. Accepter toutes les poses de l’ancien rectangle, vérifier chaque volume admis contre les collisions réelles de la scène vide et exiger zéro collision. Le total est un nombre de configurations géométriques, pas une surface. La circulation se vérifie ensuite à la pose.

Exiger `RUA_ANGLES_OK` puis `RUA_STATION_OK`. Vérifier que les trois caisses posées successivement depuis la caméra se relisent au même endroit, grille active et inactive. La porte de la salle d’eau reste praticable et un invité placé dans un angle conserve sa sortie, sans confondre le quai avec le studio. Les essais d’enfermement utilisent un invité simulé. Refaire séparément le duo local de transfert et de pose des lampes.

Pour les comparaisons de la visite, les prises facultatives de même résolution `market-avant.png`, `deco-avant.png` et `serres-avant.png` dans `Logs/Captures` correspondent respectivement à `ville-epicerie`, `ville-deco` et `ville-horticulture`. Contrôler les deux positions extrêmes et la superposition à mi-course. Le fond des magasins est neutre, les articles et les façades conservent leurs couleurs.

## Studio 12 · table et tablette murale

Dans Atelier, lancer les essais un par un, jeu et éditeur fermés sur le bureau.

- `./Tools/Verify.ps1 -Mode Visual -Player Atelier -Graphics D3D12 -Size '1280 720'` couvre le logement historique et le 12. Contrôler `RUA_TABLET_OK` avant `RUA_STATION_OK`. Après la création à la table, le test dépose et retire 5 $, puis rejoint la tablette à pied. Les travaux et l’identité sont refusés depuis la table. Le siège et les transferts restent indisponibles depuis la tablette. Une caisse basse passe sous l’écran. Un objet haut ne peut pas le masquer.
- `./Tools/Verify.ps1 -Mode Coop -Player Atelier -Players 2 -Graphics Auto` contrôle les droits avant et après changement d’hôte. Les deux profils relèvent les lampadaires et les néons à neuf étapes de pose, déplacement et reprise. Vérifier `RUA_TRANSFER_OK`, `RUA_DUO_LIGHTS_OK` et `RUA_NET_OK`.
- Pour la visite, terminer par `ruaStation`, `ruaFut` et `ruaVille` via `Surface.ps1` au même format 1920 × 1080. Contrôler `RUA_TABLET_LIGHTS_OK` après relecture des deux luminaires. La visite ajoute les captures `studio-caisse`, `studio-tablette-mur`, `studio-tablette` et `ville-tablette-0` à `ville-tablette-4`. Le nombre de luminaires installés ne correspond pas au nombre de sources du rendu. Un tube en utilise deux.

## F-Market · rayons et guidage

Sur Atelier, exécuter `./Tools/Surface.ps1 -Player Atelier -Role ruaVille -Size '1280 720' -Graphics D3D11 -Timeout 270` puis le même parcours en `1920 1080` et `D3D12`. Conserver le premier journal avant le second essai. Jeu et éditeur fermés sur le bureau.

- `RUA_MARKET_EXIT tests 142 / bloqués 0` vérifie des départs à 28 cm des quatre faces des deux îlots et de chaque rayon mural. Le test rejette une position initiale qui chevauche un meuble. Le premier tronçon est vérifié à rebours avec la tolérance de la capsule. Le joueur parcourt aussi les deux couloirs jusqu’au fond et revient au comptoir.
- `RUA_RAYONS_OK` contrôle un seul obstacle par mur, les dimensions et les deux niveaux de détail. Consulter `RUA_RAYON` et `RUA_RAYON_RUE` pour les sommets et triangles. `RUA_AISLE_FRAME` relève 120 intervalles entre images devant chaque rayon après 12 images de stabilisation. Ce court échantillon dépend des limites de cadence et de la machine.
- Les quatre vues de la visite utilisent les clés `ville-provisions`, `ville-boissons`, `ville-vaisselle` et `ville-entretien`. Leur référence facultative dans `Logs/Captures` s’appelle `market-<nom>-avant.png` au même format. Dans le chapitre Objets, vérifier les transitions du curseur entre les quatre comparaisons, puis sa disparition en arrivant chez Décorative.
