using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        void Waterfront(int s)
        {
            Group("Belvédère",38*s,0,90*s);
            Solid(0,2,.045f,12,4,.223f);
            B(0,-.658f,-.073f,12,1.293f,.18f,0x9d8870);
            Rail(0,.119f,-.046f,11.92f,0x284953);
            B(0,.055f,-.084f,12,.129f,.192f,Cream);
            for(int i=-2;i<=2;i++)
            {
                B(i*2.93f,.525f,-.067f,.264f,1.042f,.269f,0xd2ba98);
                B(i*2.93f,1.071f,-.067f,.332f,.106f,.32f,Chalk);
                Oval(V(i*2.93f,1.149f,-.067f),Vector3.one*.088f,Brass,Metal,10);
            }
            for(int side=-1;side<=1;side+=2) Lamp(side*3.74f);
            for(int side=-1;side<=1;side+=2)
            {
                B(side*51,-.7f,-3,90,1.38f,6,Cream);
                Rail(side*20,.02f,-.142f,27.7f,Iron);
            }
            // The canal sits below the promenade, with a towpath, small boats
            // and an arched crossing off the axis of the main street.
            Group("Canal",38*s,0,90*s);
            for(int i=0;i<24;i++)
            {
                float a=i-1, b=i;
                float y=-1.12f+.045f*Sin(a),t=-1.12f+.045f*Sin(b);
                Quad(V(-94,y,a),V(-94,t,b),V(94,t,b),V(94,y,a),Tone(0x397e89,1+.048f*Sin(a)),Gloss);
            }
            for(int i=0;i<860;i++)
            {
                float x=R(-39,39),z=R(.131f,21);
                float w=R(.089f,.812f), y=-1.097f+.045f*Sin(z);
                Quad(V(x-w,y,z),V(x,y,z+.037f),V(x+w,y,z),V(x,y,z-.046f),
                     i%3==0 ? 0x91c0b6 : i%3==1 ? 0x58969b : 0x306e76,Gloss);
            }
            B(0,-.783f,24.2f,158,1.566f,4.46f,0x897f72);
            B(0,-.081f,22.23f,158,.197f,.932f,Cream);
            for(int i=-6;i<=6;i++)
                Shaft(i*3,-1.334f,21.461f,1.63f,.131f,.097f,0x674937,Clay,9);
            for(int i=-1;i<=1;i++)
            {
                float x=6.28f*i+(s<0 ? 1.68f : -2.31f);
                float z=i==0?13:17.63f;
                Oval(V(x,-.976f,z),V(2.52f,.497f,.814f),i==0?0x913e29:0x1b3545,Gloss,24);
                Oval(V(x,-.733f,z),V(2.37f,.196f,.699f),Cream,Clay,18);
                Shaft(x,-.592f,z,5.408f,.051f,.022f,Iron,Metal);
                var p=V(x,.021f,z);var q=V(x,4.584f,z);var r=V(x+1.936f,.173f,z-.217f);
                Tri(p,q,r,i==1 ? 0xe39b42 : 0xf5e5c6);
                Tri(p,V(x-1.653f,.26f,z-.119f),V(x,3.823f,z),0xd8d9cc);
            }
            float bridge=s>0 ? 14f:-11.5f;
            for(int i=0;i<38;i++)
            {
                float a=i*22f/38,b=(i+1)*22f/38;
                float Height(float z) => 2.19f-3.55f*Pow((z-11)/11,2);
                float Deck(float z) => 1.096f+1.57f*Sin(z*PI/22);
                for(int f=-1;f<=1;f+=2)
                {
                    float edge=bridge+f*1.364f;
                    var p=V(edge,Height(a),a);
                    var q=V(edge,Height(b),b);
                    var u=V(edge,Deck(a),a);
                    var v=V(edge,Deck(b),b);
                    int stone=Tone(Cream,R(.81f,.99f));
                    if(f<0) Quad(q,v,u,p,stone);
                    else Quad(p,u,v,q,stone);
                    Tube(u,u+Vector3.up*.86f,.031f,.031f,Iron,Metal,6);
                    Tube(u+Vector3.up*.86f,v+Vector3.up*.86f,.045f,.045f,Iron,Metal,6);
                }
                Quad(V(bridge-1.364f,Deck(a),a),V(bridge-1.364f,Deck(b),b),
                     V(bridge+1.364f,Deck(b),b),V(bridge+1.364f,Deck(a),a),Cream);
                Quad(V(bridge-1.364f,Height(b),b),V(bridge-1.364f,Height(a),a),
                     V(bridge+1.364f,Height(a),a),V(bridge+1.364f,Height(b),b),0x997d61);
            }
            Group("Rive opposée",38*s,0,90*s);
            int[] colors={0x985842,0xdab18b,0xe8d6ba,0x719490,0xb75b44,0xe7b260};
            for(int i=-9;i<=9;i++)
            {
                float x=i*7.18f;
                int stories=seed.Next(2,5);
                if(s>0 && i==0) stories=2;
                float h=stories*2.823f+.413f;
                int c=colors[(i+12)%colors.Length];
                B(x,h/2,29.3f,7.183f,h,7,c);
                B(x,h,25.661f,7.222f,.264f,.46f,Chalk);
                Tri(V(x-3.58f,h,25.777f),V(x,h+2.451f,25.777f),V(x+3.58f,h,25.777f),c);
                for(int k=-1;k<=1;k+=2)
                    Tube(V(x+3.594f*k,h,25.742f),V(x,h+2.456f,25.742f),.127f,.127f,
                         i%2==0?0x913e31:Ink,Clay,7);
                for(int j=0;j<stories;j++)
                    for(int col=-1;col<=1;col++)
                    {
                        float y=j*2.823f+1.496f;
                        if(j==0 && col==0)
                        {
                            B(x,1.204f,25.721f,1.563f,2.407f,.213f,Cream);
                            B(x,1.112f,25.584f,1.278f,2.224f,.109f,Soil);
                            B(x,1.767f,25.51f,.916f,.696f,.07f,Iron,Gloss);
                            B(x,.087f,25.386f,1.775f,.17f,.553f,0xaa9779);
                            continue;
                        }
                        B(x+col*2.18f,y,25.752f,1.342f,1.863f,.169f,Chalk);
                        bool lit=(i*7+j*13+col+100)%5<2;
                        B(x+col*2.18f,y,25.646f,1.131f,1.64f,.078f,
                          lit ? 0xbf8b5d : Iron,lit ? Apartment : Gloss);
                        B(x+col*2.18f,y+.248f,25.586f,1.164f,.084f,.068f,Cream);
                        B(x+col*2.18f,y,25.58f,.068f,1.639f,.054f,Cream);
                        B(x+col*2.18f,y-.933f,25.571f,1.506f,.107f,.418f,Chalk);
                    }
                if(i%2==0)
                {
                    B(x,3.397f,25.368f,6.38f,.151f,1.158f,Cream);
                    B(x,4.37f,24.866f,6.28f,.071f,.078f,Ink);
                    for(int b=-14;b<=14;b++)
                        B(x+b*.22f,3.917f,24.866f,.046f,.935f,.056f,Iron);
                }
                if(i%3!=0 && Abs(i)<6)
                {
                    float tree=x+3.12f;
                    Shaft(tree,0,23.41f,2.38f,.14f,.081f,Soil,Clay,8);
                    for(int p=0;p<5;p++)
                        Oval(V(tree,3.1f+p*.21f,23.41f)+Radial(p*2.4f)*.572f,
                             V(.97f,1.184f,.93f),p%2==0?0x55752b:0x779034,Clay,10);
                }
            }
            if(s>0)
            {
                const float x=.56f, y=15.343f;
                B(x,8.5f,35,5,17,5,0xdfc3a1);
                B(x,13.826f,32.5f,5.341f,.208f,.571f,Chalk);
                for(int f=-1;f<=1;f+=2)
                {
                    B(x+f*2.284f,12.5f,32.451f,.325f,8.923f,.251f,Chalk);
                    B(x+f*.646f,11.591f,32.448f,.847f,2.587f,.208f,Iron);
                    B(x+f*.646f,11.591f,32.326f,.111f,2.615f,.082f,Cream);
                }
                B(x,17.11f,35,5.424f,.312f,5.421f,Chalk);
                Shaft(x,17.212f,35,2.814f,3.317f,1.132f,0x386063,Metal,8);
                Shaft(x,19.821f,35,3.33f,1.257f,.121f,0x344349,Metal,8);
                Oval(V(x,23.227f,35),Vector3.one*.263f,Brass,Metal);
                Tube(V(x,y,32.55f),V(x,y,32.343f),1.314f,1.314f,0x253f45,Metal,36);
                Tube(V(x,y,32.333f),V(x,y,32.275f),1.134f,1.134f,Chalk,Display,36);
                for(int i=0;i<12;i++)
                {
                    var v=V(Cos(i*PI/6),Sin(i*PI/6),0);
                    Tube(V(x,y,32.251f)+v*.908f,V(x,y,32.251f)+v*1.082f,.05f,.05f,Ink);
                }
                Tube(V(x,y,32.209f),V(x-.443f,y+.378f,32.21f),.064f,.049f,Ink);
                Tube(V(x,y,32.201f),V(x+.641f,y+.413f,32.21f),.058f,.036f,Ink);
            }
            for(int i=-10;i<=10;i++)
            {
                float h=R(14,32);
                Oval(V(i*16,-6,R(61,79)),V(R(17,33),h,19),i%2==0?0x67938d:0x7a9f92,Clay,24);
            }
        }
    }
}
