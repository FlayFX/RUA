# RUA · Du jardin au studio 12

**Essai local du 21 décembre 2026.** [Jouer à Preview](../Builds/Preview/RUA.exe) · [Visite avant et après](../Builds/Apercu-20261220-225951.html) · [Plan modifiable](../Builds/Plan%20de%20RUA.html) · [Plans à imprimer](../Builds/RUA%20-%20Plans.zip) · [Cinq rendus](../Builds/RUA-Styles.html)

Crée un **nouveau monde** dans Preview. Tu arrives au parc. Suis la ruelle vers la gare, longe le bus, déverrouille le 12 au fond du quai avec E ou F et monte. La gare est à une rue du jardin. Le bus reste à quai. Les anciennes parties conservent le logement de plain-pied et leurs meubles.

## À regarder en jeu

- Sous la charpente du studio de 48 m², le lit repose sur un cadre en acier. Le matelas mince s’affaisse sous une couverture rapiécée. Depuis la chaise, on distingue les rayures et la trace d’une tasse dans le bois.
- Les cinq finitions du logement se règlent à la table, avec cinq variantes chacune. Les deux commerces proposent dix objets. Les équipements du quai, les casiers et les objets récupérés portent des traces d’usage.
- Le bouton **Comparer** de la visite superpose l’ancienne et la nouvelle capture à cadrage identique. Vérification dans Chrome sur ordinateur et à 390 px de large, 29 vues disponibles dont 7 comparaisons. Le comparateur de rendus propose 42 captures, soit le rendu de référence et cinq essais sur sept cadrages.

## Contrôles du lecteur Preview

| Contrôle | Résultat |
| --- | --- |
| [Parcours Windows](../Logs/Controle-20261220-225951/resultats.json) | 264 captures générées, 66 par résolution en 1280 × 720, 1280 × 960, 1920 × 1080 et 2560 × 1080. Scénarios des anciens et des nouveaux mondes réussis. |
| [Studio](../Logs/Controle-20261220-225951/Visuel-1920x1080.log) | Porte verrouillée puis débloquée, montée et descente à 30, 60 et 120 Hz, collision du radiateur, séparation entre étages, sommeil, rénovation et reprise du mobilier. |
| [Montée en groupe](../Logs/Montee-20261221/) | Après la première passe, extension du test aux profils 3 et 4. Les 9 journaux des groupes de 2, 3 et 4 confirment les positions distinctes à l’étage et la fin de session. Le contrôle de portée déplace brièvement P2 sous le bureau avant la montée. |
| [Reprise et échange de monde](../Logs/Montee-20261221/coop-4-p2.log) | Retrait refusé depuis le quai, siège exclusif, achat unique, reconnexion, réveil à deux, import par P2 et droits du patron conservés. |
| [Mesure à 1080p](../Logs/Controle-20261220-225951/Performance.log) | RTX 4070 et Direct3D 12, de 89,8 à 90 images/s sur sept vues avec une limite de 90. L’image la plus longue du studio a pris 24,9 ms. Ces chiffres ne déterminent pas la configuration minimale. |

## Limites

Le code C# du jeu a été recompilé dans un lecteur Windows Unity existant. La licence de l’éditeur était indisponible. La reconstruction complète, les nouveaux shaders de menu et les suites EditMode et PlayMode restent à confirmer dans l’éditeur. La coopération vérifiée utilise plusieurs processus locaux sur un seul PC. Les invitations Steam et les essais entre PC restent ouverts. Les modifications du plan restent indépendantes de la sauvegarde.

---

## Historique · Le jardin et le 12 avant la gare

**Version locale du 20 décembre 2026** · Windows x64 · Unity 6000.6.12f1 · Révision du jeu `0c46400`

[Ouvrir le jeu](../Builds/Windows/RUA.exe) · [Visite du centre et comparaison des interfaces](../Builds/Apercu-20261220-205609.html) · [Guide des commandes](../README.md)

## À essayer

