using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        const int Bottle = Limewash|0x465E59, Exposed = Rock|0x857865, Rust = Rock|0x805337,
            Undercoat=Rock|0x625D4E, Scuff=0xA8A28B, Charcoal=0x262B2B, Tin=0x7A807A;
        static GameObject studioShade;
        internal static void ContactSetting(bool enabled)
        {
            if(IsLoft && studioShade && studioShade.activeSelf!=enabled)studioShade.SetActive(enabled);
        }

        // Liseré de peinture à l'huile sur le soubassement, interruptions aux baies.
        static void StudioBasePaint(Shape s,float left,float right,float low,float high)
        {
            float bottom=Max(.117f,low),top=Min(1.017f,high);
            if(top-bottom<.017f)return;
            var random=new System.Random(8703+(int)(left*105+right*304));
            float F()=>(float)random.NextDouble();
            void Chip(float x,float y,float span,float h,int ink,float z)
            {
                s.Panel(ink,V(x,y,z),V(x+span*.84f,y+h*.08f,z),
                    V(x+span,y+h*.48f,z),V(x+span*.29f,y+h,z));
            }
            // Les fissures et le manque de peinture sont concentrés aux points de frottement.
            if(top>.55f)
            {
                s.Panel(Bottle,V(left,bottom,.015f),V(right,bottom,.015f),
                    V(right,top,.015f),V(left,top,.015f));
                if(top>1)
                {
                    s.Box(Charcoal,(left+right)/2,top-.025f,.017f,right-left,.037f,.004f);
                    s.Box(Exposed,(left+right)/2,top+.008f,.016f,right-left,.007f,.005f);
                }
                float width=right-left;
                for(int j=0;j<5+width*3;j++)
                {
                    float x=left+width*F();
                    float y=j%3==0 ? top-.012f-F()*.046f : bottom+Pow(F(),2.3f)*(top-bottom);
                    for(int k=0;k<4;k++)
                    {
                        float u=x+.127f*(F()-.5f);
                        float v=y+.099f*(F()-.5f);
                        float length=.006f+.075f*F(),h=.004f+.028f*F();
                        if(u<left||u+length>right||v<bottom||v+h>top)continue;
                        Chip(u,v,length,h,k==0?Exposed:k==1?Undercoat:Mortar,.0205f+k*.00036f);
                    }
                }
            }
        }

        static void Radiator(Transform root)
        {
            var t=Child(root,"Radiateur en fonte · mur est",V(Station.East-.007f,0,Station.North-1.42f),-90);
            var s=new Shape();
            const int paint=Rock|0x858274;
            for(int i=0;i<19;i++)
            {
                float x=(i-9)*.064f;
                s.Box(Undercoat,x,.385f,.032f,.045f,.522f,.04f,.016f);
                s.Box(paint,x,.385f,.079f,.042f,.512f,.078f,.017f);
                float run=.305f+.081f*Cos(i*7.41f);
                s.Box(Scuff,x,.586f-.5f*run,.118f,.006f,run,.003f);
                if(i==2||i==3||i==11||i==17)
                {
                    float y=.161f+.026f*Sin(i*2.7f);
                    s.Panel(Rust,V(x-.012f,y,.1181f),V(x+.009f,y+.004f,.1181f),
                        V(x+.007f,y+.03f,.1181f),V(x-.005f,y+.015f,.1181f));
                    s.Box(Undercoat,x-.004f,y+.033f,.1184f,.009f,.013f,.002f);
                }
            }
            foreach(float h in new[]{.171f,.583f})
            {
                s.Rod(Tin,V(-.71f,h,.061f),V(.71f,h,.061f),.026f);
                for(int side=-1;side<=1;side+=2)
                {
                    s.Rod(Undercoat,V(side*.6f,h,.061f),V(side*.66f,h,.061f),.037f,sides:6);
                    s.Rod(Tin,V(side*.71f,h,.061f),V(side*.71f,h,-.005f),.02f);
                }
            }
            s.Disc(Tin,.675f,.629f,.061f,.016f,.093f);
            s.Disc(Bottle,.675f,.675f,.061f,.047f,.024f,sides:20);
            Solid(t,V(0,.39f,.06f),V(1.46f,.60f,.12f));
            s.Finish(t);
        }

        // Patine sur les portes en tôle. Les éclats suivent les bords et les poignées,
        // les dalles, revêtements neufs et zones propres restent intacts.
        static void EnamelWear(Shape s,float x,float y,float z,float w,float h,int seed)
        {
            var rng=new System.Random(seed);
            float F()=>(float)rng.NextDouble();
            for(int k=0;k<3;k++)
            {
                float cx=x+(k==0?-.46f:k==1?.42f:.22f)*w;
                float cy=y+(k==0?.405f:k==1?-.45f:.36f)*h;
                for(int j=0;j<10;j++)
                {
                    float a=cx+.077f*(F()-.5f),b=cy+.091f*(F()-.5f);
                    float length=.003f+F()*(j==0?.09f:.024f);
                    float r=Min(x+w*.475f,a+length);
                    if(r-a<.002f||a<x-w*.477f||Abs(b-y)>h*.467f)continue;
                    float d=z-j*.00017f;
                    s.Panel(j%5==0?Rust:j%3==0?Scuff:Undercoat,
                        V(r,b,d),V(a,b+.008f*F(),d),V(a+.001f,b+.009f,d),V(r-.001f,b+.003f,d));
                }
            }
        }

        static void UtilityKitchen(Shape s)
        {
            for(int i=0;i<4;i++)
            {
                float x=-6.79f+.522f*i;
                EnamelWear(s,x,.463f,-7.614f,.51f,.74f,108+i);
                // Poignées rapportées, grilles d'aération embouties et charnières.
                for(int k=-1;k<=1;k+=2)
                {
                    s.Box(Undercoat,x+.096f*k,.764f,-7.632f,.024f,.031f,.046f,.005f);
                    s.Box(Tin,x-.234f,.434f+.244f*k,-7.624f,.023f,.086f,.018f,.005f);
                }
                s.Box(Tin,x,.764f,-7.656f,.21f,.018f,.021f,.008f);
                for(int j=0;j<3;j++)
                {
                    float y=.202f+j*.024f;
                    s.Box(Charcoal,x,y,-7.615f,.19f,.01f,.004f);
                    s.Box(Enamel,x,y+.007f,-7.62f,.194f,.01f,.013f,.004f);
                }
            }
            EnamelWear(s,-7.395f,.598f,-7.666f,.603f,1.064f,711);
            EnamelWear(s,-7.395f,1.45f,-7.666f,.603f,.615f,916);
            for(int i=0;i<7;i++)s.Box(Charcoal,-7.593f+.065f*i,.14f,-7.666f,.041f,.013f,.004f);
            for(int k=0;k<2;k++)s.Box(Tin,-7.131f,.84f+.745f*k,-7.663f,.033f,.104f,.019f,.006f);
            // Prises rapportées au-dessus et au-dessous du joint, chrome poli aux extrémités.
            s.Box(Charcoal,-7.592f,1.136f,-7.686f,.056f,.014f,.056f,.005f);
            for(int side=-1;side<=1;side+=2)
            {
                float y=side<0?.995f:1.249f,h=side<0?.237f:.183f;
                s.Box(Undercoat,-7.592f,y,-7.711f,.037f,h,.008f,.004f);
                for(int end=-1;end<=1;end+=2)
                {
                    float cap=y+end*h*.5f;
                    s.Box(Tin,-7.592f,cap,-7.689f,.059f,.021f,.062f,.006f);
                    s.Box(Scuff,-7.598f,cap+.003f,-7.7203f,.027f,.002f,.001f);
                }
            }
            // Égouttoir nervuré, incliné vers l'évier. La bonde et l'embase
            // conservent le même axe que le col de cygne et le bac du studio.
            s.Box(Tin,-5.659f,.905f,-7.361f,.41f,.016f,.415f,.007f);
            for(int j=0;j<7;j++)
            {
                float z=-7.515f+j*.051f;
                s.Box(Zinc,-5.657f,.914f,z,.341f,.01f,.019f,.005f,roll:.8f);
            }
            s.Disc(Tin,-6.21f,.908f,-7.108f,.046f,.019f,.036f);
            s.Disc(Scuff,-6.21f,1.09f,-7.296f,.021f,.018f);
            s.Disc(Charcoal,-6.21f,.923f,-7.271f,.026f,.003f);
            for(int i=0;i<4;i++)
                s.Rod(Tin,V(-6.21f,.924f,-7.271f),V(-6.21f+Cos(i*PI/2)*.027f,.924f,-7.271f+Sin(i*PI/2)*.027f),.0027f,sides:6);
            for(int side=-1;side<=1;side+=2)
            {
                float x=-6.21f+side*.105f;
                s.Disc(Tin,x,.924f,-7.108f,.031f,.047f,.021f);
                s.Disc(Zinc,x,.958f,-7.108f,.028f,.031f);
                s.Disc(side<0?Clay:Deep,x,.974f,-7.108f,.015f,.003f);
            }
            // Plaques spiralées, fonte brunie et boutons rayés par les usages.
            for(int k=-1;k<=1;k+=2)
            {
                float x=-4.944f+.159f*k;
                s.Disc(Undercoat,x,.941f,-7.365f,.114f,.004f,sides:40);
                Vector3 Ring(int j,float offset)
                {
                    float a=j*(2*PI/32),r=.019f+.00092f*j+offset;
                    return V(x+r*Cos(a),.944f+.002f*(1-Abs(offset)/.01f),-7.365f+r*Sin(a));
                }
                for(int j=0;j<90;j++)
                {
                    s.Panel(Charcoal,Ring(j,-.01f),Ring(j+1,-.01f),Ring(j+1,0),Ring(j,0));
                    s.Panel(Steel,Ring(j,0),Ring(j+1,0),Ring(j+1,.01f),Ring(j,.01f));
                }
                s.Box(Charcoal,x,.943f,-7.558f,.004f,.003f,.018f);
            }
            for(int j=0;j<3;j++)
            {
                float x=-5.173f+.102f*j;
                s.Rod(Tin,V(x,.74f,-7.668f),V(x,.74f,-7.678f),.026f);
                s.Box(Charcoal,x,.752f,-7.682f,.005f,.02f,.006f);
            }
            s.Box(Carbon,-4.94f,.414f,-7.655f,.502f,.308f,.005f);
            for(int i=0;i<6;i++)s.Box(Zinc,-4.94f,.281f+i*.021f,-7.658f,.448f,.005f,.003f);
        }

        // Une seule pénombre continue. Les pieds de meubles gardent leur taille réelle.
        static void StudioOcclusion(Transform root)
        {
            const int w=544,h=408;
            var tex=assets.Keep(new Texture2D(w,h,TextureFormat.RGBA32,true){name="Studio · pénombres",wrapMode=TextureWrapMode.Clamp});
            var px=new Color32[w*h];
            for(int i=0;i<px.Length;i++)
            {
                float x=Station.West+(i%w+.5f)*Station.Width/w,z=Station.South+(i/w+.5f)*Station.Depth/h;
                float Shade(float cx,float cz,float dx,float dz,float edge)
                {
                    float a=Max(0,Abs(x-cx)-dx)/edge,b=Max(0,Abs(z-cz)-dz)/edge;
                    float v=Max(0,1-a*a-b*b);
                    return v*v;
                }
                float jamb=Max(0,.53f-Abs(z-Station.GateZ));
                float west=x-Station.West;
                float wall=Min(Min(Sqrt(west*west+jamb*jamb),Station.East-x),Min(z-Station.South,Station.North-z));
                float v=.44f*Exp(-5.7f*wall)+.24f*Exp(-28*wall);
                v+=.52f*Shade(Station.BedX,Station.BedZ,.92f,.49f,.53f);
                v+=.37f*Shade(-5.97f,Station.North-.39f,1.49f,.27f,.35f);
                v+=.39f*Shade(Station.West+2.20f,Station.North-.97f,.03f,.94f,.32f);
                v+=.25f*Shade(Station.West+.57f,Station.North-1.84f,.58f,.07f,.31f);
                v+=.25f*Shade(Station.West+2.11f,Station.North-1.84f,.13f,.07f,.31f);
                v+=.21f*Shade(Station.East-.07f,Station.North-1.42f,.05f,.55f,.27f);
                v+=.19f*Shade(-6,-10,.56f,.26f,.78f);
                v+=.3f*Shade(-6,-11.03f,.18f,.14f,.37f);
                for(int a=-1;a<=1;a+=2)
                {
                    v+=.44f*Shade(-6+a*.679f,-10,.035f,.36f,.096f);
                    for(int b=-1;b<=1;b+=2)
                        v+=.6f*Shade(-6+a*.224f,-11.03f+.211f*b,.022f,.021f,.081f);
                }
                px[i]=new Color32(0,0,0,(byte)(Min(.86f,v)*255));
            }
            tex.SetPixels32(px);tex.Apply(true,true);
            var mat=assets.Keep(new Material(Resources.Load<Shader>("Enseigne")){name="Ombres du studio"});
            mat.SetTexture("_MainTex",tex);
            mat.SetColor("_Ink",new Color(.037f,.027f,.022f,1));
            mat.renderQueue=(int)RenderQueue.Transparent-2;
            var mesh=assets.Keep(new Mesh{name="Pénombres · sol du 12"});
            float f=.007f;
            mesh.vertices=new[]{V(Station.West,f,Station.South),V(Station.West,f,Station.North),
                V(Station.East,f,Station.North),V(Station.East,f,Station.South)};
            mesh.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};
            mesh.triangles=new[]{0,1,2,0,2,3};
            mesh.UploadMeshData(true);
            studioShade=Child(root,"Ombres de contact du studio").gameObject;
            studioShade.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=studioShade.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=mat;renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
        }
    }
}
