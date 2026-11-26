# Patch Room — notes pour Claude

Jeu Unity 6.6 (6000.6.9f1, URP, Input System) : simulateur d'analyste en cybersécurité à la première personne.
Le joueur (Oussama) parle darija / français : répondre en darija ou français, explications simples.

## Règles
- Pas de contrôle de l'ordinateur (souris / clavier) : uniquement des fichiers.
- Ne pas "tester" en jouant : vérifier par la compilation et par la lecture du code.
- Petites étapes, code propre et commenté en français.

## Architecture
- Tout est construit par code au démarrage : `Assets/_Project/Scripts/Core/MVP0Game.cs` (Awake).
  Géométrie = primitives Unity, textures procédurales (`Core/ProceduralTextures.cs`, `Core/CityTextures.cs`),
  icônes dessinées (`Core/IconFactory.cs`).
- Interface en IMGUI : `UIButton.Draw`, `UIScroll`. Profondeurs : PauseMenu -20, overlays -12, interaction -10,
  panier -9, téléphone -5, PC 0. Toujours remettre `GUI.color = Color.white` et `GUI.enabled = true`.
- Traductions : clé = texte français. `Loc.T/F` (texte mis en forme pour l'affichage), `Loc.Raw/R` (brut).
  `ShowMessage` et `Notify` reçoivent du Raw/R (sinon l'arabe est mis en forme deux fois).
  Le tableau `Core/LocTable.cs` est généré : ajouter les entrées EN/ES/AR pour chaque nouveau texte.
- Missions : JSON dans `Assets/_Project/Data/Resources/Missions` (mission_001..010) + `MissionGenerator`.
- Dossiers : Core, Computer, Terminal, Missions, Interaction, Life, Phone, Player, World (rue, supermarché).
- Build local : créer `Builds/build.request` → `Assets/_Project/Editor/BuildGame.cs` construit `Builds/PatchRoom/PatchRoom.exe`
  dès que Unity a fini de compiler. Build cloud : `.github/workflows/build.yml` (GameCI).

## Travail depuis le cloud
- Faire les modifications sur une branche, ouvrir une Pull Request, Oussama la fusionne.
- Le workflow "Build Windows" compile le projet et fournit le .exe dans les artefacts (s'il a la licence Unity).
