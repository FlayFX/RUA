"""Assemble la visite hors ligne à partir de deux parcours réussis dans le lecteur."""
from pathlib import Path
import argparse
import json
import shutil
import struct

root = Path(__file__).resolve().parents[1]
parser = argparse.ArgumentParser()
parser.add_argument("captures", nargs="?", type=Path, default=root/"Logs"/"Captures")
source = parser.parse_args().captures
out = root / "Builds"
files = out / "Visite"
files.mkdir(exist_ok=True)
themes = [
    ("Signal", "#daff58", "Noir fumé, sélection citron et cases fines. Un repère vif dans une scène sombre."),
    ("Acier", "#87dff8", "Repères cyan et équipement à gauche. Les angles ouverts allègent la grille."),
    ("Carbone", "#ffaa55", "Orange chaud et lignes franches. La poche active se soulève pour distinguer la sélection."),
    ("Minuit", "#fff7e5", "Blanc cassé et contours arrondis. Le sac et l’équipement sont séparés."),
    ("Transit", "#ff7874", "Rouge, boutons en biais et équipement à droite. Le menu reprend le rythme des enseignes.")
]
screens = [("hud","En jeu"), ("sac","Inventaire"), ("menu","Accueil"), ("options","Paramètres"), ("pause","Pause"), ("table","Table"), ("magasin","Magasin"), ("tablette","Tablette")]
chapters = [
    ("Interfaces", screens),
    ("Quartiers", [
        ("ville-jardin","Grand Jardin"), ("ville-centre","Centre-ville"), ("ville-passage","Passage de la gare"),
        ("ville-gare","Gare routière"), ("ville-velos","Stationnement vélo"),
        ("ville-quai-nord","Allée du nord"), ("ville-allee-tilleuls","Chemin du canal"), ("ville-platelage","Platelage"),
        ("ville-jalon","Repère en bronze"), ("ville-rive-nord","Quai des Jardins"), ("ville-amarrage-nord","Amarrage nord"), ("ville-taquet","Cordage et bitte"),
        ("ville-rive-ne","Pont des Trois-Arches"), ("ville-rive-no","Écluse des Jardins"),
        ("ville-rive-se","Grue des docks"), ("ville-rive-so","Embarcadère"),
        ("ville-canal","Canal"), ("ville-promenade","Promenade du matin"), ("ville-passage-sud","Passage des ateliers"), ("ville-rive-sud","Quai de la Traverse"),
        ("ville-amarrage-sud","Amarrage sud"), ("ville-feuillage","Platanes"), ("ville-viaduc","Viaduc"), ("ville-villas","Les hauteurs"), ("ville-blocs","Cité des Forges"),
        ("ville-rue","Rue des maisons"), ("ville-mail","Mail des villas"), ("ville-prairie","Prés du dépôt"),
        ("ville-tournant","Boulevard de l’ouest"), ("ville-commerce","Commerces du canal"), ("ville-garage","Garage"),
        ("ville-passage-serres","Boulevard des Serres"), ("ville-passage-garage","Traversée du garage"),
        ("ville-passage-poste","Vers la poste"), ("ville-passage-taxis","Face aux taxis"),
        ("ville-auto","Véla Automobiles"), ("ville-parvis","Voitures du parvis"), ("ville-galerie-vela","Vitrine du hall"),
        ("ville-hall","Accueil du hall"), ("ville-conseiller","Conseiller automobile"),
        ("ville-auto-nuit","Concession de nuit"), ("ville-guide-auto","Guide des ateliers"), ("ville-radar-vela","Du parvis au garage"),
        ("ville-fronton","Fronton du Bellevue"), ("ville-bellevue","Casino Bellevue"), ("ville-atrium","Hall du Bellevue"),
        ("ville-concierge","Réception de nuit"), ("ville-salon-or","Salons du Bellevue"),
        ("ville-theatre","Façade du Velours"), ("ville-velours","Marquise du Velours"), ("ville-foyer","Foyer du Velours"),
        ("ville-guichet","Guichet du théâtre"), ("ville-tentures","Vestiaire du Velours"),
        ("ville-port","Bar du Port"), ("ville-marine","Comptoir de marine"), ("ville-cotre","Fresque du cotre"),
        ("ville-hublots","Hublots du bistrot"), ("ville-marine-nuit","Le Port en soirée"),
        ("ville-grille","Le Silo avant 23 h"), ("ville-silo","Le Silo de nuit"), ("ville-vestiaire","Accueil du Silo"),
        ("ville-piste","Piste du Silo"), ("ville-danse","Soirée au port"), ("ville-platines","Aux platines"),
        ("ville-sorties","Sortie du soir"), ("ville-nuit","Nuit au parc"), ("ville-plan","Guidage vers le marché"),
        ("ville-plan-loin","Plan du quartier"), ("ville-carte","Grande carte"), ("ville-carte-seuil","Devant le garage"),
        ("ville-plan-quais","Trajet vers le canal"), ("ville-radar-quais","Radar sur le platelage"), ("ville-carte-archives","Trajet vers les Archives"), ("ville-carte-poste","Choisir un bâtiment"), ("ville-radar-poste","Services proches"),
        ("ville-radar-bagagerie","Fournisseurs ouverts"), ("ville-radar-fermeture","Après 22 h"),
        ("ville-radar-horaires","Guider malgré la fermeture"), ("ville-carte-bagagerie","Horaires sur le plan"), ("ville-zoom","Carte agrandie"),
        ("ville-repere","Repère sur une rue"), ("ville-repere-mobile","Repère sur le mobile"),
        ("ville-alizes","Les Alizés"), ("ville-azulejos","Le Clairon"), ("ville-forges","Forges et zinc"), ("ville-maisons","Les Pins"),
        ("ville-taxis","Halle des taxis"), ("ville-station-taxi","Sous la verrière"), ("ville-abri","Bancs abrités"),
        ("ville-taxis-nuit","Station de nuit"), ("ville-poste","Bureau de poste"),
        ("ville-courrier","Accueil postal"), ("ville-automate","Affranchissement"),
        ("ville-paquets","Colis"), ("ville-tri","Salle de tri"), ("ville-poste-nuit","Poste de nuit"),
        ("ville-police","Commissariat"), ("ville-veille","Accueil du commissariat"),
        ("ville-brigade","Guichet"), ("ville-coques","Salle d’attente"), ("ville-borne","Borne de tickets"),
        ("ville-police-nuit","Accueil de nuit"), ("ville-beffroi","Beffroi"), ("ville-archives","Les Archives"),
        ("ville-lecture","Salle de lecture"), ("ville-fonds","Plan cadastral"), ("ville-registres","Registres"),
        ("ville-classeurs","Rayonnages des Archives"), ("ville-archives-nuit","Archives de nuit"),
        ("ville-maison-forges","Maison de quartier"), ("ville-maison-forges-nuit","Parvis de nuit"),
        ("ville-porche-forges","Sous le porche"), ("ville-agora","Accueil des Forges"), ("ville-agora-nuit","Accueil de nuit"),
        ("ville-benevole","Au comptoir"), ("ville-bibliotheque","Coin lecture"), ("ville-poterie","Atelier de céramique"),
        ("ville-venelle","Venelle des Forges"), ("ville-martin-pecheur","Le martin-pêcheur"), ("ville-traverse-rotonde","Passage de la Rotonde"),
        ("ville-radar-forges","Radar de la venelle"), ("ville-carte-forges","Maison sur la carte"),
        ("ville-mobile-forges","Guidage sur le mobile"), ("ville-repere-forges","Repère libre sur le mobile"),
        ("ville-jardin-marche","Jardin du marché"), ("ville-treille","Treille de F-Market"),
        ("ville-livraisons","Rue de service"), ("ville-ateliers-cour","Cour des ateliers"),
        ("ville-ateliers-velos","Ateliers et vélos"), ("ville-agapanthes","Agapanthes"),
        ("ville-stipas","Graminées"), ("ville-poste-fleurs","Jardin de la poste"),
        ("ville-alma","Chez Alma"), ("ville-terrasse","Guéridons"), ("ville-pain","Boulangerie"),
        ("ville-gateaux","Pâtisseries"), ("ville-salon-the","Salon de thé"), ("ville-rotonde","La Rotonde"),
        ("ville-bistrot","Brasserie"), ("ville-zinc","Comptoir"), ("ville-banquettes","Banquettes"),
        ("ville-alma-nuit","Alma de nuit"), ("ville-bistrot-nuit","La Rotonde de nuit"),
        ("ville-porte-pins","Porche des Pins"), ("ville-verriere","La Verrière"), ("ville-rives-nuit","La Verrière de nuit"),
        ("ville-belvedere","Balcons du Belvédère"), ("ville-roches","Les Roches"), ("ville-passerelle","La Passerelle"),
        ("ville-moulin","Briques du Moulin"), ("ville-entree-marees","La porte des Marées"),
        ("ville-arcades","Les Arcades"), ("ville-arcades-nuit","Les Arcades de nuit"), ("ville-lucarnes","Les Toits rouges"),
        ("ville-soleils","Sous les platanes"), ("ville-sauges","Massif du canal"), ("ville-graminees","Graminées du mail"),
        ("ville-docks","Entrepôts du port"), ("ville-docks-nuit","Entrepôts de nuit"), ("ville-quai-colis","Portes de livraison"),
        ("ville-sheds","Les Ateliers"), ("ville-sheds-nuit","Les Ateliers de nuit"), ("ville-portillon","Portail coulissant"),
        ("ville-regie","Dépôt municipal"), ("ville-regie-nuit","Dépôt municipal de nuit"), ("ville-sectionnelles","Portes du dépôt"),
        ("ville-traverse-ouest","Passage des Entrepôts"), ("ville-traverse-est","Passage du dépôt"), ("ville-arriere-docks","Côté quai"), ("ville-arriere-sheds","Verrière sur le canal"),
        ("ville-radar-docks","Radar vers les quais"), ("ville-plan-docks","Traversée sur la carte")
    ]),
    ("Studio 12", [
        ("76-escalier","Escalier extérieur"), ("75-porte","Palier"), ("77-studio","Sous les combles"),
        ("78-charpente","Charpente"), ("79-table","Table des affaires"), ("studio-caisse","Espèces et fixe"),
        ("studio-tablette-mur","Près de la porte"), ("studio-tablette","Tablette murale"), ("84-literie","Literie"),
        ("85-cuisine","Cuisine"), ("cuisine-evier","Évier en inox"), ("cuisine-moka","Cafetière italienne"),
        ("cuisine-tasses","Tasses émaillées"), ("cuisine-four","Cuisinière"), ("cuisine-nuit","Cuisine de nuit"),
        ("cuisine-renovee","Après travaux"), ("bains-entree","Salle d’eau"), ("bains-vasque","Vasque"),
        ("bains-lavabo","Céramique"), ("bains-douche","Douche"), ("bains-colonne","Colonne"),
        ("bains-sanitaire","Sanitaires"), ("bains-linge","Linge"), ("bains-renoves","Après rénovation"),
        ("bains-radar","Sortie sur le radar"), ("bains-carte","Sortie sur le plan"), ("86-bureau","Bureau"), ("87-nuit-studio","De nuit"), ("80-travaux","Rénovation"),
        ("studio-pose-ouest","Angle près du lit"), ("studio-pose-nord","Angle près du radiateur"),
        ("ville-avant-lampes","Avant la pose"), ("ville-lampe","Lampadaire industriel"), ("ville-neon","Tube néon"),
        ("ville-apres-lampes","Lumières combinées"),
        ("ville-studio","Éclairage après reprise"), ("ville-studio-sans-lampadaire","Sans le lampadaire"),
        ("ville-studio-sans-neon","Sans le néon"),
        ("81-choix-1","Finition 02"), ("81-choix-2","Finition 03"), ("81-choix-3","Finition 04"), ("81-choix-4","Finition 05"),
        ("maison-mobile","Les deux adresses"), ("maison-roches","Les Roches · séjour"), ("maison-cheminee","Cheminée en pierre"),
        ("maison-repas","Table du séjour"), ("maison-bureau","Bibliothèque et bureau"),
        ("maison-passerelle","La Passerelle · séjour"), ("maison-canape","Salon côté canal"), ("maison-vinyles","Vinyles à la nuit tombée"),
        ("maison-cuisine","Cuisine sur cour"), ("maison-atelier","Établi sous verrière"),
        ("maison-palier","Porte sous la lampe verte"), ("maison-acces","Accès au palier"),
        ("toit-terrasse","La Passerelle · toit T2"), ("toit-plan","Six emplacements"), ("toit-palier","Vue du palier"),
        ("toit-carte","Trouver la maison"), ("toit-maison","Façade depuis le boulevard"), ("toit-acces","Accès depuis la rue"), ("toit-montee","Dernière volée"),
        ("toit-joueur","Sur le toit"), ("toit-retour","Retour au séjour")
    ]),
    ("Objets", [
        ("ville-epicerie","F-Market"), ("ville-frais","Épicerie"), ("ville-maison","Entretien et maison"),
        ("ville-provisions","Étagères d’épicerie"), ("ville-boissons","Jus et bouteilles"),
        ("ville-vaisselle","Linge et vaisselle"), ("ville-entretien","Produits d’entretien"),
        ("ville-boutique","Décorative"), ("ville-deco","Boutique de décoration"), ("ville-salon","Lampes et objets"),
        ("ville-etal","Son et jeux"), ("ville-rideau","Vitrine de nuit"),
        ("ville-coupe","Coupé de sport"), ("ville-fourgon","Fourgon de transport"),
        ("ville-tout-terrain","4×4 de démonstration"), ("ville-jante-terrain","Jante et aile avant"),
        ("ville-cabine-terrain","Habitacle du 4×4"), ("ville-console-terrain","Poste de conduite"),
        ("ville-sieges-terrain","Sellerie cognac"), ("ville-cabine-break","Intérieur du break"),
        ("ville-cabine-sport","Coupé du parvis"), ("ville-cockpit","Sièges du coupé rouge"),
        ("ville-coupe-nuit","Coupé de nuit"), ("ville-cabine-fourgon","Trois places à l’avant"),
        ("ville-hayon-terrain","Hayon du 4×4"),
        ("ville-tout-terrain-nuit","4×4 de nuit"), ("ville-entree-garage","Atelier du garage"),
        ("ville-mecanicien","Accueil du garage"), ("ville-pont","Pont élévateur"),
        ("ville-elevateur","Coupé sur le pont"), ("ville-jantes","Mur de jantes"),
        ("ville-garage-nuit","Garage de nuit"), ("ville-utilitaire","Fourgonnette de service"),
        ("ville-cabriolet","Cabriolet"), ("ville-break","Départ en vacances"), ("ville-curcuma","Sportive"),
        ("ville-roues","Atelier mécanique"), ("ville-outils","Quincaillerie"), ("ville-peinture","Peinture et outillage"),
        ("ville-facade-outils","Façade de la quincaillerie"), ("ville-quincaillerie","Allée centrale"),
        ("ville-touret","Touret"), ("ville-compresseur","Compresseur"), ("ville-rayons","Rayons"),
        ("ville-comptoir-outils","Comptoir"), ("ville-bricolage-nuit","Quincaillerie de nuit"),
        ("ville-fermeture-outils","Avant 7 h à l’atelier"),
        ("ville-devanture-blason","Façade de l’Armurerie"), ("ville-blason","Armurerie"),
        ("ville-sellerie","Équipements et étuis"), ("ville-ecusson","Comptoir de l’Armurerie"),
        ("ville-fermeture-blason","Armurerie après 22 h"),
        ("ville-devanture-casse","Façade du Casse"), ("ville-bagagerie","Le Casse"),
        ("ville-sangles","Rayon des sacs"), ("ville-maroquinerie","Caisse du Casse"),
        ("ville-fermeture-casse","Le Casse après 22 h"),
        ("ville-agence","Agence immobilière"), ("ville-biens","Biens en vitrine"), ("ville-immobilier","Accueil de l’agence"),
        ("ville-maquette","Maquette de quartier"), ("ville-agence-nuit","Agence de nuit"),
        ("ville-emploi","Centre d’emploi"), ("ville-emploi-accueil","Guichet et horloge"), ("ville-attente","Salle d’attente"),
        ("ville-bornes","Postes informatiques"), ("ville-emploi-nuit","Accueil de nuit"), ("ville-offres","Offres d’emploi"), ("ville-serres","Serres du Canal"),
        ("ville-horticulture","Allée des Serres"), ("ville-fleurs","Table fleurie"), ("ville-baie-fleurie","Vitrine sur rue"),
        ("ville-tablier","Accueil des Serres"), ("ville-serres-nuit","Jardinerie de nuit"),
        ("ville-vitrine","Pépinière"), ("ville-semoirs","Rayon des outils"), ("ville-atelier","Machines de l’atelier"),
        ("ville-fermeture-serres","Grille des Serres"),
        ("serres-panier","Catalogue des Serres"), ("objet-tour-10","Pot Silex"), ("objet-tour-13","Schiste sur Voûte"),
        ("serres-studio","Voûte dans le studio"), ("toit-echantillons","Échantillons des Serres"),
        ("fut-04","Bassine F02 en 3D"), ("fut-action","Interaction"), ("fut-curseur","Retrait"),
        ("fut-solde","Solde"), ("fut-main","Vrac en main"), ("fut-sac","Vrac dans le sac"),
        ("fut-reste","Après reprise"), ("fut-market","Rayons de F-Market"), ("fut-decorative","Rayons de Décorative"),
        ("objet-tour-2","Chaise en rotation"), ("objet-tour-3","Lampadaire en rotation"), ("objet-tour-9","Borne en rotation"),
        ("ville-main-0","Armoire en main"), ("ville-main-2","Étagère en main"), ("ville-main-3","Caisse en main"),
        ("ville-main-4","Chaise en main"), ("ville-main-5","Lampadaire en main"), ("ville-main-6","Cactus en main"),
        ("ville-main-7","Néon en main"), ("ville-main-8","Enceinte en main"),
        ("ville-main-9","Sculpture en main"), ("ville-main-10","Borne d’arcade en main"),
        ("ville-vue-1","Caméra arrière"), ("ville-vue-2","Caméra avant"), ("88-armoire","Armoire installée"),
        ("89-etageres","Étagères"), ("90-caisse","Caisse")
    ])
]
images = [f"ville-{key}-{n}" for n in range(len(themes)) for key, _ in screens]
images += [key for _, views in chapters[1:] for key, _ in views]
if len(images)!=len(set(images)):
    raise ValueError("Une capture figure deux fois dans la visite")
