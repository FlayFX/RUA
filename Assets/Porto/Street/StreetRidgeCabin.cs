using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Verrière du grand tout-terrain. Le contour est continu entre la baie,
        // les montants et le pavillon. Les vitrages ne recouvrent aucune tôle.
        void RidgeCabin(int paint)
        {
            const int seal=0x191d21, alloy=0x909ba1, smoked=0x192c36;
            const int pane=0, post=1, frame=2;
            const float low=1.195f, high=1.85f;
            var ring=new List<(Vector3 foot,Vector3 head,Vector3 n,int next)>(46);
            // Demi-contour, du milieu du pare-brise au milieu du hayon.
            void End(int end,int i,int kind)
            {
                float a=Max(0,i-8)*PI/12;
                float u=Min(1,i/8f);
                float curve=.123f*(Cos(a)-1)-.032f*u*u;
                float z=.119f*Sin(a);
                var normal=V(end*Cos(a),0,Sin(a)+.086f*u*Cos(a)).normalized;
                ring.Add((V((end>0?1.11f:-2.31f)+end*curve,low,.8f*u+z),
                          V((end>0?.574f:-2.14f)+end*curve,high,.675f*u+z),normal,kind));
            }
            void Side(float x,float upper,int kind)
                =>ring.Add((V(x,low,.919f),V(upper,high,.794f),Vector3.forward,kind));
            for(int i=0;i<=14;i++) End(1,i,i<8?pane:frame);
            Side(.927f,.399f,post);
            Side(.898f,.374f,pane);
            Side(-.101f,-.153f,post);
            Side(-.246f,-.278f,pane);
            Side(-1.151f,-1.199f,post);
            Side(-1.294f,-1.329f,pane);
            Side(-1.984f,-1.751f,post);
            Side(-2.019f,-1.789f,frame);
            for(int i=14;i>=0;i--) End(-1,i,i<=8?pane:frame);

            // Les trois derniers anneaux rabattent le bord du toit vers le ciel.
            (float y,float inset,float lift)[] sections={
                (low,0,0),(1.217f,0,0),(1.238f,0,0),
                (1.245f,0,0),(1.261f,0,0),(1.287f,0,0),
                (1.746f,0,0),(1.772f,0,0),(1.788f,0,0),(1.795f,0,0),
                (1.824f,0,0),(high,0,.23f),(1.879f,.011f,.54f),
                (1.907f,.035f,.81f),(1.924f,.068f,.97f),(1.933f,.109f,1)
            };
            for(int side=-1;side<=1;side+=2)
            {
                Vector3 Mirror(Vector3 v)=>V(v.x,v.y,v.z*side);
                Vector3 Point(int i,int j,out Vector3 normal)
                {
                    var p=ring[i];
                    var r=sections[j];
                    var direction=(p.head-p.foot)/(high-low);
                    var point=p.foot+direction*Min(r.y-low,high-low)-r.inset*p.n;
                    point.y=r.y;
                    // Les coins des baies arrondis se raccordent au joint noir.
                    if(i>0&&i<ring.Count-1&&r.y>=1.238f&&r.y<=1.795f)
                    {
                        bool before=ring[i-1].next==pane,after=p.next==pane;
                        if(before!=after)
                        {
                            float dy=Max(0,.049f-Min(r.y-1.238f,1.795f-r.y));
                            float shift=.049f-Sqrt(Max(0,.049f*.049f-dy*dy));
                            if(Abs(p.n.x)>.5f) point.z-=shift;
                            else point.x+=after?-shift:shift;
                        }
                    }
                    var up=p.n-Vector3.up*Vector3.Dot(direction,p.n);
                    normal=Mirror(Vector3.Lerp(up,Vector3.up,r.lift).normalized);
                    return Mirror(point);
                }
                for(int i=0;i<ring.Count-1;i++)
                {
                    int l=side>0?i:i+1,r=l+side;
                    var a=Point(l,0,out var na);
                    var d=Point(r,0,out var nd);
                    int part=ring[i].next;
                    // Fin de la doublure sur l’appui noir de la portière.
                    Vector3 Edge(Vector3 p)=>V(Clamp(p.x,-2.124f,.88f),1.205f,Clamp(p.z,-.804f,.804f));
                    var al=Edge(a);var dl=Edge(d);
                    if(al==dl)Tri(a,al,d,seal);else Quad(a,al,dl,d,seal);
                    for(int j=1;j<sections.Length;j++)
                    {
                        var b=Point(l,j,out var nb);
                        var c=Point(r,j,out var nc);
                        bool window=part==pane&&a.y>=1.238f&&b.y<=1.795f;
                        bool rubber=a.y>=1.217f&&b.y<=1.824f&&part!=frame;
                        int color=window?smoked:rubber?seal:j==1?Tone(paint,.74f):paint;
                        var finish=window&&shopGlass?FinishType.RidgeGlass:Gloss;
                        Smooth(a,b,c,d,na,nb,nc,nd,color,finish);
                        // Doublure intérieure des montants et du ciel de toit.
                        if(!window) Quad(d,c,b,a,seal);
                        a=b;d=c;na=nb;nd=nc;
                    }
                    var crown=V(-.81f,1.949f,0);
                    Tri(a,crown,d,paint,Gloss);
                    Tri(d,crown,a,seal);
                }

                // Baguette de ceinture, patins et longerons de galerie.
                Tube(V(-2.094f,1.211f,side*.919f),V(.936f,1.211f,side*.919f),
                     .009f,.009f,alloy,Metal,8);
                float rail=side*.611f;
                Tube(V(-1.915f,1.987f,rail),V(.274f,1.987f,rail),.026f,.026f,0x555d60,Metal,12);
                for(int end=-1;end<=1;end+=2)
                {
                    float tip=end<0?-1.915f:.274f;
                    Tube(V(tip,1.987f,rail),V(tip+end*.127f,1.921f,rail),.027f,.049f,seal,Clay,10);
                    Oval(V(tip+end*.085f,1.934f,rail),V(.121f,.037f,.059f),seal);
                }

                // Rétroviseur sur une embase, miroir encastré et rappel latéral.
                Tube(V(.824f,1.227f,.886f*side),V(.742f,1.296f,.999f*side),.047f,.03f,seal);
                Oval(V(.735f,1.322f,side*.997f),V(.085f,.086f,.118f),seal,Clay,16);
                Oval(V(.759f,1.339f,side*.997f),V(.081f,.074f,.117f),paint,Gloss,18);
                Oval(V(.678f,1.326f,side*.999f),V(.034f,.065f,.093f),0x93aab4,Gloss,16);
                Oval(V(.796f,1.32f,side*1.065f),V(.031f,.008f,.048f),0xe4d29a,Gloss,10);
            }

            // Essuie-glaces posés sur la courbure du pare-brise.
            Vector3 Blade(float y,float z)=>V(1.119f-.536f*(y-low)/(high-low)-.05f*z*z,y,z);
            for(int s=-1;s<=1;s+=2)
            {
                float at=s*.352f;
                Tube(Blade(1.221f,at+.24f),Blade(1.282f,at),.011f,.008f,seal,Clay,7);
                Tube(Blade(1.295f,at-.303f),Blade(1.282f,at),.008f,.009f,seal,Clay,7);
                Tube(Blade(1.282f,at),Blade(1.269f,at+.303f),.009f,.008f,seal,Clay,7);
            }
            // Une casquette abrite le feu haut au-dessus de la lunette.
            Oval(V(-2.119f,1.867f,0),V(.145f,.045f,.751f),paint,Gloss,24);
            B(-2.258f,1.854f,0,.016f,.024f,.415f,0x8c2823,Gloss);
            if(shopGlass) RidgeInterior();
        }

        void RidgeInterior()
        {
            const int trim=0x25262a, leather=0x955937, piping=0x5b3828;
            // Moquette, coffre derrière la banquette et passages de roues
            // garnis. Les deux rangées se prolongent sous les vitres.
            B(-.619f,.527f,0,3.079f,.078f,1.654f,0x242126);
            B(-1.617f,.702f,0,1.055f,.286f,1.62f,trim);
            B(-1.71f,.848f,0,.873f,.024f,1.555f,0x363134);
            for(int side=-1;side<=1;side+=2)
            {
                B(-1.592f,.779f,side*.724f,1.094f,.316f,.182f,trim);
                B(-1.594f,.945f,side*.72f,1.09f,.018f,.184f,0x373639);
                // Poignées, accoudoirs et garniture de porte.
                for(int i=0;i<2;i++)
                {
                    float x=i==0?.368f:-.664f;
                    Oval(V(x,1.041f,side*.804f),V(.45f,.114f,.032f),piping,Clay,18);
                    Oval(V(x-.07f,.993f,side*.775f),V(.338f,.054f,.083f),trim,Clay,16);
                    Tube(V(x+.121f,1.115f,side*.77f),V(x+.26f,1.119f,side*.77f),.018f,.011f,Chrome,Metal);
                }
            }
            // Pont central, sélecteur et accoudoir en cuir.
            B(.223f,.74f,0,.996f,.354f,.291f,trim);
            B(.343f,.921f,0,.453f,.016f,.25f,0x615852,Metal);
            Shaft(.342f,.925f,0,.121f,.022f,.03f,Chrome,Metal,12);
            Oval(V(.342f,1.041f,0),V(.051f,.035f,.044f),trim,Clay,16);
            Oval(V(-.045f,.927f,0),V(.229f,.067f,.15f),piping,Clay,20);
            B(.72f,1.034f,0,.306f,.276f,1.572f,trim);
            B(.557f,1.07f,0,.105f,.288f,.293f,0x191a1d);
            for(int dial=-1;dial<=1;dial+=2)
                Tube(V(.515f,1.106f,dial*.082f),V(.474f,1.106f,dial*.082f),.032f,.03f,0x8e9194,Metal,16);
            const int DashInset=0x1c2426;
            B(.535f,1.175f,0,.091f,.029f,.26f,DashInset);
            Oval(V(.731f,1.22f,0),V(.318f,.103f,.87f),trim,Clay,24);
            B(.655f,1.244f,0,.316f,.09f,1.536f,0x303238);
            B(.488f,1.264f,0,.028f,.016f,1.458f,0x787674,Metal);
            B(.601f,1.367f,0,.052f,.173f,.341f,trim);
            B(.57f,1.369f,0,.011f,.139f,.302f,0x15252d,Gloss);
            Tube(V(.552f,1.866f,0),V(.43f,1.753f,0),.016f,.014f,trim);
            Oval(V(.412f,1.735f,0),V(.037f,.046f,.126f),trim);

            void Seat(float x,float z,float h)
            {
                B(x+.23f,.675f,z,.458f,.221f,.449f,trim);
                Oval(V(x+.237f,.801f,z),V(.311f,.104f,.253f),leather,Clay,20);
                // Dossier incliné. Des sections cousues épousent les bourrelets.
                var lean=V(-.132f,.66f,0);
                var start=V(x+.092f,.786f,z);
                var forward=V(lean.y,-lean.x,0).normalized;
                Vector3 Pad(float t,float a)
                {
                    float w=.227f-.045f*t*t;
                    float depth=.097f-.026f*t;
                    return start+t*lean+forward*(depth*Cos(a))+Vector3.forward*(w*Sin(a));
                }
                Vector3 Face(float a)=>(forward*Cos(a)+Vector3.forward*(.4f*Sin(a))).normalized;
                for(int i=0;i<20;i++)
                {
                    float l=i*PI/10,r=(i+1)*PI/10;
                    for(int k=0;k<3;k++)
                    {
                        float b=k/3f,t=(k+1)/3f;
                        Smooth(Pad(b,l),Pad(t,l),Pad(t,r),Pad(b,r),Face(l),Face(l),Face(r),Face(r),
                            Cos(l)>.1f?leather:piping,Clay);
                    }
                    Tri(Pad(1,r),Pad(1,l),start+lean,piping);
                    Tri(Pad(0,l),Pad(0,r),start,piping);
                }
                for(int row=1;row<=3;row++)
                {
                    float t=.17f+row*.174f;
                    for(int j=-2;j<2;j++)
                        Tube(Pad(t,.378f*j),Pad(t,.378f*(j+1)),.004f,.004f,piping,Clay,6,false);
                }
                for(int edge=-1;edge<=1;edge+=2)
                {
                    var rail=start+V(.029f,.069f,.2f*edge);
                    Tube(rail,V(x-.014f,1.399f,z+.153f*edge),.066f,.043f,leather,Clay,12);
                    Oval(rail,V(.084f,.094f,.065f),leather);
                    Oval(V(x-.014f,1.399f,z+.153f*edge),V(.047f,.046f,.041f),leather);
                    Shaft(x-.028f,1.409f,z+edge*.071f,h-1.409f,.011f,.011f,Chrome,Metal,8);
                }
                Oval(V(x-.032f,h,z),V(.087f,.119f,.153f),piping,Clay,16);
                Oval(V(x-.009f,h,z),V(.076f,.111f,.141f),leather,Clay,16);
            }
            for(int side=-1;side<=1;side+=2)
            {
                Seat(-.154f,.422f*side,1.585f);
                Seat(-1.192f,.483f*side,1.538f);
            }
            B(-1.168f,1.093f,0,.159f,.548f,.6f,piping);
            Oval(V(-.958f,.804f,0),V(.295f,.098f,.343f),leather,Clay,18);
            Oval(V(-1.054f,1.097f,0),V(.078f,.258f,.231f),leather,Clay,16);
            Oval(V(-1.214f,1.455f,0),V(.073f,.105f,.132f),leather);

            // Volant à gauche dans le sens de marche (+X).
            var hub=V(.376f,1.292f,.419f);
            Tube(hub,V(.572f,1.198f,.419f),.046f,.056f,trim);
            Vector3 Rim(int k)
            {
                float t=k*2*PI/24;
                return hub+V(.061f*Sin(t),.159f*Sin(t),.17f*Cos(t));
            }
            for(int k=0;k<24;k++)
            {
                Tube(Rim(k),Rim(k+1),.017f,.017f,trim,Clay,8,false);
                if(k==0||k==12||k==18) Tube(hub,Rim(k),.029f,.017f,0x535355,Metal,8);
            }
            Oval(hub,V(.043f,.066f,.081f),trim);
        }
    }
}
