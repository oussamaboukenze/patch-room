# Patch Room

Simulateur 3D de cybersécurité défensive (blue team) en vue première personne.
Le joueur reçoit des demandes, enquête sur des machines vulnérables et corrige les failles.

- Moteur : Unity 6.6 (URP)
- Version actuelle : **v0.7** sur la branche `formation-linux`

## Première partie

**Formation** s'ouvre quand tu t'installes au PC. Suis les exercices des six modules dans l'ordre,
puis réussis l'examen pour débloquer le **Terminal**. Pendant les heures de travail (8 h à 18 h),
le premier ticket arrive alors dans **Mail**.
Les boutons de Formation permettent de revoir le cours, de demander un indice et de rendre l'examen.
La commande `recommencer` restaure la machine d'entraînement du module en cours.
Choisis **Travailler sur ce ticket**, puis ouvre le **Terminal**. La barre du guide donne
l'objectif de l'étape. Tape `indice` plusieurs fois pour obtenir une aide de plus en plus précise.
Vérifie les corrections dans le terminal, puis clique sur **Encaisser** dans Mail.

## Nouvelles enquêtes

- **011 · Le tableau de bord reste en ligne**. Recoupe la fiche de changement et l'inventaire réseau, ferme l'accès public à la base et préserve HTTPS.
- **012 · Fin de contrat, accès encore actif**. Vérifie la passation et le journal d'authentification, retire l'accès expiré et protège le document interne.

Le poste de travail 3D comprend un panneau acoustique en bois et tissu, une étagère, un switch réseau et un carnet. Le bureau associe bois, acier sombre et éclairage vert d'eau.

## MVP0 (objectif)

- Pièce 3D simple (bureau + PC en cubes)
- Déplacement FPS, touche **E** sur le PC → écran du terminal
- Terminal : `help`, `cat auth.log`, `passwd karim`, `ufw deny <ip>`
- Mission 1 : changer le mot de passe + bloquer l'IP → "Mission réussie"

## Jouer à MVP0

1. Ouvrir le projet dans Unity 6.6
2. Ouvrir n'importe quelle scène (ex. `Assets/Scenes/SampleScene`) et cliquer **Play**
3. La pièce, le joueur et la mission sont construits automatiquement (`MVP0Game.cs`)

| Touche | Action |
| --- | --- |
| ZQSD / WASD + souris | Se déplacer, regarder |
| E (en visant le bureau) | S'asseoir au PC |
| Échap | Quitter le PC |
| Entrée, ↑ ↓, Ctrl+V | Valider, historique, coller |

Débutant ? Dans le terminal, suis la barre jaune **PROCHAINE ÉTAPE**, ou tape `indice`, `lexique`, `help <commande>`.

Solution de la mission 1 : `grep Accepted auth.log` → `passwd karim` → `ufw deny 185.220.101.47`

## Le studio

Le joueur vit dans un petit studio : coin bureau (PC), coin nuit (lit), coin cuisine
(frigo, robinet, machine à café) et une armoire avec ses outils de travail.

- Barres **Faim / Soif / Énergie** en bas à gauche : elles baissent avec le temps, même sur le PC
- Frigo : nourriture limitée (eau, jus, sandwich, tajine, pommes). Robinet et café : illimités
- Lit : dormir remet l'énergie à 100 % (si elle est sous 80 %)
- Armoire : outils à examiner (Raspberry Pi, clé USB, câble RJ45...), utiles plus tard dans les missions
- Code : `Scripts/Life/NeedsSystem.cs`, `Scripts/Interaction/`, `Scripts/Core/RoomBuilder.cs`

## Téléphone, PC et vie quotidienne

