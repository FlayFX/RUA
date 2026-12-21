using UnityEngine;
using static UnityEngine.Mathf;
using Lot=Porto.CityPlan.Lot;
using Kind=Porto.CityPlan.Kind;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        enum Facing { Lime, Granite, Brick, Tile, Plank, Zinc, Block }
        enum Crown { Hip, Gable, Terrace, Pitch }
        enum Bay { Shutter, Ironwork, Deck, Ribbon, French }
        readonly struct HomePalette
        {
            internal readonly Facing skin;
            internal readonly Crown roof;
            internal readonly Bay bay;
            internal readonly int wall,paint,stone,cover,columns;
            internal HomePalette(Facing skin,Crown roof,Bay bay,int wall,int paint,int stone,int cover,int columns)
            {
                this.skin=skin;this.roof=roof;this.bay=bay;this.wall=wall;this.paint=paint;
                this.stone=stone;this.cover=cover;this.columns=columns;
            }
        }

        // L'adresse, et non un tirage au sort ou l'ordre des lots, détermine la maison.
        static HomePalette HouseAt(string name)=>name switch
        {
            "Les Tilleuls"=>new(Facing.Lime,Crown.Hip,Bay.Shutter,0xf0c785,0x107872,0xffeccc,0x435366,3),
            "Le Clairon"=>new(Facing.Tile,Crown.Pitch,Bay.Ironwork,0x387e95,0x174258,0xffedd2,0xa45239,4),
            "Cité des Forges"=>new(Facing.Brick,Crown.Terrace,Bay.Deck,0xbd5940,0x2f4a55,0xe3c39c,0x3b5156,3),
            "Les Forges B"=>new(Facing.Zinc,Crown.Terrace,Bay.Ribbon,0x447486,0xed9b3b,0xd7d2c3,0x263943,5),
            "Les Forges C"=>new(Facing.Block,Crown.Terrace,Bay.Deck,0xc7aa84,0xad4433,0xf8dbaf,0x725142,6),
            "Hôtel des Bains"=>new(Facing.Lime,Crown.Terrace,Bay.French,0xffd898,0x21636a,0xffedca,0x347379,5),
            "Les Pêcheurs"=>new(Facing.Plank,Crown.Gable,Bay.Shutter,0x4c9c9e,0x1b4350,0xffefd7,0x344353,3),
            "Les Pins"=>new(Facing.Lime,Crown.Gable,Bay.French,0xffe5bf,0x9d3531,0xefc19a,0x964933,4),
            "La Verrière"=>new(Facing.Block,Crown.Terrace,Bay.Ribbon,0x3b565d,0xdaa455,0xf4d4ae,0x24404a,4),
            "Belvédère"=>new(Facing.Block,Crown.Hip,Bay.Deck,0xf3c98e,0x205568,0xffe7bf,0x2c384c,5),
            "Les Roches"=>new(Facing.Granite,Crown.Pitch,Bay.Shutter,0xb49b7c,0x18685c,0xedd6af,0x485467,4),
            "La Passerelle"=>new(Facing.Plank,Crown.Terrace,Bay.Deck,0xb86f45,0x21414f,0xf3dec4,0x415266,3),
            "Le Moulin"=>new(Facing.Brick,Crown.Gable,Bay.Ironwork,0xc4774d,0x364660,0xf4ddad,0x425167,3),
            "Le Saule"=>new(Facing.Lime,Crown.Hip,Bay.French,0x9abfa5,0x225655,0xffefd4,0xb85f41,4),
            "Les Marées"=>new(Facing.Tile,Crown.Pitch,Bay.Shutter,0x276399,0x163957,0xfff0d4,0xaa4a30,3),
            "Les Alizés"=>new(Facing.Lime,Crown.Gable,Bay.Shutter,0xef9a74,0x16636e,0xffe1a4,0x44546a,3),
            "La Longère"=>new(Facing.Granite,Crown.Pitch,Bay.French,0xa59886,0xbc4638,0xf5dfbd,0x394253,5),
            "Les Acacias"=>new(Facing.Plank,Crown.Gable,Bay.Ribbon,0xe6b247,0x285264,0xffeed6,0x425060,3),
            "Les Arcades"=>new(Facing.Lime,Crown.Hip,Bay.Ironwork,0xe0ab7e,0x99372a,0xfce8bb,0xb85f3c,4),
            "L’Écluse"=>new(Facing.Brick,Crown.Pitch,Bay.Ribbon,0x98513f,0x207275,0xffe4ac,0x4c6472,3),
            "Les Toits noirs"=>new(Facing.Plank,Crown.Hip,Bay.Shutter,0xd6e0cc,0x2e576b,0xf9f6df,0x25313c,4),
            "Les Toits rouges"=>new(Facing.Lime,Crown.Pitch,Bay.French,0xecc382,0x244e5e,0xffe1be,0xc75433,4),
            _=>new(Facing.Lime,Crown.Pitch,Bay.French,0xd0c0ad,0x345b64,0xe8d3b3,0x444959,3)
        };

        // Une texture de quatre mètres par adresse, partagée sur les quatre murs.
        Material HouseFinish(HomePalette h)
        {
            const int side=256;
            var tex=owner.Own(new Texture2D(side,side,TextureFormat.RGBA32,true){
                name="Façade · "+h.skin,filterMode=FilterMode.Trilinear,anisoLevel=4
            });
            var pixels=new Color32[side*side];
            Color baseColor=ArtPass.Paint(h.wall),joint=ArtPass.Paint(h.stone);
            float Noise(int x,int y)
            {
                uint hash=unchecked((uint)(x*173+y*1999+h.wall)*2654435761u);
                hash^=hash>>16;
                return (hash&255)/255f-.5f;
            }
            for(int y=0;y<side;y++)
            for(int x=0;x<side;x++)
            {
                float v=1+.095f*Noise(x,y);
                float seam=0;
                switch(h.skin)
                {
                    case Facing.Tile:
                        float a=(x%16-7.5f)/8,b=(y%16-7.5f)/8;
                        float r=a*a+b*b;
                        seam=x%16==0||y%16==0?.5f:r<.076f||Abs(a*b)>.47f?.94f:
                            Abs(Abs(a)+Abs(b)-.64f)<.11f?.8f:.12f;
                        break;
                    case Facing.Plank:
                        v+=.091f*Noise(x/32,y)+.126f*Noise(0,y/16);
                        v*=y%16==0?.62f:y%16==1?1.13f:1;
                        break;
                    case Facing.Zinc:
                        v+=.062f*Noise(x/2,y/32);
                        v*=(x%16) switch{0=>.68f,1=>.83f,2=>1.22f,_=>1};
                        break;
                    case Facing.Lime:
                        v+=.049f*Noise(x/8,y/8)+.022f*Noise(x/2,y/32);
                        break;
                    default:
                        int width=h.skin==Facing.Brick?16:h.skin==Facing.Granite?32:64;
                        int height=width/2,row=y/height;
                        int dx=(x+(row%2)*height)%side;
                        bool stone=h.skin==Facing.Granite;
                        v+=Noise(dx/width,row)*(stone?.31f:.19f);
                        if(stone)v+=.15f*Noise(x/2,y/2);
                        if(y%height==0||dx%width==0){seam=stone?.65f:.42f;v*=stone?.72f:1;}
                        else if(y%height==1||dx%width==width-1)v*=.83f;
                        break;
                }
                Color c=Color.Lerp(baseColor,joint,seam)*v;c.a=1;pixels[x+side*y]=c;
            }
            tex.SetPixels32(pixels);tex.Apply(true,true);
            var mat=owner.Own(new Material(Surface(FinishType.Lime)){name=tex.name});
            mat.SetTexture("_BaseMap",tex);
            if(h.skin==Facing.Tile||h.skin==Facing.Zinc)mat.SetFloat("_Smoothness",.49f);
            return mat;
        }

        void HouseDoor(Lot lot,HomePalette h)
        {
            bool modern=h.bay==Bay.Deck||h.bay==Bay.Ribbon;
            B(0,1.8f,lot.d/2,lot.w,3.6f,lot.d,h.stone);
            B(0,1.39f,-.08f,1.9f,2.78f,.21f,h.stone);
            B(0,1.306f,-.19f,1.55f,2.612f,.096f,h.paint);
            B(0,2.91f,-.144f,2.18f,.21f,.33f,h.stone);
            B(0,.061f,-.35f,1.96f,.122f,.69f,0x958974);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*.37f;
                B(x,modern?1.404f:2.172f,-.245f,.595f,modern?2.12f:.508f,.046f,0x324754,Gloss);
                if(!modern)
                {
                    B(x,1.016f,-.251f,.582f,1.558f,.044f,Tone(h.paint,1.23f));
                    B(x,1.016f,-.28f,.478f,1.465f,.025f,Tone(h.paint,.92f));
                }
                Shaft(.13f*s,.96f,-.325f,modern?.64f:.21f,.021f,.021f,Brass,Metal);
                B(.13f*s,1.025f,-.282f,.044f,.044f,.1f,Brass,Metal);
            }
            if(lot.kind==Kind.Maison)
            {
                B(0,2.798f,-.376f,2.03f,.084f,.81f,h.paint,Metal);
                B(0,2.729f,-.534f,.392f,.06f,.172f,0xffd3a1,Glow);
                if(h.bay==Bay.Ironwork)
                {
                    // Imposte cintrée, au-dessus de la porte.
                    for(int i=0;i<16;i++)
                    {
                        Vector3 Point(int j)=>V(Cos(j*PI/16)*.85f,3.017f+Sin(j*PI/16)*.459f,-.133f);
                        Tri(V(0,3.017f,-.133f),Point(i+1),Point(i),h.paint);
                        Tube(Point(i),Point(i+1),.057f,.057f,h.stone,Clay,6,false);
                    }
                }
            }
        }

        void HouseWall(Lot lot,HomePalette h,Material cladding,int face,float span,float eave,int id)
        {
            float edge=span*.5f;
            bool main=face==0,block=lot.kind==Kind.Bloc;
            Panel(V(-edge,0,-.012f),V(-edge,eave,-.012f),V(edge,eave,-.012f),V(edge,0,-.012f),
                  span/4,eave/4,FinishType.Lime);
            float baseH=block?.66f:h.skin==Facing.Granite?.29f:.47f;
            B(0,baseH/2,-.043f,span,baseH,.106f,Tone(h.stone,.65f));
            B(0,baseH,-.057f,span,.075f,.143f,h.stone);
            if(h.bay==Bay.Ribbon||h.bay==Bay.Deck)
            {
                for(int k=2;k<lot.floors;k++)
                    B(0,.52f+3.09f*k,-.055f,span,.193f,.133f,h.stone);
            }
            else if(h.skin!=Facing.Granite)
            {
                for(int s=-1;s<=1;s+=2)
                    B(s*(edge-.136f),eave/2,-.042f,.259f,eave,.093f,h.stone);
            }

            float available=span-(main&&block?2.87f:.66f);
            int count=face%2==1?Max(2,FloorToInt(available/3.82f)):h.columns;
            for(int floor=0;floor<lot.floors;floor++)
            {
                bool door=main&&floor==0;
                // Réserver le passage au milieu et les boîtes aux lettres des immeubles.
                float clear=block?2.63f:lot.kind==Kind.Villa?1.87f:1.38f;
                int perSide=Max(1,FloorToInt((available/2-clear)/2.41f));
                int bays=door?perSide*2:count;
                float pitch=door?(available/2-clear)/perSide:available/count;
                for(int i=0;i<bays;i++)
                {
                    float u=door?(i<perSide?-1:1)*(clear+(i%perSide+.5f)*pitch):(i+.5f-bays*.5f)*pitch;
                    int variant=(id+floor*7+i*3+face*5)%11;
                    bool deck=main&&floor>0&&h.bay==Bay.Deck;
                    bool french=main&&floor>0&&(h.bay==Bay.Ironwork||h.bay==Bay.French);
                    bool ribbon=h.bay==Bay.Ribbon;
                    float w=Min(pitch-.63f,ribbon?pitch*.82f:deck?2.15f:french?1.57f:1.29f);
                    float height=ribbon?1.52f:deck||french?2.204f:1.765f;
                    float y=(floor==0?2.74f:6.017f+(floor-1)*3.09f)-height;
                    Casement(u,y,w,height,Style.Mansard,h.paint,variant);
                    WindowLife(u,y,w,height,11*(cityWindowIndex++)+variant,false);
                    B(u,y+height+.108f,-.092f,w+.34f,.128f,.212f,ribbon?h.paint:h.stone);
                    if(ribbon)
                    {
                        B(u,y+height*.72f,-.173f,w,.045f,.048f,h.paint,Metal);
                        B(u,y-.155f,-.093f,w+.34f,.112f,.198f,h.paint,Metal);
                    }
                    if(deck)
                    {
                        Balcony(u,y,w+.39f,h.paint);
                        if((floor+i)%2==0)B(u,y+.419f,-.698f,w+.414f,.65f,.035f,h.paint,Metal);
                    }
                    else if(french)
                    {
                        if(h.bay==Bay.Ironwork&&floor==1)Balcony(u,y,w+.42f,h.paint);
                        else Rail(u,y,-.287f,w+.174f,h.paint);
                    }
                    else if(h.bay==Bay.Shutter&&pitch>w+1.28f)
                    {
                        for(int side=-1;side<=1;side+=2)
                        {
                            float x=u+side*(w/2+.343f);
                            B(x,y+height/2,-.097f,.449f,height,.125f,h.paint);
                            B(x,y+height/2,-.165f,.326f,height-.18f,.029f,Tone(h.paint,1.21f));
                            for(int j=0;j<2;j++)B(x,y+.27f+1.22f*j,-.193f,.41f,.055f,.033f,Iron,Metal);
                        }
                    }
                    if(main&&floor==0&&!block&&i==0&&h.bay!=Bay.Ribbon)
                        Basket(u,y-.098f,-.226f,Min(1.13f,w));
                }
            }
            float drain=edge-.125f;
            Tube(V(drain,.094f,-.149f),V(drain,eave,-.149f),.055f,.055f,Iron,Metal,10);
            // Le mur texturé possède son sous-maillage. Ne pas teinter les vitrages ni les ferrures.
            Flush();
            var renderer=group.GetComponent<MeshRenderer>();
            var mats=renderer.sharedMaterials;
            for(int i=0;i<mats.Length;i++)
                if(mats[i]==Surface(FinishType.Lime))mats[i]=cladding;
            renderer.sharedMaterials=mats;
        }

        void HouseRoof(Lot lot,HomePalette h,float baseY)
        {
            float w=lot.w,d=lot.d,y=baseY+.086f;
            int roof=h.cover;
            if(h.roof==Crown.Terrace)
            {
                B(0,y,d/2,w+.24f,.14f,d+.28f,roof,Metal);
                float depth=lot.kind==Kind.Bloc?.57f:.29f;
                for(int s=-1;s<=1;s+=2)
                {
                    float z=s<0?0:d;
                    B(0,y+depth/2,z,w,depth,.16f,h.stone);
                    B(s*(w/2-.08f),y+depth/2,d/2,.16f,depth,d,h.stone);
                    B(0,y+depth,z,w+.11f,.079f,.285f,h.paint,Metal);
                }
                if(lot.kind==Kind.Villa)
                {
                    float x=(h.bay==Bay.Ribbon?1:-1)*w*.166f;
                    B(x,y+.891f,d*.46f,w*.417f,1.756f,3.095f,h.paint);
                    B(x,y+1.073f,d*.46f-1.561f,w*.392f,1.167f,.108f,0x365266,Gloss);
                    B(x,y+1.813f,d*.46f,w*.47f,.165f,3.8f,h.stone);
                    for(int i=-2;i<=2;i++)
                        B(x+i*w*.076f,y+1.073f,d*.46f-1.627f,.071f,1.221f,.065f,h.paint,Metal);
                }
                return;
            }

            float edge=w*.5f+.19f;
            var a=V(-edge,y,-.21f);var b=V(edge,y,-.21f);
            var c=V(edge,y,d+.21f);var q=V(-edge,y,d+.21f);
            float top=y+Min(3.28f,h.roof==Crown.Gable?w*.235f:d*(h.roof==Crown.Pitch?.302f:.225f));
            Vector3 l,r;
            if(h.roof==Crown.Gable)
            {
                l=V(0,top,-.21f);r=V(0,top,d+.21f);
                Quad(a,q,r,l,roof);Quad(l,r,c,b,roof);
                Tri(a,l,b,h.wall);Tri(c,r,q,h.wall);
                Tube(a,l,.107f,.107f,h.paint);Tube(l,b,.107f,.107f,h.paint);
                B(0,y+.224f,-.238f,w+.37f,.151f,.138f,h.paint);
                B(0,(top+y)*.5f,-.24f,.162f,top-y,.141f,h.paint);
                for(int s=-1;s<=1;s+=2)
                {
                    var start=V(s*.043f,y+.233f,-.268f);
                    Tube(start,V(s*w*.263f,Lerp(y,top,.47f),-.268f),.069f,.069f,h.paint,Clay,8);
                    Tube(s<0?a:b,s<0?q:c,.075f,.075f,Iron,Metal);
                }
            }
            else
            {
                float inset=h.roof==Crown.Hip?Min(2.6f,w*.22f):0;
                l=V(-edge+inset,top,d/2);r=V(edge-inset,top,d/2);
                Quad(a,l,r,b,roof);Quad(c,r,l,q,roof);
                int side=h.roof==Crown.Hip?roof:h.wall;
                Tri(a,q,l,side);Tri(b,r,c,side);
                Tube(a,b,.075f,.075f,Iron,Metal);Tube(c,q,.075f,.075f,Iron,Metal);
                foreach(var corner in new[]{a,q,b,c})
                    Tube(corner,corner.x<0?l:r,.081f,.081f,Tone(roof,1.19f),Clay,10);
            }
            Tube(l,r,.11f,.11f,Tone(roof,1.27f),Clay,12);
            // Souche de cheminée sur le faîte. Le toit descend jusqu’à la dalle de corniche.
            var chimney=Vector3.Lerp(l,r,h.bay==Bay.Shutter?.28f:.73f);
            B(chimney.x,top+.098f,chimney.z,.67f,1.206f,.54f,Tone(h.wall,.81f));
            B(chimney.x,top+.713f,chimney.z,.794f,.117f,.671f,h.stone);
            Shaft(chimney.x,top+.771f,chimney.z,.33f,.137f,.102f,0xb56846,Clay,12);
        }
    }
}
