using UnityEngine;

namespace Porto
{
    // Toutes les cotes sont en mètres, nord = +Z. Le point d'un lot est son seuil.
    internal static class CityPlan
    {
        internal const float X=92, Z=72;
        // Particularités du centre communes au radar, au plan et au cadastre des Archives.
        internal static readonly Vector4 StationLane=new(-18,-26,1,4.86f);
        internal static readonly Rect GrandJardin=Rect.MinMaxRect(-23,-3.35f,-1,20.6f);
        internal static readonly Rect Annex=new(-8.8f,-30,9.8f,8);
        internal static Rect Hangar => new(Station.Offset.x-6-Station.HallWidth*.5f,
            Station.Offset.z+Station.StreetZ-10.8f,Station.HallWidth,10.8f);
        // Le plan de circulation et les volumes physiques partagent la même emprise.
        // Aux quatre coins du pont, on passe bien entre le poteau et le pare-chocs.
        internal static class Garage
        {
            internal const float Axle=5.2f, Bay=5.6f, Offset=1.604f;
            internal const float CarW=1.962f, CarD=4.566f, PostW=.486f, PostD=.653f;
            internal static bool Occupied(float x,float z)
            {
                if(x< -2.65f && z>4.7f && z<7.7f)return true;
                float lateral=Mathf.Abs(x-Axle), along=Mathf.Abs(z-Bay);
                return (lateral<CarW/2 && along<CarD/2) ||
                       (Mathf.Abs(lateral-Offset)<PostW/2 && along<PostD/2);
            }
        }
        // Emprise des quatre véhicules d’exposition en coordonnées du parvis.
        // Les petits pictogrammes des deux cartes reprennent ces dimensions.
        internal static readonly (float x,float z,float length,float width)[] ShowCars={
            (-5.413f,-4.402f,4.932f,2.02f),(-2.63f,-4.327f,4.416f,1.853f),
            (2.63f,-4.327f,4.416f,1.853f),(5.413f,-4.327f,4.416f,1.853f)
        };
        internal enum Kind { Maison, Villa, Bloc, Atelier, Boutique, Nuit, Public, Hall, Entresol }
        internal readonly struct Lot
        {
            internal readonly string name;
            internal readonly float x,z,w,d;
            internal readonly int floors,yaw;
            internal readonly Kind kind;
            internal Lot(string name,Kind kind,float x,float z,float w,float d,int floors,int yaw=0)
            {
                this.name=name;this.kind=kind;this.x=x;this.z=z;this.w=w;this.d=d;this.floors=floors;this.yaw=yaw;
            }
            internal Vector3 Front => new(x,0,z);
            internal Vector3 Center => Front+Quaternion.Euler(0,yaw,0)*Vector3.forward*(d/2);
            internal float Width => yaw%180==0?w:d;
            internal float Depth => yaw%180==0?d:w;
            internal bool Cafe => name=="Chez Alma" || name=="La Rotonde";
            internal bool Agency => name=="Agence immobilière" || name=="Centre d’emploi";
            internal bool PublicRoom => Cafe || Agency || name=="Poste" || name=="Outillage" ||
                name=="Garage" || name=="Serres du Canal" || name=="Commissariat" || name=="Les Archives" || name=="Maison de quartier" ||
                kind==Kind.Nuit || name=="Armurerie" || name=="Le Casse";
            internal float VisitorDepth => name switch
            {
                "Chez Alma"=>5.06f, "La Rotonde"=>6.36f, "Agence immobilière"=>5.49f,
                "Centre d’emploi"=>5.62f, "Poste"=>5.34f, "Outillage"=>6.65f,
                "Concessionnaire"=>9.15f, "Garage"=>11.7f, "Serres du Canal"=>8.76f,
                "Commissariat"=>7.4f, "Les Archives"=>5.95f, "Maison de quartier"=>5.95f,
                "Armurerie"=>7.3f, "Le Casse"=>6.7f,
                "Bar du Port"=>7.70f, "Le Silo"=>10f, "Casino Bellevue"=>9.8f, "Velours"=>8.8f,
                _=>0
            };
            internal bool Contains(Vector3 p)
            {
                var diff=p-Center;
                return Mathf.Abs(diff.x)<=Width*.5f && Mathf.Abs(diff.z)<=Depth*.5f;
            }
        }
        // Chaque adresse possède son volume, son obstacle et son emplacement sur le plan.
        internal static readonly Lot[] Lots={
            new("F-Market",Kind.Entresol,6,6,10,8,3),
            new("Décorative",Kind.Hall,-5,26,12,8,3),
            new("Le Passage",Kind.Boutique,-3,-6,7.96f,8,3,180),
            new("Les Archives",Kind.Public,-18.85f,-6,14.4f,8,4,180),
            new("Agence immobilière",Kind.Boutique,-19,26,11.8f,8,3),
            new("Centre d’emploi",Kind.Public,-34,10,13,10,3,-90),
            new("La Rotonde",Kind.Boutique,-34,24,11,9,2,-90),
            new("Les Tilleuls",Kind.Maison,6,26,9.4f,9,3),
            new("Commissariat",Kind.Public,24,6,14,12,3),
            new("Poste",Kind.Public,24,26,11,8,2),
            new("Chez Alma",Kind.Boutique,11,-6,12,8,3,180),
            new("Le Clairon",Kind.Maison,25,-6,11,8,4,180),
            new("Serres du Canal",Kind.Boutique,-43,-6,16,10,2,180),
            new("Outillage",Kind.Atelier,-62,-6,16,10,2,180),
            new("Armurerie",Kind.Atelier,-79,-6,12,11,2,180),
            new("Le Casse",Kind.Boutique,-43,-26,14,10,2,180),
            new("Garage",Kind.Atelier,-63,-26,19,12,2,180),
            new("Concessionnaire",Kind.Atelier,-80.1f,-32.2f,14,9.4f,1,180),
            new("Cité des Forges",Kind.Bloc,-79.5f,7,14,11,5),
            new("Les Forges B",Kind.Bloc,-60,8,17,10,4),
            new("Les Forges C",Kind.Bloc,-70,29,24,10,5),
            new("Maison de quartier",Kind.Public,-49,29,11,9,2),
            new("Le Silo",Kind.Nuit,50,6,15,13,3),
            new("Casino Bellevue",Kind.Nuit,71,6,21,14,3),
            new("Velours",Kind.Nuit,51,-6,17,13,2,180),
            new("Bar du Port",Kind.Nuit,72,-6,16,11,2,180),
            new("Hôtel des Bains",Kind.Bloc,54,30,18,11,4),
            new("Les Pêcheurs",Kind.Maison,73,31,12,9,3),
            new("Les Pins",Kind.Villa,-74,53,13,10,2),
            new("La Verrière",Kind.Villa,-49,55,16,10,2),
            new("Belvédère",Kind.Villa,-23,52,16,10,2),
            new("Les Roches",Kind.Villa,0,54,14,11,2),
            new("La Passerelle",Kind.Villa,26,53,13,11,2),
            new("Le Moulin",Kind.Maison,49,53,12,10,3),
            new("Le Saule",Kind.Maison,71,53,14,10,3),
            new("Halle des taxis",Kind.Atelier,15,-23,19,10,1,180),
            new("Les Marées",Kind.Maison,37,-30,11,10,2,180),
            new("Les Alizés",Kind.Maison,55,-31,12,10,2,180),
            new("La Longère",Kind.Maison,74,-30,15,10,2,180),
            new("Les Acacias",Kind.Maison,76,-53,11,10,2,180),
            new("Les Arcades",Kind.Maison,59,-52,11,10,3,180),
            new("L’Écluse",Kind.Maison,41,-54,10,9,2,180),
            new("Les Toits noirs",Kind.Maison,20,-52,13,9,3,180),
            new("Les Toits rouges",Kind.Maison,1,-53,13,9,2,180),
            new("Dépôt municipal",Kind.Atelier,-21,-52,21,10,2,180),
            new("Les Ateliers",Kind.Atelier,-51,-52,22,12,2,180),
            new("Entrepôts",Kind.Atelier,-77,-52,18,11,2,180)
        };
        // Décalage local et largeur des portes de livraison côté boulevard.
        // Les locaux sont fermés. Le parvis s'arrête au bord de la chaussée.
        internal static readonly (string building,float x,float width)[] LoadingBays={
            ("Entrepôts",-5.7f,3.4f),("Entrepôts",0,3.4f),("Entrepôts",5.7f,3.4f),
            ("Les Ateliers",0,6.5f),("Dépôt municipal",3,3.8f),("Dépôt municipal",7.5f,3.8f)
        };

