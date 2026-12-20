using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        static void StudioDesk(Transform root)
        {
            var table=Child(root,"Table des affaires",V(-6,0,-10));
            var seat=Child(table,"Chaise",V(0,0,-1.03f),180);
            Solid(table,V(0,.395f,0),V(1.6f,.79f,.9f));
            Solid(seat,V(0,.239f,0),V(.53f,.478f,.52f));
            Solid(seat,V(0,.739f,.217f),V(.543f,.522f,.089f));

            var desk=new Bureau();
            desk.Bench();
            desk.Chair();
            desk.Telephone();
            desk.Screen();
            desk.Finish(table);
        }

        // Les pièces fixes partagent le repère du plateau et le même atlas.
        // Un maillage pour les profils à normales continues, un pour les ferrures.
        sealed class Bureau
        {
            const int Red=0xCB3E2B, Garnet=0x7D281F, Silver=0xB6B8B5, Glass=0x123148;
            const int Signal=Glow|0x55EBB6;
            const int Beech=Grain|0xA57850, Split=0xD1AA78, Gouge=0x68452F;
            const int Paint=Rock|0x394543, Wear=Rock|0x797B73;
            const int Hide=0x34493E, Cloth=Canvas|0x484E43, Twine=0xACA485;
            readonly Shape s=new Shape();
            readonly List<Vector3> p=new(), n=new();
            readonly List<Vector2> uv=new();
            readonly List<int> faces=new(), boards=new();
            Vector3 center;
            Quaternion frame;
            Vector2 tint;

            public void Finish(Transform table)
            {
                var mesh=assets.Keep(new Mesh {name="Bureau du 12 · bois, cuir et résine"});
                mesh.SetVertices(p);
                mesh.SetNormals(n);
                mesh.SetUVs(0,uv);
                mesh.subMeshCount=2;
                mesh.SetTriangles(faces,0);
                mesh.SetTriangles(boards,1);
                mesh.UploadMeshData(true);
                Render(table,mesh);
                var veneer=assets.Keep(new Material(assets.surface){ name="Hêtre poncé et creusé" });
                veneer.SetTexture("_BaseMap",DeskGrain.Create());
                veneer.SetTexture("_EmissionMap",Texture2D.blackTexture);
                veneer.SetFloat("_Smoothness",.19f);
                table.GetComponent<MeshRenderer>().sharedMaterials=new[]{assets.surface,veneer};
                s.Finish(Child(table,"Piétement, ferrures et instruments"));
            }

            void At(float x,float y,float z,float yaw=0,float pitch=0)
            {
                center=V(x,y,z);
                frame=R(pitch,yaw,0);
                s.At(x,y,z,yaw,pitch);
            }

            void Vertex(Vector3 point,Vector3 normal,float u,float v)
            {
                p.Add(center+frame*point);
                n.Add(frame*normal);
                uv.Add(tint+(.372f/RoomAssets.Side)*new Vector2(u,v));
            }

            void Tri(int a,int b,int c)
            {
                faces.Add(a);faces.Add(b);faces.Add(c);
            }

            void Join(int first,int count)
            {
                for(int i=0;i<count;i++)
                {
                    int a=first+i,b=first+(i+1)%count;
                    Tri(a,b,b+count);
                    Tri(a,b+count,a+count);
                }
            }

            // Arrondi en plan indépendant de l'épaisseur, avec congé sur les deux chants.
            void Plate(int color,float x,float y,float z,float w,float h,float d,float radius,
                float bevel,int steps=6)
            {
                tint=assets.Pigment(color);
                int count=(steps+1)*4;
                float a=w*.5f,b=h*.5f,c=d*.5f;
                var pos=V(x,y,z);
                int firstRing=p.Count,firstFace=faces.Count;
                void Ring(float angle,int side)
                {
                    int start=p.Count;
                    float t=Cos(angle),v=Sin(angle),r=radius-bevel*(1-t);
                    for(int q=0;q<4;q++)
                    for(int i=0;i<=steps;i++)
                    {
                        float phi=(q+i/(float)steps)*PI*.5f;
                        float dx=Cos(phi),dz=-Sin(phi);
                        float px=(q==0||q==3?a-radius:radius-a)+dx*r;
                        float pz=(q<2?radius-c:c-radius)+dz*r;
                        Vertex(pos+V(px,side*(b-bevel)+bevel*v,pz),V(dx*t,v,dz*t),px/a,pz/c);
                    }
                    if(start>firstRing)Join(start-count,count);
                }
                for(int j=-2;j<=0;j++)Ring(j*PI/4,-1);
                for(int j=0;j<=2;j++)Ring(j*PI/4,1);
                for(int side=-1;side<=1;side+=2)
                {
                    int k=p.Count,baseIndex=side<0?firstRing:firstRing+5*count;
                    Vertex(pos+V(0,side*b,0),side*Vector3.up,0,0);
                    for(int j=0;j<count;j++)
                    {
                        int left=baseIndex+j,right=baseIndex+(j+1)%count;
                        if(side>0)Tri(k,left,right);
                        else Tri(k,right,left);
                    }
                }
                if(color==Beech)
                {
                    for(int i=firstRing;i<p.Count;i++)
                        uv[i]=new Vector2(p[i].x/w+.5f,p[i].z/d+.5f);
                    for(int i=firstFace;i<faces.Count;i++)boards.Add(faces[i]);
                    faces.RemoveRange(firstFace,faces.Count-firstFace);
                }
            }

            // Sections fermées de l'assise, du dossier, du combiné et du cordon.
            // La dérivée périodique évite une couture de lumière au raccord.
            void Loft(int color,int rows,int sides,Func<float,float,Vector3> surface)
            {
                tint=assets.Pigment(color);
                int first=p.Count;
                var ring=new Vector3[(rows+1)*sides];
                for(int i=0;i<=rows;i++)
                for(int j=0;j<sides;j++)
                    ring[i*sides+j]=surface(i/(float)rows,2*PI*j/sides);
                for(int i=0;i<=rows;i++)
                {
                    int k=i*sides;
                    for(int j=0;j<sides;j++)
                    {
                        var tangent=ring[k+(j+1)%sides]-ring[k+(j+sides-1)%sides];
                        var axis=ring[Min(i+1,rows)*sides+j]-ring[Max(i-1,0)*sides+j];
                        var normal=Vector3.Cross(tangent.normalized,axis.normalized).normalized;
                        Vertex(ring[k+j],normal,2f*i/rows-1,Cos(2*PI*j/sides));
                    }
                    if(i>0)Join(first+k-sides,sides);
                }
                int last=first+rows*sides;
                for(int j=1;j<sides-1;j++)
                {
                    Tri(first,first+j+1,first+j);
                    Tri(last,last+j,last+j+1);
                }
            }

            public void Bench()
            {
                At(0,0,0);
                // Ceinture en retrait, filet de laiton puis plateau de 45 mm.
                Plate(Heartwood,0,.713f,0,1.57f,.05f,.87f,.031f,.008f);
                Plate(Wear,0,.738f,0,1.575f,.004f,.875f,.032f,.001f);
                Plate(Beech,0,.7625f,0,1.6f,.045f,.90f,.038f,.007f,9);
                for(int side=-1;side<=1;side+=2)
                {
                    float x=side*.679f;
                    // Semelles oblongues, pieds réglables et platines sous le plateau.
                    Plate(Paint,x,.04f,0,.079f,.042f,.75f,.031f,.005f);
                    Plate(Zinc,x,.674f,0,.105f,.03f,.808f,.021f,.004f);
                    for(int end=-1;end<=1;end+=2)
                    {
                        float z=end*.32f;
                        s.Disc(Soot,x,.006f,z,.032f,.012f,.031f);
                        s.Disc(Silver,x,.016f,z,.022f,.012f);
                        s.Rod(Paint,V(x,.055f,z),V(x,.668f,z),.033f,.029f,24);
                        s.Disc(Zinc,x,.067f,z,.036f,.018f);
                        s.Disc(Wear,x,.078f,z,.0337f,.004f);
                        s.Disc(Zinc,x,.645f,z,.035f,.031f);
                        s.Disc(Silver,x,.657f,end*.38f,.009f,.006f,sides:6);
                        s.Rod(Zinc,V(x,.513f,z),V(x,.655f,z*.55f),.013f,sides:16);
                        // Tourillons affleurants sur les deux emboîtures d'about.
                        s.Disc(Heartwood,side*.724f,.7852f,end*.316f,.0085f,.0011f,sides:16);
                    }
                }
                s.Box(Zinc,0,.659f,.254f,1.344f,.062f,.055f,.006f);
                for(int end=-1;end<=1;end+=2)
                {
                    s.Box(Steel,.594f*end,.655f,.225f,.09f,.064f,.018f,.004f);
                    for(int i=-1;i<=1;i+=2)
                    {
                        float x=.594f*end+i*.027f;
                        s.Rod(Silver,V(x,.656f,.217f),V(x,.656f,.211f),.007f,sides:6);
                    }
                }
                Weathering();
                // Le cuir arrive à 79 cm pile, au ras des liasses dynamiques.
                Plate(Pine,0,.7867f,0,.76f,.0032f,.556f,.027f,.0012f);
                Plate(Hide,0,.7888f,0,.755f,.0024f,.551f,.025f,.001f);
                for(int side=-1;side<=1;side+=2)
                {
                    for(int i=-25;i<=25;i++)
                        s.Box(Twine,i*.014f,.79025f,side*.264f,.008f,.00065f,.00135f);
                    for(int i=-17;i<=17;i++)
                        s.Box(Twine,side*.366f,.79025f,i*.014f,.00135f,.00065f,.008f);
                    for(int end=-1;end<=1;end+=2)
                    for(int k=1;k<=2;k++)
                    {
                        float a=k*PI/6;
                        s.Box(Twine,side*(.35f+.016f*Cos(a)),.79025f,end*(.248f+.016f*Sin(a)),
                            .00135f,.00065f,.006f,yaw:-side*end*a*Rad2Deg);
                    }
                }
            }

            void Weathering()
            {
                var rng=new System.Random(1287);
                float Next(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
                for(int side=-1;side<=1;side+=2)
                {
                    for(int j=0;j<8;j++)
                    {
                        float x=Next(-.706f,.706f),z=.45042f*side;
                        float y=Next(.75f,.772f),w=Next(.004f,.033f)*side;
                        s.Panel(j%3==0?Split:Gouge,V(x,y,z),V(x+w,y+.001f,z),
                            V(x+.57f*w,y+.003f,z),V(x+.21f*w,y+.004f,z));
                    }
                    // Métal nu aux angles des patins et des montants.
                    for(int i=0;i<5;i++)
                    {
                        float x=.679f*side;
                        s.Oval(Wear,x+side*.0391f,Next(.03f,.05f),Next(-.31f,.31f),
                            .001f,.0012f,Next(.004f,.018f),steps:10);
                        s.Oval(Wear,x,Next(.091f,.42f),-.3518f,.004f,Next(.005f,.016f),.0011f,steps:10);
                    }
                }
            }

            static float Soft(float x,float e)=>Abs(x)<.00001f?0:Sign(x)*Pow(Abs(x),e);

            public void Chair()
            {
                At(0,0,-1.03f,180);
                for(int side=-1;side<=1;side+=2)
                {
                    float x=side*.201f;
                    for(int end=-1;end<=1;end+=2)
                    {
                        var foot=V(side*.224f,.008f,end*.211f);
                        var tenon=V(x,.408f,end*.166f);
                        s.Disc(Soot,foot.x,.005f,foot.z,.017f,.01f);
                        s.Rod(Paint,foot,tenon,.016f,.025f,24);
                        s.Rod(Wear,foot,Vector3.Lerp(foot,tenon,.074f),.0177f,.0185f,20);
                        s.Rod(Zinc,Vector3.Lerp(foot,tenon,.883f),tenon,.027f,.029f,20);
                    }
                    s.Box(Paint,x,.382f,0,.035f,.052f,.34f,.007f);
                    s.Box(Paint,0,.384f,side*.166f,.402f,.053f,.035f,.007f);
                    s.Rod(Zinc,V(x,.349f,.158f),V(x,.531f,.203f),.0165f,sides:18);
                    s.Rod(Zinc,V(x,.526f,.202f),V(x,.902f,.238f),.015f,sides:18);
                    s.Disc(Wear,x,.55f,.205f,.016f,.013f,sides:18);
                    for(int k=0;k<2;k++)
                    {
                        float y=.704f+k*.169f,z=.224f+k*.016f;
                        s.Rod(Wear,V(x,y,z),V(x,y,z+.019f),.0095f,sides:16);
                        s.Box(Patina,x,y,z+.0193f,.012f,.0017f,.001f,roll:32);
                    }
                }
                // Contreplaqué cintré, coussin creusé au centre, bourrelet arrondi à l'avant.
                void Seat(int color,float width,float height,float thick,float depth)
                {
                    Loft(color,40,32,(u,v)=>{
                        float a=(u-.5f)*PI, x=Soft(Sin(a),.68f);
                        float f=Pow(Max(.0002f,Cos(a)),.36f);
                        float z=f*Soft(Sin(v),.61f);
                        return V(x*width*(1-.038f*z),height+.022f*x*x-.014f*z+
                            thick*f*Soft(Cos(v),.62f),z*depth-.016f);
                    });
                }
                Seat(Heartwood,.254f,.414f,.017f,.232f);
                Seat(Cloth,.247f,.448f,.025f,.226f);

                // Le dossier s'enroule vers les épaules et bascule légèrement en arrière.
                void Back(int color,float width,float z,float h,float thickness)
                {
                    Loft(color,48,28,(u,v)=>{
                        float a=(u-.5f)*PI, x=Soft(Sin(a),.76f),f=Pow(Max(.0002f,Cos(a)),.38f);
                        float y=Soft(Cos(v),.53f)*f;
                        return V(width*x*(1+.039f*y),.788f+h*y-.027f*x*x,
                            z+.014f*y-.046f*x*x+thickness*Soft(Sin(v),.54f)*f);
                    });
                }
                Back(Heartwood,.259f,.232f,.207f,.015f);
                Back(Cloth,.244f,.211f,.177f,.013f);

                // Plaquette d'inventaire rivetée au dos du siège, vue depuis le lit.
                s.At(0,.797f,-1.2785f,180,4);
                s.Box(Paint,0,0,0,.117f,.044f,.009f,.003f);
                for(int i=-1;i<=1;i+=2)
                    s.Rod(Wear,V(i*.048f,0,.004f),V(i*.048f,0,.006f),.003f,sides:12);
                s.Box(Twine,.012f,0,.00485f,.004f,.025f,.0007f);
                s.Box(Twine,.015f,.009f,.00485f,.009f,.0038f,.0007f,roll:-37);
                for(int i=-1;i<=1;i++)
                    s.Box(Twine,-.012f,.0105f*i,.00485f,.016f,.0036f,.0007f);
                s.Box(Twine,-.018f,.00525f,.00485f,.0039f,.0105f,.0007f);
                s.Box(Twine,-.006f,-.00525f,.00485f,.0039f,.0105f,.0007f);
            }

            public void Telephone()
            {
                // Les appareils font face au siège. Toute la composition reste au-delà
                // des liasses du centre, même lorsque le compte de la table est plein.
                const float x=-.566f,y=.785f,z=.123f,yaw=-23;
                At(x,y,z,yaw);
                for(int i=-1;i<=1;i+=2)
                for(int j=-1;j<=1;j+=2)
                    s.Disc(Soot,i*.097f,.004f,j*.089f,.014f,.008f,sides:12);
                Plate(Garnet,0,.031f,0,.264f,.05f,.251f,.029f,.009f);
                Plate(Red,0,.049f,0,.266f,.022f,.252f,.029f,.004f);
                Plate(Garnet,0,.061f,0,.26f,.003f,.247f,.028f,.001f);
                const float pitch=-12;
                At(x,y+.081f,z,yaw,pitch);
                Plate(Red,0,0,0,.266f,.084f,.247f,.028f,.017f,8);
                Plate(Garnet,0,.042f,-.038f,.147f,.006f,.135f,.012f,.002f);
                Plate(Steel,0,.045f,-.038f,.14f,.005f,.128f,.009f,.002f);
                for(int row=0;row<4;row++)
                for(int col=-1;col<=1;col++)
                {
                    float px=.043f*col,pz=.006f-row*.029f;
                    s.Box(Patina,px,.048f,pz,.039f,.006f,.024f,.002f);
                    s.Box(row==3&&col==1?Gold:Bone,px,.054f,pz,.035f,.012f,.021f,.0038f);
                    // Chiffres gravés à sept segments, étoile et dièse.
                    int digit=row*3+col+2;
                    if(digit==10)
                    {
                        for(int k=0;k<3;k++)s.Box(Ink,px,.0602f,pz,.0014f,.00065f,.011f,yaw:k*60);
                    }
                    else if(digit==12)
                    {
                        for(int k=-1;k<=1;k+=2)
                        {
                            s.Box(Ink,px+.002f*k,.0602f,pz,.0013f,.00065f,.012f,yaw:-9);
                            s.Box(Ink,px,.0602f,pz+.0023f*k,.0105f,.00065f,.00125f);
                        }
                    }
                    else
                    {
                        int mask=digit switch {1=>6,2=>91,3=>79,4=>102,5=>109,6=>125,7=>7,8=>127,9=>111,_=>63};
                        for(int bit=0;bit<7;bit++)
                        {
                            if((mask&(1<<bit))==0)continue;
                            bool wide=bit%3==0;
                            float dx=wide?0:bit<3?.00345f:-.00345f;
                            float dz=bit switch {0=>.0053f,1 or 5=>.00265f,2 or 4=>-.00265f,3=>-.0053f,_=>0};
                            s.Box(Ink,px+dx,.0602f,pz+dz,wide?.0073f:.00135f,.00065f,wide?.00135f:.00535f);
                        }
                    }
                }
                for(int i=0;i<7;i++)
                    s.Box(Garnet,-.094f,.0423f,-.084f+i*.0085f,.021f,.0014f,.0036f,.0006f);
                s.Disc(Garnet,.095f,.043f,-.02f,.01f,.003f,sides:20);
                s.Oval(Signal,.095f,.045f,-.02f,.0067f,.0037f,.0067f,steps:16);
                At(x,y,z,yaw);
                for(int side=-1;side<=1;side+=2)
                {
                    float cx=side*.123f;
                    s.Box(Garnet,side*.084f,.145f,.076f,.031f,.055f,.079f,.012f);
                    s.Disc(Soot,cx,.15f,.078f,.043f,.014f,.045f,32);
                    s.Disc(Brass,cx,.158f,.078f,.046f,.0045f,.0465f,32);
                    s.Disc(Garnet,cx,.163f,.078f,.0465f,.007f,.046f,32);
                    for(int k=0;k<4;k++)
                        s.Box(Garnet,side*.1329f,.032f+k*.005f,-.051f,.0014f,.0026f,.075f);
                }
                // Poignée continue, gorge pour les doigts et écouteurs renflés.
                Loft(Red,72,28,(u,v)=>{
                    float a=(u-.5f)*PI, f=Sin(a),t=Abs(f);
                    float bell=SmoothStep(0,1,InverseLerp(.34f,.69f,t));
                    float taper=Sqrt(Max(.0005f,1-Pow(Max(0,(t-.71f)/.29f),2)));
                    return V(.174f*f,.202f-.017f*bell+(.019f+.015f*bell)*taper*Soft(Cos(v),.83f),
                        .078f+(.027f+.021f*bell)*taper*Soft(Sin(v),.84f));
                });

                // Deux serre-câbles, puis 12 tours. Les sections restent perpendiculaires
                // à la tangente de l'hélice sur toute sa longueur.
                s.Rod(Soot,V(-.166f,.183f,.078f),V(-.193f,.171f,.078f),.007f,.004f);
                s.Rod(Soot,V(-.192f,.039f,.078f),V(-.129f,.039f,.078f),.0036f,.006f);
                s.Oval(Soot,-.192f,.171f,.078f,.0046f,.0046f,.0046f,steps:12);
                s.Oval(Soot,-.192f,.039f,.078f,.0043f,.0043f,.0043f,steps:12);
                Loft(Soot,168,8,(u,v)=>{
                    float a=24*PI*u;
                    var radial=V(-Cos(a),0,Sin(a));
                    var tangent=V(.011f*24*PI*Sin(a),-.132f,.011f*24*PI*Cos(a)).normalized;
                    return V(-.181f,.171f-.132f*u,.078f)+.011f*radial+
                        .0033f*(Cos(v)*radial+Sin(v)*Vector3.Cross(tangent,radial));
                });
            }

            public void Screen()
            {
                const float x=.579f,z=-.117f,y=.785f,yaw=27,pitch=-53;
                At(x,y,z,yaw);
                Plate(Soot,0,.0025f,.005f,.264f,.005f,.176f,.024f,.001f);
                Plate(Zinc,0,.009f,.005f,.273f,.011f,.183f,.025f,.003f);
                Plate(Steel,0,.015f,.005f,.264f,.005f,.175f,.021f,.001f);
                // Socle lesté, chevalet en métal plié et axe de réglage traversant.
                for(int i=-1;i<=1;i+=2)
                {
                    s.Rod(Zinc,V(i*.067f,.016f,.066f),V(i*.067f,.112f,.018f),.0105f,.009f,18);
                    s.Rod(Silver,V(i*.067f,.022f,.063f),V(i*.067f,.03f,.059f),.011f,sides:16);
                    s.Rod(Soot,V(i*.062f,.112f,.018f),V(i*.081f,.112f,.018f),.014f,sides:20);
                    s.Rod(Silver,V(i*.081f,.112f,.018f),V(i*.083f,.112f,.018f),.008f,sides:16);
                    s.Box(Ink,i*.08315f,.112f,.018f,.0006f,.0014f,.011f,pitch:-36);
                }
                s.Rod(Zinc,V(-.067f,.112f,.018f),V(.067f,.112f,.018f),.011f,sides:24);
                At(x,y+.108f,z,yaw,pitch);
                Plate(Zinc,0,-.014f,0,.115f,.014f,.073f,.013f,.004f);
                Plate(Silver,0,-.002f,0,.314f,.014f,.211f,.018f,.003f);
                Plate(Soot,0,.005f,0,.312f,.005f,.209f,.017f,.002f);
                Plate(Glass,0,.00775f,0,.294f,.0016f,.189f,.011f,.00055f);
                s.Disc(Zinc,0,.0078f,.099f,.0025f,.00085f,sides:16);
                s.Disc(Glass,0,.0084f,.099f,.00165f,.0006f,sides:12);
                s.Box(Silver,.1572f,-.002f,.057f,.0016f,.004f,.025f,.0007f);
                s.Box(Silver,.1572f,-.002f,.024f,.0016f,.004f,.025f,.0007f);
                // Deux vues de gestion sur dalle sombre. L'éclairage vient de l'atlas.
                const float screen=.0089f;
                s.Box(Bone,-.091f,screen,.077f,.084f,.0006f,.004f);
                s.Box(Silver,-.105f,screen,.068f,.056f,.0006f,.0016f);
                for(int k=0;k<3;k++)
                    s.Box(Signal,.097f+k*.006f,screen,.075f,.0038f,.0006f,.003f+k*.002f);
                s.Box(Signal,.127f,screen,.075f,.017f,.0006f,.006f);
                Plate(Deep,-.065f,screen,-.007f,.141f,.0006f,.12f,.008f,.0002f);
                Plate(Enamel,.075f,screen,-.007f,.118f,.0006f,.12f,.008f,.0002f);
                for(int i=0;i<4;i++)
                    s.Box(Zinc,-.065f,.00939f,-.046f+.024f*i,.113f,.00025f,.0013f);
                for(int i=0;i<7;i++)
                {
                    float h=.022f+i*.008f+.009f*Sin(i*2.5f);
                    s.Box(i==6?Gold:Signal,-.111f+i*.0153f,.00975f,-.046f+h/2,.009f,.00065f,h);
                }
                // Pictogramme de mallette et loquet dans le second volet.
                s.Box(Sand,.075f,.0096f,.021f,.038f,.0005f,.005f);
                for(int side=-1;side<=1;side+=2)
                    s.Box(Sand,.075f+side*.0165f,.0096f,.016f,.005f,.0005f,.012f);
                Plate(Gold,.075f,.0098f,-.013f,.081f,.0007f,.05f,.005f,.0002f);
                s.Box(Patina,.075f,.01035f,-.008f,.081f,.0003f,.002f);
                s.Box(Bone,.075f,.01065f,-.009f,.012f,.00045f,.009f);
                s.Box(Silver,0,screen,-.082f,.042f,.0006f,.0025f);
            }
        }
    }
}
