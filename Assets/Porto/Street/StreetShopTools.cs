using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Les trois vitrines restent dans le maillage de leur magasin.
        // Repère de la baie : seuil en -Z et sol fini à 10 cm.
        void ShopTools(float x,float w,bool garage)
        {
            const int enamel=0x276361, wood=0xb5895c, steel=0xc4c7bf, red=0xb14432;
            const int rail=0x343e40, cream=0xeadcb8, brass=0xc89139;
            int accent=garage?red:enamel;
            bool paint=!garage && x>0;
            float edge=w*.5f-.28f;

            void Bar(float x1,float y1,float x2,float y2,float z,float r,int c,FinishType mat=Metal)
                => Tube(V(x1,y1,z),V(x2,y2,z),r,r,c,mat,14);

            // Un socle et un fond clair donnent du contraste aux silhouettes en contre-jour.
            B(x,.18f,1.23f,edge*2,.16f,2.07f,rail);
            B(x,.26f,1.23f,edge*2+.045f,.046f,2.107f,garage?0x8e8980:wood);
            B(x,1.35f,2.15f,edge*2,2.134f,.098f,accent,Display);
            B(x,1.322f,2.08f,edge*2-.106f,1.873f,.05f,garage?0x9a9b9a:0xb3b4b3,Display);
            B(x,2.368f,1.926f,edge*2,.077f,.552f,rail,Metal);
            B(x,2.32f,1.76f,edge*2-.35f,.033f,.106f,0xffe1af,Glow);

            // Les montants servent aussi de supports à la barre d'outils.
            void Board(float c,float width)
            {
                B(c,1.62f,1.45f,width,1.233f,.087f,rail);
                B(c,1.61f,1.396f,width-.092f,1.119f,.034f,garage?0x4a4b4c:0x393a3b,Display);
                for(int side=-1;side<=1;side+=2)
                    B(c+side*(width*.5f-.046f),1.242f,1.438f,.088f,1.918f,.109f,rail,Metal);
                Bar(c-width*.45f,1.96f,c+width*.45f,1.96f,1.34f,.026f,steel);
                // Clés mixtes suspendues, de taille décroissante.
                for(int i=0;i<4;i++)
                {
                    float u=c-width*.38f+i*.232f,h=1.42f+i*.076f;
                    Tube(V(u,1.96f,1.36f),V(u,1.96f,1.247f),.021f,.021f,brass);
                    Bar(u,1.94f,u,h,1.304f,.03f,steel);
                    Tube(V(u,1.96f,1.332f),V(u,1.96f,1.278f),.069f,.069f,steel,Metal,18);
                    Tube(V(u,1.96f,1.277f),V(u,1.96f,1.273f),.037f,.037f,rail,Metal,8);
                    Bar(u-.062f,h,u+.062f,h,1.304f,.028f,steel);
                    for(int s=-1;s<=1;s+=2)
                        Bar(u+s*.058f,h,u+s*.066f,h-.086f,1.304f,.021f,steel);
                }
            }

            if(garage)
            {
                // Deux roues d'exposition sur une échelle de stockage en acier.
                float rack=x-edge+1.003f;
                for(int side=-1;side<=1;side+=2)
                {
                    float u=rack+side*.716f;
                    B(u,.329f,1.202f,.13f,.092f,1.31f,rail,Metal);
                    B(u,1.276f,1.304f,.072f,1.984f,.088f,rail,Metal);
                }
                for(int j=0;j<2;j++)
                {
                    float h=.387f+.937f*j;
                    B(rack,h,1.224f,1.54f,.081f,.704f,rail,Metal);
                    B(rack,h,.867f,1.54f,.058f,.022f,red,Display);
                    var p=V(rack,h+.46f,1.299f);
                    void Disc(float back,float front,float a,float b,int color,FinishType finish)
                        => Tube(p+V(0,0,back),p+V(0,0,front),a,b,color,finish,36);
                    Disc(.028f,-.225f,.419f,.419f,Tyre,Clay);
                    Disc(-.225f,-.263f,.419f,.377f,0x302f30,Clay);
                    Disc(-.263f,-.271f,.377f,.294f,Tyre,Clay);
                    Disc(-.271f,-.279f,.295f,.286f,steel,Metal);
                    Disc(-.279f,-.285f,.254f,.254f,rail,Clay);
                    int n=j==0?5:8;
                    for(int k=0;k<n;k++)
                    {
                        float a=2*PI*k/n;
                        Tube(p+V(0,0,-.307f),p+V(.275f*Cos(a),.275f*Sin(a),-.282f),
                            .043f,.022f,j==0?steel:0xbd9861,Metal,10);
                    }
                    Disc(-.29f,-.339f,.089f,.082f,steel,Metal);
                    Disc(-.339f,-.348f,.052f,.052f,rail,Metal);
                }
                // Servante à tiroirs, tapis de caoutchouc et poignée latérale.
                float t=x-.26f;
                Board(t,2.52f);
                for(int s=-1;s<=1;s+=2)
                {
                    float u=t+s*.741f;
                    Tube(V(u,.36f,1.3f),V(u,.36f,.578f),.077f,.077f,Tyre,Clay,16);
                    Tube(V(u,.36f,.578f),V(u,.36f,.552f),.04f,.04f,steel,Metal);
                }
                B(t,.785f,.973f,1.838f,.737f,.852f,red,Gloss);
                B(t,1.169f,.973f,1.904f,.076f,.894f,rail);
                B(t,.78f,.543f,1.682f,.641f,.038f,Tyre);
                for(int j=0;j<4;j++)
                {
                    float y=.553f+j*.155f;
                    B(t,y,.522f,1.632f,.136f,.043f,red,Gloss);
                    B(t,y+.045f,.48f,1.54f,.025f,.072f,steel,Metal);
                }
                B(t+.53f,1.63f,1.306f,.794f,.114f,.158f,red,Gloss);
                for(int j=0;j<4;j++)
                {
                    float u=t+.252f+.18f*j;
                    Shaft(u,1.305f,1.247f,.58f,.012f,.012f,steel,Metal);
                    Shaft(u,1.665f,1.247f,.22f,.045f,.044f,brass);
                    Shaft(u,1.853f,1.247f,.045f,.049f,.042f,rail);
                }
                // Réservoir sur roues, compresseur bicylindre et manomètre.
                float tank=x+edge-1.244f;
                for(int s=-1;s<=1;s+=2)
                {
                    float u=tank+s*.586f;
                    Tube(V(u,.445f,.832f),V(u,.445f,1.197f),.162f,.162f,Tyre,Clay,24);
                    Tube(V(u,.445f,.834f),V(u,.445f,.809f),.08f,.08f,steel,Metal,16);
                    Oval(V(tank+s*.653f,.833f,1),V(.305f,.354f,.354f),0x252627,Gloss,22);
                }
                Tube(V(tank-.653f,.833f,1),V(tank+.653f,.833f,1),.354f,.354f,0x252627,Gloss,30);
                B(tank,1.199f,1,.97f,.079f,.547f,rail,Metal);
                for(int i=-1;i<=1;i+=2)
                {
                    var start=V(tank-.19f,1.231f,1);
                    Tube(start,start+V(i*.171f,.35f,0),.103f,.115f,rail,Metal,16);
                    Tube(start+V(i*.131f,.279f,0),start+V(i*.172f,.351f,0),.132f,.132f,steel,Metal,16);
                }
                Shaft(tank+.359f,1.236f,1,.456f,.028f,.028f,brass,Metal);
                Tube(V(tank+.359f,1.664f,1.101f),V(tank+.359f,1.664f,.884f),.144f,.144f,rail,Metal,24);
                Tube(V(tank+.359f,1.664f,.884f),V(tank+.359f,1.664f,.87f),.121f,.121f,cream,Display,24);
                Bar(tank+.359f,1.664f,tank+.301f,1.739f,.865f,.009f,Ink);
                return;
            }

            if(!paint)
            {
                // Établi, étau d'angle et perceuse à colonne à volant.
                float t=x+.633f;
                Board(t,3.79f);
                for(int s=-1;s<=1;s+=2)
                {
                    B(t+1.689f*s,.657f,.931f,.145f,.746f,.812f,enamel,Metal);
                    B(t+1.689f*s,.335f,.931f,.237f,.104f,.917f,rail);
                }
                B(t,.474f,.931f,3.477f,.074f,.722f,enamel);
                B(t,.967f,.931f,3.699f,.12f,.732f,rail,Metal);
                B(t,1.065f,.884f,3.919f,.125f,1.018f,wood);
                B(t,1.108f,.368f,3.891f,.018f,.02f,cream);
                float vice=t-1.267f;
                Shaft(vice,1.127f,.764f,.101f,.23f,.185f,0x4f5052,Gloss,24);
                B(vice,1.262f,.766f,.698f,.114f,.204f,0x4f5052,Metal);
                for(int s=-1;s<=1;s+=2)
                {
                    B(vice+.184f*s,1.36f,.766f,.134f,.151f,.242f,0x4f5052,Gloss);
                    B(vice+.175f*s,1.45f,.766f,.144f,.057f,.281f,steel,Metal);
                }
                Bar(vice-.456f,1.271f,vice-.26f,1.271f,.766f,.06f,rail);
                Bar(vice-.418f,1.078f,vice-.418f,1.462f,.766f,.019f,steel);
                float drill=t+.723f;
                B(drill,1.18f,.826f,.724f,.106f,.579f,0x4f5052,Metal);
                Shaft(drill-.237f,1.22f,1.014f,.841f,.059f,.059f,steel,Metal,20);
                B(drill,1.47f,.841f,.597f,.056f,.512f,rail,Metal);
                Shaft(drill+.138f,1.793f,.76f,.26f,.111f,.142f,0x4f5052,Metal,22);
                Shaft(drill+.138f,1.708f,.76f,.116f,.043f,.077f,steel,Metal,18);
                Shaft(drill+.138f,1.54f,.76f,.17f,.012f,.015f,rail);
                B(drill-.096f,2.036f,.846f,.787f,.192f,.423f,0x4f5052,Gloss);
                for(int s=-1;s<=1;s+=2)
                    Shaft(drill-.096f+s*.39f,1.94f,.846f,.192f,.2115f,.2115f,0x4f5052,Gloss,22);
                B(drill-.218f,2.025f,.626f,.134f,.122f,.039f,rail,Metal);
                B(drill-.218f,2.031f,.598f,.082f,.071f,.025f,0x742c29,Gloss);
                for(int k=0;k<3;k++)
                {
                    float a=2*PI*k/3-.26f;
                    float u=drill+.19f+.308f*Cos(a),v=1.937f+.308f*Sin(a);
                    Bar(drill+.19f,1.937f,u,v,.566f,.017f,steel);
                    Oval(V(u,v,.566f),V(.045f,.045f,.045f),brass,Gloss);
                }
                Tube(V(drill+.19f,1.937f,.779f),V(drill+.19f,1.937f,.527f),.056f,.056f,rail,Metal,16);

                // Escabeau ouvert dont les pieds restent sur le socle.
                float leg=x-edge+.764f;
                for(int s=-1;s<=1;s+=2)
                {
                    var hinge=V(leg+s*.298f,2.058f,1.147f);
                    for(int k=-1;k<=1;k+=2)
                    {
                        var foot=V(leg+s*.424f,.33f,1.147f+k*.581f);
                        B(foot.x,.345f,foot.z,.135f,.123f,.156f,rail);
                        Tube(foot,hinge,.049f,.048f,steel,Metal,12);
                    }
                    Tube(V(leg+s*.304f,2.058f,1.029f),V(leg+s*.304f,2.058f,1.261f),
                        .089f,.089f,brass,Gloss,16);
                }
                for(int k=1;k<6;k++)
                {
                    float f=k/6f;
                    B(leg,Lerp(.33f,2.058f,f),Lerp(.566f,1.147f,f),.891f-.252f*f,.061f,.178f,steel,Metal);
                }
                B(leg,2.126f,1.147f,.793f,.085f,.35f,brass);
                return;
            }

            // Nuancier de peinture. Les fonds et couvercles roulés accrochent la lumière.
            float rackX=x-.946f;
            for(int s=-1;s<=1;s+=2)
            {
                B(rackX+s*1.69f,1.25f,1.035f,.075f,1.934f,.866f,rail,Metal);
                B(rackX+s*1.69f,1.25f,.589f,.075f,1.934f,.064f,enamel);
            }
            for(int k=0;k<3;k++)
            {
                float baseY=.461f+k*.597f;
                B(rackX,baseY-.036f,1.033f,3.461f,.072f,.963f,wood);
                B(rackX,baseY-.041f,.543f,3.49f,.085f,.045f,enamel,Metal);
                int color=k==0?0x456775:k==1?0xb66641:0xc7964e;
                for(int j=-2;j<=2;j++)
                {
                    float u=rackX+j*.631f,r=.237f-.018f*k,h=.449f-.041f*k;
                    int ink=Tone(color,1+j*.105f);
                    Shaft(u,baseY,.941f,h,r-.014f,r,cream,Clay,22);
                    Shaft(u,baseY+.067f,.941f,h*.613f,r+.001f,r+.005f,ink,Display,22);
                    Shaft(u,baseY,.941f,.025f,r,r,steel,Metal,22);
                    Shaft(u,baseY+h-.018f,.941f,.031f,r+.011f,r+.011f,steel,Metal,22);
                    Shaft(u,baseY+h+.013f,.941f,.004f,r-.013f,r-.013f,ink,Clay,22);
                    Oval(V(u,baseY+.067f+h*.305f,.941f-r),V(.068f,.074f,.009f),cream,Clay,14);
                }
            }
            // Rouleaux par paire, sur un rail de démonstration.
            float rollers=x+1.8f;
            foreach(int k in new[]{-1,1})B(rollers+k*.698f,.532f,1.396f,.085f,.505f,.08f,rail,Metal);
            B(rollers,1.48f,1.397f,1.728f,1.568f,.096f,enamel,Display);
            B(rollers,1.943f,1.312f,1.603f,.065f,.132f,rail,Metal);
            for(int s=-1;s<=1;s+=2)
            {
                float u=rollers+s*.414f;
                Bar(u,1.35f,u+.316f,1.557f,1.156f,.021f,steel);
                Bar(u+.316f,1.557f,u+.316f,1.95f,1.156f,.021f,steel);
                Bar(u-.268f,1.95f,u+.316f,1.95f,1.156f,.021f,steel);
                Bar(u-.263f,1.95f,u+.236f,1.95f,1.156f,.115f,cream,Clay);
                Shaft(u,.926f,1.156f,.44f,.054f,.069f,brass,Gloss);
                Shaft(u,1.304f,1.156f,.066f,.081f,.081f,rail,Metal);
                float p=u-.014f;
                Shaft(p,.283f,.894f,.452f,.258f,.31f,rail,Metal,24);
                Shaft(p,.624f,.894f,.132f,.315f,.321f,s<0?brass:enamel,Gloss,24);
                Shaft(p,.755f,.894f,.032f,.332f,.332f,steel,Metal,24);
            }
        }
    }
}
