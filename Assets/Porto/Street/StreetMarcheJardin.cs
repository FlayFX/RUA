using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Vues depuis les venelles, dans le repère de chaque mur. Les ouvertures
        // hautes du magasin sont dépolies, au-dessus des rayons. Aucune enseigne.
        void MarcheJardin(int face,float largeur)
        {
            const int zinc=0x34443e, sapin=0x214f47, pierre=0xb2aa94;
            B(0,.21f,-.024f,largeur,.42f,.06f,0x776d60);
            B(0,.442f,-.045f,largeur,.063f,.099f,pierre);
            B(0,3.362f,-.022f,largeur,.167f,.052f,sapin);
            B(0,3.27f,-.069f,largeur,.047f,.129f,zinc,Metal);
            float demi=largeur*.5f;
            foreach(int s in new[]{-1,1})B(s*(demi-.067f),1.855f,-.026f,.132f,2.82f,.075f,pierre);
            if(face==2)
            {
                foreach(int s in new[]{-1,1})
                {
                    float c=s*2.53f;
                    B(c,2.03f,-.023f,3.61f,1.665f,.056f,pierre);
                    B(c,2.03f,-.066f,3.46f,1.53f,.046f,sapin,Metal);
                    for(int i=-2;i<=2;i++)
                    {
                        float u=c+i*.674f;
                        for(int j=0;j<2;j++)
                        {
                            float y=1.328f+.721f*j;
                            int tint=(i+s+j)%3==0?0x577580:0x607b81;
                            Quad(V(u-.314f,y,-.09f),V(u-.314f,y+.678f,-.09f),
                                V(u+.314f,y+.678f,-.09f),V(u+.314f,y,-.09f),0x354e54,Gloss,tint);
                        }
                    }
                    B(c,1.197f,-.077f,3.67f,.086f,.151f,0xd8ceb6);
                    B(c,2.886f,-.058f,3.69f,.053f,.132f,zinc,Metal);
                }
                Treille(0,1.18f,4);
            }
            else if(face==1)
            {
                // Claustra de châtaignier, divisé comme les deux baies du fond.
                foreach(int s in new[]{-1,1})
                {
                    float x=s*1.73f;
                    B(x,1.829f,-.026f,3.23f,2.447f,.065f,0x293e35);
                    for(int i=-9;i<=9;i++)
                        B(x+i*.168f,1.829f,-.084f,.124f,2.407f,.063f,
                            i%3==0?0xb5804d:i%2==0?0x925d39:0x9f7049);
                    foreach(float y in new[]{.633f,3.03f})B(x,y,-.098f,3.25f,.064f,.139f,zinc,Metal);
                }
                Treille(-1.27f,1.66f,6);
                Treille(2.62f,1.18f,3);
            }
            else
            {
                // Rue de service, prises d’air et plomberie sur le mur extérieur.
                foreach(int s in new[]{-1,1})
                {
                    float x=s*1.76f;
                    B(x,2.451f,-.046f,2.53f,.903f,.097f,pierre);
                    B(x,2.451f,-.087f,2.39f,.784f,.039f,zinc,Metal);
                    for(int i=0;i<9;i++)
                        B(x,2.134f+i*.081f,-.126f,2.34f,.048f,.052f,0x526561,Metal);
                    B(x,2.91f,-.069f,2.61f,.052f,.134f,sapin,Metal);
                }
                B(-1.05f,1.073f,-.049f,1.114f,.867f,.11f,0x536563,Metal);
                for(int s=-1;s<=1;s+=2)
                {
                    float x=-1.05f+s*.27f;
                    B(x,1.073f,-.109f,.526f,.807f,.031f,0x9b9d8b,Metal);
                    B(-1.05f+s*.059f,1.11f,-.132f,.029f,.114f,.02f,Iron);
                    Shaft(x,.009f,-.065f,.66f,.023f,.023f,zinc,Metal);
                }
                Shaft(.003f,.106f,-.082f,3.161f,.038f,.038f,0x7b8679,Metal);
                foreach(float y in new[]{.63f,1.805f,2.948f})
                    B(0,y,-.082f,.135f,.054f,.093f,zinc,Metal);
            }

            void Treille(float x,float width,int count)
            {
                // Filins verticaux et lianes indépendantes. Chaque feuille est
                // repliée autour de sa nervure dans les deux sens d’éclairage.
                for(int k=0;k<count;k++)
                {
                    float u=x+width*((k+.5f)/count-.5f);
                    const float z=-.139f;
                    Shaft(u,.087f,z,2.914f,.006f,.006f,zinc,Metal,6);
                    float h=2.379f+.518f*Cos(k*2.1f+x);
                    Vector3 at=V(u,.085f,z);
                    for(int j=1;j<=20;j++)
                    {
                        float phase=j*.93f+k*1.31f+x;
                        var tip=V(u+.052f*Sin(phase),.085f+j*h*.05f,z-.01f);
                        Tube(at,tip,.012f,.008f,0x5b582a,Clay,5,false);
                        at=tip;
                        float s=j%2==0?1:-1;
                        var along=V(s*(.149f+.054f*Cos(phase)),.069f+.098f*Sin(phase*.67f),-.028f);
                        var cross=V(-along.y,along.x,0).normalized*.084f;
                        int green=(j+k)%3==0?0x497438:(j+k)%3==1?0x365c37:0x799149;
                        // Limbe recourbé, épaules larges à la base et pointe fine.
                        var left=at;var right=at;var fold=at;
                        for(int n=1;n<=6;n++)
                        {
                            float f=n/6f, arc=Sin(f*PI);
                            var vein=at+along*f+V(0,0,-.033f*arc);
                            var rim=at+along*f+V(0,-.016f*arc,.004f*arc);
                            var half=cross*(Mathf.Sqrt(Max(0,arc))*(1.28f-f*.95f));
                            var lo=rim+half;var hi=rim-half;
                            if(n==1)
                            {
                                Tri(at,lo,vein,green);Tri(at,vein,hi,Tone(green,.78f));
                            }
                            else if(n==6)
                            {
                                Tri(fold,left,at+along,green);
                                Tri(fold,at+along,right,Tone(green,.78f));
                            }
                            else
                            {
                                Quad(fold,left,lo,vein,green);
                                Quad(fold,vein,hi,right,Tone(green,.78f));
                            }
                            left=lo;right=hi;fold=vein;
                        }
                    }
                }
            }
        }
    }
}
