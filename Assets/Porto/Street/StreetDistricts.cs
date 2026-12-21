using UnityEngine;
using static UnityEngine.Mathf;
using Lot=Porto.CityPlan.Lot;
using Kind=Porto.CityPlan.Kind;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Chaque entrée est construite dans le repère de la façade, rue vers -Z.
        void CityThreshold(Lot lot,int id,int trim,int stone,float height)
        {
            float w=lot.w,edge=w*.5f;
            void Pot(float x,float z,float sc)
            {
                Shaft(x,.004f,z,.39f*sc,.225f*sc,.333f*sc,0x8f6d50,Clay,20);
                Shaft(x,.39f*sc,z,.079f*sc,.36f*sc,.36f*sc,0xb4997b,Clay,20);
                Shaft(x,.47f*sc,z,.015f,.32f*sc,.32f*sc,Soil,Clay,20);
                Plant(V(x,.47f*sc,z),sc*.81f,.71f,true);
                Solid(x,.41f*sc,z,.57f*sc,.82f*sc,.57f*sc);
            }
            void Apron(float x,float z,float width,float depth)
            {
                float a=x-width/2,b=x+width/2,c=z-depth/2,d=z+depth/2;
                Panel(V(a,.009f,c),V(a,.009f,d),V(b,.009f,d),V(b,.009f,c),width/2,depth/2,FinishType.Limestone);
            }
            void Awning(float x,float width,int color,bool canvas)
            {
                float a=x-width/2,b=x+width/2;
                float y=2.69f;
                int stripe=canvas?2*RoundToInt(width/.78f)+1:1;
                for(int j=0;j<stripe;j++)
                {
                    float l=Lerp(a,b,j/(float)stripe),r=Lerp(a,b,(j+1f)/stripe);
                    int dye=j%2==0?color:0xcfc2a4;
                    var p=V(l,y,-.18f);var q=V(r,y,-.18f);
                    var u=V(l,y-.35f,-1.21f);var v=V(r,y-.35f,-1.21f);
                    Quad(u,p,q,v,dye);Quad(v,q,p,u,Tone(dye,.72f));
                    B((l+r)*.5f,y-.416f,-1.203f,r-l,.15f,.037f,dye);
                }
                foreach(float b0 in new[]{a+.084f,b-.084f})
                {
                    Tube(V(b0,2.15f,-.18f),V(b0,2.366f,-1.19f),.023f,.023f,Iron,Metal);
                    Tube(V(b0,2.68f,-.18f),V(b0,2.37f,-1.19f),.024f,.024f,Iron,Metal);
                }
            }
            if(lot.kind==Kind.Villa||lot.kind==Kind.Maison)
            {
                bool villa=lot.kind==Kind.Villa;
                // Recul pour réserver 1,50 m au piéton entre la bordure et les piliers.
                float depth=Min(4.1f,Abs(lot.z)-(lot.z>0?48.2f:49.2f)-1.9f);
                if(lot.z>25&&lot.z<40)depth=lot.x>36?1.27f:1.74f;
                if(lot.z< -28&&lot.z> -42)depth=Min(3.08f,-lot.z-28.7f);
                depth=Max(.72f,depth);
                Apron(0,-depth*.5f,2.25f,depth);
                if(villa || depth>=1.85f)
                {
                    for(int k=-1;k<=1;k+=2)
                    {
                        float span=edge-1.45f,cx=k*(1.45f+span*.5f);
                        B(cx,.23f,-depth,span,.46f,.27f,stone);
                        B(cx,.472f,-depth,span+.03f,.078f,.32f,0xe0d4ba);
                        Solid(cx,.653f,-depth,span,1.306f,.35f);
                        int pickets=CeilToInt(span/.178f);
                        for(int j=0;j<pickets;j++)
                            B(k*(1.45f+(j+.5f)*span/pickets),.866f,-depth,.025f,.78f,.038f,trim,Metal);
                        B(cx,1.191f,-depth,span,.052f,.053f,trim,Metal);
                        B(cx,.649f,-depth,span,.044f,.049f,trim,Metal);
                        foreach(float px in new[]{k*1.47f,k*(edge-.02f)})
                        {
                            B(px,.706f,-depth,.388f,1.412f,.388f,stone);
                            B(px,1.413f,-depth,.463f,.096f,.463f,0xd5c8ac);
                            Shaft(px,1.493f,-depth,.14f,.151f,.108f,trim,Metal);
                            Oval(V(px,1.716f,-depth),V(.111f,.143f,.111f),0xffe4b4,Glow,18);
                        }
                        if(depth>2.1f)for(int j=0;j<3;j++)ParkShrubs(k*(2.12f+(span-.98f)*j/2),-.6f*depth,.875f,0);
                    }
                    B(1.42f,1.02f,-depth-.226f,.34f,.24f,.13f,trim,Metal);
                    B(1.42f,1.06f,-depth-.307f,.23f,.038f,.027f,Ink,Metal);
                }
                if(villa)
                {
                    B(0,3.02f,-.787f,3.61f,.185f,1.75f,stone);
                    B(0,3.14f,-.787f,3.75f,.088f,1.82f,Ink);
                    foreach(int k in new[]{-1,1})
                    {
                        float x=k*1.44f;
                        Shaft(x,.01f,-1.398f,2.98f,.129f,.098f,stone,Clay,18);
                        Shaft(x,.01f,-1.398f,.27f,.172f,.172f,0x80786c);
                        Shaft(x,2.72f,-1.398f,.174f,.14f,.18f,stone);
                        Solid(x,1.43f,-1.4f,.29f,2.86f,.29f);
                    }
                    B(0,2.94f,-1,.486f,.061f,.417f,0xffd498,Glow);
                    for(int j=0;j<4;j++)B((j-1.5f)*w*.245f,height-.387f,-.155f,.41f,.197f,.27f,stone);
                }
                else if(id%2==0)Pot(-1.76f,-.6f,.84f);
                return;
            }
            if(lot.kind==Kind.Bloc)
            {
                for(int k=-1;k<=1;k+=2)
                {
                    float px=k*(edge-.81f);
                    B(px,height*.5f,-.176f,.83f,height,.384f,0x8c8980);
                    for(int j=1;j<lot.floors;j++)B(px,.55f+3.09f*j,-.39f,.86f,.142f,.11f,0x615e57);
                    for(int j=0;j<3;j++)
                    {
                        float a=k*(1.5f+j*.38f);
                        B(a,1.32f,-.15f,.35f,.62f,.29f,0x535b59,Metal);
                        B(a,1.414f,-.316f,.272f,.036f,.034f,Ink,Metal);
                        B(a,1.23f,-.32f,.128f,.061f,.029f,0xd7ccb1);
                    }
                }
                B(0,2.986f,-.78f,6.27f,.208f,1.78f,0x8e928c);
                B(0,2.852f,-1.123f,1.134f,.072f,.172f,0xececd3,Glow);
                B(0,3.11f,-.79f,6.35f,.064f,1.82f,0x484947);
                B(0,height+.85f,lot.d*.5f,2.4f,1.57f,3.7f,0x73726c);
                WingAerial(-edge*.59f,height+.15f,lot.d*.54f);
                return;
            }
            if(lot.kind==Kind.Nuit)
            {
                int color=lot.name=="Casino Bellevue"?0xffb958:lot.name=="Velours"?0xff658a:
                    lot.name=="Le Silo"?0x68d9cd:0xf38c4a;
                for(int side=-1;side<=1;side+=2)
                {
                    float x=side*(edge-.65f);
                    B(x,height*.5f,-.219f,.751f,height,.521f,Ink,Metal);
                    for(int t=-1;t<=1;t++)
                        B(x+.155f*t,(height+1.13f)*.5f,-.5f,.034f,height-1.51f,.033f,color,Glow);
                    for(int j=0;j<8;j++)
                        B(side*(1.4f+j*.241f),1.383f,-.299f,.071f,1.39f+.429f*Sin(j*1.96f),.052f,0x4b444a,Metal);
                    float post=side*1.553f;
                    for(int j=0;j<3;j++)
                    {
                        float z=-.675f-j*.65f;
                        Shaft(post,.008f,z,.085f,.159f,.071f,Brass,Metal,14);
                        Shaft(post,.079f,z,.898f,.034f,.031f,Brass,Metal,12);
                        Oval(V(post,.98f,z),Vector3.one*.065f,Brass,Metal,14);
                        if(j==0)continue;
                        for(int a=0;a<6;a++)
                        {
                            Vector3 Link(float u)=>V(post,.898f-.146f*Sin(u*PI),z+.65f*u);
                            Tube(Link(a/6f),Link((a+1)/6f),.023f,.023f,0x81273a,Clay,8,false);
                        }
                    }
                    Solid(post,.52f,-1.32f,.143f,1.04f,1.51f);
                }
                for(int k=0;k<3;k++)B(0,height-.10f-k*.154f,-.226f,w+.22f,.046f,.107f,color,Glow);
                // Enseigne perpendiculaire suspendue à deux consoles, recto verso.
                float xx=-(edge-.61f);
                B(xx,4.87f,-1.24f,.225f,2.36f,1.31f,0x1d1e28,Metal);
                for(int k=-1;k<=1;k+=2)
                {
                    B(xx,4.87f+k*.9f,-.46f,.134f,.092f,.99f,Iron,Metal);
                    float plane=xx+k*.127f;
                    Vector3 P(float v,float h)=>V(plane,4.87f+h,-1.24f+v);
                    NeonLine(color,.033f,P(-.45f,0),P(0,.85f),P(.45f,0),P(0,-.85f),P(-.45f,0));
                    for(int j=0;j<3;j++)Oval(P(0,(j-1)*.242f),Vector3.one*.062f,0xffdaa3,Glow,12);
                }
                return;
            }

            if(lot.kind==Kind.Public)
            {
                bool police=lot.name=="Commissariat";
                for(int s=-1;s<=1;s+=2)
                {
                    float x=s*(edge-.872f);
                    for(int j=0;j<11;j++)
                    {
                        float y=3.87f+j*.524f;
                        if(y+.52f>=height)break;
                        B(x,y+.25f,-.106f,.69f,.503f,.23f,Tone(stone,.95f+.035f*(j%3)));
                    }
                    float pillar=s*1.67f;
                    B(pillar,1.29f,-.535f,.25f,2.58f,.282f,stone);
                    B(pillar,.21f,-.535f,.34f,.42f,.37f,0x6a655c);
                    B(pillar,2.433f,-.533f,.34f,.19f,.37f,0xc4c1af);
                    Solid(pillar,1.29f,-.535f,.25f,2.58f,.282f);
                    if(police)
                    {
                        for(int j=0;j<5;j++)
                            B(s*(2+j*(edge-2.6f)/4),1.354f,-.288f,.042f,1.52f,.039f,Ink,Metal);
                        B(s*(edge*.5f+.72f),1.18f,-.298f,edge-2.59f,.046f,.049f,Ink,Metal);
                    }
                    else if(lot.name!="Poste")Pot(s*(edge-1.54f),-.642f,.94f);
                }
                B(0,2.59f,-.89f,4.26f,.17f,1.8f,stone);
                B(0,2.484f,-1.348f,.78f,.055f,.16f,police?0x6a9bff:0xffecb7,Glow);
                if(lot.name=="Les Archives")
                {
                    B(0,height+1.6f,lot.d*.5f,3.62f,5.02f,3.41f,0xb3a68a);
                    B(0,height+3.96f,lot.d*.5f,4.01f,.211f,3.79f,stone);
                    Shaft(0,height+4,lot.d*.5f,3.68f,2.627f,.29f,Ink,Metal,8);
                    Shaft(0,height+7.56f,lot.d*.5f,1.16f,.064f,.046f,Brass,Metal);
                    Oval(V(0,height+7.7f,lot.d*.5f),Vector3.one*.21f,Brass,Metal,16);
                    foreach(int k in new[]{-1,1})
                    {
                        float z=lot.d*.5f+1.72f*k,mid=height+2.48f;
                        Tube(V(0,mid,z),V(0,mid,z+.081f*k),1.25f,1.25f,Ink,Metal,40);
                        Tube(V(0,mid,z+.08f*k),V(0,mid,z+.096f*k),1.11f,1.11f,0xd6c493,Display,40);
                        for(int h=0;h<12;h++)Oval(V(.96f*Cos(h*PI/6),mid+.96f*Sin(h*PI/6),z+.11f*k),Vector3.one*.059f,Ink,Metal,10);
                        Tube(V(0,mid,z+.119f*k),V(.32f*k,mid+.49f,z+.119f*k),.065f,.034f,Ink,Metal);
                        Tube(V(0,mid,z+.119f*k),V(-.58f*k,mid+.54f,z+.119f*k),.056f,.032f,Ink,Metal);
                    }
                }
                return;
            }
            if(lot.kind==Kind.Boutique && lot.name!="Serres du Canal" && lot.name!="Agence immobilière")
            {
                bool cafe=lot.name=="Chez Alma"||lot.name=="La Rotonde";
                bool archives=lot.name=="Le Passage";
                for(int side=-1;side<=1;side+=2)
                {
                    float x=side*(edge+1.03f)*.5f;
                    bool alma=lot.name=="Chez Alma";
                    Awning(x,edge-1.22f,alma?0x24694f:cafe?0x984034:archives?0x435b57:0x354254,cafe||archives);
                    if(alma)
                    {
                        Gueridon(x,-.74f,side);
                        Pot(side*(edge-.48f),-.47f,.81f);
                    }
                    else if(archives || cafe)
                    {
                        B(x,.56f,-.405f,edge-1.47f,.097f,.53f,0xa67f59);
                        B(x,.746f,-.458f,edge-1.56f,.31f,.345f,0x694939);
                        B(x,.891f,-.456f,edge-1.51f,.092f,.39f,0x9b6248);
                        int pots=CeilToInt((edge-1.71f)/.56f);
                        for(int j=0;j<pots;j++)
                        {
                            float px=x+((j+.5f)/pots-.5f)*(edge-1.71f);
                            Plant(V(px,.885f,-.42f),.4f+Cos(j)*.055f,1.08f,true);
                            Bloom(px,1.153f,-.55f,.113f,5);
                        }
                        Solid(x,.436f,-.41f,edge-1.54f,.873f,.52f);
                    }
                    else
                    {
                        for(int j=-1;j<=1;j++)
                        {
                            float px=x+j*.69f;
                            B(px,1.412f,-.24f,.619f,.81f,.039f,0xc9c1ac);
                            B(px,1.525f,-.266f,.529f,.427f,.019f,j==0?0x617f7b:0x958678);
                            B(px,1.21f,-.267f,.472f,.043f,.021f,Ink);
                            B(px-.058f,1.146f,-.267f,.36f,.018f,.021f,Iron);
                        }
                    }
                }
            }
            if(lot.kind==Kind.Atelier && lot.name!="Concessionnaire")
            {
                foreach(int s in new[]{-1,1})
                {
                    float u=s*(edge-.41f);
                    B(u,.966f,-.276f,.273f,1.93f,.256f,0xab7b3c);
                    for(int j=0;j<4;j++)B(u,.28f+j*.433f,-.29f,.283f,.195f,.26f,Ink);
                    B(u,2.297f,-.35f,.319f,.22f,.32f,Ink);
                    B(u,2.268f,-.531f,.236f,.124f,.053f,0xffde91,Glow);
                }
                for(int i=0;i<3;i++)
                {
                    float u=1.65f+i*(edge-2.49f)/2;
                    if(lot.name=="Garage" && u>2.1f && u<8.2f)continue;
                    Shaft(u,0,-.876f,.73f,.087f,.075f,Iron,Metal,14);
                    Shaft(u,.57f,-.876f,.077f,.088f,.088f,0xe1ad58);
                    Solid(u,.365f,-.876f,.17f,.73f,.17f);
                }
            }
        }
    }
}
