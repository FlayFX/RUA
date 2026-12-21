"""Lampadaire d'atelier, RUA. Lancer avec Blender 5.2 en mode --background --factory-startup --python."""
import math
import random
import struct
from pathlib import Path

import bpy
from mathutils import Vector

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "Art/Modeles/Lampadaire.blend"
OUTPUT = ROOT / "Assets/StreamingAssets/Lampadaire.ruamesh"
PI, TAU, sin, cos = math.pi, math.tau, math.sin, math.cos
rng = random.Random(137)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.unit_settings.system = "METRIC"
bpy.context.preferences.filepaths.save_version = 0


def paint(name, rgb, metal=0., rough=.55, glow=False):
    mat = bpy.data.materials.new(name)
    rgb = bytes.fromhex(rgb)
    mat["rua_srgb"] = rgb.hex()
    color = tuple(((c / 255 + .055) / 1.055) ** 2.4 if c > 10 else c / 3294.6 for c in rgb) + (1.,)
    mat.diffuse_color = color
    p = mat.node_tree.nodes.get("Principled BSDF").inputs
    p["Base Color"].default_value = color
    p["Metallic"].default_value = metal
    p["Roughness"].default_value = rough
    if glow:
        p["Emission Color"].default_value = color
        p["Emission Strength"].default_value = 2.
    return mat


green = paint("Émail pétrole", "3F665F", .32, .38)
dark = paint("Tôle peinte", "25403E", .44)
iron = paint("Fonte", "31363A", .61)
rubber = paint("Gaine caoutchouc", "1B2022")
zinc = paint("Grille zinguée", "626967", .73, .39)
tin = paint("Acier poli aux arêtes", "AAA999", .7, .3)
brass = paint("Laiton terni", "AB8250", .61)
rust = paint("Oxydation", "7C5139")
ceramic = paint("Porcelaine", "D6C8AB", .03, .29)
red = paint("Bakélite", "8A3F32", .12, .36)
opal = paint("Verre opale 2700 K", "FFE6A1", glow=True)


def section(name):
    part = bpy.data.collections.new(name)
    scene.collection.children.link(part)
    return part


def obj(name, points, faces, palette, smooth=True):
    # Un pivot local par pièce facilite les retouches dans le fichier source.
    center = sum((Vector(v) for v in points), Vector()) / len(points)
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata([Vector(v) - center for v in points], [], faces)
    mesh.update()
    mats = list(dict.fromkeys(palette))
    for m in mats:
        mesh.materials.append(m)
    adjacency = {}
    for f, m in zip(mesh.polygons, palette, strict=True):
        f.material_index = mats.index(m)
        f.use_smooth = smooth
        if smooth:
            for key in f.edge_keys:
                adjacency.setdefault(key, []).append(f.normal.copy())
    for edge in mesh.edges:
        normals = adjacency.get(edge.key)
        if normals and len(normals) == 2 and normals[0].dot(normals[1]) < .68:
            edge.use_edge_sharp = True
    mesh.update()
    item = bpy.data.objects.new(name, mesh)
    group.objects.link(item)
    item.location = center


def ring(radius, z, n, x=0, y=0):
    return [(x + radius * cos(i * TAU/n), y + radius * sin(i * TAU/n), z) for i in range(n)]


def lathe(name, mat, profile, n=32, x=0, y=0):
    # Profil du bas vers le haut. Le troisième champ remplace la matière de la bande précédente.
    points, faces, mats = [], [], []
    start = 0
    for k, (r, z, *override) in enumerate(profile):
        offset = len(points)
        points.extend(ring(r, z, n, x, y) if r else [(x, y, z)])
        if k:
            for i in range(n):
                j = (i + 1) % n
                if not profile[k-1][0]:
                    faces.append((start, offset+j, offset+i))
                elif not r:
                    faces.append((start+i, start+j, offset))
                else:
                    faces.append((start+i, start+j, offset+j, offset+i))
                mats.append(override[0] if override else mat)
        start = offset
    obj(name, points, faces, mats, n > 8)


def wire(name, mat, path, radius, n=6, loop=False):
    path = list(map(Vector, path))
    points, faces = [], []
    for i, p in enumerate(path):
        a = path[i-1] if i or loop else p
        b = path[(i+1) % len(path)] if i+1 < len(path) or loop else p
        axis = (b - a).normalized()
        if not i:
            u = axis.orthogonal().normalized()
        v = axis.cross(u).normalized()
        u = v.cross(axis)
        points.extend(p + radius * (u * cos(j*TAU/n) + v * sin(j*TAU/n)) for j in range(n))
        if i or loop:
            b0 = (i-1) % len(path) * n
            b1 = i*n
            for k in range(n):
                j = (k+1) % n
                faces.append((b0+k, b0+j, b1+j, b1+k))
    if not loop:
        faces.extend([tuple(reversed(range(n))), tuple(range(len(points)-n, len(points)))])
    obj(name, points, faces, [mat]*len(faces))


