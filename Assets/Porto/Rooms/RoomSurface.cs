using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    // Nuancier partagé. On calcule les reliefs dans la couleur diffuse une seule fois,
    // y compris pour les finitions inactives. Aucun matériau par lame ni par pierre.
    internal static class RoomSurface
    {
        const int Size=RoomAssets.Tile;
        const int Count=Size*Size;
        static readonly float[] rock=new float[Count], plaster=new float[Count],
            cloth=new float[Count], oak=new float[Count], subtle=new float[Count];

        static RoomSurface()
        {
            var rng=new System.Random(71633);
            var sample=new float[256*256];
            for(int i=0;i<sample.Length;i++)sample[i]=(float)rng.NextDouble()-.5f;
            float Value(int u,int v)=>sample[(u&255)+(v&255)*256];
            float N(float x,float y)
            {
                int a=FloorToInt(x),b=FloorToInt(y);
                x-=a;y-=b;
                x*=x*(3-2*x);y*=y*(3-2*y);
                return Lerp(Lerp(Value(a,b),Value(a+1,b),x),Lerp(Value(a,b+1),Value(a+1,b+1),x),y);
            }
            for(int j=0;j<Size;j++)
            for(int i=0;i<Size;i++)
            {
                int k=j*Size+i;
                float x=i/(Size-1f),y=j/(Size-1f);
                float grain=Value(i,j),fine=N(48*x,48*y),mid=N(13*x,13*y),broad=N(5*x,5*y);
                float cloud=.46f*broad+.29f*mid+.18f*fine+.07f*grain;
                float pores=Max(0,Abs(fine+grain*.4f)-.39f);
                float rim=Clamp01((.159f-Min(Min(x,1-x),Min(y,1-y)))*33);
                subtle[k]=.022f*grain+.018f*cloud;
                rock[k]=.25f*cloud+.105f*grain+.065f*fine-.46f*pores-.07f*rim;
                plaster[k]=.142f*cloud+.057f*grain-.35f*pores+.024f*N(36*x,5*y);
                cloth[k]=.067f*grain+.07f*mid+.046f*((i&1)==0?1:-1)*((j&1)==1?1:-1);
                float dx=(x-.41f)*2,dy=(y-.63f)*4,r=dx*dx+dy*dy;
                float knot=Exp(-r*3.5f);
                float curve=y+.042f*Sin(x*4.7f+y*5)+.022f*N(x*6,y*7)+.066f*knot;
                float ring=Sin(135*curve+N(x*2,curve*42)*3);
                oak[k]=.18f*N(x*4,curve*56)+.19f*N(x*2,curve*13)+.045f*grain+
                    .038f*ring-.19f*Max(0,-.67f-ring)-.23f*knot;
            }
        }

        internal static void Paint(int key,Color32 rgb,Color32[] pixels)
        {
            if((key&Rooms.Glow)!=0){System.Array.Fill(pixels,rgb);return;}
            float[] plane=(key&Rooms.Grain)!=0 ? oak :
                (key&Rooms.Rock)!=0 ? rock : (key&Rooms.Limewash)!=0 ? plaster :
                (key&Rooms.Canvas)!=0 ? cloth : subtle;
            float amount=ArtPass.Level switch{4=>.82f,5=>.62f,_=>1};
            int dx=(key&7)-3,dy=((key>>9)&7)-3;
            for(int j=0;j<Size;j++)
            {
                int line=((j+dy+Size)%Size)*Size;
                for(int i=0;i<Size;i++)
                {
                    float v=1+amount*plane[line+(i+dx+Size)%Size];
                    pixels[j*Size+i]=new Color32((byte)Min(255,rgb.r*v+.5f),(byte)Min(255,rgb.g*v+.5f),
                        (byte)Min(255,rgb.b*v+.5f),255);
                }
            }
        }
    }
}
