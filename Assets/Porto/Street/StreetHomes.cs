using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        enum Style { Modern, Gable, Stucco, Mansard }

        void Frontages()
        {
            for(int s=-1;s<=1;s+=2)
            {
                bool north = s>0;
                House(-37.95f,-31,s,Style.Mansard,2,0x9e9183,0x384244);
                House(-29.3f,-19.8f,s,north?Style.Stucco:Style.Mansard,2,0xab9e8e,0x593934);
                House(-18.6f,-11.65f,s,Style.Mansard,3,north?0x826052:0x978d7d,0x344344);
                House(north?-11:-10.52f,north?1:.1f,s,north?Style.Mansard:Style.Stucco,2,north?0x91786c:0xb2a390,north?0x304947:0x55534a);
                if (north) House(1,11,s,Style.Mansard,2,0xab9e88,0x334646,true);
                else if(Rooms.IsLoft)House(1,7,s,Style.Mansard,2,0x908071,0x304a4b);
                else House(1,11,s,Style.Mansard,2,0x908071,0x304a4b,true);
                House(11.64f,18.82f,s,north?Style.Stucco:Style.Mansard,2,north?0x855e51:0x8e968d,0x593c36);
                House(19.8f,29.3f,s,north?Style.Mansard:Style.Stucco,2,north?0x777f83:0x967660,0x37464b);
                House(31,37.95f,s,north?Style.Stucco:Style.Mansard,2,0xb1a18f,0x653e35);
            }
        }

        void House(float start, float end, int side, Style style, int floors, int stucco, int wood, bool occupied=false)
        {
            float x=(start+end)/2, width=end-start;
            Group(occupied ? side==1 ? "Terrasses du marché" : "Au-dessus de Pablo" : "Maisons du quai",
                  x*side,side>0 && x<1?26:6*side,side>0 ? 0 : 180);
            float h=3.6f+floors*3.12f;
            B(0,(3.6f+h)/2,4,width,h-3.6f,8,stucco);
            Solid(0,(3.6f+h)/2,4,width,h-3.6f,8);
            if (ArtPass.Level < 4) B(0,3.71f,-.085f,width,.22f,.22f,ArtPass.Level<2 ? Cream : Iron);
            if (!occupied)
            {
                if(side<0&&x>11)ResidentialEntry(width,wood,stucco);
                else Retail(width,x,side,wood,stucco);
                Solid(0,1.8f,4,width,3.6f,8);
            }
            if (ArtPass.Level > 0)
            {
                Townhouse(width, h, floors, style, stucco, wood);
                return;
            }
            bool modern = style==Style.Modern;
            bool gable = style==Style.Gable;
            int bays = modern ? 3 : RoundToInt(width/3.15f);
            float pitch = width/bays;
            for(int floor=0; floor<floors; floor++)
            {
                float y=3.6f+3.12f*floor;
                if (modern)
                {
                    B(0,y+.17f,-.34f,width-.05f,.34f,.92f,stucco);
                    B(0,y+.058f,-.77f,width-.05f,.072f,.11f,Chalk);
                    Rail(0,y+.352f,-.68f,width-.37f,Ink);
                    if(floor==0)
                        for(int p=-1;p<=1;p+=2) Basket(p*(width/2-.96f),y+1.11f,-.71f,1.04f);
                }
                else if (floor>0)
                {
                    B(0,y,-.064f,width,.14f,.17f,gable ? Cream : Chalk);
                    if(style==Style.Stucco && floor==1)
                    {
                        float l=.25f-width/2,r=-l;
                        Panel(V(l,y-.49f,-.018f),V(l,y-.08f,-.018f),V(r,y-.08f,-.018f),
                              V(r,y-.49f,-.018f),(width-.5f)/.82f,.5f,FinishType.Porcelain);
                    }
                }
                for (int j=0;j<bays;j++)
                {
                    float center=(j+.5f-bays*.5f)*pitch;
                    bool balcony=style!=Style.Modern && !gable && floor==0 && (j%2==0 || bays==2);
                    if (balcony)
                    {
                        B(center,y+.287f,-.347f,2.15f,.13f,.83f,Chalk);
                        Rail(center,y+.352f,-.71f,2,Ink);
                        for(int i=-1;i<=1;i+=2)
                        {
                            B(center+i,y+.869f,-.4f,.04f,.05f,.65f,Ink,Metal);
                            B(center+i,y+1.29f,-.4f,.05f,.054f,.65f,Ink,Metal);
                        }
                        Basket(center,y+1.08f,-.756f,1.17f);
                    }
                    float winH=modern||balcony?2.32f:1.77f;
                    Window(center,y+2.72f-winH,modern?pitch-.39f:gable?1.4f:1.28f,winH,style,wood);
                    if (!balcony && !modern && (j+floor)%4==1)
                        Basket(center,y+.81f,-.246f,1.24f);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                float edge=s*(width*.5f-.154f);
                if (style==Style.Mansard)
                    for(float y=3.63f; y<h-.2f; y+=.34f)
                        B(edge,y+.167f,-.066f,.311f,.321f,.169f,Cream);
                else B(edge, (h+3.6f)/2,-.045f,.227f,h-3.6f,.11f,modern?stucco:Chalk);
            }
            if(style==Style.Mansard || style==Style.Stucco)
            {
                float chimney=width*.33f;
                B(chimney,h+1.36f,3.8f,.86f,3.42f,.58f,0x755141);
                B(chimney,h+3.02f,3.8f,.97f,.16f,.72f,0x948478);
                for(int tube=-1;tube<=1;tube++)Shaft(chimney+tube*.272f,h+3.07f,3.8f,.38f,.105f,.091f,0x784330);
            }
            float drain=width/2-.16f;
            Shaft(drain,3.61f,-.218f,h-3.61f,.054f,.054f,0x74675a,Metal,8);
            for(float y=3.83f;y<h;y+=1.56f)
                Shaft(drain,y,-.218f,.054f,.063f,.063f,Ink,Metal,8);
            B(0,h-.136f,-.103f,width,.205f,.246f,Chalk);
            B(0,h+.01f,-.18f,width,.124f,.422f,Cream);
            if(modern)
            {
                B(0,h+.19f,4,width,.23f,8.73f,Chalk);
                Rail(0,h+.31f,-.18f,width-.24f,Ink);
                B(-1,h+.91f,3.27f,width*.59f,1.4f,3,Cream);
                B(-1,h+1.66f,3.27f,width*.59f+.3f,.15f,3.4f,Chalk);
            }
            else if(gable)
            {
                for(int i=0;i<5;i++)
                {
                    float w=width*(1-.206f*i);
                    B(0,h+i*.64f+.32f,.26f,w,.64f,.58f,stucco);
                    B(0,h+i*.64f+.619f,.223f,w+.15f,.12f,.74f,Chalk);
                }
                Window(0,h+.48f,1.04f,1.33f,Style.Gable,wood);
                Tube(V(0,h+2.89f,.04f),V(0,h+2.89f,-.76f),.063f,.063f,Ink,Metal);
                Shaft(0,h+2.68f,-.71f,.22f,.024f,.024f,Ink,Metal);
            }
            else
            {
                bool slate=style==Style.Mansard;
                int roof=slate ? 0x404750 : 0x7c4435;
                float a=h+.068f,b=h+(slate ? 2.1f : 1.65f),l=-width/2,r=-l,back=slate?1.48f:3.9f;
                Quad(V(l,a,-.24f),V(l,b,back),V(r,b,back),V(r,a,-.24f),roof);
                B(0,b,4.5f,width,.12f,2*(4.5f-back),roof);
                for(int i=1;i<=10;i++)
                {
                    float t=i*.09f,y=Lerp(a,b,t),z=Lerp(-.24f,back,t);
                    B(0,y,z,width,.038f,.053f,Tone(roof,1.14f));
                }
                if(slate)
                    for(int j=-1;j<=1;j++)
                    {
                        float cx=j*width*.313f;
                        B(cx,h+.84f,.79f,1.08f,1.54f,1.47f,Chalk);
                        B(cx,h+1.63f,.714f,1.24f,.147f,1.64f,Iron);
                        B(cx,h+.87f,.021f,.81f,1.27f,.097f,Ink,Gloss);
                        B(cx,h+.87f,-.034f,.056f,1.27f,.03f,Chalk);
                    }
                float chimney=width*.3f;
                B(chimney,h+1.6f,3,.69f,2.88f,1.01f,stucco);
                B(chimney,h+3.09f,3,.82f,.166f,1.12f,Chalk);
                for(int j=-1;j<=1;j+=2) Shaft(chimney+.17f*j,h+3.13f,3,.36f,.13f,.16f,roof);
            }
        }

        // Keep the same eaves, footprint and storeys as the occupied rooms below.
        void Townhouse(float w, float h, int floors, Style style, int wall, int wood)
        {
            int level = ArtPass.Level;
            bool slate = style == Style.Mansard;
            int bays = Max(2, RoundToInt(w / (level < 3 ? 3.15f : level < 5 ? 3.7f : 4.85f)));
            float pitch = w/bays;
            for (int floor=0; floor<floors; ++floor)
            {
                float y = 3.6f + floor*3.12f;
                if (floor>0 && level==1) B(0,y,-.056f,w,.16f,.164f,Cream);
                for (int i=0; i<bays; ++i)
                {
                    float x = (i+.5f-bays*.5f)*pitch;
                    bool balcony = floor==0 && (level==1 ? i%2==0 || bays==2 :
                        level==2 ? i==bays/2 : level==3 && slate && i==1 && bays==3);
                    float height = balcony ? 2.32f : level<3 ? 1.88f : 2.04f;
                    float width = level==1 ? 1.31f : level==2 ? 1.46f : Min(2.14f,pitch*.47f);
                    if (level==5 && !slate && i==0 && floor==1) continue;
                    Window(x,y+2.72f-height,width,height,style,wood);
                    if (!balcony) continue;
                    B(x,y+.28f,-.332f,2.25f,.162f,.8f,level==1?Cream:Iron);
                    if (level==1)
                    {
                        Rail(x,y+.36f,-.68f,2.1f,Ink);
                        if (i==0) Basket(x,y+1.055f,-.73f,1.22f);
                    }
                    else B(x,y+.756f,-.68f,2.1f,.82f,.112f,wood);
                    for (int s=-1; s<=1; s+=2)
                        B(x+s*1.025f,y+(level==1?1.29f:.756f),-.36f,.08f,level==1?.07f:.82f,.66f,Ink);
                }
            }
            if (level==1)
            {
                for (int s=-1; s<=1; s+=2)
                    B(s*(w/2-.15f),(h+3.6f)/2,-.048f,.28f,h-3.6f,.122f,Cream);
                Shaft(w/2-.15f,3.61f,-.159f,h-3.61f,.065f,.065f,Iron,Metal,8);
            }
            int roof = slate ? 0x394352 : level<3 ? 0x754536 : 0x514648;
            if (level<5) B(0,h-.064f,-.115f,w,.19f,.36f,level<3?Cream:Iron);
            float ridge = h+(slate?2.1f:1.65f), back = slate?1.48f:3.9f, r = w/2;
            Quad(V(-r,h,-.24f),V(-r,ridge,back),V(r,ridge,back),V(r,h,-.24f),roof);
            Quad(V(-r,h,0),V(-r,h,-.24f),V(r,h,-.24f),V(r,h,0),roof);
            B(0,(h+ridge)/2,(8+back)/2,w,ridge-h,8-back,roof);
            Tri(V(r,h,-.24f),V(r,ridge,back),V(r,h,back),roof);
            Tri(V(-r,h,back),V(-r,ridge,back),V(-r,h,-.24f),roof);
            if (slate && level<=3)
            {
                int count = level==1 ? bays : level==2 && bays>2 ? 2 : 1;
                for (int i=0; i<count; ++i)
                {
                    float x = (i+.5f-count*.5f)*w/count;
                    B(x,h+.807f,.69f,1.23f,1.624f,1.49f,level<3?wall:Iron);
                    B(x,h+1.61f,.637f,1.38f,.158f,1.66f,Ink);
                    B(x,h+.815f,-.074f,.854f,1.203f,.08f,0x1f2a36);
                    if (level==1) B(x,h+.815f,-.125f,.062f,1.203f,.048f,Cream);
                }
            }
            if (level==5 && !slate) return;
            B(w*.315f,h+1.78f,4.46f,.79f,2.46f,.93f,level<3?wall:roof);
            if (level<3) B(w*.315f,h+3.033f,4.46f,.93f,.142f,1.074f,Iron);
        }

        void Casement(float x, float y, float w, float h, Style style, int wood, int variant)
        {
            int level = ArtPass.Level;
            float mid = y+h*.5f;
            bool lit = variant==0 || (level==1 && variant==1);
            int frame = level==1 && style!=Style.Modern ? Cream : Ink;
            int pane = lit ? (level<3 ? 0xd8a771 : 0xd3985e) : (level<3 ? 0x344752 : 0x1c2937);
            if (level>=4)
            {
                // Bring the glazing almost flush, even against the thicker end wall.
                float depth = style==Style.Modern ? .138f : .027f;
                B(x,mid,-depth/2,w,h,depth,pane,lit?Apartment:Clay);
                return;
            }

            // Heure bleue. Recess the sash within the old depth, except on the thicker modern end wall.
            bool house = level==3 && style!=Style.Modern;
            if (house) B(x,mid,-.023f,w+.18f,h+.17f,.08f,frame);
            else B(x,mid,-.057f,w+.18f,h+.17f,.149f,frame);
            float z = house ? -.075f : -.143f;
            float l=x-w/2, r=x+w/2, top=y+h;
            int bottom = Tone(pane,.64f);
            if (level==3)
            {
                bottom = lit ? 0x815438 : 0x273849;
                pane = lit ? 0xd9a46b : variant switch {
                    1 => 0x576d7e, 2 => 0x788b97, 3 => 0x57717a, _ => 0x687f92
                };
            }

            // The two curtains meet the glass edge to edge, sharing its night emission.
            float cloth = house && lit ? w : 0;
            var a=V(l+cloth*.12f,y,z); var b=V(l+cloth*.16f,top,z);
            var c=V(r-cloth*.23f,top,z); var d=V(r-cloth*.19f,y,z);
            Quad(a,b,c,d,bottom,lit ? Apartment : level==1 ? Gloss : Clay,pane);
            if (cloth>0)
            {
                Quad(V(l,y,z),V(l,top,z),b,a,0x553a30,Apartment,0x946e50);
                Quad(d,c,V(r,top,z),V(r,y,z),0x614133,Apartment,0xa17a59);
            }
            if (house)
            {
                float split = h*.73f;
                B(x,y+split*.5f,-.092f,.074f,split,.068f,frame);
                B(x,y+split,-.093f,w,.064f,.076f,frame);
                B(x,y-.024f,-.094f,w+.16f,.112f,.098f,0xafa193);
                return;
            }
            if (level<=2 || w>2)
                B(x,mid,-.166f,.073f,h,.058f,frame);
            if (level==1) B(x,y+h*.73f,-.17f,w,.059f,.056f,frame);
            if (level<=2 && style!=Style.Modern) B(x,y-.071f,-.131f,w+.34f,.138f,.313f,0xb6a99a);
            if (style==Style.Stucco && level<=2)
                for (int s=-1; s<=1; s+=2)
                    B(x+s*(w/2+.345f),mid,-.064f,.44f,h,.146f,wood);
        }

        void Window(float x,float y,float width,float height,Style style,int wood)
        {
            bool modern=style==Style.Modern, dutch=style==Style.Gable;
            int frame=modern?Ink:dutch?Cream:Chalk;
            int variant = seed.Next(6);
            if (ArtPass.Level > 0)
            {
                Casement(x, y, width, height, style, wood, variant);
                return;
            }
            bool occupied = variant < 2;
            int glass=variant switch {
                0 => 0xd69e65, 1=>0xb89577, 2=>0x263847, _=>0x405967
            };
            float l=x-width/2,r=x+width/2,mid=y+height*.5f;
            B(x,mid,-.054f,width+.17f,height+.097f,.132f,frame);
            Quad(V(l,y,-.123f),V(l,y+height,-.123f),V(r,y+height,-.123f),V(r,y,-.123f),
                 Tone(glass,occupied?.78f:.57f),occupied?Apartment:Gloss,Tone(glass,occupied?1.09f:1.39f));
            if (occupied)
            {
                // Curtains break up the silhouettes visible through the lit windows.
                for(int sign=-1; sign<=1; sign+=2)
                {
                    float edge=sign<0 ? l : r;
                    for(int j=0;j<3;j++)
                    {
                        float fold=width*(variant==1?.064f:.046f);
                        B(edge-sign*fold*(j+.5f),mid,-.132f,fold,height,.012f,
                          Tone(glass,j==1?.54f:.76f),Apartment);
                    }
                }
                B(x,mid+height*.465f,-.137f,width,height*.07f,.014f,Tone(glass,.56f),Apartment);
            }
            int divs=modern ? 3 : 2;
            for(int i=1; i<divs; ++i)
                B(l+width*i/divs,mid,-.147f,.048f,height,.057f,frame);
            B(x,y+height*.73f,-.15f,width,.044f,.054f,frame);
            if(dutch)
            {
                B(x,y+height*.316f,-.15f,width,.035f,.054f,frame);
                B(x,y+height+.121f,-.083f,width+.37f,.127f,.182f,Chalk);
            }
            if(!modern) B(x,y-.054f,-.129f,width+.34f,.106f,.31f,Cream);
            if(style==Style.Stucco)
            {
                for(int sign=-1;sign<=1;sign+=2)
                {
                    float cx=x+(width/2+.36f)*sign;
                    B(cx,mid,-.087f,.475f,height,.126f,wood);
                    for(int j=0;j<11;j++)
                        B(cx,y+height*(j+.72f)/11.5f,-.161f,.37f,.04f,.041f,Tone(wood,1.25f));
                    B(cx,y+.16f,-.17f,.431f,.052f,.025f,Iron,Metal);
                }
            }
            else if(modern && seed.Next(3)==0)
            {
                float drop=height*R(.13f,.65f);
                B(x,y+height-drop/2,-.185f,width,drop,.022f,0xaf9e84);
                B(x,y+height-drop,-.2f,width,.047f,.04f,0x786549);
            }
        }

        void Rail(float x,float y,float z,float w,int rgb)
        {
            B(x,y+.94f,z,w+.048f,.067f,.091f,rgb,Metal);
            B(x,y+.119f,z,w,.036f,.045f,rgb,Metal);
            int n=CeilToInt(w/.147f);
            for(int j=0;j<=n;j++)
            {
                float bar=j==0||j==n||j%9==0 ? .049f : .021f;
                B(x-w/2+w*j/n,y+.47f,z,bar,.94f,bar,rgb,Metal);
            }
        }
    }
}