- **[T] Téléphone** : 8 apps avec de vrais logos : Notes, Market (icône dessinée pour chaque aliment, panier, livraison ~30 s
  devant la porte), Banque, **Crédit**, **Agenda** (tickets du jour avec heures limites, loyer, crédit), **Messages** (SMS :
  livraison, rappel de loyer la veille, ticket bientôt en retard, crédit), **Santé** (besoins + temps avant qu'ils soient vides)
  et Réglages (langue, sauvegarde, son, nouvelle partie).
- **Crédit (PatchBank)** : emprunter 500 à 5000 DH. Plafond = 1000 DH + 40 DH par point de réputation (max 5000).
  Intérêts selon la durée : 7 jours +10 %, 14 jours +18 %, 28 jours +30 % (ex. 1000 DH sur 14 jours = 1180 DH à rendre).
  Une échéance est prélevée chaque matin. Compte trop bas = échéance ratée : +10 % de pénalité et -2 de réputation.
  Remboursement anticipé possible, sans les intérêts des jours restants. Un seul crédit à la fois.
  (Taux "de jeu" : une semaine passe en quelques heures réelles, donc les intérêts sont plus forts qu'une vraie banque par semaine.)
- **Livraison** : un carton arrive près de la porte → [E] pour tout ranger dans le frigo.
- **Sortir dans la rue** : [E] sur la porte d'entrée de chez toi. Dehors : trottoirs, route avec passage piéton,
  voitures garées, lampadaires (allumés la nuit), immeubles ; la lumière suit l'heure (jour, coucher du soleil, nuit).
  Pour rentrer : [E] sur la porte de l'immeuble.
- **Supermarché d'en face** (ouvert de 09:00 à 22:00) : [E] sur un produit en rayon = dans le panier.
  Chaque article a un poids (eau 0,5 kg, jus 1 kg, tajine 1,2 kg...) : **12 kg maximum**, et plus le sac est lourd,
  plus tu marches lentement (jusqu'à -45 %). Paie à la caisse (si l'argent manque, la caissière retire les articles
  les plus chers). Sortir sans payer = les articles retournent en rayon. En rentrant, le sac est posé près de la porte :
  [E] pour tout ranger dans le frigo. La livraison par téléphone coûte 15 DH de plus.
- **Achats du PatchStore** : vrais modèles 3D (livre, clé USB, clé FIDO2, casque, Raspberry Pi, écran dans son carton).
  Ils arrivent dans l'armoire, qui s'ouvre toute seule, et une **flèche jaune** guide jusqu'à l'objet (avec la distance).
  Dans le PatchStore, le bouton **"Où est-il ?"** rallume la flèche pour un objet déjà acheté.
- **Le livre** "Bases de la cybersécurité" se lit avec [E] : 6 pages (mots de passe, phishing, sauvegardes,
  commandes Linux, réagir à une attaque, moindre privilège). Le lire en entier la première fois : +5 réputation.
- **Bilan du jour** : au réveil, un panneau résume la journée (tickets réglés / en retard / annulés, argent gagné
  et dépensé, réputation, électricité).
- **F2 = rapport de bug** : capture d'écran + état du jeu dans le dossier BugReports (à côté du .exe, ou Builds/BugReports dans Unity).
- **Écran titre** au lancement : Continuer (ou Jouer), Nouvelle partie, Langue, Réglages, Quitter.
- **Réglages** (écran titre ou pause) : son, volume, sensibilité de la souris (gardés pour les prochaines parties).
- **Nourriture en 3D** : bouteilles (corps transparent, étiquette, bouchon), canettes, briques de jus, sandwich, tajine,
  pizza, msemen, salade, yaourt, pomme. La bouteille d'eau 0,5 L remet la soif à 100.
- **Douche** : [E] dans la douche → Hygiène 100 % (si Hygiène ≤ 90 %).
- **PC (PatchOS)** : [E] sur le bureau. Comme Windows : chaque app s'ouvre dans une fenêtre qu'on peut
  déplacer (barre de titre), agrandir en plein écran (bouton carré ou double-clic sur la barre), réduire (_), fermer (×)
  et redimensionner (coin en bas à droite). Clic sur une fenêtre de derrière = elle passe devant.
  La barre des tâches montre les fenêtres ouvertes (clic = réduire / rouvrir). [Echap] pour quitter.
- **Mail** : "Garder" (étoile) ou "Supprimer" un email, et "Supprimer les lus" (les emails gardés restent).
  L'email d'un ticket pas encore fini ou pas encore payé ne peut pas être supprimé.
- **Terminal** : flèches ← → pour déplacer le curseur et corriger une seule lettre, Début/Fin, Suppr,
  Ctrl+← / Ctrl+→ (mot par mot), Ctrl+A / Ctrl+E. Bouton **"Vérifier / valider le ticket"** (ou commande `verifier`) :
  liste ce qui est fait [x] et ce qui manque [ ] ; quand tout est fait, le ticket est validé → "Encaisser" dans Mail.
- **Langues** : anglais (par défaut), français, espagnol, arabe — menu pause (Echap) ou téléphone > Réglages.
  Le choix est gardé. Traduits : menus, bureau du PC, téléphone, barres, messages, objets, logements, emails du jeu.
  Encore en français : le contenu des missions (tickets des clients), le terminal et les emails de phishing.
  L'arabe est mis en forme par le jeu (lettres liées, lecture de droite à gauche, police Tahoma de Windows).
- **Argent** : départ 300 DH ; chaque ticket a son paiement.

## Journées, tickets et logements

- **Horloge** : le jeu commence le Jour 1 (lundi) à 8:00. Vitesse normale : 1 heure de jeu = 2 minutes réelles
  (Réglages > Vitesse du temps : lente 3 min 20 s, normale 2 min, rapide 75 s, très rapide 50 s par heure de jeu).
  L'heure s'affiche en haut à droite, dans le PC et dans le téléphone.
- **Besoins** : ils baissent avec l'heure du jeu, comme dans la vraie vie : la faim se vide en 10 h de jeu,
  la soif en 8 h, l'énergie en 18 h, l'hygiène en 24 h.
- **Tickets du jour** : la journée de travail va de 8:00 à 18:00. Les clients écrivent à des heures au hasard
  (3 à 7 par jour selon la réputation) : parfois 3 dans la même heure (un "rush"), parfois rien pendant 2 heures.
  À chaque nouveau client : email dans Mail + SMS sur le téléphone. L'heure limite est 2 h 30 à 4 h 30 après l'email.
  Dans Mail : "Travailler sur ce ticket", puis Terminal. En retard = -40 %. Pas réglé le soir = ticket annulé (réputation -5).
- **Dormir** : à partir de 18:00, le lit fait passer au lendemain matin. Avant 18:00 : sieste de 2 h quand tu veux
  (sauf en pleine forme). Debout à 2:00 du matin = tu t'endors sur place (réveil à 9:30).
- **Logements** (app Immo au PC) : Chambre (1200 DH/mois, départ), Studio (3600 DH/mois, caution 3600 DH),
  Appartement (8000 DH/mois, caution 8000 DH) avec chambre, bureau, cuisine, salle de bain et salon séparés.
  On signe dans Immo, on emménage le lendemain matin (frigo et armoire suivent). Loyer prélevé tous les 30 jours.
- **Électricité** : interrupteurs muraux près des portes (un par pièce dans l'appartement), lampe de bureau et lampe de
  chevet : [E] pour allumer / éteindre. Le PC s'allume et s'éteint aussi : [E] sur le bureau quand il est éteint (ou sur la
  tour), puis ~3 s de démarrage ; bouton "Éteindre" en bas à gauche de PatchOS. PC éteint = écran noir.
  Compteur : frigo 50 W (toujours), plafonnier 40 W, petites lampes 10-15 W, PC 200 W, à 1,2 DH le kWh.
  La facture arrive chaque mois avec le loyer (SMS PatchÉnergie). Le compteur est visible dans Banque et Agenda.
- **Fenêtres** : la ville change selon l'heure (jour, coucher du soleil, nuit).
- **Raccourcis de test (éditeur uniquement)** : F8 = avancer d'une heure, F9 = +1000 DH.

## Missions, progression et sauvegarde

- **4 tickets** s'enchaînent par email (un nouveau client ~45 s après chaque mission) :
  - #001 Compte de Karim : force brute (auth.log, passwd, ufw)
  - #002 Site de Sara très lent : cryptominer + persistance (top, kill, crontab, rm, grep, ufw)
  - #003 Base de données exposée : port ouvert + secret lisible (netstat, ufw deny 3306, ls -l, chmod, passwd)
  - #004 Compte fantôme à l'hôtel : backdoor UID 0 (last, grep, cat /etc/passwd, userdel, passwd, ufw)
- **Chrono** : les tickets #002+ ont un délai. En retard = paiement réduit de 40 %.
- **Réputation / titre** : +15 sans indice, +10 avec, +3 en retard. Junior → Confirmé (25) → Senior (60) → Expert (120).
- **Loyer** : 400 DH toutes les 20 minutes de jeu. Compte négatif = plus d'achats.
- **Sauvegarde** : automatique chaque minute, après chaque mission et en quittant (fichier `save.json` dans
  `Application.persistentDataPath`). Téléphone > Réglages : sauvegarder, couper le son, nouvelle partie.
  Les corrections sur la machine et la progression du guide d'un ticket en cours sont restaurées au chargement.
  Si le fichier principal devient illisible, le jeu essaie la sauvegarde précédente (`save.json.bak`).
- **Sons** (générés par le code) : clavier, clics, mail, sonnette, ventilateur du serveur, douche, manger/boire, succès, erreur.
- **Missions générées** : après #004, de nouveaux clients arrivent à l'infini (MissionGenerator) :
  force brute, cryptominer, service exposé (MySQL/Redis/MongoDB/Elasticsearch) ou compte backdoor,
  avec des IP, noms et PID différents. Même numéro = même mission (compatible sauvegarde).
- **Rapport (quiz)** : après chaque mission, 3 questions a/b/c dans le Terminal. +50 DH et +2 réputation
  par bonne réponse. Le ticket suivant attend la fin du rapport. Champ JSON : `quiz`.
- **Pause** : Echap quand on se promène (Reprendre, Sauvegarder, Son, Aide, Nouvelle partie, Sauvegarder et quitter).
  Le temps s'arrête (besoins, chrono, loyer).
- **Besoins à 0 %** : faim/soif à 0 = bords rouges + ralenti ; les deux à 0 pendant 45 s = malaise (-200 DH).
  Énergie à 0 = paupières lourdes, puis endormissement après 30 s (énergie 45 %).
  Hygiène < 5 % à la fin d'une mission = réputation -3.
- **Emails à juger (anti-phishing)** : toutes les 2 à 4 minutes, un email avec un lien arrive (vrai ou piège).
  Plus d'avertissement automatique : c'est au joueur de regarder l'expéditeur, le lien et le ton.
  Signaler un piège = +30 DH, réputation +2. Ouvrir un piège = -250 DH, réputation -4. Fausse alerte = réputation -1.
  Après la décision, l'email affiche les indices qu'il fallait repérer (PhishingTrainer).
- **Mode expert** (menu pause) : dès le ticket suivant, pas de barre jaune. Mission réussie sans guide =
  paiement +30 % et réputation +3 (`guide on` fait perdre le bonus pour la mission en cours).
- **Ajouter une mission** : créer `mission_005.json` puis ajouter son nom dans `MissionManager.missionFiles`.
  Nouveaux champs possibles : `reward`, `timeLimitMinutes`, `signature`, `ticket.subject`, `machine.processes`,
  `machine.cron`, `machine.ports`, `machine.permissions`, `machine.logins`, et les objectifs
  `processKilled`, `fileDeleted`, `cronRemoved`, `portBlocked`, `fileMode`, `userDeleted`.

## Ajouter une mission

Les missions sont des fichiers JSON dans `Assets/_Project/Data/Resources/Missions/`.
Copie `mission_001.json`, change le ticket, la machine (utilisateurs, fichiers), les objectifs,
les étapes du guide et la fiche de cours. Aucun code à modifier.

- Objectifs possibles : `passwordChanged` (champ `user`), `ipBlocked` (champ `ip`)
- Conditions d'étape : `commandRun`, `fileRead`, `grepFound`, `objective`

## MVP1 (après MVP0)

MVP0 prouve que le terminal marche. MVP1 en fait un vrai petit jeu : une journée de travail avec pression et conséquences.

- **App Mail** : la mission arrive par email, on répond "Résolu" pour la clôturer
- **Timer** de 5 min par mission + conséquence si échec (lumière rouge, alarme)
- **Mission 2** : fichier de paie en `chmod 777` → nouvelles commandes `ls -l`, `chmod`
- **App Fichiers** : explorateur simple de la machine cible
- **Missions en données** (JSON / ScriptableObject) : ajouter une mission sans toucher au code
- **Écran de fin de journée** : missions réussies, temps, score
- **Fiche de cours** débloquée après chaque mission
- **Sons de base** : clavier, notification d'email, alarme

## Structure

```
Assets/_Project/   code, données et contenu du jeu
Assets/ThirdParty/ assets externes (ne jamais modifier)
```

## Sprint 1 — Contenu (v0.3)
- 6 nouvelles missions faites à la main (005–010) : ransomware au cabinet comptable, fausse page de banque (kit de phishing), clé SSH cachée + shell inversé, injection SQL, caméra IoT dans un botnet, ancien employé qui copie les clients. Chacune a 7–8 étapes guidées, 3 indices par étape, des pièges (warnings), une fiche de cours et un quiz.
- Évaluation de la semaine : chaque lundi matin, le chef envoie une note de A à F (tickets réglés / en retard / perdus, phishing) avec une prime (jusqu'à 1000 DH) et un bonus ou malus de réputation.
- Week-end : samedi et dimanche, seulement 1 ou 2 urgences.
- L'Agenda affiche le bilan de la semaine en cours.

## Ville et supermarché (v0.3.1)
- Courir (Maj) et sauter (Espace) : 1 minute de course = -15 % d'énergie (+ un peu de soif). Impossible si l'énergie est trop basse ou le sac trop lourd. Balancement de la tête, bruit de pas, champ de vision élargi en courant.
- Rue refaite : immeubles de hauteurs et couleurs différentes (fenêtres avec volets, rideaux, balcons en fer forgé, linge, climatiseurs, paraboles), fenêtres allumées la nuit, café avec terrasse et clients, pharmacie (croix verte), boulangerie, rideaux de fer, arrêt de bus, bancs, poubelles, palmiers et orangers, pavés, asphalte, marquages, bordures rouge et blanc.
- Circulation : feux tricolores, voitures (dont un petit taxi rouge) qui s'arrêtent au feu rouge et devant les piétons, et qui klaxonnent si on traverse hors du passage piéton.
- Supermarché ouvert de 09:00 à 22:00, portes automatiques (fermées en dehors des horaires), voyant ouvert/fermé, rayons pleins, rayon frais pour les boissons, étiquettes de prix lisibles, étagères d'épicerie, fruits et légumes, caisse complète (tapis, scanner, écran, terminal de paiement), caissière qui scanne les articles avec un bip, vigile.
- Produits avec étiquettes imprimées (logo, code-barres).


## Cloud (GitHub)
- Le code est sur GitHub : Claude peut le modifier depuis le téléphone (branche + Pull Request).
- Sur le PC : `git pull` (ou GitHub Desktop > Fetch / Pull) pour récupérer les changements, puis ouvrir Unity.
- Build automatique (optionnel) : ajouter dans GitHub > Settings > Secrets and variables > Actions les secrets
  `UNITY_LICENSE` (contenu du fichier .ulf), `UNITY_EMAIL` et `UNITY_PASSWORD`.
  Ensuite : onglet Actions > Build Windows > Run workflow, et télécharger "PatchRoom-Windows".


## Carrière et imprévus (v0.4)
- Appli PC **Academy** : 3 certifications (SOC-1, IR-2, PT-3). On achète la formation, on révise la fiche, puis examen de 5 questions
  (4 justes pour réussir, un essai par jour). Bonus : paiement des missions +10/15/20 %, réputation par mission, +1 client par jour.
- **Imprévus** (à partir du jour 3, 40 % des jours, entre 9:00 et 17:00) :
  - coupure de courant : tout s'éteint, le PC ne démarre plus, les heures limites sont repoussées ;
  - panne d'internet : le Terminal est coupé et les emails attendent ; partage de connexion du téléphone pour 20 DH ;
  - attaque contre TON PC : ticket urgent non payé (2 h pour le régler), sinon un virement frauduleux part de ton compte.


## Design (v0.5)
- Setup de bureau : écran vertical avec des logs qui défilent, barre lumineuse, clavier mécanique avec éclairage RGB,
  tapis, enceintes, casque sur support, tasse, plante, chaise gamer, enseigne lumineuse avec le logo.
  Les LED (bande, clavier, casque) font lentement le tour des couleurs. L'écran principal montre le bureau du PC vu de la pièce.
- Écran titre cinématique : la caméra se balance devant le bureau, le menu est à gauche sur un dégradé.
- Vrai ciel dehors : nuages, dégradé qui suit l'heure (bleu le jour, orange et rose au coucher, nuit étoilée), soleil et lune.


## Formation Linux
- Nouvelle partie : **Formation** s'ouvre automatiquement sur le PC. Les six modules et l'examen final sont nécessaires pour débloquer le Terminal et les clients.
- 6 modules (cours + exercices vérifiés automatiquement) dans un vrai mini-Linux : dossiers (pwd, ls, cd, mkdir, touch, cp, mv, rm),
  logs (cat, head, tail, grep, wc, pipes |, redirections > et >>), programmes (ps, top, kill, crontab), droits (whoami, sudo, chmod),
  réseau (netstat, ufw, last). Commandes : cours, exercice, indice, reponse, man.
- Examen final : un serveur piraté avec des valeurs au hasard, 10 tâches sans indice, 8 réussies pour valider.
  La réussite de l'examen donne la certification Linux et un bonus de réputation.
- Anciennes sauvegardes : la formation est optionnelle (le travail n'est pas bloqué).
- Test automatique avec le SDK .NET 8 : `bash Tools/tests/run_training_test.sh` (vérifie la formation, la reprise du premier ticket et une mission générée).
