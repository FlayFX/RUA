using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // La traversée à z=6,80 et le retour
        // à gauche vers l'escalier restent dégagés, même au dos du canapé.
        static void FurnishLoftCanal(Transform parent)
        {
            LoftCanal.Lounge(Child(parent,"Séjour · cuir et chêne",V(3.65f,0,3.45f)));
            LoftCanal.Records(Child(parent,"Coin vinyles",V(3.65f,0,.5f)));
            LoftCanal.Workshop(Child(parent,"Établi sous verrière",V(-3.92f,0,.5f),180));
            LoftCanal.Kitchen(Child(parent,"Cuisine · retour sur cour",V(9.45f,0,17.41f)));
            LoftCanal.Island(Child(parent,"Comptoir et tabourets",V(3.5f,0,8.14f)));
            LoftCanal.Storage(Child(parent,"Réserve du toit",V(-2.58f,0,10.18f)));
        }

        static class LoftCanal
        {
            const int Hide=Limewash|0xB36A39, Fold=Limewash|0x90502F, Buff=Limewash|0xC8834C;
            const int Lamp=Glow|0xFFFADE;

            internal static void Lounge(Transform t)
            {
                var s=new Shape();
                // Kilim ras. Les franges débordent des deux lisières courtes.
                s.Box(Binding,0,.005f,.16f,3.33f,.01f,2.35f);
                s.Box(Madder,0,.011f,.16f,3.19f,.003f,2.21f);
                s.Box(Rib,0,.013f,.16f,3.02f,.002f,2.04f);
                for(int k=-1;k<=1;k+=2)
                {
                    for(int j=-28;j<=28;j++)
                        s.Box(Hessian,k*1.69f,.004f,.16f+j*.041f,.067f,.005f,.014f,yaw:8*Sin(j));
                    for(int j=-12;j<=12;j++)
                    {
                        float x=j*.118f,z=.16f+k*1.064f;
                        s.Box(Hessian,x,.013f,z,.06f,.002f,.06f,yaw:45);
                    }
                    for(int j=-2;j<=2;j++)
                    {
                        float x=1.16f*k,z=.16f+j*.37f;
                        s.Box(Madder,x,.015f,z,.245f,.002f,.245f,yaw:45);
                        s.Box(Hessian,x,.017f,z,.14f,.002f,.14f,yaw:45);
                        s.Box(Binding,x,.019f,z,.105f,.002f,.105f,yaw:45);
                    }
                }

                // Caisse basse, pieds effilés, trois coussins avec bourrelet et
                // usure sur les arêtes que frottent les mains et les genoux.
                const float back=1.49f;
                s.At(0,0,back);
                s.Box(Fold,0,.217f,0,2.88f,.21f,.996f,.064f);
                s.Box(Heartwood,0,.12f,0,2.77f,.062f,.89f,.009f);
                s.Box(Fold,0,.589f,.411f,2.86f,.674f,.18f,.079f);
                Solid(t,V(0,.248f,back),V(2.88f,.496f,1));
                Solid(t,V(0,.72f,back+.337f),V(2.86f,.47f,.33f));
                for(int side=-1;side<=1;side+=2)
                {
                    float x=1.322f*side;
                    for(int end=-1;end<=1;end+=2)
                        s.Disc(Heartwood,x,.055f,.39f*end,.032f,.11f,.048f);
                    s.Box(Hide,x,.451f,-.063f,.235f,.552f,.909f,.096f);
                    s.Box(Buff,x,.676f,-.064f,.231f,.124f,.87f,.059f);
                    Solid(t,V(x,.607f,back-.065f),V(.236f,.26f,.91f));
                    for(int i=-2;i<=2;i++)
                        s.Rod(0xAF8453,V(x,.43f+i*.063f,-.512f),V(x,.43f+i*.063f,-.521f),.009f);
                }
                for(int j=-1;j<=1;j++)
                {
                    float x=j*.796f;
                    s.Box(j==0?Buff:Hide,x,.404f,-.116f,.791f,.205f,.787f,.093f);
                    s.Box(Hide,x,.721f,.216f,.795f,.555f,.241f,.111f,pitch:11);
                    s.Rod(Fold,V(x-.306f,.41f,-.51f),V(x+.306f,.41f,-.51f),.005f);
                    for(int k=-1;k<=1;k+=2)
                    {
                        s.Rod(Fold,V(x+k*.19f,.745f,.101f),V(x+k*.19f,.745f,.09f),.018f,.014f);
                        s.Rod(Buff,V(x+k*.19f,.745f,.091f),V(x+k*.19f,.745f,.087f),.01f);
                    }
                    for(int i=0;i<5;i++)
                        WearMark(s,i==1?Fold:Buff,x+.17f*Sin(i*8+j),.38f+.004f*i,-.5098f,
                            .024f+.041f*Abs(Cos(i+j)),.003f,.004f);
                }
                s.Box(Binding,-.891f,.723f,-.071f,.519f,.49f,.209f,.101f,15,23,-11);
                s.Box(Hessian,.937f,.684f,-.093f,.463f,.42f,.18f,.088f,19,-19,8);

                const float table=-.15f;
                s.At(0,0,table);
                Trestle(s,1.35f,.73f,.39f,.015f);
                Solid(t,V(0,.195f,table),V(1.35f,.39f,.73f));
                // Deux albums sur la table, l'un ouvert sur un tirage pleine page.
                s.Box(Binding,.19f,.407f,.03f,.334f,.034f,.29f,.004f,yaw:8);
                s.Box(Chalk,.19f,.409f,.03f,.332f,.023f,.293f,yaw:8);
                s.At(.13f,.424f,table+.013f,-11);
                s.Box(Fold,0,.005f,0,.47f,.01f,.274f);
                for(int k=-1;k<=1;k+=2)
                {
                    s.Box(Chalk,.115f*k,.015f,0,.226f,.022f,.267f,.005f,roll:-k*2);
                    s.Box(k<0?Enamel:Zinc,.115f*k,.027f,0,.186f,.002f,.181f,roll:-k*2);
                }
                s.At(-.38f,.39f,table-.08f,56);
                s.Disc(Enamel,0,.048f,0,.041f,.096f,.051f,32);
                s.Disc(Chalk,0,.096f,0,.052f,.005f,sides:32);
                s.Disc(0x35292C,0,.099f,0,.046f,.003f,sides:32);
                Vector3 Loop(int i)=>V(.043f+.035f*Sin(i*PI/16),.051f+.027f*Cos(i*PI/16),0);
                for(int i=0;i<16;i++)
                    s.Rod(Enamel,Loop(i),Loop(i+1),.006f,sides:8);

                // Gamelle d'atelier suspendue à la dalle, bord roulé et douille laiton.
                s.At();
                s.Disc(Soot,0,3.272f,0,.105f,.056f,.118f,40);
                s.Disc(Charcoal,0,2.961f,0,.009f,.58f);
                s.Disc(0xAF8453,0,2.618f,0,.058f,.134f,.044f,36);
                s.Disc(Steel,0,2.531f,0,.138f,.119f,.088f,48);
                s.Disc(Enamel,0,2.376f,0,.393f,.204f,.129f,64);
                s.Disc(IronCast,0,2.273f,0,.401f,.024f,sides:64);
                s.Disc(Lamp,0,2.258f,0,.375f,.012f,sides:64);
                s.Oval(Lamp,0,2.245f,0,.084f,.082f,.084f,steps:32);
                LightAt(t,V(0,2.12f,0),0xFFD1A0,5.4f,5.55f);
                s.Finish(t);
            }

            static void Trestle(Shape s,float width,float depth,float height,float floor=0)
            {
                float leg=height-floor-.066f;
                for(int side=-1;side<=1;side+=2)
                {
                    float x=(width*.5f-.135f)*side;
                    for(int k=-1;k<=1;k+=2)
                    {
                        s.Box(IronCast,x,floor+.5f*leg,(depth*.5f-.082f)*k,.056f,leg,.046f,.006f);
                        s.Box(Soot,x,floor+.021f+(k+1)*.5f*(leg-.042f),0,.061f,.042f,depth-.12f);
                    }
                }
                s.Box(Steel,0,height-.11f,0,width-.232f,.071f,.051f);
                for(int k=-1;k<=1;k++)
                {
                    float z=k*depth/3;
                    s.Box(k==0?TimberLight:Honey,0,height-.034f,z,width,.068f,depth/3-.003f,.006f);
                    for(int side=-1;side<=1;side+=2)
                        s.Disc(IronCast,side*(width*.5f-.135f),height,z,.009f,.002f,sides:12);
                }
            }

            internal static void Records(Transform t)
            {
                var s=new Shape();
                Brick(s,0,0,3.23f);
                // Bas-relief du canal. Une passerelle ajourée traverse le soleil
                // en laiton, les reflets sont incrustés dans le panneau de bois.
                s.At(0,1.79f,.116f);
                s.Box(Heartwood,0,0,0,2.04f,1.16f,.082f,.013f);
                s.Box(Chalk,0,0,.041f,1.975f,1.09f,.01f);
                s.Box(Enamel,0,0,.047f,1.82f,.948f,.008f);
                s.Rod(Brass,V(.341f,.146f,.05f),V(.341f,.146f,.068f),.243f,sides:56);
                for(int j=0;j<13;j++)
                {
                    float x=-.84f+j*.14f,h=.157f+.133f*Sin(j*1.62f+1.5f);
                    s.Box(Zinc,x,-.134f+h*.5f,.077f,.139f,h+.012f,.019f);
                    s.Box(IronCast,x,-.097f+h,.084f,.026f,.102f,.014f);
                    s.Box(Zinc,x,-.138f,.093f,.126f,.043f,.01f);
                }
                for(int k=-1;k<=1;k+=2)
                    s.Box(Soot,k*.49f,.054f,.102f,.04f,.439f,.014f);
                s.Box(Soot,0,-.061f,.107f,1.82f,.046f,.021f);
                for(int j=0;j<26;j++)
                {
                    float x=-.91f+j*.07f;
                    float Rise(float u)=>.049f+.192f*Pow(Sin(u*PI),2);
                    s.Rod(Soot,V(x,Rise(x),.109f),V(x+.07f,Rise(x+.07f),.109f),.007f,sides:8);
                    if(j%2!=0)
                        s.Box(Soot,x,(Rise(x)-.05f)/2,.109f,.009f,Rise(x)+.05f,.008f);
                    s.Box(j%3==0?Brass:Tin,.34f+.114f*Sin(5*j),-.179f-j*.01f,.059f,
                        .022f+.165f*Abs(Cos(j)),.006f,.013f);
                }
                s.At(0,0,.408f);
                Trestle(s,1.695f,.479f,.634f);
                s.Box(Heartwood,0,.168f,0,1.421f,.043f,.447f);
                for(int i=0;i<42;i++)
                {
                    int tone=i%7==1?Madder:i%3==2?Chalk:i%5==0?Enamel:Binding;
                    float x=-.615f+i*.015f;
                    s.Box(tone,x,.35f,.045f,.013f,.321f,.327f);
                    s.Box(Tin,x,.42f,.21f,.009f,.054f,.004f);
                }
                s.Box(Soot,.338f,.262f,.02f,.5f,.145f,.38f,.012f);
                s.Box(Tin,.338f,.262f,.216f,.493f,.132f,.018f,.005f);
                for(int i=0;i<5;i++)
                {
                    float x=.152f+i*.088f;
                    s.Rod(Steel,V(x,.26f,.224f),V(x,.26f,.248f),i==4?.049f:.019f);
                }
                s.Box(Heartwood,-.18f,.673f,0,.54f,.078f,.414f,.009f);
                s.Disc(Tin,-.238f,.719f,0,.167f,.018f,sides:48);
                s.Disc(Soot,-.238f,.732f,0,.163f,.009f,sides:48);
                s.Disc(Clay,-.238f,.737f,0,.054f,.003f);
                s.Disc(WornSteel,-.238f,.743f,0,.005f,.012f);
                s.Disc(Zinc,.02f,.74f,-.113f,.027f,.059f);
                s.Rod(WornSteel,V(.02f,.765f,-.113f),V(-.135f,.755f,.068f),.006f);
                s.Box(Steel,-.135f,.747f,.068f,.017f,.02f,.032f,yaw:-41);
                for(int side=-1;side<=1;side+=2)
                {
                    s.At(1.17f*side,0,.43f,180+side*9);
                    Speaker(s);
                    Solid(t,V(1.17f*side,.43f,.43f),V(.61f,.86f,.51f));
                }
                Solid(t,V(0,.318f,.408f),V(1.695f,.636f,.48f));
                s.Finish(t);
            }

            // La brique forme deux dosserets à joints croisés, à l'écart des baies.
            static void Brick(Shape s,float center,float z,float width,float yaw=0)
            {
                s.At(center,0,z,yaw);
                s.Box(Undercoat,0,1.55f,.032f,width,3.1f,.064f);
                int[] clay={Rust,Oxide,CotRust,Oxide,Rust,Rock|0x685145};
                const float unit=.271f;
                for(int row=0;row<31;row++)
                for(int j=0;j*unit<width+.13f;j++)
                {
                    float a=unit*(j-.5f*(row%2));
                    float l=Max(0,a),r=Min(width,a+unit);
                    if(r-l<=.01f)continue;
                    int n=(j*43+row*17+j*row*13)%clay.Length;
                    s.Box(clay[n],(l+r-width)*.5f,row*.1f+.05f,.069f,r-l-.009f,.09f,.024f+.002f*n);
                }
                s.At();
            }

            internal static void Workshop(Transform t)
            {
                var s=new Shape();
                const float screen=-1.7f;
                // La tôle du bas va jusqu'à la tablette en bois. Les deux faces
                // vitrées partagent le même matériau que les baies du quartier.
                s.Box(Enamel,screen,.495f,-1.45f,.044f,.99f,2.8f);
                for(int i=0;i<=5;i++)
                {
                    float z=-.05f-.56f*i;
                    s.Box(Soot,screen,1.65f,z,.087f,3.3f,i%5==0?.081f:.037f);
                    for(int k=0;k<=3;k++)
                        s.Rod(Tin,V(screen-.04f,.13f+k*.244f,z),V(screen-.048f,.13f+k*.244f,z),.009f);
                }
                foreach(float y in new[]{.054f,1f,2.51f,3.25f})
                    s.Box(IronCast,screen,y,-1.45f,.082f,.078f,2.87f);
                s.Box(TimberLight,screen,1.048f,-1.45f,.143f,.042f,2.88f,.006f);
                Solid(t,V(screen,1.65f,-1.45f),V(.092f,3.3f,2.88f));
                if(assets.glass)
                {
                    var glass=new Shape();
                    glass.Box(Pearl,screen,2.15f,-1.45f,.008f,2.2f,2.8f);
                    var pane=Child(t,"Verrière d'atelier");
                    glass.Finish(pane);
                    var renderer=pane.GetComponent<MeshRenderer>();
                    renderer.sharedMaterial=assets.glass;
                    renderer.shadowCastingMode=ShadowCastingMode.Off;
                }
                s.At(0,0,-.494f);
                Trestle(s,2.74f,.768f,.918f);
                Solid(t,V(0,.459f,-.494f),V(2.74f,.918f,.768f));
                s.Box(Zinc,.747f,.424f,0,.787f,.848f,.664f,.009f);
                for(int i=0;i<5;i++)
                {
                    float y=.154f+i*.151f;
                    s.Box(Fold,.747f,y,-.344f,.753f,.141f,.03f,.008f);
                    s.Box(IronCast,.747f,y+.026f,-.38f,.44f,.026f,.051f,.005f);
                    EnamelWear(s,.747f,y,-.36f,.753f,.141f,270+i);
                }
                // Clés à œil de tailles décroissantes et maillet de menuisier.
                s.Box(Timber,0,1.61f,.415f,2.68f,1.056f,.159f);
                for(int i=0;i<9;i++)
                {
                    float x=-.11f+i*.14f,h=.352f-.018f*i;
                    s.Rod(Soot,V(x,1.906f,.344f),V(x,1.906f,.251f),.014f);
                    s.Box(Tin,x,1.88f-h/2,.294f,.034f,h,.019f,.008f);
                    for(int end=-1;end<=1;end+=2)
                    {
                        float y=1.88f+(end-1)*h/2;
                        s.Rod(WornSteel,V(x,y,.31f),V(x,y,.282f),.052f-i*.002f);
                        s.Rod(Timber,V(x,y,.282f),V(x,y,.278f),.028f-i*.001f,sides:6);
                    }
                }
                s.Box(IronCast,-.74f,1.77f,.302f,.44f,.058f,.093f);
                s.Box(Honey,-.74f,1.597f,.224f,.045f,.545f,.047f,.015f);
                s.Box(Heartwood,-.74f,1.838f,.224f,.26f,.123f,.112f,.019f);
                s.At(-.93f,.918f,-.58f,11);
                Crate(s);
                Sconce(s,t,0,2.25f,0);
                s.Finish(t);
            }

            static void Sconce(Shape s,Transform t,float x,float y,float z)
            {
                s.At(x,y,z);
                for(int side=-1;side<=1;side+=2)
                    s.Box(Steel,.409f*side,0,-.122f,.043f,.054f,.267f);
                s.Box(IronCast,0,0,-.261f,1.21f,.092f,.167f,.015f);
                s.Rod(Lamp,V(-.546f,-.053f,-.27f),V(.546f,-.053f,-.27f),.026f);
                LightAt(t,V(x,y-.173f,z-.612f),0xFFE6BC,2.65f,3.56f);
                s.At();
            }

            internal static void Kitchen(Transform t)
            {
                // Le groupe est calé sur le repère du bloc évier/four pour garder
                // le vrai évidement de la cuve et les raccords de la robinetterie.
                var s=new Shape();
                Brick(s,-5.9f,-6.91f,3.97f,180);
                s.Box(Charcoal,-7.395f,.891f,-7.334f,.616f,1.782f,.588f,.029f);
                s.Box(Enamel,-7.395f,1.45f,-7.639f,.603f,.615f,.05f,.022f);
                s.Box(Enamel,-7.395f,.598f,-7.639f,.603f,1.064f,.05f,.022f);
                s.Box(Zinc,-7.592f,1.108f,-7.686f,.054f,.476f,.053f,.013f);
                s.Box(Chalk,-7.324f,1.439f,-7.669f,.125f,.157f,.005f,roll:-9);
                s.Oval(Clay,-7.329f,1.5f,-7.68f,.019f,.019f,.017f);
                Solid(t,V(-7.395f,.89f,-7.36f),V(.62f,1.78f,.66f));
                Solid(t,V(-5.745f,.45f,-7.36f),V(2.65f,.9f,.66f));
                Paillasse(s);
                EvierStudio(s);
                Cuisiniere(s);
                s.Box(Timber,-5.077f,1.794f,-7.146f,1.266f,.061f,.28f,.009f);
                for(int side=-1;side<=1;side+=2)
                {
                    float x=-5.077f+side*.56f;
                    s.Box(Soot,x,1.656f,-7.03f,.041f,.291f,.04f);
                    s.Rod(IronCast,V(x,1.53f,-7.03f),V(x,1.766f,-7.244f),.013f);
                }
                CafeStudio(s);
                UtilityKitchen(s);
                for(int j=0;j<5;j++)
                    s.Disc(j%2==0?Chalk:Enamel,-4.731f,1.839f+j*.026f,-7.15f,.076f,.029f,.123f,36);
                Sconce(s,t,-6.294f,2.146f,-7.007f);
                s.Finish(t);
            }

            internal static void Island(Transform t)
            {
                var s=new Shape();
                Trestle(s,2.22f,.71f,.936f);
                Solid(t,V(0,.468f,0),V(2.22f,.936f,.71f));
                for(int side=-1;side<=1;side+=2)
                {
                    float x=1.428f*side;
                    s.At(x,0,0);
                    s.Disc(IronCast,0,.571f,0,.114f,.092f,.159f,36);
                    s.Disc(Timber,0,.618f,0,.199f,.058f,.205f,40);
                    s.Disc(Honey,0,.651f,0,.206f,.019f,.195f,40);
                    for(int i=0;i<4;i++)
                    {
                        var r=R(0,45+90*i,0);
                        s.Rod(Steel,r*V(.222f,0,0),r*V(.12f,.582f,0),.017f,.022f);
                        s.Rod(Zinc,r*V(.196f,.157f,0),r*V(0,.157f,-.196f),.013f);
                    }
                    Solid(t,V(x,.33f,0),V(.421f,.66f,.421f));
                }
                // Coupe émaillée, fond creusé jusqu'à la première rangée de fruits.
                s.At(.485f,.936f,.017f);
                s.Disc(Enamel,0,.024f,0,.093f,.048f,.133f,40);
                const int n=48;
                Vector3 Point(int i,float r,float y)=>V(Cos(i*2*PI/n)*r,y,Sin(i*2*PI/n)*r);
                for(int i=0;i<n;i++)
                {
                    var a=Point(i,.73f,-.684f);
                    var b=Point(i+1,.73f,-.684f);
                    s.SmoothPanel(Enamel,Point(i,.133f,.048f),Point(i,.202f,.12f),Point(i+1,.202f,.12f),
                        Point(i+1,.133f,.048f),a,a,b,b);
                    s.SmoothPanel(Chalk,Point(i,.202f,.12f),Point(i,.118f,.048f),Point(i+1,.118f,.048f),
                        Point(i+1,.202f,.12f),-a,-a,-b,-b);
                }
                for(int i=0;i<=6;i++)
                {
                    var p=Point(i*8,i==6?0:.096f,i==6?.169f:.096f);
                    s.Oval(i%3==0?0x7BA554:0xEDA54A,p.x,p.y,p.z,.051f,.048f,.051f,steps:20);
                    s.Rod(Heartwood,p+Vector3.up*.045f,p+V(.007f,.061f,0),.003f);
                }
                s.Finish(t);
            }

            internal static void Storage(Transform t)
            {
                var s=new Shape();
                Rack(s);
                Solid(t,V(0,.9f,0),V(1.404f,1.8f,.56f));
                for(int i=0;i<3;i++)
                {
                    s.At(i==1?.3f:-.31f,ShelfY[i],0,i*5-4);
                    Crate(s);
                }
                s.At();
                for(int j=0;j<3;j++)
                    s.Box(j==1?Madder:Ticking,-.311f,.751f+.099f*j,0,.461f,.103f,.368f,.048f,yaw:j*5);
                for(int j=0;j<3;j++)
                {
                    float x=.112f+j*.193f;
                    s.Disc(j==1?Enamel:Chalk,x,1.338f,0,.087f,.236f);
                    s.Disc(Tin,x,1.46f,0,.092f,.014f);
                    s.Disc(Undercoat,x,1.261f,0,.089f,.01f);
                    s.Box(Soot,x,1.355f,-.086f,.066f,.043f,.008f);
                }
                s.Finish(t);
            }
        }
    }
}
