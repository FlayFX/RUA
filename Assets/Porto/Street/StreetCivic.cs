using UnityEngine;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Postes de veille et accueil du commissariat.
        void PoliceWindow(float x,float w)
        {
            const int navy=0x20334d,blue=0x3f6d92,paper=0xe4ddc6,steel=0x75858a;
            float span=w-.66f;
            if(x<0)Reception();
            else Watch();

            void Counter(float y,float z,float width)
            {
                B(x,.153f,z,width-.146f,.106f,.661f,Ink);
                B(x,(.206f+y-.064f)/2,z,width,y-.27f,.772f,navy,Display);
                B(x,y-.032f,z,width+.074f,.064f,.867f,steel,Metal);
                B(x,y-.127f,z-.39f,width,.054f,.023f,blue,Display);
                B(x,.286f,z-.387f,width,.115f,.029f,Iron,Metal);
            }

            void Radio(float u,float baseY,float z)
            {
                B(u,baseY+.029f,z,.209f,.058f,.161f,Iron,Metal);
                B(u,baseY+.151f,z,.126f,.237f,.077f,0x141d23);
                Shaft(u-.04f,baseY+.264f,z,.187f,.012f,.008f,Ink);
                Shaft(u+.032f,baseY+.264f,z,.032f,.018f,.018f,steel,Metal);
                B(u,baseY+.202f,z-.044f,.081f,.04f,.012f,0x80dac9,Display);
                for(int j=0;j<3;j++)B(u,baseY+.089f+j*.023f,z-.043f,.092f,.009f,.011f,Iron);
            }

            void Reception()
            {
                Counter(1.176f,1.53f,span-.45f);
                // Insigne en relief et liseré clair sur le comptoir d’accueil.
                B(x,.678f,1.134f,span-.47f,.063f,.022f,steel,Metal);
                B(x,.729f,1.10f,.556f,.413f,.082f,blue,Display);
                Tri(V(x-.278f,.524f,1.059f),V(x+.278f,.524f,1.059f),V(x,.355f,1.059f),blue,Display);
                for(int s=-1;s<=1;s+=2)
                {
                    Tube(V(x,.871f,1.047f),V(x+s*.204f,.753f,1.047f),.027f,.027f,paper,Display);
                    Tube(V(x,.719f,1.047f),V(x+s*.204f,.601f,1.047f),.027f,.027f,paper,Display);
                }
                // Dos de l'écran du préposé, registre et stations de charge.
                float u=x-.968f;
                B(u,1.199f,1.527f,.387f,.046f,.209f,Iron,Metal);
                Shaft(u,1.222f,1.527f,.229f,.043f,.036f,Ink,Metal);
                B(u,1.537f,1.527f,.776f,.433f,.066f,Ink);
                B(u,1.511f,1.489f,.408f,.177f,.036f,Iron);
                B(x,1.197f,1.39f,.42f,.042f,.296f,paper,Display);
                B(x,1.225f,1.39f,.431f,.016f,.302f,0x754730);
                Tube(V(x-.138f,1.241f,1.357f),V(x+.029f,1.241f,1.436f),.009f,.009f,Ink);
                Radio(x+.88f,1.176f,1.47f);
                Radio(x+1.138f,1.176f,1.47f);

                // Panneau d'information et silhouettes imprimées.
                B(x+.271f,1.778f,3.528f,3.148f,1.176f,.114f,navy);
                for(int i=-1;i<=1;i++)
                {
                    float p=x+.271f+i*.938f;
                    B(p,1.78f,3.449f,.747f,.941f,.05f,paper,Display);
                    B(p,2.151f,3.414f,.684f,.123f,.027f,i==1?0x9a4634:blue,Display);
                    Oval(V(p,1.904f,3.41f),V(.118f,.144f,.018f),Iron,Display,16);
                    Oval(V(p,1.703f,3.41f),V(.205f,.082f,.018f),Iron,Display,16);
                    B(p,1.521f,3.416f,.532f,.037f,.025f,navy);
                    B(p-.073f,1.451f,3.416f,.386f,.026f,.025f,steel);
                }
            }

            void Watch()
            {
                // Mur de veille. Les quatre vues miniatures sont des dessins fixes.
                B(x,1.727f,3.469f,3.417f,1.418f,.181f,Ink);
                for(int col=-1;col<=1;col+=2)
                for(int row=0;row<2;row++)
                {
                    float u=x+.829f*col, y=1.398f+row*.667f;
                    B(u,y,3.337f,1.622f,.652f,.12f,0x12171c,Metal);
                    Vector3 P(float a,float b)=>V(u+a,y+b,3.274f);
                    Quad(P(-.756f,-.271f),P(-.756f,.271f),P(.756f,.271f),P(.756f,-.271f),
                         row==0?0x273c4b:0x24434c,Display,row==0?0x779aa4:0x94a9a7);
                    // Des voies en perspective, un alignement de toits et un témoin de veille.
                    for(int j=0;j<7;j++)
                    {
                        float left=u-.699f+j*.213f;
                        float h=.08f+.038f*((j+row+col+2)%4);
                        B(left,y+.016f+h*.5f,3.271f,.183f,h,.009f,navy,Display);
                    }
                    float horizon=col*(row==0?.181f:-.078f);
                    Quad(V(u-.413f,y-.27f,3.26f),V(u+horizon-.041f,y+.016f,3.26f),
                         V(u+horizon+.041f,y+.016f,3.26f),V(u+.413f,y-.27f,3.26f),steel,Display);
                    Oval(V(u-.687f,y+.212f,3.252f),V(.025f,.025f,.014f),0xe86754,Glow);
                }
                Counter(.976f,1.887f,span-.939f);
                for(int s=-1;s<=1;s+=2)
                {
                    float u=x+s*1.055f;
                    B(u,1.108f,1.957f,.722f,.264f,.382f,Ink,Metal);
                    B(u,1.148f,1.758f,.551f,.113f,.021f,0x568384,Display);
                    for(int j=-1;j<=1;j++)
                        Tube(V(u+j*.174f,1.043f,1.761f),V(u+j*.174f,1.043f,1.712f),
                             .034f,.034f,steel,Metal,12);
                }
                Radio(x+.447f,.976f,1.841f);
                B(x,.999f,1.751f,.584f,.046f,.205f,Ink);
                // Un siège placé face aux écrans, dos à la rue.
                Shaft(x,.1f,1.055f,.064f,.319f,.288f,Iron,Metal,24);
                Shaft(x,.164f,1.055f,.397f,.071f,.048f,steel,Metal,16);
                Oval(V(x,.586f,1.055f),V(.334f,.078f,.302f),navy,Clay,20);
                for(int s=-1;s<=1;s+=2)
                    Tube(V(x+s*.179f,.559f,1.071f),V(x+s*.189f,1.043f,.748f),.024f,.021f,Iron,Metal);
                Oval(V(x,1.021f,.793f),V(.311f,.363f,.087f),navy,Clay,24);
                Oval(V(x,1.056f,.727f),V(.228f,.247f,.053f),blue,Clay,16);
            }
        }
    }
}
