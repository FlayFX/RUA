using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Centre d'emploi. Depuis le seuil, la file publique mène au guichet
        // bas. Les deux ailes ouvrent sur l'attente et les postes autonomes.
        void Emploi(CityPlan.Lot lot)
        {
            const int blue=0x203e59, red=0xb84535, amber=0xe39d39, teal=0x268987,
                pale=0xf0ebdc, wall=0xdad7c7, oak=0xbf915e, dark=0x26313b, ice=0xd7f1ff;
            const float floor=.045f;
            float edge=lot.w/2, depth=lot.d;
            void Panel(float x,float y,float z,float w,float h,float d,int c)
            {
                B(x,y,z,w,h,d,c);
                Solid(x,y,z,w,h,d);
            }
            void Pane(float left,float right,float bottom,float top)
            {
                if(!shopGlass)return;
                var a=V(left,bottom,.044f);var b=V(left,top,.044f);
                var c=V(right,top,.044f);var d=V(right,bottom,.044f);
                Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                Quad(d,c,b,a,Chalk,FinishType.StoreGlass);
            }
            // Menuiseries, imposte et marquage contrasté des baies.
            Panel(0,3.49f,depth/2,lot.w,.22f,depth,pale);
            Panel(0,1.7f,depth-.126f,lot.w,3.4f,.252f,wall);
            Panel(0,3.043f,.029f,lot.w,1.114f,.456f,blue);
            B(0,3.423f,-.197f,lot.w,.054f,.086f,teal);
            // Même symbole de mallette à l’extérieur et derrière le guichet.
            const float signX=-5.28f;
            B(signX,3.01f,-.238f,.614f,.349f,.057f,pale,Display);
            B(signX,3.247f,-.242f,.245f,.045f,.049f,pale,Display);
            foreach(int s in new[]{-1,1})
                B(signX+s*.1f,3.208f,-.242f,.043f,.102f,.049f,pale,Display);
            B(signX,3.047f,-.275f,.617f,.029f,.025f,blue);
            B(signX,3.047f,-.297f,.083f,.078f,.023f,amber);
            B(0,2.593f,-.199f,lot.w,.066f,.08f,red);
            B(0,2.378f,.056f,2.56f,.216f,.192f,dark,Metal);
            Solid(0,2.378f,.056f,2.56f,.216f,.192f);
            B(0,2.304f,-.05f,1.97f,.022f,.023f,ice,Glow);
            for(int side=-1;side<=1;side+=2)
            {
                Panel(side*(edge-.115f),1.72f,depth/2,.23f,3.44f,depth,wall);
                B(side*(edge-.24f),.137f,depth/2,.053f,.19f,depth,dark);
                float cx=side*3.85f;
                Solid(cx,1.25f,.036f,5.30f,2.5f,.21f);
                B(cx,.152f,.028f,5.30f,.304f,.207f,blue);
                B(cx,2.219f,.028f,5.30f,.066f,.145f,blue);
                B(side*6.245f,1.25f,.008f,.51f,2.5f,.33f,blue);
                Pane(side*3.615f-2.355f,side*3.615f+2.355f,.30f,2.485f);
                // Vitres délimitées par un joint sombre et deux bandes de sécurité.
                for(int j=0;j<4;j++)
                    B(side*(1.26f+j*1.57f),1.25f,.011f,j==0?.12f:.057f,2.5f,.182f,dark,Metal);
                for(int j=0;j<14;j++)
                {
                    float x=side*(1.442f+j*.34f);
                    B(x,1.37f,.044f,.236f,.052f,.012f,j%4==0?red:pale,Display);
                    B(x,.942f,.044f,.236f,.028f,.012f,teal,Display);
                }
                B(side*1.264f,1.17f,-.089f,.083f,2.3f,.025f,teal);
            }

            // Sol souple imitation bois avec une bande d'orientation vers le comptoir.
            Solid(0,0,depth/2,lot.w,floor*2,depth);
            for(int i=0;i<50;i++)
                B(0,floor/2,.1f+.20f*i,lot.w-.04f,floor,.20f,Tone(0xb39874,.98f+.035f*Cos(7*i)));
            B(0,.048f,.796f,2.375f,.006f,1.508f,dark);
            B(0,.049f,3.34f,1.418f,.008f,3.578f,0x32566a);
            for(int i=-1;i<=1;i++)B(.101f*i,.056f,3.014f,.043f,.006f,2.923f,0xaac8c3);
            for(int s=-1;s<=1;s+=2)
                Tube(V(s*.17f,.051f,4.53f),V(0,.051f,4.72f),.032f,.032f,pale,Display,8);

            // Dalles lumineuses et baffles acoustiques du poste d'accueil.
            foreach(float z in new[]{1.83f,4.65f,7.59f})
            foreach(float x in new[]{-3.95f,0,3.95f})
            {
                B(x,3.348f,z,1.394f,.064f,.666f,0x77848a,Metal);
                B(x,3.304f,z,1.313f,.025f,.595f,ice,Glow);
            }
            for(int j=-8;j<=8;j++)B(.312f*j,3.21f,5.918f,.102f,.34f,2.216f,oak);
            foreach(float x in new[]{-3.75f,3.75f})
                owner.Lights.Showcase(group.TransformPoint(V(x,3.174f,2.68f)),group.forward*.74f,false);
            owner.Lights.Lantern(group.TransformPoint(V(0,2.862f,5.13f)));
            owner.Lights.Lantern(group.TransformPoint(V(.08f,2.924f,1.903f)));

            // Le cadran reste piloté par l'horloge du quartier.
            Panel(0,1.697f,8.855f,5.32f,3.39f,1.80f,red);
            for(int s=-1;s<=1;s+=2)
            {
                B(s*2.54f,1.732f,7.908f,.048f,3.31f,.134f,amber);
                // Deux portes de bureaux, bande de confidentialité en verre dépoli.
                float x=s*4.388f;
                B(x,1.183f,9.715f,1.33f,2.366f,.11f,dark);
                B(x,1.154f,9.637f,1.211f,2.238f,.08f,blue);
                B(x,1.608f,9.587f,.917f,.71f,.032f,0x8caaab,Gloss);
                B(x,1.543f,9.566f,.917f,.14f,.021f,wall);
                B(x+s*.424f,1.002f,9.556f,.205f,.036f,.093f,Chrome,Metal);
                B(x-s*.836f,1.493f,9.676f,.265f,.256f,.141f,teal);
                for(int i=0;i<(s<0?1:2);i++)
                    B(x-s*.836f+(s<0?0:i*.077f-.0385f),1.493f,9.6f,.031f,.127f,.02f,pale,Display);
            }
            const float clockX=1.747f,clockY=2.353f;
            Tube(V(clockX,clockY,7.96f),V(clockX,clockY,7.851f),.383f,.383f,blue,Metal,40);
            Tube(V(clockX,clockY,7.851f),V(clockX,clockY,7.835f),.348f,.348f,pale,Display,40);
            for(int j=0;j<12;j++)
                B(clockX+.302f*Cos(j*PI/6),clockY+.302f*Sin(j*PI/6),7.829f,.026f,.026f,.012f,dark);
            owner.Clock=group.TransformPoint(V(clockX,clockY,7.811f));
            Tube(V(clockX,clockY,7.835f),V(clockX,clockY,7.766f),.032f,.032f,amber,Metal,14);
            // Mallette en relief sur le mur du fond, répétée sur les écrans.
            B(-.68f,2.192f,7.895f,1.22f,.752f,.10f,pale,Display);
            B(-.68f,2.23f,7.831f,1.234f,.051f,.035f,red);
            B(-.68f,2.23f,7.809f,.152f,.165f,.034f,amber);
            for(int i=-1;i<=1;i+=2)B(-.68f+i*.221f,2.642f,7.899f,.085f,.158f,.107f,pale,Display);
            B(-.68f,2.731f,7.899f,.527f,.076f,.107f,pale,Display);

            // Partie basse à gauche, tablette haute et trieur à droite.
            Solid(0,.591f,5.68f,4.80f,1.092f,1.06f);
            Solid(0,.914f,5.62f,lot.w,1.738f,.09f);
            B(0,.113f,5.71f,4.379f,.136f,.862f,dark);
            B(0,.493f,5.71f,4.48f,.642f,.957f,oak);
            B(0,.841f,5.71f,4.58f,.056f,1.036f,pale);
            B(.723f,.972f,5.38f,3.047f,.212f,.304f,oak);
            B(.723f,1.108f,5.379f,3.126f,.066f,.392f,pale);
            B(.723f,.566f,5.193f,3.047f,.946f,.089f,blue);
            B(.725f,.99f,5.141f,3.05f,.045f,.028f,teal);
            for(int j=0;j<9;j++)B(-2.123f+j*.141f,.484f,5.209f,.057f,.606f,.075f,0x966a43);
            Planter(-1.942f,.87f,5.75f,.158f,0);
            B(.423f,.891f,5.883f,.328f,.044f,.25f,dark);
            B(.423f,1.067f,5.84f,.057f,.343f,.07f,Iron,Metal);
            B(.423f,1.323f,5.841f,.622f,.365f,.073f,dark);
            B(.423f,1.33f,5.884f,.562f,.313f,.017f,0x78adbd,Display);
            for(int k=0;k<3;k++)
            {
                float y=1.145f+k*.047f;
                B(1.482f,y+.018f,5.369f,.342f,.036f,.248f,pale);
                B(1.482f,y+.04f,5.369f,.35f,.009f,.26f,k==1?teal:red);
            }
            B(-1.451f,.882f,5.532f,.302f,.024f,.395f,blue);
            B(-1.451f,.895f,5.532f,.268f,.008f,.358f,pale);
            for(int k=0;k<5;k++)B(-1.46f,.902f,5.65f-.04f*k,.219f,.006f,.012f,k==0?red:blue);

            // Liste d'offres de l'autre côté de l'attente. Les feuilles varient en
            // hauteur et en couleur, sans texte de remplissage ni nom de candidat.
            const float board=-4.32f;
            Panel(board,1.337f,5.626f,3.84f,2.584f,.142f,blue);
            B(board,1.638f,5.53f,3.326f,1.408f,.072f,oak);
            B(board,1.638f,5.485f,3.242f,1.32f,.032f,0x935f43);
            for(int n=0;n<10;n++)
            {
                float x=board+(n%5-2)*.619f,y=1.346f+n/5*.586f+Sin(n*8)*.031f;
                int accent=n%3==0?teal:n%3==1?red:blue;
                B(x,y,5.453f,.392f,.492f,.037f,n%4==0?0xf9e0a4:pale,Display);
                B(x,y+.135f,5.428f,.317f,.069f,.015f,accent);
                for(int k=0;k<3+n%2;k++)
                {
                    float len=.301f-(n+k)%3*.037f;
                    B(x-.147f+len*.5f,y+.046f-k*.055f,5.428f,len,.017f,.015f,Iron);
                }
                Oval(V(x,y+.215f,5.417f),V(.023f,.023f,.017f),accent,Metal,8);
            }
            B(board,.842f,5.438f,3.45f,.061f,.239f,pale);
            B(board,2.352f,5.442f,3.45f,.051f,.227f,oak);
            B(board,2.316f,5.37f,3.34f,.025f,.059f,ice,Glow);

            // Deux poutres de trois places tournées vers l'affichage. Coques et
            // bord avant arrondi, traverses et piètements à patins réglables.
            void Seats(float x,float z)
            {
                B(x,.397f,z,2.096f,.078f,.122f,dark,Metal);
                Solid(x,.5f,z,2.087f,.91f,.63f);
                for(int i=-1;i<=1;i++)
                {
                    float u=x+i*.721f;
                    int shade=i==0?amber:teal;
                    B(u,.487f,z,.598f,.079f,.475f,shade);
                    Tube(V(u-.299f,.487f,z+.237f),V(u+.299f,.487f,z+.237f),.04f,.04f,shade,Clay,12);
                    B(u,.739f,z-.226f,.596f,.425f,.075f,shade);
                    Tube(V(u-.298f,.952f,z-.226f),V(u+.298f,.952f,z-.226f),.038f,.038f,shade,Clay,12);
                    for(int k=-1;k<=1;k+=2)
                        Tube(V(u+.203f*k,.397f,z),V(u+.203f*k,.824f,z-.288f),.023f,.023f,dark,Metal,8);
                }
                for(int s=-1;s<=1;s+=2)
                {
                    float u=x+s*.794f;
                    Tube(V(u,.094f,z-.268f),V(u,.094f,z+.268f),.035f,.035f,Chrome,Metal,10);
                    Shaft(u,.094f,z,.308f,.039f,.034f,Chrome,Metal,10);
                    for(int k=-1;k<=1;k+=2)Shaft(u,floor,z+k*.24f,.035f,.048f,.047f,dark);
                }
            }
            Seats(-4.20f,1.57f);
            Seats(-4.605f,3.442f);

            // Libre-service. Écran décalé pour le clavier, acheminement des
            // câbles dans la console, casque et joues de confidentialité.
            Solid(4.338f,.944f,5.067f,3.775f,1.798f,1.094f);
            B(4.338f,1.268f,5.562f,3.787f,2.447f,.139f,blue);
            B(4.338f,.912f,5.022f,3.776f,.065f,.982f,oak);
            B(4.338f,.862f,4.536f,3.773f,.041f,.051f,teal);
            for(int j=0;j<=3;j++)
            {
                float u=2.488f+j*1.231f;
                B(u,.474f,5.086f,.068f,.858f,.825f,wall);
                B(u,1.389f,5.075f,.053f,.895f,.844f,pale);
                Tube(V(u,1.836f,4.654f),V(u,1.836f,5.495f),.027f,.027f,pale);
            }
            for(int j=0;j<3;j++)
            {
                float x=3.1035f+j*1.231f;
                int accent=j==1?red:teal;
                B(x,2.176f,5.476f,.995f,.23f,.061f,accent);
                for(int n=0;n<=j;n++)
                    B(x+.093f*(n-j*.5f),2.175f,5.43f,.038f,.138f,.036f,pale,Display);
                B(x,1.292f,5.414f,.106f,.687f,.158f,Iron,Metal);
                B(x,1.435f,5.307f,.777f,.473f,.078f,dark);
                B(x,1.446f,5.263f,.719f,.4f,.014f,ice,Display);
                B(x-.248f,1.446f,5.251f,.22f,.4f,.011f,accent,Display);
                Oval(V(x-.249f,1.525f,5.236f),V(.05f,.059f,.012f),pale,Display);
                Oval(V(x-.249f,1.428f,5.236f),V(.089f,.046f,.012f),pale,Display);
                for(int n=0;n<5;n++)
                {
                    float w=.401f-.052f*((n+j)%3);
                    B(x-.091f+w*.5f,1.576f-.055f*n,5.248f,w,n==0?.032f:.017f,.015f,blue,Display);
                }
                B(x-.007f,1.3f,5.248f,.164f,.046f,.015f,accent,Display);
                B(x-.049f,.961f,4.818f,.507f,.032f,.176f,dark);
                for(int n=0;n<4;n++)B(x-.049f,.981f,4.76f+n*.037f,.464f,.012f,.025f,0x48535b);
                Oval(V(x+.317f,.972f,4.795f),V(.041f,.029f,.071f),Iron);
            }

            // Borne de ticket en bordure de l'entrée, hors de la ligne de marche.
            const float kiosk=2.586f;
            Solid(kiosk,.929f,1.507f,.577f,1.766f,.5f);
            B(kiosk,.09f,1.507f,.55f,.09f,.481f,dark,Metal);
            B(kiosk,.668f,1.516f,.382f,1.104f,.281f,red);
            B(kiosk,.93f,1.355f,.293f,.109f,.068f,dark);
            B(kiosk,.928f,1.296f,.128f,.011f,.096f,pale);
            B(kiosk,1.45f,1.522f,.544f,.655f,.229f,red);
            B(kiosk,1.449f,1.405f,.469f,.568f,.039f,dark);
            B(kiosk,1.448f,1.379f,.415f,.503f,.018f,ice,Display);
            for(int j=0;j<3;j++)
                B(kiosk,1.571f-.12f*j,1.362f,.34f,.092f,.019f,j==0?blue:j==1?teal:amber,Display);
            Tube(V(kiosk-.272f,1.774f,1.522f),V(kiosk+.272f,1.774f,1.522f),.115f,.115f,red,Clay,24);

            // Dos du guichet. Présentoirs à prospectus sur les murs latéraux.
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*6.13f;
                B(x,1.527f,2.41f,.275f,1.61f,2.525f,blue);
                Solid(side*6.054f,1.527f,2.41f,.457f,1.61f,2.525f);
                for(int row=0;row<2;row++)
                {
                    float y=1.158f+.674f*row;
                    B(side*5.913f,y-.237f,2.41f,.219f,.054f,2.434f,oak);
                    for(int column=0;column<6;column++)
                    {
                        float z=1.436f+.388f*column;
                        int c=(column+row)%3;
                        B(side*5.956f,y,z,.095f,.423f,.304f,c==0?red:c==1?teal:amber);
                        B(side*5.903f,y+.108f,z,.016f,.044f,.211f,pale);
                        B(side*5.903f,y+.021f,z,.016f,.014f,.182f,pale);
                    }
                    B(side*5.847f,y-.126f,2.41f,.043f,.102f,2.42f,wall);
                }
                B(side*4.321f,.548f,6.03f,3.119f,1.006f,.666f,oak);
                B(side*4.321f,1.062f,6.03f,3.202f,.038f,.699f,wall);
                Solid(side*4.321f,.559f,6.03f,3.2f,1.028f,.693f);
                Planter(side*5.366f,1.082f,6.046f,.224f,0);
                for(int n=0;n<11;n++)
                {
                    float u=side*(3.162f+n*.083f);
                    B(u,1.254f,6.019f,.079f,.347f,.29f,n%4==0?teal:blue);
                    B(u,1.301f,6.168f,.061f,.136f,.016f,pale);
                }
            }
        }
    }
}
