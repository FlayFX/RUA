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
            var prop=Child(shop,"Bassine · F02",V(1.39f,.04f,6.44f));
            DrumProp=prop.gameObject;
            DrumBase=prop.position;
            TrialDrum=OpenStudy(prop,1);
            Solid(prop,V(0,.263f,0),V(.8f,.526f,.8f));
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

        // Échantillons provisoires T05, T01 et T07 sur la paume, dans le sac et le catalogue.
        static Mesh LooseSample()
        {
            var s=new Shape();
            DrawFlower(s,4,V(-.018f,.013f,-.01f),V(-.041f,.047f,.022f),.015f,false);
            DrawFlower(s,0,V(.005f,.015f,-.02f),V(.024f,.046f,.013f),.016f,false);
            DrawFlower(s,6,V(-.009f,.021f,.004f),V(.018f,.039f,.04f),.014f,false);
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
