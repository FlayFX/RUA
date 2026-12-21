# RUA · Refonte du 21 décembre 2026

Depuis le 21 décembre à 2 h 27 en Suisse, poursuivre jusqu’au signal d’arrêt de Tiago, par lots en équipe. Un bilan distinct est programmé toutes les deux heures. Voir D94–105 dans Obsidian. Préserver les versions Windows et Preview. Le nouveau lecteur est dans `Builds/Atelier/RUA.exe`, répertoire de données `Mondes-Ville`. Format 2 pour la nouvelle gare, 1 pour la fixture historique sans gare. Pas de migration silencieuse. Tests en profil temporaire. L’éditeur Unity attend toujours une licence active. Le code est compilé avec Roslyn dans une copie du lecteur Windows déjà construit.

## Nouveau monde

Au jardin, suivre le passage de la gare. L’escalier se prend depuis la rue, à droite du hangar. Ouvrir la porte sur le palier à 4,20 m. Studio de 96 m², plan 4:3, lit spartiate, table au centre et cinq finitions. F-Market vend les essentiels et Décorative les objets de décoration. Visiter aussi la concession au sud-ouest et la halle des taxis, sans transaction ni conduite. On peut aussi entrer à La Rotonde, chez Alma, à l’agence immobilière, au centre d’emploi, à la poste et dans la quincaillerie. Les autres adresses sont encore vues de la rue. La vitrine des Serres du Canal expose des modèles du jeu.

F9 change l’interface. Maj + F9 revient en arrière. F7 garde son rôle de comparaison de l’ambiance. Le test propose Signal (noir translucide et lime), Acier (viseurs cyan et index), Carbone (soulignement et orange), Minuit (ivoire et arrondis) et Transit (biais rouge). Les choix restent locaux. Le sac comporte neuf cases et neuf poches. Les grands meubles prennent deux places. L’armure et les deux armes sont des emplacements visuels en attente du système d’équipement.

## Sources visuelles

