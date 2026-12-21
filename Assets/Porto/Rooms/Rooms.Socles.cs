using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // Origine au centre de la face inférieure. Le repère établi par Shape.At
        // est conservé pour composer librement support, pot et plante.
        static float DrawPot(Shape s,int id) => id switch
        {
            0=>Pottery.Silex(s), 1=>Pottery.Foundry(s), 2=>Pottery.Slate(s),
            3=>Pottery.Eclipse(s), 4=>Pottery.CanvasBag(s),
            _=>throw new System.ArgumentOutOfRangeException(nameof(id))
        };

        static float DrawStand(Shape s,int id) => id switch
        {
            0=>Pottery.Pallet(s), 1=>Pottery.Trolley(s), 2=>Pottery.Hairpin(s),
            3=>Pottery.Spool(s), 4=>Pottery.Hourglass(s), 5=>Pottery.Crank(s),
            6=>Pottery.Wire(s), 7=>Pottery.Trestle(s), 8=>Pottery.Arcade(s),
            9=>Pottery.Drum(s), _=>throw new System.ArgumentOutOfRangeException(nameof(id))
        };

        static class Pottery
        {
            const int Basalt=Rock|0x292B2D, Graphite=Limewash|0x363739, Felt=Canvas|0x28292C,
                Burnt=Grain|0x413734, Soil=Rock|0x372A20;
            const float Tau=2*PI;
            static Vector3 Rad(float a)=>V(Sin(a),0,Cos(a));
            static Vector3 At(float a,float radius,float h)=>Rad(a)*radius+Vector3.up*h;

            // Profil en coupe, du bas vers la lèvre puis vers la paroi intérieure.
            // Un pli court change la normale sans former une arête facettée.
            static void Turn(Shape s,int color,int n,params (float radius,float y)[] profile)
            {
                Vector3 Pos(int i,float a)=>At(a,profile[i].radius,profile[i].y);
                Vector3 Normal(int i,float a)
                {
                    int last=profile.Length-1;
                    var p=Pos(i,a);
                    var v=(p-Pos(Max(0,i-1),a)).normalized+(Pos(Min(last,i+1),a)-p).normalized;
                    return Vector3.Cross(Rad(a+PI/2),v).normalized;
                }
                for(int i=1;i<profile.Length;i++)
                for(int j=0;j<n;j++)
                {
                    float a=Tau*j/n,b=Tau*(j+1)/n;
                    s.SmoothPanel(color,Pos(i-1,a),Pos(i-1,b),Pos(i,b),Pos(i,a),
                        Normal(i-1,a),Normal(i-1,b),Normal(i,b),Normal(i,a));
                }
            }

            static void Ring(Shape s,int tint,float r,float y,float thickness)
            {
                float k=.7071f*thickness;
                Turn(s,tint,72,(r-k,y-k),(r,y-thickness),(r+k,y-k),(r+thickness,y),
                    (r+k,y+k),(r,y+thickness),(r-k,y+k),(r-thickness,y),(r-k,y-k));
            }

            // Rayures effilées qui suivent la paroi cylindrique.
            static void Scars(Shape s,int color,float r,float y,int count,float seed=1)
            {
                for(int i=0;i<count;i++)
                {
                    float a=i*2.39996f+seed, span=.022f+.144f*Abs(Sin(8*a)), h=y+.002f*Cos(17*a);
                    var p=At(a,r+.0004f,h);
                    for(int j=1;j<=3;j++)
                    {
                        var q=At(a+j*span/3,r+.0004f,h+j*.00042f*Sin(12*a));
                        s.Rod(color,p,q,j==1?.00027f:.00083f,j==3?.00011f:.00083f,5);
                        p=q;
                    }
                }
            }

            static float Earth(Shape s,float h,float r,bool square=false)
            {
                if(square)s.Box(Soil,0,h-.012f,0,2*r,.024f,2*r,.004f);
                else s.Disc(Soil,0,h-.01f,0,r,.02f,sides:72);
                var random=new System.Random(217);
                float Noise()=>(float)random.NextDouble();
                for(int i=0;i<90;i++)
                {
                    float x=Noise()*2-1,z=Noise()*2-1;
                    if(!square && x*x+z*z>1)continue;
                    float k=.0023f+.0052f*Noise();
                    s.Oval(i%13==0?Flint:i%5==0?Undercoat:Burnt,x*(r-.013f),h-.0004f,z*(r-.013f),
                        1.5f*k,.59f*k,k,yaw:180*Noise(),steps:8);
                }
                return h;
            }

            internal static float Silex(Shape s)
            {
                s.Disc(Basalt,0,.012f,0,.151f,.024f,.158f,80);
                // Quarante cannelures continues dans le grès.
                Vector3 Wall(float a,bool upper)
                    => At(a,(upper?.203f:.155f)+.005f*Cos(a*40),upper?.297f:.016f);
                Vector3 N(float a,bool upper)
                    => Vector3.Cross(Wall(a+.001f,upper)-Wall(a-.001f,upper),Wall(a,true)-Wall(a,false)).normalized;
                for(int j=0;j<320;j++)
                {
                    float a=j*Tau/320,b=(j+1)*Tau/320;
                    s.SmoothPanel(Basalt,Wall(a,false),Wall(b,false),Wall(b,true),Wall(a,true),
                        N(a,false),N(b,false),N(b,true),N(a,true));
                }
                Turn(s,Graphite,96,(.145f,.014f),(.161f,.014f),(.162f,.016f),(.162f,.023f),(.151f,.024f));
                Turn(s,IronCast,96,(.193f,.291f),(.207f,.291f),(.211f,.294f),(.211f,.322f),
                    (.208f,.327f),(.193f,.327f),(.19f,.324f),(.188f,.283f));
                Ring(s,Soot,.209f,.298f,.003f);
                Scars(s,Shale,.211f,.32f,7);
                return Earth(s,.302f,.193f);
            }

            internal static float Foundry(Shape s)
            {
                s.Disc(Steel,0,.008f,0,.164f,.016f,sides:80);
                Turn(s,Steel,80,(.157f,.01f),(.201f,.29f),(.201f,.294f),(.195f,.294f),(.19f,.258f));
                Ring(s,Zinc,.162f,.012f,.005f);
                Ring(s,IronCast,.169f,.072f,.004f);
                Ring(s,IronCast,.171f,.084f,.004f);
                Ring(s,Zinc,.191f,.219f,.005f);
                Ring(s,Tin,.199f,.292f,.0055f);
                Scars(s,WornSteel,.2045f,.292f,13);
                Scars(s,Rust,.167f,.012f,17,5);
                Scars(s,Tin,.196f,.219f,11);
                for(int k=-1;k<=1;k+=2)
                {
                    s.Box(Zinc,.195f*k,.248f,0,.009f,.055f,.095f,.004f,roll:9*k);
                    for(int side=-1;side<=1;side+=2)
                    {
                        s.Rod(Tin,V(.191f*k,.244f,.032f*side),V(.205f*k,.244f,.032f*side),.006f);
                        s.Rod(IronCast,V(.198f*k,.264f,.032f*side),V(.232f*k,.307f,.032f*side),.005f);
                    }
                    s.Rod(Tin,V(.232f*k,.307f,-.037f),V(.232f*k,.307f,.037f),.005f);
                    s.Rod(Burnt,V(.232f*k,.307f,-.027f),V(.232f*k,.307f,.027f),.009f);
                }
                // Recouvrement vertical et rivets rabattus sur la tôle.
                for(int i=0;i<8;i++)
                {
                    float y=.036f+i*.032f,r=.157f+(y-.01f)*.044f/.28f;
                    s.Rod(i%3==0?Rust:Tin,At(3.76f,r-.002f,y),At(3.76f,r+.002f,y),.0039f,sides:10);
                }
                s.Rod(Zinc,At(3.8f,.157f,.011f),At(3.8f,.201f,.29f),.0017f);
                return Earth(s,.272f,.193f);
            }

            // Coins de rayon constant et pans plats. Les côtés conservent chacun
            // la texture complète du béton au lieu de l’étirer sur les coins.
            static void SquareBand(Shape s,int tint,float lo,float y0,float hi,float y1,float c)
            {
                for(int j=0;j<4;j++)
                {
                    var rot=R(0,j*90,0);
                    Vector3 Edge(float r,float h,float side)=>rot*V((r-c)*side,h,r);
                    s.Panel(tint,Edge(lo,y0,-1),Edge(lo,y0,1),Edge(hi,y1,1),Edge(hi,y1,-1));
                    Vector3 P(float a,float r,float h)=>rot*(V(r-c,h,r-c)+Rad(a)*c);
                    Vector3 N(float a)=>Vector3.Cross(rot*Rad(a+PI/2),P(a,hi,y1)-P(a,lo,y0)).normalized;
                    for(int k=0;k<8;k++)
                    {
                        float a=PI*k/16,b=PI*(k+1)/16;
                        s.SmoothPanel(tint,P(a,lo,y0),P(b,lo,y0),P(b,hi,y1),P(a,hi,y1),N(a),N(b),N(b),N(a));
                    }
                }
            }

            internal static float Slate(Shape s)
            {
                s.Box(Basalt,0,.012f,0,.281f,.024f,.281f,.009f);
                SquareBand(s,IronCast,.13f,.015f,.146f,.021f,.012f);
                SquareBand(s,IronCast,.146f,.021f,.191f,.433f,.012f);
                SquareBand(s,Shale,.191f,.433f,.187f,.439f,.012f);
                SquareBand(s,IronCast,.187f,.439f,.168f,.439f,.012f);
                SquareBand(s,Mortar,.168f,.439f,.166f,.403f,.012f);
                Vector3 Front(float x,float y)=>V(x,y,-.1464f-.045f*(y-.021f)/.412f);
                var p=Front(.094f,.433f);
                for(int i=1;i<=14;i++)
                {
                    var q=Front(.094f-.006f*i+.006f*Sin(i*2.2f),.433f-i*.012f);
                    s.Rod(Soot,p,q,.0016f-.000085f*i,.0014f-.000085f*i,6);
                    if(i==5||i==8)
                        s.Rod(Basalt,q,Front(q.x+.022f,q.y-.037f),.0011f,.0002f,5);
                    p=q;
                }
                for(int i=0;i<5;i++)
                    s.Rod(Flint,Front(-.1f+.007f*i,.41f),Front(-.096f+.007f*i,.416f),.0015f,.00046f,6);
                return Earth(s,.413f,.167f,true);
            }

            internal static float Eclipse(Shape s)
            {
                s.Disc(Basalt,0,.012f,0,.123f,.024f,.125f,80);
                Turn(s,Graphite,96,(.113f,.014f),(.135f,.025f),(.169f,.049f),(.2f,.087f),
                    (.218f,.128f),(.222f,.168f),(.218f,.207f),(.207f,.241f),
                    (.197f,.254f),(.188f,.254f),(.186f,.25f),(.197f,.217f),(.201f,.195f));
                Ring(s,Brass,.123f,.014f,.0021f);
                // Fêlure réparée. La ligne suit les changements de pente de la panse.
                var seam=new (float r,float y,float a)[]{
                    (.194f,.254f,3.66f),(.208f,.241f,3.67f),(.214f,.222f,3.6f),(.219f,.207f,3.62f),
                    (.221f,.187f,3.54f),(.223f,.168f,3.56f),(.221f,.148f,3.63f),(.219f,.128f,3.605f),
                    (.21f,.107f,3.53f),(.201f,.087f,3.45f),(.17f,.049f,3.49f),(.136f,.025f,3.38f)};
                Vector3 Point(int i)=>At(seam[i].a,seam[i].r,seam[i].y);
                for(int i=1;i<seam.Length;i++)s.Rod(Brass,Point(i-1),Point(i),.00145f,.0012f,8);
                s.Rod(Brass,Point(5),At(3.41f,.221f,.188f),.00125f,.0004f);
                s.Rod(Brass,Point(8),At(3.64f,.208f,.102f),.0013f,.0004f);
                Scars(s,Flint,.222f,.168f,5);
                return Earth(s,.23f,.195f);
            }

            internal static float CanvasBag(Shape s)
            {
                s.Disc(Felt,0,.008f,0,.192f,.016f,sides:96);
                float Fold(float a)=>.0038f*Sin(a*13)+.0025f*Sin(a*18+2);
                Vector3 Side(float a,float h,float r)=>At(a,r+Fold(a),h);
                Vector3 Normal(float a)=>Vector3.Cross(Side(a+.002f,0,.2f)-Side(a-.002f,0,.2f),Vector3.up).normalized;
                for(int j=0;j<144;j++)
                {
                    float a=Tau*j/144,b=Tau*(j+1)/144;
                    s.SmoothPanel(Felt,Side(a,.008f,.185f),Side(b,.008f,.185f),Side(b,.307f,.201f),
                        Side(a,.307f,.201f),Normal(a),Normal(b),Normal(b),Normal(a));
                }
                Ring(s,Binding,.189f,.017f,.007f);
                Turn(s,Binding,96,(.19f,.275f),(.208f,.275f),(.208f,.314f),(.203f,.318f),(.19f,.318f),(.19f,.27f));
                for(int i=0;i<100;i++)
                {
                    float a=i*Tau/100;
                    s.Rod(Fatigue,At(a,.208f,.28f),At(a+.034f,.208f,.28f),.0009f,sides:5);
                }
                for(int k=-1;k<=1;k+=2)
                {
                    for(int d=-1;d<=1;d+=2)
                    {
                        s.Box(Binding,k*.193f,.24f,d*.062f,.013f,.135f,.035f,.004f,roll:k*3);
                        s.Rod(Tin,V(k*.195f,.215f,d*.062f),V(k*.204f,.215f,d*.062f),.0058f);
                        s.Rod(Soot,V(k*.203f,.215f,d*.062f),V(k*.205f,.215f,d*.062f),.0032f);
                    }
                    // Sangle repliée sur la manchette et cousue sur deux pattes.
                    Vector3 Loop(float a,float offset)=>V(k*(.19f+.042f*Sin(a)),.301f+(.086f+offset)*Sin(a),(.062f+offset)*Cos(a));
                    for(int j=0;j<24;j++)
                    {
                        float a=PI*j/24,b=PI*(j+1)/24;
                        var u=Loop(a,-.014f);var v=Loop(a,.014f);var w=Loop(b,.014f);var x=Loop(b,-.014f);
                        s.Panel(Binding,u,v,w,x);s.Panel(Felt,x,w,v,u);
                        s.Rod(Binding,u,x,.002f,sides:6);s.Rod(Binding,v,w,.002f,sides:6);
                    }
                }
                s.Box(Heartwood,0,.197f,-.197f,.082f,.042f,.006f,.003f,pitch:-3);
                for(int k=-1;k<=1;k+=2)s.Oval(Tin,.032f*k,.197f,-.201f,.0032f,.0032f,.002f,steps:8);
                return Earth(s,.291f,.196f);
            }

            static void Bolt(Shape s,float x,float y,float z,float radius=.009f)
            {
                s.Disc(IronCast,x,y+.0015f,z,radius*1.35f,.003f,sides:24);
                s.Disc(Tin,x,y+.005f,z,radius,.005f,sides:6);
            }

            internal static float Pallet(Shape s)
            {
                for(int i=-1;i<=1;i++)
                {
                    s.Box(Burnt,0,.01f,.216f*i,.573f,.02f,.116f,.002f);
                    for(int k=-1;k<=1;k++)
                        s.Box((i+k)%2==0?Timber:Heartwood,k*.221f,.052f,.216f*i,.126f,.064f,.112f,.002f);
                    s.Box(Burnt,.221f*i,.094f,0,.125f,.02f,.548f,.002f);
                }
                for(int i=-2;i<=2;i++)
                {
                    float z=.114f*i;
                    s.Box(i%2==0?Timber:Heartwood,0,.119f,z,.583f,.03f,.104f,.002f);
                    for(int k=-1;k<=1;k+=2)
                    for(int j=-1;j<=1;j+=2)
                        s.Disc(IronCast,.23f*k,.1337f,z+.033f*j,.0045f,.0014f,sides:12);
                }
                WearMark(s,WoodWear,.152f,.119f,-.2802f,.122f,.0018f,.009f);
                WearMark(s,Burnt,-.16f,.122f,-.2802f,.079f,.003f,-.006f);
                for(int i=0;i<7;i++)
                    s.Box(Burnt,.197f+.006f*i,.052f,-.2723f,.0025f,.031f,.0009f);
                return .134f;
            }

            internal static float Trolley(Shape s)
            {
                for(int i=0;i<4;i++)
                {
                    float a=Tau*(i+.5f)/4;
                    var p=At(a,.214f,.037f);
                    var axis=Rad(a);
                    void Axle(int tint,float span,float r)=>s.Rod(tint,p-axis*span,p+axis*span,r,sides:36);
                    Axle(Soot,.015f,.037f);
                    Axle(Zinc,.017f,.025f);
                    for(int j=-1;j<=1;j+=2)
                    {
                        var point=p+j*.021f*axis;
                        s.Box(IronCast,point.x,.063f,point.z,.036f,.069f,.007f,.003f,yaw:a*Rad2Deg);
                    }
                    Axle(Tin,.027f,.0075f);
                    s.Disc(Steel,p.x,.101f,p.z,.033f,.015f,sides:32);
                }
                s.Disc(Basalt,0,.119f,0,.273f,.022f,sides:80);
                s.Disc(Zinc,0,.131f,0,.26f,.004f,sides:80);
                Ring(s,IronCast,.272f,.127f,.007f);
                Scars(s,Tin,.279f,.127f,13);
                for(int i=0;i<10;i++)
                {
                    var q=At(Tau*i/10,.24f,0);
                    Bolt(s,q.x,.133f,q.z,.006f);
                }
                return .133f;
            }

            internal static float Hairpin(Shape s)
            {
                for(int i=0;i<3;i++)
                {
                    float a=Tau*i/3;
                    var outwards=Rad(a);
                    var foot=At(a,.243f,.019f);
                    var cross=Rad(a+PI*.5f);
                    Vector3 Bend(float t)=>foot+.016f*(Cos(t)*cross-Sin(t)*Vector3.up);
                    for(int k=0;k<12;k++)
                        s.Rod(Steel,Bend(k*PI/12),Bend((k+1)*PI/12),.008f,sides:16);
                    s.Oval(Soot,foot.x,.007f,foot.z,.023f,.007f,.014f,yaw:a*Rad2Deg,steps:20);
                    for(int sign=-1;sign<=1;sign+=2)
                        s.Rod(Steel,foot+sign*.016f*cross,outwards*.164f+Vector3.up*.437f+sign*.055f*cross,.008f,sides:16);
                    s.Box(Zinc,outwards.x*.164f,.435f,outwards.z*.164f,.15f,.009f,.052f,.004f,yaw:a*Rad2Deg);
                }
                s.Disc(Basalt,0,.454f,0,.269f,.03f,sides:96);
                Ring(s,Brass,.267f,.442f,.0025f);
                // Veines dans la tranche et sur le bord visible de la pierre.
                for(int i=0;i<4;i++)
                {
                    float a=1.47f*i+.27f;
                    for(int j=0;j<8;j++)
                    {
                        Vector3 Point(float k)=>At(a+.013f*Sin(k*5+i)+k*.009f,.269f-.0125f*k,.469f);
                        s.Rod(Flint,Point(j),Point(j+1),.0012f-.00012f*j,.0011f-.00012f*j,6);
                    }
                    s.Rod(Shale,At(a,.269f,.469f),At(a-.052f,.269f,.448f),.001f,.0004f);
                }
                return .469f;
            }

            internal static float Spool(Shape s)
            {
                // Deux flasques en bois lamellé, tirants et chute de câble.
                foreach(float y in new[]{.02f,.317f})
                {
                    s.Disc(Heartwood,0,y,0,.291f,.04f,sides:96);
                    Ring(s,Burnt,.29f,y-.007f,.0023f);
                    Scars(s,WoodWear,.291f,y+.009f,13);
                }
                for(int i=-3;i<=3;i++)
                {
                    float z=.078f*(i+.5f);
                    float x=Sqrt(.287f*.287f-z*z);
                    s.Box(Burnt,0,.3371f,z,2*x,.0005f,.0017f);
                }
                s.Disc(Burnt,0,.1685f,0,.144f,.257f,sides:64);
                for(int i=0;i<28;i++)
                {
                    var p=At(i*Tau/28,.147f,0);
                    s.Box(i%3==0?Timber:Heartwood,p.x,.1685f,p.z,.031f,.257f,.015f,.0018f,yaw:i*360f/28);
                }
                for(int i=0;i<6;i++)Ring(s,i==5?IronCast:Soot,.163f,.05f+i*.019f,.0095f);
                for(int i=0;i<8;i++)
                {
                    var p=At(Tau*i/8,.245f,0);
                    Bolt(s,p.x,.337f,p.z);
                }
                return .337f;
            }

            internal static float Hourglass(Shape s)
            {
                s.Disc(Basalt,0,.009f,0,.229f,.018f,sides:88);
                Turn(s,IronCast,88,(.225f,.008f),(.236f,.013f),(.239f,.023f),(.235f,.044f),
                    (.222f,.066f),(.19f,.098f),(.148f,.132f),(.112f,.166f),(.098f,.19f),
                    (.096f,.206f),(.102f,.229f),(.122f,.251f),(.155f,.279f),(.195f,.309f),
                    (.226f,.335f),(.244f,.36f),(.252f,.385f),(.252f,.402f),(.248f,.411f),(.24f,.412f));
                s.Disc(IronCast,0,.409f,0,.242f,.006f,sides:88);
                Ring(s,Basalt,.096f,.205f,.0045f);
                Ring(s,Tin,.096f,.201f,.0012f);
                Scars(s,Shale,.252f,.395f,9);
                return .412f;
            }

            internal static float Crank(Shape s)
            {
                s.Disc(Basalt,0,.018f,0,.246f,.036f,.228f,80);
                Ring(s,Zinc,.239f,.015f,.004f);
                for(int i=0;i<8;i++)
                {
                    float a=i*Tau/8;
                    var p=At(a,.193f,0);
                    Bolt(s,p.x,.036f,p.z,.013f);
                    s.Rod(IronCast,At(a,.134f,.05f),At(a,.073f,.131f),.018f,.012f);
                }
                Turn(s,IronCast,72,(.159f,.035f),(.156f,.051f),(.116f,.064f),(.095f,.078f),
                    (.084f,.098f),(.073f,.151f),(.067f,.304f),(.086f,.321f),(.086f,.349f),(.079f,.354f));
                s.Disc(Basalt,0,.348f,0,.082f,.013f,sides:72);
                s.Disc(Zinc,0,.399f,0,.035f,.118f,sides:40);
                for(int i=0;i<9;i++)Ring(s,Tin,.036f,.361f+i*.009f,.0026f);
                s.Disc(IronCast,0,.452f,0,.059f,.036f,.15f,64);
                s.Disc(Burnt,0,.49f,0,.263f,.04f,sides:88);
                Scars(s,Timber,.263f,.5f,13);
                // Volant sur le côté face, moyeu et poignée décentrée.
                var hub=V(0,.26f,-.142f);
                s.Rod(Steel,V(0,.26f,-.041f),hub,.018f,sides:24);
                s.Rod(Tin,hub,hub+Vector3.back*.019f,.022f,sides:24);
                Vector3 Wheel(float a)=>hub+V(.088f*Sin(a),.088f*Cos(a),0);
                for(int i=0;i<48;i++)
                {
                    s.Rod(IronCast,Wheel(i*Tau/48),Wheel((i+1)*Tau/48),.009f,sides:12);
                    if(i%16==0)s.Rod(Zinc,hub,Wheel(i*Tau/48),.009f,.006f);
                }
                var grip=Wheel(-Tau/3);
                s.Rod(Tin,grip,grip+Vector3.back*.055f,.006f);
                s.Rod(Heartwood,grip+Vector3.back*.014f,grip+Vector3.back*.061f,.012f,.014f,20);
                return .51f;
            }

            internal static float Wire(Shape s)
            {
                Ring(s,Steel,.213f,.011f,.011f);
                Ring(s,Tin,.162f,.25f,.0045f);
                for(int i=0;i<16;i++)
                {
                    float a=Tau*i/16;
                    // Une deuxième nappe à l’intérieur de la première.
                    s.Rod(IronCast,At(a,.215f,.012f),At(a+PI/2,.251f,.512f),.0048f);
                    s.Rod(Steel,At(a,.207f,.012f),At(a-PI/2,.239f,.512f),.0048f);
                }
                Ring(s,IronCast,.245f,.515f,.012f);
                s.Disc(Graphite,0,.531f,0,.268f,.023f,sides:96);
                Ring(s,Tin,.268f,.536f,.002f);
                return .5425f;
            }

            internal static float Trestle(Shape s)
            {
                float rise=.292f,run=.389f;
                float lean=Atan2(rise,run)*Rad2Deg;
                float length=Sqrt(run*run+rise*rise);
                for(int k=-1;k<=1;k+=2)
                {
                    for(int i=-1;i<=1;i+=2)
                    {
                        float z=k*.191f+i*.024f;
                        s.Box(i>0?Timber:Heartwood,0,.171f,z,length,.059f,.046f,.003f,roll:i*lean);
                    }
                    s.Box(Burnt,0,.011f,k*.191f,.478f,.022f,.11f,.003f);
                    s.Box(Burnt,0,.328f,k*.191f,.506f,.022f,.114f,.003f);
                    s.Rod(IronCast,V(0,.171f,.134f*k),V(0,.171f,.251f*k),.016f,sides:24);
                    s.Rod(Tin,V(0,.171f,.251f*k),V(0,.171f,.26f*k),.009f,sides:6);
                }
                s.Box(Burnt,0,.171f,0,.069f,.052f,.291f,.003f);
                for(int i=-2;i<=2;i++)
                {
                    s.Box(i==0?TimberLight:Timber,0,.357f,i*.11f,.568f,.036f,.108f,.004f);
                    for(int k=-1;k<=1;k+=2)Bolt(s,k*.241f,.375f,i*.11f,.005f);
                }
                WearMark(s,WoodWear,-.117f,.358f,-.2742f,.094f,.002f,.002f);
                return .375f;
            }

            internal static float Arcade(Shape s)
            {
                // Deux portiques en béton, avec une voûte continue entre les piédroits.
                for(int side=-1;side<=1;side+=2)
                {
                    float z=.186f*side,front=z-.047f,back=z+.047f;
                    for(int k=-1;k<=1;k+=2)
                    {
                        s.Box(Shale,.194f*k,.205f,z,.102f,.41f,.094f,.003f);
                        s.Box(Mortar,.194f*k,.008f,z,.108f,.016f,.102f,.003f);
                    }
                    Vector3 Curve(float a,float plane)=>V(.143f*Sin(a),.19f+.143f*Cos(a),plane);
                    Vector3 N(float a)=>V(-Sin(a),-Cos(a),0);
                    for(int i=0;i<40;i++)
                    {
                        float a=PI*(i/40f-.5f),b=a+PI/40;
                        var p=Curve(a,front);var q=Curve(b,front);var u=Curve(a,back);var v=Curve(b,back);
                        s.Panel(Shale,p,V(p.x,.41f,front),V(q.x,.41f,front),q);
                        s.Panel(Shale,u,v,V(v.x,.41f,back),V(u.x,.41f,back));
                        s.SmoothPanel(Mortar,p,q,v,u,N(a),N(b),N(b),N(a));
                    }
                    for(int j=-1;j<=1;j+=2)
                    for(int k=-1;k<=1;k+=2)
                        s.Oval(Mortar,.19f*j,.37f,z+.046f*k,.011f,.011f,.0025f,steps:16);
                }
                s.Box(IronCast,0,.431f,0,.548f,.042f,.536f,.007f);
                WearMark(s,Flint,.12f,.432f,-.2681f,.072f,.003f,.008f);
                return .452f;
            }

            internal static float Drum(Shape s)
            {
                s.Disc(Basalt,0,.013f,0,.219f,.026f,sides:96);
                s.Disc(Soot,0,.218f,0,.217f,.384f,sides:96);
                for(int i=0;i<40;i++)
                {
                    float a=i*Tau/40;
                    var p=At(a,.225f,.214f);
                    s.Box(i%6==0?Heartwood:Burnt,p.x,p.y,p.z,.033f,.383f,.023f,.005f,yaw:a*Rad2Deg);
                }
                foreach(float y in new[]{.055f,.373f})
                {
                    s.Disc(Steel,0,y,0,.239f,.022f,sides:96);
                    for(int i=0;i<12;i++)
                    {
                        float a=Tau*i/12;
                        s.Rod(Tin,At(a,.237f,y),At(a,.243f,y),.004f,sides:10);
                    }
                    Scars(s,Tin,.239f,y+.006f,5);
                }
                s.Disc(Burnt,0,.422f,0,.264f,.034f,sides:96);
                Ring(s,IronCast,.262f,.41f,.003f);
                Scars(s,Timber,.264f,.43f,7);
                return .439f;
            }
        }
    }
}
