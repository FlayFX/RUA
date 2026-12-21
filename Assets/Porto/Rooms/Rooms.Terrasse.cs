using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // Repère au milieu de l'allée, nord du plan vers +Z.
        public static void BuildRooftop(Transform parent)
        {
            var deck=new Shape();
            var structure=Child(parent,"Toit-terrasse · platelage, escalier et serrurerie");
            RoofStudy.Deck(deck,structure);
            RoofStudy.Stairs(deck,structure);
            deck.Finish(structure);
            var planters=Child(parent,"Six bacs · socles numérotés côté allée");
            var pots=new Shape();
            var garden=new Shape();
            for(int i=0;i<6;i++)
            {
                int side=i<3?1:-1;
                float x=(i%3-1)*1.8f,z=side*1.5f;
                pots.At(x,0,z,side>0?0:180);
                RoofStudy.Planter(pots,i);
                Solid(planters,V(x,.235f,z),V(.86f,.47f,.81f));
                garden.At(x,0,z,i*67);
                RoofStudy.Plant(garden,i);
            }
            pots.Finish(planters);
            garden.Finish(Child(parent,"Collection du toit"));
        }

        static class RoofStudy
        {
            const int Black=0x171B21,Slate=0x455969,Petrol=0x143E42,Teal=0x217975,
                Mint=0x51C7B0,LimeTip=0xA0C360,Green=0x519660,Violet=0xAD91EC;

            const float RailHeight=1.08f,RailWidth=.063f,StairEdge=.629f;

            internal static void Deck(Shape s,Transform root)
            {
                Solid(root,V(0,-.11f,0),V(6,.22f,5));
                s.Box(Black,0,-.142f,0,6,.174f,5);
                // Dalles des bandes latérales, lame de rive et joints de dilatation.
                for(int side=-1;side<=1;side+=2)
                {
                    for(int i=0;i<10;i++)
                    for(int j=0;j<3;j++)
                        s.Box((i+3*j)%5==0?Zinc:Slate,(i-4.5f)*.6f,-.029f,
                            side*(.915f+.62f*j),.593f,.056f,.613f);
                    s.Box(Black,0,-.084f,side*2.489f,6.06f,.215f,.056f);
                    s.Box(Black,side*3,-.084f,0,.058f,.215f,4.93f);
                    s.Box(Brass,0,-.016f,.601f*side,5.94f,.034f,.014f);
                    Guard(s,root,V(0,0,side*2.472f),5.944f,5);
                    Guard(s,root,V(-2.972f,0,1.55f*side),1.842f,2,true);
                }
                Guard(s,root,V(2.972f,0,0),4.944f,4,true);
                // Pose à joints décalés sur l'axe de 1,20 m, têtes des vis affleurantes.
                int[] wood={Timber,TimberLight,Fir,Timber};
                for(int i=0;i<8;i++)
                {
                    float z=(i-3.5f)*.149f;
                    float start=-2.966f;
                    for(int j=0;j<4;j++)
                    {
                        float end=Min(2.966f,-1.92f+i%3*.43f+2.08f*j);
                        s.Box(wood[(i*3+j)%4],(start+end)/2,-.028f,z,end-start-.006f,.056f,.143f);
                        for(int k=-1;k<=1;k+=2)
                        {
                            float x=k<0?start+.047f:end-.047f;
                            s.Disc(IronCast,x,.0002f,z+.038f*k,.006f,.0015f,sides:6);
                        }
                        start=end;
                        if(end>=2.966f)break;
                    }
                }
            }

            static void Guard(Shape s,Transform root,Vector3 origin,float span,int bays,bool alongZ=false)
            {
                var size=alongZ?V(RailWidth,RailHeight,span+.051f):V(span+.051f,RailHeight,RailWidth);
                Solid(root,origin+Vector3.up*(RailHeight*.5f),size);
                s.At(origin.x,origin.y,origin.z,alongZ?90:0);
                s.Box(Black,0,1.039f,0,span,.056f,.063f);
                s.Box(Black,0,.122f,0,span,.041f,.039f);
                for(int i=0;i<=bays;i++)
                {
                    float x=span*((float)i/bays-.5f);
                    s.Box(Black,x,.519f,0,.051f,1.04f,.051f);
                    s.Box(Zinc,x,.039f,0,.088f,.064f,.083f);
                }
                int bars=CeilToInt(span/bays/.132f);
                for(int i=1;i<bars*bays;i++)
                    if(i%bars!=0)
                        s.Box(Black,span*((float)i/(bars*bays)-.5f),.577f,0,.016f,.881f,.023f);
                s.At();
            }

            internal static void Stairs(Shape s,Transform root)
            {
                const float going=.26f,rise=.17f,run=going*18,drop=rise*18;
                const float foot=-3-run,landing=1.14f,doorZ=-1.24f;
                float pitch=Atan2(rise,going)*Rad2Deg,length=Sqrt(run*run+drop*drop);
                // La face supérieure relie les nez de marche, du palier au platelage.
                var slope=Child(root,"Volée",V(-3-run*.5f,-drop*.5f,0));
                slope.localRotation=R(0,0,pitch);
                Solid(slope,V(0,-.08f,0),V(length,.16f,1.217f));
                for(int i=0;i<18;i++)
                {
                    float x=-3-going*(i+.5f),y=-rise*(i+1);
                    s.Box(Zinc,x,y-.033f,0,.263f,.063f,1.217f);
                    s.Box(i%6==0?Brass:Tin,x-.113f,y,0,.033f,.009f,1.16f);
                    for(int j=-1;j<=1;j++)
                        s.Box(Black,x+.056f*j,y,0,.009f,.005f,1.13f);
                }
                for(int side=-1;side<=1;side+=2)
                {
                    float z=side*StairEdge,x=-3-run*.5f;
                    // Couper la protection inclinée à l'aplomb du passage de porte.
                    float h=RailHeight*run/length,trim=h*drop/length;
                    Solid(slope,V(trim*.5f*length/run,h*.5f,z),V(length-trim*length/run,h,RailWidth));
                    Solid(root,V(foot+trim*.5f,-drop+RailHeight*.5f,z),V(trim,RailHeight,RailWidth));
                    Solid(root,V(-3-trim*.5f,RailHeight*.5f,z),V(trim,RailHeight,RailWidth));
                    s.Box(Black,x,-drop*.5f-.128f,z,length+.075f,.184f,.063f,roll:pitch);
                    s.Box(Black,x,-drop*.5f+1.039f,z,length+.068f,.052f,.059f,roll:pitch);
                    for(int i=1;i<36;i++)
                    {
                        float w=i%6==0?.049f:.016f;
                        s.Box(Black,-3-i*going*.5f,.471f-i*rise*.5f,z,w,1.133f,w);
                    }
                }
                // Le seuil au sud reste libre. La ferronnerie revient de chaque côté du battant.
                const float midX=foot-landing*.5f,midZ=(doorZ+StairEdge)*.5f;
                Solid(root,V(midX,-drop-.09f,midZ),V(landing,.18f,StairEdge-doorZ));
                Solid(root,V(midX,-drop+1.1f,doorZ+.052f),V(landing,2.2f,.32f));
                Guard(s,root,V(midX,-drop,StairEdge),landing,1);
                Guard(s,root,V(foot-landing,-drop,midZ),StairEdge-doorZ,2,true);
                Guard(s,root,V(foot,-drop,(doorZ-StairEdge)*.5f),-doorZ-StairEdge,1,true);
                s.Box(Black,-3-run-.57f,-drop-.115f,0,1.16f,.174f,1.314f);
                for(int i=0;i<8;i++)
                    s.Box(i%3==1?Timber:TimberLight,-3-run-.07125f-i*.1425f,-drop-.022f,0,.137f,.044f,1.226f);
            }

            internal static void Planter(Shape s,int id)
            {
                // Le carré de 98 cm et ses coins clairs restent visibles depuis le ciel.
                s.Box(Black,0,.025f,0,.98f,.052f,.98f);
                int accent=id%3==0?Mint:id%3==1?Brass:Violet;
                for(int a=-1;a<=1;a+=2)
                for(int b=-1;b<=1;b+=2)
                {
                    s.Box(accent,.458f*a,.054f,.36f*b,.025f,.01f,.216f);
                    s.Box(accent,.351f*a,.054f,.458f*b,.189f,.01f,.025f);
                }
                s.Disc(Zinc,0,.077f,0,.381f,.058f,.393f,36);
                s.Disc(Petrol,0,.275f,0,.321f,.35f,.382f,36);
                s.Disc(Teal,0,.323f,0,.363f,.196f,.389f,36);
                s.Disc(Tin,0,.217f,0,.366f,.018f,sides:36);
                s.Disc(Black,0,.436f,0,.401f,.05f,sides:36);
                s.Disc(WornSteel,0,.462f,0,.403f,.014f,sides:36);
                s.Disc(Heartwood,0,.467f,0,.365f,.013f,sides:36);
                for(int i=0;i<12;i++)
                {
                    float a=i*PI/6,x=Sin(a),z=Cos(a);
                    s.Rod(Petrol,V(x*.36f,.224f,z*.36f),V(x*.389f,.423f,z*.389f),.008f,sides:6);
                    s.Oval(i%2==0?WoodWear:Oxide,.28f*x,.474f,.28f*z,.035f,.012f,.019f,yaw:i*79,steps:6);
                }
                for(int k=-1;k<=1;k+=2)
                {
                    s.Box(Black,.402f*k,.386f,0,.033f,.053f,.176f);
                    s.Box(SatinHandle,.425f*k,.365f,0,.027f,.029f,.198f);
                }
                // Matricule émaillé côté passage et sur la plaque de sol.
                s.Box(accent,0,.325f,-.384f,.247f,.153f,.044f);
                s.Box(Black,0,.325f,-.406f,.213f,.129f,.007f);
                s.Box(Black,0,.002f,-.640f,.313f,.007f,.211f);
                int[] digit={63,6,91,79,102,109,125};
                for(int j=0;j<2;j++)
                for(int k=0;k<7;k++)
                {
                    if((digit[j==0?0:id+1]&(1<<k))==0)continue;
                    bool bar=k==0||k==3||k==6;
                    float x=(j-.5f)*.083f+(bar?0:k<3?.026f:-.026f);
                    float y=k==6?0:k==0?.047f:k==3?-.047f:k==1||k==5?.023f:-.023f;
                    float w=bar?.059f:.013f,h=bar?.013f:.046f;
                    s.Box(Milk,x,.325f+y,-.411f,w,h,.003f);
                    s.Box(accent,x*1.5f,.007f,-.64f+y*1.5f,w*1.5f,.003f,h*1.5f);
                }
            }

            const int SatinHandle=0x939E9D;
            internal static void Plant(Shape s,int id)
            {
                // Rosettes, feuilles en cascade et hampes de fleurs fictives.
                float height=id switch { 0=>.68f,1=>.97f,2=>.59f,3=>.46f,4=>.72f,_=>.84f };
                int count=16+id%3*3;
                Vector3 Stem(float t)=>V(.062f*Sin(t*3),.468f+t*height,.057f*t*t);
                for(int k=0;k<6;k++)s.Rod(Green,Stem(k/6f),Stem((k+1)/6f),.019f-k*.002f,sides:8);
                for(int i=0;i<count;i++)
                {
                    float t=(i+.5f)/count,angle=i*2.4f;
                    var axis=V(Sin(angle),0,Cos(angle));
                    var across=V(Cos(angle),0,-Sin(angle));
                    var root=Stem(t*.92f);
                    float span=(.44f+.08f*Cos(i*4))*(1-.52f*t);
                    float lift=.149f+.075f*Sin(3*i)+.085f*t;
                    float width=id%3==0?.108f:id%3==1?.076f:.132f;
                    int color=t>.8f?LimeTip:i%3==0?Jade:i%4==1?Pine:Green;
                    Vector3 Mid(float u)=>root+axis*(span*u)+Vector3.up*(lift*u+.101f*Sin(PI*u)-.115f*u*u);
                    Vector3 Edge(float u,int side)
                    {
                        float r=Sin(PI*u);
                        return Mid(u)+across*(side*(.003f+r*width)*(1-.45f*t))-Vector3.up*(r*.042f);
                    }
                    for(int k=0;k<4;k++)
                    {
                        float a=k*.25f,b=a+.25f;
                        for(int side=-1;side<=1;side+=2)
                        {
                            var p=Mid(a);var q=Mid(b);var r=Edge(b,side);var v=Edge(a,side);
                            if(side<0)(p,q,r,v)=(q,p,v,r);
                            s.Panel(color,p,q,r,v);
                            s.Panel(Pine,v,r,q,p);
                        }
                    }
                    if(i%2==0)s.Rod(LimeTip,Mid(0),Mid(.25f),.004f,.002f,6);
                }
                if(id%3==0)return;
                for(int i=0;i<5;i++)
                {
                    float a=i*2.4f,r=i==0?0:.149f;
                    var p=Stem(1)+V(r*Cos(a),.106f+.074f*Cos(i*2),r*Sin(a));
                    s.Rod(Green,Stem(.69f),p,.005f,sides:6);
                    for(int k=0;k<5;k++)
                    {
                        float yaw=k*72+i*41;
                        var petal=p+R(0,yaw,0)*V(0,.014f,.037f);
                        s.Oval(id%3==1?Brass:Violet,petal.x,petal.y,petal.z,.026f,.017f,.052f,
                            -24,yaw,steps:8);
                    }
                    s.Oval(LimeTip,p.x,p.y+.025f,p.z,.023f,.021f,.023f,steps:8);
                }
            }
        }
    }
}
