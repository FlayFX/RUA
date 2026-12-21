using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // Le plateau remplit l'écran une fois assis. Une seule impression à l'échelle
        // du bois, avec ses mipmaps, évite les traits géométriques sous le pixel.
        static class DeskGrain
        {
            const int W=1024,H=576;
            const float Scale=W/1.6f;
            static readonly Color32[] grain=Bake();

            internal static Texture2D Create()
            {
                var t=assets.Keep(new Texture2D(W,H,TextureFormat.RGBA32,true) {
                    name="Plateau 160 × 90 · atelier",wrapMode=TextureWrapMode.Clamp,
                    filterMode=FilterMode.Trilinear,anisoLevel=4
                });
                t.SetPixels32(grain);
                t.Apply(true,true);
                return t;
            }

            static Color32[] Bake()
            {
                var img=new Color32[W*H];
                var rng=new System.Random(1287);
                float Next(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
                var noise=new float[256*256];
                for(int i=0;i<noise.Length;i++)noise[i]=Next(-1,1);
                float Tap(int x,int y)=>noise[(x&255)+256*(y&255)];
                float Grain(float x,float y)
                {
                    int u=FloorToInt(x),v=FloorToInt(y);
                    x-=u;y-=v;
                    return (1-y)*((1-x)*Tap(u,v)+x*Tap(u+1,v))+y*((1-x)*Tap(u,v+1)+x*Tap(u+1,v+1));
                }
                float Soft(float d)=>Clamp01(1-Abs(d));
                float Halo(float x,float z,float a,float b,float r)
                {
                    float u=Max(0,Abs(x)-a),v=Max(0,Abs(z)-b);
                    float t=Max(0,1-(u*u+v*v)/(r*r));
                    return t*t;
                }
                for(int j=0;j<H;j++)
                for(int i=0;i<W;i++)
                {
                    float x=(i+.5f)/Scale-.8f,z=(j+.5f)/Scale-.45f;
                    bool end=Abs(x)>.713f;
                    float u=end?z:x,v=end?x:z;
                    int board=FloorToInt((v+.45f)/.15f);
                    float joint=Abs(Repeat(v+.45f,.15f)-.075f);
                    float wave=Grain(4*u,18*v);
                    float kx=Repeat(u+.143f*board,.81f)-.405f,kz=Repeat(v+.45f,.15f)-.063f;
                    float k=Max(0,1-32*kx*kx-187*kz*kz);
                    float q=v+.0025f*wave+.004f*Sin(4.5f*u+13*v)+.01f*k*k+board;
                    float g=Grain(4*u,145*q),f=Grain(21*u,446*q),n=Tap(i,j);
                    float light=1+.053f*wave+.055f*g+.034f*f+.031f*n+.057f*Tap(5,board)-.077f*k*k;
                    light-=.087f*Max(0,Sin(842*q+g)-.58f);
                    light-=.28f*Soft((Abs(x)-.713f)/.0022f);
                    if(!end)light-=.29f*Soft((joint-.075f)/.0021f);
                    float edge=Min(.8f-Abs(x),.45f-Abs(z));
                    // La laque ternit sur le chant. Au milieu, l'appui des avant-bras
                    // a décapé le bois bien plus loin que la simple usure d'arête.
                    float scuff=Grain(32*x,53*z)+.36f*f+.16f*n;
                    float elbow=Halo(Abs(x)-.289f,z+.443f,.059f,.016f,.137f);
                    float rub=Soft(edge/.054f)+elbow*.69f;
                    float bare=Clamp01((rub-.75f+.18f*scuff+.15f*wave)*2.45f);
                    light-=.186f*Soft(edge/.083f);
                    light+=.16f*Soft(edge/.014f)*Max(0,wave+f+.27f);
                    light-=.067f*Max(0,Grain(5*x-3,8*z)*1.3f+.72f);
                    // Cœur des nœuds, visible dans les zones de plateau non couvertes.
                    if(k>.69f&&!end)
                    {
                        float r=Sqrt(kx*kx*1450+kz*kz*8500);
                        light-=.26f*Soft(r)+.12f*Soft((r-1.17f-.14f*g)/.24f);
                    }
                    // Marques laissées par le sous-main, les appareils et une ancienne tasse.
                    light-=.23f*Halo(x,z,.377f,.275f,.022f);
                    light-=.27f*Halo(x+.565f,z-.126f,.107f,.102f,.065f);
                    light-=.22f*Halo(x-.575f,z+.111f,.106f,.071f,.056f);
                    float ring=Sqrt((x+.574f)*(x+.574f)+(z+.193f)*(z+.193f));
                    light-=(.216f+.064f*n+.119f*wave)*Soft((ring-.047f-.0012f*f)/.0055f);
                    light+=.086f*Soft((ring-.051f)/.0025f);
                    float water=Sqrt((x+.536f)*(x+.536f)+(z+.249f)*(z+.249f));
                    light-=(.103f+.071f*scuff)*Soft((water-.047f)/.0048f);
                    float pale=bare*(.87f+.15f*g+.11f*f+.071f*n);
                    light=Clamp(light,.23f,1.34f);
                    img[j*W+i]=new Color32((byte)(148*light+22*pale),(byte)(102*light+32*pale),
                        (byte)(64*light+39*pale),255);
                }
                // Laque entaillée. La seconde lèvre, plus claire, ne suit pas toujours
                // la coupe jusqu'au bout. Les coordonnées sont en mètres depuis le centre.
                void Cut(float x,float z,float dx,float dz,float radius)
                {
                    float x0=(x+.8f)*Scale,z0=(z+.45f)*Scale;
                    float length=Sqrt(dx*dx+dz*dz)*Scale;
                    int steps=CeilToInt(length*1.5f);
                    float nx=-dz*Scale/length,nz=dx*Scale/length;
                    float last=0;
                    for(int i=0;i<=steps;i++)
                    {
                        float t=i/(float)steps;
                        last=.93f*last+Next(-.18f,.18f);
                        float w=radius*(1-.72f*t)*Next(.76f,1.15f);
                        for(int s=0;s<2;s++)
                        {
                            float offset=last+s*w;
                            float px=x0+dx*Scale*t+nx*offset,pz=z0+dz*Scale*t+nz*offset;
                            int a=RoundToInt(px),b=RoundToInt(pz);
                            for(int j=b-2;j<=b+2;j++)
                            for(int k=a-2;k<=a+2;k++)
                            {
                                if((uint)k>=W||(uint)j>=H)continue;
                                float dist=Sqrt((k-px)*(k-px)+(j-pz)*(j-pz));
                                float coverage=Clamp01(w*(s==0?1:.68f)+.2f-dist);
                                int m=j*W+k;
                                img[m]=Color32.Lerp(img[m],s==0?new Color32(77,50,32,255):new Color32(213,171,116,255),
                                    coverage*(s==0?.57f:.34f));
                            }
                        }
                    }
                }
                for(int i=0;i<66;i++)
                {
                    float side=i%2==0?1:-1;
                    float x=side*Next(.41f,.78f),z=Next(-.432f,.36f);
                    Cut(x,z,-side*Next(.014f,.128f),Next(-.019f,.069f),Next(.49f,1.57f));
                }
                for(int i=0;i<19;i++)
                    Cut(Next(-.651f,.51f),Next(-.441f,-.312f),Next(.03f,.177f),Next(.004f,.052f),Next(.58f,1.47f));
                Cut(-.621f,-.427f,.218f,.12f,1.53f);
                Cut(-.436f,-.422f,.13f,.085f,1.16f);
                Cut(.351f,-.315f,.167f,-.064f,1.5f);
                // Initiales gravées, en bas à gauche.
                Cut(-.462f,-.363f,.003f,.023f,1.22f);
                Cut(-.46f,-.341f,.01f,-.003f,1.18f);
                Cut(-.45f,-.344f,.003f,-.011f,1.12f);
                Cut(-.447f,-.355f,-.014f,-.008f,1.25f);
                Cut(-.439f,-.363f,.005f,.023f,1.39f);
                Cut(-.434f,-.34f,.006f,-.013f,1.16f);
                Cut(-.428f,-.353f,.011f,.014f,1.15f);
                Cut(-.417f,-.339f,.001f,-.023f,1.28f);
                return img;
            }
        }
    }
}
