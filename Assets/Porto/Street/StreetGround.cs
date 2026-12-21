using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // A seamless grain of aggregates at four scales. The limestone joints are
        // also baked here so a walk along the whole street needs only two quads.
        Texture2D Grain(FinishType type)
        {
            if(type>FinishType.Porcelain)return CitySurface(type);
            int style=ArtPass.Level;
            int baseColor=type==FinishType.Asphalt?0x565760:type==FinishType.Porcelain?0x70888d:0xa69c8f;
            if(style>=4 || (style>0 && type==FinishType.Porcelain))
            {
                var flat=owner.Own(new Texture2D(1,1,TextureFormat.RGBA32,false){name=type.ToString()});
                flat.SetPixel(0,0,ArtPass.Paint(baseColor));
                flat.Apply(false,true);
                return flat;
            }
            const int size = 512;
            var tex = owner.Own(new Texture2D(size,size,TextureFormat.RGBA32,true) {
                name = type.ToString(), anisoLevel = 8, filterMode = FilterMode.Trilinear
            });
            var pixels = new Color32[size*size];
            var noise = new float[size*size];
            var random = new System.Random(781);
            for(int i=0; i<noise.Length; i++) noise[i]=(float)random.NextDouble()-.5f;
            float N(int x,int y,int scale)
            {
                int m = size/scale;
                int a=x/scale,b=y/scale,c=(a+1)%m,d=(b+1)%m;
                float u=(x%scale)/(float)scale,v=(y%scale)/(float)scale;
                return Lerp(Lerp(noise[b*size+a],noise[b*size+c],u),
                            Lerp(noise[d*size+a],noise[d*size+c],u),v);
            }
            Color baseTint=ArtPass.Paint(baseColor);
            for(int y=0; y<size; ++y)
            for(int x=0; x<size; ++x)
            {
                int i = y*size+x;
                int hue = 0x615e5e;
                float value = 1f+noise[i]*.42f+N(x,y,4)*.18f+N(x,y,16)*.15f+N(x,y,64)*.14f;
                if(type == FinishType.Limestone)
                {
                    int u = (x+(y/64%2)*64)%128, v = y%64;
                    int edge = Min(Min(u,127-u),Min(v,63-v));
                    hue = 0xa69c8f;
                    value = 1f + (value-1)*.27f + noise[(x-u+512)%512+y/64*512]*.11f;
                    value *= edge==0 ? .67f : edge==1 ? 1.045f : 1;
                }
                if(type == FinishType.Porcelain)
                {
                    float a=(x%128-63.5f)/64f, b=(y%128-63.5f)/64f;
                    float r=Sqrt(a*a+b*b), t=Atan2(b,a);
                    float petals=.46f+.19f*Cos(4*t);
                    bool blue=r<.15f || Abs(r-petals)<.073f || Abs(r-.81f)<.047f ||
                              Abs(Abs(a)-Abs(b)) < .14f && r>.91f;
                    hue=blue ? 0x2f638d : r<petals ? 0x90c4cf : 0xf4eee0;
                    if(Max(Abs(a),Abs(b))>.975f) hue=0x8b928b;
                    value = 1+(value-1)*.14f;
                }
                if(style==3)
                {
                    Color grain=baseTint*(1+(value-1)*(type==FinishType.Limestone?.78f:.48f));
                    grain.a=1;
                    pixels[i]=grain;
                    continue;
                }
                pixels[i] = style==0 ? RGB(Tone(hue,value)) : (Color32)Color.Lerp(baseTint, RGB(Tone(hue,value)),style==1?.33f:.12f);
            }
            tex.SetPixels32(pixels);
            tex.Apply(true,true);
            return tex;
        }

        void Panel(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float u, float v, FinishType surface)
        {
            var n = Vector3.Cross(b-a,d-a).normalized;
            Vertex(a,n,Vector2.zero);
            Vertex(b,n,new Vector2(0,v));
            Vertex(c,n,new Vector2(u,v));
            Vertex(d,n,new Vector2(u,0));
            FaceIndices(surface);
        }

        void Stripe(float x,float z,float width,float depth,int color,float h=.003f)
        {
            float l=x-width/2,r=x+width/2,b=z-depth/2,t=z+depth/2;
            Quad(V(l,h,b),V(l,h,t),V(r,h,t),V(r,h,b),color);
        }

        // One small mask shared by all contact patches. These preserve the
        // darkening under a tyre or a planter even in the shade of a building.
        readonly List<Vector4> contacts = new();
        void Contact(float x,float z,float w,float d) => contacts.Add(new Vector4(x,z,w*.5f,d*.5f));

        Material ContactMaterial()
        {
            const int n=64;
            var tex=owner.Own(new Texture2D(n,n,TextureFormat.RGBA32,true) {
                name="Occlusion au sol",wrapMode=TextureWrapMode.Clamp
            });
            var data=new Color32[n*n];
            for(int y=0;y<n;y++)
            for(int x=0;x<n;x++)
            {
                float u=Abs(2f*x/(n-1)-1),v=Abs(2f*y/(n-1)-1);
                float edge=Pow(u,3)+Pow(v,3);
                data[x+y*n]=new Color32(38,26,24,(byte)(143*SmoothStep(1,0,edge)));
            }
            tex.SetPixels32(data);
            tex.Apply(true,true);
            var m=owner.Own(new Material(shopGlass){name="Ombres de contact"});
            m.SetColor("_BaseColor",Color.white);
            m.SetTexture("_BaseMap",tex);
            m.SetFloat("_Smoothness",0);
            m.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
            m.SetShaderPassEnabled("ShadowCaster",false);
            m.renderQueue=(int)RenderQueue.Transparent-2;
            return m;
        }

        void Grounding()
        {
            if(!shopGlass) return;
            Group("Contacts au sol");
            foreach(var rect in contacts)
            {
                float x=rect.x,z=rect.y,w=rect.z,d=rect.w;
                const float y=.013f;
                Panel(V(x-w,y,z-d),V(x-w,y,z+d),V(x+w,y,z+d),V(x+w,y,z-d),1,1,FinishType.Contact);
            }
        }

        void Paving()
        {
            Group("Promenade et chaussée");
            Solid(0,-.22f,0,76,.44f,12);
            Panel(V(-34,0,-3.6f),V(-34,0,3.6f),V(34,0,3.6f),V(34,0,-3.6f),17,1.8f,FinishType.Asphalt);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*36;
                Panel(V(x-2,0,-3.6f),V(x-2,0,3.6f),V(x+2,0,3.6f),V(x+2,0,-3.6f),1,1.8f,FinishType.Limestone);
                float lo=s<0?-6:3.6f, hi=s<0?-3.6f:6;
                Panel(V(-38,0,lo),V(-38,0,hi),V(38,0,hi),V(38,0,lo),19,.6f,FinishType.Limestone);
                Stripe(0,s*3.55f,68,.1f,0x494448);
                Stripe(0,s*3.72f,76,.24f,0x88796b);
                if(ArtPass.Level<3)for (int i=0;i<95;i++)
                {
                    float center=-37.6f+i*.8f;
                    Stripe(center,s*3.72f,.791f,.229f,Tone(0xe8d8c1,R(.93f,1.02f)),.005f);
                    if(Abs(center)<7.6f && Abs(center)>1.8f)
                        Stripe(center,s*3.639f,.786f,.058f,0xb45242,.007f);
                }
                for(int i=0;i<8;i++)
                    Stripe(s*(3.7f+i*4),0,1.75f,.115f,0xf4e4c9);
                Stripe(0,3.32f*s,67.95f,.067f,0xcdbca7);
                if(ArtPass.Level<2)for(int i=-3;i<=3;i++)
                {
                    float p=i*10+s*1.9f;
                    Stripe(p,s*3.425f,.67f,.3f,Iron,.006f);
                    for(int j=-5;j<=5;j++) Stripe(p+j*.055f,s*3.425f,.036f,.245f,0x151e25,.008f);
                }
                // Wheel tracks wear through the middle of the paint.
                for(int i=0;i<4;i++)
                    Stripe(0,s*(.48f+i*.78f),2.65f,.398f,i==2?0xdccfbf:0xece1ce);
                if(ArtPass.Level>=2)continue;
                for (int i=0; i<3; i++)
                {
                    float mx=s*(7.5f+11*i);
                    Shaft(mx,.001f,.54f*s,.005f,.33f,.33f,0x3c3b3a,Metal,30);
                    Shaft(mx,.006f,.54f*s,.002f,.3f,.3f,0x65605a,Metal,30);
                    for(int j=-4;j<=4;j++)
                        Stripe(mx+j*.056f,.54f*s,.02f,2*Sqrt(.071f-j*j*.0031f),0x434142,.01f);
                }
                // Short repairs in the asphalt, with broken, tapering branches.
                if(ArtPass.Level==0)for(int i=0; i<15; ++i)
                {
                    var p=V(s*R(2.3f,31),.001f,R(-2.25f,2.25f));
                    for(int j=0;j<8;j++)
                    {
                        var q=p+V(R(.055f,.25f),0,R(-.104f,.115f));
                        var w=Vector3.forward*R(.005f,.022f);
                        Quad(p,p+w,q+w*.78f,q,0x514f52);
                        if(j==4) Tri(q,q+w,p+V(-.05f,0,.18f),0x514f52);
                        p=q;
                    }
                }
            }
        }
    }
}