1. Ouvre la porte du 12 avec **E** ou **F** et regarde le jardin depuis le seuil. La fontaine marque le croisement. Avec **M**, tu peux choisir l’appartement, F-Market ou Décorative.
2. À la table ronde, donne un nom et un emblème à l’organisation. Essaie **Rénover l’appartement**. Passe du pétrole écaillé à la brique, puis des néons cyan et rose à l’ambre. Vérifie la chambre, applique ou annule. Près du lit, la patère ouvre le vestiaire. **F5** change la vue.
3. Entre 7 h et 22 h, achète une étagère et une caisse chez F-Market. Traverse le jardin pour choisir une déco au comptoir de Décorative. Aménage la pièce libre. Sauvegarde avec **F6**, quitte et reprends ta partie.
4. Pour découvrir la rue festive, utilise **F8** en tant qu’hôte. Ce raccourci de test avance l’heure à 22 h. Le lit permet ensuite de revenir au lendemain à 7 h.

[Le jardin](../Logs/Controle-20261220-205609/1280x720/53-jardin.png) · [Le soir](../Logs/Controle-20261220-205609/1280x720/62-crepuscule.png) · [Le club](../Logs/Controle-20261220-205609/1280x720/56-fete.png) · [Décorative](../Logs/Controle-20261220-205609/1280x720/54-decorative.png) · [Le logement](../Logs/Controle-20261220-205609/1280x720/51-renovation.png)

## Contrôles locaux

| Vérification | Résultat observé |
| --- | --- |
| [Compilation Windows](../Logs/Unity-Windows-20261220-205353.log) | 92 contrôles réussis, exécutable produit. |
| [Logique](../Logs/Tests-EditMode-20261220-205059.xml) | 60 tests réussis avant la dernière retouche des vitrines. Les tests de rénovation parcourent les 3 125 combinaisons de valeurs et contrôlent refus, accès, conflit et relecture. |
| [Jeu Unity](../Logs/Tests-PlayMode-20261220-205612.xml) | 7 tests réussis. Trajet à pied jusqu’à Décorative et pose des dix articles, dont le cactus corrigé. |
| [Parcours Windows](../Logs/Controle-20261220-205609/resultats.json) | 1 280 × 720, 1 280 × 960, 1 920 × 1 080 et 2 560 × 1 080. Achat, rénovation, rangement, erreurs d’écriture, restauration et reprise. |
| [Coopération](../Logs/Controle-20261220-205609/Coop-4-P2.log) | Parties à deux, trois et quatre sur le même PC, droits distincts, retour des invités et changement d’hôte grâce à une copie. |
| [Endurance accélérée](../Logs/Endurance-20261220-205657/resultats.json) | Six jours simulés à quatre. 144 relectures, 24 exports, 36 déplacements de caisse et six reconnexions. |
| [Mesure graphique](../Logs/Controle-20261220-205609/Performance.log) | RTX 4070, Direct3D 12 en 1080p, limite de 90 images/s. De 89,9 à 90,0 images/s en moyenne sur les cinq séquences courtes. |

Les 24 vues de la visite et de l’interface ont été contrôlées dans Chrome à 390 et 1 440 px de large. [Aperçu de la visite](../Logs/VisiteFinale.png).

Les essais longs à vitesse normale ont précédé le changement de ville. Leurs résultats concernent le parcours précédent. Les contrôles utilisent des mondes isolés. Les rapports et la visite en images restent sur ce PC.

## Ce qui reste ouvert

- Le parc, les deux commerces et le 12 forment la zone d’essai. Les rues annoncent les quartiers populaire, aisé, festif et résidentiel. Les îlots complets, l’entrée des bâtiments secondaires, les routines des habitants et la circulation restent à construire.
- Les noms RUA et Jardin des Tilleuls, les prix, les 100 $ de départ et les rénovations gratuites avec le droit Mobilier sont des choix d’essai. Le plafonnier et le plafond se règlent séparément. Enceinte et borne sont décoratives.
- La copie transférée garde le patron initial. Les invitations Steam entre ordinateurs, la configuration minimale, le rendu 4K, le confort et l’écoute restent à vérifier. Banque, appels narratifs et campagne sont hors de cette version.
- Les [rôles communs](../AGENTS.md) et le [prompt de travail](MISSION.md) restent dans le projet. Les deux outils disposent chacun de 19 profils et de trois compétences vérifiés. Les missions déléguées ont utilisé GPT-6.3 Astra en Ultra. Aucun appel à Opus. Le questionnaire reste en attente à partir de la suite de C6.
