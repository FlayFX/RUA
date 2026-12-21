# RUA à deux

[État des 40 systèmes](EtatSystemes.md) · [Version Windows privée](https://github.com/FlayFX/RUA/releases/tag/atelier-2026.12.21-serres) · [Rôles des IA](../AGENTS.md)

## Premier essai sous Windows 64 bits

Après avoir accepté l’invitation avec ton compte GitHub, télécharge **RUA-Atelier-Windows-x64.zip** dans les fichiers de la version privée. Les archives « Source code » contiennent les sources Unity. Pour jouer, il faut le ZIP Windows. Décompresse-le entièrement dans un nouveau dossier puis ouvre **RUA.exe** en laissant les dossiers voisins en place. La version partagée fonctionne sans éditeur Unity.

Avec Git et GitHub CLI déjà installés, tu peux aussi récupérer le code et lancer le jeu dans PowerShell. En cas de connexion nécessaire, utilise `gh auth login --web` sur ta machine.

```powershell
gh auth status
gh repo clone FlayFX/RUA
Set-Location RUA
.\Tools\Jouer.ps1
```

Le script récupère la version **atelier-2026.12.21-serres** dans `Builds/Partage` et vérifie l’empreinte du ZIP puis les fichiers extraits. Il accepte `-Archive "chemin complet du ZIP"` pour un téléchargement manuel, `-Verifier` pour contrôler sans jouer ou `-Essai` pour le profil séparé du toit et du fût. Si les scripts sont bloqués, ouvre directement le jeu décompressé. L’empreinte SHA-256 du ZIP est `49e901b5475f3940fe44572a81136824e58b4fd92b00a73a0f166d8e7f227c93`.

**Pour essayer la ville**, crée une partie, pars du parc et consulte la carte avec **P**. Au studio 12, monte par l’escalier extérieur. Utilise **E** pour interagir, **Tab** pour le sac et **M** pour le téléphone. Aux Serres du Canal, le catalogue s’ouvre au centre de la caisse entre 7 h et 22 h. Pour essayer le toit et la bassine, quitte le jeu et lance `RUA.exe -ruaVrac` depuis le dossier extrait. Les sauvegardes de ce mode sont séparées. Chaque développeur garde ses parties locales. La coopération en jeu a été testée sur un seul ordinateur.

## Brancher ton IA

Pour un assistant qui lit le dépôt, **AGENTS.md** suffit. Claude Code y est renvoyé par **CLAUDE.md**. Les rôles, missions et procédures sont communs. Aucune donnée de connexion ni copie du coffre privé n’est nécessaire.

Pour les raccourcis Codex et Claude Code, utilise Python 3.11 ou plus récent depuis le dossier définitif du dépôt. Inspecte d’abord [l’installateur](../Tools/InstallTeam.py). Il génère des fichiers de renvoi sous les dossiers personnels `.codex` et `.claude`. Il s’arrête sur un fichier personnalisé incompatible. Garde-le intact et utilise les rôles du document en cas de conflit.

```powershell
py -3 --version
py -3 Tools/InstallTeam.py
py -3 Tools/InstallTeam.py --check
```

Le contrôle doit trouver **19 rôles et 3 compétences** par outil. Rouvre ton assistant pour que les nouveaux fichiers soient pris en compte. Chaque personne utilise son propre compte et choisit son modèle. Aucun échange automatique de conversations entre IA.

## Quand vous commencez à coder

1. Tiago et son binôme choisissent un sujet chacun. Pour chaque tâche, écrivez dans l’issue ou la demande de fusion le responsable, le résultat attendu et les fichiers réservés. Un seul responsable à la fois par scène, prefab, système de sauvegarde ou fichier commun.
2. Sur une copie propre, pars de la dernière branche principale. Remplace `pseudo` et `sujet` par ton identifiant et ta tâche.
3. Ajoute les fichiers Unity avec leurs `.meta`, vérifie les changements et teste. Une demande de fusion explique les résultats et les limites à l’autre développeur. Tiago décide de l’intégration. Aucun envoi direct sur `main` dans ce processus.

```powershell
git status --short --branch
git fetch origin
git switch -c pseudo/sujet origin/main
```

Pour lancer les sources modifiées, ouvre **la racine du dépôt** avec Unity Hub, version **6000.6.12f1**, cible Windows. La scène est `Assets/Scenes/Quai.unity`. Pour une compilation neuve sur Windows avec l’éditeur fermé et activé, utilise `.\Tools\Build.ps1 -Mode Windows`, puis `.\Builds\Windows\RUA.exe`. Le script accepte `-Editor` pour un autre chemin de l’éditeur. La version partagée reste indépendante de ces modifications.

Les chemins vers `Builds`, `Logs`, les raccourcis et les galeries dans les anciens comptes rendus sont propres au PC des essais. Les caches Unity, les profils, les sauvegardes et les anciens exécutables restent hors Git.

## Message à donner à ton IA

Je rejoins Tiago sur RUA, son jeu Unity pour Windows. Aide-moi à installer le projet et à lancer le jeu sur mon PC. Le dépôt privé est https://github.com/FlayFX/RUA.

Utilise mon propre compte GitHub. Vérifie Git, GitHub CLI et l’accès à FlayFX/RUA. S’il faut accepter l’invitation ou me connecter, laisse-moi le faire dans mon navigateur. Aucun mot de passe ou jeton dans la conversation. Si tu ne peux pas agir sur mon PC, donne-moi les étapes à suivre.

Clone le dépôt dans un dossier neuf, ou vérifie l’origine et l’état de ma copie existante sans écraser mon travail. Lis AGENTS.md, CLAUDE.md, Docs/Equipe.md et Docs/EtatSystemes.md. Suis le guide pour installer les rôles et les compétences compatibles sur mon compte, sans remplacer de configuration existante. Vérifie le résultat. Si mon IA ne les prend pas en charge, utilise AGENTS.md directement.

Lance la version Windows privée via Tools/Jouer.ps1 après vérification de l’archive. Si nécessaire utilise le téléchargement manuel du guide. Laisse-moi au menu. Ne lance ni Unity ni une compilation pour ce premier essai. Ne modifie pas le jeu, les sauvegardes ou la branche principale. Ne publie rien. Indique la version lancée, le chemin local et les éventuels points bloquants. Pour la suite, attends notre répartition des tâches et travaille sur une branche dédiée.
