using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        const int Binding=Canvas|0x37434B, Hessian=Canvas|0x99947B,
            Ticking=Canvas|0xB0AB91, Fatigue=Canvas|0x76765F, Thread=Canvas|0xB9B19D,
            Madder=Canvas|0x8D5448, Rib=Canvas|0x5C3933, Stitch=Canvas|0xAD7765,
            CotSteel=Rock|0x535D57, CotRust=Rock|0x734032, BareMetal=Rock|0x8D8E81;

        // Un seul motif pour le lit, en deux zones séparées par une marge de filtrage.
        // Le coutil suit le plateau du matelas et la laine suit ses propres plis.
        static class BedFabric
        {
            const int Width=512,Height=768;
            static readonly Color32[] pixels=Bake();
            public static Vector2 Wool(Vector3 point,float u,float v)=>new Vector2(u,.018f+.628f*v);
            public static Vector2 Mattress(Vector3 point,float u,float v)=>new Vector2(.5f+.48f*point.x,.83333f+.22f*point.z);

            public static Material Create()
            {
                var tex=assets.Keep(new Texture2D(Width,Height,TextureFormat.RGBA32,true){
                    name="Studio · laine et coutil",wrapMode=TextureWrapMode.Clamp,
                    filterMode=FilterMode.Trilinear,anisoLevel=4
                });
                tex.SetPixels32(pixels);
                tex.Apply(true,true);
                var mat=assets.Keep(new Material(assets.surface){name="Laine de récupération"});
                mat.SetTexture("_BaseMap",tex);
                mat.SetTexture("_EmissionMap",Texture2D.blackTexture);
                mat.SetFloat("_Smoothness",.035f);
                return mat;
            }

            static Color32[] Bake()
            {
                var image=new Color32[Width*Height];
                var rng=new System.Random(1248);
                float[] fibre=new float[256*256];
                for(int k=0;k<fibre.Length;k++)fibre[k]=(float)rng.NextDouble()*2-1;
                float Tap(int i,int j)=>fibre[(i&255)+256*(j&255)];
                float Fleck(float x,float y)
                {
                    int i=FloorToInt(x),j=FloorToInt(y);
                    x-=i;y-=j;
                    return Lerp(Lerp(Tap(i,j),Tap(i+1,j),x),Lerp(Tap(i,j+1),Tap(i+1,j+1),x),y);
                }
                float Strip(float d,float width)=>Clamp01(.5f+(width-Abs(d))*420);
                for(int j=0;j<Height;j++)
                for(int i=0;i<Width;i++)
                {
                    float n=Tap(i,j),fine=Fleck(.37f*i,.39f*j),mottle=Fleck(.044f*i,.038f*j);
                    float age=Fleck(.013f*i,.018f*j);
                    float fibreLight=.082f*n+.052f*fine+.061f*mottle+.073f*age;
                    Color32 rgb;
                    if(j<512)
                    {
                        float u=(i+.5f)/Width,v=((j+.5f)/Height-.018f)/.628f;
                        // Sergé chiné, deux raies pâlies, lisière doublée rabattue à la tête.
                        float thread=u+.0018f*mottle+.0009f*fine;
                        float stripe=Strip(thread-.743f,.017f)+Strip(thread-.777f,.0055f);
                        float binding=Strip(thread-.743f,.028f)+Strip(thread-.777f,.011f);
                        float wear=Clamp01(.6f*age+.32f*mottle+.28f-Abs(v-.51f)*.76f);
                        float tone=1+fibreLight+(((i+j)&3)<2?.042f:-.042f);
                        tone-=.16f*Clamp01(binding)+.17f*Strip(thread-.804f,.003f);
                        tone-=.17f*Strip(thread-.017f,.017f)+.11f*Strip(thread-.034f,.0037f);
                        tone+=.10f*Strip(thread-.028f,.0023f);
                        float pale=16*wear+stripe*(.83f+.07f*mottle)*64;
                        rgb=new Color32((byte)(70*tone+pale),(byte)(83*tone+pale*.82f),(byte)(91*tone+pale*.55f),255);
                    }
                    else
                    {
                        float x=((i+.5f)/Width-.5f)/.48f,z=((j+.5f)/Height-.83333f)/.22f;
                        float row=Repeat(z+.0024f*age+.0008f*n,.079f)-.0395f;
                        float line=Strip(row,.007f)+.66f*Strip(Abs(row)-.016f,.0026f);
                        // L'ancienne housse blanchit en surface et reste sombre sous la taie.
                        float dx=Max(0,Abs(x+.767f-.094f*z)-.112f),dz=Max(0,Abs(z-.081f)-.196f);
                        float shade=Clamp01(1-58*(dx*dx+dz*dz));
                        float tone=1+.65f*fibreLight-.28f*shade*shade;
                        rgb=new Color32((byte)(169*tone-53*line),(byte)(162*tone-37*line),(byte)(139*tone-18*line),255);
                    }
                    image[j*Width+i]=rgb;
                }
                return image;
            }
        }

        // Une grille par pan de tissu. Les normales sont calculées sur les deux voisins,
        // même au raccord d'une manche. Un seul maillage statique par ensemble de tissus.
        sealed class Linen
        {
            readonly List<Vector3> vertices=new(), normals=new();
            readonly List<Vector2> uv=new();
            readonly List<int> indices=new(),printed=new();

            public void Panel(int tint,int columns,int rows,Func<float,float,Vector3> sample,
                bool flip=false,bool wrap=false,Func<Vector3,float,float,Vector2> print=null)
            {
                int start=vertices.Count,stride=columns+1;
                var triangles=print==null?indices:printed;
                Vector2 tile=print==null?assets.Pigment(tint):Vector2.zero;
                for(int j=0;j<=rows;j++)
                for(int i=0;i<=columns;i++)
                {
                    float u=(float)i/columns,v=(float)j/rows;
                    var p=sample(wrap&&i==columns?0:u,v);
                    vertices.Add(p);
                    uv.Add(print==null?tile+new Vector2(u-.5f,v-.5f)*(.744f/RoomAssets.Side):print(p,u,v));
                }
                for(int j=0;j<=rows;j++)
                for(int i=0;i<=columns;i++)
                {
                    int k=start+j*stride+i;
                    int l=i==0?(wrap?k+columns-1:k):k-1;
                    int r=i==columns?(wrap?k-columns+1:k):k+1;
                    Vector3 du=vertices[r]-vertices[l];
                    if(du.sqrMagnitude<1e-14f&&j>0)du=vertices[r-stride]-vertices[l-stride];
                    Vector3 dv=vertices[j==rows?k:k+stride]-vertices[j==0?k:k-stride];
                    // Les passepoils ont des facettes de quelques mm².
                    Vector3 n=Vector3.Cross(du,dv);
                    normals.Add(n*((flip?-1:1)/Max(n.magnitude,1e-12f)));
                    if(i==columns||j==rows)continue;
                    int b=flip?k+stride:k+1,d=flip?k+1:k+stride,c=k+stride+1;
                    triangles.Add(k);triangles.Add(b);triangles.Add(c);
                    triangles.Add(k);triangles.Add(c);triangles.Add(d);
                }
            }

            // Le fil est construit autour de la tangente locale du bord qu'il suit.
            public void Cord(int color,int segments,float radius,Func<float,Vector3> path,Vector3 guide)
            {
                var p=new Vector3[segments+1];
                var side=new Vector3[p.Length];
                var up=new Vector3[p.Length];
                for(int i=0;i<=segments;i++)p[i]=path((float)i/segments);
                for(int i=0;i<=segments;i++)
                {
                    Vector3 tangent=(p[Min(segments,i+1)]-p[Max(0,i-1)]).normalized;
                    side[i]=Vector3.Cross(guide,tangent).normalized;
                    up[i]=Vector3.Cross(tangent,side[i]);
                }
                Panel(color,8,segments,(u,v)=>{
                    int i=RoundToInt(v*segments);
                    return p[i]+radius*(side[i]*Cos(2*PI*u)+up[i]*Sin(2*PI*u));
                },wrap:true);
            }

            public void Finish(Transform parent,string label)
            {
                var mesh=assets.Keep(new Mesh{name=label});
                if(vertices.Count>65535)mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(vertices);
                mesh.SetNormals(normals);
                mesh.SetUVs(0,uv);
                mesh.subMeshCount=printed.Count>0?2:1;
                mesh.SetTriangles(indices,0);
                if(printed.Count>0)mesh.SetTriangles(printed,1);
                mesh.UploadMeshData(true);
                var part=Child(parent,label);
                Render(part,mesh);
                if(printed.Count>0)part.GetComponent<MeshRenderer>().sharedMaterials=new[]{assets.surface,BedFabric.Create()};
            }
        }

        static float Bell(float t)=>Exp(-t*t);

        static void StudioLiterie(Transform root)
        {
            var bed=Child(root,"Lit du studio",V(Station.BedX,0,Station.BedZ));
            Solid(bed,V(0,.205f,0),V(2.064f,.41f,1.424f));
            Solid(bed,V(-1.042f,.355f,0),V(.064f,.71f,1.396f));
            var frame=new Shape();
            var linen=new Linen();
            // Châlit soudé, peinture écaillée aux appuis et patins de caoutchouc.
            for(int j=0;j<17;j++)
                frame.Box(Zinc,-.948f+j*.117f,.297f,0,.064f,.034f,1.341f,.008f);
            for(int j=-3;j<=3;j++)
            {
                frame.Disc(CotSteel,-1.042f,.479f,j*.166f,.013f,.398f,sides:18);
                frame.Disc(Undercoat,-1.042f,.648f,j*.166f,.016f,.009f,.019f,18);
                if(j==-2||j==1)frame.Disc(CotRust,-1.042f,.642f,j*.166f,.0137f,.005f,sides:16);
            }
            frame.Rod(CotSteel,V(-1.042f,.678f,-.568f),V(-1.042f,.678f,.568f),.029f,sides:28);
            // L'émail se décolle surtout là où les mains agrippent la traverse.
            void Wear(float start,float length,float angle,float width,int metal)
            {
                linen.Panel(metal,12,3,(u,v)=>{
                    float scale=.42f+.44f*Sin(PI*u)+.14f*Sin(21*u+angle);
                    float a=angle+(v-.5f)*scale*width+.09f*Sin(12*u);
                    return V(-1.042f+.0297f*Cos(a),.678f+.0297f*Sin(a),start+length*u);
                },flip:true);
            }
            Wear(-.524f,.086f,.44f,.67f,CotRust);
            Wear(-.428f,.022f,.64f,.32f,BareMetal);
            Wear(-.159f,.118f,1.03f,.51f,BareMetal);
            Wear(.239f,.043f,-.22f,.33f,CotRust);
            Wear(.347f,.151f,.47f,.82f,BareMetal);
            Wear(.501f,.026f,.34f,.46f,CotRust);
            for(int side=-1;side<=1;side+=2)
            {
                linen.Cord(CotSteel,18,.029f,t=>V(-1.042f,.578f+.1f*Cos(t*PI/2),
                    side*(.568f+.1f*Sin(t*PI/2))),Vector3.right);
                frame.Rod(CotSteel,V(-1.042f,.272f,.668f*side),V(1,.272f,.668f*side),.035f,sides:24);
                frame.Rod(CotSteel,V(-1.042f,.169f,.668f*side),V(1,.169f,.668f*side),.013f,sides:16);
                for(int foot=-1;foot<=1;foot+=2)
                {
                    float x=foot<0?-1.042f:1,z=.668f*side,h=foot<0?.58f:.303f;
                    frame.Disc(CotSteel,x,h/2,z,.029f,h,sides:24);
                    frame.Disc(Steel,x,.018f,z,.034f,.036f,.032f);
                    frame.Disc(CotRust,x,.041f,z,.03f,.011f);
                    frame.Disc(Zinc,x,.274f,z,.035f,.055f);
                    frame.Rod(BareMetal,V(x,.274f,z),V(x,.274f,.708f*side),.012f,sides:6);
                    frame.Rod(CotSteel,V(x,.274f,z),V(x,.274f,0),.031f,sides:24);
                    frame.Rod(CotSteel,V(x,.109f,z),V(x-foot*.15f,.272f,z),.011f);
                }
                for(int i=0;i<7;i++)
                {
                    float x=-.889f+.297f*i+.067f*Sin(i*7);
                    frame.Oval(i%3==0?BareMetal:CotRust,x,.271f,.702f*side,
                        .021f+.012f*Cos(7*i),.008f,.002f,roll:5*Sin(i),steps:12);
                }
            }
            frame.Finish(bed);
            StudioMattress(linen);
            StudioPillow(linen);
            StudioBlanket(linen);
            linen.Finish(bed,"Matelas de 76 mm et couverture de laine");
            StudioSweatshirt(root);
        }

        static float Sag(float x,float z)=>.032f*Bell((x+.113f)/.437f)*Bell((z-.036f)/.341f);

        // Rectangle à angles arrondis, avec une épaule souple aux deux joncs du matelas.
        static void StudioMattress(Linen cloth)
        {
            Vector3 Ring(float u,float v)
            {
                float t=u*4;
                int corner=Min(3,(int)t);
                float a=corner*PI/2;
                float axisX=corner==0||corner==3?1:-1,axisZ=corner<2?1:-1;
                float q=t-corner;
                float arc=Min(q/.25f,1)*PI/2;
                float angle=a+arc;
                float run=Max(0,(q-.25f)/.75f);
                float y=.352f+.038f*Sin(v*PI-PI/2);
                float radius=.053f+.016f*Sin(PI*v);
                float x=.918f*axisX*(corner%2==0?1-2*run:1)+radius*Cos(angle);
                float z=.584f*axisZ*(corner%2==1?1-2*run:1)+radius*Sin(angle);
                return V(x,y-Sag(x,z)*v,z);
            }
            cloth.Panel(Hessian,128,12,Ring,flip:true,wrap:true);
            for(int j=0;j<2;j++)
            {
                float height=j==0?.12f:.88f;
                cloth.Cord(Fatigue,128,.003f,u=>Ring(u,height),Vector3.up);
            }
            cloth.Panel(Ticking,128,22,(u,v)=>{
                var p=Ring(u,1);
                float x=p.x*(1-v),z=p.z*(1-v);
                return V(x,.39f-Sag(x,z),z);
            },flip:true,wrap:true,print:BedFabric.Mattress);
        }

        static void StudioPillow(Linen cloth)
        {
            // Taie trop grande pour le garnissage, creux décentré sous la tête.
            Vector3 Pillow(float x,float z,bool top)
            {
                float w=1-x*x,d=1-z*z;
                float volume=Sqrt(Max(0,w*d));
                float px=x*(.145f+.015f*d)+.026f*z;
                float pz=z*(.238f+.012f*w)-.016f*x;
                float dip=Bell((x-.13f)*2.03f)*Bell((z+.24f)*2.37f);
                float fold=Sin(18*z+4*x+1)*Bell(4*w)+Sin(16*x-5*z)*Bell(4*d);
                float profile=top?.058f-.036f*dip+.024f*fold:-.014f;
                float baseY=.39f-Sag(-.767f+px,.081f+pz);
                float seam=.009f-.003f*x+.003f*Sin(z*3.4f+1)+.003f*Sin(7*x+4*z);
                return V(-.767f+px,baseY+seam+profile*volume,.081f+pz);
            }
            cloth.Panel(Thread,32,42,(u,v)=>Pillow(2*u-1,2*v-1,true),flip:true);
            cloth.Panel(Ticking,16,22,(u,v)=>Pillow(2*u-1,2*v-1,false));
            for(int edge=-1;edge<=1;edge+=2)
            {
                cloth.Cord(Fatigue,38,.0026f,u=>Pillow(edge,2*u-1,true),Vector3.up);
                cloth.Cord(Fatigue,27,.0026f,u=>Pillow(2*u-1,edge,true),Vector3.up);
            }
        }

        static void StudioBlanket(Linen cloth)
        {
            // u va du traversin au pied du lit. De chaque côté, la laine épouse
            // d'abord un quart de cercle, puis pend avec une ampleur croissante.
            Vector3 Drape(float u,float v,float layer=0)
            {
                float t=v*2-1,a=Abs(t),side=t<0?-1:1;
                float bend=Clamp01((a-.65f)/.13f)*PI/2;
                float fall=Max(0,(a-.78f)/.22f);
                float foot=Clamp01((u-.854f)/.079f)*PI/2;
                float tail=Max(0,(u-.933f)/.067f);
                float x=-.506f+1.433f*Min(1,u/.854f)+.097f*Sin(foot);
                float z=Min(1,a/.65f)*.605f+.084f*Sin(bend);
                float pleat=Sin(27*u+.9f*Sin(7*t)+t)+.56f*Sin(53*u+3*t);
                z+=fall*(.009f+.011f*pleat)+layer*Sin(bend);
                x+=.006f*tail*Sin(21*t+2)+layer*Sin(foot)+(.039f*Sin(4*t+.4f)+.079f*t)*Bell(6*u);
                float sideDrop=.051f*(1-Cos(bend))+fall*(.063f+.033f*Sin(8*u+side)+.018f*side);
                float footDrop=.061f*(1-Cos(foot))+.029f*tail;
                float wave=.007f*Sin(15*u+3*t)+.004f*Sin(19*t-8*u)+.0043f*pleat;
                float fold=Bell((u-.105f+.025f*Sin(5*t))/.044f);
                wave+=fold*(.021f+.011f*Sin(12*t+2))+.015f*Bell((t-.48f+.37f*u)/.09f)*Bell((u-.46f)/.28f);
                // Revers écrasé et faux pli tiré en biais depuis le bord du lit.
                wave+=.011f*Bell((u-.015f)/.019f);
                wave+=.024f*Bell((u-.374f+.21f*t)/.042f)*Bell((t-.46f)/.248f);
                float pinch=.012f*Bell((u-.28f+.063f*Sin(7*t))/.028f)*Bell((t+.27f)/.38f);
                // Même au fond du creux, les plis ne doivent jamais découvrir le matelas.
                float y=.409f-Sag(x,z*side)+Max(-.012f,wave-pinch)-sideDrop-footDrop*(1-.61f*fall)
                    +layer*Cos(bend)*Cos(foot);
                // Là où la laine descend sous le matelas, elle épouse le longeron.
                float rail=SmoothStep(0,1,InverseLerp(.354f,.304f,y))*SmoothStep(0,1,InverseLerp(.68f,.78f,a));
                z=Lerp(z,.708f+.002f*pleat,rail);
                return V(x,y,z*side);
            }
            cloth.Panel(0,80,96,(u,v)=>Drape(u,v),flip:true,print:BedFabric.Wool);
            cloth.Cord(Binding,96,.0026f,v=>Drape(.034f,v,.0013f),Vector3.right);
            // Une reprise cousue juste avant le revers. Elle suit les plis de la couverture.
            Vector3 Patch(float u,float v,float lift=0)=>Drape(.585f+.075f*u+.006f*v,.632f+.051f*v-.005f*u,.0024f+lift);
            cloth.Panel(Binding,10,9,(u,v)=>Patch(u,v),flip:true);
            for(int i=0;i<8;i++)
            {
                float a=(i+.19f)/8;
                for(int j=0;j<=1;j++)
                {
                    float v=.075f+j*.85f;
                    cloth.Panel(Hessian,2,1,(u,t)=>Patch(a+.064f*u,v+.024f*t,.0014f),flip:true);
                }
            }
            // Bordure effilochée sur les pans retombants.
            for(int j=0;j<2;j++)
            {
                int edge=j;
                cloth.Panel(Binding,80,4,(u,v)=>{
                    var p=Drape(u,edge);
                    p.y-=.006f*Sin(v*PI);
                    p.z+=(edge==1?-1:1)*.016f*v;
                    return p;
                },flip:j==1);
                cloth.Cord(Binding,80,.004f,u=>Drape(u,edge),Vector3.up);
            }
            cloth.Panel(Binding,96,4,(u,v)=>Drape(1,u)-V(.016f*v,.007f*Sin(v*PI),0));
            cloth.Cord(Binding,96,.004f,u=>Drape(1,u),Vector3.right);
            cloth.Panel(Binding,96,4,(u,v)=>Drape(0,u)-V(.009f*Sin(v*PI),.03f*v,0),flip:true);
            cloth.Cord(Binding,96,.004f,u=>Drape(0,u),Vector3.right);
        }

        static void StudioSweatshirt(Transform root)
        {
            var rail=Child(root,"Vestiaire du 12",V(-5.28f,0,Station.South+.031f));
            Solid(rail,V(0,1.642f,.152f),V(.624f,1.282f,.304f));
            var s=new Shape();
            var fabric=new Linen();
            s.Box(Heartwood,0,1.909f,.033f,.619f,.225f,.065f,.012f);
            s.Box(Fir,0,2.037f,.153f,.625f,.051f,.306f,.011f);
            s.Rod(Zinc,V(0,1.912f,.062f),V(0,1.912f,.173f),.014f);
            s.Oval(BareMetal,0,1.914f,.176f,.022f,.022f,.016f,steps:24);
            for(int i=0;i<2;i++)
            {
                float y=2.102f+i*.071f;
                s.Box(i==0?Fatigue:Ticking,.009f*i,y,.152f,.423f,.079f,.26f,.038f);
                s.Box(i==0?Hessian:Fatigue,.009f*i,y+.006f,.279f,.367f,.012f,.008f,.004f);
            }
            // Crochet en fil d'acier qui repose sur la patère.
            fabric.Cord(BareMetal,24,.004f,t=>{
                float a=Lerp(-.45f,PI+.18f,t);
                return V(.031f*Cos(a),1.9f+.031f*Sin(a),.141f);
            },Vector3.forward);
            s.Rod(BareMetal,V(-.0305f,1.895f,.141f),V(0,1.859f,.141f),.004f);
            s.Rod(BareMetal,V(0,1.859f,.141f),V(0,1.807f,.141f),.004f);
            for(int side=-1;side<=1;side+=2)
                s.Rod(Honey,V(0,1.817f,.141f),V(.202f*side,1.657f,.141f),.016f,.022f,20);

            // La face avant du sweat regarde vers +Z. Les plis sont plus amples
            // sous les bras, resserrés dans le bord-côte et amortis aux épaules.
            Vector3 Torso(float a,float v,float depth=0)
            {
                float shoulder=SmoothStep(0,1,InverseLerp(.807f,1,v));
                float hem=SmoothStep(0,1,InverseLerp(.08f,.145f,v));
                float side=Sin(a),front=Cos(a);
                float gather=Sin(13*a+v*4)+.43f*Sin(22*a-v*7);
                float ripple=.008f*Sin(8*a+2.3f*v)+.006f*gather*(1-v);
                float width=.181f+.016f*hem+.011f*Sin(v*6)-.107f*shoulder;
                float x=.011f*(1-v)+side*(width+.58f*ripple);
                float y=1.041f+.72f*v+.006f*Sin(5*a)*(1-v)-.043f*shoulder*Max(0,front);
                float r=.064f+.018f*hem+.008f*Sin(3*v)+ripple-.027f*shoulder;
                float z=.152f+front*r+.006f*Sin(7*v+side);
                return V(x,y,z+depth);
            }
            fabric.Panel(Madder,72,46,(u,v)=>Torso((u-.5f)*2*PI,.086f+.914f*v),wrap:true);
            fabric.Panel(Rib,72,7,(u,v)=>Torso((u-.5f)*2*PI,.086f*v),wrap:true);
            fabric.Panel(Rib,72,4,(u,v)=>Vector3.Lerp(Torso((u-.5f)*2*PI,0),V(.011f,1.065f,.152f),v),flip:true,wrap:true);
            fabric.Cord(Stitch,72,.0021f,t=>Torso((t-.5f)*2*PI,.086f),Vector3.up);
            // Fermeture zippée sur sa bande de renfort.
            fabric.Panel(Rib,4,48,(u,v)=>Torso((u-.5f)*.112f,v,.0035f));
            fabric.Cord(BareMetal,48,.0026f,t=>Torso(0,t,.006f),Vector3.right);
            var tab=Torso(0,.87f,.012f);
            s.Box(BareMetal,tab.x,tab.y,tab.z,.014f,.038f,.008f,.003f,roll:9);

            for(int side=-1;side<=1;side+=2)
            {
                // Poignets pendants, manche gonflée sur l'épaule et cassure au coude.
                Vector3 Arm(float u,float v)
                {
                    float a=u*2*PI;
                    float t=SmoothStep(0,1,InverseLerp(.833f,1,v));
                    float lift=SmoothStep(0,1,InverseLerp(.09f,.165f,v));
                    float elbow=Bell((v-.48f)/.193f);
                    float wave=.0039f*Sin(6*a+9*v)+.0051f*Sin(30*v+2*a)*elbow;
                    float r=.04f+.015f*lift+.012f*v+wave-.045f*t;
                    float x=side*(.233f-.038f*v-.054f*t+.017f*elbow);
                    float z=.151f+.064f*(1-v)*(1-v)-.013f*elbow;
                    return V(x+r*Sin(a),1.089f+.612f*v+.013f*side*(1-v)+.006f*Sin(3*a),
                        z+1.16f*r*Cos(a));
                }
                fabric.Panel(Madder,36,34,(u,v)=>Arm(u,.098f+.902f*v),wrap:true);
                fabric.Panel(Rib,36,6,(u,v)=>Arm(u,.098f*v),wrap:true);
                fabric.Cord(Stitch,36,.0024f,u=>Arm(u,.098f),Vector3.up);
                fabric.Cord(Rib,36,.0035f,u=>Arm(u,0),Vector3.up);
                var inner=V(side*.233f,1.124f+.013f*side,.215f);
                fabric.Panel(Rib,36,4,(u,v)=>Vector3.Lerp(Arm(u,0),inner,v),flip:true,wrap:true);
                // Les poches suivent directement les ondulations du devant.
                Vector3 Pocket(float u,float v)
                {
                    float a=side*(.091f+u*(.868f-.431f*SmoothStep(0,1,v)));
                    return Torso(a,.128f+.238f*v,.005f+.006f*Sin(PI*u)*Sin(PI*v));
                }
                fabric.Panel(Madder,16,16,Pocket,flip:side<0);
                fabric.Cord(Rib,24,.006f,t=>Pocket(1,t),Vector3.right);
                fabric.Cord(Stitch,24,.0019f,t=>Pocket(.925f,t),Vector3.right);
                fabric.Cord(Stitch,16,.0017f,t=>Pocket(t,1),Vector3.up);
            }
            // Capuche affaissée derrière le cintre. Le bord retombe sur le col.
            Vector3 Hood(float u,float v)
            {
                float a=2*PI*u,h=Sin(v*PI);
                float x=(.097f+.021f*h+.014f*v)*Sin(a);
                float z=.143f+(.076f+.017f*h+.009f*v)*Cos(a)+.009f*Sin(3*a+2*v);
                float y=1.673f+.116f*v-.068f*Cos(a)*v+.01f*Sin(4*a+v)*v;
                return V(x,y,z);
            }
            fabric.Panel(Madder,48,16,Hood,wrap:true);
            fabric.Panel(Rib,48,12,(u,v)=>Vector3.Lerp(Hood(u,1),V(0,1.664f,.145f),v),wrap:true);
            fabric.Cord(Stitch,48,.0056f,u=>Hood(u,1),Vector3.up);
            for(int side=-1;side<=1;side+=2)
            {
                var eye=Hood(side*.056f,1);
                s.Rod(BareMetal,eye,eye+V(0,0,.011f),.009f,sides:18);
                Vector3 Lace(float t)=>eye+V(side*.011f*Sin(t*6),-(.163f+.027f*side)*t,
                    .012f+.018f*Sin(t*PI*.68f));
                fabric.Cord(Thread,22,.0039f,Lace,Vector3.right);
                s.Rod(Zinc,Lace(1),Lace(1)+Vector3.down*.019f,.0046f);
            }
            s.Finish(rail);
            fabric.Finish(rail,"Sweat zippé en molleton délavé");
        }
    }
}
