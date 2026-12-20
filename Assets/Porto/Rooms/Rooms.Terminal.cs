using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        static void BuildTerminal(Transform parent)
        {
            var hall = Child(parent, "Gare routière • Jardin des Tilleuls");
            BusHall.Envelope(hall);
            BusHall.Quay(hall);
            BusHall.Canopy(hall);
            BusHall.Stairs(hall);
            BusHall.WaitingArea(hall);
            BusHall.Coach(Child(hall, "Navette municipale • 03", V(-3.84f, 0, -10.68f)));
        }

        static class BusHall
        {
            const int Concrete = Rock|0x9A9C8F, Cast = Rock|0x86897E, Cement = Rock|0x74766F, Grime = Rock|0x63665F,
                Joint = 0x383F40, Iron = 0x243039, Black = 0x11151D, Chrome = 0xB6B8B5,
                Enamel = 0x143E42, Tram = 0x217975, Cream = 0xE8E2D6, Paint = 0xF0B443,
                Rubber = 0x171B21, Slate = 0x455969, Tube = Glow | 0xFFFADE,
                Signal = Glow | 0xFFB737, Tail = Glow | 0xCB3E2B;

            const int Primer=Rock|0x535954, Oxide=Rock|0x685145, Faded=Limewash|0x415654,
                Brushed=Rock|0x85867D, Dust=Rock|0x696961, Bitumen=Rock|0x34383D;

            // Éclats irréguliers sur la face +Z du repère courant. Les deux pointes
            // se resserrent dans le sens du frottement. Pas de matériau supplémentaire.
            static void Wear(Shape s,int tint,float x,float y,float w,float h,float z)
            {
                var low=V(x+.31f*w,y,z);
                var high=V(x+.37f*w,y+h,z);
                s.Panel(tint,V(x,y+h*.35f,z),low,high,V(x+w*.08f,y+h*.65f,z));
                s.Panel(tint,low,V(x+w*.91f,y+h*.43f,z),V(x+w,y+h*.68f,z),high);
            }

            // Chocs de bagages sur l'angle de la peinture et usure plus fine en hauteur.
            static void PillarWear(Shape s,float x,float z,float yaw,int index)
            {
                s.At(x,0,z,yaw);
                float y=.214f+.079f*index;
                Wear(s,Primer,.152f,y,.063f,.085f,.224f);
                Wear(s,Oxide,.185f,y+.097f,.021f,.033f,.224f);
                Wear(s,Faded,-.195f,.728f-.029f*index,.12f,.012f,.224f);
                Wear(s,Faded,-.182f,.751f-.029f*index,.048f,.008f,.224f);
                Wear(s,Cement,.114f,1.082f+.007f*index,.093f,.019f,.221f);
                // Sur la bande de béton de 27 cm, juste sous le collier de tête.
                float u=.08f*Sin(index*7);
                s.Panel(Cement,V(u,3.448f,.226f),V(u+.009f,3.489f,.226f),
                    V(u+.025f,3.77f,.226f),V(u-.007f,3.77f,.226f));
                s.At();
            }

            static void PavementWear(Shape s)
            {
                // Marques au droit des deux portes et au virage du couloir.
                // Le caoutchouc reste sous la peinture du guidage, à 2 mm de la dalle.
                void Scuff(float x,float z,float yaw,float length)
                {
                    s.At(x,.002f,z,yaw,-90);
                    Wear(s,Dust,0,0,length,.022f,0);
                    Wear(s,Grime,length*.12f,.033f,length*.61f,.009f,0);
                }
                Scuff(-6.855f,-7.382f,17,.32f);
                Scuff(-6.543f,-7.79f,-26,.18f);
                Scuff(-6.637f,-11.44f,33,.21f);
                Scuff(-7.531f,-12.33f,70,.39f);
                Scuff(-8.41f,-15.427f,41,.22f);
                Scuff(-8.653f,-15.333f,18,.127f);
                Scuff(-9.851f,-7.97f,-32,.204f);
                // Lacunes dans la peinture au bord du quai, jamais sur les flèches.
                for(int i=0;i<2;i++)
                {
                    float z=-7.678f-i*3.612f;
                    s.At(-5.882f,.0065f,z,90,-90);
                    Wear(s,Cement,-.17f,-.039f,.134f,.027f,0);
                    Wear(s,Grime,-.018f,-.024f,.045f,.018f,0);
                    Wear(s,Cement,.091f,.016f,.083f,.022f,0);
                    s.At(-5.557f,.0065f,z,90,-90);
                    Wear(s,Bitumen,-.218f,-.021f,.195f,.027f,0);
                    Wear(s,Bitumen,.117f,.011f,.079f,.019f,0);
                }
                s.At();
            }

            public static void Envelope(Transform root)
            {
                var frame = Child(root, "Béton banché et toiture périphérique");
                var s = new Shape();
                void Slab(int tint, float x, float y, float z, float w, float h, float d)
                {
                    s.Box(tint, x, y, z, w, h, d);
                    Solid(frame, V(x,y,z), V(w,h,d));
                }
                // All four pieces end at the studio's 8 × 6 m floor. No ceiling over the stairwell.
                Slab(Cast, -6, 4.12f, -6.5f, 10, .16f, 1);
                Slab(Cast, -6, 4.12f, -14.9f, 10, .16f, 3.8f);
                Slab(Cast, -10.5f, 4.12f, -10, 1, .16f, 6);
                Slab(Cast, -1.5f, 4.12f, -10, 1, .16f, 6);
                Slab(Cement, -6, 2.02f, -16.71f, 10, 4.04f, .18f);
                Slab(Cast, -10.91f, 2.02f, -11.31f, .18f, 4.04f, 10.62f);
                Slab(Cast, -1.09f, 2.02f, -11.31f, .18f, 4.04f, 10.62f);
                Slab(Cast, -6, 3.635f, -6.23f, 10, .81f, .46f);

                // The formwork joints, tie holes and runoff are flat paint in this mesh.
                // Local +Z faces the hall on every wall.
                var rng = new System.Random(127);
                void Wall(float x, float z, float width, float yaw)
                {
                    s.At(x,0,z,yaw);
                    void Mark(int color, float a, float b, float w, float h, float d)
                    {
                        s.Panel(color, V(a,b,d), V(a+w,b,d), V(a+w,b+h,d), V(a,b+h,d));
                    }
                    float span = width / 6;
                    for (int i=0;i<6;i++)
                    {
                        float u = -width/2+i*span;
                        for (int j=0;j<3;j++)
                        {
                            float v = .006f+1.345f*j;
                            Mark(j==0 ? Cement : ((i+2*j)%4==1 ? Cast : Concrete), u+.006f,v,span-.012f,1.335f,.002f);
                            for (int k=0;k<2;k++)
                            {
                                float pin = u+.16f+(span-.32f)*k;
                                Mark(Grime,pin,v+.87f,.028f,.031f,.004f);
                                Mark(Cast,pin,v+.876f,.028f,.007f,.005f);
                            }
                        }
                        // L'eau suit les reprises du coffrage, avec des interruptions.
                        float a=u+.053f+(float)rng.NextDouble()*.106f;
                        float h=.135f+(float)rng.NextDouble()*.438f;
                        s.Panel(Grime,V(a,.192f,.005f),V(a+.081f,.192f,.005f),
                            V(a+.026f,.192f+h*.52f,.005f),V(a+.008f,.192f+h,.005f));
                        if(i%2==1)
                        {
                            s.Panel(Cement,V(a+.009f,2.69f-h,.005f),V(a+.022f,2.69f-h*.81f,.005f),
                                V(a+.042f,2.69f,.005f),V(a-.007f,2.69f,.005f));
                            Wear(s,Faded,u+.15f,1.007f,.228f,.023f,.019f);
                            Wear(s,Primer,u+.192f,1.044f,.066f,.011f,.019f);
                        }
                    }
                    s.Box(Joint,0,.095f,.016f,width,.19f,.032f);
                    s.Box(Enamel,0,1.12f,.011f,width,.247f,.011f);
                    s.Box(Paint,0,1.293f,.011f,width,.041f,.011f);
                    s.At();
                }
                Wall(-6,-16.62f,9.64f,0);
                Wall(-10.82f,-11.31f,10.62f,90);
                Wall(-1.18f,-11.31f,10.62f,-90);

                for(int i=0;i<4;i++)
                {
                    float z = -6.25f-i*3.295f;
                    for(int side=-1;side<=1;side+=2)
                    {
                        float x = -6+side*4.713f;
                        Slab(Cast,x,2.02f,z,.41f,4.04f,.416f);
                        s.Box(Concrete,x-side*.211f,2.12f,z,.025f,3.75f,.27f);
                        s.Box(Enamel,x,.524f,z,.442f,1.048f,.447f);
                        s.Box(Paint,x,1.107f,z,.436f,.109f,.444f);
                        s.Box(Iron,x,3.902f,z,.485f,.26f,.475f);
                        if(side>0||i<2)PillarWear(s,x,z,-side*90,2*i+(side>0?1:0));
                    }
                }
                Slab(Iron,-6.237f,1.62f,-6.30f,.31f,3.24f,.40f);
                s.Box(Enamel,-6.237f,.51f,-6.30f,.356f,1.02f,.44f);
                for(int i=0;i<3;i++)
                    s.Box(Paint,-6.237f,.32f+i*.236f,-6.30f,.364f,.099f,.449f);
                // Face de l'entrée, côté quai. Les trois bandes restent lisibles.
                s.At(-6.237f,0,-6.30f);
                Wear(s,Primer,-.169f,.106f,.071f,.089f,.223f);
                Wear(s,Oxide,-.149f,.209f,.026f,.034f,.223f);
                Wear(s,Faded,.042f,.64f,.126f,.019f,.223f);
                Wear(s,Iron,.066f,.292f,.111f,.027f,.227f);
                Wear(s,Primer,-.172f,.793f,.05f,.034f,.227f);
                s.At();
                s.Finish(frame);
            }

            public static void Quay(Transform root)
            {
                var floor = Child(root, "Quai • chaussée et jalonnement piéton");
                var s = new Shape();
                Solid(floor,V(-6,-.09f,-11.4f),V(10,.18f,10.8f));
                s.Box(Joint,-6,-.097f,-11.4f,10,.166f,10.8f);
                void PaintFloor(int color,float x,float z,float w,float d,float y=.004f)
                {
                    float a=x-w/2,b=x+w/2,c=z-d/2,e=z+d/2;
                    s.Panel(color,V(a,y,c),V(a,y,e),V(b,y,e),V(b,y,c));
                }
                PaintFloor(Bitumen,-3.425f,-11.4f,4.85f,10.8f,0);
                for(int i=0;i<3;i++)
                for(int j=0;j<6;j++)
                    PaintFloor((i+3*j)%5==1 ? Rock|0x82817C : Cement,-10.14f+i*1.7166f,
                        -6.9f-j*1.8f,1.708f,1.791f,0);
                PaintFloor(Paint,-5.882f,-11.28f,.083f,10.52f);
                PaintFloor(Cream,-5.557f,-10.97f,.073f,9.92f);
                PaintFloor(Cream,-2.12f,-10.97f,.073f,9.92f);
                PaintFloor(Cream,-3.839f,-15.97f,3.51f,.084f);
                PaintFloor(Cream,-3.839f,-6.414f,3.21f,.14f);
                for(int i=0;i<36;i++)
                    PaintFloor(Cast,-6.097f,-6.249f-i*.287f,.228f,.18f);
                for(int side=-1;side<=1;side+=2)
                    PaintFloor(Joint,-3.84f+side*1.084f,-10.739f,.232f,8.25f);
                // Contact below the chassis and short inset drains at both ends of the bay.
                PaintFloor(0x282C31,-3.84f,-10.68f,2.47f,7.51f,.006f);
                PaintFloor(Rubber,-3.84f,-10.68f,2.14f,7.11f,.007f);
                for(int i=0;i<2;i++)
                {
                    float z=-6.69f-i*8.18f;
                    PaintFloor(Black,-3.84f,z,2.84f,.206f,.008f);
                    for(int j=-16;j<=16;j++)PaintFloor(Joint,-3.84f+.085f*j,z,.048f,.201f,.01f);
                }
                // A single amber path turns towards the recessed door behind the stairs.
                for(int i=0;i<5;i++)
                {
                    float z=-6.81f-i*1.84f;
                    for(int side=-1;side<=1;side+=2)
                        s.Box(Paint,-8+side*.122f,.006f,z,.335f,.006f,.074f,yaw:-side*36);
                    PaintFloor(Paint,-8,z-.89f,.058f,1.01f);
                }
                PaintFloor(Paint,-8,-15.54f,.058f,.6f);
                PaintFloor(Paint,-8.488f,-15.81f,.921f,.058f);
                for(int side=-1;side<=1;side+=2)
                    s.Box(Paint,-9.094f,.006f,-15.81f+side*.125f,.073f,.006f,.342f,yaw:side*36);
                PavementWear(s);
                s.Finish(floor);
            }

            public static void Canopy(Transform root)
            {
                var arch = Child(root,"Fermes métalliques et enseigne");
                var s = new Shape();
                // Cross members stay east of the stair enclosure. Two chords and
                // alternate ties form a real open web below the concrete slab.
                for(int i=0;i<4;i++)
                {
                    float z = -6.61f-i*3.12f;
                    float a = i==0 || i==3 ? -10.64f : -8.813f;
                    float b = -1.357f;
                    s.Box(Iron,(a+b)/2,3.964f,z,b-a,.088f,.135f);
                    s.Box(Iron,(a+b)/2,3.564f,z,b-a,.071f,.134f);
                    int n = RoundToInt((b-a)/.375f);
                    for(int j=0;j<n;j++)
                    {
                        float x = a+(b-a)*j/n;
                        s.Rod(Iron,V(x,j%2==0?3.56f:3.96f,z),V(x+(b-a)/n,j%2==0?3.96f:3.56f,z),.025f,sides:6);
                    }
                }
                for(int k=0;k<3;k++)
                {
                    float x=-8.51f+k*3.39f;
                    s.Box(Iron,x,3.989f,-11.4f,.098f,.086f,10.51f);
                }
                for(int i=0;i<3;i++)
                for(int j=0;j<2;j++)
                {
                    float x=j==0?-7.397f:-3.65f, z=-8.14f-3.12f*i;
                    for(int side=-1;side<=1;side+=2)
                    {
                        s.Disc(Iron,x,3.809f,z+side*.716f,.012f,.462f,sides:6);
                        s.Box(Tube,x+side*.071f,3.487f,z,.072f,.055f,1.634f,.012f);
                    }
                    s.Box(Iron,x,3.587f,z,.356f,.081f,1.80f,.019f);
                    s.Box(Cream,x,3.53f,z,.308f,.041f,1.73f);
                }
                LightAt(arch,V(-7.46f,3.129f,-8.14f),0xFFFADE,6.05f,4.87f);
                LightAt(arch,V(-7.46f,3.129f,-13.92f),0xFFFADE,6.3f,5.25f);
                LightAt(arch,V(-3.89f,3.30f,-8.14f),0xF3FFF6,4.7f,4.02f);
                LightAt(arch,V(-3.89f,3.30f,-14.38f),0xF3FFF6,5.1f,4.45f);
                s.Box(Enamel,-6,3.635f,-6.015f,9.987f,.802f,.156f,.028f);
                s.Box(Iron,-6,4.073f,-6.064f,10,.141f,.338f,.016f);
                s.Box(Paint,-6,3.272f,-5.927f,9.972f,.051f,.025f);
                s.Box(Chrome,-6,4.149f,-6.07f,9.985f,.027f,.342f);
                Lettering(arch,"GARE ROUTIÈRE",-6.433f,3.667f,-5.927f,6.85f,.507f,Pearl,180);
                // Front-view bus pictogram with a separate pair of lamps and wheels.
                s.Box(Cream,-2.298f,3.675f,-5.921f,.56f,.47f,.042f,.018f);
                s.Box(Enamel,-2.298f,3.697f,-5.895f,.456f,.211f,.012f);
                s.Box(Enamel,-2.298f,3.852f,-5.895f,.284f,.044f,.012f);
                for(int side=-1;side<=1;side+=2)
                {
                    s.Box(Cream,-2.298f+side*.174f,3.429f,-5.922f,.087f,.125f,.041f,.014f);
                    s.Box(Enamel,-2.298f+side*.176f,3.518f,-5.895f,.079f,.049f,.012f);
                    float x=-6.05f+side*2.402f;
                    s.Box(Iron,x,3.189f,-6.277f,2.76f,.091f,.361f);
                    s.Box(Tube,x,3.13f,-6.277f,2.583f,.032f,.166f);
                    porch[(side+1)/2]=LightAt(arch,V(x,2.907f,-5.74f),0xFFEAAD,0,3.95f);
                }
                s.Finish(arch);
            }

            public static void Stairs(Transform root)
            {
                const float axis=-9.47f, width=1.06f, start=-14.90f, run=5.25f, rise=4.20f;
                const float entryZ=-15.08f;
                var stair=Child(root,"Accès privé • escalier du 12");
                var s=new Shape();
                void Wall(float x,float y,float z,float w,float h,float d)
                {
                    s.Box(Cast,x,y,z,w,h,d);
                    Solid(stair,V(x,y,z),V(w,h,d));
                }
                // Full-height cheeks seal the stairwell from the public concourse.
                // The north return ends exactly at the underside of the landing.
                Wall(-10.407f,2.02f,-12.34f,.814f,4.04f,5.62f);
                Wall(-8.88f,2.02f,-12.34f,.12f,4.04f,5.62f);
                Wall(axis,2.02f,-9.59f,width,4.04f,.12f);
                Wall(axis,3.19f,entryZ,width,1.70f,.14f);
                s.Box(Enamel,-9.82f,.57f,-9.519f,1.97f,1.14f,.033f);
                s.Box(Paint,-9.82f,1.179f,-9.519f,1.97f,.058f,.033f);
                s.Box(Enamel,-8.811f,.57f,-12.34f,.031f,1.14f,5.62f);
                s.Box(Paint,-8.811f,1.179f,-12.34f,.031f,.058f,5.62f);
                s.Box(Iron,-9.801f,1.977f,-9.484f,1.782f,.617f,.098f,.015f);
                Lettering(stair,"STUDIO 12",-9.934f,1.981f,-9.424f,1.212f,.277f,Cream,180);
                // World +X is left to someone looking into the hall from the street.
                s.Box(Paint,-9.237f,1.946f,-9.423f,.213f,.058f,.014f);
                s.Box(Paint,-9.319f,2.048f,-9.423f,.051f,.236f,.014f);
                for(int side=-1;side<=1;side+=2)
                    s.Box(Paint,-9.121f,1.946f+side*.053f,-9.421f,.178f,.046f,.014f,roll:-side*42);
                s.At(-8.811f,0,-12.329f,90);
                // Couloir vers le studio. Les chocs sont concentrés au départ et au coude.
                for(int side=-1;side<=1;side+=2)
                {
                    float u=side*2.557f;
                    Wear(s,Faded,u-.081f,.674f,.231f,.021f,.0185f);
                    Wear(s,Primer,u-.047f,.707f,.073f,.012f,.0185f);
                    Wear(s,Primer,u-.125f,.162f,.117f,.062f,.0185f);
                    Wear(s,Faded,u-.163f,1.163f,.137f,.017f,.0185f);
                    Wear(s,Cement,u-.178f,1.354f,.081f,.21f,-.006f);
                }
                s.Box(Enamel,0,1.984f,.025f,3.44f,.633f,.057f,.018f);
                s.Box(Paint,1.233f,1.984f,.062f,.436f,.078f,.015f);
                for(int side=-1;side<=1;side+=2)
                    s.Box(Paint,1.425f,1.984f+side*.085f,.064f,.258f,.076f,.016f,roll:-side*45);
                s.At();
                Lettering(stair,"STUDIO 12",-8.743f,1.985f,-12.08f,2.147f,.321f,Cream,-90);

                // The local +Z axis follows the incline. The collider's top face, not
                // its centre, joins the lower and upper floors. No colliders on treads.
                var slope=Child(stair,"Rampe continue",V(axis,rise*.5f,start+run*.5f));
                slope.localRotation=Quaternion.Euler(-Atan2(rise,run)*Rad2Deg,0,0);
                Solid(slope,V(0,-.08f,0),V(width,.16f,Sqrt(run*run+rise*rise)));
                const int steps=20;
                const float tread=run/steps;
                // Centre the risers on the ramp. The last half tread ends at the landing.
                for(int i=0;i<steps;i++)
                {
                    float front=start+(i+.5f)*tread, depth=i==steps-1?tread*.5f:tread;
                    float h=(i+1)*rise/steps;
                    s.Box(Joint,axis,h*.5f,front+depth*.5f,width,h,depth);
                    s.Box(Cement,axis,h-.017f,front+depth*.5f,width,.034f,depth+.006f);
                    s.Box(i==0||i==steps-1?Paint:Chrome,axis,h-.009f,front+.011f,1.044f,.020f,.026f);
                }
                for(int side=-1;side<=1;side+=2)
                {
                    float x=axis+side*.475f;
                    s.Rod(Iron,V(x,.899f,start),V(x,3.99f,start+3.864f),.027f);
                    for(int j=0;j<5;j++)
                    {
                        float z=start+.202f+.851f*j,y=.899f+(z-start)*.8f;
                        s.Rod(Iron,V(x,y,z),V(axis+side*.53f,y-.048f,z),.014f,sides:8);
                    }
                    s.Rod(Tube,V(axis+side*.521f,.204f,start),V(axis+side*.521f,3.90f,start+4.62f),.011f,sides:6);
                }
                LightAt(stair,V(axis,3.49f,-13.431f),0xFFF1BB,2.04f,2.74f);
                // Steel frame stays in place when the numbered door is unlocked.
                for(int side=-1;side<=1;side+=2)
                    s.Box(Iron,axis+side*.555f,1.17f,entryZ-.061f,.074f,2.34f,.074f);
                s.Box(Iron,axis,2.382f,entryZ-.065f,1.183f,.091f,.08f);
                s.Box(Iron,axis,2.585f,entryZ-.101f,.86f,.09f,.164f,.015f);
                s.Box(Tube,axis,2.528f,entryZ-.125f,.779f,.036f,.098f);
                LightAt(stair,V(axis,2.332f,-15.524f),0xFFEAAD,1.76f,2.36f);
                s.Finish(stair);

                Door=Child(stair,"Porte n° 12",V(axis,0,entryZ));
                Solid(Door,V(0,1.17f,0),V(width,2.34f,.114f));
                var door=new Shape();
                door.Box(Enamel,0,1.17f,0,width,2.34f,.11f);
                door.Box(Tram,0,1.256f,-.057f,.932f,2.021f,.024f,.009f);
                door.Box(Enamel,0,1.256f,-.071f,.887f,1.977f,.018f);
                door.Box(Chrome,0,.123f,-.062f,1.018f,.176f,.021f);
                door.Box(Iron,0,1.732f,-.098f,.508f,.403f,.049f,.02f);
                door.Box(Paint,0,1.732f,-.128f,.473f,.368f,.018f,.008f);
                Lettering(Door,"12",0,1.733f,-.146f,.344f,.27f,Black);
                door.Box(Chrome,.369f,1.001f,-.097f,.099f,.293f,.042f,.013f);
                door.Rod(Iron,V(.369f,1.054f,-.118f),V(.369f,1.054f,-.177f),.028f);
                door.Rod(Chrome,V(.369f,1.054f,-.174f),V(.214f,1.054f,-.174f),.02f);
                door.Rod(Black,V(.369f,.963f,-.118f),V(.369f,.963f,-.132f),.019f);
                door.Finish(Door);
            }

            public static void WaitingArea(Transform root)
            {
                var waiting=Child(root,"Salle d'attente • plan de ligne");
                var s=new Shape();
                // Three pressed-shell seats share one crossbar and two bolted feet.
                s.Box(Iron,-10.348f,.35f,-7.998f,.083f,.118f,2.192f);
                for(int side=-1;side<=1;side+=2)
                {
                    float z=-7.998f+side*.689f;
                    s.Box(Iron,-10.348f,.165f,z,.105f,.33f,.094f);
                    s.Box(Iron,-10.348f,.031f,z,.566f,.061f,.122f,.017f);
                    for(int k=-1;k<=1;k+=2)
                    {
                        float x=-10.348f+.21f*k;
                        s.Disc(Oxide,x,.063f,z,.029f,.005f,sides:12);
                        s.Disc(Brushed,x,.071f,z,.017f,.014f,sides:6);
                    }
                    s.At(-10.348f,0,z,90);
                    Wear(s,Oxide,-.043f,.079f,.067f,.034f,.055f);
                    Wear(s,Primer,-.033f,.123f,.029f,.018f,.055f);
                    s.At();
                }
                for(int i=-1;i<=1;i++)
                {
                    float z=-7.998f+i*.726f;
                    int shade=i==0?Paint:Tram;
                    s.Box(shade,-10.331f,.466f,z,.541f,.102f,.632f,.046f);
                    s.Box(shade,-10.61f,.72f,z,.096f,.618f,.619f,.042f,roll:11);
                    s.Box(Enamel,-10.543f,.674f,z,.032f,.309f,.512f,.012f,roll:11);
                    s.Rod(Iron,V(-10.353f,.353f,z),V(-10.677f,.779f,z),.043f,sides:8);
                }
                for(int i=0;i<4;i++)
                {
                    float z=-9.087f+i*.726f;
                    s.Disc(Iron,-10.415f,.513f,z,.022f,.348f);
                    s.Box(Iron,-10.338f,.691f,z,.357f,.05f,.064f,.021f);
                    // Le contact des mains polit le métal au bout des accoudoirs.
                    s.At(-10.338f,.718f,z,0,-90);
                    Wear(s,i%2==0?Brushed:Primer,.012f+.009f*i,-.008f,.105f,.014f,0);
                    Wear(s,Primer,-.09f,-.004f,.062f,.008f,0);
                    s.At();
                }
                Solid(waiting,V(-10.34f,.242f,-7.998f),V(.588f,.484f,2.193f));
                Solid(waiting,V(-10.621f,.745f,-7.998f),V(.218f,.598f,2.193f));
                s.Box(Iron,-10.766f,2.043f,-7.956f,.081f,1.229f,1.919f,.019f);
                s.Box(Cream,-10.717f,2.043f,-7.956f,.023f,1.166f,1.854f);
                s.Box(Enamel,-10.698f,2.457f,-7.956f,.017f,.337f,1.854f);
                Lettering(waiting,"03   CENTRE",-10.68f,2.457f,-7.956f,1.637f,.209f,Cream,-90);
                s.Box(Tram,-10.697f,1.913f,-8.286f,.024f,.045f,.864f);
                s.Box(Tram,-10.697f,1.814f,-7.753f,.024f,.045f,.312f,pitch:45);
                s.Box(Tram,-10.697f,1.711f,-7.33f,.024f,.045f,.644f);
                for(int i=0;i<6;i++)
                {
                    float z=-8.655f+i*.281f,y=i<3?1.913f:i==3?1.868f:1.711f;
                    s.Rod(Enamel,V(-10.694f,y,z),V(-10.672f,y,z),.059f);
                    s.Rod(i==0?Paint:Cream,V(-10.672f,y,z),V(-10.663f,y,z),.032f);
                }
                s.Finish(waiting);
            }

            public static void Coach(Transform bus)
            {
                var s=new Shape();
                var glass=new Shape();
                // The near-side double doors are on the platform, the cab on the other side.
                Solid(bus,V(0,1.424f,0),V(2.37f,2.848f,7.52f));
                s.Box(Black,0,.525f,0,1.836f,.568f,7.21f,.082f);
                s.Box(Tram,0,.942f,0,2.33f,.23f,7.47f,.062f);
                s.Box(Cream,0,1.084f,0,2.344f,.133f,7.479f,.031f);
                s.Box(Black,0,1.157f,0,2.355f,.061f,7.49f,.014f);
                s.Box(Black,0,2.516f,0,2.333f,.271f,7.413f,.055f);
                s.Box(Tram,0,2.693f,0,2.363f,.181f,7.478f,.061f);
                s.Box(Cream,0,2.788f,0,2.375f,.199f,7.51f,.087f);
                s.Box(Chrome,0,2.933f,-.751f,1.758f,.155f,3.531f,.066f);
                for(int k=-5;k<=5;k++)s.Box(Iron,0,3.011f,-.748f+.206f*k,1.35f,.014f,.103f);
                for(int side=-1;side<=1;side+=2)
                {
                    // Skirt sections stop at the arches; tyres are visible across the tread.
                    const float frontAxle=1.72f, rearAxle=-2.39f;
                    float x=side*1.073f;
                    void Skirt(float start,float end)
                    {
                        float z=(start+end)*.5f;
                        s.Box(Tram,x,.569f,z,.183f,.617f,end-start,.028f);
                        s.Box(Enamel,x,.293f,z,.189f,.085f,end-start);
                    }
                    Skirt(-3.698f,rearAxle-.464f);
                    Skirt(rearAxle+.464f,frontAxle-.464f);
                    Skirt(frontAxle+.464f,3.698f);
                    Wheel(s,side,frontAxle);
                    Wheel(s,side,rearAxle);
                    s.Box(Paint,side*1.172f,.976f,0,.026f,.057f,7.323f);
                    s.Box(Cream,side*1.172f,.875f,-.217f,.026f,.069f,6.818f);
                    for(int i=0;i<6;i++)
                        s.Box(Enamel,side*1.17f,.498f+i*.058f,-3.259f,.027f,.026f,.581f);
                    // Window frames, transoms and wraparound roof cove.
                    for(int i=0;i<=6;i++)
                        s.Box(Black,side*1.125f,1.771f,-3.62f+i*1.204f,.103f,1.297f,
                            i==0||i==6?.179f:.096f,.024f);
                    s.Box(Black,side*1.158f,2.121f,-.008f,.052f,.041f,7.263f);
                    s.Box(Paint,side*1.177f,2.659f,-.002f,.019f,.045f,7.249f);
                    var a=V(side*1.153f,1.152f,-3.622f);
                    var b=V(side*1.153f,2.424f,-3.622f);
                    var c=V(side*1.153f,2.424f,3.608f);
                    var d=V(side*1.153f,1.152f,3.608f);
                    if(side==1)glass.Panel(Slate,a,b,c,d);
                    else glass.Panel(Slate,d,c,b,a);
                    // High-mounted mirrors, clearance lamps and turn indicators.
                    s.Rod(Black,V(side*1.131f,2.351f,3.56f),V(side*1.375f,2.351f,3.798f),.025f);
                    s.Rod(Black,V(side*1.375f,2.351f,3.798f),V(side*1.375f,2.167f,3.798f),.024f);
                    s.Box(Black,side*1.376f,2.052f,3.799f,.183f,.32f,.117f,.041f,yaw:side*17);
                    s.Box(Chrome,side*1.387f,2.052f,3.741f,.134f,.259f,.02f,.009f,yaw:side*17);
                    for(int i=-1;i<=1;i++)
                        s.Box(Signal,side*1.181f,.42f,i*3.384f,.019f,.046f,.105f,.008f);
                    s.Box(Signal,side*.904f,2.719f,3.747f,.16f,.048f,.019f,.008f);

                    // A clear aisle, upholstery, stanchions and overhead grabs behind tinted glass.
                    s.Rod(Paint,V(side*.439f,2.213f,-3.327f),V(side*.439f,2.213f,2.146f),.019f);
                    for(int row=0;row<6;row++)
                    {
                        if(side<0&&row==3)continue;
                        float z=-3.124f+.932f*row;
                        s.Box(Enamel,side*.771f,1.147f,z,.62f,.113f,.548f,.039f);
                        s.Box(Enamel,side*.771f,1.463f,z-.239f,.62f,.693f,.133f,.058f,pitch:-8);
                        s.Box(Tram,side*.771f,1.719f,z-.264f,.551f,.171f,.156f,.048f,pitch:-8);
                        if(row%2==0)s.Disc(Paint,side*.42f,1.678f,z-.223f,.018f,1.444f,sides:8);
                    }
                    s.Box(Tube,side*.82f,2.371f,-.084f,.075f,.031f,6.316f);
                }
                foreach(float z in new[]{3.002f,-.61f})
                {
                    // A pair of rubber-edged leaves, safety rails and a raised threshold.
                    s.Box(Black,-1.182f,.725f,z,.066f,.975f,1.205f,.015f);
                    for(int j=-1;j<=1;j+=2)
                    {
                        float center=z+j*.29f;
                        s.Box(Slate,-1.221f,.783f,center,.015f,.703f,.491f,.007f);
                        s.Box(Black,-1.18f,1.827f,z+.546f*j,.055f,1.297f,.085f);
                        s.Box(Chrome,-1.219f,1.35f,z+.046f*j,.024f,2.063f,.024f);
                        s.Box(Paint,-1.206f,1.243f,center,.035f,.041f,.469f);
                    }
                    s.Box(Black,-1.182f,1.777f,z,.066f,1.298f,.09f);
                    s.Box(Chrome,-1.217f,.287f,z,.206f,.068f,1.194f,.018f);
                    s.Box(Paint,-1.308f,.287f,z,.028f,.041f,1.147f);
                    // Les chaussures ont dégagé le métal sur les nez des deux marches.
                    s.At(-1.308f,.287f,z,-90);
                    Wear(s,Brushed,-.434f,-.008f,.183f,.025f,.0165f);
                    Wear(s,Primer,-.224f,.001f,.079f,.015f,.0165f);
                    Wear(s,Brushed,.181f,-.016f,.261f,.022f,.0165f);
                    s.At();
                    s.Rod(Black,V(-1.167f,1.003f,z-.691f),V(-1.205f,1.003f,z-.691f),.077f);
                    s.Rod(Signal,V(-1.206f,1.003f,z-.691f),V(-1.213f,1.003f,z-.691f),.044f);
                }
                // Bas de caisse côté quai, à l'écart des marquages et du numéro.
                s.At(-1.1645f,0,0,-90);
                Wear(s,Faded,-1.847f,.407f,.348f,.033f,.0025f);
                Wear(s,Primer,-1.705f,.451f,.083f,.014f,.0025f);
                Wear(s,Faded,.89f,.354f,.195f,.039f,.0025f);
                Wear(s,Oxide,1.102f,.365f,.067f,.021f,.0025f);
                s.At();
                s.Box(Enamel,-1.174f,.631f,.397f,.035f,.38f,.716f,.015f);
                Lettering(bus,"03",-1.2f,.633f,.397f,.471f,.263f,Cream,90);
                for(int j=-1;j<=1;j++)
                    s.Box(Paint,1.17f,.591f,.248f*j,.021f,.362f,.117f,pitch:34);

                // Front glass, free-standing wipers, destination display and cab.
                s.Box(Black,0,2.542f,3.678f,2.263f,.331f,.156f,.044f);
                Lettering(bus,"03  CENTRE",0,2.539f,3.767f,1.96f,.233f,Paint,180);
                glass.Panel(Slate,V(-1.105f,1.145f,3.739f),V(1.105f,1.145f,3.739f),
                    V(1.105f,2.413f,3.669f),V(-1.105f,2.413f,3.669f));
                s.Box(Black,0,1.782f,3.706f,.049f,1.26f,.059f,pitch:-3.16f);
                s.Box(Iron,0,1.187f,3.456f,2.169f,.264f,.434f,.058f);
                s.Box(Black,.557f,1.48f,2.706f,.604f,.816f,.163f,.071f);
                s.Box(Iron,.557f,1.842f,2.681f,.326f,.246f,.127f,.051f);
                s.Rod(Black,V(.557f,1.174f,3.431f),V(.557f,1.424f,3.213f),.039f);
                Vector3 Rim(int i)=>V(.557f+.176f*Cos(i*PI/8),1.422f+.112f*Sin(i*PI/8),3.213f+.134f*Sin(i*PI/8));
                for(int k=0;k<16;k++)s.Rod(Black,Rim(k),Rim(k+1),.015f,sides:6);
                s.Box(Tram,0,.709f,3.606f,2.342f,.866f,.306f,.078f);
                s.Box(Black,0,.339f,3.665f,2.356f,.188f,.246f,.058f);
                s.Box(Cream,0,1.076f,3.744f,2.206f,.118f,.08f,.028f);
                s.Box(Paint,0,.97f,3.764f,2.219f,.059f,.016f);
                s.Box(Enamel,0,.648f,3.765f,1.038f,.283f,.039f,.016f);
                for(int j=-1;j<=1;j++)s.Box(Black,0,.648f+j*.076f,3.792f,.931f,.036f,.026f,.011f);
                s.Box(Chrome,0,.641f,3.827f,.138f,.138f,.044f,.018f,roll:45);
                s.Box(Tram,0,.641f,3.851f,.084f,.084f,.012f,roll:45);
                s.Box(Paint,0,.365f,3.794f,.39f,.102f,.022f);
                Wear(s,Joint,-1.06f,.326f,.247f,.022f,3.7905f);
                Wear(s,Primer,-.989f,.356f,.083f,.011f,3.7905f);
                Wear(s,Joint,.779f,.309f,.115f,.018f,3.7905f);
                for(int side=-1;side<=1;side+=2)
                {
                    s.Box(Black,side*1.085f,1.775f,3.661f,.137f,1.322f,.159f,.038f,pitch:-3.16f);
                    s.Rod(Black,V(side*.239f,1.148f,3.791f),V(side*.493f,1.353f,3.773f),.016f,sides:8);
                    s.Rod(Black,V(side*.239f,1.294f,3.774f),V(side*.91f,1.459f,3.768f),.014f,sides:8);
                    s.Box(Black,side*.849f,.692f,3.753f,.508f,.248f,.066f,.027f);
                    s.Box(Tube,side*.803f,.704f,3.795f,.29f,.112f,.026f,.011f);
                    s.Box(Signal,side*1.027f,.704f,3.795f,.083f,.116f,.026f,.012f);
                    s.Box(Cream,side*.84f,.60f,3.79f,.391f,.02f,.017f);
                    s.Box(Tram,side*1.099f,1.773f,-3.663f,.131f,1.31f,.161f,.028f);
                    s.Box(Black,side*.981f,.706f,-3.748f,.211f,.607f,.065f,.024f);
                    s.Box(Tail,side*.981f,.801f,-3.782f,.134f,.296f,.039f,.017f);
                    s.Box(Signal,side*.981f,.561f,-3.782f,.134f,.089f,.041f,.016f);
                }
                s.Box(Tram,0,.719f,-3.609f,2.265f,.758f,.268f,.061f);
                s.Box(Black,0,.309f,-3.694f,2.312f,.16f,.215f,.041f);
                for(int j=0;j<5;j++)s.Box(Enamel,0,.54f+j*.087f,-3.749f,1.353f,.038f,.027f);
                glass.Panel(Slate,V(1.11f,1.149f,-3.696f),V(-1.11f,1.149f,-3.696f),
                    V(-1.11f,2.391f,-3.696f),V(1.11f,2.391f,-3.696f));
                s.Finish(bus);
                var pane=Child(bus,"Baies teintées");
                glass.Finish(pane);
                if(assets.glass)
                {
                    var tint=assets.Keep(new Material(assets.glass));
                    tint.SetColor("_BaseColor",new Color(.13f,.234f,.27f,.47f));
                    tint.SetFloat("_Smoothness",.48f);
                    var renderer=pane.GetComponent<MeshRenderer>();
                    renderer.sharedMaterial=tint;
                    renderer.shadowCastingMode=ShadowCastingMode.Off;
                }
            }

            static void Wheel(Shape s,int side,float z)
            {
                const float hub=.407f, radius=.464f;
                Vector3 P(float x)=>V(side*x,hub,z);
                s.Rod(Rubber,P(.911f),P(1.192f),hub,sides:32);
                s.Rod(Black,P(1.191f),P(1.214f),.351f,.332f,32);
                s.Rod(Chrome,P(1.212f),P(1.232f),.249f,.232f,24);
                s.Rod(Joint,P(1.23f),P(1.236f),.197f,sides:24);
                s.Rod(Chrome,P(1.233f),P(1.252f),.116f,.092f,20);
                for(int i=0;i<8;i++)
                {
                    Vector3 off=V(0,.151f*Sin(PI*i*.25f),.151f*Cos(PI*i*.25f));
                    s.Rod(Chrome,P(1.235f)+off,P(1.249f)+off,.019f,sides:6);
                }
                // A continuous arch rather than a flat wheel painted onto the body.
                Vector3 Arch(int i)=>V(side*1.163f,hub+radius*Sin(i*PI/16),z-radius*Cos(i*PI/16));
                for(int i=0;i<16;i++)
                {
                    var a=Arch(i);
                    var b=Arch(i+1);
                    var c=V(b.x,.896f,b.z);
                    var d=V(a.x,.896f,a.z);
                    if(side<0)s.Panel(Tram,a,b,c,d);
                    else s.Panel(Tram,d,c,b,a);
                    s.Rod(Enamel,a,b,.026f,sides:6);
                }
            }
        }
    }
}
