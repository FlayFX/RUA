using UnityEngine;

namespace Porto
{
    public static partial class Rooms
    {
        internal static DrumView TrialDrum {get; private set;}
        internal static Vector3 DrumBase {get; private set;}
        internal static GameObject DrumProp {get; private set;}
        internal static GameObject RoofProp {get; private set;}
        internal static readonly Vector3 RoofOrigin=new(29.15f,9.936f,61.11f);

        static void TrialProps(Transform root,Transform shop)
        {
            var prop=Child(shop,"Fût 04",V(1.39f,.04f,6.44f));
            DrumProp=prop.gameObject;
            DrumBase=prop.position;
            TrialDrum=OpenStudy(prop,0);
            Solid(prop,V(0,.43f,0),V(.6f,.86f,.6f));
            DrumProp.SetActive(false);

            assets.loose=LooseSample();

            var roof=Child(root,"La Passerelle · toit en visite",RoofOrigin);
            RoofProp=roof.gameObject;
            RoofProp.SetActive(false);
            var facade=new Shape();
            facade.Box(Lime,0,-1.645f,0,5.97f,2.90f,4.95f);
            // Palier bas sur le toit existant. Liaison à la porte de la verrière.
            facade.Box(Timber,-8.25f,-3.084f,-.952f,1.13f,.047f,.656f);
            facade.Box(Enamel,-8.25f,-1.97f,-1.511f,1.005f,2.21f,.49f);
            facade.Box(Zinc,-8.25f,-1.986f,-1.26f,.89f,2.062f,.036f);
            // Porte de service en tôle pliée, grille basse et béquille sur rosace.
            facade.At(-8.25f,-3.06f,-1.24f,0);
            facade.Box(IronCast,0,.43f,.012f,.50f,.307f,.022f,.009f);
            for(int i=0;i<7;i++)
                facade.Box(Tin,0,.305f+.041f*i,.031f,.472f,.016f,.042f,.004f,pitch:26);
            for(int side=-1;side<=1;side+=2)
            {
                facade.Box(IronCast,side*.444f,1.039f,.006f,.018f,2.065f,.016f);
                facade.Box(Tin,side*.472f,1.05f,.01f,.031f,2.14f,.044f,.006f);
            }
            for(int i=0;i<3;i++)
                facade.Rod(IronCast,V(.437f,.17f+i*.813f,.031f),V(.437f,.293f+i*.813f,.031f),.017f);
            facade.Box(IronCast,-.365f,.991f,.017f,.062f,.197f,.02f,.008f);
            facade.Rod(Tin,V(-.365f,1.049f,.023f),V(-.365f,1.049f,.083f),.016f);
            facade.Box(Tin,-.299f,1.049f,.08f,.165f,.031f,.042f,.009f);
            facade.Rod(Brass,V(-.365f,.936f,.021f),V(-.365f,.936f,.03f),.015f);
            facade.At();
            // Retrait du vantail, pour que l'invite reste sur la porte même en butée.
            Solid(roof,Rooftop.StreetDoor-RoofOrigin+V(0,1.12f,.66f),V(2.38f,2.24f,.39f));
            for(int side=-1;side<=1;side+=2)
            {
                facade.Box(Zinc,0,-.26f,side*2.49f,6,.16f,.08f);
                for(int i=-1;i<=1;i++)
                {
                    float x=1.85f*i;
                    facade.Box(Enamel,x,-1.52f,side*2.475f,1.48f,1.64f,.105f);
                    for(int j=-1;j<=1;j+=2)
                        facade.Box(0x354F5C,x+.34f*j,-1.52f,side*2.539f,.643f,1.48f,.03f);
                    facade.Box(Zinc,x,-2.37f,side*2.54f,1.61f,.07f,.235f);
                }
            }
            facade.Finish(Child(roof,"Façades du volume en retrait"));
            Solid(roof,Rooftop.RocksDoor-RoofOrigin+V(0,1.12f,.66f),V(2.38f,2.24f,.39f));
            BuildRooftop(roof);
            BuildVilla(root,1);
            BuildVilla(root,2);
        }

