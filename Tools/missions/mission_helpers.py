# -*- coding: utf-8 -*-
# Génère les missions 005 à 010 (JSON) pour Patch Room.
import json, os

import pathlib
OUT = str(pathlib.Path(__file__).resolve().parents[2] / 'Assets/_Project/Data/Resources/Missions')

def proc(pid, user, cpu, cmd, essential=False, respawnCron=None, respawnFile=None):
    p = {"pid": pid, "user": user, "cpu": cpu, "command": cmd, "essential": essential}
    if respawnCron: p["respawnCron"] = respawnCron
    if respawnFile: p["respawnFile"] = respawnFile
    return p

def base_procs():
    return [proc(1, "root", 0.1, "/sbin/init", True), proc(318, "root", 0.2, "sshd", True), proc(422, "root", 0.0, "cron", True)]

def step(title, instruction, done, explanation, hints, implied=False):
    s = {"title": title, "instruction": instruction, "doneWhen": done, "explanation": explanation, "hints": hints}
    if implied: s["impliedByLater"] = True
    return s

cmd = lambda c: {"type": "commandRun", "command": c}
obj = lambda o: {"type": "objective", "objective": o}
grep = lambda f, *w: {"type": "grepFound", "file": f, "mustContain": list(w)}
read = lambda f: {"type": "fileRead", "file": f}
def q(question, choices, answer, explanation): return {"question": question, "choices": choices, "answer": answer, "explanation": explanation}
def warn(when, value, *msg): return {"when": when, "value": value, "message": list(msg)}


