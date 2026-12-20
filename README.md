# RUA · Quartier des quais

Base jouable locale du Projet Unity Steam de Tiago. RUA et Cais do Sol sont des noms de travail. Les noms, les prix, la dotation de 100 $ et la direction artistique restent à éprouver en jeu. Aucun compte Steam requis pour cet essai.

## Lancer la version Windows

Ouvre `Builds/Windows/RUA.exe` et choisis **Nouvelle partie**. En cas de partie existante, utilise **Continuer** ou **Mes mondes** pour en créer une autre. Les données de jeu sont distinctes des essais automatisés. Garde les fichiers du dossier Windows ensemble.

### Parcours conseillé

1. Tu as les clés. Avance vers la porte du 12 et appuie sur **F**. Une seule ouverture débloque le logement. Entre et tourne à droite vers la table ronde.
2. Crée une organisation, donne-lui un nom et choisis son emblème. Dépose 5 $ pour voir l’argent sur la table. **T** permet de s’asseoir et de se relever près de la table.
3. Traverse la rue vers F-Market et parle au vendeur entre 7 h et 22 h. Achète une étagère et une caisse, à emporter. Pour une livraison, retire ton achat en carton près de ta porte.
4. De retour chez toi, va dans la pièce libre à gauche de l’entrée. Sélectionne l’étagère avec la molette. Clique pour prévisualiser et clique de nouveau pour poser quand l’aperçu est vert. Oriente la caisse vers une tablette et pose-la. Vise l’objet et appuie sur **F** pour le récupérer. Vide l’étagère avant de la reprendre.
5. Dès 22 h, dors dans la chambre pour te réveiller à 7 h. **F8** permet à l’hôte de passer directement à 22 h dans cette version d’essai. Sur une partie à plusieurs, il faut deux dormeurs.
6. Sauvegarde avec **F6**, retourne au menu par **Échap** et continue ta partie. Contrôle l’argent, l’accès, le mobilier et le contenu de l’étagère.

| Commandes | Action |
| --- | --- |
| ZQSD ou WASD, souris | Marche et regard |
| Maj, Espace, Ctrl | Course, saut, accroupissement |
| F ou E | Interaction |
| F5 | Vue subjective, de dos puis de face |
| Tab ou I | Sac de 27 cases et barre de 9 cases |
| 1–9 ou molette | Choix d’objet |
| Clic gauche, clic droit | Placer, annuler |
| R, Maj + R, G | Rotation, rotation fine, grille |
| M, F1, Échap | Mobile, aide, pause et options |

## Coopération sur un ordinateur

Une instance représente un joueur. L’hôte choisit **Échap → Coopération locale → Ouvrir la session**. Lance une autre instance du même exécutable et choisis **Rejoindre en local** avec un profil différent. Le transport de test utilise seulement la boucle locale du PC. Quatre profils sont prévus, sans invitation Steam, accès Internet ou réseau local externe. Les profils de test P1 à P4 ne sont pas des comptes authentifiés.

Chaque profil garde son inventaire et ses espèces dans ce monde. Un invité commence à zéro et peut retirer les fonds déposés par l’hôte, sauf restriction à la table. Quand l’hôte quitte la partie, la session ferme. Les deux fenêtres doivent rester ouvertes. Le temps continue dans les menus de coopération.

## Sauvegarde

Dans **Mes mondes**, choisis un profil local avant d’ouvrir une copie. Exporter remplace le fichier d’échange `Transfert.json`. Importer crée une copie dans un emplacement libre et conserve le propriétaire d’origine. Le bouton Dossier ouvre les données du jeu. Pour tester un changement d’hôte, crée une copie avec un deuxième membre déjà enregistré puis ouvre cette copie avec son profil.

## Projet

L’éditeur utilisé est Unity 6000.6.12f1, URP 17.6.0. Ouvrir cette racine et la scène `Assets/Scenes/Quai.unity`. Le quartier est généré à l’entrée en mode lecture. Scripts et géométrie sont originaux. Les réglages de rendu proviennent du modèle URP installé avec l’éditeur.

- `Tools/Build.ps1 -Mode Windows` prépare les ressources, vérifie la simulation et compile le lecteur.
- `Tools/Verify.ps1 Visual` contrôle le parcours et génère des images dans Logs/Captures.
- `Tools/Verify.ps1 Coop` lance les deux processus de test avec des données temporaires.
- `AGENTS.md` centralise les consignes et les rôles. Le prompt de travail est dans `Docs/MISSION.md`.

Cette tranche ne livre pas la campagne, les cinq commerces complets, la circulation, les systèmes de police ou les missions des autres branches. Le prototype de connexion locale et les silhouettes de passants ne valident pas encore les fonctions Steam et les routines prévues à terme.
