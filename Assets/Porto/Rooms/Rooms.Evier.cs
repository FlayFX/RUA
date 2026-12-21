using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // Inox embouti d'une seule pièce, dans le repère de Cuisine du fond.
        static void EvierStudio(Shape s)
        {
            const int chrome=0xC0C8C5, inox=0x939E9D, satin=0x828E8E, creux=0x697677;
            s.At(-6.21f,0,-7.361f);

            // Le parcours va du joint périphérique au fond. Chaque section garde
            // quatre flancs droits et sept segments par quart de cercle.
            const int count=32;
            var outer=new Vector3[count];
            var inner=new Vector3[count];
            void Section(int tint,float left,float right,float front,float back,float radius,float y)
            {
                for(int i=0;i<count;i++)
                {
                    int q=i/8;
                    float angle=(q+(i%8)/7f)*PI*.5f;
                    float x=(q==0||q==3)?right-radius:left+radius;
                    float z=q<2?back-radius:front+radius;
                    inner[i]=V(x+radius*Cos(angle),y,z+radius*Sin(angle));
                }
                if(tint!=0)
                    for(int i=0;i<count;i++)
                    {
                        int j=(i+1)%count;
                        s.Panel(tint,outer[i],inner[i],inner[j],outer[j]);
                    }
                (outer,inner)=(inner,outer);
            }
            Section(0,       -.350f,.770f,-.216f,.302f,.036f,.898f);
            Section(Charcoal,-.349f,.769f,-.215f,.301f,.035f,.903f);
            Section(satin,   -.347f,.767f,-.213f,.299f,.033f,.909f);
            Section(chrome,  -.343f,.763f,-.209f,.295f,.029f,.912f);
            Section(inox,    -.336f,.756f,-.202f,.288f,.026f,.912f);
            Section(satin,   -.332f,.752f,-.198f,.284f,.025f,.909f);

            void Basin(int tint,float x,float z,float radius,float y)
                =>Section(tint,-x,x,-z,z,radius,y);
            Basin(inox,  .307f,.173f,.064f,.909f);
            Basin(chrome,.300f,.166f,.057f,.907f);
            Basin(inox,  .296f,.162f,.053f,.902f);
            Basin(satin, .294f,.160f,.051f,.894f);
            Basin(satin, .282f,.148f,.050f,.768f);
            Basin(creux, .279f,.145f,.047f,.756f);
            Basin(creux, .272f,.138f,.040f,.747f);
            Basin(satin, .263f,.129f,.031f,.742f);
            Basin(satin, .252f,.118f,.020f,.740f);
            for(int i=0;i<count;i+=2)
                s.Panel(satin,outer[i],V(0,.740f,0),outer[(i+2)%count],outer[i+1]);

            // Bonde à panier, trop-plein sous le mélangeur.
            const float drain=.040f;
            s.Disc(creux,0,.740f,drain,.050f,.003f);
            s.Disc(inox,0,.742f,drain,.048f,.003f,.038f);
            s.Disc(Charcoal,0,.743f,drain,.034f,.002f);
            s.Disc(satin,0,.744f,drain,.030f,.002f);
            for(int i=0;i<10;i++)
            {
                float a=i*PI*.2f;
                s.Disc(Charcoal,.021f*Cos(a),.745f,drain+.021f*Sin(a),.0044f,.0015f,sides:8);
            }
            s.Disc(chrome,0,.746f,drain,.008f,.003f,.006f,12);
            s.Box(inox,0,.858f,.157f,.079f,.025f,.005f,.002f,pitch:5.44f);
            for(int i=-1;i<=1;i++)
                s.Box(Charcoal,.022f*i,.858f,.154f,.017f,.008f,.002f,pitch:5.44f);

            // Nervures à pente douce vers le bac et fines traces d'ustensiles.
            for(int i=0;i<8;i++)
            {
                float z=-.146f+.052f*i;
                s.Box(inox,.530f,.910f,z,.375f,.013f,.026f,.006f,roll:.85f);
            }
            for(int i=0;i<4;i++)
                s.Box(i==2?Tin:satin,.520f+.024f*i,.9093f,-.122f+.0016f*i,
                      .066f-.009f*i,.0007f,.0009f,yaw:3-i);

            // Deux croisillons en métal, pastilles chaude et froide, joints foncés.
            const float tap=.244f;
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.112f;
                s.Disc(Zinc,x,.911f,tap,.033f,.006f);
                s.Disc(inox,x,.922f,tap,.032f,.017f,.020f);
                s.Disc(satin,x,.940f,tap,.019f,.021f);
                s.Disc(chrome,x,.963f,tap,.013f,.028f,.017f);
                for(int i=0;i<2;i++)
                {
                    float a=side*.27f+i*PI*.5f;
                    Vector3 v=V(Cos(a),0,Sin(a))*.043f, p=V(x,.966f,tap);
                    s.Rod(inox,p-v,p+v,.007f);
                }
                s.Disc(side<0?Clay:Deep,x,.978f,tap,.011f,.003f, sides:16);
            }
            s.Disc(Zinc,0,.911f,tap,.040f,.006f);
            s.Disc(inox,0,.924f,tap,.038f,.021f,.026f);
            s.Disc(satin,0,.956f,tap,.025f,.044f,.020f);
            s.Disc(chrome,0,.976f,tap,.022f,.009f);

            // Tube cintré continu, sans bouchons ni joints dans la courbe.
            const float bend=.102f, shoulder=1.124f, tube=.013f;
            s.Disc(inox,0,(shoulder+.980f)*.5f,tap,tube,shoulder-.980f);
            Vector3 Spout(int i,int j)
            {
                float a=i*PI/24,b=j*PI/12;
                float r=bend+tube*Sin(b);
                return V(tube*Cos(b),shoulder+r*Sin(a),tap-bend+r*Cos(a));
            }
            Vector3 Normal(int i,int j)
            {
                float a=i*PI/24,b=j*PI/12;
                return V(Cos(b),Sin(a)*Sin(b),Cos(a)*Sin(b));
            }
            for(int i=0;i<24;i++)
            for(int j=0;j<24;j++)
                s.SmoothPanel(inox,Spout(i,j),Spout(i+1,j),Spout(i+1,j+1),Spout(i,j+1),
                    Normal(i,j),Normal(i+1,j),Normal(i+1,j+1),Normal(i,j+1));
            s.Disc(inox,0,1.112f,drain,tube,.024f);
            s.Disc(satin,0,1.096f,drain,.017f,.010f,.014f);
            s.Disc(chrome,0,1.084f,drain,.017f,.015f);
            s.Disc(Charcoal,0,1.076f,drain,.013f,.002f);
            s.At();
        }
    }
}
