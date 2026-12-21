using Lot=Porto.CityPlan.Lot;
using Kind=Porto.CityPlan.Kind;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Les baies sont des reliefs de façade. BuildLot garde le volume fermé du rez-de-chaussée.
        void ResidentialDoor(Lot lot,HomePalette h)
        {
            B(0,1.8f,lot.d/2,lot.w,3.6f,lot.d,h.stone);
            bool villa=lot.kind==Kind.Villa;
            bool marine=lot.name is "Les Pêcheurs" or "Les Marées";
            bool modern=h.bay is Bay.Ribbon or Bay.Deck;
            bool doubleLeaf=h.bay==Bay.Ironwork || lot.name is "Les Pins" or "Le Saule";
            bool granite=h.skin==Facing.Granite;
            int wood=h.paint;
            int trim=Tone(wood,1.29f),shadow=Tone(wood,.57f);
            int frame=granite?Tone(h.stone,.77f):h.stone;
            int hardware=modern?0xbfc5c3:Brass;
            float opening=doubleLeaf?.8f:modern?.764f:.628f;

            // Le parement de soubassement s’arrête visuellement dans la feuillure.
            B(0,1.369f,-.087f,opening*2+.328f,2.738f,.184f,frame);
            B(0,1.371f,-.181f,opening*2,2.536f,.056f,shadow);
            B(0,.069f,-.338f,opening*2+.376f,.138f,.676f,0x958974);
            B(0,.149f,-.234f,opening*2,.032f,.18f,hardware,Metal);
            B(0,2.724f,-.133f,opening*2+.536f,.135f,.303f,frame);
            if(granite)
                for(int s=-1;s<=1;s+=2)
                for(int i=0;i<5;i++)
                    B(s*(opening+.091f),.382f+.491f*i,-.179f,.205f,.478f,.065f,i%2==0?h.stone:frame);

            // Un reflet dégradé sur chaque vitre. Les petits bois passent devant le verre.
            void Glass(float x,float y,float w,float height)
            {
                float l=x-w/2,r=x+w/2,b=y-height/2,t=y+height/2;
                B(x,y,-.236f,w+.063f,height+.063f,.042f,shadow);
                Quad(V(l,b,-.26f),V(l,t,-.26f),V(r,t,-.26f),V(r,b,-.26f),0x223339,Gloss,0x6d929c);
            }
            void PanelLeaf(float x,float y,float w,float height)
            {
                B(x,y,-.237f,w,height,.034f,trim);
                B(x,y,-.252f,w-.064f,height-.072f,.023f,wood);
            }
            void Pull(float x,float y,float height)
            {
                for(int s=-1;s<=1;s+=2)B(x,y+s*height*.4f,-.276f,.045f,.046f,.104f,hardware,Metal);
                Shaft(x,y-height/2,-.328f,height,.017f,.017f,hardware,Metal,10);
            }

            if(modern)
            {
                // Tierce fixe en verre dépoli et vantail en lames de bois.
                int side=h.bay==Bay.Ribbon?1:-1;
                float x=-side*.226f;
                int oak=h.skin==Facing.Plank?wood:villa?0xac7042:0x86543a;
                B(x,1.388f,-.217f,1.038f,2.422f,.033f,wood);
                Glass(side*.552f,1.396f,.305f,2.268f);
                if(side>0)
                    for(int n=0;n<8;n++)B(x-.413f+.118f*n,1.39f,-.24f,.108f,2.295f,.022f,n%3==0?Tone(oak,.92f):oak);
                else
                    for(int n=0;n<7;n++)B(x,.39f+.334f*n,-.24f,.967f,.318f,.022f,n%3==1?Tone(oak,1.09f):oak);
                Pull(x+side*.357f,1.219f,1.069f);
            }
            else if(doubleLeaf)
            {
                // Deux vantaux, panneaux bas saillants, imposte et grille de ferronnerie.
                Glass(0,2.453f,1.444f,.243f);
                B(0,2.453f,-.268f,.044f,.259f,.027f,trim);
                for(int s=-1;s<=1;s+=2)
                {
                    float x=s*.395f;
                    B(x,1.216f,-.214f,.758f,2.083f,.036f,wood);
                    PanelLeaf(x,.677f,.571f,.792f);
                    Glass(x,1.655f,.527f,.958f);
                    if(h.bay==Bay.Ironwork)
                    {
                        for(int k=-1;k<=1;k+=2)
                        {
                            var p=V(x+k*.231f,1.655f,-.277f);
                            Tube(V(x,1.166f,-.277f),p,.016f,.016f,Iron,Metal,6,false);
                            Tube(p,V(x,2.144f,-.277f),.016f,.016f,Iron,Metal,6,false);
                        }
                    }
                    else B(x,1.649f,-.272f,.552f,.044f,.035f,wood);
                    Pull(.094f*s,1.147f,.213f);
                }
            }
            else
            {
                B(0,1.391f,-.214f,1.198f,2.44f,.036f,wood);
                if(marine)
                {
                    for(int i=-2;i<=2;i++)B(.199f*i,1.392f,-.235f,.189f,2.284f,.023f,trim);
                    var center=V(0,1.876f,-.262f);
                    Tube(center,V(0,1.876f,-.236f),.298f,.298f,hardware,Metal,24);
                    Tube(V(0,1.876f,-.271f),center,.251f,.251f,0x375361,Gloss,24);
                }
                else
                {
                    int panes=h.bay==Bay.Shutter?3:2;
                    Glass(0,2.392f,1.029f,.301f);
                    for(int n=1;n<panes;n++)B((n/(float)panes-.5f)*1.03f,2.392f,-.269f,.039f,.321f,.026f,wood);
                    if(granite)
                    {
                        Glass(0,1.694f,.896f,.666f);
                        B(0,1.694f,-.271f,.926f,.04f,.028f,wood);
                        B(0,1.694f,-.276f,.041f,.694f,.035f,wood);
                    }
                    else PanelLeaf(0,1.698f,.927f,.72f);
                    for(int s=-1;s<=1;s+=2)PanelLeaf(s*.249f,.666f,.428f,.753f);
                }
                B(0,1.184f,-.254f,.311f,.078f,.049f,hardware,Metal);
                B(0,1.192f,-.281f,.248f,.026f,.014f,Ink);
                B(.478f,1.11f,-.253f,.064f,.213f,.053f,hardware,Metal);
                Tube(V(.478f,1.148f,-.264f),V(.478f,1.148f,-.316f),.022f,.022f,hardware,Metal,8);
                Tube(V(.337f,1.148f,-.316f),V(.495f,1.148f,-.316f),.019f,.019f,hardware,Metal,8);
            }
            if(villa)return;

            float width=opening*2+.562f;
            B(0,2.8f,-.381f,width,.076f,.804f,wood,Metal);
            B(0,2.731f,-.528f,.388f,.064f,.164f,0xffd3a1,Glow);
            if(!modern)
                for(int s=-1;s<=1;s+=2)
                {
                    float x=(width/2-.115f)*s;
                    Tube(V(x,2.812f,-.73f),V(x,3.224f,-.02f),.019f,.019f,Iron,Metal,8);
                }
        }
    }
}
