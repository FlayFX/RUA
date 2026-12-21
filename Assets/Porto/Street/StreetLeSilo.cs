using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Ancienne halle du port, 15 × 13 m. Tout le mobilier est adossé au bâti.
        // La fermeture du passage central (2,80 × 2,60 m) est indépendante du décor.
        void SiloClub(CityPlan.Lot lot)
        {
            const int steel=0x353d47, black=0x16181f, copper=0xb17649, ice=0x6cdece,
                timber=0x895734, skin=0x4a3133, ivory=0xe7d9b8, console=0x232634;
            const float floor=.04f;
            float half=lot.w*.5f;
            CityTile(-half,half,0,lot.d,floor,FinishType.Graphite);
            Solid(0,0,lot.d/2,lot.w,2*floor,lot.d);
            B(0,3.48f,lot.d/2,lot.w,.24f,lot.d,black);
            Solid(0,3.48f,lot.d/2,lot.w,.24f,lot.d);
            B(0,1.7f,lot.d-.12f,lot.w,3.4f,.24f,steel);
            Solid(0,1.7f,lot.d-.12f,lot.w,3.4f,.24f);
            B(0,3.08f,.03f,lot.w,.96f,.35f,black);
            Solid(0,3.08f,.03f,lot.w,.96f,.35f);
            B(0,3.08f,-.156f,5.47f,.85f,.079f,steel,Metal);
            B(0,2.659f,-.69f,4.62f,.109f,1.58f,black,Metal);
            B(0,2.983f,-1.443f,4.64f,.575f,.135f,steel,Metal);
            B(0,2.666f,-1.482f,4.63f,.032f,.022f,ice,Glow);
            B(0,2.607f,-.89f,2.48f,.013f,.104f,ivory,Glow);
            owner.Lights.Lantern(group.TransformPoint(V(0,2.5f,-.95f)));

            for(int s=-1;s<=1;s+=2)
            {
                B(s*(half-.116f),1.7f,lot.d/2,.232f,3.4f,lot.d,steel);
                Solid(s*(half-.116f),1.7f,lot.d/2,.232f,3.4f,lot.d);
                float mid=s*(half+1.4f)/2;
                B(mid,1.319f,.07f,half-1.4f,2.638f,.30f,steel);
                Solid(mid,1.319f,.07f,half-1.4f,2.638f,.30f);
                B(s*1.48f,1.31f,.018f,.16f,2.62f,.5f,black,Metal);
                B(s*1.43f,1.31f,-.239f,.027f,2.58f,.025f,ice,Glow);
                Tube(V(s*1.97f,2.718f,-1.35f),V(s*1.97f,3.407f,-.138f),.025f,.025f,steel,Metal,10);
                // Tasseaux en mélèze sur un ancien parement d’acier. Le cadre
                // laisse visibles les lames et les potelets du seuil commun.
                B(s*4.92f,1.46f,-.097f,3.13f,2.486f,.076f,black,Metal);
                for(int k=0;k<15;k++)
                {
                    float x=s*(3.49f+k*.205f);
                    B(x,1.491f,-.177f,.098f,2.379f,.107f,Tone(timber,.94f+.09f*(k*7%4)));
                    if(k%4==0)B(x+s*.082f,1.51f,-.137f,.022f,2.03f,.02f,ice,Glow);
                }
                B(s*4.92f,2.719f,-.174f,3.21f,.089f,.285f,steel,Metal);
                B(s*4.92f,.26f,-.17f,3.21f,.112f,.286f,steel,Metal);
                B(s*5.86f,3.063f,-.158f,1.18f,.054f,.05f,copper,Metal);

                // La brique reste visible entre les cadres absorbants de la salle.
                float u=s*7.26f;
                Panel(V(u,.1f,6.5f+6.2f*s),V(u,3.34f,6.5f+6.2f*s),
                      V(u,3.34f,6.5f-6.2f*s),V(u,.1f,6.5f-6.2f*s),3.1f,.81f,FinishType.Brick);
                for(int i=0;i<4;i++)
                {
                    float z=3.39f+1.83f*i;
                    B(s*7.17f,1.997f,z,.212f,2.67f,1.264f,black);
                    for(int j=0;j<5;j++)
                        B(s*7.025f,1.986f,z+(j-2)*.237f,.092f,1.884f,.182f,console);
                    B(s*6.968f,1.843f,z,.042f,.027f,1.32f,i%2==0?ice:0xf8a467,Glow);
                }
                B(s*6.836f,.234f,6.07f,.898f,.388f,7.72f,black);
                B(s*6.822f,.355f,6.07f,.929f,.038f,7.72f,copper,Metal);
                for(int j=0;j<8;j++)
                {
                    float z=2.697f+j*.962f;
                    B(s*6.767f,.456f,z,.827f,.145f,.95f,skin,Gloss);
                    B(s*7.008f,.791f,z,.198f,.536f,.95f,skin,Gloss);
                    Tube(V(s*7.008f,1.053f,z-.474f),V(s*7.008f,1.053f,z+.474f),.096f,.096f,skin,Gloss,12);
                }
                Solid(s*6.926f,.571f,6.07f,1.146f,1.061f,7.72f);
                B(s*3.98f,.044f,6.32f,.039f,.007f,6.58f,copper,Metal);
                B(0,.044f,6.32f+s*3.283f,7.96f,.007f,.039f,copper,Metal);
            }

            // Deux ponts d'éclairage, sources statiques issues du budget partagé de la rue.
            foreach(float z in new[]{3.49f,8.71f})
            {
                foreach(float y in new[]{3.064f,3.307f})
                    Tube(V(-7.29f,y,z),V(7.29f,y,z),.045f,.045f,steel,Metal,10);
                for(int j=0;j<24;j++)
                {
                    float x=-7.2f+j*.6f;
                    float dy=j%2==0?.12f:-.12f;
                    Tube(V(x,3.185f+dy,z),V(x+.6f,3.185f-dy,z),.024f,.024f,steel,Metal,6,false);
                }
                for(int k=-2;k<=2;k++)
                {
                    float x=k*2.333f;
                    Vector3 eye=V(x,2.733f,z+.135f);
                    Tube(V(x,3.046f,z),eye,.145f,.124f,black,Metal,16);
                    Tube(eye,eye+V(0,-.017f,.007f),.094f,.094f,k==0?ivory:ice,Glow,16);
                }
            }
            for(int s=-1;s<=1;s+=2)
                owner.Lights.Showcase(group.TransformPoint(V(s*1.92f,2.703f,8.81f)),group.forward*.59f,true);
            owner.Lights.Lantern(group.TransformPoint(V(-3.57f,2.666f,2.29f)));
            owner.Lights.Lantern(group.TransformPoint(V(4.41f,2.82f,5.88f)));

            // Vestiaire à gauche, casiers et rail de cintres derrière le guichet.
            B(-4.83f,.569f,1.433f,4.76f,1.058f,.682f,steel);
            B(-4.83f,1.119f,1.436f,4.84f,.09f,.78f,timber);
            B(-4.83f,1.04f,1.78f,4.75f,.019f,.043f,ivory,Glow);
            B(-2.533f,.539f,.712f,.17f,1.004f,1.114f,steel);
            Solid(-4.85f,.595f,1.027f,4.884f,1.132f,1.612f);
            B(-5.869f,1.6f,.441f,2.38f,1.845f,.417f,black);
            for(int j=0;j<4;j++)B(-5.87f,1.192f+.441f*j,.522f,2.41f,.044f,.471f,timber);
            for(int j=0;j<6;j++)B(-7.036f+j*.466f,1.853f,.488f,.044f,1.349f,.519f,timber);
            Tube(V(-4.675f,2.362f,.641f),V(-2.503f,2.362f,.641f),.027f,.027f,copper,Metal,12);
            B(-2.513f,2.362f,.443f,.048f,.058f,.516f,copper);
            for(int j=0;j<6;j++)
            {
                float x=-4.33f+.268f*j;
                Tube(V(x,2.35f,.64f),V(x,2.258f,.64f),.009f,.009f,copper,Metal,6);
                for(int s=-1;s<=1;s+=2)
                    Tube(V(x,2.26f,.64f),V(x+.115f*s,2.157f,.64f+.19f*s),.023f,.023f,timber);
            }
            B(-3.18f,1.209f,1.452f,.321f,.093f,.245f,black,Metal);
            B(-3.18f,1.254f,1.489f,.269f,.012f,.121f,0x76b8b1,Display);
            for(int i=0;i<4;i++)B(-3.73f+.072f*i,1.173f,1.424f,.057f,.018f,.178f,i%2==0?ice:ivory);
            B(0,2.959f,.223f,.61f,.246f,.047f,0x197e62,Display);
            B(0,2.959f,.251f,.258f,.027f,.023f,ivory,Glow);
            for(int s=-1;s<=1;s+=2)
                Tube(V(0,2.879f,.251f),V(.068f*s,2.951f,.251f),.016f,.016f,ivory,Glow);

            // Triptyque de sérigraphies originales sur le mur face à la régie.
            for(int i=0;i<3;i++)
            {
                float x=2.98f+1.416f*i;
                int paper=i==0?0xc76541:i==1?0x397f85:ivory;
                int print=i==2?steel:ivory;
                B(x,1.632f,.241f,1.176f,1.62f,.04f,black);
                B(x,1.632f,.267f,1.116f,1.561f,.019f,paper,Display);
                B(x,2.243f,.28f,.812f,.063f,.01f,print);
                for(int j=0;j<7;j++)
                {
                    float y=.986f+j*.123f;
                    float dx=Sin((i+1)*j*.389f)*.12f;
                    B(x+dx,y,.282f,.594f,.076f,.012f,print);
                }
                Tube(V(x-.216f,1.952f,.28f),V(x-.216f,1.952f,.302f),.129f,.129f,black,Clay,24);
            }

            // Scène continue pour que les côtés des caissons ne créent aucune impasse.
            B(0,.34f,11.44f,14.54f,.60f,2.88f,black);
            B(0,.648f,11.438f,14.535f,.056f,2.874f,steel,Metal);
            // Une lisse fine, suffisamment haute pour ne pas pouvoir sauter
            // dans la régie et provoquer une correction de position.
            Solid(0,.604f,11.5f,lot.w,1.128f,3);
            Tube(V(-7.27f,1.137f,10.036f),V(7.27f,1.137f,10.036f),.031f,.031f,steel,Metal,12);
            for(int i=-4;i<=4;i++)
            {
                Shaft(i*1.692f,.677f,10.036f,.46f,.023f,.023f,steel,Metal,10);
                Shaft(i*1.692f,.674f,10.036f,.036f,.046f,.046f,copper,Metal,12);
            }
            B(0,.577f,9.992f,14.43f,.029f,.03f,ice,Glow);
            for(int i=-6;i<=6;i++)B(i*1.056f,.305f,9.993f,.04f,.419f,.03f,steel,Metal);
            B(0,2.012f,12.687f,14.54f,2.671f,.133f,black);

            // Disque ajouré au-dessus d’une ligne d’eau. Les reflets ondulés
            // reprennent le motif des gravures de bronze des quais.
            for(int i=0;i<40;i++)
            {
                float a=i*PI/40, b=(i+1)*PI/40;
                Vector3 Arc(float angle)=>V(.964f*Cos(angle),1.91f+.964f*Sin(angle),12.526f);
                Tube(Arc(a),Arc(b),.033f,.033f,ice,Glow,8,false);
            }
            B(0,1.894f,12.524f,2.816f,.048f,.051f,ice,Glow);
            for(int k=0;k<3;k++)
                B(k==1?-.21f:.18f,1.78f-k*.114f,12.524f,1.824f-k*.4f,.029f,.043f,0x8db0ad,Display);
            for(int side=-1;side<=1;side+=2)
            {
                for(int k=0;k<16;k++)
                {
                    float x=side*(1.715f+.346f*k);
                    B(x,2.016f,12.519f,.23f,2.66f,.221f,k%2==0?steel:console);
                    if(k%3==0)
                        B(x,2.025f,12.397f,.041f,1.673f+.74f*Sin(k*1.5f),.03f,ice,Glow);
                }
                // Deux subs par côté, pavillons de diffusion et évents accordés.
                float px=side*3.497f;
                for(int k=0;k<2;k++)
                {
                    float x=px+side*(k-.5f)*.827f;
                    B(x,1.084f,10.901f,.798f,.816f,.94f,black);
                    B(x,1.084f,10.431f,.725f,.743f,.041f,console);
                    Tube(V(x,1.093f,10.414f),V(x,1.093f,10.367f),.317f,.317f,steel,Metal,32);
                    Tube(V(x,1.093f,10.367f),V(x,1.093f,10.33f),.271f,.256f,black,Clay,32);
                    Tube(V(x,1.093f,10.33f),V(x,1.093f,10.314f),.123f,.082f,steel,Gloss,24);
                }
                for(int row=0;row<3;row++)
                {
                    float y=1.701f+.412f*row;
                    B(px,y,10.814f,1.165f,.391f,.677f,black,Metal);
                    B(px,y,10.482f,1.061f,.288f,.057f,steel);
                    for(int i=0;i<4;i++)
                        B(px,y-.093f+i*.062f,10.445f,.912f,.037f,.04f,black);
                    B(px+.455f,.111f+y,10.42f,.068f,.023f,.03f,copper,Metal);
                }
                // Caisses de transport en coulisse, pieds escamotés.
                for(int k=0;k<2;k++)
                {
                    float x=side*(5.228f+1.031f*k), y=.98f+k*.604f, z=11.57f;
                    B(x,y,z,1.003f,.594f,.751f,console);
                    for(int edge=-1;edge<=1;edge+=2)
                    {
                        B(x,y+edge*.274f,z,1.025f,.044f,.776f,steel,Metal);
                        B(x+edge*.481f,y,z,.04f,.576f,.768f,steel,Metal);
                    }
                    B(x,y+.085f,z,1.018f,.033f,.766f,steel,Metal);
                    B(x,y-.079f,z-.39f,.216f,.079f,.037f,black);
                    B(x,y-.079f,z-.422f,.176f,.032f,.041f,copper,Metal);
                }
                B(side*6.259f,.978f,11.57f,1.017f,.604f,.778f,steel,Metal);
            }

            // Flight case central et deux platines, commandes orientées vers le DJ.
            const float mixZ=10.558f;
            B(0,1.004f,mixZ,2.694f,.656f,.773f,console);
            B(0,1.334f,mixZ,2.756f,.089f,.869f,timber);
            B(0,.814f,10.144f,2.603f,.023f,.033f,ice,Glow);
            for(int j=0;j<15;j++)B((j-7)*.166f,1.078f,10.147f,.083f,.349f,.063f,timber);
            for(int side=-1;side<=1;side+=2)
            {
                float x=.58f*side;
                B(x,1.421f,mixZ,.556f,.089f,.449f,black);
                B(x,1.466f,mixZ,.533f,.012f,.431f,steel,Metal);
                float platter=x-.047f;
                Shaft(platter,1.47f,mixZ,.022f,.186f,.186f,ivory,Metal,36);
                Shaft(platter,1.492f,mixZ,.012f,.174f,.174f,black,Gloss,36);
                Shaft(platter,1.504f,mixZ,.003f,.056f,.056f,side<0?ice:copper,Display,24);
                Shaft(platter,1.507f,mixZ,.009f,.008f,.008f,ivory,Metal,12);
                Shaft(x+.187f,1.471f,mixZ-.12f,.071f,.037f,.032f,black,Metal,16);
                Tube(V(x+.189f,1.541f,mixZ-.122f),V(x+.141f,1.541f,mixZ+.063f),.008f,.008f,ivory,Metal,8);
                Tube(V(x+.141f,1.541f,mixZ+.063f),V(x+.078f,1.519f,mixZ+.077f),.008f,.008f,ivory,Metal,8);
                B(x+.073f,1.52f,mixZ+.077f,.043f,.029f,.021f,copper);
                B(x+.224f,1.474f,mixZ+.069f,.022f,.012f,.166f,black);
                B(x+.224f,1.483f,mixZ+.051f,.047f,.014f,.022f,ice,Display);
                B(x-.231f,1.483f,mixZ+.169f,.043f,.026f,.034f,0xec9781,Glow);
                B(x+side*.496f,1.538f,mixZ-.043f,.263f,.318f,.26f,black);
                Tube(V(x+side*.496f,1.51f,mixZ-.173f),V(x+side*.496f,1.51f,mixZ-.185f),.087f,.081f,steel,Metal,18);
                B(x+side*.496f,1.631f,mixZ-.178f,.128f,.026f,.019f,steel,Metal);
            }
            B(0,1.435f,mixZ,.44f,.111f,.471f,black,Metal);
            for(int j=0;j<5;j++)
            {
                float x=(j-2)*.076f;
                for(int k=0;k<3;k++)
                    Shaft(x,1.49f,mixZ-.173f+k*.066f,.036f,.018f,.016f,k==2?copper:steel,Metal,10);
                B(x,1.496f,mixZ+.092f,.016f,.011f,.173f,steel,Metal);
                B(x,1.508f,mixZ+.108f+.06f*Sin(j*8.4f),.051f,.023f,.021f,ivory);
                B(x,1.496f,mixZ-.004f,.022f,.012f,.009f,j<3?ice:0xeeb36a,Glow);
            }
        }
    }
}
