using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        static void FaienceStudio(Shape s)
        {
            // Derrière le carrelage, le mortier rejoint toutes les finitions du studio.
            // Le dernier rang passe sous la tablette de la fenêtre à 1,3425 m.
            s.Box(Flint,-8.92f,.002f,-7.9f,2.16f,.002f,1.8f);
            s.Box(Flint,-8.92f,.6685f,-7.016f,2.16f,1.337f,.036f);
            s.Box(Flint,-9.984f,.6685f,-7.9f,.036f,1.337f,1.8f);
            s.Box(Flint,-9.984f,1.776f,-7.45f,.036f,.878f,.9f);
            s.Box(Flint,-9.55f,1.776f,-7.016f,.9f,.878f,.036f);
            for(int i=0;i<12;i++)
            for(int j=0;j<10;j++)
            {
                float x=-9.91f+.18f*i,z=-7.09f-.18f*j;
                s.Box((i+j)%2==0?Limestone:Lime,x,.004f,z,.176f,.002f,.176f);
            }

            // Dos de la douche en faïence jusqu'au-dessus de la pomme.
            for(int row=0;row<12;row++)
            for(int i=0;i<12;i++)
            {
                if(row>=7&&i>=5)continue;
                float y=row<7?(row+.5f)*.191f:1.337f+(row-6.5f)*.1756f;
                float h=(row<7?.191f:.1756f)-.003f;
                int tone=row==6||row==0?Enamel:(row*7+i*5)%23==3?Lime:Chalk;
                s.Box(tone,-9.91f+.18f*i,y,-7.036f,.177f,h,.006f);
                if(i<10)s.Box(tone,-9.964f,y,-7.09f-.18f*i,.006f,h,.177f);
            }
            s.Box(Bone,-8.91f,1.193f,-7.04f,2.139f,.011f,.003f);
            s.Box(Bone,-9.96f,1.193f,-7.91f,.003f,.011f,1.78f);

            // Coupelle ajourée en fil nickelé et pain de savon usé contre le mur ouest.
            s.At(-9.961f,1.179f,-7.38f);
            s.Box(Tin,.007f,.042f,0,.019f,.069f,.132f,.008f);
            for(int k=-1;k<=1;k+=2)
            {
                s.Rod(Zinc,V(.017f,.046f,.044f*k),V(.021f,.046f,.044f*k),.006f);
                s.Rod(Tin,V(.012f,.021f,.076f*k),V(.127f,.021f,.076f*k),.005f);
            }
            s.Rod(WornSteel,V(.127f,.021f,-.076f),V(.127f,.021f,.076f),.005f);
            for(int j=-3;j<=3;j++)
            {
                float z=.021f*j;
                s.Rod(Tin,V(.011f,.016f,z),V(.034f,0,z),.0035f);
                s.Rod(Tin,V(.034f,0,z),V(.106f,0,z),.0035f);
                s.Rod(Tin,V(.106f,0,z),V(.127f,.021f,z),.0035f);
            }
            s.Box(Sand,.067f,.022f,.003f,.063f,.037f,.098f,.017f,yaw:-8);
            s.Box(Bone,.067f,.0404f,.003f,.022f,.001f,.049f,yaw:-8);
            s.At();
        }

        static void ServietteStudio(Shape s)
        {
            s.At(-7.927f,1.275f,-8.442f);
            // Tige et rosaces vissées, légèrement ternies.
            s.Rod(Tin,V(0,0,-.252f),V(0,0,.252f),.014f,sides:20);
            for(int k=-1;k<=1;k+=2)
            {
                float z=.251f*k;
                s.Rod(Zinc,V(.075f,0,z),V(.09f,0,z),.04f,.043f,24);
                s.Rod(WornSteel,V(0,0,z),V(.08f,0,z),.016f,.022f,20);
                s.Rod(Tin,V(-.023f,0,z),V(.006f,0,z),.021f,sides:20);
                s.Rod(Zinc,V(-.025f,0,z),V(-.022f,0,z),.007f);
                s.Box(Scuff,-.025f,0,z,.002f,.002f,.01f,pitch:k*19);
            }

            // Le tissu passe d’un seul tenant sur la barre. Le pan arrière est plus court.
            const int weave=Canvas|0x426963;
            const float r=.018f;
            Vector3 Drape(float u,float v)
            {
                float a=Clamp01(v)*PI;
                float weight=v<0?-v:Max(0,v-1);
                float ripple=Sin(17*u+.46f*weight)+.46f*Cos(33*u-.58f*weight);
                float x=-Cos(a)*(r+.002f*Sin(11*u))+.011f*weight*ripple;
                float y=r*Sin(a)-weight*((v<0?.456f:.358f)+.021f*u+.006f*ripple);
                float z=(u-.5f)*(.316f+.028f*weight)-.014f*weight;
                return V(x,y,z);
            }
            Vector3 Normal(float u,float v)
            {
                if(v>=0&&v<=1)return V(-Cos(PI*v),Sin(PI*v),0);
                return Vector3.Cross((Drape(u+.002f,v)-Drape(u-.002f,v))*250,
                    (Drape(u,v+.002f)-Drape(u,v-.002f))*250).normalized;
            }
            float[] rows={-1,-.985f,-.927f,-.909f,-.892f,-.846f,-.827f,-.81f,-.62f,-.42f,-.21f,0,
                .1f,.2f,.3f,.4f,.5f,.6f,.7f,.8f,.9f,1,1.25f,1.5f,1.75f,2};
            for(int j=0;j<rows.Length-1;j++)
            for(int i=0;i<32;i++)
            {
                float a=i/32f,b=(i+1)/32f,v=rows[j],w=rows[j+1];
                int ink=j==4?Ticking:j==2||j==6?Thread:j==0||i==0||i==31?Enamel:weave;
                s.SmoothPanel(ink,Drape(a,v),Drape(b,v),Drape(b,w),Drape(a,w),
                    Normal(a,v),Normal(b,v),Normal(b,w),Normal(a,w));
                // L'ourlet donne de l'épaisseur lorsque la serviette est vue du seuil.
                if(i==0||i==31)
                {
                    float u=i==0?0:1;
                    var edge=Drape(u,v);
                    var tip=Drape(u,w);
                    var inner=edge-Normal(u,v)*.004f;
                    var end=tip-Normal(u,w)*.004f;
                    if(i==0)s.Panel(Enamel,edge,tip,end,inner);
                    else s.Panel(Enamel,tip,edge,inner,end);
                }
            }
            s.At();
        }
    }
}
