# RUA · Le centre et son jardin

[Visite en images](Builds/Apercu-20261220-205609.html) · [Contrôles et limites](Docs/BILAN.md)

Base jouable locale du Projet Unity Steam de Tiago. RUA et Cais do Sol sont des noms de travail. Les noms, les prix, la dotation de 100 $ et la direction artistique restent à éprouver en jeu. Aucun compte Steam requis pour cet essai.

## Lancer la version Windows

Sur ce PC, ouvre **Jouer à RUA** à la racine du projet ou `Builds/Windows/RUA.exe` et choisis **Nouvelle partie**. En cas de partie existante, utilise **Continuer** ou **Mes mondes** pour en créer une autre. Les données de jeu sont distinctes des essais automatisés. Garde les fichiers du dossier Windows ensemble.

### Autour du jardin

À la porte du 12, tourne-toi vers la fontaine. Le jardin est au centre du quartier. Traverse-le pour aller chez **Décorative**, repérable au néon turquoise et rose. La boutique propose cinq décorations à retirer ou à faire livrer. F-Market reste le magasin des meubles essentiels. Les deux vendeurs travaillent de 7 h à 22 h. **M** permet de choisir une destination.

À la table, une fois ton organisation créée, ouvre **Rénover l’appartement**. Alterne entre **Salon**, **Chambre** et **Pièce libre**. Les cinq réglages ont cinq choix chacun et s’appliquent à l’ensemble du logement. Le bouton **Appliquer au logement** confirme l’aperçu pour tous. **Échap** l’annule. Les modifications sont gratuites pour cet essai et demandent le droit Mobilier.

### Parcours conseillé

1. Tu as les clés. Avance vers la porte du 12 et appuie sur **F**. Une seule ouverture débloque le logement. Entre et tourne à droite vers la table ronde.
2. Crée une organisation, donne-lui un nom et dessine son emblème. Le bouton **+** ajoute un calque. Fais glisser la forme, règle sa taille, sa rotation et son opacité. Dépose 5 $ pour voir l’argent sur la table. Ferme le panneau avec **Échap**. Près de la table, **T** permet de s’asseoir ou de se relever. Près du lit, approche-toi des deux vêtements au mur pour changer de tenue.
3. Avec **M**, repère F-Market sur la carte ou parcours le catalogue. Rejoins le magasin et parle au vendeur entre 7 h et 22 h. Achète une étagère et une caisse, à emporter. Pour une livraison, retire ton achat en carton près de ta porte.
4. De retour chez toi, va dans la pièce libre à gauche de l’entrée. Sélectionne l’étagère avec la molette. Clique pour prévisualiser et clique de nouveau pour poser quand l’aperçu est vert. Le trait vert délimite la zone où tu peux aménager. Oriente la caisse vers une tablette et pose-la. Vise une caisse et appuie sur **E** pour la reprendre. Vise les montants de l’étagère puis utilise **E** pour ouvrir ses huit emplacements. Clique sur **Déplacer** pour déplacer le meuble avec ses caisses. Tu peux aussi fermer le panneau avec **Échap** et appuyer sur **R** en visant l’étagère. Pour la remettre dans ton sac, vide-la d’abord.
5. Dès 22 h, dors dans la chambre pour te réveiller à 7 h. **F8** permet à l’hôte de passer directement à 22 h dans cette version d’essai. Sur une partie à plusieurs, il faut deux dormeurs.
6. Sauvegarde avec **F6**, retourne au menu par **Échap** et continue ta partie. Contrôle l’argent, l’accès, le mobilier et le contenu de l’étagère.

| Commandes | Action |
| --- | --- |
| ZQSD ou WASD, souris | Marche et regard |
| Maj, Espace, Ctrl | Course, saut, accroupissement |
| E ou F, T | Interagir, s’asseoir à la table ou se relever |
| F5 | Vue subjective, de dos puis de face |
| Tab ou I | Sac de 27 cases et barre de 9 cases |
| 1–9 ou molette | Choix d’objet |
| Clic gauche, clic droit | Placer, annuler |
| R sur une étagère | Déplacer le meuble et ses caisses |
| R, Maj + R, G pendant la pose | Rotation, rotation fine, grille |
| M, F1, Échap | Mobile, aide, pause et options |

