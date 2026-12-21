using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    // D114. Repère du studio, sans dépendre du décor chargé par la caméra.
    // La validation du monde doit aussi fonctionner depuis l'écran des sauvegardes.
    internal static class StudioFloor
    {
        internal const float Trim=.071f;
        const float West=Station.West, East=Station.East, South=Station.South, North=Station.North;
        internal readonly struct Area
        {
            internal readonly float x,z,rx,rz;
            internal readonly float sill;
            internal Area(float x,float z,float width,float depth,float sill=0)
            {
                this.x=x;this.z=z;rx=width*.5f;rz=depth*.5f;this.sill=sill;
            }
            internal bool Intersects(Vector3 p,Vector3 right,Vector3 front,Vector3 half,float dx,float dz)
            {
                float a=p.x-x,b=p.z-z;
                // Séparation sur les deux axes de la pièce et les deux axes du meuble.
                return Abs(a)<rx+dx-.001f && Abs(b)<rz+dz-.001f &&
                    Abs(a*right.x+b*right.z)<half.x+rx*Abs(right.x)+rz*Abs(right.z)-.001f &&
                    Abs(a*front.x+b*front.z)<half.z+rx*Abs(front.x)+rz*Abs(front.z)-.001f;
            }
        }

        // Dimensions des volumes de Rooms.Studio, Literie, Bureau et Patina.
        // Le linge suspendu dégage le sol pour un meuble bas.
        static readonly Area[] fixtures={
            new(-6,-10,1.60f,.90f),new(-6,-11.03f,.55f,.53f),
            new(Station.BedX-.021f,Station.BedZ,2.108f,1.424f),
            new(-5.28f,South+.183f,.624f,.304f,1.001f),
            new(East-.067f,North-1.42f,.12f,1.46f),
            new(-7.395f,North-.36f,.61f,.72f),new(-5.745f,North-.33f,2.65f,.66f),
            new(-4.944f,North-.372f,.735f,.744f), // Poignée saillante du four
            new(West+2.20f,North-.90f,.106f,1.81f),
            new(West+.57f,North-1.84f,1.14f,.126f),
            new(West+2.11f,North-1.84f,.26f,.126f),
            new(West+.865f,North-.265f,.042f,.39f),
            new(West+.22f,North-1.412f,.44f,.61f),
            new(West+1.658f,North-.38f,.414f,.617f)
        };
        // Zones de service. Le colis n'a pas de collision et peut arriver plus tard.
        // Le palier, le receveur et la position de lever doivent rester traversables.
        internal static readonly Area[] service={
            new(West+.636f,Station.GateZ,1.272f,1.06f),
            new(-9.85f,-10.45f,.63f,.56f),
            new(-5.12f,-11.04f,.62f,.62f),
            new(West+.44f,North-.45f,.81f,.81f),
            new(West+1.56f,North-1.84f,.84f,.66f)
        };

        internal static bool Clear(Vector3 p,Vector3 right,Vector3 front,Vector3 half,float dx,float dz)
        {
            p-=Station.Offset;
            foreach(var a in fixtures)
                if(half.y*2>a.sill && a.Intersects(p,right,front,half,dx,dz))return false;
            foreach(var a in service)
                if(a.Intersects(p,right,front,half,dx,dz))return false;
            return true;
        }

        // Une pose au ras du mur ne doit pas perdre le dernier quart de mètre
        // quand la grille ou la projection du rayon dépasse le bord.
        internal static Vector3 AgainstWall(Vector3 p,int kind,float yaw)
        {
            var half=World.Size[kind]*.5f;
            float c=Abs(Cos(yaw*Deg2Rad)),s=Abs(Sin(yaw*Deg2Rad));
            float dx=half.x*c+half.z*s+.002f,dz=half.z*c+half.x*s+.002f;
            p-=Station.Offset;
            p.x=Clamp(p.x,West+Trim+dx,East-Trim-dx);
            p.z=Clamp(p.z,South+Trim+dz,North-Trim-dz);
            // Au droit d'un équipement mural, arrêter l'aperçu sur sa face.
            foreach(var a in fixtures)
            {
                if(half.y*2<=a.sill)continue;
                if(a.x+a.rx>=East-Trim && Abs(p.z-a.z)<dz+a.rz && p.x>a.x-a.rx-dx)
                    p.x=a.x-a.rx-dx;
                if(a.z+a.rz>=North-Trim && a.rz<.5f && Abs(p.x-a.x)<dx+a.rx && p.z>a.z-a.rz-dz)
                    p.z=a.z-a.rz-dz;
            }
            return p+Station.Offset;
        }

        // Simuler les passages AVANT la pose. Les volumes réservés restent
        // traversables. Une rangée de meubles peut fermer une issue sans qu'aucun
        // d'entre eux ne touche le seuil. Les sondes suivent la capsule de 55 cm.
        internal sealed class Routes
        {
            const float Step=.10f,Radius=.282f,StartX=-11.3f,StartZ=-13.9f;
            const int W=107,H=79;
            readonly byte[] walls=new byte[W*H],state=new byte[W*H];
            readonly int[] queue=new int[W*H];

            public Routes()
            {
                foreach(var a in fixtures)Stamp(walls,a.x,a.z,a.rx,a.rz,0);
            }
            static int Index(float x,float z)=>RoundToInt((z-StartZ)/Step)*W+RoundToInt((x-StartX)/Step);
            static void Stamp(byte[] cells,float x,float z,float rx,float rz,float yaw)
            {
                float c=Cos(yaw*Deg2Rad),s=Sin(yaw*Deg2Rad);
                float dx=Abs(c)*rx+Abs(s)*rz+Radius,dz=Abs(s)*rx+Abs(c)*rz+Radius;
                int x0=Max(0,FloorToInt((x-dx-StartX)/Step)),x1=Min(W-1,CeilToInt((x+dx-StartX)/Step));
                int z0=Max(0,FloorToInt((z-dz-StartZ)/Step)),z1=Min(H-1,CeilToInt((z+dz-StartZ)/Step));
                for(int j=z0;j<=z1;j++)
                for(int i=x0;i<=x1;i++)
                {
                    float u=StartX+i*Step-x,v=StartZ+j*Step-z;
                    float a=Max(0,Abs(u*c-v*s)-rx),b=Max(0,Abs(u*s+v*c)-rz);
                    if(a*a+b*b<Radius*Radius)cells[j*W+i]=1;
                }
            }
            void Block(int kind,Vector3 p,float yaw)
            {
                p-=Station.Offset;
                Stamp(state,p.x,p.z,World.Size[kind].x*.5f,World.Size[kind].z*.5f,yaw);
            }
            int tail;
            void Offer(int i)
            {
                if(state[i]!=0)return;
                state[i]=2;queue[tail++]=i;
            }
            bool Reached(float x,float z)=>state[Index(x,z)]==2;
            bool Near(float x,float z,float r)
            {
                int n=CeilToInt(r/Step);
                int x0=RoundToInt((x-StartX)/Step),z0=RoundToInt((z-StartZ)/Step);
                for(int j=Max(0,z0-n);j<=Min(H-1,z0+n);j++)
                for(int i=Max(0,x0-n);i<=Min(W-1,x0+n);i++)
                {
                    float u=StartX+i*Step-x,v=StartZ+j*Step-z;
                    if(u*u+v*v<r*r && state[j*W+i]==2)return true;
                }
                return false;
            }
            // Laisser la tablette visible depuis le palier, même avec une armoire en biais.
            // Ce contrôle ne concerne que les nouvelles poses, jamais la relecture des saves.
            static readonly Area screen=new(West+.36f,Station.TabletZ,.72f,.66f,1.28f);
            internal bool Reachable(World world,int kind,Vector3 p,float yaw,int skip,
                System.Collections.Generic.List<Presence> online)
            {
                if(World.Size[kind].y>screen.sill)
                {
                    var rot=Quaternion.Euler(0,yaw,0);
                    var right=rot*Vector3.right;
                    var front=rot*Vector3.forward;
                    var half=World.Size[kind]*.5f;
                    if(screen.Intersects(p-Station.Offset,right,front,half,
                        Abs(right.x)*half.x+Abs(front.x)*half.z,Abs(right.z)*half.x+Abs(front.z)*half.z))return false;
                }
                System.Array.Copy(walls,state,walls.Length);
                foreach(var item in world.items)
                    if(item.slot==Furnishing.Placed && item.id!=skip && item.support==0)
                        Block(item.kind,item.pos,item.yaw);
                Block(kind,p,yaw);
                tail=0;
                Offer(Index(-10.70f,Station.GateZ));
                for(int head=0;head<tail;head++)
                {
                    int i=queue[head],x=i%W;
                    if(x>0)Offer(i-1);
                    if(x<W-1)Offer(i+1);
                    if(i>=W)Offer(i-W);
                    if(i<W*(H-1))Offer(i+W);
                }
                // Ne pas isoler quelqu’un en refermant le dernier côté d’un angle.
                // Le siège possède sa propre position de lever. Les profils absents
                // ne sont pas dans la pièce et les passagers du quai restent en bas.
                if(online!=null)
                    foreach(var visitor in online)
                    {
                        if(visitor.seated)continue;
                        var member=world.Person(visitor.id);
                        if(member==null || !Station.Upstairs(member.pos))continue;
                        var local=member.pos-Station.Offset;
                        if(!Near(local.x,local.z,.19f))return false;
                    }
                // Plusieurs côtés possibles, sans figer un couloir de circulation.
                return Reached(-5.12f,-11.04f) && Reached(West+1.56f,North-1.52f) &&
                    Reached(West+.44f,North-.45f) && Near(Station.BedX,Station.BedZ,1.58f) &&
                    Near(-5.28f,South+.31f,1.25f) && Near(-9.85f,-10.45f,1.58f) &&
                    Near(-6.05f,North-.70f,1.2f);
            }
        }
    }
}
