using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        enum Trade { Pastry, Ceramics, Books, Records, Florist, Bar, Club }

        // These street vignettes stay behind the glass and never claim the two
        // playable entrances. Neighbouring displays deliberately have different
        // silhouettes at eye level: counters, vessels, upright books, records.
        static Trade Neighbour(float lot,int side)
        {
            bool north=side>0;
            // The south row is rotated 180 degrees, so its lot coordinate is reversed.
            float east=lot*side;
            if(east>19 && east<30) return north?Trade.Bar:Trade.Club;
            if(east>30 && north) return Trade.Records;
            if(lot<-30) return north?Trade.Books:Trade.Pastry;
            if(lot<-19) return north?Trade.Florist:Trade.Ceramics;
            if(lot<-11) return north?Trade.Ceramics:Trade.Records;
            if(lot<1) return north?Trade.Pastry:Trade.Florist;
            if(lot<19) return north?Trade.Records:Trade.Books;
            if(lot<30) return north?Trade.Books:Trade.Pastry;
            return north?Trade.Florist:Trade.Ceramics;
        }

        void Retail(float width,float lot,int side,int timber,int wall)
        {
            if (side > 0 && lot == Street.DecorFront.x)
            {
                DecorShop(width, wall);
                return;
            }
            var trade=Neighbour(lot,side);
            int frame=trade switch
            {
                Trade.Pastry=>0x234342, Trade.Ceramics=>0x244761, Trade.Records=>0x362b31,
                Trade.Bar=>0x133b36, Trade.Club=>0x221c35, Trade.Florist=>0x355b50, _=>0x59372d
            };
            int awning=trade switch
            {
                Trade.Pastry=>0xbc532d, Trade.Ceramics=>0x246979, Trade.Florist=>0x38735c,
                Trade.Bar=>0x18554c, Trade.Club=>0x372642, Trade.Books=>0x923f35, _=>0x9d5140
            };
            float w=width-.98f, edge=w*.5f;
            if (ArtPass.Level>=2)
            {
                ShopFront(width,wall,trade,frame,awning);
                return;
            }
            B(0,1.8f,5.1f,width,3.6f,5.8f,0x826246);
            B(0,3.186f,1,width,.85f,2.18f,wall);
            B(0,.078f,1,width,.156f,2.18f,Cream);
            Quad(V(-edge,.16f,2.186f),V(-edge,2.76f,2.186f),V(edge,2.76f,2.186f),
                 V(edge,.16f,2.186f),0x8a5f42,Display,0xfadba1);

            // Recessed inner doorway, panelling and warm strips along the soffit.
            B(0,1.27f,2.094f,1.83f,2.36f,.172f,0x795337);
            B(0,1.224f,1.984f,1.551f,2.22f,.113f,0x3d3027);
            B(0,1.278f,1.887f,.064f,2.2f,.058f,Brass,Metal);
            B(0,2.617f,2.064f,w,.044f,.072f,Warm,Glow);
            B(0,2.574f,2.047f,w,.045f,.106f,Soil);
            B(0,2.39f,.046f,w,.089f,.145f,frame,Metal);
            B(0,.277f,.052f,w,.25f,.161f,frame,Metal);
            B(0,.397f,-.045f,w,.03f,.044f,Brass,Metal);
            B(0,.174f,-.047f,w,.044f,.088f,0x372f2a);
            B(0,2.459f,-.036f,w,.024f,.053f,Brass,Metal);
            for(int s=-1;s<=1;s+=2)
            {
                float jamb=s*(width*.5f-.245f);
                B(jamb,1.8f,1.05f,.49f,3.6f,2.15f,wall);
                B(jamb,.24f,-.046f,.497f,.48f,.109f,Cream);
                B(jamb,.485f,-.049f,.49f,.045f,.138f,0xaa9476);
                B(jamb,1.986f,-.091f,.176f,.52f,.144f,Ink,Metal);
                B(jamb,1.982f,-.177f,.114f,.37f,.079f,Warm,Glow);
                B(jamb,2.157f,-.206f,.157f,.034f,.037f,Brass,Metal);
                B(jamb,1.802f,-.206f,.157f,.034f,.037f,Brass,Metal);
                for(int j=0;j<3;j++)
                {
                    float x=Lerp(.694f,edge,j*.5f)*s;
                    B(x,1.503f,.047f,j==1?.056f:.095f,2.576f,.157f,frame,Metal);
                    B(x,2.565f,-.031f,.018f,.242f,.028f,Brass,Metal);
                }
                B(s*.42f,1.113f,1.909f,.625f,1.58f,.052f,0x735039,Display);
                B(s*.42f,1.113f,1.878f,.545f,1.515f,.031f,0x50362d,Display);
                float xMid=s*(edge+.754f)*.5f;
                float span=edge-.984f;
                if(trade==Trade.Bar || trade==Trade.Club)
                    NightDisplay(xMid,span,trade==Trade.Bar);
                else
                {
                    Pendant(xMid+s*.167f,.765f,2.102f);
                    if(span>3.8f) Pendant(xMid-s*.92f,1.092f,2.197f);
                    ShopDisplay(trade,xMid,span,s,timber);
                }
            }
            if(shopGlass)
                Quad(V(-edge,.204f,.051f),V(-edge,2.776f,.051f),V(edge,2.776f,.051f),
                     V(edge,.204f,.051f),Chalk,FinishType.StoreGlass);
            B(.484f,1.146f,-.072f,.043f,.545f,.056f,Brass,Metal);
            for(int s=-1;s<=1;s+=2)
                B(.484f,1.146f+s*.218f,-.012f,.034f,.035f,.146f,Brass,Metal);

            Canopy(w,awning,trade==Trade.Pastry||trade==Trade.Florist);
            if((Abs(lot)<18 && (side>0 || lot<1)) || Abs(lot)>30)
                Medallion(-edge+.68f,trade,frame);
        }

        void ShopFront(float width, int wall, Trade trade, int frame, int awning)
        {
            int level = ArtPass.Level;
            bool music = trade==Trade.Bar || trade==Trade.Club;
            bool fabric = trade==Trade.Pastry || trade==Trade.Florist;
            float w = width-1.12f, edge = w/2;
            // A sealed back and side returns keep the display inside the shop collider.
            B(0,1.8f,4.975f,width,3.6f,6.05f,wall);
            B(0,3.117f,.977f,width,.966f,1.984f,wall);
            B(0,.162f,.975f,width,.324f,1.95f,frame);
            B(0,3.087f,-.046f,w,.917f,.168f,frame);
            if (level<4) B(0,2.524f,.061f,w,.22f,.197f,frame);
            int background = music ? 0x212534 : level==2 ? 0x82644c : 0x514841;
            B(0,1.473f,1.916f,w,2.337f,.092f,background,Display);
            B(0,1.319f,.314f,1.452f,2.638f,.628f,frame);
            B(0,1.37f,-.025f,1.172f,2.083f,.071f,Ink);
            if (level<=3) B(.449f,1.16f,-.091f,.058f,.582f,.099f,Brass);
            for (int side=-1; side<=1; side+=2)
            {
                B(side*(edge+.28f),1.8f,.982f,.56f,3.6f,2.04f,wall);
                float center = side*(edge+.726f)/2, span = edge-.726f;
                if (level<=3) B(side*edge,1.445f,.029f,.173f,2.26f,.184f,frame);
                if (level==2 && !music) Pendant(center,.97f,2.047f);
                if (level==5)
                {
                    B(center,1.479f,.111f,span,2.313f,.206f,music?0x262234:0x283441);
                    continue;
                }
                StillLife(trade,center,span,side,frame);
            }
            if (shopGlass && level<=3)
                Quad(V(-edge,.312f,.046f),V(-edge,2.459f,.046f),
                     V(edge,2.459f,.046f),V(edge,.312f,.046f),Chalk,FinishType.StoreGlass);
            if (!music && (level==2 || fabric && level<5)) Canopy(w,awning,false);
            if (level==2 && fabric) Medallion(-edge+.68f,trade,frame);
        }

        void Pendant(float x,float z,float y)
        {
            Shaft(x,y+.193f,z,2.8f-y-.193f,.012f,.012f,Iron,Clay,6);
            Shaft(x,y+.164f,z,.102f,.056f,.041f,Ink,Metal,8);
            Shaft(x,y,z,.204f,.232f,.044f,Brass,Metal);
            Shaft(x,y-.021f,z,.025f,.238f,.233f,0x8d562c,Metal);
            Shaft(x,y-.028f,z,.011f,.216f,.216f,Warm,Glow);
            Oval(V(x,y-.053f,z),V(.081f,.091f,.081f),Warm,Glow,8);
        }

        void Canopy(float w, int dye, bool striped)
        {
            if (ArtPass.Level>0)
            {
                int panels = striped && ArtPass.Level==1 ? 9 : 1;
                float step = w/panels;
                for (int i=0; i<panels; ++i)
                {
                    float x = -w/2 + i*step;
                    int color = i%2==0 ? dye : 0xbba990;
                    var p=V(x,2.753f,-.932f);
                    var q=V(x,3.219f,0);
                    var dx=Vector3.right*step;
                    Quad(p,q,q+dx,p+dx,color);
                    Quad(q,p,p+dx,q+dx,Tone(color,.79f));
                    B(x+step/2,2.672f,-.92f,step,.172f,.034f,color);
                }
                return;
            }
            int count=2*RoundToInt(w/.86f)+1;
            float a=(w+.128f)/count;
            for(int i=0;i<count;i++)
            {
                int c=striped && i%2==1 ? Chalk : dye;
                float x=(i-count*.5f)*a;
                var p=V(x,2.739f,-1.091f);var q=V(x,3.257f,-.049f);
                Quad(p,q,q+Vector3.right*a,p+Vector3.right*a,c);
                Quad(q,p,p+Vector3.right*a,q+Vector3.right*a,Tone(c,.78f));
                // A scalloped edge, one lobe per panel and a thin stitched hem.
                for(int j=0;j<5;j++)
                {
                    Vector3 Edge(int k) => p+V(a*k*.2f,-.119f-.048f*Sin(k*PI*.2f),0);
                    var l=Edge(j); var r=Edge(j+1);
                    var u=V(l.x,p.y,l.z); var v=V(r.x,p.y,r.z);
                    Quad(l,u,v,r,c);
                    Quad(r,v,u,l,Tone(c,.89f));
                    Quad(l-Vector3.up*.012f,l,r,r-Vector3.up*.012f,Cream);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                float x=w*.487f*s;
                Tube(V(x,2.522f,0),V(x,2.725f,-1.078f),.016f,.019f,Ink,Metal,6);
            }
            Tube(V(-w/2,2.725f,-1.058f),V(w/2,2.725f,-1.058f),.024f,.024f,Iron,Metal,8);
            B(0,3.246f,-.069f,w+.183f,.098f,.21f,Ink,Metal);
        }
    }
}
