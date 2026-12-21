using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Maison des Forges. La salle sert aussi aux expositions des associations.
        void MobilierForges()
        {
            const int chene=0xd8a36d, miel=0xb47b4e, noyer=0x75482f, bleu=0x164749, mer=0x317f7c,
                menthe=0x80bdb1, craie=0xffebcb, terre=0xb95338, or=0xe7a131, graphite=0x253237;
            const float seuil=.2f, fond=5.95f, libre=3.85f, bord=5.28f;
            int[] gamme={terre,or,craie,mer,bleu,menthe};
            foreach(int s in new[]{-1,1})
            {
                Solid(s*(libre+bord)/2,1.19f,(fond+seuil)/2,bord-libre,2.38f,fond-seuil);
                // Les deux enfilades basses relient les extrémités du comptoir aux banquettes.
                B(s*3.72f,.422f,6.38f,3.12f,.774f,.8f,bleu);
                B(s*3.72f,.828f,6.38f,3.12f,.05f,.86f,chene);
                for(int j=0;j<5;j++)
                {
                    float x=s*(2.5f+j*.616f);
                    B(x,.474f,5.977f,.602f,.624f,.035f,mer);
                    B(x,.683f,5.955f,.146f,.024f,.017f,chene);
                }
                Planter(s*3.36f,.853f,6.38f,.218f,0);
                Planter(s*4.31f,.853f,6.38f,.287f,s);
                B(s*4.25f,1.67f,8.712f,2.06f,3.32f,.13f,bleu);
                for(int j=0;j<14;j++)B(s*(3.3f+j*.146f),1.67f,8.632f,.088f,3.33f,.075f,chene);
                Suspension(s*2.54f,2.25f,s<0?terre:mer);
                owner.Lights.Showcase(group.TransformPoint(V(s*2.54f,2.61f,2.25f)),
                    group.forward*.54f+group.right*(s*.47f),false);
            }
            Solid(0,.534f,6.368f,bord*2,1.064f,.836f);
            Comptoir();
            Fresque();
            Lecture();
            Atelier();
            Suspension(0,5.51f,or);
            owner.Lights.Lantern(group.TransformPoint(V(0,2.55f,5.51f)));

            void Suspension(float x,float z,int emaille)
            {
                Shaft(x,3.374f,z,.078f,.108f,.108f,graphite,Metal);
                Shaft(x,3.01f,z,.38f,.01f,.01f,graphite);
                Shaft(x,2.85f,z,.17f,.111f,.071f,emaille,Gloss,24);
                Shaft(x,2.705f,z,.16f,.336f,.11f,emaille,Gloss,32);
                Shaft(x,2.687f,z,.021f,.34f,.34f,graphite,Metal,32);
                Shaft(x,2.679f,z,.01f,.312f,.312f,craie,Glow,32);
                Oval(V(x,2.678f,z),V(.117f,.062f,.117f),craie,Glow,16);
            }

            void Comptoir()
            {
                // Tasseaux qui suivent un cintre continu. Le plateau vient coiffer le chant.
                const int n=42;
                const float pas=4.5f/n;
                float Arc(float x)=>fond+.048f*x*x;
                for(int i=0;i<n;i++)
                {
                    float x=i*pas-2.25f, u=x+pas, z=Arc(x), t=Arc(u);
                    void Chant(float y,float h,float recul,int ton)
                    {
                        Quad(V(x,y,z+recul),V(x,y+h,z+recul),V(u,y+h,t+recul),V(u,y,t+recul),ton);
                    }
                    Chant(.04f,.96f,.045f,noyer);
                    Chant(.984f,.083f,0,craie);
                    Quad(V(x,1.067f,z),V(x,1.067f,6.78f),V(u,1.067f,6.78f),V(u,1.067f,t),craie);
                    B(x+pas/2,.549f,Arc(x+pas/2)+.044f,.089f,.846f,.063f,i%3==0?miel:chene);
                }
                B(0,.552f,6.538f,4.496f,1.02f,.479f,miel);
                B(0,1.025f,6.494f,4.497f,.076f,.567f,craie);
                B(-.52f,1.086f,6.454f,.321f,.033f,.18f,graphite);
                B(-.52f,1.206f,6.492f,.062f,.228f,.054f,graphite,Metal);
                B(-.52f,1.382f,6.496f,.52f,.303f,.041f,graphite);
                B(-.52f,1.362f,6.463f,.182f,.113f,.031f,0x404748);
                for(int i=0;i<4;i++)
                {
                    B(1.39f,1.079f+i*.024f,6.29f,.334f,.024f,.256f,i%2==0?mer:craie);
                }
                B(1.39f,1.166f,6.29f,.327f,.008f,.249f,terre);
                B(1.39f,1.171f,6.29f,.203f,.005f,.058f,craie);
                Planter(-1.72f,1.067f,6.436f,.124f,-1);
            }

            // Panneau peint au fond du hall. Le soleil sur les toits du canal.
            void Fresque()
            {
                B(0,1.694f,8.738f,6.51f,3.32f,.08f,bleu);
                B(0,2.095f,8.655f,5.904f,1.93f,.108f,chene);
                B(0,2.095f,8.597f,5.804f,1.83f,.023f,menthe);
                Tube(V(.81f,2.339f,8.59f),V(.81f,2.339f,8.568f),.526f,.526f,or,Clay,44);
                for(int j=0;j<10;j++)
                {
                    float x=(j-4.5f)*.572f,y=1.89f+.19f*Cos(j*1.54f);
                    B(x,(y+1.47f)*.5f,8.558f,.566f,y-1.47f,.016f,gamme[(j*5+2)%6]);
                    Tri(V(x-.3f,y,8.542f),V(x+.06f,y+.262f,8.542f),V(x+.3f,y,8.542f),j%3==0?terre:bleu);
                    for(int k=0;k<2;k++)B(x-.12f+k*.24f,y-.112f,8.545f,.068f,.142f,.011f,j%2==0?bleu:craie);
                }
                B(0,1.355f,8.547f,5.78f,.235f,.044f,mer);
                for(int j=0;j<13;j++)B(-2.63f+.437f*j,1.338f+.059f*Sin(j*2),8.52f,.246f,.025f,.012f,j%4==0?or:menthe);
            }

            void Lecture()
            {
                // Alcôve en chêne entre deux bibliothèques. Dossiers en feutre.
                B(-4.584f,.195f,3.075f,1.34f,.316f,5.75f,noyer);
                B(-4.565f,.349f,3.075f,1.43f,.068f,5.75f,chene);
                B(-5.128f,1.505f,3.075f,.288f,2.363f,5.75f,bleu);
                B(-4.965f,1.64f,3.075f,.087f,1.912f,2.788f,mer);
                for(int i=0;i<4;i++)
                {
                    float z=2.085f+i*.66f;
                    B(-4.39f,.442f,z,1.065f,.127f,.65f,terre);
                    Oval(V(-4.388f,.493f,z),V(.521f,.048f,.318f),0xd77351);
                    B(-4.816f,.774f,z,.231f,.581f,.653f,terre);
                    Tube(V(-4.816f,1.063f,z-.327f),V(-4.816f,1.063f,z+.327f),.114f,.114f,terre,Clay,16);
                }
                // Trois médaillons au-dessus de l'assise.
                for(int j=0;j<3;j++)
                {
                    float z=2.45f+j*.625f;
                    Tube(V(-4.934f,1.81f,z),V(-4.855f,1.81f,z),.238f,.238f,chene,Clay,28);
                    Tube(V(-4.856f,1.81f,z),V(-4.85f,1.81f,z),.206f,.206f,gamme[j],Clay,28);
                    float a=j*.79f-.58f;
                    Tube(V(-4.837f,1.81f-.138f*Sin(a),z-.138f*Cos(a)),V(-4.837f,1.81f+.138f*Sin(a),z+.138f*Cos(a)),
                        .019f,.019f,bleu,Clay,8);
                }
                B(-4.626f,2.572f,3.075f,1.227f,.102f,5.75f,chene);
                B(-4.564f,2.512f,3.075f,.037f,.024f,2.477f,craie,Glow);
                foreach(int s in new[]{-1,1})
                {
                    float z=3.075f+s*2.117f;
                    B(-4.311f,1.447f,z,.046f,2.155f,1.48f,noyer);
                    for(int j=-1;j<=1;j+=2)B(-4.592f,1.45f,z+.724f*j,1.334f,2.155f,.061f,chene);
                    for(int j=0;j<5;j++)
                    {
                        float y=.383f+j*.43f;
                        if(j>0)B(-4.118f,y-.022f,z,.43f,.045f,1.414f,chene);
                        if((j==1&&s<0)||(j==3&&s>0))
                        {
                            for(int k=0;k<3;k++)
                            {
                                float a=z+.452f*(k-1);
                                B(-4.106f,y+.155f,a,.32f,.31f,.413f,mer);
                                B(-4.101f,y+.313f,a,.342f,.043f,.428f,menthe);
                                B(-3.941f,y+.193f,a,.015f,.072f,.127f,craie);
                            }
                        }
                        else
                        {
                            // Dos de livres et exemplaires présentés de face.
                            for(int k=0;k<10;k++)
                            {
                                int m=j*7+k+2+s;
                                float h=.248f+.097f*Abs(Sin(m*2.51f));
                                float p=z+s*(-.638f+k*.092f);
                                B(-4.126f,y+h/2,p,.28f,h,.085f,gamme[m%6]);
                                if(k%3==1)B(-3.981f,y+h-.068f,p,.015f,.019f,.082f,craie);
                            }
                            float u=z+s*.425f;
                            B(-4.035f,y+.14f,u,.088f,.28f,.245f,gamme[j]);
                            B(-3.984f,y+.14f,u,.013f,.278f,.245f,gamme[j+1]);
                            B(-3.973f,y+.204f,u,.013f,.038f,.163f,bleu);
                            Tube(V(-3.974f,y+.094f,u),V(-3.963f,y+.094f,u),.06f,.06f,craie,Clay,16);
                        }
                    }
                }
            }

            void Atelier()
            {
                // Établi filant. Les tabourets sont rentrés jusqu'au bord du plateau.
                B(4.808f,.407f,3.075f,.914f,.742f,5.75f,miel);
                B(4.565f,.803f,3.075f,1.43f,.074f,5.75f,chene);
                for(int j=0;j<3;j++)
                {
                    float z=1.155f+j*1.93f;
                    B(4.332f,.41f,z,.055f,.646f,1.85f,terre);
                    for(int k=0;k<3;k++)B(4.301f,.229f+k*.2f,z,.034f,.025f,.435f,chene);
                    Shaft(4.09f,.469f,z,.054f,.224f,.224f,mer,Gloss,24);
                    for(int k=0;k<3;k++)
                    {
                        Vector3 d=Radial(2*PI*k/3);
                        Tube(V(4.09f,.04f,z)+d*.186f,V(4.09f,.472f,z)+d*.116f,.019f,.028f,miel);
                    }
                }

                // Informations des associations, affiches et petites annonces aimantées.
                B(5.203f,1.879f,1.54f,.143f,1.543f,2.34f,bleu);
                B(5.112f,1.879f,1.54f,.062f,1.45f,2.25f,0xbc8555);
                for(int j=0;j<5;j++)
                    for(int k=0;k<2;k++)
                    {
                        float z=.714f+j*.407f+.029f*Sin(j*2+k);
                        float y=1.562f+.617f*k+.063f*Cos(3*j+k);
                        int c=gamme[(j+k*2)%6];
                        B(5.069f,y,z,.025f,.494f,.342f,craie);
                        if((j+k)%2==0)
                        {
                            B(5.046f,y+.023f,z,.021f,.317f,.294f,c==craie?mer:c);
                            Tube(V(5.037f,y+.026f,z),V(5.022f,y+.026f,z),.09f,.09f,craie,Clay,18);
                        }
                        else
                        {
                            B(5.05f,y+.128f,z,.017f,.084f,.27f,mer);
                            for(int i=0;i<3;i++)
                                B(5.05f,y+.038f-i*.044f,z-.019f*(i%2),.017f,.014f,.263f-i*.019f,graphite);
                        }
                        B(5.05f,y-.183f,z,.019f,.023f,.212f,bleu);
                        Tube(V(5.05f,y+.212f,z),V(5.023f,y+.212f,z),.022f,.022f,terre,Gloss);
                    }

                // Exposition de céramiques sur deux tablettes, avec un vase en cours de peinture.
                for(int k=0;k<2;k++)
                {
                    float y=1.57f+.617f*k;
                    B(5.067f,y,4.396f,.442f,.048f,2.738f,chene);
                    for(int i=0;i<5;i++)
                    {
                        float z=3.372f+.512f*i;
                        if((k+i)%3==1)
                        {
                            for(int n=0;n<2;n++)
                            {
                                float baseBol=y+.024f+n*.068f;
                                Shaft(5.025f,baseBol,z,.027f,.084f,.084f,craie,Gloss,24);
                                Shaft(5.025f,baseBol+.026f,z,.11f,.087f,.168f,n==0?mer:craie,Gloss,24);
                                Shaft(5.025f,baseBol+.136f,z,.005f,.149f,.149f,miel,Clay,24);
                            }
                        }
                        else Vase(5.025f,y+.024f,z,.71f+.27f*Abs(Cos(1.6f*i+2*k)),gamme[(k+i)%6]);
                    }
                }
                B(4.485f,.849f,3.577f,.712f,.018f,1.172f,bleu);
                Vase(4.528f,.858f,3.578f,1.13f,terre);
                for(int i=0;i<4;i++)
                {
                    float z=4.438f+.234f*i;
                    Shaft(4.421f,.84f,z,.153f,.083f,.084f,craie,Gloss,16);
                    Shaft(4.421f,.986f,z,.031f,.093f,.093f,gamme[i],Gloss,16);
                    Shaft(4.421f,.86f,z,.081f,.086f,.086f,gamme[i],Clay,16);
                }
                Shaft(4.607f,.84f,2.13f,.183f,.089f,.112f,mer,Gloss,20);
                for(int i=0;i<6;i++)
                {
                    var d=Radial(i*2.4f);
                    var tip=V(4.607f,1.217f+.041f*Sin(i*2),2.13f)+.138f*d;
                    Tube(V(4.607f,.96f,2.13f)+d*.041f,tip,.008f,.011f,miel);
                    Tube(tip,tip+Vector3.up*.065f+d*.022f,.022f,.015f,gamme[i]);
                }
                for(int i=0;i<3;i++)
                    B(4.61f,.854f+.028f*i,1.244f,.38f,.028f,.516f,i==1?terre:craie);
                Planter(4.439f,.84f,.544f,.172f,0);
            }

            void Vase(float x,float y,float z,float sc,int emaille)
            {
                float h=y;
                void Tour(float d,float bas,float haut,int c)
                {
                    Shaft(x,h,z,d*sc,bas*sc,haut*sc,c,Gloss,20);
                    h+=d*sc;
                }
                Tour(.038f,.09f,.089f,terre);
                Tour(.103f,.089f,.156f,craie);
                Tour(.034f,.156f,.16f,emaille);
                Tour(.063f,.16f,.147f,craie);
                Tour(.086f,.147f,.063f,emaille);
                Tour(.061f,.063f,.057f,emaille);
                Tour(.021f,.057f,.075f,emaille);
                Shaft(x,h,z,.003f,.054f*sc,.054f*sc,noyer,Clay,18);
            }
        }
    }
}
