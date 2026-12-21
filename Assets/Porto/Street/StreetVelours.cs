using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Le théâtre occupe le lot complet. Le foyer se termine au guichet,
        // aux doubles portes de la salle et au vestiaire, sur le même alignement.
        void Velours(CityPlan.Lot lot)
        {
            const int wine=0x681f31, garnet=0x8e243a, dark=0x3d1925, drape=0x9b263c,
                plum=0x502439, wood=0x3f2626, oak=0x694031, gild=0xc18e49, edge=0xe3bc7e,
                limestone=0xd5bfa0, chalk=0xe8d6b5, silk=0xffdda2, bottle=0x194444,
                graphite=0x29232a, turquoise=0x358880;
            const float back=8.8f, level=.04f;
            float w=lot.w,d=lot.d,half=.5f*w;
            void Wall(float x,float y,float z,float sx,float sy,float sz,int paint)
            {
                B(x,y,z,sx,sy,sz,paint);
                Solid(x,y,z,sx,sy,sz);
            }

            // Tous les éléments du vestibule restent en retrait des montants,
            // y compris les appliques et les sièges. Le seuil fait 2,8 m.
            Wall(0,0,d/2,w,level*2,d,graphite);
            Wall(0,3.48f,d/2,w,.24f,d,limestone);
            Wall(0,3.08f,.04f,w,.96f,.36f,wine);
            Wall(0,1.68f,d-.115f,w,3.36f,.23f,wood);
            for(int s=-1;s<=1;s+=2)
            {
                Wall(s*(half-.115f),1.68f,d/2,.23f,3.36f,d,wine);
                Wall(s*(half+1.4f)/2,1.32f,.042f,half-1.4f,2.64f,.35f,wine);
            }

            // Façade de boulevard à caissons peints. Auvents suspendus et
            // encadrements en relief, sans supports au milieu du trottoir.
            B(0,3.485f,-.17f,w,.197f,.348f,dark);
            B(0,3.353f,-.216f,w,.045f,.17f,gild,Metal);
            B(0,2.699f,-.167f,w,.119f,.105f,wood);
            B(0,2.766f,-.226f,w,.036f,.027f,edge,Metal);
            B(0,.045f,.22f,2.794f,.017f,.44f,gild,Metal);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*4.95f;
                B(x,.226f,-.162f,7.096f,.452f,.131f,wood);
                B(x,.494f,-.184f,7.096f,.084f,.107f,gild,Metal);
                foreach(float start in new[]{1.67f,4.96f,8.218f})
                {
                    float u=s*start;
                    B(u,1.78f,-.184f,.425f,3.298f,.23f,dark);
                    B(u,.318f,-.209f,.512f,.636f,.295f,wood);
                    B(u,.681f,-.211f,.484f,.09f,.288f,gild,Metal);
                    B(u,1.627f,-.274f,.321f,1.871f,.11f,garnet);
                    B(u,2.559f,-.194f,.532f,.145f,.347f,gild,Metal);
                    B(u,2.396f,-.225f,.441f,.188f,.279f,limestone);
                    Solid(u,1.31f,-.226f,.435f,2.62f,.228f);
                    for(int j=-1;j<=1;j++)B(u+.083f*j,1.524f,-.331f,.021f,1.429f,.021f,wine);
                }

                // Sous verre, deux affiches originales en aplats, plume et lune.
                for(int i=0;i<2;i++)
                {
                    float cx=s*(i==0?3.282f:6.597f);
                    int paint=i==0?bottle:plum;
                    B(cx,1.592f,-.152f,2.785f,2.034f,.083f,garnet);
                    B(cx,1.59f,-.199f,2.437f,1.891f,.063f,dark);
                    B(cx,1.59f,-.242f,1.609f,1.832f,.069f,gild,Metal);
                    B(cx,1.59f,-.281f,1.504f,1.734f,.019f,paint,Display);
                    float disc=cx+s*.245f;
                    Tube(V(disc,1.924f,-.293f),V(disc,1.924f,-.297f),.383f,.383f,
                        i==0?0xe8b775:0xf09b7b,Display,36);
                    if(i!=0)
                        Tube(V(disc-s*.123f,2.014f,-.298f),V(disc-s*.123f,2.014f,-.302f),
                            .346f,.346f,paint,Display,36);
                    for(int k=-3;k<=3;k++)
                    {
                        float a=.297f*k;
                        float len=1.06f-.111f*Abs(k);
                        float u=cx-s*.096f,v=1.045f;
                        Vector3 Tip(float da,float r)=>V(u+Sin(a+da)*r,v+Cos(a+da)*r,-.31f);
                        Quad(Tip(0,0),Tip(-.137f,len*.76f),Tip(0,len),Tip(.137f,len*.76f),
                            i==0?(k%2==0?0xdc6452:0xee926c):(k%2==0?turquoise:0x589f88),Display);
                    }
                    B(cx,1.011f,-.315f,1.08f,.059f,.008f,edge,Display);
                    B(cx,.896f,-.315f,.709f,.027f,.008f,edge,Display);
                    B(cx,2.473f,-.324f,1.699f,.064f,.229f,wood);
                    B(cx,2.435f,-.386f,1.472f,.028f,.057f,silk,Glow);
                    for(int j=-1;j<=1;j+=2)
                    {
                        B(cx+j*.973f,1.609f,-.24f,.033f,1.702f,.027f,gild,Metal);
                        Oval(V(cx+j*.973f,1.609f,-.255f),V(.075f,.13f,.049f),edge,Metal,12);
                    }
                }
            }

            // La ligne centrale de la marquise accueille le lettrage posé par la ville.
            const float nose=-1.847f;
            B(0,2.742f,-.969f,8.17f,.181f,1.731f,wood);
            B(0,3.024f,-1.788f,8.22f,.664f,.118f,dark);
            B(0,3.024f,-1.852f,7.864f,.511f,.016f,garnet);
            foreach(float y in new[]{2.714f,3.338f})
            {
                B(0,y,nose,8.27f,.052f,.084f,gild,Metal);
                for(int j=-15;j<=15;j++)
                    Oval(V(.262f*j,y,nose-.05f),Vector3.one*.046f,silk,Glow,10);
            }
            for(int s=-1;s<=1;s+=2)
            {
                B(s*4.053f,3.023f,-.965f,.099f,.631f,1.629f,wine);
                Tube(V(s*2.329f,3.545f,-.195f),V(s*2.329f,3.308f,-1.743f),.025f,.025f,gild,Metal,10);
                B(s*2.36f,2.644f,-.989f,2.926f,.021f,.049f,silk,Glow);
                for(int i=0;i<5;i++)
                {
                    float h=.09f+.129f*Sin(i*.7854f);
                    B(s*(2.64f+.218f*i),3.023f,nose-.031f,.087f,h,.034f,edge,Metal);
                }
            }
            owner.Lights.Lantern(group.TransformPoint(V(0,2.486f,-1.236f)));

            // Moquette du foyer et liserés incrustés sur le damier de pierre.
            for(int i=-12;i<12;i++)
            for(int j=0;j<14;j++)
            {
                float x=.619f*i,z=.638f*j;
                Quad(V(x,.043f,z),V(x,.043f,z+.634f),V(x+.615f,.043f,z+.634f),V(x+.615f,.043f,z),
                    (i+j)%2==0?0x745e53:0xbba48b);
            }
            B(0,.045f,4.64f,4.272f,.012f,8.465f,wine);
            B(0,.053f,4.64f,3.955f,.009f,8.465f,Tone(garnet,.85f));
            for(int s=-1;s<=1;s+=2)
            {
                foreach(float dx in new[]{1.914f,2.048f})B(s*dx,.06f,4.64f,.029f,.005f,8.465f,gild);
                for(int j=0;j<10;j++)
                {
                    float x=s*1.756f,z=.789f+.836f*j;
                    Quad(V(x-.062f,.063f,z),V(x,.063f,z+.108f),V(x+.062f,.063f,z),V(x,.063f,z-.108f),gild);
                }
            }

            // Banquettes en velours sous les miroirs fumés et les bras de lumière.
            for(int s=-1;s<=1;s+=2)
            {
                Solid(s*7.925f,1.61f,4.51f,1.15f,3.22f,8.58f);
                B(s*7.834f,.217f,4.51f,.907f,.363f,8.58f,wood);
                B(s*7.823f,.162f,4.51f,.921f,.049f,8.58f,gild,Metal);
                B(s*8.172f,.895f,4.51f,.221f,1.043f,8.58f,dark);
                B(s*8.162f,1.428f,4.51f,.285f,.059f,8.58f,gild,Metal);
                for(int j=0;j<12;j++)
                {
                    float z=.585f+.713f*j;
                    B(s*7.835f,.449f,z,.837f,.146f,.703f,garnet);
                    Tube(V(s*7.436f,.451f,z-.35f),V(s*7.436f,.451f,z+.35f),.075f,.075f,garnet,Clay,14);
                    B(s*8.032f,.892f,z,.152f,.797f,.699f,wine);
                    for(int k=-1;k<=1;k++)
                        Shaft(s*7.975f,.52f,z+k*.231f,.748f,.128f,.102f,drape,Clay,14);
                }
                for(int j=0;j<3;j++)
                {
                    float z=1.65f+2.857f*j;
                    B(s*8.239f,2.244f,z,.146f,1.327f,2.174f,gild,Metal);
                    B(s*8.169f,2.244f,z,.084f,1.254f,2.108f,0x445458,Metal);
                    B(s*8.114f,2.17f,z,.043f,.453f,.154f,wood);
                    Tube(V(s*8.108f,2.03f,z),V(s*7.834f,2.153f,z),.037f,.037f,gild,Metal);
                    Shaft(s*7.834f,2.137f,z,.071f,.04f,.121f,gild,Metal);
                    Oval(V(s*7.834f,2.351f,z),V(.13f,.194f,.13f),silk,Glow,14);
                    owner.Lights.Lantern(group.TransformPoint(V(s*7.56f,2.29f,z)));
                }
                B(s*8.161f,3.193f,4.512f,.226f,.316f,8.581f,wood);
                B(s*8.136f,3.101f,4.512f,.292f,.052f,8.581f,edge,Metal);
                B(s*4.925f,.56f,.26f,7.043f,1.037f,.108f,wood);
                B(s*4.925f,1.084f,.294f,7.043f,.065f,.103f,gild,Metal);
            }

            // Le comptoir rejoint l'entrée condamnée de la salle. Les deux baies
            // ont une profondeur réelle, avec le personnel côté cour.
            Solid(0,1.68f,back+.18f,w,3.36f,.36f);
            B(0,1.678f,10.876f,w,3.356f,.215f,bottle);
            B(0,1.463f,9.187f,5.918f,2.926f,.371f,dark);
            B(0,3.009f,9.802f,w,.696f,1.98f,wood);
            B(0,2.728f,8.812f,w,.084f,.08f,edge,Metal);
            B(0,3.237f,8.851f,w,.064f,.088f,gild,Metal);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*4.66f;
                B(x,.513f,9.108f,3.518f,.954f,.578f,oak);
                B(x,1.01f,9.094f,3.546f,.093f,.62f,graphite);
                B(x,.936f,8.806f,3.51f,.046f,.031f,edge,Metal);
                B(x,.172f,8.814f,3.52f,.164f,.042f,wood);
                B(s*7.433f,1.346f,9.883f,2.108f,2.692f,2.124f,wine);
                B(s*7.433f,1.49f,8.816f,1.704f,1.96f,.047f,garnet);
                for(int j=-2;j<=2;j++)
                {
                    B(x+.599f*j,.571f,8.81f,.523f,.561f,.049f,wood);
                    B(x+.599f*j,.571f,8.792f,.469f,.503f,.041f,wine);
                }
                foreach(float u in new[]{s*2.998f,s*6.325f})
                {
                    B(u,1.864f,9.825f,.164f,1.674f,1.967f,wood);
                    Shaft(u,1.055f,8.874f,1.622f,.095f,.091f,gild,Metal,18);
                }
                B(x,2.65f,9.195f,2.934f,.032f,.105f,silk,Glow);
                owner.Lights.Showcase(group.TransformPoint(V(x,2.552f,9.147f)),group.forward*.78f,false);

                // Les deux vantaux, les barres de poussée et les plis du rideau.
                float u0=s*.683f;
                B(u0,1.32f,9.006f,1.351f,2.57f,.113f,oak);
                B(u0,1.73f,8.938f,1.084f,1.261f,.042f,gild,Metal);
                B(u0,1.73f,8.913f,1.025f,1.207f,.032f,bottle);
                B(u0,.568f,8.935f,1.118f,.624f,.049f,wood);
                B(u0,.123f,8.932f,1.32f,.156f,.054f,gild,Metal);
                foreach(float v in new[]{.198f,1.166f})B(s*v,1.011f,8.89f,.052f,.119f,.145f,gild,Metal);
                Tube(V(s*.153f,1.011f,8.82f),V(s*1.205f,1.011f,8.82f),.036f,.036f,edge,Metal,14);
                B(s*1.445f,1.338f,8.941f,.134f,2.623f,.131f,gild,Metal);
                for(int k=0;k<9;k++)
                {
                    float u=s*(1.505f+.153f*k);
                    float v=s*(1.88f+.088f*k);
                    int paint=k%2==0?garnet:wine;
                    Tube(V(u,.062f,8.91f),V(v,1.231f,8.91f),.108f,.066f,paint,Clay,14);
                    Tube(V(v,1.231f,8.91f),V(u-s*.25f,2.741f,8.91f),.066f,.151f,paint,Clay,14);
                }
                B(s*2.229f,1.231f,8.844f,.889f,.077f,.103f,edge,Metal);
            }
            // Éventail du fronton. Les pales viennent mourir sur la frise.
            for(int j=-5;j<=5;j++)
            {
                float a=j*.244f;
                float span=.429f+.041f*Abs(j);
                Vector3 Blade(float k)=>V(Sin(k)*span*2.72f,2.767f+Cos(k)*span,8.779f);
                Tri(V(0,2.767f,8.779f),Blade(a-.104f),Blade(a+.104f),j%2==0?edge:gild,Metal);
            }
            // Timbres, billets et cloche en laiton au guichet.
            B(-5.528f,1.173f,9.188f,.464f,.237f,.279f,graphite);
            B(-5.528f,1.296f,9.153f,.441f,.018f,.19f,wood);
            B(-4.221f,1.092f,9.086f,.242f,.062f,.175f,chalk);
            Shaft(-3.816f,1.059f,9.039f,.042f,.109f,.099f,wood);
            Oval(V(-3.816f,1.101f,9.039f),V(.088f,.084f,.088f),gild,Metal,16);
            Shaft(-3.816f,1.181f,9.039f,.028f,.012f,.023f,edge,Metal);

            // Portants et cintres en bois côté vestiaire.
            Tube(V(3.091f,2.219f,9.696f),V(6.268f,2.219f,9.696f),.036f,.036f,gild,Metal);
            for(int j=0;j<9;j++)
            {
                float u=3.415f+.288f*j+(j>4?.217f:0);
                Shaft(u,2.088f,9.696f,.154f,.008f,.008f,edge,Metal,8);
                for(int s=-1;s<=1;s+=2)
                    Tube(V(u,2.107f,9.696f),V(u+.134f*s,1.985f,9.696f-.187f*s),.021f,.016f,oak);
                if(j%3!=0)
                {
                    int coat=j<3?graphite:j<6?0x315b5b:0x896343;
                    Tube(V(u,1.071f,9.696f),V(u,1.967f,9.696f),.151f,.121f,coat,Clay,14);
                    Oval(V(u,1.96f,9.696f),V(.143f,.108f,.201f),coat,Clay,14);
                }
            }

            // Lustres étagés, suffisamment hauts pour la circulation.
            foreach(float z in new[]{2.289f,6.625f})
            {
                Shaft(0,3.223f,z,.14f,.596f,.744f,wood,Metal,36);
                Shaft(0,3.167f,z,.064f,.561f,.603f,gild,Metal,36);
                Shaft(0,2.957f,z,.219f,.511f,.558f,silk,Glow,36);
                Shaft(0,2.901f,z,.064f,.515f,.523f,gild,Metal,36);
                Shaft(0,2.754f,z,.154f,.288f,.329f,silk,Glow,32);
                Shaft(0,2.715f,z,.048f,.264f,.302f,gild,Metal,32);
                owner.Lights.Lantern(group.TransformPoint(V(0,2.565f,z)));
            }
        }
    }
}