def cord(name, controls, radius):
    p = list(map(Vector, controls))
    p = [p[0]] + p + [p[-1]]
    points = []
    for a, b, c, d in zip(p, p[1:], p[2:], p[3:]):
        for t in (0., .25, .5, .75):
            points.append(b + .5*t*((c-a) + t*((2*a-5*b+4*c-d) + t*(-a+3*b-3*c+d))))
    wire(name, rubber, points + [p[-1]], radius, 8)


def wear(name, r0, z0, r1, z1, count):
    # Petits éclats irréguliers épousant la pente du métal, avec une patine déterministe.
    points, faces, mats = [], [], []
    for _ in range(count):
        angle, mid = rng.uniform(0, TAU), rng.uniform(.21, .79)
        width, h = rng.uniform(.014, .086), rng.uniform(.03, .18)
        first = len(points)
        for u, v in [(-1, 0), (.26, -.9), (1, .6), (.05, 1)]:
            f, a = mid + v*h, angle + u*width
            r = r0 + f*(r1-r0) + .00068
            points.append((r*cos(a), r*sin(a), z0 + f*(z1-z0)))
        faces.append(tuple(range(first, first+4)))
        mats.append(rng.choice((tin, zinc, iron, rust)))
    obj(name, points, faces, mats, False)


group = section("01 · Pied lesté")
lathe("Semelle antidérapante", rubber, [(0, 0), (.177, 0), (.183, .005), (.183, .013), (0, .013)], 40)
lathe("Embase en fonte", green, [
    (0,.011),(.191,.011,iron),(.203,.016,iron),(.207,.021,zinc),(.207,.026,iron),
    (.204,.027,tin),(.204,.042),(.199,.048),(.18,.054),(.163,.056,dark),
    (.109,.056),(.082,.064),(.066,.078),(.054,.097),(.049,.1),(.034,.1,brass),(0,.1,iron)], 48)
wear("Peinture écaillée au sol",.204,.027,.204,.042,23)
for i in range(4):
    a = PI/4 + i*PI/2
    lathe("Écrou de la semelle", zinc, [(.009,.054),(.009,.061),(.007,.063,tin),
          (.003,.063),(.003,.061,iron),(0,.061,rubber)], 6, .142*cos(a), .142*sin(a))
lathe("Interrupteur à pied", red, [(.031,.055),(.031,.061,iron),(.027,.065,brass),
      (.022,.065,iron),(.022,.071,rubber),(.02,.078),(.016,.082),(0,.083)], 22, -.03,-.13)
wire("Presse-étoupe",iron,[(0,.191,.033),(0,.219,.033)],.0095,10)
cord("Boucle de réserve",[(0,.216,.033),(.082,.218,.018),(.172,.197,.006),
      (.213,.126,.006),(.215,.044,.006),(.205,.028,.022)],.0045)

group = section("02 · Mât télescopique et alimentation")
lathe("Colonne", iron, [(.034,.094),(.041,.1),(.041,.118),(.033,.122,zinc),(.026,.123),
      (.026,.149,dark),(.024,.153,brass),(.024,.674),(.022,.68,zinc),(.017,.68),
      (.016,1.182,zinc),(.026,1.191,tin)],24)
lathe("Bague de blocage moletée", dark, [(.027,.651),(.034,.654,brass),(.034,.663),
      (.037,.665,zinc),(.037,.697),(.033,.701,brass),(.033,.715),(.025,.721,zinc),
      (.023,.729,iron),(.016,.73,brass)], 28)
wire("Vis papillon",brass,[(.028,0,.683),(.066,0,.683)],.008,10)
wire("Oreilles",zinc,[(.081,0,.658),(.069,0,.659),(.059,0,.679),(.059,0,.687),
      (.069,0,.707),(.081,0,.708)],.005,8)
lathe("Bague basse",brass,[(.024,.19),(.026,.191),(.026,.205),(.024,.206)],20)
cord("Cordon tressé",[(.042,.029,.088),(.033,.03,.12),(.016,.029,.197),
      (.009,.032,.316),(-.028,.035,.542),(-.028,.028,.68),(-.031,.027,.76),
      (-.063,.032,.83),(-.081,.036,1.005),(-.066,.031,1.125),(-.026,.013,1.198)],.0044)
wire("Attache du câble",zinc,[(-.036,.03,.67),(-.024,.036,.674),(-.011,.03,.676)],.003)

group = section("03 · Douille et verrine")
lathe("Adaptateur et douille en porcelaine",ceramic,[
    (.018,1.167),(.028,1.173,brass),(.036,1.187,iron),(.036,1.205,iron),
    (.043,1.21,zinc),(.043,1.22,brass),(.032,1.223),(.043,1.227),
    (.043,1.234),(.034,1.237),(.043,1.242),(.043,1.25),(.035,1.255),
    (.049,1.264,brass),(.049,1.281,brass),(.04,1.282,iron)],28)