        // Véhicules le long des rues, utilisés aussi pour le raccord au guidage.
        internal static readonly Vector2[] Parked={
            new(-77,2.2f),new(-56,-2.2f),new(-39,2.2f),new(24,-2.2f),
                new(46,2.2f),new(69,-2.2f),new(-58,-22.37f),new(4,-19.36f),
                new(-20,43),new(60,43),new(72,-48),new(-43.4f,-48)};

        // Traversées de quartier sur les deux axes. La petite rue de la
        // gare a son propre pavage et son passage face à la venelle du jardin.
        internal static readonly Vector2[] Crossings={
            new(-62.4f,0),new(-51.1f,0),new(-25.68f,0),new(18.27f,0),new(40.27f,0),new(80.73f,0),
            new(-80.1f,-21),new(-63,-21),new(15,-18),new(-62.8f,23),new(24,22),new(55,25),new(55.6f,-24),
            new(ForgesLane,45),new(-10.6f,45),new(18.3f,45),new(39.4f,-46),new(-66,-46),new(-34.48f,-46),
            new(-47.5f,PassageZ),new(-29.95f,PassageZ)};
        internal const float PassageZ=17.5f;
        internal static bool Crosses(Vector2 point,Vector4 lane,bool vertical)
        {
            float offset=vertical?point.y:point.x;
            return (vertical?point.x:point.y)==lane.x&&offset>=lane.y&&offset<=lane.z;
        }
        internal static int BandCount(float width)=>Mathf.RoundToInt(width/.89f);
        internal static float BandHeight(float width,int index)=>
            (width-.74f)*((float)index/(BandCount(width)-1)-.5f);

