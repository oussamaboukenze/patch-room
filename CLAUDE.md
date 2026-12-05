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
- Missions : JSON dans `Assets/_Project/Data/Resources/Missions` (mission_001..012) + `MissionGenerator`.
- Dossiers : Core, Computer, Terminal, Missions, Interaction, Life, Phone, Player, World (rue, supermarché).
- Build local : créer `Builds/build.request` → `Assets/_Project/Editor/BuildGame.cs` construit `Builds/PatchRoom/PatchRoom.exe`
  dès que Unity a fini de compiler. Build cloud : `.github/workflows/build.yml` (GameCI).

## Outils (dossier Tools/, ignoré par Unity)
- `Tools/loc/tr.py` + `python3 Tools/loc/gen_loctable.py` : ajouter les traductions puis régénérer `Core/LocTable.cs`.
- `Tools/missions/make_missions.py` (missions 005-010), `make_perso.py` (attaques contre ton PC) : génèrent et vérifient les JSON.
- Chaque nouveau fichier dans Assets/ doit avoir son `.meta` (guid unique), sinon Unity en crée un autre sur le PC.

## Systèmes
- Certifications (`Core/Certifications.cs`, appli PC "Academy" dans `Computer/DesktopAcademy.cs`) : bonus de paiement, +1 client/jour.
- Imprévus (`Core/RandomEvents.cs`, `Outage`) : coupure de courant, panne d'internet, attaque contre ton PC (tickets n° 900+).
- Design : setup du bureau (`Core/Battlestation.cs`), écran titre cinématique (`Core/TitleCamera.cs`), ciel (`World/SkyDome.cs`),
  textures associées (`Core/DeskSkyTextures.cs`).
- Formation Linux (`Terminal/LinuxTraining*.cs`, appli PC "Formation" dans `Computer/DesktopTraining.cs`) : mini-Linux avec dossiers,
  pipes et redirections ; 6 modules + examen. `GameState.CanWork` débloque le Terminal et les clients après l'examen.
  Le Terminal affiche n'importe quelle `IConsoleSession` (mission ou formation). Test : `bash Tools/tests/run_training_test.sh`.
- Promos du supermarché (`Life/Deals.cs`), quantités (`World/ShopPicker.cs`), rue et magasin (`World/OutsideWorld.cs`).

## Travail depuis le cloud
- Faire les modifications sur une branche, ouvrir une Pull Request, Oussama la fusionne.
- Le workflow "Build Windows" compile le projet et fournit le .exe dans les artefacts (s'il a la licence Unity).
