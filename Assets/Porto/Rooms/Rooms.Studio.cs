using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        const int Mortar=Rock|0x484943, Limestone=Rock|0x827F71, Lime=Limewash|0xAEA68F, Flint=Rock|0x77766E,
            Shale=Rock|0x64645C, Zinc=0x454B50, Chalk=0xCDC7B3, Enamel=0x475E58,
            Fir=Grain|0x956440, Heartwood=Grain|0x69412A, Honey=Grain|0xAC8058;
        const float HalfSpan=Station.Width/2,HalfDepth=Station.Depth/2,GableSlope=1.75f/HalfSpan;
        const float NorthShift=Station.North+7,WestShift=Station.West+10;
        const float RafterStep=Station.Depth/17;
        static readonly Mesh[,] studioSkins=new Mesh[4,5];
        static readonly MeshFilter[] studioParts=new MeshFilter[4];
        static readonly Light[] studioLights=new Light[4];
        static Material studioCool,studioWarm;
        static int studioFinishKey;

        // Cotes intérieures sur les axes du quartier. Le zéro local est le dessus de
        // la dalle. Le garage s'arrête sous celle-ci, sa couronne porte les quatre murs.
        static void BuildStudio(Transform parent)
        {
            var loft=Child(parent,"Le 12 · studio sous les combles",V(0,Station.Height,0));
            var fabric=new Shape();
            var glass=new Shape();
            var walls=new Shape[5];
            for(int i=0;i<5;i++)walls[i]=new Shape();
            StudioEnvelope(loft,fabric,glass,walls);
            StudioTrusses(loft,fabric);
            fabric.Finish(Child(loft,"Maçonnerie, verrières et charpente"));
            if(assets.glass)
            {
                var pane=Child(loft,"Vitrage des cinq baies");
                glass.Finish(pane);
                var renderer=pane.GetComponent<MeshRenderer>();
                renderer.sharedMaterial=assets.glass;
                renderer.shadowCastingMode=ShadowCastingMode.Off;
            }
            StudioBath(loft);
            StudioKitchen(loft);
            StudioLiterie(loft);
            StudioDesk(loft);
            StudioWiring(loft);
            Radiator(loft);
            StudioOcclusion(loft);

            // Préparer les revêtements tant que l'atlas des matériaux est accessible.
            // Le changement de finition ne reconstruit ni le volume ni les collisions.
            for(int i=0;i<5;i++)
            {
                studioSkins[0,i]=walls[i].Bake("12 · parement "+i);
                studioSkins[1,i]=StudioFloor(i);
                studioSkins[2,i]=StudioLining(i);
                studioSkins[3,i]=LampFinish(i);
            }
            void Install(int slot,string title,Vector3 pos=default)
            {
                var t=Child(loft,title,pos);
                Render(t,studioSkins[slot,0]);
                studioParts[slot]=t.GetComponent<MeshFilter>();
                if(slot==3)t.GetComponent<MeshRenderer>().sharedMaterial=studioCool;
            }
            Install(0,"Murs");
            Install(1,"Sol");
            Install(2,"Sous-face des deux pans");
            Install(3,"Suspension de la table",V(-6,2.41f,-10));
            studioFinishKey=-1;
            StudioFinish(0,0,0,0,0);
            MarkInterior(loft);
        }

        static void StudioFinish(int walls,int floor,int ceiling,int fixture,int light)
        {
            if(!assets || !studioParts[0])return;
            walls=Clamp(walls,0,4);
            floor=Clamp(floor,0,4);
            ceiling=Clamp(ceiling,0,4);
            fixture=Clamp(fixture,0,4);
            light=Clamp(light,0,4);
            int key=walls+5*(floor+5*(ceiling+5*(fixture+5*light)));
            if(studioFinishKey==key)return;
            studioFinishKey=key;
            studioParts[0].sharedMesh=studioSkins[0,walls];
            studioParts[1].sharedMesh=studioSkins[1,floor];
            studioParts[2].sharedMesh=studioSkins[2,ceiling];
            studioParts[3].sharedMesh=studioSkins[3,fixture];
            Color Tint(int c)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
            Color a=Tint(lampColors[light]), b=light==0?Tint(0xFF508A):a;
            studioCool.SetColor("_EmissionColor",a.linear*1.92f);
            studioWarm.SetColor("_EmissionColor",b.linear*1.8f);
            // Garder les carnations et les objets lisibles sous la suspension.
            studioLights[0].color=Color.Lerp(Tint(0xFFF2DF),a,light==0?.28f:.66f);
            studioLights[1].color=a;
            studioLights[2].color=b;
            studioLights[3].color=Color.Lerp(Tint(0xFFEBC9),a,.52f);
        }

        static void StudioEnvelope(Transform root,Shape s,Shape glass,Shape[] skins)
        {
            // Dalle d'un seul tenant au-dessus du quai, sans trémie.
            s.Panel(Zinc,V(Station.West,-.002f,Station.North),V(Station.East,-.002f,Station.North),
                V(Station.East,-.002f,Station.South),V(Station.West,-.002f,Station.South));

            // Chaque façade regarde vers le +Z de son repère. Les baies sont des
            // ouvertures réelles et vitrées, avec une collision continue comme les murs.
            void Facade(float x,float z,float yaw,float length,
                params (float start,float end,float sill,float top,int panes)[] windows)
            {
                var wall=Child(root,"Mur porteur",V(x,0,z),yaw);
                const float eave=2.445f;
                const float gate=Station.North-Station.GateZ,halfDoor=.53f;
                bool entrance=yaw==90;
                if(!entrance)Solid(wall,V(length/2,eave/2,-.08f),V(length,eave,.16f));
                s.At(x,0,z,yaw);
                glass.At(x,0,z,yaw);
                foreach(var skin in skins)skin.At(x,0,z,yaw);
                void Section(float left,float right,float floor,float high)
                {
                    if(entrance)Solid(wall,V((left+right)/2,(floor+high)/2,-.08f),V(right-left,high-floor,.16f));
                    s.Box(Mortar,(left+right)/2,(floor+high)/2,-.08f,right-left,high-floor,.16f);
                    StudioFacing(skins,left,right,floor,high);
                }
                void Baseboard(float a,float b)=>s.Box(Zinc,(a+b)/2,.059f,.013f,b-a,.118f,.026f);
                if(entrance)
                {
                    Section(0,gate-halfDoor,0,eave);
                    Section(gate-halfDoor,gate+halfDoor,2.20f,eave);
                    Section(gate+halfDoor,length,0,eave);
                    Baseboard(0,gate-halfDoor);
                    Baseboard(gate+halfDoor,length);
                    return;
                }
                float start=0;
                foreach(var (a,b,low,high,panes) in windows)
                {
                    Section(start,a,0,eave);
                    Section(a,b,0,low);
                    Section(a,b,high,eave);
                    start=b;
                    float m=(a+b)/2,h=high-low,w=b-a;
                    s.Box(Limestone,m,low-.037f,-.067f,w+.14f,.081f,.268f,.008f);
                    s.Box(Flint,m,high+.054f,-.13f,w+.19f,.105f,.114f,.005f);
                    for(int i=0;i<=panes;i++)
                    {
                        bool edge=i==0 || i==panes;
                        s.Box(Steel,a+i*w/panes,low+h/2,-.065f,edge?.065f:.024f,h,edge?.109f:.056f);
                    }
                    foreach(float dy in new[]{0f,.23f*h,.81f*h,h})
                    {
                        bool edge=dy==0 || dy==h;
                        s.Box(Steel,m,low+dy,-.063f,w,edge?.068f:.026f,edge?.103f:.06f);
                    }
                    var bl=V(a,low,-.074f);
                    var br=V(b,low,-.074f);
                    var tr=V(b,high,-.074f);
                    var tl=V(a,high,-.074f);
                    glass.Panel(Pearl,bl,br,tr,tl);
                    glass.Panel(Pearl,tl,tr,br,bl);
                }
                Section(start,length,0,eave);
                Baseboard(0,length);
                if(length!=Station.Width)return;
                // Pointes des pignons. Les joints épousent la pente jusqu'au faîtage.
                for(int side=-1;side<=1;side+=2)
                {
                    float u=HalfSpan*(1+side);
                    s.Box(Mortar,u+.08f*side,eave/2,-.08f,.16f,eave,.16f);
                    var a=V(u,eave,0);
                    var b=V(HalfSpan,eave,0);
                    var c=V(HalfSpan,4.25f,0);
                    if(side>0)(a,b)=(b,a);
                    s.Panel(Mortar,a,b,c,c);
                    var outwards=V(0,0,-.16f);
                    s.Panel(Flint,b+outwards,a+outwards,c+outwards,c+outwards);
                    const float part=HalfSpan/6;
                    for(int i=0;i<6;i++)
                    {
                        float height=(6-i)*part*GableSlope;
                        Solid(wall,V(HalfSpan+(i+.5f)*part*side,eave+height/2,-.08f),V(part,height,.16f));
                    }
                }
                StudioStone(s,0,length,eave,4.19f,true);
            }
            Facade(Station.West,Station.South,0,Station.Width,
                (HalfSpan-1,HalfSpan+.4f,.86f,2.3f,5),(Station.Width-2.16f,Station.Width-.6f,.86f,2.3f,5));
            Facade(Station.East,Station.North,180,Station.Width,
                (HalfSpan-.2f,HalfSpan+.6f,1.07f,2.27f,3),(Station.Width-1.5f,Station.Width-.9f,1.42f,2.23f,2));
            Facade(Station.East,Station.South,-90,Station.Depth,
                (Station.Depth-2.2f,Station.Depth-.6f,.81f,2.31f,6));
            Facade(Station.West,Station.North,90,Station.Depth);
            s.At();
        }

        static void StudioStone(Shape s,float left,float right,float low,float top,bool gable)
        {
            const float row=.21f;
            int[] tones={Flint,Shale,Limestone,Flint,Shale};
            var rng=new System.Random(53+(int)(left*371+low*79));
            for(int j=0;low+j*row<top-.018f;j++)
            {
                float bottom=low+j*row+.005f,upper=Min(top,bottom+row-.011f);
                float limit=Min(HalfSpan,(4.245f-upper)/GableSlope);
                float start=gable?HalfSpan-limit:left,end=gable?HalfSpan+limit:right;
                for(float x=start;x<end-.018f;)
                {
                    float next=Min(end,x+.29f+(float)rng.NextDouble()*.27f);
                    float depth=.006f+rng.Next(4)*.001f;
                    float l=x+.005f,r=next-.005f;
                    s.Panel(tones[rng.Next(tones.Length)],V(l,bottom,depth),V(r,bottom,depth),
                        V(r,upper,depth),V(l,upper,depth));
                    if(r-l>.16f && rng.Next(3)==0)
                        s.Panel(Mortar,V(l,bottom,depth+.001f),V(l+.067f,bottom,depth+.001f),
                            V(l+.029f,bottom+.012f,depth+.001f),V(l,bottom+.024f,depth+.001f));
                    x=next;
                }
            }
        }

        static void StudioFacing(Shape[] skins,float left,float right,float low,float high)
        {
            float w=right-left,h=high-low;
            void Face(int index,int tone,float l,float r,float b,float t,float depth)=>
                skins[index].Panel(tone,V(l,b,depth),V(r,b,depth),V(r,t,depth),V(l,t,depth));
            // Pierre visible au pied et aux arêtes de l'enduit. Les éclats suivent
            // la maçonnerie, sans appliquer de grandes taches sur les vitrages.
            StudioStone(skins[0],left,right,low,high,false);
            StudioBasePaint(skins[0],left,right,low,high);
            var rng=new System.Random((int)(1417*right+70*low));
            float Rand()=>(float)rng.NextDouble();
            if(w>.49f && h>.55f)
            {
                float start=left+.065f+Rand()*.12f, end=right-.035f;
                float top=high-.08f-Rand()*.19f;
                float y=low+.15f+Rand()*.25f;
                for(float x=start;x<end;)
                {
                    float next=Min(end,x+.11f+.17f*Rand());
                    float nextY=Clamp(y+.17f*(Rand()-.48f),low+.025f,low+h*.41f);
                    skins[0].Plaster(Lime,V(x,y,.012f),V(next,nextY,.012f),
                        V(next,top,.012f),V(x,top,.012f),start,end,low,top);
                    if(Rand()<.7f)
                        skins[0].Panel(Limestone,V(x,y,.013f),V(next,nextY,.013f),
                            V(next,nextY+.01f,.013f),V(x,y+.064f*Rand(),.013f));
                    y=nextY;x=next;
                }
                if(w>1 && h>1)
                {
                    float x0=left+w*.67f,y0=top;
                    for(int n=0;n<8;n++)
                    {
                        float u=x0+.14f*(Rand()-.5f),v=y0-.045f-.05f*Rand();
                        skins[0].Panel(Mortar,V(u,v,.014f),V(u+.005f,v,.014f),
                            V(x0+.007f,y0,.014f),V(x0,y0,.014f));
                        x0=u;y0=v;
                    }
                }
            }
            for(int option=1;option<=4;option++)
            {
                float step=option switch{1=>.136f,2=>1.06f,3=>h,_=>h};
                float span=option switch{1=>.352f,2=>1.4f,3=>.136f,_=>w};
                for(int j=0;low+j*step<high-.012f;j++)
                {
                    float y=low+j*step,top=Min(y+step,high);
                    for(float x=left;x<right-.012f;)
                    {
                        float end=Min(right,x+span*(option==1 && x==left && j%2==1?.5f:1));
                        int tint=option switch
                        {
                            1=>rng.Next(4) switch{0=>0x8C4539,1=>0x68312B,_=>0x964C39},
                            2=>rng.Next(2)==0?Flint:0x81817F,
                            3=>rng.Next(3)==0?Heartwood:Walnut,
                            _=>Chalk
                        };
                        float pad=option==1?.0045f:.002f;
                        if(option<3)tint|=Rock;
                        if(option==4)tint|=Limewash;
                        Face(option,tint,x+pad,end-pad,y+pad,top-pad,.005f);
                        x=end;
                    }
                }
            }
        }

        static Mesh StudioFloor(int option)
        {
            var s=new Shape();
            var rng=new System.Random(291);
            float Rand()=>(float)rng.NextDouble();
            int[] colors=option switch
            {
                0=>new[]{Rock|0x77736B,Rock|0x747268,Rock|0x726E68,Rock|0x706E67},
                1=>new[]{Grain|0x493127,Grain|0x563932,Heartwood},
                2=>new[]{Zinc,Chalk},
                3=>new[]{0xAE563E,0xB26040,0x9B4A37},
                _=>new[]{Honey,Fir,Grain|0xCE905E}
            };
            bool timber=option==1 || option==4;
            int rows=timber?51:option==0?9:option==2?18:33;
            float stride=timber?2.04f:Station.Depth/rows;
            void Tile(float l,float r,float b,float t,int tint)
            {
                if(r-l<.008f || t-b<.008f)return;
                s.Panel(tint,V(l,0,t),V(r,0,t),V(r,0,b),V(l,0,b));
            }
            for(int j=0;j<rows;j++)
            {
                float t=Station.North-j*Station.Depth/rows-.002f,b=t-Station.Depth/rows+.004f;
                float left=Station.West;
                for(int i=0;left<Station.East-.01f;i++)
                {
                    float right=Min(Station.East,left+(timber && i==0?.52f+j%4*.39f:stride));
                    int tint=colors[option==2?(i+j)%2:rng.Next(colors.Length)];
                    float l=left+.002f,r=right-.002f;
                    left=right;
                    Tile(l,r,b,t,tint);
                    if(option!=0 || r-l<.32f)continue;
                    for(int k=0;k<3;k++)
                    {
                        float x=l+.08f+(r-l-.2f)*Rand(),z=b+.21f+Rand()*.67f;
                        float h=.016f+.121f*Rand(),w=.004f+.019f*Rand();
                        s.Panel(k==1?Flint:Shale,V(x,.001f,z),V(x+w,.001f,z),
                            V(x+.58f*h+w*.25f,.001f,z-h),V(x+.58f*h,.001f,z-h));
                    }
                }
            }
            return s.Bake("12 · sol "+option);
        }

        static Mesh StudioLining(int option)
        {
            var s=new Shape();
            float angle=Atan(GableSlope)*Rad2Deg;
            float slopeLength=Sqrt(1+GableSlope*GableSlope);
            int boards=option switch{0=>49,1=>7,2=>28,3=>8,_=>1};
            int rows=option switch{1=>8,3=>11,_=>1};
            var rng=new System.Random(124);
            for(int side=-1;side<=1;side+=2)
            for(int i=0;i<boards;i++)
            for(int j=0;j<rows;j++)
            {
                float dx=(i+.5f)*HalfSpan/boards;
                float x=-6+side*dx,y=4.167f-GableSlope*dx,z=Station.South+(j+.5f)*Station.Depth/rows;
                float w=HalfSpan*slopeLength/boards,d=Station.Depth/rows;
                int tone=option switch
                {
                    0=>rng.Next(5) switch{0=>Heartwood,1=>Honey,_=>Fir},
                    1=>Flint,
                    2=>rng.Next(2)==0?Heartwood:Grain|0x966646,
                    3=>0x455969,
                    _=>Chalk
                };
                float turn=-side*angle;
                s.Box(tone,x,y,z,w-.005f,.038f,d-.006f,roll:turn);
                if(option==3)
                {
                    s.Box(Steel,x,y-.05f,z-d/2,w,.092f,.059f,roll:turn);
                    s.Box(Steel,x-w*.46f,y-.05f+side*GableSlope*w*.46f,z,.06f,.104f,d,roll:turn);
                    s.Box(Brass,x,y-.022f,z,w-.13f,.009f,d-.13f,roll:turn);
                    s.Box(Zinc,x,y-.032f,z,w-.146f,.012f,d-.146f,roll:turn);
                }
                if(option!=0)continue;
                for(int k=0;k<3;k++)
                {
                    float knot=z-HalfDepth+.15f+(float)rng.NextDouble()*(Station.Depth-.3f);
                    s.Oval(Heartwood,x,y-.021f,knot,.015f,.003f,.047f,roll:turn,steps:8);
                }
            }
            return s.Bake("12 · revers du toit "+option);
        }

        static void StudioTrusses(Transform root,Shape s)
        {
            float angle=Atan(GableSlope)*Rad2Deg;
            float slopeLength=Sqrt(1+GableSlope*GableSlope);
            for(int side=-1;side<=1;side+=2)
            {
                float turn=-side*angle;
                const float mid=(HalfSpan+.28f)/2;
                var center=V(-6+side*mid,4.245f-GableSlope*mid,-10);
                var size=V((HalfSpan+.32f)*slopeLength,.11f,Station.Depth+.68f);
                s.Box(Zinc,center.x,center.y,center.z,size.x,size.y,size.z,roll:turn);
                var roof=Child(root,"Versant",center);
                roof.localRotation=R(0,0,turn);
                Solid(roof,Vector3.zero,size);
                for(int j=-7;j<=7;j++)
                    s.Box(Steel,center.x,center.y+.062f,-10+j*.61f,size.x,.036f,.033f,roll:turn);
                // Bandeaux sur les deux pignons et gouttière à chaque égout.
                for(int end=-1;end<=1;end+=2)
                    s.Box(Heartwood,center.x,center.y-.017f,-10+end*(HalfDepth+.34f),size.x,.178f,.058f,roll:turn);
                float gutter=-6+(HalfSpan+.32f)*side;
                s.Rod(Steel,V(gutter,2.365f,Station.South-.34f),V(gutter,2.365f,Station.North+.34f),.061f);
                for(int i=0;i<4;i++)
                {
                    float run=1.03f+1.35f*i;
                    s.Box(Heartwood,-6+side*run,4.069f-GableSlope*run,-10,.131f,.154f,Station.Depth,roll:turn);
                    if(i==3)Solid(root,V(-6+side*run,4.069f-GableSlope*run,-10),V(.162f,.176f,Station.Depth));
                }
                for(int j=-8;j<=8;j++)
                {
                    float z=-10+RafterStep*j;
                    bool main=Abs(j)==4;
                    s.Box(main?Heartwood:Fir,-6+HalfSpan*.5f*side,4.117f-HalfSpan*.5f*GableSlope,z,
                        HalfSpan*slopeLength,main?.189f:.073f,main?.166f:.067f,roll:turn);
                }
            }
            s.Box(Steel,-6,4.314f,-10,.153f,.066f,Station.Depth+.78f,.012f);
            s.Box(Heartwood,-6,4.043f,-10,.185f,.218f,Station.Depth);
            for(int end=-1;end<=1;end+=2)
            {
                float z=-10+4*RafterStep*end;
                s.Box(Heartwood,-6,2.62f,z,Station.Width-.92f,.184f,.155f,.006f);
                Solid(root,V(-6,2.62f,z),V(Station.Width-.92f,.184f,.155f));
                s.Box(Fir,-6,3.32f,z,.156f,1.397f,.143f);
                for(int side=-1;side<=1;side+=2)
                {
                    s.Box(Heartwood,-6+side*1.48f,3.271f,z,3.11f,.112f,.126f,roll:-side*23);
                    s.Box(Zinc,-6+side*4.21f,2.62f,z,.099f,.193f,.17f,.005f);
                    s.Rod(Steel,V(-6+side*4.21f,2.62f,z-.094f),V(-6+side*4.21f,2.62f,z+.094f),.029f,sides:8);
                }
                s.Box(Zinc,-6,2.688f,z,.194f,.285f,.17f,.009f);
                for(int i=0;i<2;i++)
                    s.Rod(Brass,V(-6,2.62f+.142f*i,z-.094f),V(-6,2.62f+.142f*i,z+.094f),.021f,sides:8);
            }
            // Le câble de chacune des cinq suspensions se termine dans cette traverse.
            s.Box(Heartwood,-6,3.378f,-10,4.66f,.136f,.142f,.005f);
        }

        static void StudioBath(Transform root)
        {
            var bath=Child(root,"Salle d’eau nord-ouest",V(WestShift,0,NorthShift));
            var s=new Shape();
            void Wall(float x,float y,float z,float w,float h,float d)
            {
                s.Box(Chalk,x,y,z,w,h,d);
                Solid(bath,V(x,y,z),V(w,h,d));
            }
            // Seuil affleurant et passage utile de 84 cm entre les deux montants.
            Wall(-7.8f,1.16f,-7.9f,.08f,2.32f,1.8f);
            Wall(-9.43f,1.16f,-8.84f,1.14f,2.32f,.08f);
            Wall(-7.89f,1.16f,-8.84f,.26f,2.32f,.08f);
            Wall(-8.44f,2.21f,-8.84f,.84f,.22f,.08f);
            Wall(-8.88f,2.353f,-7.94f,2.24f,.066f,1.88f);
            s.Box(Zinc,-8.88f,2.35f,-8.88f,2.24f,.098f,.038f);
            s.Box(Zinc,-7.76f,2.35f,-7.94f,.038f,.098f,1.88f);
            for(int i=-1;i<=1;i+=2)
                s.Box(Enamel,-8.44f+.453f*i,1.055f,-8.84f,.066f,2.11f,.112f,.005f);
            s.Box(Enamel,-8.44f,2.135f,-8.84f,.972f,.07f,.112f,.005f);
            s.Box(Enamel,-9.43f,.51f,-8.892f,1.14f,1.02f,.023f);
            s.Box(Enamel,-7.89f,.51f,-8.892f,.26f,1.02f,.023f);
            s.Box(Enamel,-7.75f,.51f,-7.94f,.023f,1.02f,1.88f);
            // Faïence à joints clairs, frise vert bouteille et petits carreaux de sol.
            s.Box(Flint,-8.92f,.002f,-7.9f,2.16f,.002f,1.8f);
            for(int i=0;i<12;i++)
            for(int j=0;j<10;j++)
            {
                float x=-9.91f+.18f*i,z=-7.09f-.18f*j;
                s.Box((i+j)%2==0?Limestone:Lime,x,.004f,z,.176f,.002f,.176f);
                if(j<7)
                    s.Box(j==6?Enamel:Chalk,x,.099f+.198f*j,-7.025f,.176f,.193f,.028f);
                if(i<7)
                    s.Box(i==6?Enamel:Chalk,-9.975f,.099f+.198f*i,z,.028f,.193f,.176f);
            }

            // Douche de plain-pied, accessible du côté de la vasque.
            s.Box(Pearl,-9.555f,.017f,-7.454f,.806f,.024f,.81f,.011f);
            s.Disc(Zinc,-9.731f,.03f,-7.219f,.056f,.004f);
            // Pare-douche court pour ménager le virage autour de la vasque.
            s.Box(Enamel,-9.135f,1.04f,-7.31f,.042f,2.08f,.54f,.005f);
            Solid(bath,V(-9.135f,1.04f,-7.31f),V(.042f,2.08f,.54f));
            s.Disc(Zinc,-9.56f,1.514f,-7.105f,.018f,1.044f);
            s.Rod(Zinc,V(-9.56f,2.034f,-7.105f),V(-9.56f,2.034f,-7.44f),.021f);
            s.Disc(Zinc,-9.56f,2,-7.44f,.126f,.054f,.047f);
            s.Disc(Flint,-9.56f,1.97f,-7.44f,.11f,.01f);
            s.Rod(Steel,V(-9.71f,.99f,-7.105f),V(-9.41f,.99f,-7.105f),.035f);
            for(int i=-1;i<=1;i+=2)
                s.Rod(Zinc,V(-9.56f+i*.106f,.99f,-7.02f),V(-9.56f+i*.106f,.99f,-7.115f),.03f);

            // Vasque, miroir avec cadre chromé et serviette sur anneau.
            s.Box(Enamel,-9.802f,.526f,-8.412f,.318f,.582f,.572f,.016f);
            s.Box(Pearl,-9.76f,.836f,-8.412f,.407f,.128f,.61f,.048f);
            s.Oval(Limestone,-9.726f,.897f,-8.412f,.137f,.006f,.247f);
            s.Disc(Zinc,-9.894f,.963f,-8.412f,.018f,.147f);
            s.Rod(Zinc,V(-9.894f,1.031f,-8.412f),V(-9.777f,1.031f,-8.412f),.016f);
            Solid(bath,V(-9.78f,.45f,-8.412f),V(.44f,.9f,.61f));
            s.Box(Zinc,-9.949f,1.571f,-8.412f,.055f,.786f,.566f,.016f);
            s.Box(0x91ABB0,-9.915f,1.571f,-8.412f,.018f,.731f,.513f,.008f);
            s.Box(Glow|Pearl,-9.892f,2.014f,-8.412f,.046f,.036f,.484f,.013f);
            s.Rod(Zinc,V(-7.914f,1.275f,-8.688f),V(-7.914f,1.275f,-8.193f),.015f);
            for(int i=0;i<2;i++)
                s.Box(Zinc,-7.881f,1.275f,-8.688f+i*.495f,.082f,.04f,.035f);
            s.Box(Enamel,-7.911f,1.082f,-8.442f,.049f,.433f,.32f,.019f);
            s.Box(Bone,-7.941f,.937f,-8.442f,.012f,.026f,.312f);
            // WC compact sur le mur nord. Son emprise laisse l'axe de l'entrée libre.
            s.Box(Pearl,-8.342f,.564f,-7.156f,.388f,.624f,.173f,.042f);
            s.Disc(Zinc,-8.342f,.882f,-7.156f,.026f,.014f);
            s.Oval(Pearl,-8.342f,.242f,-7.403f,.194f,.195f,.283f);
            s.Box(Pearl,-8.342f,.178f,-7.37f,.252f,.349f,.277f,.041f);
            s.Oval(Chalk,-8.342f,.434f,-7.44f,.206f,.042f,.267f);
            Solid(bath,V(-8.342f,.238f,-7.38f),V(.414f,.476f,.617f));
            Solid(bath,V(-8.342f,.655f,-7.156f),V(.388f,.438f,.173f));
            LightAt(bath,V(-9.057f,1.948f,-8.187f),0xFFEACA,1.58f,2.31f);
            s.Finish(bath);
        }

        internal static System.Action<Mesh> inspectKitchen;

        static void StudioKitchen(Transform root)
        {
            var kitchen=Child(root,"Cuisine du fond",V(0,0,NorthShift));
            var s=new Shape();
            // Réfrigérateur compact à gauche, plan de travail sous la fenêtre de l'évier.
            s.Box(Chalk,-7.395f,.89f,-7.334f,.61f,1.774f,.588f,.029f);
            s.Box(Rock|0x969889,-7.395f,1.45f,-7.639f,.603f,.615f,.05f,.019f);
            s.Box(Rock|0x969889,-7.395f,.598f,-7.639f,.603f,1.064f,.05f,.019f);
            s.Box(Zinc,-7.592f,1.108f,-7.686f,.054f,.476f,.053f,.013f);
            s.Box(Enamel,-7.324f,1.439f,-7.669f,.125f,.157f,.005f,roll:-9);
            s.Box(Bone,-7.327f,1.427f,-7.673f,.087f,.096f,.005f,roll:-9);
            s.Oval(Clay,-7.329f,1.5f,-7.68f,.019f,.019f,.017f,steps:8);
            Solid(kitchen,V(-7.395f,.89f,-7.36f),V(.61f,1.78f,.64f));
            Solid(kitchen,V(-5.745f,.45f,-7.33f),V(2.65f,.90f,.61f));
            Paillasse(s);
            EvierStudio(s);
            Cuisiniere(s);
            // Étagère à tasses et petite cafetière en métal émaillé.
            s.Box(Heartwood,-5.077f,1.794f,-7.146f,1.266f,.061f,.28f,.009f);
            for(int i=-1;i<=1;i+=2)
            {
                float x=-5.077f+.609f*i;
                s.Box(Zinc,x,1.651f,-7.021f,.037f,.226f,.057f,.004f);
                s.Box(Zinc,x,1.756f,-7.157f,.037f,.016f,.23f,.004f);
                s.Rod(Steel,V(x,1.57f,-7.041f),V(x,1.754f,-7.234f),.012f);
                s.Rod(Tin,V(x,1.552f,-7.048f),V(x,1.552f,-7.052f),.006f);
            }
            CafeStudio(s);
            UtilityKitchen(s);
            Render(kitchen,s.Bake(kitchen.name,inspectKitchen));
        }

        static void Paillasse(Shape s)
        {
            // Caisson sur socle en retrait. Sous la cuve le vide descend jusqu’à 65 cm.
            s.Box(Charcoal,-5.745f,.041f,-7.296f,2.576f,.082f,.466f);
            s.Box(Zinc,-5.745f,.365f,-7.324f,2.625f,.57f,.514f);
            s.Box(Zinc,-5.745f,.745f,-7.566f,2.625f,.19f,.03f);
            s.Box(Zinc,-5.745f,.745f,-7.083f,2.625f,.19f,.032f);
            for(int side=-1;side<=1;side+=2)
                s.Box(Zinc,-5.745f+side*1.299f,.745f,-7.324f,.027f,.19f,.452f);

            // Les quatre chants de la découpe passent sous la lèvre inox de l’évier.
            void Plan(float x0,float x1,float z0,float z1)=>
                s.Box(Honey,(x0+x1)*.5f,.87f,(z0+z1)*.5f,x1-x0,.061f,z1-z0);
            Plan(-7.07f,-4.42f,-7.632f,-7.542f);
            Plan(-7.07f,-6.524f,-7.542f,-7.18f);
            Plan(-5.896f,-4.42f,-7.542f,-7.18f);
            Plan(-7.07f,-4.42f,-7.18f,-7.03f);
            s.Box(Fir,-5.745f,.869f,-7.634f,2.65f,.062f,.019f,.006f);
            s.Box(Heartwood,-5.745f,.844f,-7.644f,2.637f,.006f,.002f);
            for(int i=0;i<4;i++)
                s.Box(Enamel,-6.835f+.434f*i,.462f,-7.589f,.425f,.744f,.047f,.012f);
            s.Box(Enamel,-4.505f,.462f,-7.589f,.128f,.744f,.047f,.009f);

            // Carreaux émaillés, joint en retrait, retour court sous la fenêtre.
            for(int j=0;j<4;j++)
            for(int i=0;i<24;i++)
            {
                bool sill=i>=4&&i<12;
                if(j>0&&sill)continue;
                float x=-7.006f+i*.109f, h=sill?.09f:.109f, y=.901f+.109f*j+h/2;
                int tint=j==2?Enamel:(i*3+j*5)%11<2?Lime:Chalk;
                s.Box(Mortar,x,y,-7.016f,.109f,h,.035f);
                // Face et quatre biseaux, sans subdiviser les faces cachées.
                Vector3 Coin(int a,int b,bool face=false)
                {
                    float inset=face?.003f:0;
                    return V(x+a*(.053f-inset),y+b*(h*.5f-.0015f-inset),face?-7.042f:-7.033f);
                }
                s.Panel(tint,Coin(-1,-1,true),Coin(-1,1,true),Coin(1,1,true),Coin(1,-1,true));
                for(int k=-1;k<=1;k+=2)
                {
                    s.Panel(tint,Coin(k,k),Coin(k,-k),Coin(k,-k,true),Coin(k,k,true));
                    s.Panel(tint,Coin(-k,k),Coin(k,k),Coin(k,k,true),Coin(-k,k,true));
                }
                if(j==2)s.Box(Scuff,x,y+.048f,-7.042f,.099f,.002f,.001f);
            }
        }

        static void Cuisiniere(Shape s)
        {
            // Deux plaques électriques rapportées, de diamètres différents.
            const float axis=-4.944f;
            s.Box(Tin,axis,.9085f,-7.364f,.721f,.016f,.478f,.007f);
            s.Box(Charcoal,axis,.917f,-7.364f,.705f,.011f,.463f,.005f);
            for(int side=-1;side<=1;side+=2)
            {
                float x=axis+.163f*side, r=side<0?.132f:.101f;
                s.Disc(WornSteel,x,.926f,-7.34f,r+.009f,.01f,r+.005f,48);
                s.Disc(Steel,x,.935f,-7.34f,r,.012f,r-.004f,48);
                // Résistance en ruban, dans une coupelle de fonte.
                Vector3 Anneau(int j,float dr)
                {
                    float a=j*(2*PI/48),rad=.016f+(r-.036f)*j/192+dr;
                    return V(x+rad*Cos(a),.9415f+.003f*(1-Abs(dr)/.007f),-7.34f+rad*Sin(a));
                }
                for(int j=0;j<192;j++)
                {
                    s.Panel(Zinc,Anneau(j,-.007f),Anneau(j+1,-.007f),Anneau(j+1,0),Anneau(j,0));
                    s.Panel(Undercoat,Anneau(j,0),Anneau(j+1,0),Anneau(j+1,.007f),Anneau(j,.007f));
                }
                s.Disc(Flint,x,.943f,-7.34f,.019f,.004f);
            }
            // Porte vitrée enchâssée, plinthe ajourée et poignée isolante sur entretoises.
            s.Box(Steel,axis,.46f,-7.605f,.735f,.755f,.062f,.009f);
            s.Box(Charcoal,axis,.418f,-7.646f,.713f,.539f,.026f,.012f);
            s.Box(Tin,axis,.39f,-7.661f,.599f,.385f,.006f,.003f);
            s.Box(Soot,axis,.39f,-7.666f,.591f,.377f,.006f,.003f);
            s.Box(Carbon,axis,.39f,-7.67f,.535f,.325f,.003f);
            for(int i=0;i<2;i++)
            {
                float y=.298f+.112f*i;
                s.Box(Zinc,axis,y,-7.673f,.508f,.005f,.004f);
                for(int j=-7;j<=7;j++)s.Box(Zinc,axis+j*.031f,y+.006f,-7.673f,.003f,.009f,.003f,roll:-20);
            }
            for(int side=-1;side<=1;side+=2)
                s.Box(Tin,axis+.267f*side,.627f,-7.684f,.038f,.041f,.077f,.007f);
            s.Box(Soot,axis,.627f,-7.722f,.542f,.036f,.037f,.013f);
            s.Box(Zinc,axis,.639f,-7.738f,.518f,.003f,.002f);
            for(int j=-6;j<=6;j++)
                s.Box(Soot,axis+.048f*j,.119f,-7.637f,.04f,.009f,.004f);
            s.Box(Zinc,axis,.765f,-7.644f,.713f,.139f,.034f,.008f);
            for(int j=0;j<3;j++)
            {
                float x=axis-.25f+.141f*j;
                for(int n=-3;n<=3;n++)
                {
                    float a=n*.69f;
                    s.Box(Scuff,x+.047f*Sin(a),.76f+.047f*Cos(a),-7.662f,.003f,.009f,.002f,roll:-a*Rad2Deg);
                }
                s.Rod(Tin,V(x,.76f,-7.66f),V(x,.76f,-7.67f),.041f,.039f,32);
                s.Rod(Charcoal,V(x,.76f,-7.67f),V(x,.76f,-7.7f),.037f,.032f,32);
                s.Box(Chalk,x,.779f,-7.701f,.004f,.022f,.003f);
            }
            s.Box(Soot,axis+.209f,.763f,-7.663f,.158f,.064f,.007f,.003f);
            for(int k=0;k<2;k++)
            {
                float x=axis+.169f+.08f*k;
                s.Rod(Tin,V(x,.763f,-7.666f),V(x,.763f,-7.672f),.014f);
                s.Rod(k==0?Patina:Glow|0x55EBB6,V(x,.763f,-7.672f),V(x,.763f,-7.675f),.011f,.009f);
            }
        }

        static void StudioWiring(Transform root)
        {
            Material Circuit(string label)
            {
                var mat=assets.Keep(new Material(assets.surface){name=label});
                mat.SetColor("_BaseColor",new Color(.41f,.41f,.41f));
                return mat;
            }
            studioCool=Circuit("12 · circuit de travail");
            studioWarm=Circuit("12 · circuit de chevet");
            var metal=new Shape();
            var cool=new Shape();
            var warm=new Shape();
            // Trois appliques. Les culots et les pattes sont communs à toutes les teintes.
            void Strip(Shape tubes,float x,float y,float z,float angle,float length)
            {
                metal.At(x,y,z,angle);
                tubes.At(x,y,z,angle);
                metal.Box(Steel,0,0,.025f,length+.109f,.107f,.049f,.009f);
                tubes.Rod(Tube,V(-length/2,0,.077f),V(length/2,0,.077f),.022f);
                for(int i=-1;i<=1;i+=2)
                    metal.Box(Zinc,i*length/2,0,.061f,.049f,.086f,.102f,.01f);
            }
            const float wireX=Station.BedX-1.038f,wireZ=Station.South+.063f,endX=Station.East-.064f;
            const float coldEnd=-10.656f;
            Strip(warm,Station.BedX-.459f,1.467f,Station.South+.013f,0,1.067f);
            Strip(cool,Station.East-.014f,2.09f,coldEnd-.941f,-90,1.878f);
            Strip(cool,-5.077f,1.723f,Station.North-.039f,180,1.083f);
            metal.At();
            metal.Disc(Zinc,wireX,1.86f,wireZ,.016f,1.039f);
            metal.Box(Steel,wireX,1.334f,wireZ,.119f,.129f,.068f,.01f);
            metal.Rod(Zinc,V(wireX,2.367f,wireZ),V(endX,2.367f,wireZ),.018f);
            metal.Rod(Zinc,V(endX,2.367f,wireZ),V(endX,2.367f,coldEnd),.018f);
            metal.Disc(Zinc,endX,2.224f,coldEnd,.016f,.284f);
            for(int i=0;i<=9;i++)metal.Box(Steel,Lerp(wireX+.159f,endX-.19f,i/9f),2.367f,wireZ-.026f,.042f,.069f,.107f);
            metal.Finish(Child(root,"Conduites et appliques"));
            void Connect(Shape tubes,Material mat)
            {
                var rig=Child(root,mat.name);
                tubes.Finish(rig);
                rig.GetComponent<MeshRenderer>().sharedMaterial=mat;
            }
            Connect(cool,studioCool);
            Connect(warm,studioWarm);
            studioLights[0]=LightAt(root,V(-6,2.226f,-10),Pearl,4.36f,5.97f);
            var pendant=studioLights[0];
            pendant.type=LightType.Spot;
            pendant.transform.localRotation=R(90,0,0);
            pendant.spotAngle=144;
            pendant.innerSpotAngle=95;
            pendant.shadows=LightShadows.Soft;
            pendant.shadowBias=.028f;
            pendant.shadowNormalBias=.15f;
            pendant.shadowStrength=.8f;
            studioLights[1]=LightAt(root,V(Station.East-.559f,1.995f,-11.52f),Pearl,2.57f,4.12f);
            studioLights[2]=LightAt(root,V(Station.BedX-.454f,1.47f,Station.South+.452f),Pearl,1.56f,3.27f);
            studioLights[3]=LightAt(root,V(-5.13f,1.644f,Station.North-.557f),Pearl,1.94f,3.13f);
            // Deux rebonds doux éclairent les chevrons et le palier, même de nuit.
            LightAt(root,V(-5.772f,3.032f,-9.25f),0xFFD6A0,2.21f,5.3f);
            LightAt(root,V(Station.West+1.59f,1.838f,-9.91f),0xFFE2BA,1.85f,3.69f);
        }
    }
}
