using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        static void VasqueStudio(Shape s)
        {
            // Repère du meuble, face à l'est. La bonde est l'origine au sol.
            const float x=-9.725f,z=-8.412f;
            const int chrome=0xC0C8C5,inox=0x939E9D,satin=0x828E8E;
            s.At(x,0,z);

            // Caisson suspendu aux carreaux, joint sombre et portes en tôle émaillée.
            s.Box(Zinc,-.082f,.476f,0,.317f,.534f,.566f,.012f);
            s.Box(Enamel,-.082f,.221f,0,.317f,.028f,.572f,.007f);
            s.Box(Enamel,-.078f,.727f,0,.324f,.029f,.565f,.005f);
            for(int side=-1;side<=1;side+=2)
            {
                s.Box(Enamel,.086f,.472f,side*.14f,.021f,.471f,.273f,.008f);
                s.Box(satin,.111f,.635f,side*.041f,.03f,.033f,.021f,.005f);
                s.Rod(chrome,V(.124f,.612f,side*.041f),V(.124f,.658f,side*.041f),.01f);
                for(int end=-1;end<=1;end+=2)
                    s.Disc(Tin,.124f,.635f+.023f*end,side*.041f,.011f,.005f,sides:16);
                for(int j=0;j<2;j++)
                    s.Disc(Tin,.093f,.333f+.271f*j,.27f*side,.009f,.051f,sides:12);
            }
            // Les éclats autour des prises reprennent la peinture de la cuisine.
            s.At(x,0,z,-90);
            EnamelWear(s,-.14f,.472f,-.097f,.266f,.47f,109);
            EnamelWear(s,.14f,.472f,-.097f,.266f,.47f,337);
            s.At(x,0,z);

            // Profil fermé sur la bonde. Les coins du rebord rectangulaire se
            // prolongent dans le bol ovale, les normales sont lissées dans les deux axes.
            const int count=40;
            var profile=new (float y,float back,float front,float half,float rx,float rz)[]
            {
                (.741f,-.238f,.099f,.282f,.027f,.027f),
                (.750f,-.238f,.108f,.286f,.030f,.034f),
                (.779f,-.238f,.144f,.297f,.036f,.040f),
                (.801f,-.238f,.157f,.302f,.038f,.043f),
                (.830f,-.238f,.162f,.304f,.040f,.044f),
                (.879f,-.238f,.165f,.305f,.041f,.045f),
                (.893f,-.237f,.162f,.302f,.041f,.045f),
                (.899f,-.232f,.156f,.298f,.041f,.045f),
                (.900f,-.226f,.151f,.293f,.041f,.045f),
                (.900f,-.140f,.138f,.253f,.113f,.224f),
                (.898f,-.136f,.134f,.249f,.112f,.222f),
                (.892f,-.132f,.130f,.245f,.111f,.220f),
                (.875f,-.128f,.126f,.241f,.110f,.217f),
                (.833f,-.119f,.116f,.229f,.107f,.211f),
                (.805f,-.106f,.104f,.207f,.099f,.195f),
                (.783f,-.089f,.089f,.174f,.085f,.166f),
                (.769f,-.063f,.063f,.125f,.061f,.119f),
                (.765f,-.042f,.042f,.083f,.041f,.081f),
                (.765f,-.031f,.031f,.031f,.030f,.030f),
                (.760f,-.027f,.027f,.027f,.026f,.026f)
            };
            var points=new Vector3[count*profile.Length];
            var normals=new Vector3[points.Length];
            for(int i=0;i<count;i++)
            {
                int q=i/10;
                float a=PI*.5f*(q+i%10/9f);
                for(int row=0;row<profile.Length;row++)
                {
                    var r=profile[row];
                    float dx=q==0||q==3?r.front-r.rx:r.back+r.rx;
                    float dz=q<2?r.half-r.rz:r.rz-r.half;
                    points[row*count+i]=V(dx+r.rx*Cos(a),r.y,dz+r.rz*Sin(a));
                }
                for(int row=0;row<profile.Length;row++)
                {
                    int k=row*count+i;
                    var r=profile[row];
                    var up=Vector3.zero;
                    if(row>0)up+=(points[k]-points[k-count]).normalized;
                    if(row<profile.Length-1)up+=(points[k+count]-points[k]).normalized;
                    var tangent=V(-r.rx*Sin(a),0,r.rz*Cos(a));
                    normals[k]=Vector3.Cross(up,tangent).normalized;
                }
            }
            for(int row=0;row<profile.Length-1;row++)
            for(int i=0;i<count;i++)
            {
                int a=row*count+i,b=a+count,d=row*count+(i+1)%count,c=d+count;
                s.SmoothPanel(Pearl,points[a],points[b],points[c],points[d],
                    normals[a],normals[b],normals[c],normals[d]);
            }

            // Grille en retrait et collerette conique autour de l'orifice.
            Vector3 Drain(int i,float r,float y)=>V(r*Cos(i*PI/16),y,r*Sin(i*PI/16));
            for(int i=0;i<32;i++)
            {
                void Ring(int tint,float r0,float y0,float r1,float y1)=>
                    s.Panel(tint,Drain(i,r0,y0),Drain(i,r1,y1),Drain(i+1,r1,y1),Drain(i+1,r0,y0));
                Ring(inox,.028f,.758f,.032f,.7655f);
                Ring(chrome,.032f,.7655f,.024f,.7665f);
                Ring(inox,.024f,.7665f,.020f,.765f);
                Ring(Zinc,.020f,.765f,.020f,.751f);
            }
            s.Disc(Soot,0,.751f,0,.021f,.002f,sides:32);
            for(int i=0;i<4;i++)
                s.Rod(satin,Drain(4*i,.021f,.763f),Drain(4*i+16,.021f,.763f),.0018f,sides:8);
            s.Disc(chrome,0,.765f,0,.005f,.008f,.004f,16);
            s.Box(inox,-.122f,.852f,0,.005f,.019f,.049f,.002f,roll:12);
            s.Box(Zinc,-.119f,.852f,0,.003f,.011f,.041f,.001f,roll:12);

            // Mitigeur chromé à levier court, avec bagues, mousseur et index bicolore.
            const float tap=-.184f;
            s.Disc(Zinc,tap,.901f,0,.033f,.004f,sides:32);
            s.Disc(chrome,tap,.906f,0,.032f,.007f,.026f,32);
            s.Disc(inox,tap,.964f,0,.023f,.113f,.022f,32);
            s.Disc(Zinc,tap,1.022f,0,.022f,.005f,sides:32);
            s.Disc(chrome,tap,1.038f,0,.023f,.027f,.02f,32);
            s.Box(chrome,-.124f,1.067f,0,.159f,.017f,.039f,.008f,roll:20);
            s.Box(inox,-.111f,.991f,0,.146f,.025f,.037f,.009f,roll:-4);
            s.Disc(satin,-.056f,.974f,0,.015f,.017f);
            s.Disc(chrome,-.056f,.963f,0,.016f,.008f);
            s.Disc(Zinc,-.056f,.959f,0,.011f,.002f);
            s.Box(Deep,-.163f,1.038f,-.006f,.004f,.006f,.011f);
            s.Box(Clay,-.163f,1.038f,.006f,.004f,.006f,.011f);

            // Armoire à glace fixe, cadre embouti et tube dépoli sur deux pattes.
            s.Box(Zinc,-.22f,1.57f,0,.102f,.786f,.566f,.017f);
            s.Box(inox,-.169f,1.57f,0,.018f,.779f,.561f,.008f);
            s.Box(Steel,-.159f,1.57f,0,.009f,.754f,.533f,.004f);
            s.Box(0x91ABB0,-.153f,1.57f,0,.007f,.748f,.527f,.003f);
            // Reflets fixes de la réglette dans le tain.
            s.Panel(chrome,V(-.149f,1.805f,-.256f),V(-.149f,1.852f,-.256f),
                V(-.149f,1.935f,-.094f),V(-.149f,1.935f,-.002f));
            s.Panel(inox,V(-.149f,1.774f,-.256f),V(-.149f,1.786f,-.256f),
                V(-.149f,1.935f,.038f),V(-.149f,1.935f,.062f));
            s.Box(Tin,-.165f,1.173f,0,.174f,.015f,.568f,.005f);
            s.Box(chrome,-.08f,1.184f,0,.008f,.018f,.564f,.003f);
            for(int i=-1;i<=1;i+=2)
            {
                float p=i*.238f;
                s.Box(Zinc,-.177f,1.985f,p,.055f,.074f,.033f,.006f);
                s.Rod(Tin,V(-.177f,2.013f,p),V(-.119f,2.013f,p),.011f);
                s.Rod(chrome,V(-.121f,2.013f,p-.016f),V(-.121f,2.013f,p+.016f),.026f,sides:24);
            }
            s.Rod(Glow|Pearl,V(-.121f,2.013f,-.223f),V(-.121f,2.013f,.223f),.019f,sides:32);
            s.At();
        }
    }
}