        // Même maillage pour la paume, le sac et la vignette. Les volumes se
        // recouvrent au centre et les pointes s'écartent selon cinq axes.
        static Mesh LooseSample()
        {
            var s=new Shape();
            const int deep=0x315D3D, leaf=0x54844D, sage=0x89AD58, light=0xB2CE77;
            void Cluster(Vector3 origin,float yaw,float pitch,float size,int phase)
            {
                s.At(origin.x,origin.y,origin.z,yaw,pitch);
                s.Oval(deep,0,.018f*size,0,.012f*size,.021f*size,.013f*size,steps:12);
                for(int i=0;i<25;i++)
                {
                    float f=i/24f, wave=Mathf.Sin(i*8.3f+phase);
                    var turn=R(0,137.51f*i+31*phase+wave*11,0);
                    var radial=turn*Vector3.forward;
                    var across=turn*Vector3.right;
                    float taper=1-.59f*f*f;
                    float r=(.0178f+.0024f*wave)*size*taper;
                    float w=(.0074f+.0011f*Mathf.Cos(3*i+phase))*size*taper;
                    float h=(.020f-.005f*f+.0025f*wave)*size;
                    var root=Vector3.up*((.029f*f+.001f)*size)+radial*(r*.34f);
                    var baseFold=root+radial*(.48f*r)+Vector3.up*(.3f*h);
                    var ridge=root+radial*(.72f*r)+Vector3.up*(.7f*h);
                    var tip=root+radial*((.81f+.11f*wave)*r)+Vector3.up*h+across*(w*.42f*wave);
                    int color=(i+phase)%4==0?0x519660:f>.78f || (i+phase)%3==0?sage:leaf;

                    // Écaille nervurée, bombée au centre, plus sombre au revers.
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        var side=across*sign;
                        var edge=(radial+side*.86f).normalized;
                        void Strip(Vector3 a,Vector3 b,float wa,float wb)
                        {
                            var l=a+(side-radial*.38f)*wa;
                            var u=b+(side-radial*.38f)*wb;
                            if(sign<0)
                            {
                                s.SmoothPanel(color,l,a,b,u,edge,radial,radial,edge);
                                s.SmoothPanel(deep,u,b,a,l,-edge,-radial,-radial,-edge);
                            }
                            else
                            {
                                s.SmoothPanel(color,a,l,u,b,radial,edge,edge,radial);
                                s.SmoothPanel(deep,b,u,l,a,-radial,-edge,-edge,-radial);
                            }
                        }
                        Strip(root,baseFold,.36f*w,w);
                        Strip(baseFold,ridge,w,.78f*w);
                        Strip(ridge,tip,.78f*w,.045f*w);
                    }
                    if(i%2==0)
                    {
                        s.Rod(sage,baseFold,ridge,.00049f*size,.00037f*size,5);
                        s.Rod(light,ridge,tip,.00037f*size,.00009f*size,5);
                    }
                    if((i+phase)%3==0)
                    {
                        var curl=ridge+size*(radial*.0036f+Vector3.up*.0038f);
                        var end=curl+size*(across*(.0035f*wave)+Vector3.up*.0032f-radial*.001f);
                        s.Rod(0xEDA54A,ridge,curl,.00071f*size,.00050f*size,5);
                        s.Rod(0xEDA54A,curl,end,.00050f*size,.00013f*size,5);
                    }
                }
            }
            Cluster(V(-.009f,.014f,.002f),-101,66,.93f,1);
            Cluster(V(.012f,.012f,.004f),76,55,.85f,2);
            Cluster(V(.009f,.011f,.012f),-27,62,.78f,3);
            Cluster(V(-.007f,.014f,-.009f),161,70,.82f,4);
            Cluster(V(-.004f,.016f,.001f),38,17,1.06f,5);
            s.FitFootprint(V(.102f,.064f,.087f));
            return s.Bake("Vrac · T2");
        }

        internal static GameObject LooseModel(Transform parent)
        {
            var t=Child(parent,"Vrac · T2");
            Render(t,assets.loose);
            return t.gameObject;
        }
    }
}
