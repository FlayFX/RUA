using static UnityEngine.Mathf;
using Lot=Porto.CityPlan.Lot;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        enum Enclosure { Paling, Slat, CastIron, Stone, Timber, Brick, Rail }

        // Le bord de rue reste perméable au regard. La clôture et le muret
        // occupent le même axe que leur obstacle dans CityThreshold.
        void FrontGarden(Lot lot,int trim,int stone,float depth)
        {
            var style=lot.name switch {
                "Les Pins" or "Le Saule" or "Les Toits noirs"=>Enclosure.Paling,
                "La Verrière" or "L’Écluse"=>Enclosure.Slat,
                "Belvédère" or "Les Arcades"=>Enclosure.CastIron,
                "Les Roches" or "La Longère"=>Enclosure.Stone,
                "La Passerelle" or "Les Acacias"=>Enclosure.Timber,
                "Le Moulin" or "Les Toits rouges"=>Enclosure.Brick,
                _=>Enclosure.Rail
            };
            float edge=lot.w*.5f,span=edge-1.45f,z=-depth;
            float wall=style switch {
                Enclosure.Stone=>.81f,Enclosure.Paling=>.215f,Enclosure.Timber=>.31f,
                Enclosure.Brick=>.54f,Enclosure.Slat=>.395f,_=>.46f
            };
            int cap=style==Enclosure.Slat?0x304147:Tone(stone,1.09f);
            int baseTone=style switch {
                Enclosure.Stone=>0x958773, Enclosure.Brick=>0xa15e43,
                Enclosure.Timber=>0x887b6b,_=>Tone(stone,.89f)
            };
            int wood=lot.name=="La Passerelle"?0x9c613e:0xb27849;
            for(int k=-1;k<=1;k+=2)
            {
                float cx=k*(1.45f+span*.5f);
                B(cx,wall/2,z,span,wall,.27f,baseTone);
                B(cx,wall+.027f,z,span+.02f,.068f,.319f,cap);
                if(style==Enclosure.Slat || style==Enclosure.Stone)
                {
                    // Lisses sur montants en retrait. Laisser du jour sous la main courante.
                    int rails=style==Enclosure.Stone?2:4;
                    float bottom=wall+.081f;
                    for(int j=0;j<rails;j++)
                        B(cx,Lerp(bottom,1.307f,(j+.5f)/rails),z,span,rails==2?.057f:.116f,.057f,trim,Metal);
                    int posts=CeilToInt(span/1.84f);
                    for(int i=1;i<posts;i++)B(k*(1.45f+span*i/posts),bottom/2+.635f,z+.044f,
                        .047f,1.326f-bottom,.048f,trim,Metal);
                }
                else if(style==Enclosure.Paling || style==Enclosure.Timber)
                {
                    bool clear=style==Enclosure.Paling;
                    int paint=clear?0xf5ebd3:wood;
                    int boards=CeilToInt(span/(clear?.186f:.219f));
                    for(int j=0;j<boards;j++)
                    {
                        float u=(j+.5f)/boards;
                        float top=clear?1.32f-.16f*Sin(u*PI):1.271f;
                        float start=wall+.095f;
                        B(k*(1.45f+u*span),(top+start)/2,z,clear?.099f:.12f,top-start,.048f,
                          clear||j%4!=0?paint:Tone(paint,.86f));
                    }
                    B(cx,wall+.244f,z+.051f,span,.071f,.063f,trim);
                    B(cx,1.062f,z+.051f,span,.071f,.063f,trim);
                    if(!clear)B(cx,1.287f,z,span,.047f,.124f,trim,Metal);
                }
                else
                {
                    float bottom=wall+.16f;
                    int bars=CeilToInt(span/.179f);
                    for(int j=0;j<bars;j++)
                    {
                        float x=k*(1.45f+(j+.5f)*span/bars);
                        B(x,(wall+1.34f)/2,z,.027f,1.218f-wall,.036f,trim,Metal);
                        if(style==Enclosure.CastIron && j%3==1)
                            Shaft(x,1.269f,z,.083f,.039f,.009f,trim,Metal,8);
                    }
                    B(cx,1.184f,z,span,.05f,.053f,trim,Metal);
                    B(cx,bottom,z,span,.045f,.049f,trim,Metal);
                    if(style==Enclosure.CastIron)B(cx,1.019f,z,span,.033f,.042f,trim,Metal);
                    if(style==Enclosure.Brick)B(cx,.107f,z,span,.105f,.292f,stone);
                }
                for(int j=0;j<2;j++)
                {
                    float x=k*(j==0?1.47f:edge-.02f);
                    float h=(style==Enclosure.Slat||style==Enclosure.Timber)?1.345f:j==0?1.46f:1.362f;
                    int post=style==Enclosure.Brick?baseTone:stone;
                    B(x,h/2,z,.388f,h,.388f,post);
                    B(x,h+.023f,z,.463f,.083f,.463f,cap);
                    if(style==Enclosure.Brick)
                        for(int p=1;p<4;p++)B(x,h*p/4,z,.4f,.074f,.4f,stone);
                    if(j!=0)continue;
                    if(style==Enclosure.CastIron)
                    {
                        Shaft(x,h+.061f,z,.067f,.131f,.084f,cap);
                        Shaft(x,h+.128f,z,.158f,.086f,.183f,stone);
                        Shaft(x,h+.286f,z,.055f,.181f,.159f,cap);
                        Shaft(x,h+.338f,z,.007f,.142f,.142f,Soil);
                    }
                    else if(style==Enclosure.Slat||style==Enclosure.Timber)
                    {
                        B(x,h-.165f,z-.197f,.259f,.091f,.031f,trim,Metal);
                        B(x,h-.165f,z-.216f,.213f,.036f,.014f,0xffdcad,Glow);
                    }
                    else
                    {
                        B(x,h+.102f,z,.299f,.095f,.299f,stone);
                        if(style==Enclosure.Paling || style==Enclosure.Stone)
                            Oval(V(x,h+.247f,z),V(.11f,.11f,.11f),cap,Clay,14);
                        else
                        {
                            B(x,h+.26f,z,.136f,.223f,.136f,0xffe2ae,Glow);
                            B(x,h+.382f,z,.196f,.038f,.196f,trim,Metal);
                        }
                    }
                }
                if(depth>2.1f)for(int j=0;j<3;j++)ParkShrubs(k*(2.12f+(span-.98f)*j/2),-.6f*depth,.875f,0);
            }
            B(1.454f,1.02f,z-.226f,.34f,.24f,.13f,trim,Metal);
            B(1.454f,1.06f,z-.297f,.23f,.038f,.027f,Ink,Metal);
        }

        void VillaPorch(Lot lot,int trim,int stone)
        {
            bool gable=lot.name=="Les Pins";
            bool timber=lot.name=="La Passerelle";
            bool belvedere=lot.name=="Belvédère";
            bool rustic=lot.name=="Les Roches";
            int border=gable?trim:timber?0x985739:rustic?0x807667:belvedere?stone:0x303d47;
            B(0,3.02f,-.787f,3.61f,.185f,1.75f,stone);
            B(0,3.14f,-.787f,3.75f,.088f,1.82f,border);
            B(0,2.927f,-1,.486f,.054f,.417f,0xffd498,Glow);
            if(gable)
            {
                // Petit fronton en bois, sous le bandeau du premier étage.
                Tri(V(-1.772f,3.173f,-1.645f),V(0,3.539f,-1.645f),V(1.772f,3.173f,-1.645f),0xffefce);
                for(int i=0;i<2;i++)
                {
                    float left=1.8f*(i-1),right=left+1.8f;
                    float a=i==0?3.166f:3.539f,b=i==0?3.539f:3.166f;
                    Quad(V(left,a,-1.68f),V(left,a,0),V(right,b,0),V(right,b,-1.68f),trim);
                }
                for(int j=-2;j<=2;j++)
                {
                    float rise=.319f-.095f*Abs(j);
                    B(.464f*j,3.17f+rise/2,-1.659f,.05f,rise,.047f,trim);
                }
            }
            if(rustic)
            {
                // Bandeau en arc surbaissé en avant du perron.
                float Top(float u)=>2.91f-.191f*u*u;
                for(int j=0;j<16;j++)
                {
                    float x=(j-8)*.18f;
                    var a=V(x,Top(x),-1.527f);var b=V(x+.18f,Top(x+.18f),-1.527f);
                    Quad(a,V(x,2.96f,-1.527f),V(x+.18f,2.96f,-1.527f),b,stone);
                    var backA=V(x,Top(x),-1.30f);var backB=V(x+.18f,Top(x+.18f),-1.30f);
                    Quad(backB,V(x+.18f,2.96f,-1.30f),V(x,2.96f,-1.30f),backA,stone);
                    Quad(a,b,backB,backA,Tone(stone,.82f));
                    Tube(a,b,.049f,.049f,border,Clay,10,false);
                }
            }
            for(int k=-1;k<=1;k+=2)
            {
                float x=k*1.44f;
                if(belvedere)
                {
                    Shaft(x,.01f,-1.398f,2.98f,.129f,.098f,stone,Clay,18);
                    Shaft(x,.01f,-1.398f,.27f,.172f,.172f,0x80786c);
                    Shaft(x,2.72f,-1.398f,.216f,.14f,.18f,stone);
                }
                else
                {
                    int post=rustic?0xad9b81:timber?border:trim;
                    float width=rustic?.29f:timber?.195f:.156f;
                    B(x,1.477f,-1.398f,width,2.954f,width,post);
                    B(x,.156f,-1.398f,.31f,.312f,.31f,stone);
                    if(gable||timber)
                        Tube(V(x,2.352f,-1.39f),V(.909f*k,2.944f,-1.39f),.061f,.061f,post,Clay,8);
                    if(gable)
                        Tube(V(0,3.528f,-1.67f),V(k*1.8f,3.162f,-1.67f),.055f,.055f,trim,Clay,8);
                    else if(!rustic&&!timber)
                        B(x,1.56f,-1.494f,.049f,2.672f,.041f,border,Metal);
                }
            }
        }
    }
}