lathe("Embase du globe",dark,[(.04,1.25),(.078,1.261),(.116,1.267),(.121,1.273,zinc),
      (.121,1.279),(.114,1.282,brass),(.084,1.284,iron),(.058,1.287,ceramic),
      (.057,1.297,ceramic),(.039,1.3,brass)],36)
lathe("Ampoule opaline",opal,[(0,1.29),(.043,1.29),(.049,1.302),(.075,1.31),
      (.091,1.322),(.102,1.34),(.106,1.362),(.106,1.389),(.098,1.407),
      (.083,1.424),(.061,1.437),(.035,1.444),(0,1.446)],36)

group = section("04 · Cage et fermeture")
for i in range(12):
    angle = TAU*i/12
    profile = [(.109,1.269),(.119,1.286),(.145,1.306),(.158,1.325),
               (.161,1.346),(.168,1.409),(.173,1.428),(.184,1.455)]
    wire("Fil zingué %02d" % (i+1),zinc,[(r*cos(angle),r*sin(angle),h) for r,h in profile],.0033)
for r,h in [(.159,1.319),(.168,1.37),(.177,1.426)]:
    wire("Cerceau",zinc,ring(r,h,40),.0029,loop=True)
for x in (-.187,.187):
    lathe("Verrou de la cage",brass,[(0,1.426),(.007,1.426),(.007,1.442),(.009,1.445,zinc),
          (.009,1.468),(.007,1.47,tin),(0,1.47)],8,x)

group = section("05 · Réflecteur en tôle émaillée")
lathe("Vasque à bord roulé", green,[
    (0,1.49),(.11,1.49,ceramic),(.154,1.467,ceramic),(.194,1.44,ceramic),
    (.214,1.436,ceramic),(.216,1.432,iron),(.221,1.432,iron),(.225,1.436,zinc),
    (.225,1.442,tin),(.222,1.446),(.215,1.446,dark),(.211,1.451),
    (.183,1.468),(.115,1.517),(.09,1.531),(.074,1.532),(.069,1.535,brass),(0,1.535,iron)],48)
wear("Éclats du réflecteur",.211,1.451,.183,1.468,13)
lathe("Cheminée de ventilation", dark,[
    (.07,1.53),(.072,1.541,zinc),(.068,1.546),(.061,1.547,iron),(.061,1.573,rubber),
    (.073,1.576,iron),(.073,1.581,zinc),(.065,1.587),(.043,1.593),
    (.032,1.594,brass),(.03,1.598),(.025,1.6),(0,1.6)],32)
for i in range(14):
    a = TAU*i/14
    x,y = .064*cos(a),.064*sin(a)
    wire("Ailette",green,[(x,y,1.543),(x,y,1.578)],.005,6)

group = section("06 · Tirette")
wire("Chaînette",brass,[(.134,-.124,1.449),(.134,-.124,1.095)],.0019)
lathe("Poignée en bakélite",red,[(0,1.066),(.009,1.068),(.013,1.077),(.012,1.092),
      (.007,1.105),(.007,1.11,brass),(0,1.11,brass)],16,.134,-.124)
lathe("Passe-fil",brass,[(.004,1.42),(.008,1.423),(.008,1.46)],12,.134,-.124)

def unity(v):
    return Vector((v.x, v.z, v.y))


def export():
    scene.view_layers[0].update()
    payload = bytearray()
    record = struct.Struct("<6f4B")
    low, high = [1.] * 3, [-1.] * 3
    for part in scene.objects:
        mesh = part.data
        mesh.calc_loop_triangles()
        normal_matrix = part.matrix_world.to_3x3().inverted().transposed()
        for tri in mesh.loop_triangles:
            tint = bytes.fromhex(mesh.materials[tri.material_index]["rua_srgb"])
            # L'échange de Y et Z inverse le repère. Retourner le triangle, pas les normales.
            points, normals = [], []
            for corner in reversed(tri.loops):
                point = unity(part.matrix_world @ mesh.vertices[mesh.loops[corner].vertex_index].co)
                normal = unity(normal_matrix @ mesh.corner_normals[corner].vector).normalized()
                points.append(point)
                normals.append(normal)
                for ax in range(3):
                    low[ax] = min(point[ax], low[ax])
                    high[ax] = max(point[ax], high[ax])
                payload += record.pack(*point, *normal, *tint, 255)
            cross = (points[1]-points[0]).cross(points[2]-points[0])
            if cross.dot(sum(normals, Vector())) <= 0:
                raise ValueError(f"Triangle dégénéré ou inversé dans {part.name}")
    count = len(payload) // record.size
    assert 0 < count <= 60000 and count % 3 == 0, count
    assert min(low[0], low[2]) >= -.22501 and max(high[0], high[2]) <= .22501, (low, high)
    assert abs(low[1]) < .0001 and abs(high[1] - 1.60) < .0001, (low, high)
    bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE), compress=True)
    OUTPUT.write_bytes(struct.pack("<4si", b"RUA1", count) + payload)
    print("RUA · lampadaire", count // 3, "triangles,", len(scene.objects), "pièces", low, high)


export()