Références fournies par Tiago et repérage de [Rob Run](https://store.steampowered.com/app/4262460/ROB_RUN/), [son interface d’inventaire](https://robrunmap.wiki/guides/quick-transfer-inventory-controls/) et [Schedule I](https://store.steampowered.com/app/3164500/Schedule_I/). Conserver la lecture immédiate de la sélection, le contraste du verre fumé et la légèreté des cases. Les modèles, textures, contrôles et panneaux de RUA sont originaux.

## Suivi

- 1 h 22. Premier passage de la gare en solo. Montée en course à 30, 60 et 120 Hz, sauvegarde et reprise du monde.
- 1 h 51. Journée accélérée à quatre sur un seul PC, 24 lectures, 4 exports, 6 déplacements d’étagère et retour d’un invité. Voir `Logs/Endurance-20261221-015111`.
- 1 h 57. Avant la dernière retouche des boutons et des mains des invités, `Logs/Controle-20261221-015149` couvre les parcours ville et studio en 1280 × 720, 1280 × 960, 2560 × 1080 et 1920 × 1080, les groupes de 2, 3 et 4 et 11 points de mesure. Entre 89,9 et 90 images/s en moyenne par scène sur la RTX 4070 de ce PC en 1080p avec limite à 90. Résultats locaux uniquement.
- 1 h 59. Atelier recompilé. Les contrôles ville et gare sont passés en 1080p. L’hôte voit la caisse de l’invité, puis sa main libre, à 2, 3 et 4 joueurs sur ce PC. Marqueurs RUA_HAND_COOP_OK dans Logs/coop-*-p1.log. Les 77 vues dont 35 comparaisons d’interface ont été décodées avec Edge, navigation et formats de 320 à 1920 px vérifiés. Ouvrir [la visite](<../Builds/RUA - Visite.html>) ou [le plan](<../Builds/Plan de RUA - Ville.html>).

Le plan de travail couvre 184 × 144 m. Les 47 parcelles de CityPlan ont un contrôle de chevauchement et le joueur parcourt un circuit de 919 m. La végétation est produite dans le jeu. Les modèles de plantation sont exposés aux Serres. La production et le combat ne sont pas simulés ici. Les 24 parcours piétons sont une première population. Le plan déplaçable propose des exports et conserve les modifications dans le navigateur. Les retouches du plan ne sont pas appliquées automatiquement au jeu.

## Contrôle local

Vérifier les processus RUA sur le bureau avant de compiler et d’essayer. Laisser Tiago tranquille s’il joue. Préserver `Logs/Check.rsp`, les versions précédentes et les mondes. Utiliser uniquement Atelier. Aucune connexion, dépense ni publication. Les contrôles Visual, Bench, Coop et Cycle de Verify.ps1 acceptent `-Player Atelier -Graphics Auto`. La suite complète prend environ six minutes et remplace les captures courantes. Terminer par les vues 1080p pour la visite. Commandes depuis la racine du dépôt sur ce PC

```powershell
& ./Tools/CompilerAtelier.ps1
& ./Tools/Qualify.ps1 -Player Atelier -ReusePlayer -ScreenMatrix -Graphics Auto
& ./Tools/Surface.ps1 -Player Atelier -Role ruaVille -Size '1920 1080' -Graphics Auto
& ./Tools/Surface.ps1 -Player Atelier -Role ruaStation -Size '1920 1080' -Graphics Auto
& 'C:/Users/tiago/AppData/Local/Programs/Python/Python312/python.exe' Tools/VisiteVille.py
node Logs/VisiteNuit.cjs
```

`node Logs/PlanNuit.cjs` contrôle le plan déplaçable et ses exports. Éviter de modifier les fichiers que Tiago exporte pour préparer sa ville.

## Vitrines et voirie · 2 h 19

D100 et D101. Le [plan de Hyland Point](https://dotesports.com/indies/news/schedule-1-map) et [celui de Looty Bay](https://gamer-guides.com/rob-run/rob-run-map/) servent à étudier la répartition des commerces, les liaisons et les repères de quartier. Les axes et les bâtiments restent originaux. Tiago veut une vraie concession, des routes logiques et des ouvertures vertes dans une ville moins serrée.

La rocade relie les deux extrémités de la ville. Doublon ouest supprimé, raccord côté résidentiel, passages piétons dégagés. Six nouveaux espaces verts. Le contrôle dans Atelier en 1080p vérifie les 47 emprises, le circuit, la visite à pied depuis la chaussée entre les quatre voitures de Véla jusqu’au bureau puis retour, le guidage sur sept pages et les accès au studio. Vérification des tracés vers 18 nouveaux repères depuis le parc. Le joueur n'a pas encore testé ces modifications. La photo de référence est celle du concessionnaire.

## Boutiques, quartiers et plans · 21 décembre, 2 h 46

D102–105. Décorative est accessible par le centre de sa vitrine, avec le vendeur au fond. Le dernier achat est possible si le catalogue était ouvert à 22 h. Chaque joueur conserve sa sortie jusqu’à ce qu’il ait franchi le seuil. F-Market conserve les cinq essentiels. Les produits d’épicerie habillent les rayons. La Poste et la police sont des vitrines. La halle des taxis est traversable. L’activité se reconnaît au damier et aux voitures. Les toits des taxis conservent leur petit signal.

Le modèle de lampadaire de 45 × 160 × 45 cm est éditable dans `Art/Modeles/Lampadaire.blend`. Sa génération est dans `Tools/Modeles/Lampadaire.py`. L’export partagé par les vignettes, les mains et le studio est dans `Assets/StreamingAssets`. CompilerAtelier copie cet export dans le lecteur. Le jeu garde le modèle procédural de secours. Les lumières du mobilier sont liées au placement réel, avec six appareils proches au maximum. Garder les essais sur profil temporaire.

Le radar tourne avec le joueur, le nord reste fixe sur les deux plans. P ouvre la carte avec 21 adresses. Utiliser la molette, glisser, choisir une icône ou une ligne. Le bouton Carte du téléphone fait de même. Échap revient à l’écran précédent. Cliquer sur une rue trace un itinéraire vers un repère violet. Le point rejoint la voie accessible la plus proche. Le radar et le téléphone reprennent le même trajet.

Les 22 logements associent sept matières, quatre types de toiture et cinq familles de baies. Plus de couleurs dans le rendu Heure bleue, avec intérieur nocturne préservé. Examiner une référence visuelle avant chaque nouvelle famille. Pour la matière et les couleurs, voir [Le Croisic](https://www.campinglapierrelongue.com/la-region/activites-aux-alentours.htm), [Lisbonne](https://www.secretplaces.pt/portugal/regiao-de-lisboa/lisboa/selecao-boutique-hotel-casas-de-ferias) et [brique et métal](https://www.ateliertmf.com/logrments/project-one-gpzf3). Pour les intérieurs, [Alzire](https://alzire-boutique.com/) et [commerce de proximité](https://fr.mappy.com/poi/5c6a8b590351d129630578df). Pour les abris, [gare Saint-Jean](https://www.mobalink.fr/place/boutique-tbm-gare-saint-jean-mZwq9Z2vsA). Pour la cartographie, [GPS de nuit](https://www.tramsoft.ch/gps/garmin_gpsmap276cx_en.html). Références de travail uniquement.

Contrôles à 2 h 47. Atelier en 1920 × 1080, 919 m avec la capsule du joueur, sortie guidée des halls, grand plan, sélection et zoom, deux achats, horaires et allées, contrôle avant/après déplacement et retrait des sources, reprise de la sauvegarde, parcours studio puis quatre joueurs sur un PC. Vérifier les balises RUA_VILLE_OK, RUA_HALLS_OK, RUA_STORES_OK, RUA_LIGHTS_OK, RUA_STATION_OK et les quatre journaux coop-4. Le premier rendu de la minicarte débordait sur les quêtes, correction contrôlée à plusieurs orientations. Galerie de 121 vues et trois exports du plan vérifiés. La grande carte et les maisons n’ont pas encore fait l’objet d’un test utilisateur.

## Salles, jardins et repère libre · 21 décembre, 3 h

Suite de D103–105. Chez Alma, la terrasse laisse passer les clients entre les deux guéridons. Comptoir pâtissier et salon de thé à l’intérieur. À La Rotonde, banquettes, six tables et comptoir en zinc. Les deux personnes en tablier animent les lieux de 7 h à 22 h. Visite libre, sans vente ni dialogue. Le guidage de sortie évite les tables et les comptoirs. Huit espaces verts reçoivent des agapanthes, fleurs corail et graminées.

Le clic sur le plan P recalcule le parcours depuis les deux extrémités du tronçon sélectionné. Repère local à la session, avec le même point d’arrivée sur les trois cartes. La revue a repéré un potelet sur un accès ouest du parc et une voiture trop près du chemin de la gare. Raccord décalé de 62 cm et véhicule reculé de 22 cm. Un contrôle systématique de la capsule sur le réseau a révélé cinq passages supplémentaires à dégager. Les itinéraires longent désormais les arbres et le buisson du canal. Le break du Silo a changé de place. Devant F-Market, le décalage du réverbère bloquait les passants. On a donc supprimé ce réverbère pour préserver les deux sens de marche. La navigation utilise les emplacements des voitures de rue.

Références de terrain pour [la terrasse](https://www.privateaser.com/lieu/7005-le-petit-cafe), [la boulangerie](https://www.justacote.com/toulouse-31300/boulangerie-patisserie/maison-serres-102660.htm), [le zinc](https://lefooding.com/en/restaurants/a-la-renaissance), [la salle](https://chezgermaineparis.fr/en/gallery) et [le service](https://www.tripadvisor.co.uk/Restaurant_Review-g187147-d719173-Reviews-Le_Nemrod-Paris_Ile_de_France.html). [Jardin de Lisbonne](https://getlisbon.com/discovering/principe-real-garden-lisbon/), [massifs d’Augy](https://www.augy89.com/galerie-photos/augy-yonne-galerie-photo) et [exemple de repère de navigation](https://map.yahoo.co.jp/blog/archives/20170519_carnavi_guide0203.html).

Contrôles à 3 h 05 dans Atelier, 1920 × 1080. Les 133 segments du réseau passent le contrôle de capsule de 28 cm de rayon. Circuit de 919 m, deux salles, présence du personnel puis départ de nuit, repère proche puis lointain, commerces, lumières et studio vérifiés. Rechercher RUA_LANES, RUA_CAFES_OK, RUA_PIN_OK, RUA_VILLE_OK et RUA_STATION_OK dans Logs. Les quatre journaux coop-4 contiennent RUA_NET_OK sur un seul PC. Les raccords depuis chaque position libre et les essais sur des PC distincts restent à éprouver. Galerie hors ligne passée à 138 captures en 1080p, contrôle dans le navigateur et exports du plan en JSON, SVG et PNG réussis.

## Agences, murs sur cour et lumière · 21 décembre, 3 h 24

D103–105. L’agence immobilière se trouve au nord du jardin. Elle présente 16 annonces, une maquette et deux bureaux. Le centre d’emploi se trouve à l’ouest. Six sièges, borne de tickets, dix fiches, trois postes et cadran entraîné par les minutes du monde. Les personnes à l’accueil sont présentes de 7 h à 22 h. Les deux salles sont en visite libre, les annonces restent décoratives. L’embauche, la consultation des CV et les transactions immobilières sont toujours à concevoir avec Tiago.

Sur la carte et le téléphone, les deux visites ont un guidage jusqu’au seuil, puis depuis le mobilier pour repartir. La revue a trouvé un passage sans guidage derrière la maquette. Le contrôle systématique a identifié deux poches près des pots et un recoin entre les sièges et la vitrine. Relais et dégagements corrigés. Le lecteur teste 462 positions dans l’agence et 621 au centre d’emploi. Aucun accès manquant sur cette grille. Des trajets sont aussi parcourus avec le contrôleur du joueur. Au marché, trois faces reçoivent baies dépolies, treille ou équipements de service. Les murs au sud et à l’est de l’annexe de la gare reprennent les ouvertures en arc des ateliers du nord de la France.

Le studio réserve ses projecteurs à six luminaires proches. Au-delà de six, le remplacement s’effectue avec une baisse puis une remontée d’intensité de 120 ms chacune. Une lampe retirée cesse immédiatement d’éclairer. Dans le monde de test en mémoire, neuf lampadaires permettent de mesurer les positions et intensités des composants Unity, l’inversion de priorité, l’extinction à distance, la reprise pendant le fondu et la réutilisation des sources. Le test en jeu avec achat, sauvegarde et déplacement porte toujours sur le lampadaire et le néon.

Références visuelles de [vitrines à Annecy](https://www.impression-banderoles-enseignes.com/la-signaletique/habillage-vitrine-annecy-haute-savoie-74.html), [bureaux à Levallois](https://www.seloger.com/professionnels/agences-immobilieres/levallois-perret-92300/agence-630311/), [accueil France Travail](https://groupe-adc.fr/reference/fourniture-et-fabrication-de-mobiliers-front-office-pour-france-travail/), [claustra de La Rochelle](https://www.alterlab.fr/athome), [façade végétalisée à Baden](https://www.meinbezirk.at/baden/c-wirtschaft/fassadenbegruenung-wird-zu-exklusivem-bier_a6041337), [ateliers de Tourcoing](https://beal-blanckaert.com/projets/780-to14/) et [site Roussel](https://www.caue-observatoire.fr/ouvrage/site-roussel-roubaix-59/).

Contrôles de 3 h 24. Atelier en 1920 × 1080, 919 m parcourus, 133 liaisons contrôlées. Balises RUA_OFFICES_OK, RUA_LIGHT_BUDGET_OK, RUA_VILLE_OK et RUA_STATION_OK, puis RUA_NET_OK dans les quatre journaux du salon sur un seul PC. Le premier cadrage a montré un auvent coupant le mot Emploi. Inscription décalée et visibilité revue sur les captures finales de jour et de nuit. Galerie de 149 vues et exports PNG, SVG et JSON revérifiés. Aucun essai à plusieurs PC.

## Services du quartier, carte et éclairage · 21 décembre, 3 h 46

D103–105. Le bureau de poste au nord du parc, en (24, 26), possède un auvent, un automate, des casiers, un guichet et un espace de tri. La quincaillerie à l’ouest, en (−62, −6), se reconnaît à sa clé orange. Les deux vitrines encadrent une entrée dégagée, avec établis, perceuses, touret, compresseur et peintures. Les deux adresses se visitent librement. Accueil de 7 h à 22 h. Aucun tarif, envoi de colis ni achat de matériel ajouté. La revue a conduit à resserrer le cache du guidage et à ajouter un point de passage devant les rayons.

Le radar montre jusqu’à trois accès proches dans son champ, en plus du trajet actif. La grande carte P accepte aussi un clic sur le bâtiment entier. Le survol met en évidence sa surface et indique le même statut que le téléphone. Le symbole d’entrée reste prioritaire sur le toit voisin. Le test clique sur le toit de la poste, déplace deux fois un repère libre, choisit la station de taxis et zoome, puis sélectionne la concession dans la liste.

Avec deux profils locaux après transfert de la copie à P2, P1 achète le lampadaire chez F-Market et le néon chez Décorative. Le test passe par les deux paniers et déplace directement les personnages entre les lieux. Les deux clients vérifient les soldes, les objets dans le sac sans émission, la pose et les positions des trois sources actives. P2 quitte puis recharge et contrôle à nouveau les positions et les sources. La sauvegarde d’origine de P1 garde ses soldes et son inventaire. Les fenêtres réseau masquées ne permettaient pas une lecture fiable des pixels. La comparaison visuelle se fait donc séparément en solo après rechargement, à caméra fixe. Les modèles et leurs ampoules restent à l’écran pendant qu’on coupe les sources d’un seul appareil à la fois. Sur 2 073 600 pixels, 1 120 337 s’assombrissent de plus de 30 unités RVB cumulées sans le lampadaire et 234 879 sans le néon. Aucune mesure d’éclairement physique, aucun essai entre deux PC.

Références consultées avant fabrication des modèles et adaptation du plan, [accueil postal](https://www.lapostegroupe.com/fr/actualite/transformation-digitale-et-modernisation-du-reseau-la-poste-se-met-au-service-de-la-satisfaction-client), [La Poste Immobilier](https://laposteimmobilier.fr/expertises/nos-realisations), [Trenois Decamps](https://www.trenois.com/nos-agences/Aigueblanche-AIG), [Prolians Meaux](https://magasin.prolians.fr/prolians-ile-de-france-meaux-magasin-398), [plans de ville](https://cartographe-legoff.com/plans-de-ville-touristiques).

Contrôles sur le lecteur Atelier. 919 m à pied, 133 liaisons sans obstacle et 2 143 points de départ pour sortir des quatre services, dont 494 à la poste et 566 dans la quincaillerie. Ville et surfaces validées en 1 280 × 720, 1 920 × 1 080 et 2 560 × 1 080. Captures de la carte relues dans les trois formats. Gare en 1080p. RUA_DUO_BASKET_OK et RUA_DUO_LIGHTS_OK sur les deux profils, RUA_DUO_RELOAD_OK chez P2, RUA_NET_OK sur les six journaux des groupes de quatre puis de deux. Preuves dans `Logs/Services-20261221-0344`. [Galerie locale](../Builds/RUA%20-%20Visite.html) de 165 vues contrôlée, plan de ville et exports PNG, SVG et JSON revérifiés.

## Suite du chantier

Priorité à la variété des autres rez-de-chaussée et abords, aux végétaux, au mobilier urbain, à la lisibilité des places et à l’échelle des rues. Vérifier en vue joueur les zones encore répétitives ou vides. Poursuivre les objets portés et les modèles d’atelier. Prochaines adresses à étudier après références réelles, garage et Serres du Canal. Rendre les intérieurs accessibles depuis le trottoir puis vérifier les sorties du guidage. Prévoir aussi un essai de déplacement et de retrait de luminaires à deux. Conserver le plan manuel séparé. Les prix et règles à arbitrer restent ouverts. Ne pas écraser les exports personnels de Tiago ni lancer de test pendant sa partie.
