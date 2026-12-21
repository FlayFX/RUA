using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        void CanalBarge(float x,float z,float yaw,int seed)
        {
            Group("Canal · péniche habitée",x,z,yaw);
            group.localPosition+=Vector3.down*.78f;
            int hull=(seed&3) switch {0=>0x305e60,1=>0x633c36,2=>0x304d65,_=>0x3b5049};
            int trim=(seed&1)==0?0x884b31:0x5b3f30;
            BargeHull(hull);
            Cabin(-2.96f,-.95f,2.99f,1,true);
            Cabin(-.95f,2.8f,2.13f,1.04f,false);

            void Cabin(float back,float front,float top,float beam,bool pilot)
            {
                float cx=(back+front)/2,length=front-back;
                B(cx,(top+.86f)/2,0,length,top-.86f,2*beam,0xdecfae);
                B(cx,1.04f,0,length+.028f,.14f,2*beam+.047f,hull,Metal);
                B(cx,top-.04f,0,length+.06f,.085f,2*beam+.075f,trim);
                // Toiture cintrée débordant sur les coursives.
                B(cx,top+.045f,0,length+.24f,.105f,2*beam+.24f,Iron,Metal);
                Vector3 Roof(float u,float end)=>V(cx+end*(length/2+.12f),top+.095f+.14f*(1-u*u),u*(beam+.12f));
                for(int i=-6;i<6;i++)
                {
                    float a=i/6f,b=(i+1)/6f;
                    var na=V(0,1,.24f*a).normalized;var nb=V(0,1,.24f*b).normalized;
                    Smooth(Roof(a,-1),Roof(b,-1),Roof(b,1),Roof(a,1),na,nb,nb,na,0xb6b5a4,Metal);
                    Tri(V(front+.12f,top+.095f,0),Roof(a,1),Roof(b,1),Iron,Metal);
                    Tri(V(back-.12f,top+.095f,0),Roof(b,-1),Roof(a,-1),Iron,Metal);
                }
                for(int s=-1;s<=1;s+=2)
                {
                    int n=pilot?2:3;
                    float y=top-(pilot?.49f:.46f),h=pilot?.765f:.6f;
                    for(int j=0;j<n;j++)
                    {
                        float u=back+length*(j+.5f)/n,w=length/n-.18f;
                        bool lit=!pilot&&j==((seed&3)%3);
                        B(u,y,beam*s,w,h,.08f,trim);
                        Vector3 Pane(float p,float q)=>V(u+s*p*(w/2-.064f),y+q*(h/2-.062f),s*(beam+.044f));
                        Quad(Pane(1,-1),Pane(1,1),Pane(-1,1),Pane(-1,-1),
                            lit?0x965632:0x183341,lit?Apartment:Metal,lit?0xffcc85:0x698493);
                        B(u,y+.076f,s*(beam+.053f),w,.031f,.023f,trim);
                    }
                    if(pilot)
                    {
                        B(-1.452f,1.576f,s*1.003f,.82f,1.27f,.05f,trim);
                        B(-1.452f,1.546f,s*1.032f,.695f,1.112f,.027f,0x96623d);
                        B(-1.711f,1.878f,s*1.073f,.119f,.032f,.064f,Brass,Metal);
                        B(-2.46f,1.669f,s*1.028f,.11f,.635f,.064f,trim);
                        BargeBuoy(V(-2.46f,1.669f,s*1.105f));
                        B(front,2.61f,s*.457f,.067f,.602f,.861f,trim);
                        B(front+.04f,2.61f,s*.457f,.024f,.505f,.765f,0x405966,Metal);
                        B(back,2.51f,s*.457f,.069f,.802f,.829f,trim);
                        B(back-.04f,2.51f,s*.457f,.022f,.693f,.729f,Glass,Metal);
                    }
                    else
                    {
                        var p=V(front,1.63f,s*.495f);
                        Tube(p,p+Vector3.right*.071f,.231f,.226f,Brass,Metal,20);
                        Tube(p+Vector3.right*.071f,p+Vector3.right*.082f,.178f,.178f,Glass,Metal,20);
                    }
                }
            }

            // Coffre de poupe, capot avant, bittes d'amarrage et cheminée à chapeau.
            B(-3.823f,1.155f,0,.79f,.463f,1.63f,hull,Metal);
            B(-3.823f,1.399f,0,.848f,.071f,1.714f,trim);
            B(3.487f,1.04f,0,.97f,.267f,.984f,Iron,Metal);
            B(3.487f,1.196f,0,1.01f,.072f,1.054f,Cream);
            for(int s=-1;s<=1;s+=2)
            {
                Shaft(3.81f,.963f,s*.754f,.228f,.077f,.065f,Iron,Metal,8);
                B(3.81f,1.204f,s*.754f,.26f,.064f,.123f,Iron,Metal);
            }
            // Les deux bateaux du bord ont le quai à bâbord (+Z local).
            // Le cordage et ses attaches partagent le repère de la coque.
            float bank=Abs(z)-CityPlan.Z;
            if(bank<6)
            {
                Shaft(-3.236f,.899f,1.156f,.287f,.076f,.065f,Iron,Metal,16);
                B(-3.236f,1.194f,1.156f,.263f,.055f,.12f,Ink,Metal);
                Mooring(V(-3.236f,1.132f,1.156f),-6.84f,bank);
                Mooring(V(3.81f,1.14f,.754f),6.36f,bank);
            }
            float pipe=seed%2==0?1.874f:.182f;
            Shaft(pipe,2.27f,.42f,.19f,.185f,.114f,Ink,Metal);
            Shaft(pipe,2.41f,.42f,.572f,.092f,.092f,Iron,Metal);
            Shaft(pipe,2.974f,.42f,.074f,.167f,.064f,Ink,Metal);
            Tube(V(-1.589f,3.195f,0),V(-1.863f,4.57f,0),.045f,.023f,trim,Metal);
            B(-1.742f,3.955f,0,.068f,.088f,1.088f,Iron,Metal);
            for(int s=-1;s<=1;s+=2)
                Shaft(-1.742f,3.994f,s*.474f,.118f,.059f,.059f,s>0?0xb44333:0x558965,Apartment,8);
            Shaft(-1.863f,4.545f,0,.136f,.051f,.051f,Chalk,Apartment,8);
        }

        void Mooring(Vector3 cleat,float x,float bank)
        {
            // Couronnement du quai à 38,75 cm au-dessus de la promenade.
            // Le repère de chaque péniche est à 78 cm sous cette dernière.
            const float foot=.78f+.3875f,r=.021f;
            const int hemp=0xb59562,tar=0x253034;
            float z=bank-.57f;
            B(x,foot+.019f,z,.458f,.041f,.408f,tar,Metal);
            Shaft(x,foot+.039f,z,.062f,.181f,.111f,Iron,Metal,24);
            Shaft(x,foot+.094f,z,.184f,.111f,.107f,tar,Metal,24);
            Shaft(x,foot+.275f,z,.062f,.107f,.181f,Iron,Metal,24);
            Shaft(x,foot+.336f,z,.052f,.181f,.184f,tar,Metal,24);
            Shaft(x,foot+.387f,z,.023f,.184f,.158f,0x526065,Metal,24);
            for(int a=-1;a<=1;a+=2)
            for(int b=-1;b<=1;b+=2)
                Shaft(x+a*.181f,foot+.037f,z+b*.157f,.026f,.022f,.022f,0x85725a,Metal,6);

            // Deux tours décalés en hauteur. L'amarre quitte chaque fût
            // tangentiellement avant de fléchir légèrement au-dessus de l'eau.
            var bollard=V(x,foot+.217f,z);
            var radial=Vector3.Cross(bollard-cleat,Vector3.up).normalized*Sign(x);
            float start=Atan2(radial.z,radial.x);
            Vector3 Wrap(Vector3 center,float radius,float turn)
            {
                const int steps=36;
                Vector3 Ring(int j)=>center+radius*Radial(start+turn*j*PI/9)+Vector3.down*(.047f*j/18);
                var a=Ring(0);
                for(int j=1;j<=steps;j++)
                {
                    var b=Ring(j);
                    var overrun=(b-a).normalized*.004f;
                    Tube(a-overrun,b+overrun,r,r,hemp,Clay,8,j==steps);
                    a=b;
                }
                return Ring(0);
            }
            var p=Wrap(cleat,.088f,Sign(x));
            var q=Wrap(bollard,.129f,-Sign(x));
            Vector3 Span(float t)=>Vector3.Lerp(p,q,t)-Vector3.up*(.456f*t*(1-t));
            for(int i=0;i<16;i++)
            {
                var a=Span(i/16f);var b=Span((i+1)/16f);
                // Manchon au passage du plat-bord.
                if(i==1||i==2)Tube(a,b,.026f,.026f,0x765438,Clay,10);
                else Tube(a,b,r,r,hemp,Clay,10,false);
            }
        }

        void BargeHull(int paint)
        {
            // Étrave effilée, arrière plein et pont relevé aux deux extrémités.
            Vector3 Deck(float t)
            {
                float c=Cos(t),u=c*c,k=u*u*u;
                float beam=1.45f*Sin(t)*Sqrt(1+u+u*u+(c<0?k*(1+u+u*u):0));
                return V(4.81f*c,.91f+(c<0?.15f:.29f)*k,beam*(c<0?1:1-.2f*k));
            }
            var bands=new (float h,float scale,int color)[] {
                (-.43f,.92f,0x643629),(.078f,.961f,Cream),(.117f,.965f,paint),
                (.638f,.997f,Brass),(.681f,.998f,paint),(.765f,1,Ink),
                (.792f,1.01f,Ink),(.879f,1.01f,0xab8058),(.91f,1,0)
            };
            Vector3 At(Vector3 edge,int j)
            {
                var layer=bands[j];
                return V(edge.x*layer.scale,layer.h+Clamp01(layer.h/.91f)*(edge.y-.91f),edge.z*layer.scale);
            }
            Vector3 RailAt(Vector3 p,float h)=>V(p.x*.949f,p.y+h,p.z*.949f);
            const float step=PI/28;
            for(int i=0;i<56;i++)
            {
                var a=Deck(i*step);var b=Deck((i+1)*step);
                var ta=b-Deck((i-1)*step);var tb=Deck((i+2)*step)-a;
                for(int j=0;j<bands.Length-1;j++)
                {
                    var p=At(a,j);var q=At(a,j+1);var r=At(b,j+1);var s=At(b,j);
                    var na=Vector3.Cross(q-p,ta).normalized;
                    var nb=Vector3.Cross(r-s,tb).normalized;
                    Smooth(p,q,r,s,na,na,nb,nb,bands[j].color,Metal);
                }
                if(i<28)
                {
                    var p=V(a.x,a.y,-a.z);var q=V(b.x,b.y,-b.z);
                    int wood=i%3==0?0x926849:0x9d7452;
                    if(i==0)Tri(a,q,b,wood);
                    else if(i==27)Tri(a,p,b,wood);
                    else Quad(a,p,q,b,wood);
                }
                if(i%2==0)Tube(RailAt(a,-.1f),RailAt(a,.686f),.024f,.021f,Iron,Metal,7,false);
                // Ouverture dans le garde-corps au droit de chaque porte.
                if(i==16||i==17||i==38||i==39)continue;
                Tube(RailAt(a,.326f),RailAt(b,.326f),.012f,.012f,Iron,Metal,4,false);
                Tube(RailAt(a,.686f),RailAt(b,.686f),.031f,.031f,0x986540,Metal,7,false);
            }
            for(int s=-1;s<=1;s+=2)
            foreach(int i in new[]{6,12,20})
            {
                var p=Deck(i*s*step);
                var f=p+V(0,-.454f,.161f*s);
                Tube(RailAt(p,.326f),f+Vector3.up*.297f,.012f,.012f,Soil,Clay,5,false);
                Oval(f,V(.136f,.342f,.136f),i==12?Cream:Iron,Clay,10);
                Tube(f+Vector3.up*.237f,f+Vector3.up*.33f,.106f,.056f,Ink,Metal,8,false);
            }
        }

        void BargeBuoy(Vector3 center,int detail=1)
        {
            Vector3 Ray(float t)=>V(Cos(t),Sin(t),0);
            Vector3 N(float t,float u)=>Ray(t)*Cos(u)+Vector3.forward*Sin(u);
            Vector3 P(float t,float u)=>center+Ray(t)*.255f+N(t,u)*.064f;
            float dt=PI/(12*detail),du=PI/(3*detail);
            for(int i=0;i<24*detail;i++)
            for(int j=0;j<6*detail;j++)
            {
                float a=i*dt,b=(i+1)*dt,u=j*du,v=(j+1)*du;
                Smooth(P(a,u),P(b,u),P(b,v),P(a,v),N(a,u),N(b,u),N(b,v),N(a,v),i/detail%6<2?Chalk:0xde5934,Clay);
            }
        }
    }
}
