using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Intérieur des véhicules d'exposition, axe de marche +X. Les deux
        // passages de roues arrière restent à l'extérieur de la banquette.
        void ShowCarInterior(bool estate,float height,float roof,float tail,int paint)
        {
            const int matte=0x222327, carpet=0x2a292a, cushion=0x323237, trim=0x888d90;
            int leather=estate?0xa67452:0x3d4249;
            int insert=estate?0x896047:0x282e34;
            int welt=estate?0xc8a07a:Tone(paint,1.24f);
            float lift=estate?.064f:0;
            // Le tablier, les deux contre-portes et la tablette ferment le
            // volume évidé. Le tunnel court du plancher au levier.
            B(-.213f,.332f,0,2.312f,.038f,1.449f,carpet);
            B(.838f,.552f,0,.143f,.472f,1.452f,matte);
            B(-1.30f,.62f,0,.124f,.573f,1.531f,matte);
            B(-1.343f,.896f,0,.205f,.054f,1.545f,carpet);
            if(!estate)
            {
                B(-1.057f,.638f,0,.462f,.56f,1.41f,carpet);
                B(-1.066f,.91f,0,.476f,.036f,1.542f,cushion);
                B(-.785f,.496f,0,.094f,.305f,1.26f,carpet);
            }
            B(.074f,.472f,0,1.17f,.279f,.209f,cushion);
            Oval(V(-.199f,.616f,0),V(.203f,.066f,.103f),leather,Clay,16);
            Oval(V(.182f,.604f,0),V(.121f,.023f,.094f),trim,Metal,14);
            Tube(V(.182f,.609f,0),V(.152f,.737f,0),.068f,.021f,matte,Clay,12);
            Oval(V(.152f,.744f,0),V(.042f,.045f,.039f),estate?leather:trim,Metal,14);

            // Console, aérateurs et casquette de l'instrumentation.
            Oval(V(.696f,.815f,0),V(.27f,.092f,.778f),matte,Clay,20);
            B(.564f,.788f,0,.139f,.176f,1.417f,matte);
            B(.488f,.806f,0,.018f,.018f,1.406f,estate?leather:trim,Metal);
            B(.484f,.76f,0,.103f,.309f,.302f,matte);
            B(.498f,.887f,0,.066f,.154f,.285f,matte);
            B(.462f,.889f,0,.008f,.133f,.253f,0x14202a,Gloss);
            Oval(V(.554f,.906f,.393f),V(.139f,.081f,.214f),cushion,Clay,16);
            for(int s=-1;s<=1;s+=2)
            {
                float z=.722f*s;
                B(-.224f,.574f,z,2.253f,.501f,.128f,carpet);
                Tube(V(-1.385f,.878f,.764f*s),V(.952f,.842f,.766f*s),.071f,.062f,matte,Clay,14);
                B(-.223f,.778f,z,2.208f,.023f,.148f,estate?leather:trim,Metal);
                Oval(V(.024f,.678f,.661f*s),V(.299f,.039f,.069f),leather,Clay,12);
                B(.262f,.754f,.649f*s,.164f,.029f,.024f,Chrome,Metal);
                for(int k=0;k<3;k++)
                    B(.486f,.822f+.018f*k,.607f*s,.03f,.01f,.127f,0x141516);
                Tube(V(.426f,.747f,s*.091f),V(.414f,.747f,s*.091f),.023f,.023f,trim,Metal,12);

                // Les barres longitudinales reposent sur les deux extrémités
                // du pavillon du break. Le coupé reste bas et lisse.
                if(estate)
                {
                    float rail=.523f*s;
                    Tube(V(tail+.153f,height+.093f,rail),V(roof-.204f,height+.093f,rail),.021f,.021f,trim,Metal,12);
                    Tube(V(tail+.153f,height+.093f,rail),V(tail+.033f,height-.008f,rail),.026f,.044f,matte,Clay,10);
                    Tube(V(roof-.204f,height+.093f,rail),V(roof-.062f,height-.008f,rail),.026f,.044f,matte,Clay,10);
                }
            }

            // Sièges baquets du coupé, sièges à appuie-tête réglable du break.
            void FrontSeat(float z)
            {
                B(-.034f,.412f+lift*.5f,z,.42f,.143f+lift,.365f,matte);
                Oval(V(-.006f,.493f+lift,z),V(.304f,.082f,.244f),leather,Clay,16);
                Oval(V(.009f,.52f+lift,z),V(.272f,.064f,.176f),insert,Clay,14);
                // Les anneaux suivent l'inclinaison du dossier. Le bombé
                // latéral se resserre à hauteur des épaules.
                const int steps=20;
                Vector3 Section(int band,int j,out Vector3 normal)
                {
                    float a=j*(PI*2/steps);
                    var (x,y,w,r)=band switch
                    {
                        0=>(-.191f,.47f,.2f,.061f),
                        1=>(-.209f,.532f,.234f,.087f),
                        2=>(-.218f,.643f,.251f,.097f),
                        3=>(-.254f,.889f,.243f,.078f),
                        4=>(-.275f,.96f,.228f,.069f),
                        5=>(-.282f,1.015f,.18f,.049f),
                        _=>(-.286f,1.032f,.119f,.028f)
                    };
                    float ny=band==0?-1:band==6?1:band==5?.78f:band==4?.32f:0;
                    normal=V(Cos(a),ny+.15f*Cos(a),.65f*Sin(a)).normalized;
                    return V(x+r*Cos(a),y+lift,z+w*Sin(a));
                }
                for(int j=0;j<steps;j++)
                {
                    var a=Section(0,j,out var na);
                    var d=Section(0,j+1,out var nd);
                    for(int k=1;k<=6;k++)
                    {
                        var b=Section(k,j,out var nb);
                        var c=Section(k,j+1,out var nc);
                        Smooth(a,b,c,d,na,nb,nc,nd,(j<3||j>=steps-3)&&k<5?insert:leather,Clay);
                        a=b;d=c;na=nb;nd=nc;
                    }
                    Tri(a,V(-.286f,1.032f+lift,z),d,leather);
                }
                for(int i=-1;i<=1;i+=2)
                {
                    var p=V(-.129f,.552f+lift,z+.194f*i);
                    var q=V(-.18f,.894f+lift,z+.186f*i);
                    Tube(p,q,.063f,.044f,leather,Clay,10);
                    Tube(p+V(.062f,0,0),q+V(.043f,0,0),.006f,.005f,welt,Clay,6);
                    if(estate) Shaft(-.286f,1.075f,z+i*.069f,.102f,.012f,.012f,Chrome,Metal,8);
                }
                float top=estate?1.231f:1.094f;
                Oval(V(-.295f,top,z),V(.081f,.119f,.143f),leather,Clay,16);
                Oval(V(-.271f,top,z),V(.067f,.107f,.126f),insert,Clay,14);
            }
            FrontSeat(.391f);
            FrontSeat(-.391f);
            if(estate)
            {
                B(-.907f,.453f,0,.541f,.231f,1.286f,cushion);
                Oval(V(-.889f,.564f,0),V(.336f,.077f,.653f),leather,Clay,20);
                B(-1.136f,.796f,0,.149f,.443f,1.244f,insert);
                for(int j=-1;j<=1;j++)
                {
                    float z=.426f*j,h=j==0?1.101f:1.163f;
                    Oval(V(-1.089f,.801f,z),V(.109f,.283f,.222f),leather,Clay,14);
                    Shaft(-1.132f,1.03f,z,h-1.03f,.016f,.016f,Chrome,Metal,8);
                    Oval(V(-1.131f,h,z),V(.084f,.098f,.132f),leather,Clay,14);
                }
            }
            // Rétroviseur, garniture intérieure et volant à gauche.
            B((tail+roof)/2,height-.069f,0,roof-tail,.015f,1.211f,carpet);
            Tube(V(roof-.051f,height-.069f,0),V(roof+.016f,height-.144f,0),.014f,.022f,matte);
            Oval(V(roof+.011f,height-.144f,0),V(.032f,.045f,.126f),matte,Clay,16);
            var hub=V(.306f,.836f+lift*.45f,.391f);
            Tube(hub,V(.558f,.751f,.391f),.043f,.052f,matte);
            Vector3 Rim(int j)
            {
                float a=j*2*PI/24;
                return hub+V(.061f*Sin(a),.151f*Sin(a),.16f*Cos(a));
            }
            for(int j=0;j<24;j++)
            {
                Tube(Rim(j),Rim(j+1),.017f,.017f,matte,Clay,8,false);
                if(j==0||j==12||j==18)Tube(hub,Rim(j),.028f,.019f,trim,Metal,8);
            }
            Oval(hub,V(.038f,.069f,.081f),cushion,Clay,14);
        }
    }
}
