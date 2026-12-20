"""Install only project entry points. All mandates live in the single AGENTS.md."""
from pathlib import Path
import json
import re
import tomllib

root = Path(__file__).resolve().parents[1]
master = root / "AGENTS.md"
text = master.read_text(encoding="utf8")
base = master.as_posix()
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
        if p.read_text(encoding="utf8").strip() != value.strip():
            raise RuntimeError("Entry already customized: "+str(p))
        return
    p.parent.mkdir(parents=True,exist_ok=True)
    with p.open("x",encoding="utf8") as out:
        out.write(value)

home = Path.home()
for prefix in (".codex",".claude"):
    for key, desc in roles.items():
        name = "unity-steam-"+key
        assert "### "+name+"\n" in text
        pointer = f"Lis et applique les règles communes et la rubrique « {name} » dans `{base}`."
        label = "Projet Unity Steam de Tiago · "+desc
        if prefix==".codex":
            data = dict(name=name,description=label,developer_instructions=pointer)
            body = "".join(k+" = "+json.dumps(v,ensure_ascii=False)+"\n" for k,v in data.items())
            assert tomllib.loads(body)==data
            entry(home/prefix/"agents"/(name+".toml"),body)
        else:
            entry(home/prefix/"agents"/(name+".md"),f"---\nname: {name}\ndescription: {label}\n---\n\n{pointer}\n")
    for key,desc in skills.items():
        name = "unity-steam-"+key
        assert "### "+name+"\n" in text
        entry(home/prefix/"skills"/name/"SKILL.md",f"---\nname: {name}\ndescription: {desc}\n---\n\nLis et applique les règles communes et la procédure « {name} » dans `{base}`.\n")
    for role in re.findall(r"^### (unity-steam-[a-z]+)$",text,re.M):
        if role.rsplit("-",1)[1] in skills: continue
        path = home/prefix/"agents"/(role+(".toml" if prefix==".codex" else ".md"))
        s = path.read_text(encoding="utf-8-sig")
        assert role in s and base in s
    print(prefix, "entrées et renvois vérifiés")
