using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // Deux étals bas. Garder l'axe de la caisse libre sur 3,22 m et au moins
        // un mètre entre ces meubles, les rayons muraux et le dos des vitrines.
        static void MarketIsland(Transform shop,bool bread)
        {
            float x=bread?8.22f:3.78f;
            var island=Child(shop,bread?"Fournil":"Primeur",V(x,0,9.29f));
            var s=new Shape();
            Solid(island,V(0,.508f,0),V(1.22f,1.016f,1.16f));
            Solid(island,V(0,bread?1.288f:1.156f,.272f),V(1.165f,bread?.544f:.28f,.544f));

            // Plinthe de zinc et habillage de chêne sur châssis peint.
            s.Box(Charcoal,0,.082f,0,1.11f,.164f,1.055f,.021f);
            s.Box(Pine,0,.447f,0,1.176f,.62f,1.126f,.024f);
            for(int side=-1;side<=1;side+=2)
            {
                for(int j=-4;j<=4;j++)
                {
                    s.Box(j%3==1?Rosewood:Oak,j*.122f,.437f,side*.562f,.109f,.516f,.034f);
                    s.Box(j%3==1?Rosewood:Oak,side*.586f,.437f,j*.119f,.034f,.516f,.108f);
                }
                s.Box(Tin,0,.161f,.561f*side,1.195f,.041f,.028f,.005f);
                s.Box(Pine,0,.451f,side*.584f,.936f,.243f,.042f,.017f);
                Lettering(island,bread?"FOURNIL":"FRUITS",0,.451f,side*.611f,.745f,.143f,Milk,side<0?0:180);
            }
            s.Box(Tin,0,.74f,0,1.22f,.064f,1.16f,.012f);
            s.Box(Walnut,0,.879f,.27f,1.155f,.214f,.534f,.014f);
            var rng=new System.Random(bread?7731:4927);
            float RandomShift()=>(float)rng.NextDouble()-.5f;
            for(int row=0;row<2;row++)
            {
                float z=row==0?-.276f:.274f;
                float y=row==0?.772f:.986f;
                for(int col=0;col<2;col++)
                {
                    float center=col==0?-.291f:.291f;
                    s.At(center,y,z);
                    s.Box(Undercoat,0,.019f,0,.57f,.038f,.519f);
                    // Les tasseaux s'encastrent dans les quatre rebords de la cagette.
                    for(int j=-1;j<=1;j+=2)
                    {
                        s.Box(Ash,0,.081f,j*.25f,.57f,.112f,.021f,.004f);
                        s.Box(Ash,j*.273f,.081f,0,.023f,.112f,.482f,.004f);
                        for(int k=-1;k<=1;k+=2)
                            s.Box(Oak,j*.253f,.085f,k*.229f,.038f,.17f,.034f,.004f);
                    }
                    if(bread)
                    {
                        if(row==1)
                        {
                            // Baguettes dans leur cornet kraft, trois entailles sur chaque croûte.
                            for(int i=-1;i<=1;i++)
                            {
                                float u=i*.158f;
                                s.Disc(Sand,u,.156f,.027f,.059f,.236f,.079f,16);
                                s.Disc(Pine,u,.176f,.027f,.073f,.032f,.076f,16);
                                s.Oval(i==0?0xcf823d:0xd5914e,u,.328f,.027f,.061f,
                                    .235f+.027f*RandomShift(),.063f,pitch:12,roll:i*-3,steps:16);
                                for(int j=0;j<3;j++)
                                    s.Box(Bone,u+i*.004f,.342f+.055f*j,-.031f+j*.018f,.067f,.012f,.013f,
                                          pitch:12,roll:24);
                            }
                        }
                        else
                        {
                            for(int a=-1;a<=1;a+=2)
                            for(int b=-1;b<=1;b+=2)
                            {
                                float u=a*.123f,v=b*.111f;
                                s.Oval(col==0?0xcf823d:0xbb713e,u,.112f,v,.12f,.081f,.103f,steps:16);
                                for(int j=-1;j<=1;j+=2)
                                    s.Box(Sand,u+.034f*j,.188f,v,.016f,.008f,.11f,yaw:24);
                            }
                        }
                    }
                    else
                    {
                        int peel=row==0?(col==0?0xaa4434:0xd88d2d):(col==0?0x809142:0xdbb140);
                        for(int a=-1;a<=1;a++)
                        for(int b=-1;b<=1;b++)
                        {
                            float u=a*.158f+.008f*RandomShift(),v=b*.147f+.012f*RandomShift();
                            float h=.069f+.009f*RandomShift();
                            s.Oval(peel,u,h+.038f,v,.075f,h,.071f,steps:12);
                            if(col==0)
                            {
                                float top=2*h+.035f;
                                s.Rod(Walnut,V(u,top,v),V(u+.008f,top+.025f,v),.004f,sides:6);
                                s.Oval(Bottle,u-.018f,top+.011f,v,.027f,.006f,.014f,roll:20,steps:8);
                            }
                        }
                        for(int j=-1;j<=1;j+=2)
                            s.Oval(peel,.077f*j,.194f,.071f*j,.074f,.068f,.068f,steps:12);
                    }
                    s.Box(Charcoal,0,.094f,-.267f,.192f,.084f,.013f,.005f);
                    s.Box(Bone,-.018f,.102f,-.275f,.111f,.012f,.005f);
                    s.Box(Bone,-.037f,.078f,-.275f,.073f,.008f,.005f);
                    s.At();
                }
            }
            s.Finish(island);
        }

        static void MarketFixtures(Transform shop,Shape s)
        {
            // Rails à diffuseurs opales. Les quatre lumières de la boutique conservent
            // la baisse de puissance commandée par la grille à la fermeture.
            for(int i=-1;i<=1;i++)
            for(int j=0;j<2;j++)
            {
                float x=6+i*2.377f,z=8.038f+j*3.778f;
                for(int k=-1;k<=1;k+=2)
                    s.Rod(Tin,V(x,3.41f,z+.842f*k),V(x,3.156f,z+.842f*k),.017f);
                s.Box(Charcoal,x,3.137f,z,.268f,.089f,2.352f,.018f);
                s.Box(Glow|0xebe7d8,x,3.086f,z,.232f,.049f,2.277f,.015f);
                s.Box(Tin,x,3.059f,z,.013f,.01f,2.271f);
            }
            // Revers du linteau, visible depuis les caisses.
            s.Box(Charcoal,6,2.916f,6.239f,1.088f,.289f,.098f,.027f);
            s.Box(Jade,6,2.916f,6.292f,1.021f,.229f,.017f);
            Lettering(shop,"SORTIE",6,2.916f,6.307f,.778f,.157f,Milk,180);
        }

        static void CheckoutDetails(Shape s)
        {
            // Tiroir, cordon et douchette. La zone en verre du scanner est affleurante.
            s.Box(Charcoal,-.752f,.999f,.033f,.536f,.078f,.511f,.013f);
            s.Box(Tin,-.752f,1.002f,.294f,.492f,.05f,.013f,.004f);
            s.Box(Ink,-.752f,1.002f,.304f,.138f,.018f,.011f);
            s.Box(Tin,-.092f,.963f,-.196f,.31f,.008f,.233f,.003f);
            s.Box(Deep,-.092f,.971f,-.196f,.263f,.009f,.181f,.003f);
            s.Box(Clay,-.092f,.977f,-.196f,.216f,.004f,.005f);
            s.Rod(Tin,V(-1.23f,.96f,.032f),V(-1.23f,1.12f,.032f),.018f);
            s.Disc(Charcoal,-1.23f,.977f,.032f,.091f,.034f);
            s.Box(Ink,-1.23f,1.153f,.032f,.113f,.114f,.156f,.019f,pitch:16);
            s.Box(Charcoal,-1.23f,1.173f,-.044f,.092f,.082f,.019f,.008f,pitch:16);
            s.Box(Clay,-1.23f,1.177f,-.054f,.062f,.009f,.008f,pitch:16);
            s.Rod(Charcoal,V(-1.23f,.978f,.108f),V(-1.013f,.978f,.194f),.005f);

            // Petit présentoir de comptoir en deux niveaux, placé hors du visage du vendeur.
            s.At(1.115f,.96f,.022f);
            s.Box(Ink,0,.023f,0,.485f,.046f,.371f,.008f);
            s.Box(Pine,0,.159f,.168f,.484f,.318f,.038f,.009f);
            s.Box(Tin,0,.102f,.075f,.455f,.116f,.137f);
            for(int row=0;row<2;row++)
            {
                float z=row==0?-.093f:.078f,y=row==0?.046f:.16f;
                s.Box(Undercoat,0,y+.021f,z-.066f,.475f,.048f,.016f);
                for(int j=-2;j<=2;j++)
                {
                    int wrapper=row==0?(j<0?Jade:Blue):(j<1?Clay:Brass);
                    float u=.086f*j;
                    s.Box(wrapper,u,y+.064f,z,.077f,.128f,.095f,.004f);
                    s.Box(Milk,u,y+.083f,z-.05f,.065f,.027f,.006f,roll:11);
                    s.Box(Ink,u,y+.127f,z,.076f,.005f,.021f);
                }
            }
            s.At();
        }
    }
}
