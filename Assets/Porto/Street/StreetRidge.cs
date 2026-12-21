using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Modèle d’exposition à cinq portes. Avant en +X et origine au sol.
        // Les arches de la coque épousent le même cercle que les élargisseurs.
        void Ridge(int paint)
        {
            const float axle=1.48f, hub=.407f, arch=.454f, radius=.15f;
            const int liner=0x17191b, basalt=0x292e33, alloy=0x879190, deep=0x0e161a;
            int shadow=Tone(paint,.52f);
            // Hauteur, nez, hayon, demi-largeur. La taille haute et la marche
            // latérale distinguent le tout-terrain des breaks de la ville.
            Vector4[] levels={
                new(.263f,2.303f,-2.316f,.914f),new(.313f,2.381f,-2.402f,.953f),
                new(.397f,2.421f,-2.428f,.972f),new(.568f,2.421f,-2.428f,.972f),
                new(.611f,2.398f,-2.412f,.958f),new(.629f,2.372f,-2.395f,.952f),
                new(.647f,2.378f,-2.382f,.958f),new(.908f,2.372f,-2.37f,.973f),
                new(1.073f,2.356f,-2.365f,.985f),new(1.123f,2.342f,-2.358f,.986f),
                new(1.164f,2.31f,-2.352f,.977f),new(1.19f,2.274f,-2.349f,.965f),
                new(1.2f,2.24f,-2.346f,.954f)
            };
            const int arcSteps=36, round=10;
            float Edge(int n) => arch*Cos(n*PI/arcSteps);
            // Échantillons communs aux lèvres des deux passages de roue.
            float Span(int step,Vector4 level)
            {
                if(step==0)return level.y-radius;
                if(step==1)return axle+arch+.013f;
                if(step<=2+arcSteps)return axle+Edge(step-2);
                if(step==3+arcSteps)return axle-arch-.013f;
                if(step==4+arcSteps)return -axle+arch+.013f;
                if(step<=5+2*arcSteps)return -axle+Edge(step-5-arcSteps);
                if(step==6+2*arcSteps)return -axle-arch-.013f;
                return level.z+radius;
            }
            const int sideCount=7+2*arcSteps, start=round+1, end=start+sideCount, last=end+start;
            Vector3 Hull(int layer,int i,int s,out Vector3 normal)
            {
                var ring=levels[layer];
                float y=ring.x, z=ring.w, x, nx, nz;
                if(i>=start && i<=end)
                {
                    x=Span(i-start,ring);
                    nx=0;nz=1;
                    float d=Abs(Abs(x)-axle);
                    if(d<=arch+.0001f && layer<7)
                    {
                        float low=hub+Sqrt(Max(0,arch*arch-d*d));
                        y=Lerp(low,levels[7].x,InverseLerp(levels[0].x,levels[7].x,y));
                        z=Lerp(.969f,.973f,InverseLerp(hub,levels[7].x,y));
                    }
                }
                else
                {
                    bool nose=i<start;
                    float turn=Clamp((nose?i:last-i)-1,0,round)*PI/(2*round);
                    nx=(nose?1:-1)*Cos(turn);nz=Sin(turn);
                    x=(nose?ring.y-radius:ring.z+radius)+radius*nx;
                    z=i==0||i==last?0:z-radius+radius*nz;
                }
                var diff=levels[Min(layer+1,levels.Length-1)]-levels[Max(0,layer-1)];
                float slope=-((nx>0?diff.y:diff.z)*nx+diff.w*nz)/diff.x;
                normal=layer==levels.Length-1?Vector3.up:V(nx,slope,s*nz).normalized;
                return V(x,y,z*s);
            }
            // Remonter de l’encadrement intérieur jusqu’à la tôle de la caisse.
            // L’ouverture s’arrête sous les montants et laisse le capot entier.
            Vector3 Ledge(int index,Vector3 v)
            {
                var top=levels[levels.Length-1];
                float u=InverseLerp(top.z+radius,top.y-radius,v.x);
                return V(Lerp(-2.134f,.889f,u),1.2f,
                    index>=start && index<=end ? Sign(v.z)*.811f : v.z*.811f/top.w);
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<last;i++)
                {
                    int j=s>0?i:i+1,k=j+s;
                    Vector3 a=Hull(0,j,s,out var na),d=Hull(0,k,s,out var nd);
                    if(i>=start && i<end)
                        Quad(a,d,V(d.x,d.y,.659f*s),V(a.x,a.y,.659f*s),liner);
                    for(int h=1;h<levels.Length;h++)
                    {
                        Vector3 b=Hull(h,j,s,out var nb),c=Hull(h,k,s,out var nc);
                        Smooth(a,b,c,d,na,nb,nc,nd,h<=4?basalt:h==5?liner:paint,h<=5?Clay:Gloss);
                        a=b;d=c;na=nb;nd=nc;
                    }
                    var u=Ledge(j,a);var v=Ledge(k,d);
                    if((u-v).sqrMagnitude<.0000001f)Tri(a,u,d,paint,Gloss);
                    else
                    {
                        Quad(a,u,v,d,paint,Gloss);
                        Quad(u,u-Vector3.up*.655f,v-Vector3.up*.655f,v,0x272527);
                    }
                }
                for(int w=-1;w<=1;w+=2)
                {
                    Vector3 Lip(float angle,float r,float z) => V(w*axle+r*Cos(angle),hub+r*Sin(angle),s*z);
                    for(int n=0;n<arcSteps;n++)
                    {
                        float a=(s>0?n:n+1)*PI/arcSteps,b=a+s*PI/arcSteps;
                        var normal=V(0,0,s);
                        Vector3 Bevel(float t)=>V(.58f*Cos(t),.58f*Sin(t),.815f*s);
                        Quad(Lip(a,.446f,.674f),Lip(a,.446f,1.012f),Lip(b,.446f,1.012f),Lip(b,.446f,.674f),liner);
                        Quad(Lip(a,.446f,1.012f),Lip(a,.488f,1.012f),Lip(b,.488f,1.012f),Lip(b,.446f,1.012f),basalt);
                        Smooth(Lip(a,.488f,1.012f),Lip(a,.514f,.952f),Lip(b,.514f,.952f),Lip(b,.488f,1.012f),
                            normal,Bevel(a),Bevel(b),normal,0x393f43,Clay);
                    }
                    for(int dir=-1;dir<=1;dir+=2)
                        B(w*axle+dir*.475f,.349f,.979f*s,.061f,.129f,.066f,basalt);
                    B(w*axle,.556f,.642f*s,.942f,.625f,.04f,liner);
                }
                // Seuil de protection, marche emboutie et baguettes de portières.
                B(0,.307f,.96f*s,1.966f,.088f,.197f,basalt,Metal);
                B(0,.324f,1.059f*s,1.86f,.022f,.009f,alloy,Metal);
                B(0,.526f,.974f*s,1.916f,.123f,.014f,0x1a2023);
                B(0,.562f,.983f*s,1.859f,.014f,.008f,alloy,Metal);
                for(int p=0;p<3;p++)
                {
                    float x=p==0?1.01f:p==1?-.176f:-1.228f;
                    int lo=p==1?4:8;
                    if(p!=1)
                    {
                        // Le bas de la coupe rejoint le contour de l'aile.
                        float stop=p==0?.624f:.827f;
                        Tube(V(x,stop,s*.975f),V(x,.908f,s*.974f),.0041f,.0041f,liner,Clay,6,false);
                    }
                    for(int h=lo;h<levels.Length;h++)
                    {
                        Vector3 At(Vector4 r)=>V(x,r.x,s*(r.w+.001f));
                        Tube(At(levels[h-1]),At(levels[h]),.0041f,.0041f,liner,Clay,6,false);
                    }
                    if(p==0)continue;
                    Oval(V(x+.18f,1.033f,s*.98f),V(.125f,.042f,.016f),shadow,Clay,14);
                    Tube(V(x+.096f,1.037f,s*1.004f),V(x+.268f,1.037f,s*1.004f),.016f,.017f,alloy,Metal,12);
                    B(x+.25f,1.037f,s*.997f,.039f,.034f,.03f,basalt);
                    B(x+.1f,1.037f,s*.997f,.031f,.032f,.03f,basalt);
                }
                // Nervure du capot et répétiteur, au-dessus des ailes.
                Tube(V(1.046f,1.203f,s*.676f),V(2.23f,1.201f,s*.61f),.009f,.004f,shadow,Gloss,8);
                B(1.258f,1.027f,s*.985f,.239f,.084f,.024f,basalt);
                B(1.248f,1.051f,s*1.001f,.207f,.014f,.011f,Chrome,Metal);
                B(1.158f,1.014f,s*1.001f,.029f,.019f,.011f,0xe58f32,Gloss);
            }
            B(0,.322f,0,4.606f,.167f,1.339f,liner);
            RidgeEnds();
            RidgeWheels();
            RidgeCabin(paint);

            void RidgeEnds()
            {
                // Calandre en retrait entre deux blocs optiques. À l'arrière,
                // le hayon presque vertical porte une bande continue de feux.
                B(2.365f,.888f,0,.078f,.429f,1.685f,basalt);
                B(2.409f,.892f,0,.018f,.382f,1.105f,deep);
                for(int n=-2;n<=2;n++)
                    B(2.423f,.887f+.068f*n,0,.021f,.021f,1.07f,n==2?alloy:basalt,Metal);
                B(2.426f,.474f,0,.025f,.151f,1.148f,liner);
                B(2.398f,.328f,0,.054f,.073f,1.253f,alloy,Metal);
                for(int n=-3;n<=3;n++)
                    B(2.428f,.328f,n*.135f,.009f,.039f,.065f,basalt);
                B(-2.369f,1.009f,0,.031f,.098f,1.675f,0x531719,Gloss);
                B(-2.387f,1.03f,0,.015f,.021f,1.599f,0xb32726,Gloss);
                B(-2.391f,.935f,0,.045f,.033f,.274f,basalt,Metal);
                B(-2.413f,.932f,0,.012f,.011f,.219f,Chrome,Metal);
                B(-2.436f,.429f,0,.02f,.063f,1.394f,alloy,Metal);
                for(int s=-1;s<=1;s+=2)
                {
                    // Deux projecteurs ronds par aile et un retour ambré.
                    B(2.395f,.947f,s*.713f,.047f,.276f,.334f,deep,Gloss);
                    B(2.428f,1.068f,s*.709f,.027f,.031f,.338f,0xe0f3fd,Display);
                    B(2.427f,.998f,s*.865f,.026f,.125f,.026f,0xef9b35,Display);
                    for(int n=0;n<2;n++)
                    {
                        float z=s*(.626f+.144f*n);
                        Tube(V(2.409f,.926f,z),V(2.443f,.926f,z),.071f,.066f,alloy,Metal,24);
                        Tube(V(2.443f,.926f,z),V(2.45f,.926f,z),.055f,.051f,deep,Gloss,20);
                        Oval(V(2.447f,.926f,z),V(.012f,.039f,.039f),0xb6d5e5,Gloss,16);
                    }
                    B(2.435f,.491f,s*.744f,.039f,.143f,.222f,deep);
                    B(2.456f,.501f,s*.744f,.01f,.044f,.147f,0xdcebea,Gloss);
                    Tube(V(2.44f,.799f,0),V(2.44f,.934f,s*.097f),.014f,.014f,Chrome,Metal,8);
                    B(-2.375f,.926f,s*.766f,.053f,.328f,.152f,0x821f26,Gloss);
                    B(-2.408f,.962f,s*.782f,.022f,.224f,.046f,0xfa4538,Display);
                    B(-2.408f,.813f,s*.766f,.021f,.038f,.102f,0xf4d8bb,Gloss);
                    B(-2.44f,.511f,s*.723f,.03f,.042f,.134f,0xb72c21,Gloss);
                    float x=s>0?2.444f:-2.386f,y=s>0?.52f:.817f;
                    B(x,y,0,.035f,.155f,.544f,liner);
                    B(x+s*.019f,y,0,.011f,.123f,.501f,0xd9d5c1);
                    Plate(x+s*.026f,y,s,7306);
                }
            }
        }
    }
}
