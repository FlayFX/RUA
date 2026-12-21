using UnityEngine;
using UnityEngine.Rendering;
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
            var garden=Child(parent,"Collection du toit");
            var distant=new Shape();
            int[] choices={0,3,1,2,0,3};
            for(int i=0;i<6;i++)
            {
                int side=i<3?1:-1;
                float x=(i%3-1)*1.8f,z=side*1.5f;
                pots.At(x,0,z,side>0?0:180);
                RoofStudy.Planter(pots,i);
                int id=choices[i];
                float h=id<2?.47f:.92f;
                Solid(planters,V(x,h*.5f,z),V(.86f,h,.81f));
                float yaw=(side>0?0:180)+(i%3-1)*9;
                ShowSelection(garden,id,V(x,.051f,z),1,yaw);
                distant.At(x,.051f,z,yaw);
                FarSelection(distant,id,1);
            }
            pots.Finish(planters);
            var detail=garden.GetComponentsInChildren<Renderer>();
            var outline=Child(garden,"Silhouette depuis la rue");
            distant.Finish(outline);
            var lod=garden.gameObject.AddComponent<LODGroup>();
            lod.SetLODs(new[]{new LOD(.28f,detail),new LOD(0,new Renderer[]{outline.GetComponent<MeshRenderer>()})});
            lod.RecalculateBounds();
        }

        static class RoofStudy
        {
            const int Black=0x171B21,Slate=0x455969,Mint=0x51C7B0,Violet=0xAD91EC;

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
                // La numérotation reste côté passage et ne masque plus les parois du pot.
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
                    s.Box(accent,x*1.5f,.007f,-.64f+y*1.5f,w*1.5f,.003f,h*1.5f);
                }
            }

        }
    }
}
