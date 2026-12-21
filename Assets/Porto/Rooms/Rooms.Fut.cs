using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // Appeler pendant la construction des intérieurs, avant assets.Finish().
        // Origine au sol, étiquette vers -Z. Le support gère la collision et le lot.
        public static void BuildDrum(Transform parent)
        {
            var paint=new Shape();
            var metal=new Shape();
            Drum.Shell(paint,metal);
            Drum.Label(paint);
            Drum.Wear(paint);
            Drum.Hardware(metal);
            paint.Finish(Child(parent,"Fût d’atelier · tôle peinte et étiquette 04"));
            var hoops=Child(parent,"Fût d’atelier · cercles, poignées et fermeture");
            metal.Finish(hoops);
            var steel=assets.Keep(new Material(assets.surface){name="Fût · acier galvanisé"});
            steel.SetFloat("_Smoothness",.42f);
            steel.SetFloat("_Metallic",.32f);
            hoops.GetComponent<MeshRenderer>().sharedMaterial=steel;
        }

        static class Drum
        {
            const float Wall=.293f;
            const int BluePaint=0x326D79, Lid=0x447C85, Shade=0x193F4B;
            const int Chrome=0xC0C8C5, Satin=0x939E9D, Dull=0x465B5F;

            // Profil continu de la semelle au centre du couvercle. L'angle de la
            // normale à chaque pli conserve les reflets sur les deux bourrelets.
            internal static void Shell(Shape paint,Shape metal)
            {
                const int count=56;
                var radial=new Vector3[count+1];
                for(int i=0;i<count;i++)
                    radial[i]=V(Sin(2*PI*i/count),0,-Cos(2*PI*i/count));
                radial[count]=radial[0];
                float r=.278f,y=0,cos=0,sin=-1;
                void Ring(Shape s,int tint,float radius,float height,float angle)
                {
                    float c=Cos(angle*Deg2Rad),d=Sin(angle*Deg2Rad);
                    var up=Vector3.up;
                    for(int i=0;i<count;i++)
                    {
                        var a=radial[i];var b=radial[i+1];
                        s.SmoothPanel(tint,a*r+up*y,a*radius+up*height,b*radius+up*height,b*r+up*y,
                            a*cos+up*sin,a*c+up*d,b*c+up*d,b*cos+up*sin);
                    }
                    r=radius;y=height;cos=c;sin=d;
                }

                metal.Disc(Dull,0,.004f,0,r,.008f,sides:count);
                Ring(metal,Dull,.296f,0,-76);
                Ring(metal,Satin,.302f,.006f,0);
                Ring(metal,Chrome,.302f,.012f,15);
                Ring(metal,Dull,.300f,.016f,0);
                Ring(metal,Satin,.302f,.020f,0);
                Ring(metal,Chrome,.301f,.026f,47);
                Ring(metal,Satin,Wall,.032f,26);
                Ring(paint,Shade,Wall,.037f,0);

                void Rib(float h)
                {
                    Ring(paint,BluePaint,Wall,h-.030f,0);
                    Ring(paint,Shade,Wall,h-.021f,-19);
                    Ring(paint,Shade,.302f,h-.015f,-48);
                    Ring(paint,BluePaint,.306f,h-.009f,-16);
                    Ring(paint,BluePaint,.307f,h-.002f,0);
                    Ring(metal,Satin,.307f,h+.003f,5);
                    Ring(paint,BluePaint,.305f,h+.011f,30);
                    Ring(paint,BluePaint,.296f,h+.018f,43);
                    Ring(paint,BluePaint,Wall,h+.023f,0);
                }
                Rib(.263f);
                Rib(.588f);
                Ring(paint,BluePaint,Wall,.792f,0);
                Ring(paint,Shade,Wall,.804f,-23);
                Ring(metal,Dull,.305f,.810f,-58);
                Ring(metal,Satin,.310f,.815f,0);
                Ring(metal,Chrome,.310f,.820f,24);
                Ring(metal,Dull,.307f,.824f,0);
                Ring(metal,Satin,.310f,.829f,0);
                Ring(metal,Satin,.310f,.851f,0);
                Ring(metal,Chrome,.307f,.857f,48);
                Ring(metal,Chrome,.301f,.860f,90);
                Ring(metal,Satin,.291f,.860f,100);
                Ring(metal,Dull,.286f,.856f,158);
                Ring(paint,Shade,.284f,.845f,158);
                Ring(paint,Lid,.278f,.843f,90);
                Ring(paint,Lid,.244f,.843f,90);
                Ring(paint,Lid,.238f,.848f,62);
                Ring(paint,Lid,.233f,.849f,100);
                Ring(paint,Shade,.228f,.845f,132);
                Ring(paint,Lid,.223f,.844f,90);
                paint.Disc(Lid,0,.84f,0,r,.008f,sides:count);
            }

            // L'abscisse est la longueur déroulée sur la tôle. Les impressions
            // épousent la courbure, y compris le bord déchiré du papier.
            static void Wrap(Shape s,int tint,float r,Vector2 a,Vector2 b,Vector2 c,Vector2 d)
            {
                Vector3 Normal(float x)=>V(Sin(x/Wall),0,-Cos(x/Wall));
                Vector3 Point(Vector2 p)=>Normal(p.x)*r+Vector3.up*p.y;
                int n=Max(1,CeilToInt(Max(Abs(d.x-a.x),Abs(c.x-b.x))/.021f));
                var lo=a;var hi=b;
                for(int i=1;i<=n;i++)
                {
                    var l=Vector2.Lerp(a,d,(float)i/n);var h=Vector2.Lerp(b,c,(float)i/n);
                    s.SmoothPanel(tint,Point(lo),Point(hi),Point(h),Point(l),
                        Normal(lo.x),Normal(hi.x),Normal(h.x),Normal(l.x));
                    lo=l;hi=h;
                }
            }

            internal static void Label(Shape s)
            {
                const int paper=0xF4E4BE,ink=Steel;
                const float sheet=Wall+.0017f,print=Wall+.0025f;
                void Block(int color,float r,float left,float bottom,float right,float top)=>
                    Wrap(s,color,r,new(left,bottom),new(left,top),new(right,top),new(right,bottom));
                Block(Shade,Wall+.0008f,-.181f,.312f,.062f,.516f);
                Block(paper,sheet,-.186f,.320f,.041f,.502f);
                Wrap(s,paper,sheet,new(.041f,.320f),new(.041f,.502f),new(.056f,.502f),new(.056f,.335f));
                Block(Brass,sheet,-.186f,.502f,.056f,.526f);
                Wrap(s,Chalk,print,new(.041f,.320f),new(.039f,.339f),new(.050f,.336f),new(.056f,.335f));
                Block(Scuff,print,-.160f,.342f,.013f,.345f);

                // Zéro à contreforme ovale et quatre à traverse débordante.
                Vector2 Zero(int i,float w,float h)
                {
                    float a=i*PI/12;
                    return new Vector2(-.114f+w*Cos(a),.418f+h*Sin(a));
                }
                for(int i=0;i<24;i++)
                    Wrap(s,ink,print,Zero(i,.039f,.058f),Zero(i,.019f,.041f),
                        Zero(i+1,.019f,.041f),Zero(i+1,.039f,.058f));
                Wrap(s,ink,print,new(-.060f,.404f),new(-.032f,.452f),new(-.012f,.452f),new(-.038f,.404f));
                Wrap(s,ink,print,new(-.032f,.452f),new(-.019f,.474f),new(-.012f,.474f),new(-.012f,.452f));
                Block(ink,print,-.060f,.387f,.026f,.404f);
                Block(ink,print,-.012f,.404f,.008f,.474f);
                Block(ink,print,-.012f,.361f,.008f,.387f);
            }

            internal static void Wear(Shape s)
            {
                void Chip(float x,float y,float w,float h,float tilt,int tint,float r=Wall)=>
                    Wrap(s,tint,r+.0008f,new(x,y),new(x+w*.17f,y+h),
                        new(x+w,y+h*.5f+tilt),new(x+w*.68f,y+tilt));

                // La peinture saute surtout aux points de frottement et au ras du sol.
                Chip(-.283f,.419f,.047f,.011f,.014f,WornSteel);
                Chip(-.279f,.407f,.022f,.006f,.009f,Oxide);
                Chip(-.179f,.117f,.086f,.014f,-.005f,WornSteel);
                Chip(-.168f,.109f,.038f,.007f,-.006f,Rust);
                Chip(-.188f,.148f,.073f,.003f,-.003f,Satin);
                Chip(.118f,.191f,.048f,.009f,.002f,WornSteel);
                Chip(.176f,.673f,.051f,.009f,.007f,Satin);
                Chip(.158f,.461f,.052f,.003f,.015f,Satin);
                Chip(.096f,.065f,.063f,.010f,.004f,Oxide);
                Chip(-.239f,.737f,.058f,.007f,-.003f,WornSteel);
                Chip(-.218f,.255f,.077f,.005f,-.002f,Chrome,.307f);
                Chip(-.304f,.580f,.103f,.005f,0,Chrome,.307f);
                Chip(-.337f,.012f,.132f,.007f,-.003f,Oxide,.302f);
                Chip(.653f,.069f,.073f,.016f,.007f,Rust);
                Chip(-.781f,.551f,.049f,.008f,.005f,WornSteel);
                Chip(.894f,.329f,.036f,.008f,.013f,Satin);
                s.Panel(WornSteel,V(-.186f,.8447f,.019f),V(-.159f,.8447f,.027f),
                    V(-.115f,.8447f,.042f),V(-.149f,.8447f,.019f));
                s.Panel(Satin,V(-.102f,.8447f,.113f),V(-.098f,.8447f,.121f),
                    V(-.045f,.8447f,.117f),V(-.081f,.8447f,.114f));
            }

            internal static void Hardware(Shape s)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    s.At(yaw:-60*side);
                    s.Box(Dull,0,.742f,-.290f,.120f,.037f,.015f);
                    s.Box(Satin,0,.743f,-.297f,.117f,.030f,.008f);
                    for(int end=-1;end<=1;end+=2)
                    {
                        float x=end*.047f;
                        s.Rod(Dull,V(x,.742f,-.300f),V(x,.742f,-.310f),.012f);
                        s.Rod(Chrome,V(x,.742f,-.310f),V(x,.742f,-.314f),.008f,.006f);
                        s.Rod(Satin,V(x,.742f,-.305f),V(x,.665f,-.305f),.007f);
                        // Partie cintrée de l'anse rabattue.
                        Vector3 Bend(int j)=>V(end*(.028f+.019f*Cos(j*PI/8)),.665f-.019f*Sin(j*PI/8),-.305f);
                        for(int j=0;j<4;j++)
                        {
                            var a=Bend(j);var b=Bend(j+1);
                            var extra=(b-a).normalized*.0015f;
                            s.Rod(Satin,a-extra,b+extra,.007f,sides:8);
                        }
                    }
                    s.Rod(Satin,V(-.029f,.646f,-.305f),V(.029f,.646f,-.305f),.007f);
                }

                // Agrafe à levier décentrée, avec axe et crochet de retenue.
                s.At(yaw:-34);
                for(int side=-1;side<=1;side+=2)
                {
                    float x=.061f*side;
                    s.Box(Dull,x,.830f,-.302f,.041f,.053f,.024f,.003f);
                    s.Box(Chrome,x,.831f,-.314f,.034f,.047f,.006f);
                }
                s.Box(Dull,0,.826f,-.317f,.138f,.030f,.011f,.004f,roll:3);
                s.Box(Satin,0,.831f,-.323f,.130f,.016f,.006f,.002f,roll:3);
                s.Rod(Chrome,V(-.054f,.828f,-.325f),V(-.054f,.828f,-.330f),.010f);
                s.Rod(Steel,V(-.054f,.828f,-.330f),V(-.054f,.828f,-.332f),.006f);
                s.Box(Chrome,.061f,.829f,-.322f,.012f,.025f,.012f,roll:-18);
                s.At();
            }
        }
    }
}
