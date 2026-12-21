using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Salle traversable jusqu'au retour du zinc. Dans le repère de la façade,
        // le trottoir est côté -Z. L'axe au milieu des deux banquettes reste dégagé.
        void Rotonde(CityPlan.Lot lot)
        {
            const int cherry=0x692429, enamel=0x303b39, walnut=0x4c281c, oak=0x8c4e30,
                brass=0xe3aa55, linen=0xffe8c4, ruby=0xac3438, cream=0xe7d4ad,
                opal=0xffdda3, iron=0x322723, zinc=0xbdc5bc, green=0x245248;
            float w=lot.w,d=lot.d,edge=w*.5f;
            const float floor=.055f;

            // Dalle, dessus en carreaux et frise de cabochons. Les joints sont
            // dessinés par les intervalles dans la mosaïque, à niveau constant.
            B(0,.017f,d/2,w,.065f,d,0x986d51);
            Solid(0,.005f,d/2,w,.1f,d);
            void Tile(float l,float f,float a,float b,float h,int rgb)
                =>Quad(V(l,h,f),V(l,h,f+b),V(l+a,h,f+b),V(l+a,h,f),rgb);
            for(int i=0;i<26;i++)
            for(int j=0;j<21;j++)
            {
                float x=(i-13)*.4f,z=.2f+j*.4f;
                int tone=i==0||i==25||j==0||j==20 ? green :
                    ((i*3+j*5)%7) switch {0=>0xceb891,1=>0xe1caa6,_=>0xd6c19f};
                Tile(x,z,.395f,.395f,.052f,tone);
                if(i==0||j==0)continue;
                Quad(V(x-.069f,floor,z),V(x,floor,z+.069f),V(x+.069f,floor,z),V(x,floor,z-.069f),iron);
            }
            B(0,.055f,.22f,2.26f,.008f,.44f,brass,Metal);
            B(0,.061f,.84f,1.99f,.009f,.85f,iron);
            B(0,.067f,.84f,1.92f,.007f,.78f,0x6b4934);
            for(int i=-4;i<=4;i++)B(0,.072f,.84f+.069f*i,1.85f,.006f,.013f,walnut);

            B(0,1.8f,d-.11f,w,3.6f,.22f,cream);
            B(0,3.471f,d/2,w,.206f,d,cream);
            Solid(0,3.471f,d/2,w,.206f,d);
            B(0,3.092f,.08f,w,1.02f,.435f,enamel);
            B(0,3.052f,-.159f,w-.1f,.733f,.119f,cherry);
            B(0,3.436f,-.117f,w,.088f,.347f,walnut);
            B(0,3.391f,-.229f,w-.08f,.027f,.03f,brass,Metal);
            B(0,2.718f,-.229f,w-.08f,.027f,.03f,brass,Metal);
            B(0,2.616f,-.127f,w,.125f,.366f,walnut);
            B(0,2.533f,-.151f,w-.31f,.036f,.052f,opal,Glow);
            Solid(0,3.065f,.041f,w,1.07f,.393f);
            for(int side=-1;side<=1;side+=2)
            {
                float post=side*(edge-.11f),front=side*(edge+1.11f)*.5f,span=edge-1.11f;
                B(post,1.8f,d/2,.22f,3.6f,d,0xc3996d);
                Solid(post,1.8f,d/2,.22f,3.6f,d);
                Solid(front,1.29f,.041f,span,2.58f,.367f);
                B(front,.327f,.026f,span,.654f,.308f,cherry);
                B(front,.13f,.014f,span,.174f,.391f,walnut);
                B(front,.627f,.025f,span,.083f,.411f,oak);
                B(front,.666f,.021f,span,.021f,.423f,brass,Metal);
                foreach(float x in new[]{side*1.208f,side*(edge-.169f)})
                {
                    B(x,1.32f,.034f,.211f,2.64f,.376f,cherry);
                    B(x,1.332f,-.161f,.049f,2.49f,.028f,brass,Metal);
                    B(x,.215f,-.012f,.239f,.322f,.395f,walnut);
                }
                float a=front-1.964f,b=front+1.964f;
                Quad(V(a,.65f,0),V(a,2.601f,0),V(b,2.601f,0),V(b,.65f,0),linen,FinishType.StoreGlass);
                for(int k=-1;k<=1;k++)
                {
                    B(front+1.304f*k,.391f,-.133f,1.186f,.306f,.021f,oak);
                    B(front+1.304f*k,.391f,-.149f,1.113f,.248f,.021f,cherry);
                    if(k!=0)B(front+k*.652f,1.625f,0,.05f,1.96f,.084f,walnut);
                }
                B(front,2.169f,0,span,.057f,.105f,walnut);
                for(int k=-2;k<=2;k++)B(front+k*.652f,2.372f,0,.025f,.36f,.054f,brass,Metal);
                // Les deux vantaux se replient sur les vitrines, pas dans le passage.
                float leaf=side*1.692f;
                B(leaf,.456f,.19f,1.084f,.78f,.071f,enamel);
                B(leaf,.461f,.235f,.913f,.59f,.036f,green);
                foreach(int k in new[]{-1,1})B(leaf+.495f*k,1.657f,.19f,.082f,1.714f,.072f,enamel);
                B(leaf,2.451f,.19f,1.084f,.109f,.072f,enamel);
                B(leaf,.849f,.19f,1.084f,.063f,.074f,brass,Metal);
                Shaft(side*2.096f,.976f,.263f,.499f,.017f,.017f,brass,Metal);
                foreach(float y in new[]{.996f,1.457f})
                    Tube(V(side*2.096f,y,.2f),V(side*2.096f,y,.267f),.018f,.018f,brass,Metal);
            }

            // Caissons de plafond, opalines et filets laitonnés.
            for(int i=-1;i<=1;i++)
            {
                float x=3.5f*i;
                B(x,3.318f,4.5f,.128f,.158f,8.62f,walnut);
                B(x,3.231f,4.5f,.046f,.023f,8.62f,brass,Metal);
            }
            void Pendant(float x,float z,float r,float y)
            {
                Shaft(x,y+r*.76f,z,3.26f-y-r*.76f,.015f,.015f,iron,Metal);
                Shaft(x,3.192f,z,.065f,.062f,.111f,brass,Metal);
                Oval(V(x,y,z),Vector3.one*r,opal,Glow,20);
                Shaft(x,y+r*.77f,z,.072f,r*.711f,.044f,brass,Metal,20);
                Shaft(x,y-.012f,z,.024f,r+.003f,r+.003f,brass,Metal,24);
            }
            foreach(float z in new[]{.48f,1.8f,3.48f,5.16f,6.79f,8.48f})
            {
                B(0,3.306f,z,w-.4f,.139f,.11f,walnut);
                B(0,3.226f,z,w-.4f,.023f,.042f,brass,Metal);
            }
            foreach(float z in new[]{1.8f,5.16f})
            {
                Pendant(0,z,.224f,2.69f);
                owner.Lights.Lantern(group.TransformPoint(V(0,2.464f,z)));
            }

            void Table(int s,float z,int index)
            {
                float x=4.109f*s;
                Shaft(x,floor,z,.044f,.243f,.199f,iron,Metal,24);
                Shaft(x,.098f,z,.115f,.11f,.064f,iron,Metal);
                Shaft(x,.208f,z,.55f,.05f,.049f,iron,Metal);
                Shaft(x,.219f,z,.036f,.057f,.057f,brass,Metal);
                Shaft(x,.719f,z,.057f,.048f,.143f,iron,Metal);
                Shaft(x,.773f,z,.046f,.397f,.397f,brass,Metal,36);
                Shaft(x,.817f,z,.009f,.38f,.38f,linen,Clay,36);
                Solid(x,.44f,z,.756f,.778f,.756f);
                // Alternance de couverts, café court et sucre sur le marbre.
                int hand=index%2==0?1:-1;
                float cup=x+hand*.191f;
                Shaft(cup,.826f,z,.011f,.068f,.087f,cream,Gloss,20);
                Shaft(cup,.838f,z,.065f,.031f,.045f,linen,Gloss,20);
                Shaft(cup,.903f,z,.002f,.038f,.038f,0x5b321d,Gloss,16);
                Tube(V(cup,.85f,z+.026f),V(cup,.88f,z+.063f),.007f,.007f,linen);
                Tube(V(cup,.88f,z+.063f),V(cup,.891f,z+.033f),.007f,.007f,linen);
                B(x-.18f*hand,.832f,z,.143f,.011f,.218f,0xe7dbbd);
                for(int j=-1;j<=1;j+=2)B(x-.182f*hand,.842f,z+.029f*j,.124f,.007f,.011f,zinc,Metal);
                if(index==1)
                {
                    Shaft(x,.826f,z+.263f,.108f,.042f,.032f,green,Gloss);
                    for(int k=-1;k<=1;k++)
                    {
                        var p=V(x+.044f*k,1.052f-.024f*Abs(k),z+.263f);
                        Tube(V(x,.929f,z+.263f),p,.004f,.003f,green);
                        Oval(p,Vector3.one*.031f,k==0?ruby:opal,Clay,10);
                    }
                }
                else
                {
                    B(x,.858f,z+.285f,.133f,.061f,.064f,walnut);
                    for(int k=-1;k<=1;k++)
                        B(x+.035f*k,.892f,z+.285f,.03f,.054f,.033f,k==0?cream:linen);
                }

                // Chaise bistrot en bois courbé.
                float seat=3.318f*s;
                Shaft(seat,.474f,z,.056f,.207f,.214f,walnut,Gloss,24);
                Shaft(seat,.53f,z,.012f,.191f,.191f,oak,Clay,24);
                for(int k=-1;k<=1;k+=2)
                for(int j=-1;j<=1;j+=2)
                    Tube(V(seat+.157f*k,floor,z+.153f*j),V(seat+.113f*k,.477f,z+.119f*j),
                         .022f,.026f,walnut,Gloss);
                for(int k=-1;k<=1;k+=2)
                    Tube(V(seat-.133f*s,.5f,z+.124f*k),V(seat-.245f*s,.829f,z+.193f*k),.022f,.021f,walnut,Gloss);
                Vector3 Arc(int k)=>V(seat-s*(.245f+.033f*Sin(k*PI/12)),.829f+.188f*Sin(k*PI/12),z+.193f*Cos(k*PI/12));
                for(int k=0;k<12;k++)Tube(Arc(k),Arc(k+1),.023f,.023f,walnut,Gloss,9,false);
                B(seat-.226f*s,.807f,z,.043f,.089f,.361f,oak);
                Solid(seat-.034f*s,.541f,z,.491f,.963f,.423f);
            }

            // Banquettes de moleskine côtelée, boiseries et glaces biseautées.
            for(int s=-1;s<=1;s+=2)
            {
                B(5.19f*s,.675f,3.29f,.19f,1.26f,6.21f,walnut);
                B(5.14f*s,1.29f,3.29f,.281f,.077f,6.21f,oak);
                B(5.074f*s,1.351f,3.29f,.143f,.029f,6.21f,brass,Metal);
                B(4.895f*s,.236f,3.463f,.594f,.366f,4.91f,walnut);
                B(4.881f*s,.458f,3.463f,.671f,.142f,4.91f,ruby);
                Tube(V(4.569f*s,.466f,1.01f),V(4.569f*s,.466f,5.92f),.072f,.072f,ruby,Clay,16);
                B(5.028f*s,.837f,3.463f,.169f,.724f,4.91f,cherry);
                for(int j=0;j<32;j++)
                    Oval(V(4.934f*s,.831f,1.086f+j*.1534f),V(.092f,.377f,.098f),
                         j%3==1?0xa73236:ruby,Clay,12);
                Tube(V(4.96f*s,1.174f,1.01f),V(4.96f*s,1.174f,5.92f),.041f,.041f,cherry,Gloss);
                Solid(4.896f*s,.596f,3.46f,.762f,1.08f,4.91f);
                for(int j=0;j<3;j++)
                {
                    float z=1.8f+1.68f*j;
                    B(5.187f*s,2.117f,z,.162f,1.351f,1.424f,walnut);
                    B(5.099f*s,2.117f,z,.039f,1.282f,1.346f,brass,Metal);
                    B(5.065f*s,2.117f,z,.042f,1.224f,1.275f,0x51625c,Gloss);
                    for(int k=-1;k<=1;k+=2)B(5.036f*s,2.117f,z+.395f*k,.021f,1.231f,.014f,brass,Metal);
                    Table(s,z,j);
                    Pendant(s*3.798f,z,.138f,2.187f);
                }
                owner.Lights.Lantern(group.TransformPoint(V(s*3.798f,1.96f,3.48f)));
                B(s*4.603f,1.791f,6.12f,1.422f,3.35f,.188f,walnut);
                B(s*4.603f,1.888f,6.012f,1.273f,2.346f,.048f,brass,Metal);
                B(s*4.603f,1.888f,5.975f,1.213f,2.287f,.041f,green);
                // Panneaux en éventail autour d'un soleil couchant.
                Tube(V(4.603f*s,1.914f,5.958f),V(4.603f*s,1.914f,5.93f),.229f,.229f,0xff9954,Display,32);
                for(int j=-4;j<=4;j++)
                {
                    float a=j*.309f;
                    Vector3 radial=V(Sin(a),Cos(a),0),centre=V(4.603f*s,1.914f,5.95f);
                    Tube(centre+radial*.284f,centre+radial*.537f,.007f,.017f,brass,Metal);
                    B(4.603f*s,1.595f+.058f*j,5.917f,1.07f-Abs(j)*.143f,.012f,.016f,brass,Metal);
                }
                Solid(4.6f*s,1.72f,6.083f,1.412f,3.44f,.247f);
            }

            // Le comptoir en zinc délimite la zone réservée au personnel.
            Solid(0,1.78f,7.68f,w-.4f,3.56f,2.64f);
            B(0,.534f,6.828f,7.967f,.957f,.726f,walnut);
            B(0,.184f,6.818f,8,.18f,.783f,iron);
            for(int j=-3;j<=3;j++)
            {
                float x=j*1.115f;
                B(x,.607f,6.451f,1.038f,.616f,.044f,oak);
                B(x,.607f,6.425f,.972f,.552f,.021f,0x653624);
                B(x,.607f,6.408f,.882f,.462f,.023f,walnut);
                Tube(V(x,.241f,6.46f),V(x,.241f,6.214f),.019f,.032f,brass,Metal);
            }
            Tube(V(-3.93f,.241f,6.207f),V(3.93f,.241f,6.207f),.031f,.031f,brass,Metal,20);
            B(0,.974f,6.792f,8.051f,.088f,.814f,brass,Metal);
            B(0,1.051f,6.796f,8.093f,.101f,.877f,zinc,Metal);
            Tube(V(-4.04f,1.049f,6.351f),V(4.04f,1.049f,6.351f),.049f,.049f,zinc,Metal,18);
            foreach(float x in new[]{-2.36f,-1.28f,1.414f})
            {
                float z=5.896f;
                Shaft(x,floor,z,.06f,.252f,.204f,iron,Metal,24);
                Shaft(x,.11f,z,.618f,.071f,.057f,iron,Metal);
                Shaft(x,.297f,z,.024f,.171f,.171f,brass,Metal,24);
                Shaft(x,.689f,z,.052f,.189f,.234f,brass,Metal,24);
                Shaft(x,.741f,z,.085f,.237f,.237f,ruby,Clay,28);
                Shaft(x,.826f,z,.035f,.237f,.212f,ruby,Clay,28);
                Solid(x,.441f,z,.448f,.8f,.448f);
            }
            // Arrière-bar éclairé, verrerie et bouteilles en rangs espacés.
            B(0,1.086f,8.541f,8.337f,2.778f,.482f,walnut);
            B(0,2.103f,8.285f,8.16f,1.972f,.11f,0x47605a,Gloss);
            B(0,3.121f,8.137f,8.435f,.21f,.609f,oak);
            B(0,1.06f,8.237f,8.386f,.096f,.677f,iron);
            for(int col=-2;col<=2;col++)B(col*2.061f,2.074f,8.106f,.089f,2.07f,.28f,oak);
            for(int row=0;row<3;row++)
            {
                float y=1.119f+.625f*row;
                B(0,y,8.044f,8.247f,.07f,.348f,oak);
                B(0,y-.036f,7.905f,8.238f,.022f,.032f,opal,Glow);
                for(int bay=0;bay<4;bay++)
                for(int n=0;n<6;n++)
                {
                    if(row==0&&bay==1 || row==2&&bay==3&&n>3)continue;
                    int variant=(row*19+bay*7+n*3)%5;
                    int color=variant switch {0=>green,1=>0x909242,2=>0x532232,3=>0xaa531a,_=>0x2b403a};
                    float x=(bay-1.5f)*2.061f+(n-2.5f)*.223f,z=8.027f,b=y+.035f;
                    float bh=.187f+.018f*variant;
                    Shaft(x,b,z,bh,.057f,.054f,color,Gloss,10);
                    Shaft(x,b+bh,z,.048f,.054f,.021f,color,Gloss,10);
                    Shaft(x,b+bh+.048f,z,.082f,.021f,.02f,color,Gloss,10);
                    Shaft(x,b+bh+.119f,z,.023f,.022f,.022f,n%3==1?cherry:brass,Metal,10);
                    Shaft(x,b+.048f,z,.096f,.058f,.058f,variant==2?0xb67239:cream,Clay,10);
                }
            }
            B(-1.069f,1.359f,7.989f,1.004f,.401f,.393f,0x8a2623,Gloss);
            B(-1.069f,1.32f,7.777f,.797f,.201f,.061f,iron);
            B(-1.069f,1.566f,7.946f,.996f,.059f,.481f,zinc,Metal);
            for(int j=-1;j<=1;j++)Shaft(-1.069f+j*.173f,1.594f,7.88f,.087f,.043f,.056f,linen,Gloss);
            Shaft(-.452f,1.102f,6.736f,.346f,.057f,.052f,brass,Metal,16);
            Tube(V(-.689f,1.433f,6.736f),V(-.22f,1.433f,6.736f),.049f,.049f,brass,Metal,16);
            for(int j=-1;j<=1;j++)
            {
                float x=-.452f+j*.172f;
                Tube(V(x,1.44f,6.704f),V(x,1.395f,6.579f),.028f,.019f,zinc,Metal);
                Shaft(x,1.47f,6.736f,.143f,.016f,.032f,j==0?cherry:iron,Gloss);
            }
            B(-.452f,1.116f,6.553f,.631f,.027f,.275f,iron);
            for(int j=-4;j<=4;j++)B(-.452f+j*.065f,1.133f,6.553f,.042f,.013f,.241f,zinc,Metal);
            for(int s=-1;s<=1;s+=2)
            {
                Pendant(s*2.042f,6.79f,.171f,2.519f);
                owner.Lights.Showcase(group.TransformPoint(V(s*2.042f,3.053f,5.16f)),group.forward,false);
            }
        }
    }
}
