"""Install only project entry points. All mandates live in the single AGENTS.md."""
from pathlib import Path
import json
import re
import tomllib
import argparse
parser = argparse.ArgumentParser()
parser.add_argument("--check",action="store_true",help="Vérifier sans écrire")
parser.add_argument("--home",type=Path,default=Path.home())
args = parser.parse_args()

root = Path(__file__).resolve().parents[1]
master = root / "AGENTS.md"
text = master.read_text(encoding="utf8")
base = master.as_posix()
preproduction = dict(re.findall(r"^### unity-steam-([a-z]+)\n\n([^.\n]+)\.",text.split("## Missions de construction")[0],re.M))
roles = {
    "rue":"Extérieurs du quartier",
    "interieurs":"Intérieurs et mobilier",
    "personnages":"Personnages et animation",
    "integration":"Intégration et compilation Windows",
    "session":"Coopération et persistance des joueurs",
    "son":"Ambiances et bruitages",
    "sauvegarde":"Persistance et intégrité des mondes",
}
skills = {
    "build":"Compiler le Projet Unity Steam de Tiago et contrôler les tests du monde et les livrables Windows.",
    "playtest":"Vérifier la version Windows du Projet Unity Steam de Tiago, les captures et la coopération sur deux instances locales.",
}

def entry(p, value):
    if p.exists():
        if p.read_text(encoding="utf-8-sig").strip() != value.strip():
            raise RuntimeError("Entry already customized: "+str(p))
        return
    if args.check:
        raise RuntimeError("Entrée absente : "+str(p))
    p.parent.mkdir(parents=True,exist_ok=True)
    with p.open("x",encoding="utf8") as out:
        out.write(value)

home = args.home
summary = "Reprendre le Projet Unity Steam de Tiago (Pablo, premier magasin F-Market, centre d’emploi et dix CV, table des affaires, Atelier génétique), classer ses idées dans Obsidian, arbitrer les dépendances et préparer un bloc pour le Director, Astra et Claude Opus. Réservé à ce projet, distinct de Port Soleil, BlackMarketGame et PartyBoo."
for prefix in (".codex",".claude"):
    entry(home/prefix/"skills"/"unity-steam"/"SKILL.md",f'---\nname: unity-steam\ndescription: "{summary}"\n---\n\nLis et applique `{base}`.\n')
    for key, desc in (preproduction | roles).items():
        name = "unity-steam-"+key
        assert "### "+name+"\n" in text
        pointer = f"Lis et applique les règles communes et la rubrique « {name} » dans `{base}`."
        if key in preproduction:
            pointer = f"Lis et applique le mandat commun des profils de préproduction et la rubrique « {name} » dans `{base}`."
        label = "Projet Unity Steam de Tiago · "+desc
        if prefix==".codex":
            data = dict(name=name,description=label,developer_instructions=pointer)
            body = "".join(k+" = "+json.dumps(v,ensure_ascii=False)+"\n" for k,v in data.items())
            assert tomllib.loads(body)==data
            entry(home/prefix/"agents"/(name+".toml"),body)
        else:
            access = "tools: Read, Glob, Grep\n" if key in preproduction else ""
            entry(home/prefix/"agents"/(name+".md"),f"---\nname: {name}\ndescription: {label}\n{access}---\n\n{pointer}\n")
    for key,desc in skills.items():
        name = "unity-steam-"+key
        assert "### "+name+"\n" in text
        entry(home/prefix/"skills"/name/"SKILL.md",f"---\nname: {name}\ndescription: {desc}\n---\n\nLis et applique les règles communes et la procédure « {name} » dans `{base}`.\n")
    for role in re.findall(r"^### (unity-steam-[a-z]+)$",text,re.M):
        if role.rsplit("-",1)[1] in skills: continue
        path = home/prefix/"agents"/(role+(".toml" if prefix==".codex" else ".md"))
        s = path.read_text(encoding="utf-8-sig")
        assert role in s and base in s
    print(prefix, len(preproduction)+len(roles),"agents et",1+len(skills),"compétences vérifiés")