Le mobile regroupe plan du quartier, quêtes de découverte, messages, contacts et catalogue. La carte situe le jardin et permet de rejoindre les trois adresses. Le guidage s’arrête automatiquement une fois à destination. Les options enregistrent champ de vision, sensibilité, volume, niveau graphique, limite d’images par seconde, repères, affichage, mouvements de caméra et axe vertical.

## Coopération sur un ordinateur

Une instance représente un joueur. L’hôte choisit **Échap → Coopération locale → Ouvrir la session**. Lance une autre instance du même exécutable et choisis **Rejoindre en local** avec un profil différent. Le transport de test utilise seulement la boucle locale du PC. Quatre profils sont prévus, sans invitation Steam, accès Internet ou réseau local externe. Les profils de test P1 à P4 ne sont pas des comptes authentifiés.

Chaque profil garde son inventaire et ses espèces dans ce monde. Un invité commence à zéro et peut retirer les fonds déposés par l’hôte, sauf restriction à la table. Dans **Membres et accès**, le patron règle séparément les retraits, l’aménagement et la modification de l’identité. Quand l’hôte quitte la partie, la session ferme. Une fenêtre par joueur doit rester ouverte. Le temps continue dans les menus de coopération.

## Sauvegarde

Les cinq emplacements actifs et leurs copies de secours sont dans `%USERPROFILE%\AppData\LocalLow\Tiago\Rua - Atelier\Mondes`. Dans **Mes mondes**, choisis un profil local avant d’ouvrir une copie. Exporter remplace le fichier d’échange `Transfert.json`. Importer crée une copie dans un emplacement libre et conserve le propriétaire d’origine. Le bouton Dossier ouvre les données du jeu. Pour tester un changement d’hôte, crée une copie avec un deuxième membre déjà enregistré puis ouvre cette copie avec son profil.

Si les cinq emplacements sont pris, ouvre **Mes mondes → Archiver** et confirme le monde à mettre de côté. Dans **Archives → Restaurer**, tu peux en récupérer une copie sur une place libre. L’original reste conservé. Ferme d’abord toute autre partie sur ce monde. Si le menu indique une récupération, ouvre le monde et vérifie son contenu avant de l’archiver.

## Projet

L’éditeur utilisé est Unity 6000.6.12f1, URP 17.6.0. Ouvrir cette racine et la scène `Assets/Scenes/Quai.unity`. Le quartier est généré à l’entrée en mode lecture. Tiago a fourni le logo de F-Market. Le JPEG original est dans `Assets/Resources/FMarket.jpg`. Le jeu interprète le blanc comme transparent et applique une teinte or au motif. Scripts et géométrie sont originaux. Les réglages de rendu proviennent du modèle URP installé avec l’éditeur.

- `Tools/Build.ps1 -Mode Windows` prépare les ressources, vérifie la simulation et compile le lecteur.
- `Tools/Verify.ps1 Visual` contrôle le parcours et génère des images dans Logs/Captures.
- `Tools/Verify.ps1 Coop -Players 4` vérifie la coopération et le transfert de monde sur cette machine.
- `Tools/Tests.ps1 -Mode EditMode` et `Tools/Tests.ps1 -Mode PlayMode` lancent les suites Unity.
- `Tools/Qualify.ps1 -ScreenMatrix` relance les tests, la compilation, le parcours sur plusieurs résolutions, la coopération et les mesures de rendu. Les détails et les durées sont dans `Docs/CONTROLES.md`.
- Les dix maquettes de Tiago sont référencées dans la note Obsidian « Interface ». Le lecteur inclut les graisses 400, 600 et 700 d’[Inter 4.1](https://github.com/rsms/inter/releases/tag/v4.1) et la [licence du projet Inter](Docs/Inter-LICENSE.txt).
- `AGENTS.md` centralise les consignes et les rôles. Le prompt de travail est dans `Docs/MISSION.md`.

La banque, les appels à Pablo et les applications économiques du siège attendent la suite de la conception. Les quatre rues annoncent les futurs quartiers. Les façades de la rue festive ne sont pas ouvertes. La campagne, les autres commerces, la circulation, la police et les autres branches restent hors de cette tranche. Le prototype de connexion locale et les silhouettes de passants ne valident pas encore les fonctions Steam et les routines prévues à terme.
