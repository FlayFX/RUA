using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Les quatre lointains restent au-delà des murets. Leurs maillages
        // utilisent le nuancier du quartier, sans éclairage ni obstacle dédié.
        void CanalVistas()
        {
            Group("Pont des Trois-Arches",101,91,90);
            StoneCrossing();
            Group("Écluse des Jardins",-111,91,-90);
            LockLanding();
            Group("Port · ancienne grue à vapeur",108,-81,90);
            DockCrane();
            Group("Port · embarcadère des Saules",-109,-82,-90);
            TimberLanding();
        }

        void StoneCrossing()
        {
            const int stone=0x9e907b, trim=0xcabaab, wet=0x706959;
            const float edge=2.1f, step=11.4f, radius=4.85f;
            float Deck(float x)=>4.36f-.0068f*x*x;
            // Un intrados continu sous les claveaux. Les deux ouvertures
            // latérales suivent la descente du tablier vers chaque escalier.
            for(int bay=-1;bay<=1;bay++)
            {
                float mid=bay*step, rise=bay==0?3.37f:2.32f;
                const int n=32;
                Vector3 Arc(int j,float z)
                {
                    float t=PI*j/n;
                    return V(mid-radius*Cos(t),.06f+rise*Sin(t),z);
                }
                Vector3 Normal(int j)
                {
                    float t=PI*j/n;
                    return V(rise*Cos(t),-radius*Sin(t),0).normalized;
                }
                for(int j=0;j<n;j++)
                {
                    var a=Arc(j,-edge);var b=Arc(j+1,-edge);
                    var c=Arc(j+1,edge);var d=Arc(j,edge);
                    Smooth(a,b,c,d,Normal(j),Normal(j+1),Normal(j+1),Normal(j),wet,Clay);
                    var p=V(a.x,Deck(a.x),-edge);var q=V(b.x,Deck(b.x),-edge);
                    Quad(a,p,q,b,stone);
                    Quad(c,V(b.x,q.y,edge),V(a.x,p.y,edge),d,stone);
                    var offset=Vector3.back*.057f;
                    var u=a+offset;var v=b+offset;
                    int block=Tone(trim,.93f+.055f*Sin(j*7.8f+mid));
                    Quad(u,u-Normal(j)*.43f,v-Normal(j+1)*.43f,v,block);
                }
            }
            for(int i=-2;i<=2;i++)
            {
                if(i==0)continue;
                float x=Sign(i)*(Abs(i)-.5f)*step;
                float h=Deck(Abs(x));
                B(x,(h-1.4f)/2,0,1.7f,h+1.4f,2*edge,stone);
                B(x,-.44f,0,1.92f,1,4.41f,wet);
                B(x,.15f,0,2.03f,.22f,4.59f,trim);
                Shaft(x,-1.2f,-2.03f,2.01f,.87f,.8f,wet,Clay,20);
                Shaft(x,.81f,-2.03f,.19f,.9f,.9f,trim,Clay,20);
                Shaft(x,1,-2.03f,.72f,.88f,.06f,stone,Clay,20);
                B(x,h+.44f,-1.96f,.68f,1.53f,.67f,trim);
                B(x,h+1.21f,-1.96f,.82f,.14f,.84f,wet);
                Shaft(x,h+1.28f,-1.96f,1.31f,.074f,.052f,Ink,Metal);
                Shaft(x,h+2.59f,-1.96f,.64f,.16f,.255f,0xffdfa1,Glow,8);
                Shaft(x,h+3.23f,-1.96f,.24f,.325f,.041f,Iron,Metal,8);
            }
            for(int i=0;i<42;i++)
            {
                float l=-17.95f+i*35.9f/42,r=l+35.9f/42;
                float y=Deck(l),z=Deck(r);
                Quad(V(l,y,-edge),V(l,y,edge),V(r,z,edge),V(r,z,-edge),wet);
                for(int s=-1;s<=1;s+=2)
                {
                    Vector3 P(float u,float d)=>V(l,y+u,d*s);
                    Vector3 Q(float u,float d)=>V(r,z+u,d*s);
                    void Band(float u,float d,float a,float b,int colour)
                    {
                        if(s<0)Quad(P(u,d),P(a,b),Q(a,b),Q(u,d),colour);
                        else Quad(Q(u,d),Q(a,b),P(a,b),P(u,d),colour);
                    }
                    Band(-.27f,2.09f,-.16f,2.23f,wet);
                    Band(-.16f,2.23f,.04f,2.23f,trim);
                    Band(.04f,2.23f,.04f,2.13f,trim);
                    Band(.04f,2.13f,.76f,2.13f,stone);
                    Band(.76f,2.13f,.78f,2.22f,wet);
                    Band(.78f,2.22f,.94f,2.22f,trim);
                    Band(.94f,2.22f,.94f,1.73f,trim);
                    Band(.94f,1.73f,0,1.73f,stone);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int k=0;k<14;k++)
                {
                    float h=Deck(17.95f)*(14-k)/14;
                    B(s*(18.09f+k*.278f),h/2-.5f,0,.28f,h+1,4.17f,stone);
                }
                Tube(V(s*17.81f,3.1f,-1.95f),V(s*21.73f,1.05f,-1.95f),.092f,.092f,Ink,Metal);
                Shaft(s*21.73f,0,-1.95f,1.12f,.093f,.093f,Ink,Metal);
            }
        }

        void LockLanding()
        {
            const int sill=0xb2a58c,iron=0x325552;
            for(int s=-1;s<=1;s+=2)
            {
                float x=11.76f*s;
                B(x,-.56f,3.16f,15.34f,1.58f,19.8f,0x736d5e);
                B(x,.29f,3.12f,15.58f,.19f,19.91f,sill);
                Shaft(s*5.39f,-1.25f,-6.52f,1.57f,1.35f,1.26f,0x766952,Clay,24);
                Shaft(s*5.39f,.32f,-6.52f,.13f,1.38f,1.38f,sill,Clay,24);
                B(s*5.34f,.832f,-6.52f,.68f,.772f,.69f,0x444643,Metal);
                Shaft(s*5.34f,1.218f,-6.52f,.284f,.26f,.25f,s<0?0xab3122:0x44a671,Gloss);
                B(s*4.36f,.81f,-3.58f,.761f,.85f,1.11f,iron,Metal);
                // Deux vantaux de bois à chevrons et leur passerelle de visite.
                Vector3 Gate(float t,float height)=>V(s*4.22f*t,height,-4.97f+t*1.45f);
                float a=s<0?1:0,b=1-a;
                Quad(Gate(a,-1.18f),Gate(a,1.02f),Gate(b,1.02f),Gate(b,-1.18f),0x614e36);
                Quad(Gate(a,1.02f),Gate(a,1.02f)+Vector3.forward*.52f,Gate(b,1.02f)+Vector3.forward*.52f,Gate(b,1.02f),iron);
                var shift=Vector3.back*.05f;
                for(int j=0;j<=5;j++)
                {
                    var foot=Gate(j/5f,-1.15f)+shift;
                    Shaft(foot.x,foot.y,foot.z,3.14f,.05f,.05f,iron,Metal,8);
                }
                foreach(float y in new[]{-.35f,.51f,1f,1.96f})
                    Tube(Gate(0,y)+shift,Gate(1,y)+shift,.075f,.075f,iron,Metal,8);
                Tube(Gate(0,-.56f)+shift,Gate(1,.88f)+shift,.083f,.083f,iron,Metal,8);
                B(x,1.33f,-6.64f,13.08f,.081f,.081f,iron,Metal);
                for(int k=0;k<10;k++)B(x+(k-4.5f)*1.45f,.873f,-6.64f,.069f,1,.07f,iron,Metal);
                Plant(V(s*16.4f,.39f,-1.62f),s<0?8.9f:7.6f,.87f,false);
                Plant(V(s*14.83f,.39f,-3.42f),1.56f,1.36f,true);
                Plant(V(s*8.5f,.39f,-4.21f),1.09f,1.85f,true);
            }

            // Maison de l'éclusier, tuiles de terre cuite et volets bleus.
            const int chalk=0xd7c6a6,roof=0x934b34,shutter=0x426f84;
            B(10,2.36f,1,8,4.12f,6,chalk);
            B(10,.71f,1,8.2f,.68f,6.23f,0x8d806d);
            B(10,4.36f,1,8.3f,.22f,6.32f,0xad9174);
            for(int s=-1;s<=1;s+=2)
            {
                float x=10+4*s;
                Tri(V(x,4.36f,1-3*s),V(x,6.35f,1),V(x,4.36f,1+3*s),chalk);
                float z=1+3.44f*s;
                Quad(V(5.51f,4.29f,z),V(14.49f,4.29f,z),V(14.49f,6.39f,1),V(5.51f,6.39f,1),roof);
                Quad(V(5.51f,6.39f,1),V(14.49f,6.39f,1),V(14.49f,4.29f,z),V(5.51f,4.29f,z),roof);
                B(10,4.21f,z,8.98f,.16f,.13f,0x5c3933);
                float u=10+2.58f*s;
                B(u,2.54f,-2.05f,1.27f,1.79f,.16f,Iron);
                B(u,2.54f,-2.146f,1.05f,1.53f,.06f,0xffc577,Apartment);
                B(u,2.54f,-2.197f,.065f,1.56f,.05f,Ink);
                B(u,2.54f,-2.197f,1.06f,.06f,.05f,Ink);
                B(u,1.59f,-2.16f,1.39f,.15f,.38f,sill);
                B(u-.94f,2.54f,-2.07f,.53f,1.78f,.16f,shutter);
                B(u+.94f,2.54f,-2.07f,.53f,1.78f,.16f,shutter);
            }
            B(10,1.9f,-2.16f,1.44f,3.12f,.38f,shutter);
            B(10,2.85f,-2.37f,1.19f,.88f,.044f,Iron);
            B(10,6.4f,1,9,.133f,.18f,0x813f31);
            B(12.78f,5.77f,.28f,.76f,2.85f,.78f,0x995437);
            B(12.78f,7.19f,.28f,.91f,.22f,.95f,0xbdab93);
        }

        void DockCrane()
        {
            const int beam=0xd79228, rail=0xffc455, frame=0x404039;
            B(-3.1f,-.62f,5.2f,12.44f,1.69f,19.8f,0x746e64);
            B(-3.1f,.23f,5.16f,12.6f,.23f,19.99f,0xac9b82);
            for(int i=0;i<6;i++)
            {
                float x=2.41f-2.23f*i;
                B(x,-.201f,-4.94f,.26f,1.91f,.32f,0x503e2c);
                B(x,.668f,-4.94f,.3f,.184f,.39f,frame,Metal);
            }
            for(int s=-1;s<=1;s+=2)
            {
                B(0,.41f,s*2.12f,6,.18f,.21f,Iron,Metal);
                for(int d=-1;d<=1;d+=2)
                {
                    B(2.1f*d,.872f,s*2.12f,1.28f,.7f,.82f,frame,Metal);
                    Tube(V(d*2.1f,1.17f,s*2.12f),V(d*.83f,6.48f,s*.9f),.396f,.56f,beam,Metal,8);
                    Tube(V(d*2.1f,1.17f,s*2.12f),V(0,4.61f,s*1.33f),.109f,.171f,beam,Metal,8);
                }
                Tube(V(-1.33f,4.5f,s*1.32f),V(1.33f,4.5f,s*1.32f),.217f,.217f,rail,Metal);
            }
            Shaft(0,6.08f,0,.81f,2.01f,2.05f,frame,Metal,28);
            Shaft(0,6.83f,0,.43f,1.87f,1.87f,beam,Metal,28);
            B(-1.28f,7.49f,0,7.06f,.61f,3.72f,beam,Metal);
            B(-3.36f,8.91f,0,2.75f,2.48f,3.49f,0xb4761e,Metal);
            B(-3.36f,10.27f,0,2.87f,.246f,3.61f,rail,Metal);
            for(int j=0;j<6;j++)
                B(-4.37f+.39f*j,9.14f,-1.76f,.21f,1.07f,.08f,0x6d4a22);
            // Cabine déportée sous la flèche à treillis.
            B(1.12f,8.39f,-1.35f,1.91f,1.26f,1.41f,beam,Metal);
            B(1.12f,9.61f,-1.35f,1.87f,1.21f,1.38f,0x243944,Gloss);
            B(1.12f,10.28f,-1.35f,2.08f,.19f,1.58f,rail,Metal);
            for(int i=0;i<3;i++) B(.22f+i*.899f,9.61f,-2.05f,.071f,1.27f,.06f,rail,Metal);
            for(int s=-1;s<=1;s+=2)
            {
                var mast=V(-1.21f,15.8f,s*.64f);
                Tube(V(-3.68f,10.39f,s*1.34f),mast,.12f,.14f,frame,Metal);
                Tube(V(.63f,7.59f,s*1.16f),mast,.314f,.149f,beam,Metal);
                Vector3 Boom(float t,bool upper)=>V(1.29f+t*9.28f,8.07f+5.39f*t+(upper?1.31f-.92f*t:0),s*(.69f-.42f*t));
                Tube(V(.84f,7.48f,s*.69f),Boom(0,true),.149f,.13f,beam,Metal);
                Tube(V(1.29f,7.48f,s*.69f),Boom(0,false),.22f,.18f,beam,Metal);
                Tube(Boom(0,true),Boom(1,true),.14f,.098f,rail,Metal);
                Tube(Boom(0,false),Boom(1,false),.18f,.105f,beam,Metal);
                Tube(mast,Boom(1,true),.062f,.062f,frame,Metal);
                Tube(mast,Boom(.66f,true),.051f,.051f,frame,Metal);
                for(int i=0;i<12;i++)
                    Tube(Boom(i/12f,i%2==0),Boom((i+1)/12f,i%2!=0),.078f,.078f,beam,Metal,7,false);
                Tube(V(10.53f,13.56f,s*.21f),V(10.53f,7.89f,s*.099f),.037f,.037f,frame,Metal,7,false);
            }
            Tube(V(-1.21f,15.8f,-.92f),V(-1.21f,15.8f,.92f),.34f,.34f,beam,Metal,16);
            Tube(V(10.53f,13.56f,-.51f),V(10.53f,13.56f,.51f),.36f,.36f,beam,Metal,16);
            Shaft(10.53f,7.43f,0,.56f,.26f,.32f,frame,Metal);
            for(int j=0;j<12;j++)
            {
                Vector3 Hook(int i)=>V(10.86f-.33f*Cos(i*.39f),7.43f-.33f*Sin(i*.39f),0);
                Tube(Hook(j),Hook(j+1),.078f,.078f,frame,Metal,7,false);
            }
        }

        void TimberLanding()
        {
            const int post=0x30554a, wood=0x71583b, light=0x537d6b, tile=0x574d42;
            // Ponton depuis la rive nord de la Traverse. Le chenal entre
            // l'embarcadère et les piles du train reste dégagé.
            B(4.3f,.028f,-2,12.1f,.29f,2.4f,wood);
            B(0,.028f,1,7.2f,.29f,8,wood);
            for(int j=0;j<6;j++)
            {
                float x=3.42f+j*1.346f;
                for(int s=-1;s<=1;s+=2)
                {
                    float z=-2+s*1.18f;
                    Shaft(x,-1.28f,z,2.43f,.139f,.12f,wood);
                    Shaft(x,.99f,z,.162f,.143f,.143f,post,Metal);
                    if(j>0)B(x-.673f,.914f,z,1.349f,.106f,.12f,post);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*3.2f;
                for(int i=0;i<=3;i++)
                {
                    float z=-2.64f+i*2.4f;
                    Shaft(x,-1.4f,z,1.45f,.22f,.22f,wood);
                    B(x,1.62f,z,.22f,3.22f,.23f,post);
                    Tube(V(x,2.27f,z),V(x,3.19f,z+(i==3?-1:1)*.92f),.088f,.088f,light);
                }
                B(x,3.18f,1,.26f,.29f,8.36f,light);
                B(x,1.76f,2.12f,.16f,3.18f,3.88f,post);
                B(x,1.92f,2.12f,.24f,1.56f,3.47f,0x344a4b,Gloss);
                for(int i=0;i<6;i++)B(x,1.91f,.42f+i*.681f,.28f,1.66f,.09f,light);
                // Tuiles et sous-face débordantes côté jetée.
                float edge=3.72f*s;
                Quad(V(edge,3.34f,-3.44f),V(edge,3.34f,5.33f),V(0,5.06f,5.33f),V(0,5.06f,-3.44f),tile);
                Quad(V(edge,3.34f,-3.44f),V(0,5.06f,-3.44f),V(0,5.06f,5.33f),V(edge,3.34f,5.33f),tile);
                Tube(V(edge,3.34f,-3.44f),V(0,5.06f,-3.44f),.13f,.13f,light);
                Tube(V(x,1.97f,-2.65f),V(x-s*1.23f,3.23f,-2.65f),.099f,.099f,post);
            }
            B(0,1.73f,4.25f,6.44f,3.33f,.17f,post);
            B(0,3.18f,-2.74f,6.87f,.26f,.31f,light);
            Tri(V(-3.51f,3.27f,-2.71f),V(0,5.05f,-2.71f),V(3.51f,3.27f,-2.71f),post);
            B(0,.58f,2.13f,4.42f,.82f,.63f,wood);
            B(0,.65f,1.81f,4.26f,.17f,.72f,0xae8e5a);
            Shaft(0,2.64f,-2.75f,.41f,.238f,.09f,Warm,Glow);
            B(0,.7f,-2.64f,6.4f,.127f,.118f,light);
            for(int i=-3;i<=3;i++)B(i*.89f,.47f,-2.64f,.096f,.64f,.096f,post);
        }
    }
}
