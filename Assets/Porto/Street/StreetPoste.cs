using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Bureau de quartier, depuis le seuil jusqu'au tri des colis.
        void Poste(CityPlan.Lot lot)
        {
            const int marine=0x1b3755, bleu=0x366080, canari=0xf0b52e, miel=0xcd831f,
                pierre=0xdad4c5, blanc=0xf4efdb, acier=0x778488, bois=0xbe8856, boisClair=0xd1a571,
                ardoise=0x253237, menthe=0x65c4b3, brique=0xac4a3b, froid=0xe0f2ff;
            const float sol=.04f;
            float bord=lot.w*.5f;
            void Mur(float x,float y,float z,float l,float h,float d,int couleur)
            {
                B(x,y,z,l,h,d,couleur);
                Solid(x,y,z,l,h,d);
            }

            void Lettre(float x,float y,float z,float taille,int fond,int trait)
            {
                B(x,y,z,taille,.624f*taille,.022f,fond,Display);
                foreach(int s in new[]{-1,1})
                {
                    Tube(V(x,y-.045f*taille,z-.021f),V(x+s*.478f*taille,y+.288f*taille,z-.021f),
                        .027f*taille,.027f*taille,trait,Display,8);
                    Tube(V(x+s*.477f*taille,y-.292f*taille,z-.021f),V(x+s*.157f*taille,y+.045f*taille,z-.021f),
                        .016f*taille,.016f*taille,trait,Display,8);
                }
            }

            // La marquise et ses deux supports en pierre sont posés côté rue.
            Mur(0,3.49f,lot.d/2,lot.w,.22f,lot.d,blanc);
            Mur(0,1.7f,lot.d-.11f,lot.w,3.4f,.22f,pierre);
            Mur(0,3.052f,.018f,lot.w,1.096f,.442f,marine);
            B(0,3.405f,-.221f,lot.w,.094f,.083f,canari);
            B(0,2.563f,-.23f,lot.w,.061f,.091f,miel);
            Lettre(-4.41f,3.043f,-.241f,.811f,canari,marine);
            Mur(0,2.41f,.062f,2.44f,.188f,.207f,ardoise);
            B(0,2.313f,.061f,1.868f,.017f,.08f,froid,Glow);
            foreach(int s in new[]{-1,1})
            {
                Mur((bord-.106f)*s,1.7f,4,.212f,3.4f,8,pierre);
                B((bord-.23f)*s,.137f,4,.053f,.194f,7.67f,marine);
                const float baie=4.35f;
                float cx=3.325f*s;
                Solid(cx,1.25f,.037f,baie,2.5f,.218f);
                B(cx,.158f,.012f,baie,.316f,.229f,marine);
                B(cx,.304f,-.086f,baie,.058f,.147f,canari);
                B(cx,2.224f,.026f,baie,.068f,.131f,marine);
                B(s*5.281f,1.327f,.02f,.438f,2.65f,.323f,marine);
                for(int i=0;i<=3;i++)
                    B((1.211f+i*1.276f)*s,1.305f,.017f,i==0?.122f:.046f,2.504f,.162f,marine,Metal);
                for(int i=0;i<10;i++)
                {
                    float x=(1.439f+.377f*i)*s;
                    B(x,1.141f,.034f,.312f,.048f,.021f,i%3==1?blanc:canari,Display);
                }
                if(shopGlass)
                {
                    float x=s*3.142f;
                    var a=V(x-1.929f,.28f,.031f);var b=V(x-1.929f,2.515f,.031f);
                    var c=V(x+1.929f,2.515f,.031f);var d=V(x+1.929f,.28f,.031f);
                    Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                    Quad(d,c,b,a,Chalk,FinishType.StoreGlass);
                }
            }

            Solid(0,0,4,lot.w,sol*2,8);
            for(int i=0;i<48;i++)
                B(0,.02f,(i+.5f)/6f,lot.w-.04f,sol,1/6f,Tone(boisClair,.976f+.052f*Cos(i*5)));
            B(0,.043f,.803f,2.303f,.006f,1.542f,ardoise);
            for(int i=0;i<7;i++)B(0,.048f,.185f+.202f*i,2.257f,.004f,.017f,0x434e50);
            B(0,.042f,4.093f,3.479f,.005f,.062f,canari);
            for(int i=-1;i<=1;i+=2)
                B(i*1.71f,.042f,4.233f,.061f,.005f,.288f,canari);

            // Rails linéaires et plafonniers circulaires suspendus devant le comptoir.
            foreach(int s in new[]{-1,1})
            {
                float x=s*3.74f;
                B(x,3.31f,4,.263f,.14f,7.64f,marine,Metal);
                for(int j=0;j<3;j++)B(x,3.231f,1.57f+j*2.45f,.175f,.028f,2.247f,froid,Glow);
                owner.Lights.Showcase(group.TransformPoint(V(s*3.52f,3.164f,1.25f)),group.forward*.68f,true);
            }
            for(int i=-1;i<=1;i++)
            {
                float x=i*1.587f;
                Shaft(x,2.885f,4.93f,.515f,.011f,.011f,ardoise,Metal);
                Shaft(x,2.825f,4.93f,.126f,.289f,.245f,canari,Metal,32);
                Shaft(x,2.803f,4.93f,.028f,.256f,.256f,blanc,Glow,32);
            }
            owner.Lights.Lantern(group.TransformPoint(V(0,2.747f,4.93f)));
            owner.Lights.Lantern(group.TransformPoint(V(.1f,3.021f,1.668f)));

            // Emballage kraft, bande de fermeture et étiquette d'acheminement.
            void Colis(float x,float y,float z,float l,float h,float d,int type)
            {
                float face=z-d/2;
                int carton=type%3==0?0xb38555:type%3==1?0xd2a771:0xc29060;
                int ruban=type%4==1?bleu:0x926232;
                B(x,y+h*.5f,z,l,h,d,carton);
                B(x,y+h+.002f,z,.069f,.005f,d,ruban);
                B(x,y+h*.813f,face-.004f,.069f,h*.374f,.009f,ruban);
                B(x-l*.246f,y+h*.518f,face-.005f,l*.342f,h*.502f,.011f,blanc,Display);
                B(x-l*.246f,y+h*.625f,face-.013f,l*.258f,h*.072f,.006f,ardoise);
                B(x-l*.281f,y+h*.493f,face-.013f,l*.185f,h*.05f,.006f,acier);
            }

            // Dos de la banque d'accueil et sortie de service.
            B(-.45f,1.722f,7.699f,3.71f,3.362f,.183f,bleu);
            Lettre(-.494f,2.321f,7.589f,1.202f,blanc,bleu);
            for(int i=0;i<3;i++)B(-1.384f+.037f*i,2.15f+i*.126f,7.573f,.375f+i*.071f,.045f,.034f,canari,Display);
            B(-3.595f,1.229f,7.713f,1.283f,2.389f,.15f,marine);
            B(-3.595f,1.187f,7.628f,1.147f,2.265f,.055f,bois);
            B(-3.593f,1.668f,7.589f,.715f,.44f,.037f,bleu,Gloss);
            B(-3.2f,1.032f,7.559f,.17f,.034f,.068f,Chrome,Metal);

            // Comptoir, plateau abaissé, balance et tampon à main.
            Solid(0,.819f,5.393f,lot.w,1.577f,.086f);
            Solid(0,.576f,5.444f,4.876f,1.071f,1.008f);
            B(0,.111f,5.459f,4.651f,.142f,.809f,ardoise);
            B(0,.488f,5.453f,4.739f,.621f,.862f,bois);
            B(0,.833f,5.444f,4.876f,.071f,1.008f,blanc);
            B(.699f,.635f,5.242f,3.319f,.821f,.506f,canari);
            B(.699f,1.078f,5.441f,3.468f,.077f,1.012f,marine);
            B(.699f,.956f,4.975f,3.306f,.047f,.031f,miel);
            Lettre(.611f,.629f,4.971f,.624f,marine,canari);
            B(-1.693f,.9135f,5.404f,.762f,.09f,.547f,ardoise);
            B(-1.693f,.9775f,5.404f,.782f,.038f,.56f,acier,Metal);
            B(-1.693f,.914f,5.122f,.237f,.055f,.018f,menthe,Display);
            Colis(-1.66f,.9965f,5.405f,.514f,.285f,.377f,1);
            B(.423f,1.1415f,5.628f,.359f,.05f,.212f,ardoise);
            B(.423f,1.269f,5.536f,.072f,.264f,.074f,acier,Metal);
            B(.423f,1.46f,5.557f,.6f,.34f,.072f,ardoise);
            B(.423f,1.46f,5.598f,.551f,.298f,.014f,bleu,Display);
            B(-.412f,1.128f,5.249f,.349f,.023f,.229f,blanc);
            Shaft(-.773f,1.1165f,5.35f,.044f,.067f,.067f,ardoise,Metal);
            Shaft(-.773f,1.16f,5.35f,.068f,.034f,.026f,bois);
            Oval(V(-.773f,1.238f,5.35f),V(.044f,.036f,.044f),brique,Gloss);
            Colis(1.767f,1.1165f,5.441f,.637f,.419f,.469f,0);

            // À gauche, consignes à petites et grandes portes, chacune avec sa serrure.
            Mur(-3.865f,1.37f,5.757f,2.844f,2.66f,.814f,marine);
            B(-3.865f,2.542f,5.324f,2.792f,.24f,.071f,canari);
            for(int i=0;i<5;i++)
            {
                float x=-4.977f+.556f*i;
                float y=.177f;
                for(int j=0;j<5;j++)
                {
                    float h=j==i%3?.727f:.368f;
                    B(x,y+h/2,5.323f,.537f,h-.019f,.07f,(i+j)%4==0?0xa6b6bc:0xd0d6cd,Metal);
                    B(x-.098f,y+h-.094f,5.28f,.184f,.064f,.023f,blanc);
                    Tube(V(x+.199f,y+h-.094f,5.292f),V(x+.199f,y+h-.094f,5.255f),.027f,.027f,ardoise,Metal);
                    y+=h;
                }
            }

            // À droite, stockage sur crémaillères et desserte pour le tri.
            B(3.823f,.527f,5.419f,2.948f,.974f,.138f,marine);
            B(3.823f,1.046f,5.415f,2.948f,.064f,.269f,boisClair);
            for(int i=-1;i<=1;i++)B(3.824f+i*.956f,.512f,5.336f,.912f,.859f,.05f,bleu);
            for(int i=0;i<5;i++)
                B(3.421f,.187f+i*.559f,7.274f,3.575f,.043f,.823f,acier,Metal);
            for(int i=0;i<=4;i++)
                B(1.659f+.881f*i,1.254f,7.274f,.046f,2.427f,.812f,marine,Metal);
            for(int i=0;i<4;i++)
            for(int j=0;j<4;j++)
            {
                if((i+3*j)%7==0)continue;
                Colis(2.119f+.877f*i,.2085f+.559f*j,7.208f,.647f+.037f*j,
                    .259f+.061f*((i+j)%4),.48f+.025f*i,5*i+j);
            }
            B(3.416f,2.591f,7.265f,3.62f,.239f,.873f,marine);
            B(3.416f,2.489f,6.816f,3.655f,.042f,.044f,canari);

            // Automate d'affranchissement. Capot cintré, plateau de pesée, imprimante et lecteur.
            const float borne=-2.898f, axe=2.26f;
            Solid(borne,.968f,axe,1.258f,1.86f,1.095f);
            B(borne,.119f,axe,1.125f,.158f,.796f,ardoise);
            B(borne,.568f,axe,1.188f,.74f,.86f,canari);
            B(borne,.906f,2.185f,1.258f,.092f,1.02f,marine);
            B(borne,.533f,1.816f,1.017f,.494f,.04f,miel);
            B(borne,.53f,1.792f,.993f,.47f,.019f,canari);
            B(borne,.632f,1.77f,.42f,.069f,.064f,ardoise);
            B(borne,.606f,1.721f,.223f,.011f,.117f,blanc);
            B(borne,1.3f,2.467f,1.185f,.762f,.445f,canari);
            Tube(V(borne-.593f,1.679f,2.467f),V(borne+.593f,1.679f,2.467f),.221f,.221f,canari,Clay,28);
            B(borne-.119f,1.398f,2.229f,.769f,.496f,.054f,marine);
            B(borne-.119f,1.398f,2.196f,.7f,.427f,.02f,froid,Display);
            for(int i=0;i<3;i++)
                B(borne-.12f,1.518f-i*.121f,2.181f,.595f,.093f,.014f,i==0?bleu:i==1?menthe:canari,Display);
            B(borne+.409f,1.377f,2.196f,.207f,.34f,.104f,ardoise);
            B(borne+.409f,1.459f,2.137f,.162f,.084f,.023f,menthe,Display);
            for(int i=-1;i<=1;i++)
            for(int j=0;j<3;j++)
                B(borne+.409f+i*.053f,1.368f-j*.051f,2.135f,.036f,.029f,.022f,i==1?menthe:pierre);
            B(borne-.141f,.984f,1.964f,.734f,.064f,.478f,acier,Metal);
            B(borne+.436f,.968f,1.942f,.189f,.032f,.329f,canari);
            B(borne+.436f,.983f,1.942f,.111f,.024f,.237f,ardoise);
            Shaft(borne,1.874f,2.461f,.46f,.023f,.023f,acier,Metal);
            Tube(V(borne,2.425f,2.498f),V(borne,2.425f,2.398f),.274f,.274f,marine,Metal,32);
            Lettre(borne,2.425f,2.382f,.349f,blanc,marine);

            // Plan de préparation avec joues arrondies, bobine d'adhésif et paquets à plat.
            const float table=2.972f;
            Solid(table,.536f,2.165f,2.12f,.992f,.922f);
            B(table,.15f,2.165f,1.556f,.22f,.603f,marine);
            B(table,.592f,2.165f,1.261f,.664f,.851f,bleu);
            B(table,.978f,2.165f,1.214f,.108f,.925f,boisClair);
            foreach(int s in new[]{-1,1})
            {
                Shaft(table+s*.628f,.26f,2.165f,.664f,.424f,.424f,bleu,Clay,32);
                Shaft(table+s*.605f,.924f,2.165f,.108f,.462f,.462f,boisClair,Clay,32);
            }
            Colis(table+.527f,1.032f,2.283f,.489f,.386f,.392f,1);
            for(int j=0;j<4;j++)
                B(table-.615f,1.046f+j*.03f,2.103f,.482f-.019f*(j%2),.029f,.392f,j==3?blanc:bois);
            B(table-.615f,1.154f,2.224f,.256f,.009f,.034f,bleu);
            B(table-.787f,1.154f,2.0f,.073f,.009f,.09f,brique);
            B(table,1.052f,2.259f,.265f,.04f,.174f,ardoise);
            B(table+.093f,1.106f,2.259f,.05f,.148f,.168f,ardoise);
            B(table+.093f,1.181f,2.259f,.069f,.016f,.181f,Chrome,Metal);
            Tube(V(table-.045f,1.152f,2.199f),V(table-.045f,1.152f,2.319f),.091f,.091f,miel,Clay,24);
            Tube(V(table-.045f,1.152f,2.197f),V(table-.045f,1.152f,2.321f),.049f,.049f,blanc,Clay,20);
            Tube(V(table-.045f,1.152f,2.195f),V(table-.045f,1.152f,2.323f),.036f,.036f,ardoise,Clay,20);

            // Papeterie sur crémaillères. Les casiers et les pochettes se lisent de l’allée latérale.
            Solid(5.104f,1.208f,2.764f,.394f,2.336f,3.465f);
            B(5.217f,1.204f,2.764f,.151f,2.328f,3.465f,bleu);
            for(int j=0;j<4;j++)
            {
                float y=.469f+.481f*j;
                B(5.065f,y,2.764f,.316f,.052f,3.42f,boisClair);
                for(int i=0;i<7;i++)
                {
                    float z=1.353f+.469f*i;
                    int c=(i*7+j)%5;
                    B(5.084f,y+.212f,z,.107f,.374f,.395f,c==1?brique:c==2?canari:c==3?menthe:blanc);
                    B(5.018f,y+.197f,z,.031f,.218f,.296f,bleu);
                    B(4.997f,y+.242f,z,.016f,.025f,.218f,pierre);
                }
                B(4.921f,y+.054f,2.764f,.032f,.084f,3.457f,marine);
            }
            // Panneau des formats de courrier en pictogrammes, trappes de dépôt.
            Solid(-5.16f,1.314f,2.768f,.314f,1.603f,3.733f);
            B(-5.241f,1.314f,2.768f,.146f,1.603f,3.733f,marine);
            for(int i=0;i<3;i++)
            {
                float z=1.548f+i*1.218f;
                B(-5.137f,1.314f,z,.067f,1.481f,1.149f,i==2?bleu:canari);
                B(-5.087f,1.124f,z,.049f,.15f,.581f+i*.119f,ardoise);
                B(-5.047f,1.207f,z,.116f,.043f,.661f+i*.119f,acier,Metal);
                B(-5.09f,1.678f,z,.027f,.217f+.066f*i,.37f+.095f*i,blanc,Display);
                foreach(int s in new[]{-1,1})
                    Tube(V(-5.069f,1.653f,z),V(-5.069f,1.768f+i*.032f,z+s*(.165f+.047f*i)),.011f,.011f,marine);
            }
        }
    }
}