        // x ou z constant, début et fin de la chaussée, largeur.
        internal static readonly Vector4[] EastWest={
            new(0,-89.4f,-24,6.4f),new(0,1,85,6.4f),
            new(45,-89.4f,85,6.4f),new(-46,-89.4f,85,6.4f),
            new(-21,-89.4f,-29.95f,5.4f),new(-18,-30,-26,4.86f),new(-18,1,36,4.86f),
            new(23,-89.4f,-47.5f,5.4f),new(22,13,36,4.8f),new(25,36,85,5.6f),new(-24,28.2f,85,5.6f)
        };
        // Sentiers entre boulevard et chemin de halage. Les mêmes axes servent
        // au sol, à la carte et au calcul de trajet, largeur utile comprise.
        internal const float Towpath=69f;
        // Venelle entre la cité et la Maison de quartier, puis retour sous le porche.
        internal const float ForgesLane=-56.25f, ForgesRadius=.92f;
        internal static Lot Forges=>System.Array.Find(Lots,lot=>lot.name=="Maison de quartier");
        internal static float ForgesTurn=>Forges.z-1.72f;
        internal static readonly Vector4[] QuayPaths={
            new(-89.4f,45,Towpath,2.12f),new(-33,45,Towpath,1.92f),
            new(15,45,Towpath,2.22f),new(82.7f,45,Towpath,2.08f),
            new(-66,-Towpath,-46,2.46f),new(-34.48f,-Towpath,-46,2.11f),
            new(11.45f,-Towpath,-46,2.01f),new(85,-Towpath,-46,2.18f)
        };
        internal static readonly Vector4[] NorthSouth={
            new(-29.95f,-46,45,5.6f),new(36,-24,45,6.6f),new(14,0,45,4.35f),
            new(-47.5f,0,23,4.4f),new(85,-46,45,5.3f),new(-89.4f,-46,45,4.15f),
            new(28.2f,-46,-18,4.5f)
        };

        internal static readonly (float west,float east,float south,float north,float radius)[] Gardens={
            (-23.6f,-15.2f,35.1f,39.8f,1.93f),
            (-13.4f,4.8f,35.1f,39.8f,1.82f),
            (17.1f,31.7f,35,39.9f,1.57f),
            (1.1f,11.3f,15.2f,20.8f,2.24f),
            (39.32f,44,29,39.9f,.66f),
            (1.1f,11.6f,-41.45f,-34.1f,.38f),
            (13.4f,24.2f,-41.45f,-34.1f,2.47f),
            (43.2f,48.3f,-40.9f,-30,2.29f)
        };

        // Les visiteurs déconnectés aussi gardent leur dernière position dans le monde.
        internal static bool InBounds(Vector3 p) => Mathf.Abs(p.x)<=X && Mathf.Abs(p.z)<=Z && p.y>-.45f && p.y<6;

