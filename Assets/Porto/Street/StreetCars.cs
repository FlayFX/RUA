using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        const int Tyre=0x201f22, Chrome=0xb9c5c9, Glass=0x1c3542;

        void Coupe(float x,float z,int paint,bool tall,Carrosserie model=Carrosserie.Serie,int roofPaint=0,int plateNo=0)
        {
            string label=model==Carrosserie.Serie?(tall?"Break de ville":"Coupé du quai"):"Stationnement · "+model;
            Group(label,x,z,z>0 ? 180 : 0);
            // Les contacts physiques gardent les dimensions du plan piéton.
            Solid(0,.48f,0,4.416f,.771f,1.802f);
            Solid(-.181f,1.076f,0,2.278f,tall?.873f:.643f,1.458f);
            const float axle=1.364f;
            Contact(x,z,5.02f,2.242f);
            for(int i=-1;i<=1;i+=2)
            for(int j=-1;j<=1;j+=2)
                Contact(x+i*axle,z+j*.794f,.732f,.541f);
            Coachwork(x,paint,tall,model,roofPaint,plateNo);
        }

        // La carrosserie est commune aux voitures sur rue et aux modèles exposés.
        // En vitrine le volume de la boutique assure déjà la collision.
        void Coachwork(float x,int paint,bool tall,Carrosserie model=Carrosserie.Serie,int roofPaint=0,int plateNo=0,bool exhibit=false)
        {
            const float half=2.208f, axle=1.364f;
            if(model==Carrosserie.Serie)roofPaint=paint;
            else tall=model is Carrosserie.Familiale or Carrosserie.Voyage or Carrosserie.Service or Carrosserie.Citadine or Carrosserie.Berline;
            bool van=model==Carrosserie.Service, open=model==Carrosserie.Cabriolet;
            bool racing=model==Carrosserie.Rallye;
            var (height,rear,tail,roof)=model switch
            {
                Carrosserie.Service=>(1.717f,-2.014f,-1.934f,.538f),
                Carrosserie.Berline=>(1.421f,-1.641f,-1.01f,.299f),
                Carrosserie.Citadine=>(1.544f,-1.85f,-1.455f,.148f),
                Carrosserie.Cabriolet=>(1.336f,-1.465f,-.769f,.326f),
                Carrosserie.Rallye=>(1.347f,-1.768f,-.809f,.198f),
                Carrosserie.Familiale or Carrosserie.Voyage=>(1.543f,-1.957f,-1.744f,.393f),
                _=>(tall?1.516f:1.383f,tall?-1.72f:-1.495f,tall?-1.476f:-.762f,tall?.378f:.263f)
            };
            int dark=Tone(paint,.56f), bright=Tone(paint,1.19f);
            B(0,.231f,0,4.123f,.177f,1.452f,Tyre);
            // La découpe du pavillon reste réservée aux cinq modèles visibles
            // de près. En l’absence de matériau transparent, garder la coque fermée.
            bool cabin=exhibit && model==Carrosserie.Serie && shopGlass;
            if(cabin && tall){rear=-1.921f;tail=-1.693f;}
            if(!cabin)B(0,.674f,0,3.21f,.189f,1.376f,dark,Metal);

            // Rounded shoulder cut away by each wheel arch. Normals are shared
            // between neighbouring sections while the belt line stays sharp.
            float Width(float at) => .878f-.127f*Pow(Abs(at)/half,10)+.027f*Exp(-Pow((Abs(at)-axle)*3,2));
            float Bonnet(float at) => .914f-.176f*Pow(Abs(at)/half,5)-.066f*at/half;
            float Sill(float at)
            {
                float dx=Abs(Abs(at)-axle);
                return dx<.405f ? .344f+Sqrt(.405f*.405f-dx*dx) : .212f;
            }
            Vector3 Hull(float at,int row)
            {
                float w=Width(at), y=Bonnet(at), bottom=Sill(at);
                float line=Max(y-.115f,bottom+.016f);
                // Sculpt the two creases into the bonnet itself. Their highlights
                // stay continuous as the camera approaches along the street.
                float crease=w*(.62f-.112f*SmoothStep(0,1,(at-1f)/1.18f));
                float rise=.009f*SmoothStep(0,1,(at-.51f)/.48f);
                return row switch {
                    0=> V(at,bottom,w-.032f), 1=> V(at,Lerp(bottom,line,.284f),w),
                    2=> V(at,line,w+.003f), 3=> V(at,y-.056f,w-.018f),
                    4=> V(at,y-.016f,w-.083f), 5=> V(at,y,crease+.043f),
                    6=> V(at,y+.002f+rise,crease), 7=> V(at,y+.004f+rise,crease-.041f),
                    8=> V(at,y+.013f+rise,0), _=>Vector3.zero
                };
            }
            Vector3 Normal(float at,int row)
            {
                var tangent=Hull(at+.011f,row)-Hull(at-.011f,row);
                var cross=row==8 ? Vector3.back : Hull(at,row+1)-Hull(at,Max(row-1,0));
                return Vector3.Cross(tangent,cross).normalized;
            }

            for(int side=-1;side<=1;side+=2)
            {
                Vector3 Mirror(Vector3 p) => V(p.x,p.y,p.z*side);
                Vector3 P(float at,int row) => Mirror(Hull(at,row));
                Vector3 N(float at,int row) => Mirror(Normal(at,row));
                for(int i=0;i<100;i++)
                {
                    float a=side*half*(i*.02f-1),b=side*half*((i+1)*.02f-1);
                    // La baie va de x = –1,3248 à +0,8832. La rangée 4 de
                    // chaque épaule borde le panneau intérieur de la portière.
                    float mid=(a+b)*.5f;
                    int rows=cabin&&mid> -1.325f&&mid<.884f?4:8;
                    for(int j=0;j<rows;j++)
                        Smooth(P(a,j),P(b,j),P(b,j+1),P(a,j+1),N(a,j),N(b,j),N(b,j+1),N(a,j+1),
                               j==0?Tone(paint,.83f):paint,Gloss);
                    var ai=P(a,0); var bi=P(b,0);
                    ai.z=.673f*side;bi.z=.673f*side;
                    Quad(P(b,0),P(a,0),ai,bi,Tyre);
                }
                for(int s=-1;s<=1;s+=2)
                {
                    float at=s*half;
                    for(int i=0;i<8;i++)
                    {
                        var a=P(at,i);var b=P(at,i+1);
                        var ca=V(at,a.y,0); var cb=V(at,b.y,0);
                        if(i==7)
                        {
                            if(s!=side) Tri(a,b,ca,paint,Gloss);
                            else Tri(b,a,ca,paint,Gloss);
                        }
                        else if(s!=side) Quad(a,b,cb,ca,paint,Gloss);
                        else Quad(b,a,ca,cb,paint,Gloss);
                    }
                    Wheel(s*axle,side);
                    for(int i=0;i<22;i++)
                    {
                        // Opaque inner splash shield, recessed behind each tyre.
                        var hub=V(s*axle,.285f,.672f*side);
                        Vector3 Inner(float t) => hub+V(side*.439f*Cos(t),.487f*Sin(t),0);
                        Tri(hub,Inner(i*PI/22),Inner((i+1)*PI/22),Tyre);
                        Vector3 Rim(float t)
                        {
                            float at=s*axle+.404f*Cos(t);
                            return V(at,.342f+.404f*Sin(t),side*(Width(at)-.022f));
                        }
                        Tube(Rim(i*PI/22),Rim((i+1)*PI/22),.018f,.018f,dark,Metal,6,false);
                    }
                }
                B(0,.242f,.862f*side,1.884f,.108f,.075f,dark,Metal);
                B(0,.186f,.873f*side,1.927f,.028f,.065f,Tyre,Metal);
                B(-.034f,.651f,.897f*side,1.851f,.025f,.023f,bright,Gloss);
                float latch=cabin&&tall?-.093f:-.413f;
                Oval(V(latch,.773f,.893f*side),V(.107f,.032f,.014f),dark,Gloss,10);
                B(latch,.788f,.906f*side,.181f,.032f,.023f,Chrome,Metal);
                B(latch-.166f,.55f,.894f*side,.008f,.526f,.01f,dark);
                B(.813f,.556f,.893f*side,.008f,.541f,.01f,dark);
                if(tall&&!van)
                {
                    if(cabin)Oval(V(-.847f,.778f,.896f*side),V(.104f,.03f,.024f),dark,Gloss,10);
                    B(-.847f,.786f,.913f*side,.146f,.032f,.021f,Chrome,Metal);
                }
                if(racing)
                {
                    B(0,.391f,.884f*side,1.903f,.098f,.021f,roofPaint,Gloss);
                    B(0,.477f,.886f*side,1.905f,.021f,.022f,roofPaint,Gloss);
                }
                var a0=V(rear,.903f,.797f*side);
                var a1=V(tail,height-.036f,.62f*side);
                var a2=V(roof,height-.043f,.618f*side);
                var a3=V(1.025f,.867f,.812f*side);
                if(!open)
                {
                    var pane=cabin?FinishType.RidgeGlass:Gloss;
                    if(side<0)Quad(a0,a1,a2,a3,0x122635,pane,0x4a7181);
                    else Quad(a3,a2,a1,a0,0x122635,pane,0x4a7181);
                    Tube(a0,a1,.064f,.07f,paint,Gloss);
                    Tube(a1,a2,.063f,.063f,roofPaint,Gloss);
                    Tube(a0,a3,.036f,.035f,Chrome,Metal);
                    Tube(a0+V(.011f,.028f,0),a3+V(-.034f,.028f,0),.017f,.016f,Tyre);
                    if(cabin)
                    {
                        // Un coupé à longue porte et deux petites vitres de custode,
                        // ou un break à quatre portes et vitres de coffre.
                        float t=tall?.564f:.362f;
                        Tube(Vector3.Lerp(a0,a3,t),Vector3.Lerp(a1,a2,tall?.652f:.244f),.046f,.041f,Tyre,Metal,12);
                        if(tall)
                            Tube(Vector3.Lerp(a0,a3,.274f),Vector3.Lerp(a1,a2,.307f),.039f,.036f,paint,Gloss,12);
                        else
                            Tube(a0+V(.073f,0,0),a1+V(.053f,0,0),.056f,.043f,paint,Gloss,12);
                    }
                    else if(van)VanPanel(a0,a1,a2,a3,side,roofPaint);
                    else
                    {
                        Tube(Vector3.Lerp(a0,a3,.434f),Vector3.Lerp(a1,a2,.357f),.057f,.053f,Tyre,Metal);
                        if(model is Carrosserie.Familiale or Carrosserie.Voyage)
                            Tube(Vector3.Lerp(a0,a3,.184f),Vector3.Lerp(a1,a2,.18f),.049f,.046f,paint,Gloss);
                    }
                }
                Tube(a2,a3,.044f,.056f,paint,Gloss);
                Tube(V(.622f,.934f,.77f*side),V(.567f,.983f,.957f*side),.028f,.041f,Tyre);
                Oval(V(.552f,1.016f,.962f*side),V(.102f,.068f,.13f),paint,Gloss);
                Oval(V(.498f,1.017f,.971f*side),V(.054f,.052f,.099f),Glass,Gloss);
                Oval(V(.631f,1.012f,1.017f*side),V(.016f,.011f,.061f),Cream,Gloss,8);

                var cowl=Vector3.Lerp(a3,a2,.123f);
                var blade=Vector3.Lerp(a3,a2,.19f);
                cowl.z=.348f*side;
                blade.z=.671f*side;
                Tube(cowl,blade,.012f,.011f,Tyre,Clay,7);

                // A pair of lamps with individual lenses in a smoked bezel.
                if(van||model==Carrosserie.Citadine||model==Carrosserie.Berline||(cabin&&tall))
                {
                    // Optiques rectangulaires et feux de recul distincts.
                    float z=.542f*side;
                    B(2.222f,.561f,z,.069f,.167f,.424f,Tyre);
                    B(2.261f,.57f,z,.018f,.106f,.36f,0xbcd5e0,Gloss);
                    B(2.271f,.601f,z,.014f,.024f,.345f,Cream,Display);
                    B(2.274f,.559f,.698f*side,.013f,.084f,.064f,0xcb7329,Gloss);
                    B(-2.22f,.596f,z,.07f,.161f,.493f,0x8c1d22,Gloss);
                    B(-2.259f,.642f,z,.024f,.037f,.455f,0xe94524,Display);
                    B(-2.269f,.564f,.408f*side,.012f,.05f,.147f,Chrome,Gloss);
                }
                else
                {
                    Oval(V(2.175f,.548f,.541f*side),V(.085f,.117f,.234f),Tyre,Gloss);
                    for(int j=-1;j<=1;j+=2)
                    {
                        var p=V(2.251f,.55f,(.539f+j*.086f)*side);
                        Oval(p,V(.019f,.066f,.068f),Chrome,Metal);
                        Oval(p+Vector3.right*.016f,V(.012f,.044f,.047f),0xe4eef7,Display);
                        Oval(p+Vector3.right*.024f,V(.009f,.027f,.029f),0x91abb6,Gloss,8);
                    }
                    B(2.246f,.606f,.539f*side,.022f,.018f,.316f,0xc4dee5,Display);
                    Oval(V(2.184f,.552f,.744f*side),V(.048f,.038f,.03f),0xef8a27,Gloss);
                    Oval(V(2.205f,.271f,.558f*side),V(.065f,.047f,.141f),Tyre,Gloss);
                    Oval(V(2.264f,.281f,.578f*side),V(.013f,.018f,.076f),Chrome,Metal);
                    Oval(V(-2.198f,.616f,.551f*side),V(.066f,.109f,.214f),0x7d1014,Gloss);
                    B(-2.253f,.627f,.551f*side,.021f,.032f,.341f,0xde3016,Display);
                    B(-2.245f,.574f,.514f*side,.018f,.025f,.126f,Chrome,Gloss);
                }
                Tube(V(-2.124f,.179f,.511f*side),V(-2.262f,.179f,.511f*side),.064f,.061f,Chrome,Metal);
                Tube(V(-2.255f,.179f,.511f*side),V(-2.269f,.179f,.511f*side),.05f,.05f,Tyre);
            }
            Quad(V(1.025f,.867f,-.812f),V(roof,height-.043f,-.618f),V(roof,height-.043f,.618f),
                 V(1.025f,.867f,.812f),0x4e7482,cabin?FinishType.RidgeGlass:Gloss,0x182d39);
            Tube(V(roof,height-.048f,-.613f),V(roof,height-.048f,.613f),.032f,.032f,open?Chrome:roofPaint,Gloss);
            if(open)
            {
                Quad(V(1.025f,.867f,.812f),V(roof,height-.043f,.618f),V(roof,height-.043f,-.618f),
                    V(1.025f,.867f,-.812f),0x4e7482,Gloss,0x182d39);
                Roadster(paint,roofPaint);
            }
            else
            {
                Quad(V(rear,.903f,.797f),V(tail,height-.036f,.62f),V(tail,height-.036f,-.62f),
                     V(rear,.903f,-.797f),van?roofPaint:0x425969,cabin?FinishType.RidgeGlass:Gloss,van?roofPaint:0x172531);
                Tube(V(tail,height-.041f,-.613f),V(tail,height-.041f,.613f),.039f,.039f,roofPaint,Gloss);
                Oval(V((roof+tail)/2,height-.012f,0),V((roof-tail)/2+.089f,.081f,.679f),roofPaint,Gloss,24);
                B((roof+tail)/2,height-.035f,0,roof-tail+.023f,.066f,1.244f,roofPaint,Gloss);
                if(cabin)ShowCarInterior(tall,height,roof,tail,paint);
                if(model is Carrosserie.Familiale or Carrosserie.Voyage)Galerie(height,model==Carrosserie.Voyage);
                if(rear< -1.82f)
                {
                    // La ceinture du coffre ferme le raccord avec le hayon long.
                    B(rear+.161f,.858f,0,.372f,.114f,1.542f,paint,Gloss);
                    Tube(V(rear,.897f,-.794f),V(rear,.897f,.794f),.034f,.034f,paint,Gloss,12);
                }
                if(van)
                {
                    Tube(V(rear-.012f,.908f,0),V(tail-.012f,height-.039f,0),.018f,.018f,Tyre);
                    B(rear-.009f,.928f,.147f,.035f,.043f,.136f,Tyre);
                }
            }
            B(2.214f,.456f,0,.036f,.215f,.62f,Tyre);
            B(2.218f,.592f,0,.034f,.026f,.648f,Chrome,Metal);
            B(2.223f,.347f,0,.024f,.019f,.632f,Ink,Metal);
            for(int i=-2;i<=2;i++) B(2.24f,.473f+i*.035f,0,.018f,.011f,.604f,Iron,Metal);
            Oval(V(2.25f,.49f,0),V(.016f,.05f,.047f),Brass,Gloss);
            Oval(V(-2.21f,.683f,0),V(.016f,.039f,.058f),Chrome,Gloss);
            B(-2.211f,.392f,0,.011f,.01f,1.346f,dark);
            if(!tall&&!open)
            {
                for(int s=-1;s<=1;s+=2)
                    B(-2.04f,.913f,s*.542f,.093f,.113f,.048f,dark,Gloss);
                Oval(V(-2.046f,.966f,0),V(.133f,.031f,.793f),paint,Gloss,20);
            }
            for(int s=-1;s<=1;s+=2)
            {
                Oval(V(s*2.168f,.276f,0),V(.103f,.112f,.853f),dark,Gloss);
                Oval(V(s*2.142f,.176f,0),V(.123f,.027f,.816f),Tyre,Metal,20);
                float y=s<0?.539f:.32f;
                float plate=s<0?-2.221f:2.276f;
                B(plate,y,0,.045f,.135f,.54f,Iron);
                B(plate+s*.024f,y,0,.011f,.11f,.51f,Cream);
                Plate(plate+s*.031f,y,s,plateNo>0?plateNo:x>0?(tall?4823:3735):(tall?9506:6218));
            }
        }

        static readonly int[] DigitSegments = { 63,6,91,79,102,109,125,7,127,111 };

        void Plate(float x,float y,int side,int number)
        {
            void Mark(float u,float v,float w,float h,int ink)
            {
                float left=side*(u-w/2), right=side*(u+w/2);
                Quad(V(x,y+v-h/2,left),V(x,y+v+h/2,left),V(x,y+v+h/2,right),V(x,y+v-h/2,right),ink);
            }
            Mark(-.227f,0,.046f,.109f,0x204776);
            Mark(.227f,0,.046f,.109f,0xcb813e);
            Mark(0,0,.023f,.008f,Ink);
            for(int i=0;i<4;i++)
            {
                int mask=DigitSegments[number%10];
                number/=10;
                float u=.082f*(1.5f-i)+(i<2?.022f:-.022f);
                if((mask&1)!=0) Mark(u,.036f,.051f,.011f,Ink);
                if((mask&2)!=0) Mark(u+.02f,.018f,.011f,.037f,Ink);
                if((mask&4)!=0) Mark(u+.02f,-.018f,.011f,.037f,Ink);
                if((mask&8)!=0) Mark(u,-.036f,.051f,.011f,Ink);
                if((mask&16)!=0) Mark(u-.02f,-.018f,.011f,.037f,Ink);
                if((mask&32)!=0) Mark(u-.02f,.018f,.011f,.037f,Ink);
                if((mask&64)!=0) Mark(u,0,.051f,.011f,Ink);
            }
        }

        void Wheel(float x,int side)
        {
            var p=V(x,.345f,0);
            void Disc(float z1,float z2,float r1,float r2,int c,FinishType finish)
                => Tube(p+V(0,0,z1*side),p+V(0,0,z2*side),r1,r2,c,finish,32);
            Disc(.671f,.867f,.335f,.345f,Tyre,Clay);
            Disc(.856f,.916f,.346f,.313f,Tyre,Clay);
            Disc(.916f,.931f,.315f,.251f,0x302d2e,Clay);
            Disc(.923f,.936f,.246f,.238f,Chrome,Metal);
            Disc(.937f,.94f,.211f,.212f,Iron,Metal);
            Disc(.940f,.942f,.169f,.169f,0x797f85,Metal);
            Oval(p+V(.118f,0,.944f*side),V(.036f,.078f,.009f),0xb42f23,Gloss,8);
            for(int i=0;i<7;i++)
            {
                float a=i*2*PI/7;
                var d=V(Cos(a),Sin(a),0);var q=p+V(0,0,.945f*side);
                Tube(q+d*.044f,q+d*.22f,.022f,.014f,Chrome,Metal,7);
                Tube(q+d*.072f,q+d*.22f+V(-d.y,d.x,0)*.054f,.014f,.012f,Chrome,Metal,7);
            }
            Disc(.938f,.974f,.068f,.061f,Chrome,Metal);
            Disc(.975f,.98f,.036f,.036f,Tyre,Metal);
            for(int i=0;i<5;i++)
            {
                float a=i*2*PI/5;
                Oval(p+V(.048f*Cos(a),.048f*Sin(a),.976f*side),Vector3.one*.009f,Ink,Metal,6);
            }
        }
    }
}
