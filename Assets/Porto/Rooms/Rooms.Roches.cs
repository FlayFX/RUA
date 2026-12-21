using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        static void FurnishRoches(Transform parent)
        {
            // Laisser la croisée libre depuis l'entrée et entre les fenêtres latérales.
            Roches.Hearth(Child(parent,"Âtre et réserve de bois",V(-3.8f,0,10.44f)));
            Roches.Library(Child(parent,"Bibliothèque et secrétaire",V(3.8f,0,10.44f)));
            Roches.Lounge(Child(parent,"Banquette et table basse",V(-3.8f,0,3.3f)));
            Roches.Dining(Child(parent,"Salle à manger",V(3.8f,0,3.55f)));
        }

        static class Roches
        {
            const int Hide=0x34493E, Polished=0x586A63, Piping=Canvas|0x414D47;
            const int Bulb=Glow|0xFFE6A1;

            // Grès tourné, col rentrant et lèvre émaillée.
            static void Jar(Shape s,int glaze,float x,float y,float z,float h)
            {
                s.Disc(Exposed,x,y+.038f*h,z,.206f*h,.076f*h,.222f*h);
                s.Oval(glaze,x,y+.412f*h,z,.351f*h,.409f*h,.351f*h,steps:24);
                s.Disc(glaze,x,y+.81f*h,z,.204f*h,.23f*h,.144f*h);
                s.Disc(Chalk,x,y+.949f*h,z,.144f*h,.092f*h,.177f*h);
                s.Disc(Charcoal,x,y+.996f*h,z,.137f*h,.004f*h);
            }

            public static void Hearth(Transform t)
            {
                var s=new Shape();
                s.Box(Mortar,0,.055f,-.54f,2.78f,.11f,1.08f,.012f);
                for(int i=-1;i<=1;i++)
                    s.Box(i==0?Shale:Limestone,i*.925f,.13f,-.54f,.92f,.048f,1.08f,.008f);
                Solid(t,V(0,.077f,-.54f),V(2.78f,.154f,1.08f));
                s.Box(Soot,0,.79f,-.061f,1.6f,1.31f,.12f);
                Solid(t,V(0,.79f,-.061f),V(1.6f,1.31f,.12f));
                for(int side=-1;side<=1;side+=2)
                {
                    float x=side*.975f;
                    for(int i=0;i<3;i++)
                        s.Box(i==1?Exposed:Limestone,x,.277f+i*.245f,-.39f,.41f,.245f,.78f,.014f);
                    s.Box(Flint,x,.212f,-.42f,.501f,.116f,.84f,.016f);
                    s.Box(Exposed,x,.852f,-.421f,.497f,.078f,.842f,.012f);
                    Solid(t,V(x,.52f,-.39f),V(.41f,.732f,.78f));

                    // Chenets à pommeau et pieds écartés.
                    float iron=.382f*side;
                    s.Box(IronCast,iron,.26f,-.52f,.047f,.048f,.591f,.006f);
                    s.Disc(IronCast,iron,.238f,-.25f,.023f,.168f);
                    s.Disc(IronCast,iron,.423f,-.81f,.023f,.406f,.016f);
                    s.Oval(Brass,iron,.63f,-.81f,.041f,.057f,.041f);
                    for(int k=-1;k<=1;k+=2)
                        s.Rod(IronCast,V(iron+.09f*k,.154f,-.81f),V(iron,.275f,-.81f),.018f);
                }

                // Voussoirs en éventail. Intrados continu, joints en retrait sur la face.
                Vector3 Arch(float u)=>V(.77f*u,.889f+.295f*(1-u*u),-.78f);
                Vector3 Top(float u)=>V(1.18f*u,1.437f,-.78f);
                var back=Vector3.forward*.78f;
                for(int i=0;i<13;i++)
                {
                    float a=2f*i/13-1,b=2f*(i+1)/13-1;
                    var p=Arch(a);var q=Arch(b);
                    s.Panel(Undercoat,p,q,q+back,p+back);
                    s.Panel(Mortar,p,Top(a),Top(b),q);
                    var lip=Vector3.back*(i==6?.043f:.016f);
                    var left=Arch(a+.003f)+lip;var right=Arch(b-.003f)+lip;
                    var crownLeft=Top(a+.003f)+lip;var crownRight=Top(b-.003f)+lip;
                    s.Panel(i==6?Lime:i%3==0?Exposed:Limestone,left,crownLeft,crownRight,right);
                    s.Panel(Undercoat,left,right,q,p);
                    s.Panel(Flint,left,p,Top(a),crownLeft);
                    s.Panel(Flint,right,crownRight,Top(b),q);
                    if(i==0)s.Panel(Flint,p,p+back,Top(a)+back,Top(a));
                    if(i==12)s.Panel(Flint,q,Top(b),Top(b)+back,q+back);
                }
                Solid(t,V(0,1.31f,-.39f),V(2.36f,.254f,.78f));
                s.Box(Heartwood,0,1.51f,-.465f,2.69f,.154f,.93f,.023f);
                s.Box(TimberLight,0,1.602f,-.478f,2.76f,.041f,.956f,.009f);
                Solid(t,V(0,1.529f,-.478f),V(2.76f,.186f,.956f));
                s.Box(Lime,0,2.46f,-.294f,2.225f,1.68f,.588f,.022f);
                Solid(t,V(0,2.46f,-.294f),V(2.225f,1.68f,.588f));
                Jar(s,Enamel,-.874f,1.623f,-.766f,.398f);
                Jar(s,Chalk,-.65f,1.623f,-.783f,.219f);
                Jar(s,Patina,.935f,1.623f,-.76f,.297f);
                // Œil-de-bœuf en laiton bruni, branches forgées et verre fumé.
                s.Rod(Heartwood,V(0,2.39f,-.58f),V(0,2.39f,-.652f),.483f,sides:64);
                s.Rod(Brass,V(0,2.39f,-.651f),V(0,2.39f,-.666f),.44f,sides:64);
                s.Rod(Enamel,V(0,2.39f,-.665f),V(0,2.39f,-.668f),.422f,sides:64);
                for(int i=0;i<8;i++)
                {
                    float a=PI*i/4;
                    s.Rod(IronCast,V(0,2.39f,-.67f),V(.422f*Cos(a),2.39f+.422f*Sin(a),-.67f),.01f);
                }
                s.Rod(Brass,V(0,2.39f,-.668f),V(0,2.39f,-.688f),.071f);

                for(int i=0;i<3;i++)
                {
                    float y=i==2?.521f:.37f,z=i==2?-.504f:-.406f-.183f*i;
                    s.Rod(i==2?Timber:Heartwood,V(-.55f,y,z),V(.581f-.04f*i,y,z),.088f);
                }
                Solid(t,V(0,.428f,-.516f),V(1.13f,.337f,.38f));
                for(int side=-1;side<=1;side+=2)
                    s.Box(IronCast,-1.894f+.406f*side,.437f,-.35f,.032f,.874f,.582f,.008f);
                s.Box(IronCast,-1.894f,.063f,-.35f,.8f,.055f,.574f);
                for(int j=0;j<4;j++)
                for(int i=0;i<4-j%2;i++)
                {
                    float x=-1.894f+.19f*(i-1.5f+.5f*(j%2)),y=.183f+j*.161f,z=-.68f+.036f*Sin(i+2*j);
                    s.Rod(Heartwood,V(x,y,-.092f),V(x,y,z),.093f);
                    s.Rod((i+j)%2==0?Honey:TimberLight,V(x,y,z),V(x,y,z-.006f),.079f);
                    s.Rod(Timber,V(x+.009f,y-.008f,z-.006f),V(x+.009f,y-.008f,z-.009f),.026f);
                }
                Solid(t,V(-1.894f,.437f,-.39f),V(.844f,.874f,.662f));

                s.Rod(Heartwood,V(1.851f,1.82f,.061f),V(1.851f,1.82f,-.039f),.129f);
                s.Rod(Brass,V(1.851f,1.82f,-.04f),V(1.851f,1.82f,-.339f),.015f);
                s.Disc(Brass,1.851f,1.855f,-.339f,.074f,.082f,.094f);
                s.Oval(Bulb,1.851f,2.045f,-.339f,.139f,.176f,.139f,steps:32);
                LightAt(t,V(1.851f,2.06f,-.55f),0xFFDEA1,2.83f,4.95f);
                s.Finish(t);
            }

            // Le secrétaire et les bahuts partagent les mêmes façades à cadres.
            static void Doors(Shape s,float center,float z,float w,float h)
            {
                for(int i=-1;i<=1;i+=2)
                {
                    float x=center+i*w*.25f;
                    s.Box(Timber,x,.084f+h*.5f,z,w*.5f-.009f,h,.033f,.006f);
                    s.Box(Heartwood,x,.084f+h*.5f,z-.018f,w*.5f-.11f,h-.105f,.014f,.005f);
                    s.Box(TimberLight,x,.084f+h*.5f,z-.027f,w*.5f-.137f,h-.134f,.014f,.006f);
                    s.Oval(Brass,center+i*.063f,h-.045f,z-.044f,.024f,.024f,.035f);
                }
            }

            static void Seat(Shape s,Transform t,float x,float z,float yaw)
            {
                s.At(x,0,z,yaw);
                for(int side=-1;side<=1;side+=2)
                {
                    for(int end=-1;end<=1;end+=2)
                        s.Rod(Timber,V(side*.221f,0,end*.207f),V(side*.174f,.418f,end*.163f),.017f,.026f);
                    s.Rod(Heartwood,V(side*.201f,.174f,-.19f),V(side*.201f,.174f,.19f),.013f);
                    s.Rod(Timber,V(side*.174f,.415f,.164f),V(side*.209f,.925f,.248f),.022f);
                }
                for(int i=-2;i<=2;i++)
                    s.Rod(TimberLight,V(i*.06f,.434f,.177f),V(i*.067f,.888f,.246f),.012f);
                s.Box(Timber,0,.883f,.238f,.48f,.11f,.052f,.021f,pitch:9);
                s.Box(Heartwood,0,.419f,0,.484f,.055f,.464f,.026f);
                s.Box(Hessian,0,.457f,-.013f,.462f,.048f,.427f,.022f);
                s.At();
                bool alongX=Abs(yaw)==90;
                Solid(t,V(x,.24f,z),alongX?V(.466f,.48f,.484f):V(.484f,.48f,.466f));
                Solid(t,V(x,.704f,z)+R(0,yaw,0)*V(0,0,.209f),
                    alongX?V(.128f,.464f,.48f):V(.48f,.464f,.128f));
            }

            static void Album(Shape s,float x,float y,float z,float yaw)
            {
                s.At(x,y,z,yaw);
                for(int k=-1;k<=1;k+=2)
                {
                    s.Box(Patina,.113f*k,.006f,0,.226f,.012f,.32f,.004f);
                    s.Box(Chalk,.108f*k,.027f,0,.214f,.033f,.31f,.008f,roll:k*3);
                    s.Box(Bone,.109f*k,.046f,0,.214f,.006f,.305f,roll:k*3);
                }
                s.Box(Enamel,-.107f,.05f,-.037f,.162f,.003f,.129f,roll:-3);
                for(int j=0;j<11;j++)
                    s.Box(Tin,.107f,.05f,-.106f+.019f*j,j%4==3?.087f:.149f,.003f,.005f,roll:3);
                s.At();
            }

            public static void Library(Transform t)
            {
                var s=new Shape();
                int[] binding={Enamel,Madder,Binding,Heartwood,Fatigue,Patina,Chalk,Rib,Hide};
                for(int side=-1;side<=1;side+=2)
                {
                    float x=side*1.475f;
                    s.Box(Heartwood,x,1.324f,-.042f,1.37f,2.648f,.084f);
                    s.Box(Timber,x,.369f,-.285f,1.364f,.738f,.562f,.009f);
                    Doors(s,x,-.577f,1.302f,.617f);
                    Solid(t,V(x,.37f,-.306f),V(1.374f,.74f,.612f));
                    for(int k=-1;k<=1;k+=2)
                        s.Box(Timber,x+k*.651f,1.675f,-.222f,.066f,1.91f,.444f,.006f);
                    for(int j=0;j<=5;j++)
                    {
                        float y=.761f+.376f*j;
                        s.Box(TimberLight,x,y-.019f,-.233f,1.371f,.038f,.466f,.005f);
                        if(j==5)break;
                        int id=side>0?j+5:j;
                        float at=x-.589f;
                        int count=id%3==0?13:id%3==1?20:8;
                        for(int i=0;i<count;i++)
                        {
                            int n=i+id*21;
                            float w=.041f+.007f*(n%5),h=.202f+.017f*((n*7)%8);
                            float front=-.407f+.024f*Sin(n*5);
                            int c=binding[(n*5+i/4)%binding.Length];
                            s.Box(c,at+w*.5f,y+h*.5f,front+.126f,w,h,.252f);
                            if(n%3!=1)s.Box(n%2==0?Brass:Hessian,at+w*.5f,y+h*.78f,front-.002f,w*.9f,.013f,.005f);
                            at+=w+.003f;
                        }
                        if(id%3==2)
                        {
                            Jar(s,Chalk,x+.281f,y,-.263f,.288f);
                            Jar(s,Enamel,x+.466f,y,-.311f,.175f);
                        }
                        else if(id%3==0)
                            for(int k=0;k<3;k++)
                                s.Box(binding[(id+k)%9],x+.39f,y+.027f+k*.054f,-.273f,.313f,.054f,.248f,yaw:k*5-4);
                    }
                    Solid(t,V(x,1.704f,-.234f),V(1.37f,1.932f,.468f));
                }
                s.Box(Heartwood,0,2.663f,-.255f,4.426f,.083f,.51f,.012f);
                s.Box(TimberLight,0,2.723f,-.275f,4.48f,.042f,.55f,.006f);
                s.Box(TimberLight,0,.736f,-.4f,1.584f,.063f,.8f,.012f);
                s.Box(Timber,0,.647f,-.38f,1.58f,.125f,.72f,.01f);
                s.Oval(Brass,0,.652f,-.755f,.064f,.019f,.029f);
                Solid(t,V(0,.679f,-.4f),V(1.584f,.178f,.8f));
                // Petits formats épinglés sur le panneau du secrétaire.
                s.Box(Heartwood,0,1.638f,-.014f,1.342f,.846f,.057f,.012f);
                s.Box(Fatigue,0,1.638f,-.045f,1.28f,.789f,.014f);
                for(int i=0;i<5;i++)
                {
                    float x=(i-2)*.228f,y=1.633f+.139f*Sin(i*4),roll=9*Cos(i*2);
                    s.Box(Chalk,x,y,-.056f,.189f,.256f,.006f,roll:roll);
                    s.Box(binding[i],x,y+.018f,-.061f,.157f,.158f,.005f,roll:roll);
                    s.Oval(Brass,x,y+.115f,-.066f,.009f,.009f,.008f,steps:10);
                }
                Album(s,-.061f,.768f,-.498f,-7);
                Jar(s,Patina,.592f,.768f,-.244f,.227f);
                for(int i=-1;i<=1;i++)
                    s.Rod(Honey,V(.592f,.961f,-.244f),V(.592f+.081f*i,1.134f,-.217f+.027f*i),.005f);
                Seat(s,t,.04f,-1.192f,180);
                s.Finish(t);
            }

            public static void Lounge(Transform t)
            {
                var s=new Shape();
                // Kilim sous la table. La frise s'arrête en retrait de la circulation.
                s.Box(Madder,0,.006f,.855f,3.786f,.012f,3.115f);
                for(int k=-1;k<=1;k+=2)
                {
                    s.Box(Rib,1.76f*k,.013f,.855f,.144f,.003f,3.004f);
                    s.Box(Rib,0,.013f,.855f+1.431f*k,3.37f,.003f,.144f);
                    for(int j=-10;j<=10;j++)
                        s.Box(Stitch,j*.159f,.016f,.855f+1.431f*k,.072f,.003f,.072f,yaw:45);
                    for(int j=-8;j<=8;j++)
                        s.Box(Stitch,1.76f*k,.016f,.855f+j*.159f,.072f,.003f,.072f,yaw:45);
                    s.Box(Hessian,0,.014f,.855f+1.302f*k,3.251f,.004f,.018f);
                    s.Box(Hessian,1.627f*k,.014f,.855f,.018f,.004f,2.62f);
                }

                // Le cuir s'éclaircit sur les bourrelets. Chaque place a ses deux coussins.
                s.Box(Heartwood,0,.151f,0,2.612f,.11f,.93f,.033f);
                s.Box(Hide,0,.267f,0,2.754f,.182f,.993f,.067f);
                s.Box(Hide,0,.59f,-.384f,2.642f,.756f,.22f,.107f,pitch:-4);
                for(int side=-1;side<=1;side+=2)
                {
                    float x=side*1.244f;
                    for(int k=-1;k<=1;k+=2)
                        s.Disc(Timber,x,.071f,k*.393f,.047f,.118f,.062f);
                    s.Box(Hide,x,.476f,.012f,.267f,.491f,1.008f,.097f);
                    s.Rod(Hide,V(x,.683f,-.336f),V(x,.683f,.48f),.146f);
                    s.Oval(Polished,x,.683f,.479f,.146f,.147f,.065f,steps:24);
                    s.Oval(Hide,x,.683f,.494f,.133f,.133f,.06f,steps:24);
                    for(int i=0;i<12;i++)
                        s.Oval(Brass,x+.11f*Cos(i*PI/6),.683f+.11f*Sin(i*PI/6),.529f,.008f,.008f,.008f,steps:8);
                    Solid(t,V(x,.631f,.045f),V(.282f,.396f,.967f));
                }
                for(int j=-1;j<=1;j++)
                {
                    float x=j*.743f;
                    s.Box(j==0?Polished:Hide,x,.416f,.113f,.737f,.194f,.821f,.091f);
                    s.Rod(Piping,V(x-.282f,.405f,.524f),V(x+.282f,.405f,.524f),.005f,sides:8);
                    s.Box(Hide,x,.722f,-.193f,.737f,.584f,.278f,.132f,pitch:-13);
                    for(int k=-1;k<=1;k+=2)
                        s.Oval(Piping,x+.136f*k,.738f,-.058f,.029f,.026f,.012f,pitch:-13);
                    for(int i=0;i<4;i++)
                        WearMark(s,Polished,x-.18f+.011f*i,.681f+.008f*i,-.503f-.0006f*i,.084f-.011f*i,.003f,.016f);
                }
                s.Box(Madder,-.843f,.729f,.136f,.437f,.449f,.189f,.09f,pitch:-20,yaw:-26,roll:13);
                s.Box(Ticking,.858f,.698f,.166f,.45f,.437f,.225f,.108f,pitch:-21,yaw:34,roll:-20);
                Solid(t,V(0,.262f,.003f),V(2.747f,.503f,1.023f));
                Solid(t,V(0,.749f,-.271f),V(2.634f,.485f,.485f));

                // Table basse en trois lames jointives et piètement en fer plat.
                for(int i=-1;i<=1;i++)
                    s.Box(i==0?TimberLight:Timber,0,.388f,1.65f+i*.253f,1.56f,.064f,.252f,.008f);
                for(int k=-1;k<=1;k+=2)
                {
                    s.Box(IronCast,.581f*k,.032f,1.65f,.061f,.04f,.622f,.007f);
                    for(int j=-1;j<=1;j+=2)
                        s.Box(IronCast,.581f*k,.202f,1.65f+.296f*j,.061f,.309f,.029f,.006f);
                }
                Solid(t,V(0,.216f,1.65f),V(1.56f,.408f,.76f));
                s.Box(Binding,.342f,.443f,1.687f,.362f,.046f,.274f,.006f,yaw:8);
                s.Box(Hessian,.331f,.484f,1.671f,.241f,.036f,.32f,.005f,yaw:-11);
                Jar(s,Chalk,-.416f,.42f,1.762f,.169f);
                s.At(-1.841f,.012f,-.05f);
                Lamp(s);
                Solid(t,V(-1.841f,.052f,-.05f),V(.39f,.08f,.39f));
                Solid(t,V(-1.841f,.67f,-.05f),V(.074f,1.18f,.074f));
                Solid(t,V(-1.841f,1.433f,-.05f),V(.415f,.351f,.415f));
                LightAt(t,V(-1.841f,1.372f,-.05f),0xFFE2BA,1.93f,3.84f);

                // Triptyque en marqueterie au sud, une même ligne de crête sous les trois cadres.
                s.At(0,1.744f,-2.8f,180);
                for(int panel=-1;panel<=1;panel++)
                {
                    float x=panel*.839f;
                    s.Box(Heartwood,x,0,-.032f,.763f,1.198f,.07f,.009f);
                    s.Box(Hessian,x,0,-.069f,.71f,1.151f,.011f);
                    s.Box(Stitch,x,0,-.077f,.562f,.964f,.009f);
                    if(panel==1)s.Rod(Bone,V(x+.063f,.256f,-.082f),V(x+.063f,.256f,-.089f),.116f,sides:40);
                    for(int j=0;j<3;j++)
                    for(int i=0;i<12;i++)
                    {
                        float z=-.089f-j*.006f;
                        Vector3 Peak(int k)
                        {
                            float u=x+.04683f*k-.281f;
                            return V(u,.074f-j*.155f+.073f*Sin(6*u+j)+.027f*Cos(11*u-j),z);
                        }
                        var a=Peak(i);var b=Peak(i+1);
                        s.Panel(j==0?TimberLight:j==1?Enamel:Hide,V(a.x,-.482f,z),a,b,V(b.x,-.482f,z));
                    }
                }
                s.Finish(t);
            }

            public static void Dining(Transform t)
            {
                var s=new Shape();
                s.Box(Heartwood,0,.668f,0,2.078f,.127f,.781f,.016f);
                for(int i=-2;i<=2;i++)
                    s.Box(i%2==0?TimberLight:Honey,0,.748f,i*.217f,2.38f,.077f,.216f,.007f);
                Solid(t,V(0,.393f,0),V(2.38f,.786f,1.084f));
                for(int k=-1;k<=1;k+=2)
                {
                    for(int j=-1;j<=1;j+=2)
                    {
                        s.Box(Timber,.978f*k,.343f,.357f*j,.112f,.686f,.112f,.015f);
                        Seat(s,t,.496f*k,j*.736f,j==1?0:180);
                    }
                    Seat(s,t,1.409f*k,0,k*90);
                }
                s.Box(Ticking,0,.791f,0,2.36f,.009f,.396f);
                for(int k=-1;k<=1;k+=2)
                {
                    s.Box(Madder,0,.797f,k*.158f,2.351f,.004f,.021f);
                    s.Box(Ticking,1.192f*k,.696f,0,.011f,.191f,.397f);
                }
                s.Disc(Enamel,0,.84f,0,.123f,.09f,.241f,48);
                s.Disc(Chalk,0,.889f,0,.241f,.009f,.239f,48);
                for(int i=0;i<7;i++)
                {
                    float a=i*PI/3,r=i==6?0:.127f;
                    s.Oval(i%3==0?Patina:Brass,r*Cos(a),.934f,r*Sin(a),.051f,.055f,.051f,steps:16);
                }

                // Suspension en tôle émaillée, intérieur opalin et jonc de laiton.
                s.Disc(IronCast,0,3.263f,0,.108f,.074f,.123f);
                s.Disc(Steel,0,2.828f,0,.009f,.81f);
                s.Disc(Brass,0,2.4f,0,.076f,.107f,.051f);
                s.Disc(Enamel,0,2.291f,0,.247f,.14f,.126f,56);
                s.Disc(Hide,0,2.115f,0,.457f,.213f,.247f,56);
                s.Disc(Brass,0,2.005f,0,.462f,.026f,.459f,56);
                s.Disc(Bulb,0,1.989f,0,.439f,.009f,sides:56);
                s.Oval(Bulb,0,1.967f,0,.126f,.091f,.126f,steps:32);
                LightAt(t,V(0,1.911f,0),0xFFE2BA,3.83f,5.4f);

                s.At(0,0,-2.98f,180);
                s.Box(Heartwood,0,.429f,-.237f,2.75f,.858f,.474f,.014f);
                s.Box(Honey,0,.888f,-.262f,2.8f,.06f,.524f,.013f);
                for(int k=-1;k<=1;k+=2)Doors(s,k*.677f,-.486f,1.34f,.743f);
                Solid(t,V(0,.459f,-2.717f),V(2.8f,.918f,.526f));
                Jar(s,Chalk,-.991f,.918f,-.26f,.539f);
                Jar(s,Patina,-.683f,.918f,-.317f,.267f);
                Plant(s,.924f,.918f,-.224f,.713f,Enamel);
                for(int i=0;i<5;i++)s.Disc(Chalk,.387f,.928f+i*.021f,-.256f,.106f,.022f,.16f,40);
                for(int k=-1;k<=1;k++)
                {
                    float x=k*.492f,y=k==0?1.97f:1.744f,r=k==0?.259f:.181f;
                    s.Rod(Chalk,V(x,y,.071f),V(x,y,-.044f),r*.68f,r,48);
                    s.Rod(Enamel,V(x,y,-.044f),V(x,y,-.049f),r*.869f,sides:48);
                    s.Rod(Chalk,V(x,y,-.049f),V(x,y,-.052f),r*.784f,sides:48);
                    for(int i=0;i<8;i++)
                    {
                        float a=i*PI/4;
                        s.Oval(Enamel,x+.391f*r*Cos(a),y+.391f*r*Sin(a),-.052f,
                            .293f*r,.073f*r,.004f,roll:i*45,steps:12);
                    }
                }
                s.Finish(t);
            }
        }
    }
}
