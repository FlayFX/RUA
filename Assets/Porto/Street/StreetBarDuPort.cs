using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Les coordonnées du bistrot sont locales à sa façade. Le chenal central
        // reste libre du pas de la porte jusqu'aux tabourets du comptoir.
        void PortBistro(CityPlan.Lot lot)
        {
            const int blue=0x194a66, navy=0x172e3b, enamel=0x286880, sail=0xf4e5bf,
                pine=0x875036, oak=0xa66e42, walnut=0x4b2e24, copper=0xba6040,
                ochre=0xdf9839, gold=0xdba857, red=0xad3e33, opal=0xffde9d, iron=0x242c31;
            float w=lot.w,d=lot.d,half=w*.5f;
            void Wall(float x,float y,float z,float sx,float sy,float sz,int paint)
            {
                B(x,y,z,sx,sy,sz,paint);
                Solid(x,y,z,sx,sy,sz);
            }
            Wall(0,0,d/2,w,.072f,d,walnut);
            // Pont de lames à joints décalés, bordé de deux filets de laiton.
            for(int i=0;i<64;i++)
            {
                float x=-half+i*.25f;
                int j=0;
                for(float z=0;z<d;)
                {
                    float end=Min(d,z+(j==0?1.2f+(i*13%7)*.39f:3.5f));
                    Quad(V(x,.04f,z),V(x,.04f,end-.006f),V(x+.245f,.04f,end-.006f),V(x+.245f,.04f,z),
                        Tone(pine,.79f+((i*11+j*5)%9)*.029f));
                    z=end;j++;
                }
            }
            Wall(0,3.47f,d/2,w,.22f,d,0xd9b582);
            Wall(0,1.69f,d-.12f,w,3.38f,.24f,blue);
            Wall(0,3.01f,.04f,w,1.16f,.391f,blue);
            B(0,3.05f,-.166f,w-.15f,.76f,.078f,navy);
            B(0,2.491f,-.039f,w,.115f,.416f,pine);
            foreach(float y in new[]{2.683f,3.426f})B(0,y,-.207f,w,.033f,.037f,gold,Metal);
            B(0,.048f,.22f,2.4f,.018f,.44f,gold,Metal);
            B(0,.053f,.914f,2.05f,.021f,.936f,navy);
            for(int i=-5;i<=5;i++)B(0,.068f,.916f+i*.072f,1.956f,.01f,.021f,0x775438);
            for(int i=0;i<5;i++)
            {
                float z=1.55f+2.08f*i;
                B(0,3.241f,z,w-.4f,.251f,.193f,walnut);
                B(0,3.13f,z,w-.4f,.058f,.222f,pine);
            }
            for(int s=-1;s<=1;s+=2)
            {
                // Vitrines d'atelier et deux stores rayés, sans empiéter sur l'enseigne.
                float u=s*4.6f;
                Solid(u,1.22f,.025f,6.8f,2.44f,.31f);
                B(u,.331f,.052f,6.8f,.662f,.25f,enamel);
                B(u,.598f,.016f,6.8f,.093f,.366f,oak);
                B(u,.096f,.037f,6.8f,.176f,.303f,navy);
                B(u,2.001f,.03f,6.8f,.066f,.205f,blue);
                for(int i=0;i<=4;i++)
                {
                    float x=s*(1.31f+1.635f*i);
                    B(x,1.23f,.035f,i%4==0?.22f:.082f,2.47f,.315f,blue);
                    B(x,1.23f,-.131f,.027f,2.4f,.021f,gold,Metal);
                    if(i==4)continue;
                    B(x+s*.817f,.35f,-.083f,1.338f,.294f,.035f,blue);
                }
                if(shopGlass)
                {
                    var a=V(u-3.19f,.64f,.04f);var b=V(u-3.19f,2.45f,.04f);
                    var c=V(u+3.19f,2.45f,.04f);var e=V(u+3.19f,.64f,.04f);
                    Quad(a,b,c,e,sail,FinishType.StoreGlass);
                    Quad(e,c,b,a,sail,FinishType.StoreGlass);
                }
                for(int i=0;i<17;i++)
                {
                    float x=u-3.23f+i*.38f;
                    int tint=(i&1)==0?enamel:sail;
                    var a=V(x,2.649f,-.18f); var b=V(x+.38f,2.649f,-.18f);
                    var c=V(x+.38f,2.36f,-1.292f);var e=V(x,2.36f,-1.292f);
                    Quad(e,a,b,c,tint); Quad(c,b,a,e,Tone(tint,.71f));
                    B(x+.19f,2.29f,-1.29f,.38f,.14f,.033f,tint);
                }
                for(int k=-1;k<=1;k+=2)
                    Tube(V(u+3*k,2.13f,-.09f),V(u+3*k,2.36f,-1.272f),.019f,.019f,iron,Metal);
                // Deux petites ancres dorées encadrent le nom de l'établissement.
                Vector3 Mark(float x,float y)=>V(s*3.604f+x,3.067f+y,-.224f);
                Tube(Mark(0,.162f),Mark(0,-.29f),.025f,.021f,gold,Metal);
                Tube(Mark(-.143f,.08f),Mark(.143f,.08f),.023f,.023f,gold,Metal);
                for(int k=0;k<16;k++)
                {
                    float a=PI*k/8,b=PI*(k+1)/8;
                    Tube(Mark(.068f*Cos(a),.201f+.068f*Sin(a)),
                         Mark(.068f*Cos(b),.201f+.068f*Sin(b)),.016f,.016f,gold,Metal,8,false);
                }
                for(int k=-1;k<=1;k+=2)
                {
                    Tube(Mark(0,-.254f),Mark(k*.19f,-.176f),.025f,.021f,gold,Metal);
                    Tube(Mark(k*.19f,-.176f),Mark(k*.25f,-.056f),.021f,.041f,gold,Metal);
                }
                B(s*2.375f,.045f,4.036f,.032f,.008f,7.87f,gold,Metal);
                // Lambris, assises fixées au mur et hublots en bronze.
                Wall(s*(half-.116f),1.69f,d/2,.232f,3.38f,d,0xe1c99b);
                B(s*7.733f,.608f,5.465f,.112f,1.212f,10.61f,blue);
                B(s*7.69f,1.23f,5.465f,.16f,.082f,10.61f,oak);
                for(int i=0;i<3;i++)
                {
                    float z=1.982f+i*2.036f;
                    float x=s*7.669f;
                    Tube(V(x,2.144f,z),V(x-s*.122f,2.144f,z),.494f,.456f,gold,Metal,32);
                    Tube(V(x-s*.115f,2.144f,z),V(x-s*.135f,2.144f,z),.382f,.362f,navy,Gloss,32);
                    Tube(V(x-s*.134f,2.144f,z),V(x-s*.148f,2.144f,z),.331f,.331f,enamel,Gloss,32);
                    for(int j=0;j<8;j++)
                    {
                        float theta=j*PI/4;
                        Oval(V(x-s*.122f,2.144f+.418f*Cos(theta),z+.418f*Sin(theta)),Vector3.one*.022f,walnut,Metal,8);
                    }
                    // Chaque carré a deux bancs qui s'arrêtent au bord du plateau.
                    for(int k=-1;k<=1;k+=2)
                    {
                        B(6.64f*s,.247f,z+k*.691f,2.074f,.408f,.498f,walnut);
                        B(6.64f*s,.495f,z+k*.691f,2.077f,.11f,.502f,red);
                        B(6.64f*s,.72f,z+k*.89f,2.077f,.6f,.108f,pine);
                        B(6.64f*s,.777f,z+k*.818f,2.037f,.41f,.081f,red);
                        B(6.64f*s,1.021f,z+k*.89f,2.122f,.045f,.131f,oak);
                    }
                    Solid(6.65f*s,.522f,z,2.16f,.975f,1.924f);
                    Shaft(6.622f*s,.045f,z,.094f,.319f,.14f,iron,Metal,20);
                    Shaft(6.622f*s,.129f,z,.637f,.075f,.062f,iron,Metal);
                    B(6.62f*s,.787f,z,1.86f,.082f,.858f,oak);
                    B(6.62f*s,.829f,z,1.818f,.02f,.816f,0xb48b59);
                    Shaft(s*7.207f,.842f,z,.18f,.057f,.064f,sail,Clay);
                    B(s*7.207f,.965f,z,.053f,.199f,.167f,ochre);
                    if(i==1)
                        for(int j=0;j<4;j++)
                        {
                            float px=s*(6.187f+.102f*j);
                            B(px,.844f,z,.084f,.009f,.126f,sail);
                            B(px,.85f,z,.024f,.005f,.033f,j<2?red:navy);
                        }
                }
                // Meuble étroit en bout de banquette, sans interstice jouable.
                Wall(s*6.649f,.601f,7.387f,2.156f,1.121f,.647f,pine);
                B(s*6.65f,1.186f,7.387f,2.18f,.055f,.648f,walnut);
                B(s*6.076f,3.215f,5.44f,.248f,.31f,10.59f,walnut);
                for(int k=0;k<2;k++)Pendant(s*5.751f,1.955f+4.141f*k);
                owner.Lights.Lantern(group.TransformPoint(V(s*5.76f,2.18f,2)));
                owner.Lights.Showcase(group.TransformPoint(V(s*1.972f,3.028f,5.862f)),group.forward*.826f,false);
            }
            void Pendant(float x,float z)
            {
                Shaft(x,2.638f,z,.752f,.011f,.011f,iron,Metal);
                Shaft(x,2.592f,z,.131f,.075f,.061f,gold,Metal);
                Shaft(x,2.454f,z,.172f,.277f,.097f,enamel,Gloss,24);
                Shaft(x,2.434f,z,.041f,.281f,.283f,gold,Metal,24);
                Oval(V(x,2.432f,z),V(.172f,.128f,.172f),opal,Glow,16);
            }

            // Le zinc de cuivre ferme l'arrière-boutique. Plinthes et repose-pieds
            // filent jusqu'aux retours, le milieu reste accessible sans tabouret.
            const float front=7.70f;
            Solid(0,1.72f,(d+front)*.5f,w-.4f,3.44f,d-front);
            B(0,.534f,8.176f,15.41f,.982f,.704f,walnut);
            for(int i=-6;i<=6;i++)
            {
                float x=i*1.18f;
                B(x,.59f,7.819f,1.121f,.764f,.073f,pine);
                B(x,.59f,7.784f,1.042f,.680f,.027f,walnut);
                B(x,.59f,7.757f,.965f,.587f,.056f,pine);
                if(i%2==0)Tube(V(x,.205f,7.839f),V(x,.245f,7.527f),.025f,.025f,gold,Metal);
            }
            Tube(V(-7.59f,.245f,7.53f),V(7.59f,.245f,7.53f),.034f,.034f,gold,Metal,14);
            B(0,1.023f,8.129f,15.388f,.117f,.856f,copper,Metal);
            Tube(V(-7.676f,1.032f,7.70f),V(7.676f,1.032f,7.70f),.049f,.049f,oak,Gloss,18);
            B(0,1.085f,8.128f,15.392f,.029f,.849f,0xd09160,Metal);
            B(0,.971f,7.746f,15.26f,.016f,.035f,opal,Glow);
            B(0,.551f,10.37f,15.361f,1.019f,.774f,walnut);
            B(0,1.07f,10.34f,15.366f,.072f,.839f,oak);
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<3;j++)
                {
                    float x=s*(1.65f+j);
                    Solid(x,.454f,7.20f,.463f,.824f,.462f);
                    Shaft(x,.04f,7.2f,.08f,.233f,.119f,iron,Metal,20);
                    Shaft(x,.12f,7.2f,.59f,.057f,.042f,gold,Metal,14);
                    Shaft(x,.71f,7.2f,.064f,.184f,.227f,walnut,Gloss,24);
                    Shaft(x,.774f,7.2f,.081f,.226f,.212f,red,Gloss,24);
                    Shaft(x,.855f,7.2f,.017f,.212f,.183f,red,Gloss,24);
                    Shaft(x,.259f,7.2f,.027f,.162f,.154f,iron,Metal,18);
                }
                foreach(float x in new[]{2.181f,5.615f})
                {
                    Pendant(s*x,8.11f);
                    owner.Lights.Lantern(group.TransformPoint(V(s*x,2.298f,8.097f)));
                }
                float bay=s*4.222f;
                B(bay,2.177f,10.67f,3.167f,2.126f,.168f,navy);
                for(int k=-1;k<=1;k+=2)
                    B(bay+k*1.558f,2.139f,10.41f,.097f,2.103f,.499f,oak);
                B(bay,3.097f,10.34f,3.281f,.18f,.752f,pine);
                for(int i=0;i<3;i++)
                {
                    float y=1.321f+i*.588f;
                    B(bay,y,10.357f,3.144f,.058f,.385f,oak);
                    B(bay,y-.032f,10.19f,3.029f,.025f,.048f,opal,Glow);
                    for(int j=0;j<8;j++)
                    {
                        int key=(j*7+i*3+(s+1)*2)%11;
                        if(key==8)continue;
                        float x=bay+(j-3.5f)*.344f,z=10.328f,b=y+.029f,h=.174f+key*.011f;
                        int c=(key%4) switch {0=>0x43745b,1=>0x316e75,2=>0x803622,_=>0xc0772f};
                        Shaft(x,b,z,h,.053f,.052f,c,Gloss,10);
                        Shaft(x,b+h,z,.062f,.052f,.02f,c,Gloss,10);
                        Shaft(x,b+h+.062f,z,.072f,.02f,.02f,c,Gloss,10);
                        Shaft(x,b+h+.133f,z,.025f,.022f,.022f,key%3==0?gold:red,Metal,10);
                        Shaft(x,b+.038f,z,.077f,.055f,.055f,key%3==1?ochre:sail,Clay,10);
                    }
                    // Des tasses empilées aux deux extrémités du comptoir.
                    for(int k=0;k<3-i;k++)
                    {
                        float x=s*(6.319f+i*.183f),b=1.106f+.078f*k;
                        Shaft(x,b,10.117f,.096f,.046f,.067f,sail,Gloss);
                        Shaft(x,b+.096f,10.117f,.002f,.056f,.056f,pine,Gloss);
                        Oval(V(x+.071f,b+.048f,10.117f),V(.024f,.03f,.012f),sail,Gloss,10);
                    }
                }
                // Carénage des tireuses jumelles, écussons émaillés et petit bac à grilles.
                float tap=s*2.901f;
                B(tap,1.107f,8.245f,.692f,.026f,.411f,iron,Metal);
                for(int i=-5;i<=5;i++)B(tap+.059f*i,1.124f,8.291f,.021f,.009f,.232f,gold,Metal);
                Shaft(tap,1.12f,8.123f,.067f,.101f,.069f,gold,Metal);
                Shaft(tap,1.187f,8.123f,.339f,.062f,.057f,copper,Metal,18);
                Tube(V(tap-.263f,1.485f,8.123f),V(tap+.263f,1.485f,8.123f),.059f,.059f,gold,Metal,18);
                for(int i=-1;i<=1;i++)
                {
                    float x=tap+i*.18f;
                    Tube(V(x,1.479f,8.148f),V(x,1.411f,8.307f),.025f,.015f,gold,Metal);
                    Tube(V(x,1.485f,8.065f),V(x,1.617f,8.056f),.012f,.017f,iron,Metal);
                    Tube(V(x,1.647f,8.09f),V(x,1.647f,8.032f),.077f,.076f,gold,Metal,20);
                    Tube(V(x,1.647f,8.029f),V(x,1.647f,8.017f),.061f,.061f,i==0?red:enamel,Gloss,20);
                }
                // Battants en chêne et oculus de la réserve.
                B(s*6.968f,1.348f,10.717f,1.396f,2.635f,.164f,walnut);
                B(s*6.968f,1.278f,10.611f,1.218f,2.458f,.103f,pine);
                Tube(V(s*6.968f,1.848f,10.562f),V(s*6.968f,1.848f,10.521f),.233f,.237f,gold,Metal,24);
                Tube(V(s*6.968f,1.848f,10.519f),V(s*6.968f,1.848f,10.503f),.196f,.196f,navy,Gloss,24);
            }

            // Bas-relief d'un cotre et de son phare, découpé dans des aplats
            // indépendants. Éclairage du ciel plus clair vers l'horizon.
            const float panel=10.631f;
            B(0,2.112f,10.707f,4.764f,2.033f,.124f,walnut);
            Quad(V(-2.29f,1.171f,panel),V(-2.29f,3.036f,panel),
                 V(2.29f,3.036f,panel),V(2.29f,1.171f,panel),0xe3b578,Display,0x4d8c9a);
            Tube(V(1.42f,2.49f,10.61f),V(1.42f,2.49f,10.59f),.324f,.324f,opal,Display,32);
            B(0,1.409f,10.61f,4.58f,.479f,.026f,0x236480,Display);
            for(int k=0;k<18;k++)
            {
                float x=-1.942f+(k*19%31)*.127f;
                B(x,1.234f+.061f*(k*7%6),10.576f,.214f+.047f*(k%4),.027f,.024f,
                    k%2==0?sail:enamel,Display);
            }
            B(-1.735f,1.975f,10.555f,.189f,.656f,.069f,sail,Display);
            B(-1.735f,2.085f,10.499f,.196f,.159f,.078f,red,Display);
            B(-1.735f,2.381f,10.521f,.251f,.187f,.082f,red,Display);
            B(-1.735f,2.376f,10.468f,.174f,.091f,.039f,opal,Glow);
            B(-1.735f,2.49f,10.468f,.314f,.062f,.048f,navy);
            B(0,2.214f,10.472f,.039f,1.485f,.054f,walnut,Display);
            Tri(V(-1.126f,1.921f,10.436f),V(-.062f,2.852f,10.436f),V(-.062f,1.921f,10.436f),sail,Display);
            Tri(V(.066f,1.921f,10.436f),V(.066f,2.783f,10.436f),V(.809f,1.921f,10.436f),red,Display);
            Quad(V(-.756f,1.481f,10.412f),V(-1.24f,1.837f,10.412f),
                V(1.071f,1.837f,10.412f),V(.791f,1.481f,10.412f),navy,Display);
            B(-.075f,1.814f,10.386f,2.224f,.051f,.031f,ochre,Display);
            for(int k=-2;k<=2;k++)
                Tube(V(k*.275f,1.665f,10.392f),V(k*.275f,1.665f,10.355f),.044f,.044f,opal,Display,12);
            B(0,3.092f,10.506f,4.797f,.094f,.431f,oak);
            B(0,3.029f,10.391f,4.552f,.036f,.039f,opal,Glow);
        }
    }
}