        // Numérotation commune du téléphone, du radar et des grilles physiques.
        internal const int Tools=6,Nursery=10,Blason=11,Bagagerie=12,Bellevue=13,SiloId=14,Velours=15;
        internal static readonly int[] TimedDoors={Tools,Nursery,Blason,Bagagerie,Bellevue,SiloId,Velours};
        internal static readonly Lot[] DoorLots=LocateDoors();
        internal static Lot Silo=>DoorLots[SiloId];
        internal static bool Evening(int id)=>id>=Bellevue&&id<=Velours;
        internal static bool Supplier(int id)=>id==Tools||id>=Nursery&&id<=Bagagerie;
        static Lot[] LocateDoors()
        {
            var doors=new Lot[Velours+1];
            foreach(int id in TimedDoors)
            {
                string label=id switch{
                    Tools=>"Outillage",Nursery=>"Serres du Canal",Blason=>"Armurerie",
                    Bagagerie=>"Le Casse",Bellevue=>"Casino Bellevue",SiloId=>"Le Silo",Velours=>"Velours",
                    _=>throw new System.InvalidOperationException("Porte sans adresse")
                };
                doors[id]=System.Array.Find(Lots,lot=>lot.name==label);
                if(doors[id].name==null)throw new System.InvalidOperationException(label);
            }
            return doors;
        }

        internal static bool OnThreshold(Lot lot,Vector3 p)
        {
            float depth=lot.yaw==180?lot.z-p.z:p.z-lot.z;
            return Mathf.Abs(p.x-lot.x)<1.72f && depth>=-.4f && depth<0;
        }

        internal static bool Free(Vector3 p,bool unlocked)
        {
            if(!InBounds(p))return false;
            if(Station.Inside(p) || (p.x>=-22.9f && p.x<=-20.64f && p.z< -21.93f && p.z> -29.5f))
                return Station.Walkable(p,unlocked);
            if(p.x> -8.8f && p.x<1 && p.z> -30 && p.z< -22)return false;
            if(p.y>1.6f)return false;
            foreach(var lot in Lots)
            {
                if(lot.kind==Kind.Entresol||lot.name=="Halle des taxis")continue;
                if(lot.PublicRoom)
                {
                    if(!lot.Contains(p))continue;
                    // Seules les salles publiques sont libres. Les réserves et le
                    // dos des comptoirs ne sont pas des positions de visiteur.
                    bool side=lot.yaw==-90;
                    float lateral=side?Mathf.Abs(p.z-lot.z):Mathf.Abs(p.x-lot.x);
                    float depth=side?lot.x-p.x:lot.yaw==180?lot.z-p.z:p.z-lot.z;
                    // Les deux ateliers ont des allées de part et d’autre des postes de travail.
                    if(lot.name=="Garage" && Garage.Occupied(lot.x-p.x,depth))return false;
                    if(lot.name=="Serres du Canal" && depth>5.79f && lateral<.9f)return false;
                    if(lot.name=="Le Silo" && ((p.x<lot.x-2.408f && depth<1.833f) ||
                        (lateral>6.353f && depth>2.21f)))return false;
                    if((lot.name=="Armurerie"||lot.name=="Le Casse")&&depth<1.42f&&lateral>1.7f)return false;
                    if((lot.name=="Armurerie"&&lateral>4.25f) || (lot.name=="Le Casse"&&lateral>5.20f) ||
                       (lot.name=="Casino Bellevue"&&lateral>7.80f) ||
                       (lot.name=="Velours"&&lateral>7.35f))return false;
                    if(lot.name=="Maison de quartier" && lateral>3.85f)return false;
                    float doorway=lot.name switch{"Maison de quartier"=>1.32f,"Garage"=>1.24f,"Chez Alma" or "Bar du Port"=>1.19f,"Le Silo" or "Casino Bellevue" or "Velours" or "Armurerie" or "Le Casse"=>1.39f,_=>1.1f};
                    if(lateral>lot.w/2-.22f || depth>lot.VisitorDepth ||
                        (depth<.20f && lateral>doorway))return false;
                    continue;
                }
                if(lot.kind==Kind.Hall)
                {
                    float lateral=Mathf.Abs(p.x-lot.x),depth=p.z-lot.z;
                    if(lateral<lot.w/2 && depth>0 && depth<lot.d &&
                       (lateral>lot.w/2-.25f||depth>lot.d-.24f||(depth<1.4f&&lateral>1.34f)))return false;
                    continue;
                }
                if(lot.name=="Concessionnaire")
                {
                    float lateral=Mathf.Abs(p.x-lot.x),depth=lot.z-p.z;
                    if(lateral<lot.w/2 && depth>0 && depth<lot.d &&
                       (lateral>lot.w/2-.18f||depth>lot.VisitorDepth||(depth<.18f&&lateral>1.14f)||
                        (lateral<1.48f&&depth>5.88f)))return false;
                    continue;
                }
                Vector3 c=lot.Center;
                if(Mathf.Abs(c.x-p.x)<lot.Width*.5f-.08f && Mathf.Abs(c.z-p.z)<lot.Depth*.5f-.08f)return false;
            }
            return true;
        }
    }
}
