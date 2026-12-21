using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        static void SanitairesStudio(Shape s)
        {
            const int chrome=0xC0C8C5, inox=0x939E9D, satin=0x828E8E;
            s.At(-9.56f,0,-7.45f);

            // Receveur extra-plat, joint, seuil doux et grille à fentes.
            s.Box(Shale,0,.009f,0,.807f,.012f,.808f,.005f);
            s.Box(Milk,0,.017f,0,.802f,.016f,.803f,.007f);
            for(int side=-1;side<=1;side+=2)
            {
                s.Box(Pearl,side*.386f,.025f,0,.027f,.015f,.8f,.007f);
                s.Box(Pearl,0,.025f,side*.386f,.751f,.015f,.027f,.007f);
            }
            for(int i=0;i<7;i++)
                s.Box(Pearl,-.246f+.082f*i,.025f,-.073f,.021f,.004f,.443f,.002f);
            s.Box(Tin,-.195f,.026f,.215f,.116f,.003f,.116f);
            s.Box(inox,-.195f,.028f,.215f,.108f,.002f,.108f);
            for(int i=-2;i<=2;i++)
                s.Box(Charcoal,-.195f+.018f*i,.0295f,.215f,.009f,.002f,.083f);
            for(int i=0;i<3;i++)
                s.Box(Undercoat,.275f+.018f*i,.0328f,.387f,.036f-.011f*i,.0005f,.002f,yaw:4*i);

            // Platines murales, deux croisillons en porcelaine et inverseur.
            const float axis=.337f;
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.097f;
                s.Rod(Tin,V(x,1,.453f),V(x,1,.402f),.045f,.041f);
                s.Rod(chrome,V(x,1,.402f),V(x,1,.387f),.041f,.024f);
                s.Rod(inox,V(x,1,.388f),V(x,1,.306f),.019f);
                s.Rod(satin,V(x,1,.314f),V(x,1,.285f),.025f,.017f);
                Vector3 hub=V(x,1,.282f);
                for(int i=0;i<2;i++)
                {
                    float a=side*.35f+i*PI*.5f;
                    var arm=V(.048f*Cos(a),.048f*Sin(a),0);
                    s.Rod(Milk,hub-arm,hub+arm,.008f);
                    for(int k=-1;k<=1;k+=2)
                    {
                        var end=hub+k*arm;
                        s.Oval(Milk,end.x,end.y,end.z,.01f,.01f,.01f,steps:10);
                    }
                }
                s.Rod(chrome,hub,hub-Vector3.forward*.014f,.016f);
                s.Rod(side<0?Clay:Deep,hub-Vector3.forward*.014f,hub-Vector3.forward*.016f,.011f);
            }
            s.Rod(inox,V(-.122f,1,axis),V(.122f,1,axis),.029f);
            s.Disc(satin,0,1.017f,axis,.027f,.071f);
            s.Disc(chrome,0,1.055f,axis,.03f,.014f);
            s.Disc(inox,0,1.514f,axis,.012f,.91f);
            s.Rod(inox,V(0,1.826f,.456f),V(0,1.826f,.402f),.033f,.028f);
            s.Rod(satin,V(0,1.826f,.412f),V(0,1.826f,axis),.012f);
            s.Disc(chrome,0,1.826f,axis,.017f,.034f);

            // Cintrage continu du tube vertical jusqu'à la potence de la pomme.
            const float elbow=.078f, start=1.969f;
            Vector3 Normal(int i,int j)
            {
                float a=i*PI/24,b=j*PI/8;
                return V(Cos(b),Sin(b)*Sin(a),Sin(b)*Cos(a));
            }
            Vector3 Point(int i,int j)
            {
                float a=i*PI/24;
                return V(0,start+elbow*Sin(a),axis-elbow+elbow*Cos(a))+.012f*Normal(i,j);
            }
            for(int i=0;i<12;i++)
            for(int j=0;j<16;j++)
                s.SmoothPanel(inox,Point(i,j),Point(i+1,j),Point(i+1,j+1),Point(i,j+1),
                    Normal(i,j),Normal(i+1,j),Normal(i+1,j+1),Normal(i,j+1));
            s.Rod(inox,V(0,start+elbow,axis-elbow),V(0,start+elbow,0),.012f,sides:16);
            s.Oval(chrome,0,start+elbow,0,.019f,.019f,.019f);
            s.Disc(satin,0,2.026f,0,.018f,.034f);
            s.Disc(inox,0,1.992f,0,.101f,.044f,.028f,40);
            s.Disc(chrome,0,1.97f,0,.105f,.012f,sides:40);
            s.Disc(satin,0,1.963f,0,.095f,.004f,sides:40);
            for(int ring=1;ring<=3;ring++)
            for(int i=0;i<ring*7;i++)
            {
                float a=(i+ring*.5f)*2*PI/(ring*7);
                float x=.026f*ring*Cos(a),z=.026f*ring*Sin(a);
                s.Panel(Charcoal,V(x-.003f,1.9605f,z),V(x,1.9605f,z-.003f),
                    V(x+.003f,1.9605f,z),V(x,1.9605f,z+.003f));
            }
            s.Disc(Tin,0,1.961f,0,.009f,.005f,sides:12);

            // Pare-douche autoportant en tôle cannelée. Le dos laisse libre
            // l'appui de fenêtre, le chant sud dégage le virage vers le lavabo.
            s.At(-9.135f,0,-7.265f);
            s.Box(Enamel,0,1.04f,0,.010f,2.028f,.355f);
            for(int side=-1;side<=1;side+=2)
            {
                s.Box(satin,0,1.04f,side*.182f,.034f,2.072f,.026f,.006f);
                s.Box(inox,0,1.04f+side*1.023f,0,.034f,.028f,.376f,.005f);
                s.Box(Zinc,0,.026f,side*.161f,.042f,.044f,.066f,.005f);
                Vector3 Rib(int k,float y)=>V(side*(.0095f+.0035f*Cos(k*PI/4)),y,
                    side*(k*.0055f-.176f));
                Vector3 Perpendicular(int k)=>V(side,0,.0035f*PI*Sin(k*PI/4)/.022f).normalized;
                for(int k=0;k<64;k++)
                {
                    var a=Perpendicular(k);
                    var b=Perpendicular(k+1);
                    s.SmoothPanel(Enamel,Rib(k,.022f),Rib(k,2.056f),
                        Rib(k+1,2.056f),Rib(k+1,.022f),a,a,b,b);
                }
                for(int i=0;i<3;i++)
                    s.Box(i==0?Rust:Undercoat,side*.0174f,.021f-.004f*i,side*.083f-.008f*i,
                        .001f,.0017f,.034f-.008f*i,pitch:3*i);
                for(int j=0;j<2;j++)
                    s.Rod(Tin,V(-.018f,.165f+1.75f*j,side*.182f),V(.018f,.165f+1.75f*j,side*.182f),.004f,sides:8);
            }

            WcStudio(s);
            s.At();
        }

        static void WcStudio(Shape s)
        {
            s.At(-8.342f,0,-7);
            const int chrome=0xC0C8C5;
            // Le centre de chaque ellipse glisse vers l'avant en remontant du
            // piédestal à la lunette. Les normales lissées suivent cette courbure.
            void Profil(int tone,params (float y,float x,float z,float depth)[] rows)
            {
                const int n=40;
                Vector3 Point(int k,int j)
                {
                    var row=rows[k];
                    float a=j*2*PI/n;
                    return V(row.x*Cos(a),row.y,row.z+row.depth*Sin(a));
                }
                Vector3 Normal(int k,int j)
                {
                    var up=Point(Min(k+1,rows.Length-1),j)-Point(Max(k-1,0),j);
                    var tangent=Point(k,j+1)-Point(k,j-1);
                    return Vector3.Cross(up,tangent).normalized;
                }
                int last=rows.Length-1;
                for(int i=0;i<last;i++)
                for(int j=0;j<n;j++)
                    s.SmoothPanel(tone,Point(i,j),Point(i+1,j),Point(i+1,j+1),Point(i,j+1),
                        Normal(i,j),Normal(i+1,j),Normal(i+1,j+1),Normal(i,j+1));
                var center=V(0,rows[last].y,rows[last].z);
                for(int j=0;j<n;j+=2)
                    s.Panel(tone,Point(last,j),center,Point(last,j+2),Point(last,j+1));
            }
            Profil(Milk,
                (.003f,.129f,-.353f,.191f),(.013f,.143f,-.353f,.199f),
                (.034f,.141f,-.353f,.197f),(.047f,.118f,-.353f,.176f),
                (.077f,.107f,-.352f,.163f),(.146f,.101f,-.357f,.156f),
                (.181f,.104f,-.376f,.164f),(.21f,.119f,-.402f,.19f),
                (.254f,.154f,-.422f,.226f),(.303f,.178f,-.423f,.245f),
                (.365f,.186f,-.424f,.251f),(.389f,.191f,-.424f,.254f),
                (.402f,.185f,-.424f,.246f),(.406f,.169f,-.424f,.222f));
            // Abattant fermé bleu nuit, joint creux et charnière nickelée.
            Profil(Carbon,(.405f,.156f,-.446f,.22f),(.414f,.181f,-.446f,.232f),
                (.427f,.182f,-.446f,.233f),(.432f,.158f,-.446f,.222f));
            Profil(Deep,(.431f,.169f,-.446f,.222f),(.436f,.185f,-.446f,.237f),
                (.449f,.184f,-.446f,.236f),(.457f,.172f,-.446f,.223f),
                (.461f,.135f,-.446f,.186f));
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.066f;
                s.Disc(chrome,x,.409f,-.219f,.019f,.013f);
                s.Box(Tin,x,.426f,-.246f,.027f,.026f,.052f,.005f);
                s.Rod(chrome,V(x-.024f,.44f,-.242f),V(x+.024f,.44f,-.242f),.012f);
                s.Disc(Tin,side*.103f,.027f,-.37f,.016f,.05f);
                s.Disc(Pearl,side*.103f,.054f,-.37f,.015f,.012f,.01f);
            }
            s.Rod(Tin,V(-.061f,.44f,-.242f),V(.061f,.44f,-.242f),.007f);

            // Petit réservoir en faïence accroché au mur, raccord à compression.
            s.Rod(WornSteel,V(0,.338f,-.261f),V(0,.338f,-.145f),.025f);
            s.Disc(WornSteel,0,.475f,-.145f,.025f,.276f);
            s.Oval(Tin,0,.338f,-.145f,.026f,.026f,.026f);
            s.Disc(chrome,0,.581f,-.145f,.032f,.032f);
            for(int side=-1;side<=1;side+=2)
                s.Box(Tin,side*.104f,.712f,-.044f,.034f,.14f,.08f,.006f);
            s.Box(Milk,0,.719f,-.147f,.368f,.249f,.14f,.025f);
            s.Box(Undercoat,0,.841f,-.147f,.363f,.008f,.14f,.003f);
            s.Box(Pearl,0,.859f,-.147f,.386f,.03f,.152f,.012f);
            s.Rod(Tin,V(-.112f,.779f,-.216f),V(-.112f,.779f,-.222f),.026f,.022f);
            s.Rod(chrome,V(-.112f,.779f,-.222f),V(-.112f,.779f,-.231f),.012f);
            s.Rod(WornSteel,V(-.112f,.779f,-.230f),V(-.156f,.765f,-.230f),.009f);
            s.Oval(Milk,-.163f,.763f,-.230f,.02f,.012f,.012f,roll:17);
        }
    }
}
