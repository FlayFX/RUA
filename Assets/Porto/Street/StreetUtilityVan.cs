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
            // Les vitrages prennent la place des faces de tôle. La chute du
            // montant avant suit le pare-brise, le montant central reste droit.
            const float low=1.2f,high=1.89f,pillar=.195f;
            const int middle=34;
            float Quarter(float y)=>Nose(y)-.219f;
            var pane=shopGlass?FinishType.RidgeGlass:Gloss;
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
                    if(h>=11 && h<=14)
                    {
                        float corner=f-radius-.056f;
                        x=step==0?f-radius:step<=middle
                            ?Lerp(corner,pillar,(step-1f)/(middle-1))
                            :Lerp(pillar,b+radius,(step-middle)/(float)(flank-middle));
                    }
                    else if(y>.849f)x=Lerp(f-radius,b+radius,step/(float)flank);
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
                        int step=j-face-arc;
                        bool window=h==13 && step>=1 && step<middle;
                        if(window)
                            Smooth(a,b,c,d,na,nb,nc,nd,glass,pane,0x517785);
                        else if(h!=13||j>=face)
                        {
                            Smooth(a,b,c,d,na,nb,nc,nd,h<5?trim:h==5?line:paint,h<5?Clay:Gloss);
                            if(shopGlass && h>=8 && step<=middle+4)
                                Quad(d,c,b,a,rubber);
                        }
                        a=b;d=c;na=nb;nd=nc;
                    }
                    Tri(V(-.664f,2.113f,0),d,a,paint,Gloss);
                    if(shopGlass && j<face+arc+middle+5)
                        Tri(V(-.664f,2.113f,0),a,d,trim);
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
                var bl=Door(pillar,low,0);
                var br=Door(Quarter(low),low,0);
                var tl=Door(pillar,high,0);
                var tr=Door(Quarter(high),high,0);
                Edge(bl,br,.027f,rubber);Edge(tl,tr,.026f,rubber);
                Edge(bl,tl,.043f,rubber);Edge(br,tr,.024f,rubber);
                Edge(Door(1.042f,low,0),Door(.832f,high,0),.017f,rubber);
                Tube(Door(1.228f,1.11f),V(1.111f,1.205f,.962f*s),.053f,.036f,rubber);
                Oval(V(1.081f,1.284f,.941f*s),V(.102f,.157f,.067f),rubber,Gloss,20);
                Oval(V(1.024f,1.289f,.946f*s),V(.064f,.124f,.059f),Chrome,Gloss,18);
                Oval(V(1.176f,1.277f,.941f*s),V(.009f,.012f,.041f),0xffb668,Display,12);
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
                Edge(l,r,.009f,trim);Edge(r,u,.013f,rubber);
                Tube(u+V(.004f,0,0),u+V(.004f,-.097f,-.039f*s),.01f,.012f,lens,Display);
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
            Vector3 Ledge(float t,float y)=>V(Nose(y),y,t*(Side(y)-.163f));
            Vector3 Wind(float t,float y)=>Ledge(t,y)+Vector3.right*(.048f*(1-t*t));
            Vector3 WindNormal(float t)=>V(1,.86f,.135f*t).normalized;
            for(int j=0;j<24;j++)
            {
                float a=j/12f-1,b=(j+1)/12f-1;
                Smooth(Wind(a,low),Wind(a,high),Wind(b,high),Wind(b,low),
                    WindNormal(a),WindNormal(a),WindNormal(b),WindNormal(b),glass,pane,0x50717e);
                void Bridge(float y,int color,FinishType finish)
                {
                    var l=Ledge(a,y);var r=Ledge(b,y);
                    var u=Wind(a,y);var v=Wind(b,y);
                    if(j==0)Tri(l,r,v,color,finish);
                    else if(j==23)Tri(l,r,u,color,finish);
                    else Quad(l,r,v,u,color,finish);
                    if(!shopGlass)return;
                    if(j==0)Tri(v,r,l,rubber);
                    else if(j==23)Tri(u,r,l,rubber);
                    else Quad(u,v,r,l,rubber);
                }
                Bridge(low,rubber,Clay);
                Bridge(high,paint,Gloss);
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
            if(shopGlass) UtilityCabin();
        }

        // Cabine trois places. Le conducteur se tient côté +Z. Le plancher
        // descend sous les assises et se referme sur le tablier avant.
        void UtilityCabin()
        {
            const int charcoal=0x24292d, slate=0x475258, cloth=0x596972,
                      canvas=0x737f82, vinyl=0x323b40, silver=0x9faaaa;
            B(.839f,.457f,0,1.548f,.09f,1.262f,charcoal);
            B(1.601f,.805f,0,.114f,.697f,1.26f,vinyl);
            B(.487f,1.955f,0,.906f,.052f,1.538f,canvas);
            B(.07f,1.222f,0,.072f,1.511f,1.629f,slate);
            B(.11f,1.765f,0,.03f,.085f,1.628f,vinyl);
            // Nervures du panneau de séparation et rail de ceinture.
            for(int j=-4;j<=4;j++)
            {
                float z=j*.171f;
                Tube(V(.092f,.863f,z),V(.092f,1.707f,z),.038f,.033f,0x57636b,Metal,10);
            }

            for(int side=-1;side<=1;side+=2)
            {
                // Contre-porte, accoudoir et poignée de tirage.
                B(.56f,.457f,side*.721f,.996f,.09f,.205f,charcoal);
                B(.566f,.788f,side*.828f,1.013f,.683f,.084f,vinyl);
                B(1.35f,.976f,side*.828f,.61f,.405f,.084f,vinyl);
                B(1.348f,.766f,side*.717f,.604f,.028f,.206f,charcoal);
                B(1.351f,.619f,side*.623f,.604f,.283f,.026f,vinyl);
                B(.843f,1.151f,side*.841f,1.386f,.073f,.091f,charcoal);
                Oval(V(.724f,.966f,side*.783f),V(.325f,.051f,.072f),slate,Clay,16);
                B(.885f,1.079f,side*.783f,.187f,.068f,.025f,charcoal);
                B(.895f,1.081f,side*.765f,.111f,.021f,.018f,silver,Metal);
                // Le rembourrage supérieur rejoint les deux montants du toit.
                B(.464f,1.922f,side*.785f,.762f,.051f,.084f,vinyl);
                B(.168f,1.54f,side*.821f,.069f,.727f,.073f,charcoal);
                Tube(V(.203f,1.645f,side*.763f),V(.298f,.842f,side*.716f),
                    .018f,.018f,charcoal,Clay,8);
                B(.207f,1.639f,side*.776f,.081f,.079f,.072f,slate);
                B(.929f,1.917f,side*.364f,.214f,.048f,.569f,slate);
            }

            // Un siège conducteur indépendant et une banquette passager
            // commune. Le coussin et le dossier ont un profil arrondi continu.
            void Seat(float z,float width,bool driver)
            {
                float x=driver?.285f:.262f;
                B(.481f,.643f,z,.392f,.295f,2*width-.083f,charcoal);
                Oval(V(.528f,.799f,z),V(.287f,.094f,width),slate,Clay,20);
                Oval(V(.527f,.838f,z),V(.254f,.066f,width*.84f),cloth,Clay,16);
                // Deux bourrelets suivent la faible inclinaison du dossier.
                Oval(V(x+.034f,1.151f,z),V(.112f,.382f,width),vinyl,Clay,20);
                Oval(V(x+.094f,1.155f,z),V(.079f,.328f,width*.757f),cloth,Clay,20);
                for(int edge=-1;edge<=1;edge+=2)
                {
                    var p=V(x+.132f,.877f,z+edge*width*.712f);
                    var q=V(x+.034f,1.404f,z+edge*width*.609f);
                    Tube(p,q,.061f,.058f,slate,Clay,14);
                    Oval(q,V(.058f,.063f,.059f),slate,Clay,12);
                    Shaft(x,1.425f,z+edge*.068f,.176f,.01f,.01f,silver,Metal,8);
                }
                Oval(V(x,1.633f,z),V(.097f,.128f,width*.658f),vinyl,Clay,18);
                Oval(V(x+.039f,1.641f,z),V(.075f,.109f,width*.585f),cloth,Clay,16);
            }
            B(.478f,.718f,-.25f,.446f,.169f,.926f,vinyl);
            Seat(.491f,.243f,true);
            Seat(-.012f,.231f,false);
            Seat(-.485f,.231f,false);
            foreach(float z in new[]{-.249f,.223f})
            {
                B(.549f,.863f,z,.071f,.099f,.043f,charcoal);
                B(.556f,.916f,z,.05f,.015f,.033f,0x95463e);
            }

            // Planche haute, aérateurs, tablette et levier sur console.
            B(1.401f,.994f,0,.39f,.333f,1.586f,vinyl);
            Oval(V(1.443f,1.138f,0),V(.317f,.103f,.858f),charcoal,Clay,28);
            B(1.334f,1.137f,0,.262f,.111f,1.58f,charcoal);
            B(1.202f,1.079f,0,.021f,.019f,1.543f,silver,Metal);
            Oval(V(1.312f,1.202f,.487f),V(.165f,.092f,.225f),vinyl,Clay,20);
            B(1.253f,1.253f,0,.054f,.176f,.337f,charcoal);
            B(1.222f,1.266f,0,.01f,.126f,.282f,0x142933,Gloss);
            B(1.197f,.997f,.018f,.083f,.172f,.307f,slate);
            for(int j=-1;j<=1;j++)
                Tube(V(1.161f,1.013f,.018f+j*.095f),V(1.134f,1.013f,.018f+j*.095f),
                    .03f,.026f,charcoal,Clay,12);
            foreach(float z in new[]{-.686f,-.218f,.222f,.689f})
            {
                B(1.192f,1.139f,z,.043f,.084f,.111f,slate);
                for(int j=-1;j<=1;j++)
                    B(1.167f,1.139f+j*.02f,z,.014f,.011f,.101f,charcoal);
            }
            Oval(V(1.142f,.864f,.122f),V(.131f,.078f,.105f),charcoal);
            Tube(V(1.125f,.868f,.128f),V(1.004f,.977f,.128f),.042f,.014f,slate);
            Oval(V(1.001f,.979f,.129f),V(.038f,.049f,.038f),charcoal,Clay,14);

            var wheel=V(.963f,1.204f,.487f);
            Tube(wheel,V(1.238f,1.056f,.487f),.055f,.069f,charcoal);
            Vector3 Rim(int i)
            {
                float angle=i*2*PI/32;
                return wheel+V(.083f*Sin(angle),.165f*Sin(angle),.185f*Cos(angle));
            }
            for(int i=0;i<32;i++)
            {
                Tube(Rim(i),Rim(i+1),.016f,.016f,charcoal,Clay,9,false);
                if(i==0||i==16||i==24)
                    Tube(wheel,Rim(i),.031f,.016f,slate,Clay,9);
            }
            Oval(wheel,V(.043f,.067f,.081f),charcoal,Clay,16);
            Oval(wheel-Vector3.right*.041f,V(.007f,.018f,.018f),silver,Metal);
        }
    }
}
