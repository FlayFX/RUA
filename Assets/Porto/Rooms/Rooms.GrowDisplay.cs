using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // Collection en fond de jardinerie. Les articles n'ont ni état de jeu ni prix.
        internal static void GrowDisplay(Transform root)
        {
            var address=System.Array.Find(CityPlan.Lots,lot=>lot.name=="Serres du Canal");
            if(address.name==null)return;
            var shop=Child(root,address.name+" · collections",address.Front,address.yaw);
            var bench=Canal.Bench();
            var workshop=Canal.Stand(shop,bench,-1,"ATELIER");
            var nursery=Canal.Stand(shop,bench,1,"PÉPINIÈRE");
            Canal.Machines(workshop);
            Canal.Specimens(nursery);
            Canal.Supplies(workshop,nursery);
            Canal.DistanceModel(workshop,true);
            Canal.DistanceModel(nursery,false);
            TrialProps(root,shop);
        }

        static class Canal
        {
            const float Deck=.815f,Shelf=.151f;
            const int Petrol=0x143E42,Teal=0x217975,Cream=0xE8E2D6,Chrome=0xB6B8B5,
                Violet=0xAD91EC,Amber=0xEDA54A,Mint=0x51C7B0,Coral=0xCB3E2B,
                Leaf=0x519660,Tip=0xA0C360,Plum=0x754C8E,LightStrip=Glow|0xFFFADE;
            // Les couleurs des emballages restent indépendantes de la tôle des trois machines.
            static readonly int[] Series={Amber,Violet,Mint};
            const int BlackSteel=Rock|0x303030, Gunmetal=Limewash|0x555555, Oxblood=0x642F30;
            static readonly int[] Housings={BlackSteel,Gunmetal,IronCast};
            static readonly float[] PlantX={-1.1f,-.18f,.865f,2.029f};

            // Un seul modèle de desserte, partagé par les deux baies.
            internal static Mesh Bench()
            {
                var s=new Shape();
                for(int i=-1;i<=1;i+=2)
                {
                    float x=i*2.855f;
                    for(int j=-1;j<=1;j+=2)
                    {
                        float z=.35f*j;
                        s.Box(Steel,x,.034f,z,.134f,.068f,.136f,.013f);
                        s.Box(Petrol,x,1.16f,z,.063f,2.24f,.065f,.006f);
                        for(int k=0;k<4;k++)
                            s.Box(WornSteel,x,.18f+k*.57f,z,.076f,.034f,.078f);
                    }
                    s.Box(Enamel,x,1.99f,0,.033f,.04f,.73f);
                    s.Rod(WornSteel,V(x,1.97f,.342f),V(x,2.273f,-.34f),.014f);
                    s.Rod(IronCast,V(0,.19f,.35f),V(x,.72f,.35f),.014f);
                    for(int j=-1;j<=1;j+=2)
                        s.Box(Enamel,i*.955f,.43f,j*.33f,.054f,.59f,.045f);
                }
                // Montage sur lisses émaillées et cinq lames de bois dépareillées.
                foreach(float y in new[]{Shelf,Deck})
                {
                    for(int i=0;i<5;i++)
                        s.Box(i%3==1?TimberLight:Timber,0,y-.024f,(i-2)*.159f,5.84f,.048f,.156f,.004f);
                    s.Box(IronCast,0,y-.071f,.353f,5.8f,.07f,.046f);
                    s.Box(Petrol,0,y-.071f,-.393f,5.84f,.128f,.054f,.006f);
                    s.Box(Tin,0,y-.008f,-.418f,5.84f,.014f,.017f);
                    for(int j=-6;j<=6;j++)
                    {
                        float x=j*.469f;
                        s.Rod(WornSteel,V(x,y-.06f,-.42f),V(x,y-.06f,-.429f),.012f,sides:8);
                        WearMark(s,j%3==0?Oxide:Tin,x+.034f,y-.111f+.013f*Cos(j*17),-.4208f,
                            .063f+.051f*Sin(j*2),.007f,.008f*Cos(j*5));
                    }
                }
                s.Box(Petrol,0,2.329f,0,5.85f,.115f,.813f,.016f);
                s.Box(Enamel,0,2.267f,-.394f,5.85f,.16f,.046f,.007f);
                s.Box(Brass,0,2.345f,-.417f,5.84f,.015f,.015f);
                s.Box(Petrol,0,2.255f,-.419f,2.13f,.194f,.041f,.012f);
                for(int i=-1;i<=1;i+=2)
                {
                    s.Rod(Chrome,V(i*.966f,2.26f,-.44f),V(i*.966f,2.26f,-.448f),.015f);
                    s.Box(Tin,i*1.421f,2.243f,-.18f,2.63f,.056f,.119f,.009f);
                    s.Rod(LightStrip,V(i*.16f,2.21f,-.18f),V(i*2.68f,2.21f,-.18f),.025f);
                    WearMark(s,Scuff,i*1.64f,2.216f,-.418f,.099f,.012f,-.006f);
                    WearMark(s,Oxide,i*2.73f,2.207f,-.418f,.15f,.023f,.009f);
                }
                return s.Bake("Desserte de seconde main");
            }

            internal static Transform Stand(Transform shop,Mesh bench,int side,string label)
            {
                var stand=Child(shop,label,V(side*4.34f,.04f,9.28f));
                Render(stand,bench);
                Solid(stand,V(0,1.19f,0),V(5.85f,2.38f,.84f));
                Lettering(stand,label,0,2.258f,-.443f,1.69f,.121f,Cream);
                LightAt(stand,V(0,2.114f,-.53f),0xFFE8BC,2.95f,3.17f);
                return Child(stand,"Collection");
            }

            // À l'autre bout du boulevard, conserver les silhouettes et les accents
            // des trois séries. Les objets détaillés restent masqués à cette distance.
            internal static void DistanceModel(Transform row,bool machines)
            {
                var detail=row.GetComponentsInChildren<Renderer>();
                var s=new Shape();
                for(int i=0;i<3;i++)
                {
                    float x=(i-1)*1.897f;
                    s.Box(machines?0xB68E60:i==0?Petrol:Chalk,x,Shelf+.201f,0,1.531f,.402f,.55f);
                    s.Box(Series[i],x,Shelf+.245f,-.277f,1.49f,.079f,.012f);
                    if(!machines)continue;
                    s.Box(Carbon,x,Deck+.186f,0,1.45f,.372f,.63f);
                    s.Box(Housings[i],x,Deck+.239f,-.319f,1.391f,.312f,.068f);
                    s.Box(Soot,x-.156f,Deck+.241f,-.354f,.64f,.123f,.012f);
                    s.Box(Zinc,x,Deck+.68f,.015f,1.011f,.642f,.34f);
                    s.Box(Housings[i],x,Deck+1.016f,.015f,1.043f,.071f,.368f);
                }
                if(!machines)
                {
                    s.Disc(Teal,-2.112f,Deck+.205f,0,.22f,.41f);
                    for(int i=0;i<4;i++)
                    {
                        float x=PlantX[i];
                        float y=.55f+i*.046f;
                        s.Box(i%2==0?Oxide:Teal,x,Deck+y/2,0,.358f,y,.351f);
                        s.Oval(Leaf,x,Deck+y+.078f*i,0,.141f+.048f*i,.114f+.056f*i,.187f,steps:10);
                        if(i==3)s.Oval(Plum,x,Deck+1.062f,0,.232f,.079f,.211f,steps:10);
                    }
                }
                var distant=Child(row,"Silhouettes depuis le boulevard");
                s.Finish(distant);
                var lod=row.gameObject.AddComponent<LODGroup>();
                lod.SetLODs(new[]{new LOD(.134f,detail),new LOD(0,new Renderer[]{distant.GetComponent<MeshRenderer>()})});
                lod.RecalculateBounds();
            }

            // Les trois façades du prototype de l'Atelier ont le même châssis.
            internal static void Machines(Transform stand)
            {
                string[] labels={"Extracteur","Synthétiseur","Reproducteur"};
                var glass=new Shape();
                for(int k=0;k<3;k++)
                {
                    float x=(k-1)*1.897f;
                    var m=new Shape();
                    Enclosure(m,Housings[k],k+2);
                    glass.At(x,Deck,0);
                    if(k==0)Extractor(m,glass);
                    else if(k==1)Synth(m,glass);
                    else Twins(m,glass);
                    m.Finish(Child(stand,labels[k],V(x,Deck,0)));
                    Lettering(stand,labels[k],x,Deck-.064f,-.424f,1.22f,.067f,Cream);
                }
                if(!assets.glass)return;
                var covers=Child(stand,"Cloches bombées");
                glass.Finish(covers);
                var body=covers.GetComponent<MeshRenderer>();
                body.sharedMaterial=assets.glass;
                body.shadowCastingMode=ShadowCastingMode.Off;
                body.receiveShadows=false;
            }

            static void Enclosure(Shape s,int paint,int count)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    s.Box(Soot,side*.499f,.045f,0,.208f,.09f,.493f,.012f);
                    // Câble cintré et manchons en acier.
                    Vector3 Arch(int j)
                    {
                        float a=j*PI/20;
                        return V(side*(.486f+.231f*Cos(a)),.344f+.729f*Sin(a),.266f-.052f*Cos(a));
                    }
                    s.Disc(Chrome,side*.717f,.317f,.214f,.041f,.091f);
                    s.Disc(Zinc,side*.255f,.339f,.318f,.046f,.076f);
                    for(int j=0;j<20;j++)
                    {
                        Vector3 a=Arch(j),b=Arch(j+1),d=(b-a).normalized*.002f;
                        s.Rod(j==2||j==13?Chrome:Zinc,a-d,b+d,.023f);
                    }
                }
                s.Box(Carbon,0,.226f,0,1.45f,.312f,.631f,.049f);
                s.Box(paint,0,.247f,-.044f,1.387f,.302f,.611f,.041f);
                s.Box(Chrome,0,.384f,0,1.213f,.036f,.556f,.009f);
                s.Box(Soot,-.238f,.243f,-.35f,.585f,.138f,.032f,.013f);
                for(int j=0;j<5;j++)
                    s.Box(j<count?MarketPlaster:Zinc,-.456f+j*.108f,.243f,-.37f,.072f,.085f,.012f);
                for(int j=0;j<4;j++)
                    s.Box(Soot,.131f+j*.042f,.242f,-.35f,.019f,.094f,.012f,roll:-16);
                s.Rod(Carbon,V(.45f,.242f,-.341f),V(.45f,.242f,-.367f),.097f);
                s.Rod(Oxblood,V(.45f,.242f,-.366f),V(.45f,.242f,-.387f),.071f,.068f,28);
                s.Oval(Oxblood,.45f,.243f,-.384f,.061f,.062f,.011f);
                for(int i=-1;i<=1;i+=2)
                {
                    for(int j=-1;j<=1;j+=2)
                    {
                        float y=.237f+.09f*j;
                        s.Rod(Tin,V(.613f*i,y,-.348f),V(.613f*i,y,-.36f),.014f);
                        s.Box(Soot,.613f*i,y,-.36f,.017f,.003f,.002f,roll:i*j*29);
                    }
                    // Peinture écaillée aux prises du châssis, métal à nu juste sur les crêtes.
                    float x=i*(.511f+.019f*Sin(count+i));
                    WearMark(s,Soot,x,.144f,-.351f,.095f,.014f,-.004f);
                    WearMark(s,Chrome,x+.009f,.146f,-.352f,.049f,.008f,-.002f);
                    for(int j=0;j<4;j++)
                    {
                        float u=.19f*Cos(j*3+count+i);
                        WearMark(s,j==2?Tin:Zinc,i*.312f+u,.342f-j*.005f,-.3505f,
                            .041f+.021f*Sin(j+count),.002f,.002f*Cos(i+j));
                    }
                }
            }

            static void Dome(Shape s,Shape glass,float x,float r,int color)
            {
                s.Disc(Steel,x,.439f,0,r+.018f,.074f,sides:36);
                s.Disc(WornSteel,x,.452f,0,r+.026f,.028f,sides:36);
                glass.Disc(Cream,x,.721f,0,r,.506f,sides:40);
                s.Disc(color,x,.998f,0,r+.018f,.079f,sides:40);
                s.Disc(Zinc,x,1.047f,0,r+.028f,.042f,sides:40);
                s.Disc(Tin,x,1.076f,0,r*.8f,.025f,r*.71f,32);
                for(int i=-1;i<=1;i+=2)s.Rod(BlackSteel,V(x+i*r,.462f,0),V(x+i*r,.98f,0),.013f);
                s.Rod(Chrome,V(x-r*.68f,.652f,-r*.746f),V(x-r*.68f,.917f,-r*.746f),.005f,sides:6);
                for(int i=0;i<5;i++)
                    s.Rod(Cream,V(x+r*.62f,.527f+.06f*i,-r*.808f),
                        V(x+r*.78f,.527f+.06f*i,-r*.652f),.0035f,sides:6);
            }

            static void Extractor(Shape s,Shape glass)
            {
                Dome(s,glass,-.164f,.268f,Housings[0]);
                s.Disc(Gunmetal,-.164f,.517f,0,.188f,.084f,.13f);
                for(int j=0;j<23;j++)
                {
                    float r=.142f*Sin(.42f+j*.109f);
                    s.Oval(j%3==0?Bottle:j%2==0?Enamel:Petrol,-.164f+r*Sin(j*2.4f),.589f+j*.013f,
                        r*Cos(j*2.4f),.052f,.059f,.052f,steps:10);
                }
                s.Box(Housings[0],.346f,.59f,-.021f,.342f,.398f,.355f,.02f);
                s.Rod(Steel,V(.346f,.655f,-.19f),V(.346f,.655f,-.224f),.118f,sides:32);
                s.Rod(MarketPlaster,V(.346f,.655f,-.224f),V(.346f,.655f,-.23f),.101f,sides:32);
                for(int j=-2;j<=2;j++)
                    s.Rod(Soot,V(.346f+.083f*Sin(j*.65f),.655f+.083f*Cos(j*.65f),-.23f),
                        V(.346f+.071f*Sin(j*.65f),.655f+.071f*Cos(j*.65f),-.23f),.004f,sides:6);
                s.Rod(Oxblood,V(.346f,.655f,-.236f),V(.296f,.699f,-.236f),.006f);
                for(int j=0;j<3;j++)s.Box(Zinc,.346f,.443f+.034f*j,-.199f,.178f,.013f,.008f);
            }

            static void Synth(Shape s,Shape glass)
            {
                s.Box(BlackSteel,0,.703f,.212f,1.137f,.605f,.081f,.024f);
                for(int i=-1;i<=1;i++)
                {
                    float x=.413f*i;
                    Dome(s,glass,x,.159f,Housings[1]);
                    Vector3 Coil(int j,int side)
                    {
                        float a=.56f*j+i;
                        return V(x+side*.098f*Cos(a),.494f+.037f*j,side*.098f*Sin(a));
                    }
                    for(int j=0;j<=12;j++)
                    {
                        s.Rod(WornSteel,Coil(j,-1),Coil(j,1),.007f,sides:6);
                        for(int side=-1;side<=1;side+=2)
                        {
                            var p=Coil(j,side);
                            if(j>0)s.Rod(side>0?Chrome:Zinc,Coil(j-1,side),p,.014f,sides:8);
                            s.Oval(side>0?MarketPlaster:Tin,p.x,p.y,p.z,.018f,.018f,.018f,steps:8);
                        }
                    }
                }
            }

            static void Twins(Shape s,Shape glass)
            {
                for(int i=-1;i<=1;i+=2)
                {
                    float x=.316f*i;
                    Dome(s,glass,x,.212f,Housings[2]);
                    s.Rod(Zinc,V(x,.443f,0),V(x,.607f,0),.019f);
                    s.Oval(i==-1?Tin:IronCast,x,.714f,0,.086f,.168f,.093f,roll:i*28,steps:24);
                    s.Oval(Cream,x-.021f,.765f,-.082f,.012f,.036f,.009f,roll:i*28);
                }
                s.Box(BlackSteel,0,.711f,0,.241f,.206f,.126f,.018f);
                s.Box(Chrome,0,.711f,-.061f,.133f,.031f,.024f);
                s.Box(Chrome,0,.711f,-.061f,.031f,.133f,.025f);
            }

            internal static void Specimens(Transform stand)
            {
                // La petite pousse est rehaussée pour être lisible depuis la rue.
                float[] lift={.279f,.165f,.082f,0};
                string[] stages={"Pousse","Jeune plant","Feuillage","Floraison"};
                var plinths=new Shape();
                for(int i=0;i<4;i++)
                {
                    if(lift[i]>0)
                    {
                        float h=lift[i];
                        plinths.Box(Fir,PlantX[i],h-.022f,0,.634f,.044f,.566f,.005f);
                        for(int side=-1;side<=1;side+=2)
                            plinths.Box(Timber,PlantX[i]+side*.254f,(h-.044f)/2,0,.054f,h-.044f,.488f);
                    }
                    var plant=new Shape();
                    Specimen(plant,i);
                    plant.Finish(Child(stand,stages[i],V(PlantX[i],Deck+lift[i],0)));
                }
                plinths.Finish(Child(stand,"Rehausses en sapin",V(0,Deck,0)));
                var can=new Shape();
                WateringCan(can);
                can.Finish(Child(stand,"Arrosoir émaillé",V(-2.112f,Deck,0),-8));
                Lettering(stand,"Outillage",-1.897f,Deck-.064f,-.424f,1.22f,.067f,Cream);
                Lettering(stand,"Collection",0,Deck-.064f,-.424f,1.22f,.067f,Cream);
                Lettering(stand,"Floraisons",1.897f,Deck-.064f,-.424f,1.22f,.067f,Cream);
            }

            static float Planter(Shape s,float r,int enamel)
            {
                float h=r*1.26f;
                s.Disc(Oxide,0,.021f,0,r*.968f,.042f,r*1.084f,36);
                s.Disc(Heartwood,0,.044f,0,r*.964f,.008f,sides:36);
                s.Disc(enamel,0,.5f*(h+.044f),0,r*.69f,h-.044f,r*.93f,36);
                s.Disc(Brass,0,h-.051f,0,r*.953f,.012f,sides:40);
                s.Disc(enamel,0,h-.019f,0,r,.052f,sides:40);
                s.Disc(Soot,0,h+.007f,0,r*.87f,.006f,sides:40);
                for(int i=0;i<14;i++)
                {
                    float a=i*2.4f,d=r*(.31f+i*.036f);
                    s.Oval(i%3==0?WoodWear:Patina,d*Cos(a),h+.009f,d*Sin(a),.012f,.008f,.018f,
                        yaw:i*23,steps:8);
                }
                return h+.011f;
            }

            static void Specimen(Shape s,int stage)
            {
                float root=Planter(s,.158f+.034f*stage,stage%2==0?Rock|0xB96847:Teal);
                float h=.177f+.18f*stage;
                Vector3 Stem(float f)=>V(.045f*Sin(f*4.6f),root+f*h,.023f*Sin(f*6));
                for(int j=0;j<6;j++)
                    s.Rod(Pine,Stem(j/6f),Stem((j+1)/6f),.012f+stage*.003f-j*.0014f,sides:10);
                int n=stage==0?3:stage==1?8:stage==2?19:24;
                for(int j=0;j<n;j++)
                {
                    float f=(float)j/(n-1);
                    float elevation=-9+f*59+13*Sin(7*j);
                    float yaw=137.51f*j+19*stage;
                    float length=(.16f+.069f*stage)*(1-.45f*f);
                    if(stage==0){length=.157f;elevation=16+19*j;}
                    var start=Stem(stage==0?.75f+f*.24f:.202f+f*.72f);
                    var turn=R(-elevation,yaw,0);
                    var mid=start+turn*V(0,0,length*.52f);
                    int green=f>.8f?Tip:j%3==0?Jade:j%3==1?Leaf:Pine;
                    // Les limbes, leurs nervures et le pétiole partagent le même axe.
                    s.Oval(green,mid.x,mid.y,mid.z,length*.23f,length*.078f,length*.51f,
                        -elevation,yaw,steps:16);
                    s.Rod(Leaf,start,mid,.009f,.004f,7);
                    s.Rod(f>.77f?Leaf:Tip,start+turn*V(0,length*.055f,length*.166f),
                        mid+turn*V(0,length*.081f,0),.0036f,.0023f,6);
                    s.Rod(f>.77f?Leaf:Tip,mid+turn*V(0,length*.081f,0),
                        start+turn*V(0,length*.042f,length*.95f),.0023f,.001f,6);
                }
                if(stage<3)return;
                // Couronne de fleurs d'une variété fictive, violette à cœur doré.
                for(int i=0;i<7;i++)
                {
                    float a=i*137.51f;
                    var basePoint=Stem(i==0?1:.64f);
                    var bloom=Stem(1)+R(0,a,0)*V(0,i==0?.045f:-.128f+.016f*i,i==0?0:.196f);
                    s.Rod(Leaf,basePoint,bloom,.008f,.004f,8);
                    for(int j=0;j<7;j++)
                    {
                        float y=a+j*360f/7;
                        var p=bloom+R(0,y,0)*V(0,.008f,.044f);
                        s.Oval(j%2==0?Violet:Plum,p.x,p.y,p.z,.027f,.024f,.051f,-24,y,steps:12);
                    }
                    s.Oval(Gold,bloom.x,bloom.y+.032f,bloom.z,.028f,.026f,.028f,steps:12);
                }
            }

            static void WateringCan(Shape s)
            {
                s.Disc(Zinc,0,.022f,0,.213f,.044f,sides:36);
                s.Disc(Teal,0,.219f,0,.221f,.372f,.197f,40);
                s.Disc(Tin,0,.409f,0,.205f,.028f,sides:36);
                s.Disc(Steel,0,.423f,0,.168f,.004f,sides:36);
                s.Disc(Cream,0,.334f,0,.216f,.029f,.214f,40);
                s.Disc(Brass,0,.077f,0,.224f,.012f,sides:36);
                s.Rod(Teal,V(-.13f,.093f,0),V(-.506f,.421f,0),.083f,.029f,24);
                s.Rod(Tin,V(-.503f,.418f,0),V(-.575f,.48f,0),.028f,.099f,28);
                s.Rod(Brass,V(-.574f,.479f,0),V(-.588f,.491f,0),.104f,sides:28);
                s.Rod(WornSteel,V(-.161f,.335f,0),V(-.436f,.366f,0),.011f);
                for(int arc=0;arc<2;arc++)
                {
                    Vector3 Point(int j)
                    {
                        float a=j*PI/22;
                        return arc==0?V(.191f*Cos(a),.404f+.229f*Sin(a),0):
                            V(.189f+.219f*Sin(a),.229f+.143f*Cos(a),0);
                    }
                    for(int j=0;j<22;j++)
                    {
                        var a=Point(j);var b=Point(j+1);var d=(b-a).normalized*.003f;
                        s.Rod(j>=7&&j<=14?Timber:Teal,a-d,b+d,j>=7&&j<=14?.026f:.018f);
                    }
                }
                s.Rod(Brass,V(0,.212f,-.21f),V(0,.212f,-.227f),.082f);
                Stamp(s,0,.212f,-.231f,Petrol);
            }

            // Marque de la collection, commune aux sachets, à l'arrosoir et aux colis.
            static void Stamp(Shape s,float x,float y,float z,int tint)
            {
                for(int side=-1;side<=1;side+=2)
                    s.Oval(tint,x+side*.028f,y+.012f,z,.021f,.041f,.005f,roll:-45*side,steps:12);
                s.Box(tint,x,y-.024f,z,.009f,.047f,.005f);
            }

            internal static void Supplies(Transform workshop,Transform nursery)
            {
                // Les petites séries sont regroupées par présentoir pour le rendu.
                var stock=new Shape();
                var bags=new Shape();
                var packets=new Shape();
                for(int i=0;i<3;i++)
                {
                    float x=(i-1)*1.898f;
                    stock.At(x-.303f,0,0,i*3-4);
                    Carton(stock,Series[i]);
                    for(int j=0;j<2;j++)
                    {
                        stock.At(x+.333f+j*.337f,0,-.083f+j*.103f);
                        Canister(stock,Series[i],j==0);
                    }
                    bags.At((i-1)*.546f,0,i==1?-.094f:.03f,2-i*5);
                    Sack(bags,Series[i]);
                    for(int j=0;j<2;j++)
                    {
                        packets.At((i-1)*.456f,j*.129f,j*.227f-.12f);
                        Packet(packets,j==0?Series[i]:Series[(i+1)%3]);
                    }
                }
                packets.At();
                packets.Box(Timber,0,.0645f,.109f,1.48f,.129f,.216f,.003f);
                packets.Box(Enamel,0,.037f,-.188f,1.48f,.074f,.025f,.003f);
                for(int i=-1;i<=1;i+=2)packets.Box(Petrol,.73f*i,.064f,0,.025f,.128f,.412f);
                stock.Finish(Child(workshop,"Emballages de l'Atelier",V(0,Shelf,0)));
                bags.Finish(Child(nursery,"Sacs en toile",V(0,Shelf,0)));
                packets.Finish(Child(nursery,"Sachets de collection",V(1.898f,Shelf,-.066f)));
                var tools=new Shape();
                ToolBoard(tools);
                tools.Finish(Child(nursery,"Outils suspendus",V(-1.898f,Shelf,-.114f)));
            }

            static void Carton(Shape s,int stripe)
            {
                s.Box(0xB68E60,0,.205f,0,.916f,.41f,.577f,.008f);
                s.Box(0x9E7853,0,.382f,0,.922f,.062f,.585f);
                s.Box(stripe,0,.181f,-.291f,.916f,.076f,.007f);
                for(int side=-1;side<=1;side+=2)
                {
                    s.Box(Chalk,.346f*side,.207f,0,.045f,.416f,.598f);
                    s.Box(Brass,.346f*side,.127f,-.301f,.056f,.028f,.007f);
                }
                s.Box(Cream,-.126f,.207f,-.295f,.243f,.177f,.013f);
                Stamp(s,-.126f,.211f,-.304f,Petrol);
                s.Box(Cream,.207f,.095f,-.295f,.17f,.094f,.013f);
                for(int j=0;j<13;j++)
                    s.Box(Steel,.139f+.011f*j,.095f,-.302f,j%3==0?.007f:.003f,.056f,.002f);
            }

            static void Canister(Shape s,int collar,bool tall)
            {
                float h=tall?.315f:.227f;
                s.Disc(Carbon,0,.025f,0,.137f,.05f);
                s.Disc(Tin,0,h*.5f+.042f,0,.136f,h,sides:28);
                s.Disc(collar,0,h+.045f,0,.14f,.052f,.104f);
                s.Disc(Steel,0,h+.1f,0,.073f,.061f);
                s.Disc(Chrome,0,h+.132f,0,.075f,.012f);
                s.Rod(Petrol,V(0,.164f,-.12f),V(0,.164f,-.142f),.074f);
                Stamp(s,0,.164f,-.146f,collar);
            }

            static void Sack(Shape s,int band)
            {
                const int CanvasTan=Canvas|0x99947B;
                s.Fabric(CanvasTan,V(0,0,0),.193f,.142f,V(0,.087f,0),.246f,.168f);
                s.Fabric(CanvasTan,V(0,.087f,0),.246f,.168f,V(0,.309f,.01f),.232f,.152f);
                s.Fabric(band,V(0,.309f,.01f),.232f,.152f,V(0,.372f,.019f),.228f,.133f);
                s.Fabric(CanvasTan,V(0,.372f,.019f),.228f,.133f,V(0,.452f,.013f),.226f,.012f);
                s.Box(Timber,.002f,.463f,.014f,.46f,.033f,.029f,.004f);
                for(int j=0;j<16;j++)s.Box(Chalk,-.203f+j*.027f,.462f,-.002f,.014f,.004f,.005f);
                s.Box(Petrol,0,.205f,-.164f,.195f,.144f,.022f,pitch:6);
                Stamp(s,0,.203f,-.18f,band);
            }

            static void Packet(Shape s,int front)
            {
                s.Box(Cream,0,.181f,0,.367f,.362f,.089f,.007f);
                s.Box(front,0,.179f,-.044f,.337f,.23f,.008f);
                s.Box(Petrol,0,.33f,-.045f,.346f,.044f,.009f);
                s.Oval(Soot,0,.331f,-.051f,.034f,.009f,.002f,steps:12);
                s.Rod(Cream,V(0,.18f,-.047f),V(0,.18f,-.052f),.082f);
                Stamp(s,0,.18f,-.056f,Petrol);
            }

            static void ToolBoard(Shape s)
            {
                s.Box(Petrol,0,.246f,.053f,1.58f,.492f,.051f,.011f);
                for(int j=0;j<=16;j++)
                for(int k=0;k<5;k++)
                    s.Box(Soot,(j-8)*.09f,.07f+k*.087f,.027f,.019f,.022f,.003f);
                for(int i=-1;i<=1;i++)
                {
                    float x=-.248f+i*.362f;
                    s.Rod(Chrome,V(x,.439f,.033f),V(x,.439f,-.093f),.01f);
                    s.Rod(Brass,V(x,.427f,-.08f),V(x,.427f,-.092f),.021f);
                    s.Rod(WornSteel,V(x,.172f,-.047f),V(x,.397f,-.047f),.017f);
                    s.Disc(i==0?Amber:TimberLight,x,.362f,-.047f,.036f,.157f,.029f);
                    s.Disc(Zinc,x,.288f,-.047f,.031f,.036f);
                }
                // Transplantoir à nervure, griffe à trois dents et petite houe.
                s.Oval(Tin,-.61f,.142f,-.047f,.087f,.116f,.021f,steps:20);
                s.Rod(Chrome,V(-.61f,.087f,-.067f),V(-.61f,.254f,-.067f),.004f,.011f,8);
                s.Rod(Tin,V(-.342f,.181f,-.047f),V(-.154f,.181f,-.047f),.015f);
                for(int i=-1;i<=1;i++)
                {
                    float x=-.248f+i*.093f;
                    s.Rod(WornSteel,V(x,.181f,-.047f),V(x,.091f,-.083f),.014f,.012f);
                    s.Rod(WornSteel,V(x,.092f,-.083f),V(x,.055f,-.146f),.012f,.004f);
                }
                s.Box(Tin,.114f,.15f,-.063f,.194f,.097f,.039f,.009f,pitch:21);
                s.Box(Chrome,.114f,.099f,-.083f,.186f,.019f,.026f,pitch:21);
                // Brumisateur à gâchette.
                s.Disc(Amber,.546f,.123f,-.097f,.11f,.246f,.092f);
                s.Disc(Amber,.546f,.271f,-.097f,.092f,.05f,.056f);
                s.Disc(Zinc,.546f,.332f,-.097f,.047f,.074f);
                s.Box(Cream,.521f,.383f,-.097f,.214f,.06f,.078f,.009f);
                s.Box(Coral,.407f,.383f,-.097f,.046f,.054f,.057f,.006f);
                s.Rod(Coral,V(.484f,.375f,-.096f),V(.414f,.279f,-.096f),.014f);
                s.Disc(Cream,.546f,.141f,-.097f,.106f,.103f,.1f);
            }
        }
    }
}
