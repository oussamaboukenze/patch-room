# -*- coding: utf-8 -*-
# Génère Assets/_Project/Scripts/Core/LocTable.cs à partir de tr.py (clé = texte français).
# Lancer : python3 Tools/loc/gen_loctable.py
import pathlib, re, sys
here = pathlib.Path(__file__).resolve().parent
sys.path.insert(0, str(here))
from tr import T, WELCOME

bad = 0
for k, v in T.items():
    ph = sorted(set(re.findall(r'\{\d(?::[\w.#]+)?\}', k)))
    for x in v:
        if sorted(set(re.findall(r'\{\d(?::[\w.#]+)?\}', x))) != ph:
            print("PLACEHOLDERS DIFFÉRENTS :", k, '|', x); bad += 1
if bad: sys.exit(1)

def cs(s): return '"' + s.replace('\\', '\\\\').replace('"', '\\"').replace('\n', '\\n') + '"'
out = ['// Fichier généré par Tools/loc/gen_loctable.py : ne pas modifier à la main (modifier Tools/loc/tr.py).',
       'using System.Collections.Generic;', '', 'namespace PatchRoom.Core', '{',
       '    /// <summary>Traductions : texte français -> { anglais, espagnol, arabe }.</summary>',
       '    public static class LocTable', '    {',
       '        public static readonly Dictionary<string, string[]> Entries = Build();', '',
       '        static Dictionary<string, string[]> Build()', '        {', '            var d = new Dictionary<string, string[]>();',
       '            void Add(string fr, string en, string es, string ar) => d[fr] = new[] { en, es, ar };', '']
for k, v in T.items():
    out.append(f'            Add({cs(k)},\n                {cs(v[0])},\n                {cs(v[1])},\n                {cs(v[2])});')
out.append(f'            Add(MVP0Game.WelcomeBodyFr,\n                {cs(WELCOME[0])},\n                {cs(WELCOME[1])},\n                {cs(WELCOME[2])});')
out += ['            return d;', '        }', '    }', '}', '']
target = here.parents[1] / 'Assets/_Project/Scripts/Core/LocTable.cs'
target.write_text('\n'.join(out), encoding='utf-8')
print(len(T), "traductions ->", target)