sizes=set()
for key in images:
    png=source/(key+".png")
    with png.open("rb") as f:
        header=f.read(24)
    if not header.startswith(b"\x89PNG\r\n\x1a\n") or png.stat().st_size < 30000:
        raise RuntimeError(png)
    sizes.add(struct.unpack(">II",header[16:24]))
if len(sizes)!=1:
    raise RuntimeError(f"Résolutions incohérentes {sizes}")
# L’ancienne prise de vue est facultative. Un autre format ne se superpose pas.
compare={}
for view,previous in (("85-cuisine","cuisine-avant.png"),("bains-vasque","bains-avant.png"),
                      ("ville-epicerie","market-avant.png"),("ville-deco","deco-avant.png"),
                      ("ville-provisions","market-provisions-avant.png"), ("ville-boissons","market-boissons-avant.png"),
                      ("ville-vaisselle","market-vaisselle-avant.png"), ("ville-entretien","market-entretien-avant.png"),
                      ("ville-horticulture","serres-avant.png")):
    old=source/previous
    if old.is_file() and old.stat().st_size>30000:
        with old.open("rb") as f:
            head=f.read(24)
        if head.startswith(b"\x89PNG\r\n\x1a\n") and struct.unpack(">II",head[16:24]) in sizes:
            shutil.copy2(old,files/old.name)
            compare[view]=previous
for key in images:
    shutil.copy2(source/(key+".png"),files/(key+".png"))
for suffix in ("Regular","Bold"):
    shutil.copy2(root/"Assets"/"Resources"/"Fonts"/f"CourierPrime-{suffix}.ttf",files)
shutil.copy2(root/"Docs"/"CourierPrime-LICENSE.txt",files)
shutil.copy2(root/"Tools"/"PlanVilleNuit.html",out/"Plan de RUA - Ville.html")
template=(root/"Tools"/"VisiteVille.html").read_text(encoding="utf8")
payload=json.dumps(dict(themes=themes,chapters=chapters,compare=compare),ensure_ascii=False)
(out/"RUA - Visite.html").write_text(template.replace("/*DATA*/null",payload),encoding="utf8")
print("RUA_VISITE",len(images),sizes,"comparatif",compare)
