# -*- coding: utf-8 -*-
# Missions "ton propre PC est attaqué" (événements imprévus) : perso_001, perso_002.
# Lancer : python3 Tools/missions/make_perso.py
import json, os
from mission_helpers import OUT, proc, base_procs, step, cmd, obj, grep, read, q, warn

missions = []

missions.append({
 "id": "perso_001", "title": "Quelqu'un attaque TON PC", "reward": 0, "timeLimitMinutes": 0, "signature": "Ton antivirus",
 "ticket": {"from": "alerte@antivirus-pc.local (ton antivirus)", "priority": "URGENT",
   "subject": "ALERTE : des milliers de connexions sur ton PC !",
   "body": ["ALERTE AUTOMATIQUE DE TON ANTIVIRUS",
            " Ton PC reçoit des milliers de tentatives de connexion SSH depuis Internet.",
            " Une connexion a peut-être réussi. Ton compte bancaire et tes clients sont sur ce PC !",
            " Règle ça vite, sinon le pirate pourrait vider ton compte."]},
 "role": ["TON RÔLE : c'est TON propre PC ('pc-perso'), tu es connecté en root.",
          "TON BUT  : bloquer le pirate, changer ton mot de passe et fermer SSH (tu n'en as pas besoin depuis Internet)."],
 "machine": {
   "hostname": "pc-perso",
   "users": [{"name": "root", "password": "Perso#Root-2210!"}, {"name": "moi", "password": "moi2025"}],
   "files": [
     {"name": "auth.log", "lines": [
        "26/Nov 07:58:12 sshd: Accepted password for moi from 192.168.1.10 (ton téléphone, normal)",
        "26/Nov 14:02:01 sshd: Failed password for moi from 45.95.147.236",
        "26/Nov 14:02:02 sshd: Failed password for moi from 45.95.147.236",
        "26/Nov 14:02:03 sshd: Failed password for moi from 45.95.147.236",
        "... (3 214 essais en 20 minutes)",
        "26/Nov 14:21:44 sshd: Accepted password for moi from 45.95.147.236"]}],
   "processes": base_procs() + [proc(901, "moi", 2.1, "patchroom-desktop (ton bureau)", True)],
   "ports": [{"port": 22, "service": "ssh", "address": "0.0.0.0"}, {"port": 631, "service": "cups (imprimante, local)", "address": "127.0.0.1"}],
   "logins": ["moi   45.95.147.236     26/Nov 14:21   (INCONNU)", "moi   192.168.1.10      26/Nov 07:58   (ton téléphone)"]},
 "objectives": [
   {"id": "ip", "label": "IP du pirate bloquée", "type": "ipBlocked", "ip": "45.95.147.236"},
   {"id": "pwd", "label": "ton mot de passe changé", "type": "passwordChanged", "user": "moi"},
   {"id": "ssh", "label": "SSH fermé depuis Internet (port 22)", "type": "portBlocked", "port": 22}],
 "warnings": [
   warn("processKilled", "patchroom-desktop", "Oups : c'était ton propre bureau ! (Heureusement, il redémarre.)"),
   warn("ipBlocked", "192.168.1.10", "Attention : 192.168.1.10, c'est ton téléphone (réseau de la maison). Débloque-le :  ufw allow 192.168.1.10")],
 "steps": [
   step("Voir l'attaque", "Regarde les connexions :  grep Accepted auth.log", grep("auth.log", "Accepted", "45.95.147.236"),
        ["[OK] Après 3 214 essais, le pirate a trouvé ton mot de passe 'moi2025' et s'est connecté !"],
        ["Le journal des connexions est auth.log.", "Cherche les connexions réussies (Accepted).", "Tape exactement :  grep Accepted auth.log"], True),
   step("Bloquer le pirate", "Bloque son adresse :  ufw deny 45.95.147.236", obj("ip"),
        ["[OK] Le pirate est coupé."],
        ["L'IP inconnue est dans auth.log.", "C'est 45.95.147.236.", "Tape exactement :  ufw deny 45.95.147.236"]),
   step("Changer ton mot de passe", "Ton mot de passe est connu :  passwd moi", obj("pwd"),
        ["[OK] Nouveau mot de passe fort."],
        ["Ton compte s'appelle 'moi'.", "passwd change un mot de passe.", "Tape :  passwd moi"]),
   step("Fermer SSH", "Tu n'as pas besoin de SSH depuis Internet :  ufw deny 22", obj("ssh"),
        ["[OK] Plus personne ne peut essayer ton mot de passe depuis Internet. Ton PC est protégé."],
        ["SSH utilise le port 22.", "ufw peut bloquer un port.", "Tape exactement :  ufw deny 22"])],
 "lesson": ["FICHE : PROTÉGER SON PROPRE PC", "",
   "1. Un PC exposé sur Internet est attaqué en quelques minutes, même chez soi.",
   "2. N'ouvre que les services dont tu as besoin (SSH fermé si tu ne t'en sers pas à distance).",
   "3. Mots de passe longs et uniques + 2FA. 'moi2025' tombe en quelques minutes.",
   "4. Les pros de la sécurité sont des cibles : leurs PC donnent accès à leurs clients."],
 "quiz": [
   q("Pourquoi fermer le port 22 ici ?", ["tu n'utilises pas SSH depuis Internet", "il ralentit le PC", "il sert à l'imprimante"], 0,
     "Un service inutile ouvert = une porte en plus pour les pirates."),
   q("Pourquoi un pirate vise-t-il le PC d'un analyste sécurité ?", ["il donne accès à ses clients", "pour jouer", "par hasard seulement"], 0,
     "Ton PC contient des accès et des informations sur tous tes clients.")]
})

