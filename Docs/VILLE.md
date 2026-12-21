# RUA · Refonte du 21 décembre 2026

Échéance fixée par Tiago au 21 décembre à 7 h en Suisse (06 h UTC). Voir D94–99 dans Obsidian. Préserver les versions Windows et Preview. Le nouveau lecteur est dans `Builds/Atelier/RUA.exe`, répertoire de données `Mondes-Ville`. Format 2 pour la nouvelle gare, 1 pour la fixture historique sans gare. Pas de migration silencieuse. Tests en profil temporaire. L’éditeur Unity attend toujours une licence active. Le code est compilé avec Roslyn dans une copie du lecteur Windows déjà construit.

## Nouveau monde

Au jardin, suivre le passage de la gare. L’escalier se prend depuis la rue, à droite du hangar. Ouvrir la porte sur le palier à 4,20 m. Studio de 96 m², plan 4:3, lit spartiate, table au centre et cinq finitions. F-Market vend les essentiels et Décorative les objets de décoration. Les autres adresses sont pour l’instant des extérieurs. La vitrine des Serres du Canal expose des modèles du jeu.

F9 change l’interface. Maj + F9 revient en arrière. F7 garde son rôle de comparaison de l’ambiance. Le test propose Signal (noir translucide et lime), Acier (viseurs cyan et index), Carbone (soulignement et orange), Minuit (ivoire et arrondis) et Transit (biais rouge). Les choix restent locaux. Le sac comporte neuf cases et neuf poches. Les grands meubles prennent deux places. L’armure et les deux armes sont des emplacements visuels en attente du système d’équipement.

## Sources visuelles

Références fournies par Tiago et repérage de [Rob Run](https://store.steampowered.com/app/4262460/ROB_RUN/), [son interface d’inventaire](https://robrunmap.wiki/guides/quick-transfer-inventory-controls/) et [Schedule I](https://store.steampowered.com/app/3164500/Schedule_I/). Conserver la lecture immédiate de la sélection, le contraste du verre fumé et la légèreté des cases. Les modèles, textures, contrôles et panneaux de RUA sont originaux.

## Suivi

- 1 h 22. Premier passage de la gare en solo. Montée en course à 30, 60 et 120 Hz, sauvegarde et reprise du monde.
- 1 h 51. Journée accélérée à quatre sur un seul PC, 24 lectures, 4 exports, 6 déplacements d’étagère et retour d’un invité. Voir `Logs/Endurance-20261221-015111`.
- 1 h 57. Avant la dernière retouche des boutons et des mains des invités, `Logs/Controle-20261221-015149` couvre les parcours ville et studio en 1280 × 720, 1280 × 960, 2560 × 1080 et 1920 × 1080, les groupes de 2, 3 et 4 et 11 points de mesure. Entre 89,9 et 90 images/s en moyenne par scène sur la RTX 4070 de ce PC en 1080p avec limite à 90. Résultats locaux uniquement.
- 1 h 59. Atelier recompilé. Les contrôles ville et gare sont passés en 1080p. L’hôte voit la caisse de l’invité, puis sa main libre, à 2, 3 et 4 joueurs sur ce PC. Marqueurs RUA_HAND_COOP_OK dans Logs/coop-*-p1.log. Les 77 vues dont 35 comparaisons d’interface ont été décodées avec Edge, navigation et formats de 320 à 1920 px vérifiés. Ouvrir [la visite](<../Builds/RUA - Visite.html>) ou [le plan](<../Builds/Plan de RUA - Ville.html>).

Le plan de travail couvre 184 × 144 m. Les 47 parcelles de CityPlan ont un contrôle de chevauchement et le joueur parcourt un circuit de 904 m. La végétation est produite dans le jeu. Les modèles de plantation sont exposés aux Serres. La production et le combat ne sont pas simulés ici. Les 24 parcours piétons sont une première population. Le plan déplaçable propose des exports et conserve les modifications dans le navigateur. Les retouches du plan ne sont pas appliquées automatiquement au jeu.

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

## Suite de la nuit

En priorité, rendre les destinations reconnaissables de près, avec des vitrines et modèles distincts pour le concessionnaire, le garage, les services et les commerces spécialisés. Enrichir les silhouettes propres à chaque quartier, travailler les plantations et la patine des intérieurs. Faciliter le guidage depuis le parc, différencier les points ouverts et les façades. Vérifier les objets en main dans les trois vues. Garder la direction graphique réversible et vérifier si Tiago a joint sa nouvelle référence de bâtiment. Distinguer les modèles de démonstration des mécaniques encore en attente.
