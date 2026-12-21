using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Fourgon court. Les anneaux successifs décrivent le bouclier, le capot,
        // la cabine et le pavillon, tous dans le repère du véhicule (avant en +X).
        void UtilityVan(int paint)
        {
            const float axle=1.469f;
            const int rubber=0x242729, trim=0x43484a, glass=0x162732, lens=0xdde7e9;
            int recess=Tone(paint,.81f), line=Tone(paint,.48f);
            float Side(float y)=>.919f-.068f*(y-.85f);
            float Nose(float y)=>1.749f-.86f*(y-1.2f);
            Vector4[] rings={
                // hauteur, avant, arrière, demi-largeur
                new(.211f,2.192f,-2.219f,.875f),new(.249f,2.26f,-2.28f,.905f),
                new(.302f,2.307f,-2.311f,.924f),new(.421f,2.313f,-2.311f,.927f),
                new(.453f,2.286f,-2.287f,.913f),new(.478f,2.261f,-2.256f,.911f),
                new(.526f,2.276f,-2.267f,.925f),new(.744f,2.277f,-2.267f,.926f),
                new(.849f,2.264f,-2.267f,.919f),new(.929f,2.216f,-2.267f,Side(.929f)),
                new(.975f,2.153f,-2.267f,Side(.975f)),
                new(1.14f,1.831f,-2.267f,Side(1.14f)),
                new(1.20f,Nose(1.20f),-2.267f,Side(1.20f)),
                new(1.89f,Nose(1.89f),-2.267f,Side(1.89f)),
                new(1.955f,1.078f,-2.265f,.839f),
                new(2.018f,.997f,-2.252f,.809f),new(2.068f,.891f,-2.219f,.764f),
                new(2.098f,.776f,-2.154f,.704f),new(2.113f,.681f,-2.076f,.616f)
            };
            const int face=8, arc=8, flank=100, count=2*(face+arc)+flank;
            // Déroulé du centre de la calandre au milieu des ouvrants arrière.
            Vector3 Point(int h,int j,int s,out Vector3 n)
            {
                var r=rings[h];
                float y=r.x,f=r.y,b=r.z,w=r.w;
                float x,z,nx,nz;
                const float radius=.163f;
                if(j>=face+arc && j<=face+arc+flank)
                {
                    int step=j-face-arc;
                    // Sous la ceinture, garder les mêmes abscisses autour des roues.
                    if(y>.849f)x=Lerp(f-radius,b+radius,step/(float)flank);
                    else if(step<3)x=Lerp(f-radius,1.964f,step/3f);
                    else if(step>flank-3)x=Lerp(b+radius,-1.964f,(flank-step)/3f);
                    else x=Lerp(1.964f,-1.964f,(step-3f)/(flank-6));
                    z=w;nx=0;nz=1;
                    float d=Abs(Abs(x)-axle);
                    if(d<.401f && y<.849f)
                    {
                        float cut=.346f+Sqrt(.401f*.401f-d*d);
                        y=Lerp(cut,.849f,(y-.211f)/.638f);
                        z=Lerp(.93f,.919f,(y-.211f)/.638f);
                    }
                }
                else
                {
                    bool front=j<face+arc;
                    int a=front?j:count-j;
                    float sign=front?1:-1;
                    float t=Max(a-face,0)*PI/(2*arc);
                    nx=sign*Cos(t);nz=Sin(t);
                    x=(front?f:b)+radius*(nx-sign);
                    z=(w-radius)*Min(1f,a/(float)face)+radius*nz;
                }
                Vector4 delta=rings[Min(h+1,rings.Length-1)]-rings[Max(h-1,0)];
                float dy=-((nx>0?delta.y:delta.z)*nx+delta.w*nz)/delta.x;
                n=h==rings.Length-1?Vector3.up:V(nx,dy,s*nz).normalized;
                return V(x,y,s*z);
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<count;j++)
                {
                    int i=s>0?j:j+1,k=i+s;
                    var a=Point(0,i,s,out var na);
                    var d=Point(0,k,s,out var nd);
                    // Fond des passages de roue.
                    if(j>=face+arc && j<face+arc+flank)
                        Quad(a,d,V(d.x,d.y,s*.641f),V(a.x,a.y,s*.641f),Tyre);
                    for(int h=1;h<rings.Length;h++)
                    {
                        var b=Point(h,i,s,out var nb);
                        var c=Point(h,k,s,out var nc);
                        Smooth(a,b,c,d,na,nb,nc,nd,h<5?trim:h==5?line:paint,h<5?Clay:Gloss);
                        a=b;d=c;na=nb;nd=nc;
                    }
                    Tri(V(-.664f,2.113f,0),d,a,paint,Gloss);
                }
                for(int m=-1;m<=1;m+=2)
                {
                    float station=m*axle;
                    Wheel(station,s);
                    var hub=V(station,.345f,s*.65f);
                    Vector3 Lip(int j)=>V(station+s*.406f*Cos(PI*j/32),.345f+.406f*Sin(PI*j/32),s*.926f);
                    for(int j=0;j<32;j++)
                    {
                        var a=Lip(j);var b=Lip(j+1);
                        Tri(hub,V(a.x,a.y,s*.65f),V(b.x,b.y,s*.65f),Tyre);
                        Tube(a,b,.027f,.027f,rubber,Clay,8,false);
                    }
                    Tube(Lip(0),Lip(0)+Vector3.down*.127f,.027f,.022f,rubber);
                    Tube(Lip(32),Lip(32)+Vector3.down*.127f,.027f,.022f,rubber);
                }
                // Renfort de bas de caisse et baguette de protection latérale.
                B(0,.288f,s*.923f,2.105f,.127f,.051f,rubber);
                B(0,.326f,s*.95f,2.061f,.016f,.012f,trim,Metal);
                B(0,.69f,s*.926f,2.047f,.097f,.034f,rubber);
                B(0,.721f,s*.944f,2.006f,.019f,.011f,trim,Metal);
                B(-1.277f,.884f,s*.921f,1.465f,.055f,.017f,line);
                B(-1.277f,.88f,s*.932f,1.45f,.017f,.012f,Chrome,Metal);
                B(-.694f,2.125f,s*.531f,2.621f,.025f,.048f,recess,Metal);

                Vector3 Door(float x,float y,float offset=.009f)=>V(x,y,s*(Side(y)+offset));
                void Edge(Vector3 a,Vector3 b,float r,int color)=>Tube(a,b,r,r,color,Clay,10);
                // Panneau embouti de la porte coulissante, arêtes adoucies aux quatre coins.
                Vector3 Stamp(int j,float radius,float off)
                {
                    int q=j/6%4;
                    float t=(q+(j%6)/5f)*PI/2;
                    return Door((q==0||q==3?-.124f:-1.912f)+radius*Cos(t),
                        (q<2?1.729f:1.192f)+radius*Sin(t),off);
                }
                for(int j=0;j<24;j++)
                {
                    int i=s>0?j:j+1,k=i+s;
                    var a=Stamp(i,.102f,.004f);var b=Stamp(k,.102f,.004f);
                    Tri(Door(-1,1.45f,.004f),a,b,recess,Gloss);
                    Quad(a,Stamp(i,.127f,.011f),Stamp(k,.127f,.011f),b,line,Metal);
                }
                Edge(Door(.098f,.555f),Door(.098f,1.909f),.006f,line);
                Edge(Door(-1.032f,.705f),Door(-1.032f,1.038f),.006f,line);
                Edge(Door(-.003f,.54f),Door(-.003f,1.849f),.006f,line);
                foreach(float pos in new[]{-.264f,.318f})
                {
                    Oval(Door(pos,.995f),V(.152f,.048f,.015f),line,Gloss,14);
                    B(pos,1.002f,s*.94f,.222f,.036f,.044f,rubber);
                }

                // Baie latérale trapézoïdale et petit déflecteur avant.
                var bl=Door(.195f,1.141f);
                var br=Door(1.523f,1.183f);
                var tl=Door(.195f,1.828f);
                var tr=Door(.923f,1.828f);
                if(s<0)Quad(bl,tl,tr,br,glass,Gloss,0x517785);
                else Quad(br,tr,tl,bl,glass,Gloss,0x517785);
                Edge(bl,br,.027f,rubber);Edge(tl,tr,.026f,rubber);
                Edge(bl,tl,.043f,rubber);Edge(br,tr,.024f,rubber);
                Edge(Door(1.042f,1.177f),Door(.832f,1.833f),.017f,rubber);
                Tube(Door(1.228f,1.11f),V(1.111f,1.205f,.962f*s),.053f,.036f,rubber);
                Oval(V(1.081f,1.271f,.941f*s),V(.102f,.14f,.067f),rubber,Gloss,20);
                Oval(V(1.024f,1.277f,.946f*s),V(.061f,.111f,.059f),Chrome,Gloss,18);
                Oval(Door(1.758f,.897f),V(.073f,.029f,.013f),0xe2a439,Display,12);

                // Optiques à deux lentilles, ligne de jour et répétiteur orange.
                B(2.267f,.746f,s*.58f,.041f,.122f,.326f,rubber);
                var l=V(2.29f,.677f,.376f*s);
                var r=V(2.29f,.686f,.731f*s);
                var u=V(2.277f,.843f,.799f*s);
                var v=V(2.282f,.826f,.447f*s);
                if(s>0)Quad(l,v,u,r,rubber,Gloss);
                else Quad(r,u,v,l,rubber,Gloss);
                for(int j=0;j<2;j++)
                {
                    var p=V(2.289f,.749f,(.501f+.134f*j)*s);
                    Tube(p,p+V(.018f,0,0),.056f,.052f,Chrome,Metal,20);
                    Oval(p+V(.019f,0,0),V(.017f,.042f,.042f),lens,Display,16);
                }
                Edge(v,u,.014f,lens);Edge(v,l,.012f,Chrome);
                Oval(V(2.279f,.749f,s*.729f),V(.019f,.039f,.022f),0xe79a34,Display);
                Oval(V(2.308f,.35f,.656f*s),V(.023f,.058f,.111f),rubber);
                Oval(V(2.326f,.35f,.656f*s),V(.018f,.031f,.069f),lens,Gloss);
                Edge(V(1.765f,1.192f,s*.566f),V(1.836f,1.14f,s*.576f),.008f,recess);
                Edge(V(1.836f,1.14f,s*.576f),V(2.158f,.975f,s*.598f),.008f,recess);
                // Portes battantes à charnières extérieures et bandeaux de feux verticaux.
                B(-2.269f,1.224f,s*.712f,.013f,1.389f,.012f,line);
                B(-2.27f,1.922f,s*.357f,.013f,.013f,.724f,line);
                B(-2.27f,.532f,s*.357f,.013f,.013f,.724f,line);
                for(int j=0;j<2;j++)
                    B(-2.281f,.658f+1.029f*j,s*.708f,.039f,.112f,.125f,trim,Metal);
                Oval(V(-2.221f,1.097f,.782f*s),V(.081f,.397f,.086f),0x5e181b,Gloss,20);
                B(-2.292f,1.143f,.782f*s,.024f,.417f,.082f,0xcd342c,Display);
                B(-2.304f,1.025f,.782f*s,.015f,.067f,.083f,lens,Gloss);
                B(-2.307f,.348f,.695f*s,.021f,.054f,.159f,0xb42e26,Gloss);
            }

            B(0,.222f,0,4.374f,.147f,1.279f,Tyre);
            B(-2.272f,1.226f,-.318f,.013f,1.403f,.015f,line);
            B(-2.283f,.97f,-.494f,.041f,.074f,.301f,rubber);
            B(-2.292f,.988f,-.494f,.039f,.026f,.213f,trim,Metal);
            B(-2.259f,1.993f,0,.032f,.053f,.428f,0xb2201c,Display);
            B(-2.306f,.234f,0,.102f,.067f,1.372f,rubber);
            B(-2.284f,.736f,0,.044f,.164f,.55f,rubber);
            B(-2.31f,.736f,0,.014f,.119f,.521f,Cream);
            Plate(-2.319f,.736f,-1,4175);

            // Grille et prise d'air. Le décrochement central suit les lignes du capot.
            Quad(V(2.285f,.51f,-.294f),V(2.285f,.833f,-.427f),
                 V(2.285f,.833f,.427f),V(2.285f,.51f,.294f),rubber);
            for(int j=0;j<5;j++)
                B(2.293f,.544f+j*.058f,0,.022f,.018f,.593f+.047f*j,j==4?Chrome:trim,Metal);
            B(2.315f,.344f,0,.018f,.136f,1.015f,rubber);
            for(int j=-1;j<=1;j++)B(2.329f,.344f+.039f*j,0,.013f,.013f,.978f,trim,Metal);
            B(2.302f,.496f,0,.062f,.142f,.56f,trim,Metal);
            B(2.337f,.496f,0,.013f,.115f,.523f,Cream);
            Plate(2.345f,.496f,1,4175);

            // Pare-brise cintré avec joint noir au pourtour et deux balais.
            Vector3 Wind(float t,float y)=>V(Nose(y)+.012f+.055f*(1-t*t),y,t*(Side(y)-.133f));
            Vector3 WindNormal(float t)=>V(1,.86f,.158f*t).normalized;
            const float low=1.203f,high=1.879f;
            for(int j=0;j<24;j++)
            {
                float a=j/12f-1,b=(j+1)/12f-1;
                Smooth(Wind(a,low),Wind(a,high),Wind(b,high),Wind(b,low),
                    WindNormal(a),WindNormal(a),WindNormal(b),WindNormal(b),glass,Gloss,0x50717e);
                Tube(Wind(a,low),Wind(b,low),.026f,.026f,rubber,Clay,8,false);
                Tube(Wind(a,high),Wind(b,high),.018f,.018f,rubber,Clay,8,false);
            }
            foreach(int sign in new[]{-1,1})
            {
                Tube(Wind(sign,low),Wind(sign,high),.02f,.02f,rubber);
                var pivot=Wind(sign*.446f,low)+V(.024f,0,0);
                var joint=Wind(sign*.437f,low+.081f)+V(.018f,0,0);
                Tube(pivot,joint,.011f,.008f,rubber);
                Tube(Wind(.437f*sign-.345f,low+.065f)+V(.024f,0,0),
                     Wind(.437f*sign+.345f,low+.097f)+V(.024f,0,0),.012f,.012f,rubber);
            }
        }
    }
}