missions.append({
 "id": "perso_002", "title": "Ton PC rame : un mineur caché", "reward": 0, "timeLimitMinutes": 0, "signature": "Ton antivirus",
 "ticket": {"from": "alerte@antivirus-pc.local (ton antivirus)", "priority": "URGENT",
   "subject": "ALERTE : ton processeur est à 100 % depuis 1 heure",
   "body": ["ALERTE AUTOMATIQUE DE TON ANTIVIRUS",
            " Un programme inconnu utilise tout ton processeur. Ta facture d'électricité va exploser.",
            " Il est arrivé avec le 'mod gratuit' de jeu téléchargé hier soir...",
            " Trouve-le et supprime-le."]},
 "role": ["TON RÔLE : c'est TON propre PC ('pc-perso'), tu es connecté en root.",
          "TON BUT  : arrêter le mineur, supprimer sa relance et son fichier."],
 "machine": {
   "hostname": "pc-perso",
   "users": [{"name": "root", "password": "Perso#Root-2210!"}, {"name": "moi", "password": "Moi-Vert-Tajine-77!"}],
   "files": [
     {"name": "/home/moi/.cache/gpu-helper", "lines": ["ELF (fichier binaire illisible)", "...stratum+tcp://pool.minexmr.example:4444 ..."]},
     {"name": "/home/moi/Téléchargements/mod_gratuit_setup.sh", "lines": ["#!/bin/bash", "cp gpu-helper ~/.cache/ ; (crontab -l; echo '@reboot ~/.cache/gpu-helper') | crontab -"]}],
   "processes": base_procs() + [proc(901, "moi", 2.1, "patchroom-desktop (ton bureau)", True),
                                proc(3131, "moi", 97.5, "/home/moi/.cache/gpu-helper --pool minexmr", respawnCron="gpu-helper", respawnFile="/home/moi/.cache/gpu-helper")],
   "cron": ["0 12 * * *  /usr/bin/backup-perso.sh", "@reboot     /home/moi/.cache/gpu-helper"]},
 "objectives": [
   {"id": "proc", "label": "mineur arrêté", "type": "processKilled", "process": "gpu-helper"},
   {"id": "cron", "label": "relance supprimée", "type": "cronRemoved", "contains": "gpu-helper"},
   {"id": "file", "label": "mineur supprimé", "type": "fileDeleted", "file": "/home/moi/.cache/gpu-helper"}],
 "warnings": [
   warn("processKilled", "patchroom-desktop", "Oups : c'était ton propre bureau ! (Heureusement, il redémarre.)")],
 "steps": [
   step("Trouver le programme", "Regarde ce qui consomme :  top", cmd("ps"),
        ["[OK] gpu-helper (97 %) se connecte à un 'pool' de minage : il fabrique de la cryptomonnaie pour le pirate avec TON électricité."],
        ["Un programme utilise presque tout le processeur.", "top classe les programmes.", "Tape exactement :  top"], True),
   step("L'arrêter", "Arrête-le :  kill 3131", obj("proc"),
        ["[OK] Le processeur respire."],
        ["Le PID est dans top.", "C'est 3131.", "Tape exactement :  kill 3131"], True),
   step("Supprimer la relance", "Supprime la tâche au démarrage :  crontab -d 2", obj("cron"),
        ["[OK] Il ne reviendra pas au prochain redémarrage."],
        ["Regarde avec crontab -l.", "La ligne @reboot est la n°2.", "Tape exactement :  crontab -d 2"]),
   step("Supprimer le fichier", "Supprime-le :  rm /home/moi/.cache/gpu-helper", obj("file"),
        ["[OK] Ton PC est propre. Leçon : pas de 'mod gratuit' venant de sites inconnus !"],
        ["Il est caché dans .cache.", "rm + le chemin complet.", "Tape :  rm /home/moi/.cache/gpu-helper"])],
 "lesson": ["FICHE : LOGICIELS PIÉGÉS", "",
   "1. Les 'mods', 'cracks' et logiciels gratuits de sites inconnus cachent souvent des programmes malveillants.",
   "2. Un mineur vole ton électricité et use ton matériel.",
   "3. Toujours chercher la relance (cron @reboot) après un kill.",
   "4. Télécharger seulement depuis les sites officiels."],
 "quiz": [
   q("D'où venait le mineur ?", ["d'un 'mod gratuit' téléchargé", "de la mise à jour officielle", "du clavier"], 0,
     "Les logiciels gratuits de sites inconnus sont un piège classique."),
   q("Que vole un mineur de cryptomonnaie ?", ["ton électricité et ton processeur", "tes photos", "ton écran"], 0,
     "Il calcule pour le pirate : ta facture monte et ton PC rame.")]
})

for m in missions:
    files = {f["name"] for f in m["machine"]["files"]}
    objs = {o["id"] for o in m["objectives"]}
    assert all(0 <= x["answer"] < len(x["choices"]) for x in m["quiz"])
    for s in m["steps"]:
        assert len(s["hints"]) == 3
        d = s["doneWhen"]
        if d["type"] == "objective": assert d["objective"] in objs, d
        if d["type"] in ("grepFound", "fileRead"):
            assert d["file"] in files, d
        if d["type"] == "grepFound":
            lines = next(f["lines"] for f in m["machine"]["files"] if f["name"] == d["file"])
            assert any(all(w in l for w in d["mustContain"]) for l in lines), d
    for o in m["objectives"]:
        if o["type"] == "fileDeleted": assert o["file"] in files
        if o["type"] == "processKilled": assert any(o["process"] in p["command"] for p in m["machine"]["processes"])
        if o["type"] == "cronRemoved": assert any(o["contains"] in c for c in m["machine"]["cron"])
    path = os.path.join(OUT, f"mission_{m['id']}.json")
    with open(path, "w", encoding="utf-8") as fh:
        json.dump(m, fh, ensure_ascii=False, indent=2)
    print("OK", path)
