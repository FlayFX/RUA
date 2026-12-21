using UnityEngine;
using static UnityEngine.Mathf;
using Lot=Porto.CityPlan.Lot;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Les baies ont leur propre profondeur. Les rideaux et les pièces
        // éclairées de WindowLife restent derrière la menuiserie.
        void RivageBay(Lot lot, HomePalette h, int face, int floor, int bay, float x, float y,
            float w, float height, float pitch, bool arch)
        {
            bool front=face==0, longWall=face%2==0;
            float top=y+height,mid=y+height*.5f;
            int jamb=h.skin==Facing.Plank?Tone(h.stone,.93f):h.stone;
            if(arch)
            {
                // Au Moulin, une rangée de claveaux de brique. Aux Arcades,
                // une imposte vitrée en éventail avec un appui en pierre.
                bool mill=lot.name=="Le Moulin";
                float rx=w*.5f+.072f, ry=mill?.323f:.503f;
                Vector3 Point(int i,float rim,float z)
                {
                    float a=PI*i/18;
                    return V(x+Cos(a)*(rx+rim),top+Sin(a)*(ry+rim),z);
                }
                for(int i=0;i<18;i++)
                {
                    int tint=mill?(i%2==0?0xa74e33:0xc87249):jamb;
                    if(i==8||i==9)tint=Tone(jamb,1.11f);
                    float rise=i==8||i==9?.193f:.132f;
                    Tri(V(x,top,-.138f),Point(i+1,0,-.138f),Point(i,0,-.138f),0x34454f,Gloss);
                    Quad(Point(i,0,-.201f),Point(i+1,0,-.201f),Point(i+1,rise,-.201f),Point(i,rise,-.201f),tint);
                    Quad(Point(i+1,0,-.201f),Point(i,0,-.201f),Point(i,0,-.128f),Point(i+1,0,-.128f),jamb);
                    Quad(Point(i,rise,-.201f),Point(i+1,rise,-.201f),Point(i+1,rise,-.006f),Point(i,rise,-.006f),tint);
                }
                B(x,top,-.164f,w+.18f,.101f,.112f,h.paint);
                for(int k=3;k<18;k+=3)Tube(V(x,top,-.166f),Point(k,0,-.166f),.022f,.019f,h.paint,Clay,5,false);
            }
            if(h.bay==Bay.Shutter&&pitch>w+1.27f)
            {
                // Les volets de bois côté port restent parfois entrouverts.
                // Un contrevent fermé à l'étage laisse lire les gonds et les lames.
                bool lined=lot.name is "Les Alizés" or "Les Pêcheurs" or "Les Toits noirs";
                int shutter=lot.name=="Les Pêcheurs"?0xede2c9:h.paint;
                for(int side=-1;side<=1;side+=2)
                {
                    bool closed=lined&&longWall&&floor>0&&((bay*5+floor+face)%7==1)&&side==1;
                    float width=closed?w*.5f:Min(w*.46f,(pitch-w)*.5f-.17f);
                    float u=x+side*(closed?w*.25f:w*.5f+.117f+width*.5f);
                    float z=closed?-.252f:-.122f;
                    B(u,mid,z,width,height,.116f,shutter);
                    B(u,mid,z-.067f,width-.082f,height-.158f,.033f,Tone(shutter,lined?.68f:1.24f));
                    if(lined&&longWall)
                    {
                        for(int i=0;i<10;i++)
                        {
                            float py=y+.13f+(height-.206f)*i/10;
                            float dx=width*.5f-.04f;
                            Quad(V(u-dx,py,z-.11f),V(u-dx,py+.123f,z-.087f),V(u+dx,py+.123f,z-.087f),
                                 V(u+dx,py,z-.11f),Tone(shutter,.91f),Clay,Tone(shutter,1.21f));
                        }
                    }
                    for(int j=0;j<2;j++)
                        B(u,j==0?y+.202f:top-.203f,z-.111f,width-.012f,.047f,.028f,Iron,Metal);
                }
            }
            if(h.bay==Bay.Ribbon)
            {
                if(!longWall)return;
                // Claustras coulissants. Le côté libre change à chaque retour
                // de façade, sans transformer les baies en écrans opaques.
                if(lot.name is "La Verrière" or "Les Acacias")
                {
                    float edge=x+((bay+floor)%2==0?-1:1)*(w*.5f-.313f);
                    B(x,top+.083f,-.213f,w+.32f,.082f,.211f,h.paint,Metal);
                    for(int j=-2;j<=2;j++)
                        B(edge+.119f*j,mid,-.268f,.072f,height+.112f,.109f,
                            lot.name=="La Verrière"?0xcd8954:0x497477);
                }
                else B(x,mid,-.196f,.059f,height,.048f,h.paint,Metal);
                return;
            }
            if(!arch&&h.bay==Bay.Shutter)
            {
                if(longWall)B(x,mid-.234f,-.198f,w,.038f,.036f,h.stone);
                return;
            }
            if(!arch&&!front&&h.skin!=Facing.Granite&&h.skin!=Facing.Brick)return;
            if(h.bay==Bay.Deck&&front)
            {
                B(x,top+.114f,-.265f,w+.312f,.093f,.564f,h.paint,Metal);
                return;
            }
            for(int side=-1;side<=1;side+=2)
                B(x+side*(w*.5f+.137f),mid,-.088f,.123f,height+.089f,.189f,jamb);
            if(!arch&&(h.bay is Bay.French or Bay.Ironwork))
            {
                B(x,top+.111f,-.124f,.239f,.212f,.231f,Tone(jamb,1.07f));
                if(front&&floor>0)B(x,mid-.23f,-.188f,w,.041f,.051f,h.paint);
            }
        }

        // Axe du faîtage parallèle au quai. Les joues se terminent à
        // l’intersection du toit principal, quel que soit le recul du faîtage.
        void RiverDormers(Lot lot,HomePalette h,float y,float top)
        {
            int count=lot.name switch{
                "Belvédère" or "Les Toits rouges"=>3,
                "Les Toits noirs" or "La Longère" or "Le Saule"=>2,
                "Les Marées" or "Les Roches"=>1,_=>0};
            if(count==0)return;
            float run=lot.d*.5f+.21f;
            float slope=(top-y)/run;
            bool slate=lot.name is "La Longère" or "Les Toits noirs" or "Belvédère";
            for(int i=0;i<count;i++)
            {
                float x=(i-(count-1)*.5f)*lot.w*(count==3?.263f:.462f);
                float z=.40f,baseY=y+(z+.21f)*slope;
                float peak=baseY+(slate?1.68f:1.415f);
                float shoulder=baseY+1.084f;
                float verge=peak+(shoulder-peak)*(.793f/.676f);
                float back=(verge-y)/slope-.15f;
                float cheek=(shoulder-y)/slope-.16f;
                int frame=slate?h.stone:h.paint;
                B(x,(baseY+shoulder)*.5f,z,1.382f,shoulder-baseY+.082f,.138f,frame);
                B(x,baseY+.532f,z-.087f,1.058f,.874f,.06f,0x283848,Gloss);
                B(x,baseY+.544f,z-.126f,.056f,.897f,.049f,frame);
                B(x,baseY+.711f,z-.127f,1.09f,.043f,.049f,frame);
                B(x,baseY+.042f,z-.094f,1.454f,.106f,.211f,frame);
                Tri(V(x-.676f,shoulder,z-.061f),V(x,peak,z-.061f),V(x+.676f,shoulder,z-.061f),frame);
                var ridge=V(x,peak,z-.178f);
                var join=V(x,peak,(peak-y)/slope-.164f);
                foreach(int s in new[]{-1,1})
                {
                    float u=x+.676f*s;
                    Tri(V(u,baseY-.06f,z),V(u,shoulder,s<0?cheek:z),V(u,shoulder,s<0?z:cheek),h.cover);
                    var eave=V(x+.793f*s,verge,z-.178f);
                    var tail=V(eave.x,eave.y,back);
                    if(s<0)Quad(eave,tail,join,ridge,h.cover);
                    else Quad(ridge,join,tail,eave,h.cover);
                    Tube(eave,ridge,.049f,.049f,h.paint,Clay,8,false);
                }
            }
        }

        void RiverGable(Lot lot, HomePalette h, float y,float top)
        {
            float cy=y+(top-y)*.483f;
            bool round=lot.name is "Les Pins" or "Les Alizés";
            if(round)
            {
                Vector3 Arc(int i,float r,float z)=>V(Cos(PI*i/16)*r,cy+Sin(PI*i/16)*r,z);
                for(int i=0;i<32;i++)
                {
                    Tri(V(0,cy,-.398f),Arc(i+1,.414f,-.398f),Arc(i,.414f,-.398f),0x21384a,Gloss);
                    Quad(Arc(i,.405f,-.43f),Arc(i+1,.405f,-.43f),Arc(i+1,.536f,-.43f),Arc(i,.536f,-.43f),h.stone);
                    Quad(Arc(i+1,.405f,-.43f),Arc(i,.405f,-.43f),Arc(i,.405f,-.395f),Arc(i+1,.405f,-.395f),h.stone);
                    Quad(Arc(i,.536f,-.43f),Arc(i+1,.536f,-.43f),Arc(i+1,.536f,-.205f),Arc(i,.536f,-.205f),h.stone);
                }
                B(0,cy,-.425f,.059f,.848f,.035f,h.paint);
                B(0,cy,-.426f,.845f,.062f,.035f,h.paint);
            }
            else
            {
                B(0,cy,-.276f,1.19f,1.11f,.119f,h.stone);
                B(0,cy,-.352f,.973f,.934f,.064f,0x313d48,Gloss);
                B(0,cy,-.398f,.063f,.961f,.06f,h.paint);
                B(0,cy+.151f,-.399f,.989f,.057f,.06f,h.paint);
                B(0,cy-.541f,-.358f,1.278f,.111f,.274f,h.stone);
            }
        }
    }
}
