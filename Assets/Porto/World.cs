using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    [Serializable] public sealed class Member
    {
        public string id;
        public int cash;
        // 0 = aucune pile. Les poches sont numérotées de 1 à Capacity sur disque.
        public int looseGrams, loosePocket;
        public bool HoldsLoose(int index) => looseGrams>0 && index==loosePocket-1;
        public bool canManage = true;
        // The master switch preserves the meaning of early saves; individual toggles are additive.
        public const int Funds=1, Furniture=2, Branding=4, All=7;
        public int denied;
        public bool Allows(int permission) => canManage && (denied&permission)==0;
        public void Toggle(int permission)
        {
            int current=canManage?denied:All;
            denied=permission==0?(current==0?All:0):current^permission;
            canManage=denied!=All;
        }
        public Vector3 pos = new Vector3(-6, .08f, -3.35f);
        public float yaw = 180;
        public int look;
    }

    [Serializable] public sealed class Furnishing
    {
        // A single instance lives in the bag, at the delivery point or in the room.
        public const int Placed = -1, Delivery = -2;
        public int id, kind, slot, support;
        public int change; // Version locale de la pose et des attaches, transmise aux invités.
        public string holder;
        public Vector3 pos;
        public float yaw;
        public int Width => kind == 4 ? 2 : 1;
    }

    [Serializable] public sealed partial class World
    {
        public const int MaxDay=1000000,MaxFunds=10000000,MaxSequence=1000000;
        public const float Left=-5.25f,Right=-1.35f,Bottom=-13.65f,Top=-6.4f;
        public const int DecorStart=5, GreenStart=10, GreenShop=2, Arch=GreenStart+4;
        public static readonly string[] Names = {"Étagère","Caisse","Chaise","Lampadaire","Armoire",
            "Cactus","Tube néon","Enceinte","Sculpture","Borne arcade",
            "Silex","Schiste","Silex + Voûte","Schiste + Voûte","Voûte"};
        public static readonly int[] Cost = {30, 5, 12, 18, 45, 6, 14, 18, 24, 38, 12, 16, 20, 24, 8};
        public static readonly Vector3[] Size = {
            new Vector3(1.4f,1.8f,.55f),new Vector3(.45f,.35f,.4f),new Vector3(.55f,1,.55f),
            new Vector3(.45f,1.6f,.45f),new Vector3(1.8f,2,.65f),
            new Vector3(.52f,.92f,.52f),new Vector3(.32f,1.48f,.32f),new Vector3(.58f,.86f,.48f),
            new Vector3(.52f,1.02f,.52f),new Vector3(.76f,1.8f,.72f),
            new Vector3(.96f,1.60f,.96f),new Vector3(.96f,1.68f,.96f),
            new Vector3(.96f,2.06f,.96f),new Vector3(.96f,2.14f,.96f),new Vector3(.548f,.452f,.536f)
        };
        // Cinq choix pour chacune des cinq finitions. 0 conserve les sauvegardes antérieures.
        public int interior;
        static readonly int[] weights={1,5,25,125,625};
        public const int Interiors=3125;
        public static int Finish(int style,int part) => style/weights[part]%5;
        public static int ChangeFinish(int style,int part,int option) =>
            style+(option-Finish(style,part))*weights[part];
        public string Renovate(Member editor,int initial,int style)
        {
            if(org=="" || !unlocked || !editor.Allows(Member.Furniture))return "Aménagement non autorisé";
            if(initial!=interior)return "Le logement a changé. Rouvre la rénovation.";
            if(style<0 || style>=Interiors)return "Finition inconnue";
            interior=style;
            return null;
        }
        public int version = 1, next = 1, table, day = 1, emblem, ink, revision;
        public string title, owner, org = "";
        public List<Decal> decals=new List<Decal>();
        // Absent des mondes d’origine. Leurs meubles et leurs collisions gardent le plan initial.
        public bool loft;
        // Le lecteur précédent bloque une version future au lieu de restaurer un secours plus ancien.
        internal bool HasNurseryItems=>items!=null && items.Exists(i=>i!=null && i.kind>=GreenStart);
        internal World ForDisk()
        {
            if(!HasNurseryItems)return this;
            var copy=(World)MemberwiseClone();
            copy.version=3;
            return copy;
        }
        public int Capacity => loft ? 18 : 36;
        public float FloorY => loft ? Station.Height : 0;
        public float West => loft ? Station.Offset.x+Station.West+StudioFloor.Trim : Left;
        public float East => loft ? Station.Offset.x+Station.East-StudioFloor.Trim : Right;
        public float South => loft ? Station.Offset.z+Station.South+StudioFloor.Trim : Bottom;
        public float North => loft ? Station.Offset.z+Station.North-StudioFloor.Trim : Top;
        public bool unlocked, visited, slept, deposited, arranged, bought;
        public float minute = 8 * 60;
        public List<Member> people = new List<Member>();
        public List<Furnishing> items = new List<Furnishing>();
        // D51. Le service traverse minuit, indépendamment de la nuit du joueur.
        public bool VenuesOpen => minute >= 23*60 || minute < 5*60;
        internal bool DoorOpen(int id)=>CityPlan.Evening(id)?VenuesOpen:!CityPlan.Supplier(id)||ShopOpen;
        // Le battant reste en retrait jusqu'au passage de la capsule. Même dans
        // cet intervalle, l'hôte et le contrôleur local refusent le demi-tour.
        internal int BlockedVenue(Vector3 from,Vector3 to)
        {
            if(!loft)return 0;
            // Le dernier achat reste autorisé à la caisse. Dès la sortie, le
            // visiteur ne peut plus rentrer pendant la course du rideau.
            if(!ShopOpen)
            {
                if(Access.InShop(to)&&!Access.InShop(from))return 2;
                if(Access.InDecor(to)&&!Access.InDecor(from))return 3;
            }
            foreach(int id in CityPlan.TimedDoors)
            {
                if(DoorOpen(id))continue;
                var lot=CityPlan.DoorLots[id];
                if(lot.Contains(to)&&!lot.Contains(from))return id;
            }
            return 0;
        }
        public bool ShopOpen => minute >= 420 && minute < 1320;
        public bool Night => minute >= 1320 || minute < 420;
        public string Clock => $"{(int)minute / 60:00}:{(int)minute % 60:00}";
        public static int Quorum(int online) => online <= 1 ? 1 : 2;

        public Member Person(string id)
        {
            foreach(var m in people)if(m.id==id)return m;
            return null;
        }
        public Member Join(string id)
        {
            var m = Person(id);
            if (m != null) return m;
            if (people.Count >= 32) return null;
            m = new Member { id=id, cash=people.Count==0 ? 100 : 0, look=people.Count==0 ? 0 : people.Count+1 };
            if(loft){m.pos=Station.Park;m.yaw=180;}
            if (people.Count==0) owner=id;
            people.Add(m);
            return m;
        }
        public void Advance(float seconds)
        {
            minute+=seconds;
            while (minute>=1440) { minute-=1440; if(day<MaxDay)day++; }
        }

        public Furnishing At(string who, int slot)
        {
            if (slot<0 || slot>=Capacity) return null;
            foreach(var i in items)
                if(i.holder==who && i.slot>=0 && slot>=i.slot && slot<i.slot+i.Width)return i;
            return null;
        }
        public int Space(string who, int width)
        {
            for (int s=0;s<Capacity;s++)
                if (Available(who,s) && (width==1 || (s%9<8 && Available(who,s+1)))) return s;
            return -1;
        }
        public bool CanMove(Furnishing i) => i!=null && !items.Exists(x=>x.support==i.id);
        // Le comptoir valide le panier avant le premier débit. Les prix restent ceux du monde.
        public string Checkout(Member m,int store,string packed,bool delivery)
        {
            const string invalid="Panier incorrect";
            if(store<0 || store>(loft?GreenShop:1) || string.IsNullOrEmpty(packed)||packed.Length>Names.Length*4)return invalid;
            string[] fields=packed.Split(',');
            // Accepter aussi les paniers à dix entrées des deux magasins historiques.
            if(fields.Length!=Names.Length && (fields.Length!=GreenStart || store==GreenShop))return invalid;
            int cost=0;
            var order=new List<Furnishing>();
            var used=new bool[Capacity];
            if(!delivery)for(int j=0;j<used.Length;j++)used[j]=!Available(m.id,j);
            // Les armoires ont besoin de deux cases contiguës. Les placer avant les petits objets.
            for(int pass=0;pass<fields.Length;pass++)
            {
                int kind=pass==0?4:pass<=4?pass-1:pass;
                if(!int.TryParse(fields[kind],System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture,out int count)||count<0||count>128)return invalid;
                if(count==0)continue;
                if(kind/DecorStart!=store)return invalid;
                if(items.Count+order.Count+count>128||next+order.Count+count>MaxSequence)return "Limite de mobilier atteinte";
                cost+=count*Cost[kind];
                if(cost>m.cash)return "Espèces insuffisantes";
                for(int n=0;n<count;n++)
                {
                    var obj=new Furnishing{kind=kind,id=next+order.Count,holder=m.id,slot=Furnishing.Delivery};
                    if(!delivery)
                    {
                        int s=0;
                        while(s<Capacity&&(used[s]||obj.Width==2&&(s%9==8||used[s+1])))s++;
                        if(s>=Capacity)return "Inventaire plein • essaie la livraison";
                        obj.slot=s;
                        for(int j=s;j<s+obj.Width;j++)used[j]=true;
                    }
                    order.Add(obj);
                }
            }
            if(order.Count==0)return invalid;
            items.AddRange(order);
            next+=order.Count;
            m.cash-=cost;
            bought=true;
            return null;
        }
        public string Buy(Member m,int kind,bool delivery)
        {
            if (kind<0 || kind>=Names.Length || (!loft && kind>=GreenStart)) return "Produit inconnu";
            int price=Cost[kind];
            if (m.cash<price) return "Espèces insuffisantes";
            if (items.Count>=128 || next>=MaxSequence) return "Limite de mobilier atteinte";
            var item=new Furnishing {kind=kind,holder=m.id};
            item.slot=Space(m.id,item.Width);
            if (delivery) item.slot=Furnishing.Delivery;
            else if(item.slot<0) return "Inventaire plein • essaie la livraison";
            item.id=next++;
            m.cash-=price;
            items.Add(item);
            bought=true;
            return null;
        }
        public string Transfer(Member m,int amount)
        {
            if(amount==0 || amount < -table || amount > m.cash) return "Solde insuffisant";
            if(table+amount>MaxFunds || m.cash-amount>MaxFunds)return "Plafond atteint";
            if(amount<0 && !m.Allows(Member.Funds)) return "Retrait désactivé par le patron";
            m.cash-=amount;
            table+=amount;
            if(amount>0) deposited=true;
            return null;
        }
        public string Take(Member m,Furnishing i)
        {
            if (i==null || i.slot>=0 || (i.slot==-2 && i.holder!=m.id)) return "Objet indisponible";
            if (i.slot==-1 && !m.Allows(Member.Furniture)) return "Accès restreint";
            if (!CanMove(i)) return "Vide l’étagère avant de la déplacer";
            int slot=Space(m.id,i.Width);
            if(slot<0) return "Pas assez de place dans le sac";
            if(i.support!=0)items.Find(parent=>parent.id==i.support).change++;
            i.holder=m.id; i.slot=slot; i.support=0; i.change++;
            return null;
        }
        public string Move(Member m,Furnishing i,int dest)
        {
            if (i==null || i.slot<0 || i.holder!=m.id || dest<0 || dest>=Capacity || dest%9+i.Width>9) return "Emplacement impossible";
            // Les deux articles viennent du même sac. Les ensembles ont le prix de leurs pièces.
            var target=At(m.id,dest);
            if(loft && target!=null && (i.kind==Arch || target.kind==Arch))
            {
                var pot=i.kind==Arch?target:i;
                if(pot.kind==GreenStart || pot.kind==GreenStart+1)
                {
                    items.Remove(i.kind==Arch?i:target);
                    pot.kind+=2;
                    pot.slot=dest;
                    pot.change++;
                    return null;
                }
            }
            for(int s=dest;s<dest+i.Width;s++)
            {
                var other=At(m.id,s);
                if(m.HoldsLoose(s) || other!=null && other!=i) return "Choisis une case libre";
            }
            i.slot=dest;
            return null;
        }
        [NonSerialized] StudioFloor.Routes studioRoutes;

        internal bool KeepsAccess(int kind,Vector3 pos,float yaw,int support,int skip=0,List<Presence> online=null) =>
            !loft || support!=0 || (studioRoutes??=new StudioFloor.Routes()).Reachable(this,kind,pos,yaw,skip,online);

        public string Place(Member m,Furnishing i,Vector3 pos,float yaw,int support,List<Presence> online=null)
        {
            if(i==null || i.slot<0 || i.holder!=m.id) return "Objet indisponible";
            if(!m.Allows(Member.Furniture)) return "Placement désactivé par le patron";
            if(!Fits(i.kind,pos,yaw,support)) return "Emplacement occupé ou hors zone";
            if(!KeepsAccess(i.kind,pos,yaw,support,0,online))return "Laisse un passage libre";
            if(support!=0)items.Find(parent=>parent.id==support).change++;
            i.pos=pos; i.yaw=yaw; i.slot=-1; i.support=support;i.change++;
            arranged=true;
            return null;
        }
        public string MoveRack(Member m,Furnishing rack,Vector3 pos,float yaw,List<Presence> online=null)
        {
            if(rack==null || rack.kind!=0 || rack.slot!=Furnishing.Placed || !items.Contains(rack))
                return "Étagère indisponible";
            if(!m.Allows(Member.Furniture))return "Aménagement désactivé";
            if(!Fits(0,pos,yaw,0,rack.id))return "Emplacement occupé ou hors zone";
            if(!KeepsAccess(0,pos,yaw,0,rack.id,online))return "Laisse un passage libre";
            // Les huit attaches sont entièrement dans l’empreinte du meuble.
            // Recalculer depuis la grille locale évite la dérive à chaque rotation.
            var from=Quaternion.Euler(0,-rack.yaw,0);
            var to=Quaternion.Euler(0,yaw,0);
            foreach(var box in items)
            {
                if(box.support!=rack.id)continue;
                var local=from*(box.pos-rack.pos);
                float level=Mathf.Round((local.y-.18f)/.52f);
                box.pos=pos+to*new Vector3(local.x<0?-.31f:.31f,.18f+level*.52f,0);
                box.yaw=yaw;
            }
            rack.pos=pos;rack.yaw=yaw;rack.change++;
            return null;
        }

        public bool Fits(int kind,Vector3 pos,float yaw,int support,int skip=0)
        {
            if(kind<0 || kind>=Names.Length || !Finite(pos) || !Finite(yaw)) return false;
            if(support!=0)
            {
                var parent=items.Find(x=>x.id==support && x.slot==-1 && x.kind==0);
                if(parent==null || kind!=1) return false;
                var local=Quaternion.Euler(0,-parent.yaw,0)*(pos-parent.pos);
                int level=Mathf.RoundToInt((local.y-.18f)/.52f);
                if (level<0 || level>3 || Mathf.Abs(local.y-(.18f+.52f*level))>.02f ||
                    Mathf.Abs(Mathf.Abs(local.x)-.31f)>.02f || Mathf.Abs(local.z)>.02f ||
                    Mathf.Abs(Mathf.DeltaAngle(yaw,parent.yaw))>.1f) return false;
            }
            else if(Mathf.Abs(pos.y-FloorY)>.001f) return false;
            var a=Quaternion.Euler(0,yaw,0);
            var size=Size[kind]*.5f;
            var right=a*Vector3.right; var front=a*Vector3.forward;
            float dx=Mathf.Abs(right.x)*size.x+Mathf.Abs(front.x)*size.z;
            float dz=Mathf.Abs(right.z)*size.x+Mathf.Abs(front.z)*size.z;
            if (pos.x-dx<West || pos.x+dx>East || pos.z-dz<South || pos.z+dz>North) return false;
            // Le support est déjà vérifié, sans réévaluer les trajets au chargement.
            if(loft && support==0 && !StudioFloor.Clear(pos,right,front,size,dx,dz))return false;
            foreach(var b in items)
            {
                if (b.slot!=-1 || b.id==skip || b.id==support || (skip!=0 && b.support==skip)) continue;
                if (pos.y>=b.pos.y+Size[b.kind].y-.005f || b.pos.y>=pos.y+size.y*2-.005f) continue;
                var rot=Quaternion.Euler(0,b.yaw,0);
                var r=rot*Vector3.right; var f=rot*Vector3.forward; var ext=Size[b.kind]*.5f;
                bool Gap(Vector3 axis) => Mathf.Abs(Vector3.Dot(pos-b.pos,axis)) >=
                    Mathf.Abs(Vector3.Dot(axis,right))*size.x+Mathf.Abs(Vector3.Dot(axis,front))*size.z+
                    Mathf.Abs(Vector3.Dot(axis,r))*ext.x+Mathf.Abs(Vector3.Dot(axis,f))*ext.z-.002f;
                if(!Gap(right)&&!Gap(front)&&!Gap(r)&&!Gap(f)) return false;
            }
            return true;
        }
        public static bool Finite(float v) => !float.IsNaN(v) && !float.IsInfinity(v);
        public static bool Finite(Vector3 p) => Finite(p.x)&&Finite(p.y)&&Finite(p.z);
        public bool Valid()
        {
            if(version!=(loft?2:1) || interior<0 || interior>=Interiors || !Finite(minute) || minute<0 || minute>=1440 || day<1 || day>MaxDay ||
                title==null || title.Length>32 || string.IsNullOrEmpty(owner) || org==null || org.Length>24 ||
                people==null || people.Count<1 || people.Count>32 || items==null || items.Count>128 ||
                !Decal.ValidSet(decals) || ink<0 || ink>=5 || emblem<0 || emblem>=4 || next<1 || next>MaxSequence || table<0 || table>MaxFunds) return false;
            var ids=new HashSet<string>();
            foreach (var m in people)
                if (m==null || string.IsNullOrEmpty(m.id) || m.id.Length>64 || !ids.Add(m.id) || m.cash<0 ||
                    m.denied<0 || m.denied>Member.All || m.cash>MaxFunds || !Finite(m.pos) || (loft ? !CityPlan.InBounds(m.pos) && !OnRoof(m.pos) : m.pos.sqrMagnitude>2500) || !Finite(m.yaw) || !Wardrobe.IsValid(m.look)) return false;
            if(!ids.Contains(owner)) return false;
            var seen=new HashSet<int>(); var used=new HashSet<string>();
            if(!ValidDrum(used))return false;
            foreach(var i in items)
            {
                if(i==null || i.kind<0 || i.kind>=Names.Length || (!loft && i.kind>=GreenStart) || i.id<=0 || i.id>=next || !seen.Add(i.id) || !ids.Contains(i.holder) ||
                    !Finite(i.pos) || !Finite(i.yaw) || i.slot< -2 || i.slot>=Capacity || (i.slot!=-1 && i.support!=0)) return false;
                if(i.slot<0) continue;
                if(i.slot%9+i.Width>9) return false;
                for(int s=i.slot;s<i.slot+i.Width;s++) if(!used.Add(i.holder+"/"+s)) return false;
            }
            foreach(var i in items) if(i.slot==-1 && !Fits(i.kind,i.pos,i.yaw,i.support,i.id)) return false;
            return true;
        }
    }
}
