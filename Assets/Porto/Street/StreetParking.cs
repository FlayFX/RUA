using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        enum Carrosserie { Serie, Familiale, Rallye, Cabriolet, Service, Citadine, Voyage, Berline }

        // Les variantes de rue n’affectent ni la concession, ni les taxis, ni le pont.
        // La table est indexée par abscisse (unique pour chaque place actuelle).
        void Stationnement(Vector2 place)
        {
            var (modele,teinte,toit,numero)=RoundToInt(place.x) switch
            {
                -77 => (Carrosserie.Citadine,0x60764d,0xe1d3b4,1582),
                -56 => (Carrosserie.Service,0x26746e,0xeae3ca,3147),
                -39 => (Carrosserie.Voyage,0x365e92,0x365e92,6924),
                 24 => (Carrosserie.Berline,0x682838,0x682838,1481),
                 46 => (Carrosserie.Rallye,0xc9c9bc,0x292f33,8336),
                 69 => (Carrosserie.Citadine,0xb56845,0x383132,5169),
                -58 => (Carrosserie.Rallye,0xd39229,0x232e35,2864),
                  4 => (Carrosserie.Familiale,0x728784,0x728784,4076),
                -20 => (Carrosserie.Cabriolet,0xae3228,0xdab67b,1043),
                 60 => (Carrosserie.Berline,0x23384d,0x263038,6752),
                 72 => (Carrosserie.Cabriolet,0x428591,0x7e4534,4187),
                -49 => (Carrosserie.Service,0x7d3027,0xc8c3b6,9562),
                _ => (Carrosserie.Familiale,0x567464,0x567464,2148)
            };
            Coupe(place.x,place.y,teinte,place.y>0,modele,toit,numero);
        }

        // Capote repliée et deux sièges en cuir. Le pare-brise garde ses deux montants.
        void Roadster(int paint,int hide)
        {
            int shadow=Tone(hide,.7f);
            B(-.214f,.896f,0,2.294f,.122f,1.515f,Tyre);
            Oval(V(-1.187f,.956f,0),V(.321f,.094f,.76f),0x302f32,Clay,22);
            for(int j=-1;j<=1;j++)
            {
                float x=-1.197f+j*.126f;
                Tube(V(x,1.032f,-.61f),V(x,1.032f,.61f),.014f,.014f,0x444044,Clay,10);
            }
            Oval(V(.678f,.946f,0),V(.293f,.089f,.732f),Ink,Clay,18);
            B(.433f,.98f,0,.059f,.104f,.357f,shadow);
            for(int side=-1;side<=1;side+=2)
            {
                float z=side*.395f;
                Tube(V(-1.414f,.931f,.778f*side),V(1.015f,.917f,.795f*side),.033f,.034f,Chrome,Metal,14);
                Tube(V(-.89f,.938f,.719f*side),V(.768f,.943f,.722f*side),.059f,.047f,paint,Gloss,12);
                Oval(V(-.157f,.958f,z),V(.359f,.068f,.272f),hide,Clay,16);
                Oval(V(-.481f,1.079f,z),V(.107f,.217f,.276f),hide,Clay,18);
                foreach(float q in new[]{-.166f,.166f})
                {
                    Tube(V(-.415f,.932f,z+q),V(-.485f,1.202f,z+q),.052f,.043f,shadow,Clay,12);
                    Shaft(-.484f,1.228f,z+q*.48f,.105f,.015f,.015f,Chrome,Metal,10);
                }
                Oval(V(-.49f,1.347f,z),V(.091f,.101f,.153f),hide,Clay,16);
            }
            // Volant côté conducteur.
            var hub=V(.35f,1.059f,-.383f);
            Vector3 Rim(int i)=>hub+V(Sin(i*PI/12)*.061f,Sin(i*PI/12)*.145f,Cos(i*PI/12)*.155f);
            Tube(hub,hub+V(.214f,-.101f,0),.039f,.038f,Tyre);
            for(int i=0;i<24;i++)
            {
                if(i%8==0)Tube(hub,Rim(i),.021f,.014f,Chrome,Metal,8);
                Tube(Rim(i),Rim(i+1),.016f,.016f,Tyre,Clay,8,false);
            }
        }

        // Le break de vacances a un coffre profilé qui repose sur les deux barres.
        void Galerie(float h,bool cargo)
        {
            for(int side=-1;side<=1;side+=2)
            {
                float z=.518f*side;
                for(int j=-1;j<=1;j+=2)
                {
                    float x=-.544f+.693f*j;
                    B(x,h+.04f,z,.142f,.121f,.093f,Tyre);
                }
                Tube(V(-1.249f,h+.105f,z),V(.167f,h+.105f,z),.033f,.033f,Chrome,Metal,14);
            }
            if(!cargo)return;
            for(int j=-1;j<=1;j+=2)
                B(-.554f+j*.487f,h+.145f,0,.091f,.051f,1.323f,Tyre,Metal);
            Oval(V(-.554f,h+.26f,0),V(1.093f,.129f,.475f),Tyre,Gloss,28);
            Oval(V(-.593f,h+.307f,0),V(1.037f,.188f,.48f),0xc6c9c7,Gloss,28);
            Oval(V(-.537f,h+.262f,0),V(1.064f,.035f,.493f),Ink,Clay,24);
        }

        // Porte coulissante emboutie d'une fourgonnette artisanale.
        void VanPanel(Vector3 bottom,Vector3 top,Vector3 front,Vector3 belt,int side,int color)
        {
            var a=Vector3.Lerp(bottom,belt,.552f);
            var b=Vector3.Lerp(top,front,.716f);
            void Panel(float left,float low,float right,float high,float offset,int tone)
            {
                Vector3 P(float u,float v)=>Vector3.Lerp(Vector3.Lerp(bottom,a,u),Vector3.Lerp(top,b,u),v)+V(0,0,side*offset);
                var p=P(left,low);var q=P(left,high);var r=P(right,high);var t=P(right,low);
                if(side<0)Quad(p,q,r,t,tone,Gloss);
                else Quad(t,r,q,p,tone,Gloss);
            }
            Panel(0,0,1,1,.03f,color);
            Panel(.066f,.128f,.941f,.883f,.055f,Tone(color,.66f));
            Panel(.084f,.161f,.925f,.845f,.069f,Tone(color,.92f));
            Tube(a+V(0,0,side*.041f),b+V(0,0,side*.041f),.05f,.05f,color,Gloss,12);
            B(-.951f,.787f,.906f*side,.937f,.043f,.036f,Tyre);
            B(-.475f,.771f,.919f*side,.192f,.063f,.041f,Chrome,Metal);
        }
    }
}
