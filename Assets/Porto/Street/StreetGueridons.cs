using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Deux places sous le store. Garder le bord du trottoir et
        // l'axe de l'entrée libres, même avec les dossiers décalés.
        void Gueridon(float x,float z,int side)
        {
            const int cast=0x232423, cane=0x9b5d33, band=0xd0a655, green=0x1a574e;
            const int ceramic=0xf7f3e4;
            Shaft(x,.008f,z,.039f,.251f,.209f,cast,Metal,28);
            Shaft(x,.047f,z,.078f,.155f,.07f,cast,Metal,26);
            Shaft(x,.125f,z,.531f,.062f,.041f,cast,Metal,18);
            Shaft(x,.589f,z,.016f,.057f,.057f,band,Metal,18);
            Shaft(x,.654f,z,.084f,.046f,.212f,cast,Metal,22);
            Shaft(x,.732f,z,.034f,.334f,.337f,band,Metal,40);
            Shaft(x,.766f,z,.007f,.322f,.321f,0xeee1cb,Gloss,40);
            foreach(int f in new[]{-1,1})
            {
                float shift=side*f>0?.697f:.616f;
                float twist=f==side?.21f:-.095f;
                Vector3 P(float u,float h,float v)=>V(x+f*(shift+u*Cos(twist)-v*Sin(twist)),h,
                    z+.035f*side+u*Sin(twist)+v*Cos(twist));
                foreach(int u in new[]{-1,1})
                foreach(int v in new[]{-1,1})
                {
                    Tube(P(u*.18f,.008f,v*.17f),P(u*.132f,.44f,v*.129f),.021f,.018f,cane,Clay,9);
                    Tube(P(u*.164f,.188f,v*.158f),P(-u*.13f,.346f,v*.13f),.01f,.012f,green,Clay,8);
                }
                Tube(P(0,.417f,0),P(0,.461f,0),.216f,.215f,cane,Clay,24);
                Tube(P(0,.458f,0),P(0,.474f,0),.209f,.202f,green,Clay,24);
                for(int k=-3;k<=3;k++)
                {
                    float v=.049f*k,u=Sqrt(.197f*.197f-v*v);
                    Tube(P(-u,.474f,v),P(u,.474f,v),.004f,.004f,0xedd399,Clay,6);
                }
                // Anse en rotin cintré et trois traverses souples.
                for(int v=-1;v<=1;v+=2)
                    Tube(P(.114f,.393f,.154f*v),P(.226f,.768f,.188f*v),.019f,.018f,cane,Clay,10);
                Vector3 Arc(float t,float h,float rise)=>P(.223f+.04f*Sin(t),h+rise*Sin(t),.188f*Cos(t));
                for(int j=0;j<12;j++)
                {
                    float a=j*PI/12,b=(j+1)*PI/12;
                    Tube(Arc(a,.766f,.124f),Arc(b,.766f,.124f),.018f,.018f,cane,Clay,10,false);
                    for(int k=0;k<3;k++)
                    {
                        float h=.655f+.038f*k;
                        Tube(Arc(a,h,.025f),Arc(b,h,.025f),.022f,.022f,k==1?0xe8c187:green,Clay,8,false);
                    }
                }
                if(side==1&&f==1)continue;
                // Tasse de café sur sa soucoupe et anse du côté du client.
                float cx=x+f*.183f,cz=z+side*f*.073f;
                Shaft(cx,.774f,cz,.014f,.069f,.09f,ceramic,Gloss,20);
                Shaft(cx,.788f,cz,.079f,.034f,.053f,ceramic,Gloss,20);
                Shaft(cx,.867f,cz,.002f,.046f,.046f,0x492917,Gloss,20);
                for(int k=0;k<7;k++)
                {
                    Vector3 Loop(int t)=>V(cx+f*(.041f+.039f*Sin(PI*t/7)),.829f+.026f*Cos(PI*t/7),cz);
                    Tube(Loop(k),Loop(k+1),.006f,.006f,ceramic,Gloss,6,false);
                }
            }
            Shaft(x,.773f,z,.172f,.04f,.024f,side==1?green:0x945030,Gloss,16);
            for(int i=-1;i<=1;i++)
            {
                float y=1.045f+i*.044f;
                Tube(V(x,.935f,z),V(x+i*.059f,y,z),.004f,.003f,0x4c743b,Clay,6);
                Bloom(x+i*.059f,y,z,.037f,5);
            }
            Solid(x,.424f,z,1.934f,.822f,.68f);
        }
    }
}
