using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // La galerie d'Atelier occupe les huit mètres de profondeur du rez-de-chaussée.
        // Le groupe porte déjà le repère du lot. Les côtés extérieurs viennent de BuildLot.
        void DecorInterior(float width,int plaster)
        {
            const int frame=0x253234, clay=0xbca98d, oak=0x9c724d, warm=0xffdfae;
            float half=width*.5f;
            void Wall(float x,float y,float z,float w,float h,float d,int paint)
            {
                B(x,y,z,w,h,d,paint);
                Solid(x,y,z,w,h,d);
            }
            // Le dallage continu ne crée aucune marche entre trottoir et entrée.
            CityTile(-half,half,.013f,7.99f,.021f,FinishType.Limestone);
            CityTile(-1.235f,1.235f,.036f,5.19f,.026f,FinishType.Porcelain);
            foreach(int s in new[]{-1,1})B(1.249f*s,.027f,2.615f,.036f,.008f,5.15f,Copper,Metal);
            B(0,.032f,.675f,2.184f,.014f,1.047f,frame);
            B(0,.041f,.674f,2.097f,.009f,.953f,NightInk);
            Wall(0,3.421f,4,width,.352f,8,0xc8bfae);
            Wall(0,1.632f,7.879f,width,3.264f,.242f,frame);
            Wall(0,2.962f,.153f,width,.724f,.313f,plaster);
            B(0,2.586f,.154f,width,.107f,.502f,frame,Metal);
            B(0,2.532f,-.108f,width-.48f,.033f,.059f,warm,Glow);
            B(0,2.716f,.318f,2.77f,.244f,.194f,frame);
            B(0,2.715f,.421f,2.676f,.193f,.023f,Petrol,Metal);
            DecorSign(width-.44f);
            for(int s=-1;s<=1;s+=2)
            {
                Wall((half-.127f)*s,1.633f,3.91f,.254f,3.266f,7.82f,clay);
                B(s*5.73f,.089f,3.91f,.057f,.167f,7.793f,frame);
                B(s*5.732f,2.94f,3.94f,.065f,.324f,7.72f,Petrol);
                B(s*5.69f,2.769f,3.94f,.051f,.045f,7.716f,Copper,Metal);
                // Verre des deux côtés, montants sur les intervalles des socles.
                float c=3.48f*s;
                Solid(s*((half+1.35f)/2),1.328f,.061f,half-1.35f,2.656f,.145f);
                B(s*5.767f,1.308f,.084f,.466f,2.644f,.264f,plaster);
                B(c,.117f,.086f,4.211f,.229f,.232f,frame);
                B(c,.228f,-.041f,4.22f,.033f,.031f,Copper,Metal);
                foreach(float post in new[]{1.426f,2.84f,4.12f,5.519f})
                {
                    float thick=post<2||post>5?.146f:.046f;
                    B(s*post,1.313f,.042f,thick,2.621f,.119f,frame,Metal);
                    B(s*post,1.346f,-.021f,thick*.41f,2.447f,.018f,Copper,Metal);
                }
                if(shopGlass)
                {
                    var a=V(c-2.061f,.216f,.057f);
                    var b=V(a.x,2.538f,a.z);
                    var d=a+Vector3.right*4.122f;
                    var e=b+Vector3.right*4.122f;
                    Quad(a,b,e,d,Chalk,FinishType.StoreGlass);
                    Quad(d,e,b,a,Chalk,FinishType.StoreGlass);
                }
                // Les portants coulissants restent logés derrière les jambages.
                B(s*1.441f,1.332f,.664f,.159f,2.59f,1.187f,Petrol,Metal);
                Solid(s*1.441f,1.332f,.664f,.159f,2.59f,1.187f);
                B(s*1.444f,1.303f,1.256f,.111f,2.564f,.042f,Copper,Metal);
                B(s*1.442f,1.36f,.135f,.156f,2.61f,.109f,NightInk);
                B(c,2.529f,.636f,4.171f,.117f,1.092f,frame);
                B(c,2.443f,.439f,3.964f,.068f,.138f,warm,Glow);
                int edgeColor=s<0?Mint:Guava;
                B(c,.124f,1.35f,3.924f,.181f,.137f,Petrol);
                B(c,.203f,1.427f,3.803f,.021f,.022f,edgeColor,Glow);

                // Rails du plafond et spots orientés vers les tables d'essai.
                float tx=2.834f*s;
                B(tx,3.189f,4.52f,.122f,.123f,5.729f,frame,Metal);
                for(int j=0;j<4;j++)
                {
                    float z=2.167f+1.509f*j;
                    var a=V(tx,3.136f,z);
                    var v=V(s*(j%2==0?.083f:.252f),-.248f,.1f);
                    Tube(a,a+v,.076f,.095f,frame,Metal,22);
                    Tube(a+v,a+1.083f*v,.095f,.095f,warm,Glow,22);
                }
                B(s*5.19f,3.146f,3.953f,.884f,.205f,7.57f,frame);
                B(s*4.839f,3.034f,3.956f,.073f,.023f,7.194f,warm,Glow);
                DecorShowcase(s);
            }

            // Chaque article de vitrine est exactement le modèle de son catalogue.
            foreach(var item in Street.Samples)
            {
                float x=item.x,h=item.height;
                B(x,h/2+.011f,.816f,1.048f,h-.022f,1.164f,Petrol);
                B(x,h-.031f,.815f,1.106f,.062f,1.194f,oak);
                B(x,h-.142f,.219f,1,.142f,.042f,NightInk,Metal);
                B(x,h-.219f,.218f,.998f,.014f,.044f,Copper,Metal);
                Solid(x,h/2,.816f,1.105f,h,1.194f);
            }
            DecorCheckout();
        }

        // Un îlot bas que l'on peut contourner, une bibliothèque de vente et une alcôve.
        void DecorShowcase(int side)
        {
            const int oak=0xa67b53, frame=0x303e3a, warm=0xffe4b6, paper=0xceaa7a;
            bool games=side>0;
            float table=side*2.834f;
            int accent=games?0x994b45:0x447269;
            B(table,.106f,3.608f,.88f,.182f,1.683f,NightInk);
            B(table,.393f,3.608f,.982f,.485f,1.788f,accent);
            B(table,.642f,3.608f,1.061f,.081f,1.847f,oak);
            B(table,.577f,3.608f,.994f,.021f,1.801f,Copper,Metal);
            B(table,.436f,2.709f,.853f,.194f,.03f,frame);
            Solid(table,.342f,3.608f,1.061f,.684f,1.847f);
            // Des dos de caissons sombres cadrent les produits à hauteur de vue.
            float x=side*5.283f;
            B(5.687f*side,1.428f,4.02f,.105f,2.819f,3.665f,frame);
            B(x,.205f,4.02f,.88f,.391f,3.676f,Petrol);
            Solid(x,.22f,4.02f,.88f,.44f,3.676f);
            for(int k=-1;k<=1;k++)
            {
                float z=4.02f+k*1.168f;
                B(x-side*.453f,.237f,z,.032f,.267f,1.111f,0x43534f);
                B(x-side*.484f,.312f,z,.039f,.035f,.228f,Copper,Metal);
            }
            for(int j=0;j<4;j++)
            {
                float z=2.268f+j*1.168f;
                B(x,1.556f,z,.814f,2.348f,.047f,oak);
                B(x-side*.411f,1.536f,z,.037f,2.365f,.061f,frame,Metal);
                Solid(x,1.555f,z,.817f,2.351f,.058f);
            }
            foreach(float h in new[]{.435f,1.642f,2.701f})
            {
                B(x,h-.041f,4.02f,.905f,.082f,3.681f,oak);
                if(h>.5f)
                {
                    B(x-side*.31f,h-.096f,4.02f,.064f,.023f,3.536f,warm,Glow);
                    Solid(x,h-.04f,4.02f,.904f,.083f,3.682f);
                }
            }
            // Colis de stock à l'étage. Une étiquette courte par lot.
            for(int j=-1;j<=1;j++)
            {
                float z=4.02f+j*1.168f;
                for(int i=0;i<2;i++)
                {
                    float u=z+(i==0?-.225f:.235f),h=.451f+.067f*(1+j+2*i);
                    B(x,1.642f+h/2,u,.538f,h,.42f,i==0?paper:0xb98e5e);
                    B(x,1.642f+h/2,u,.548f,h+.005f,.041f,0x8f623f);
                    B(x-side*.281f,1.798f,u+.023f,.022f,.11f,.239f,Chalk);
                    B(x-side*.294f,1.802f,u+.023f,.009f,.035f,.122f,frame);
                }
            }
            float bay=3.927f*side;
            B(bay,.125f,7.005f,2.859f,.214f,1.326f,Petrol);
            B(bay,.24f,7.005f,2.91f,.066f,1.352f,oak);
            B(bay,.154f,6.327f,2.809f,.038f,.032f,Copper,Metal);
            Solid(bay,.137f,7.005f,2.91f,.274f,1.352f);
            B(bay,1.56f,7.682f,2.974f,2.888f,.098f,accent);
            B(bay,1.502f,7.614f,2.8f,2.734f,.083f,NightInk);
            B(bay,2.814f,7.083f,2.955f,.195f,1.293f,frame);
            B(bay,2.703f,6.571f,2.831f,.042f,.084f,warm,Glow);
            for(int k=-1;k<=1;k+=2)
            {
                float u=bay+1.313f*k;
                B(u,1.514f,7.551f,.037f,2.359f,.079f,Copper,Metal);
                B(u,1.506f,7.508f,.019f,2.241f,.018f,games?Guava:Mint,Glow);
            }
        }

        void DecorCheckout()
        {
            const int timber=0x805338,grain=0xa87551,stone=0xb9ac93;
            // Habillage du fond et étagère d'emballage à portée du vendeur.
            B(0,1.62f,7.678f,4.515f,3.161f,.132f,Petrol);
            for(int j=-19;j<=19;j++)
                B(j*.113f,1.623f,7.602f,.071f,3.129f,.045f,j%3==0?timber:grain);
            B(0,2.425f,7.539f,3.177f,.483f,.122f,NightInk);
            B(0,2.181f,7.501f,3.166f,.024f,.067f,Copper,Metal);
            B(0,.476f,7.364f,3.862f,.914f,.419f,Petrol);
            B(0,.954f,7.346f,3.944f,.072f,.476f,grain);
            Solid(0,.495f,7.364f,3.944f,.99f,.477f);
            for(int side=-1;side<=1;side+=2)
            {
                for(int j=0;j<2;j++)
                {
                    float u=side*(.982f+.424f*j), h=.426f+j*.14f;
                    B(u,.99f+h/2,7.34f,.406f,h,.292f,j==0?0xc59164:0xddc097);
                    B(u,1.149f,7.189f,.407f,.056f,.017f,Petrol);
                    B(u,1.149f,7.181f,.173f,.024f,.014f,Copper,Metal);
                    for(int k=-1;k<=1;k+=2)
                        Shaft(u+k*.088f,.987f+h,7.329f,.12f,.01f,.011f,Soil);
                    B(u,1.101f+h,7.329f,.189f,.021f,.023f,Soil);
                }
                // Deux suspensions opalines, dégagées de la ligne de vue du client.
                float x=side*1.243f;
                Shaft(x,2.49f,5.32f,.763f,.016f,.016f,NightInk,Metal,10);
                Shaft(x,2.356f,5.32f,.164f,.089f,.048f,Copper,Metal,18);
                Oval(V(x,2.29f,5.32f),V(.218f,.164f,.218f),Honey,Glow,28);
                Shaft(x,2.316f,5.32f,.031f,.224f,.221f,Copper,Metal,26);
            }
            // Plateau de caisse en pierre avec socle en retrait et lames verticales.
            B(0,.093f,5.585f,2.766f,.16f,.63f,NightInk);
            B(0,.505f,5.585f,2.879f,.784f,.716f,Petrol);
            for(int k=-15;k<=15;k++)
                B(.092f*k,.512f,5.218f,.071f,.754f,.028f,k%4==0?timber:grain);
            B(0,.902f,5.585f,2.922f,.037f,.752f,Copper,Metal);
            B(0,.963f,5.585f,2.96f,.093f,.79f,stone);
            B(0,.521f,5.184f,1.72f,.335f,.048f,NightInk);
            Solid(0,.506f,5.585f,2.96f,1.012f,.79f);
            // Terminal orienté vers le vendeur, afficheur et sonnette du client.
            B(-.893f,1.045f,5.572f,.391f,.065f,.298f,NightInk,Metal);
            B(-.893f,1.163f,5.676f,.093f,.212f,.078f,Iron,Metal);
            B(-.893f,1.339f,5.587f,.551f,.325f,.081f,NightInk);
            B(-.893f,1.339f,5.631f,.489f,.27f,.012f,0x385454,Display);
            B(-.893f,1.339f,5.543f,.357f,.134f,.023f,0x182e31,Gloss);
            for(int k=-1;k<=1;k++)
                B(-.893f+k*.081f,1.354f,5.529f,.044f,.036f,.009f,Mint,Glow);
            B(-.893f,1.032f,5.833f,.433f,.05f,.16f,Iron,Metal);
            B(.176f,1.016f,5.542f,.751f,.017f,.448f,Petrol);
            Shaft(.898f,1.01f,5.422f,.028f,.122f,.112f,NightInk,Metal,24);
            Oval(V(.898f,1.053f,5.422f),V(.103f,.086f,.103f),Brass,Metal,24);
            Shaft(.898f,1.128f,5.422f,.036f,.014f,.014f,Iron,Metal);
            Shaft(.898f,1.164f,5.422f,.01f,.033f,.033f,Brass,Metal);
        }

        void DecorClosingGrille()
        {
            for(int j=0;j<29;j++)
            {
                float y=.053f+.087f*j;
                B(0,y,.082f,2.735f,.088f,.072f,j%4==0?Iron:Petrol,Metal);
                B(0,y+.033f,.042f,2.719f,.012f,.019f,NightInk);
            }
            B(0,2.51f,.067f,2.724f,.118f,.089f,NightInk,Metal);
            B(0,.071f,.044f,2.727f,.095f,.106f,NightInk,Metal);
            B(0,1.623f,.023f,1.674f,.59f,.063f,Copper,Metal);
            B(0,1.623f,-.012f,1.632f,.551f,.025f,NightInk);
            Solid(0,1.285f,.069f,2.743f,2.57f,.125f);
        }
    }
}
