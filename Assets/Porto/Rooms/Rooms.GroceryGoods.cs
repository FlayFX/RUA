using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // D113. Le maillage et le matériau restent ceux du meuble d’épicerie.
        // Les quatre colonnes se lisent de gauche à droite, côté allée (-Z).
        static void GroceryGoods(Shape s,int slot,int row,int tint)
        {
            int flavor=row switch {0=>Clay,1=>Jade,2=>Brass,_=>Blue};
            switch(slot)
            {
                case 0:
                    for(int i=0;i<4;i++)
                    {
                        float x=(i-1.5f)*.194f;
                        float h=row switch {0=>.386f,1=>.318f,2=>.344f,_=>.368f};
                        int glass=row switch {0=>Bottle,1=>0x85583B,2=>Pine,_=>Deep};
                        // La rangée du fond reprend la silhouette, sans étiquette cachée.
                        GroceryBottle(s,x,-.336f,h,glass,flavor,true);
                        if(row==1&&i==2)continue;
                        GroceryBottle(s,x,-.606f+.009f*((i+row)%3),h,glass,flavor,false);
                    }
                    break;
                case 1:
                    GroceryTray(s,.157f);
                    for(int i=0;i<4;i++)
                        JuiceCarton(s,(i-1.5f)*.193f,-.586f+.012f*((i*2+row)%3),
                            row%2==0?.31f:.263f,flavor,row);
                    break;
                case 2:
                    GroceryTray(s,.216f);
                    for(int i=0;i<4;i++)
                    {
                        float z=-.596f+.01f*((i+row)%3);
                        float x=(i-1.5f)*.193f;
                        int food=row switch {0=>Pine,1=>Clay,2=>Deep,_=>Jade};
                        FoodTin(s,x,0,z,food,row);
                        if(i<(row==3?0:3-row/2))FoodTin(s,x,.181f,z,food,row);
                    }
                    break;
                default:
                    GroceryTray(s,.194f);
                    for(int i=-1;i<=1;i++)
                        PantryBag(s,i*.257f,-.55f+.008f*i,row switch {0=>.37f,1=>.328f,2=>.389f,_=>.341f},tint,row);
                    break;
            }
        }

        // Carton kraft en réserve, rabats joints par un ruban sur le dessus.
        static void GroceryTray(Shape s,float h)
        {
            s.Box(Sand,0,h/2,-.329f,.753f,h,.204f);
            s.Box(Bone,0,h+.001f,-.329f,.751f,.002f,.041f);
            s.Box(Scuff,0,h+.0025f,-.329f,.75f,.001f,.003f);
            s.Box(Bone,-.197f,h*.54f,-.432f,.216f,.08f,.002f);
        }

        static void GroceryBottle(Shape s,float x,float z,float h,int glass,int color,bool rear)
        {
            float shoulder=h-.133f;
            if(rear)
            {
                s.Disc(glass,x,shoulder*.5f,z,.076f,shoulder,sides:16);
                ProductRing(s,glass,x,z,shoulder,.076f,h-.062f,.029f,0,.4f,16);
                s.Disc(color,x,h-.031f,z,.03f,.062f,sides:16);
                return;
            }
            ProductRing(s,glass,x,z,0,.064f,.014f,.076f,-1,0);
            ProductRing(s,glass,x,z,.014f,.076f,.042f,.076f);
            ProductRing(s,color,x,z,.042f,.076f,.056f,.076f);
            ProductRing(s,Milk,x,z,.056f,.076f,shoulder-.018f,.076f);
            ProductRing(s,glass,x,z,shoulder-.018f,.076f,shoulder,.076f);
            ProductRing(s,glass,x,z,shoulder,.076f,shoulder+.025f,.069f,0,.6f);
            ProductRing(s,glass,x,z,shoulder+.025f,.069f,shoulder+.056f,.037f,.6f,.85f);
            ProductRing(s,glass,x,z,shoulder+.056f,.037f,h-.058f,.026f,.85f,0);
            ProductRing(s,glass,x,z,h-.058f,.026f,h-.03f,.026f);
            s.Disc(Bone,x,h-.031f,z,.031f,.008f,sides:20);
            s.Disc(color,x,h-.0135f,z,.034f,.027f,sides:20);
            HarvestPrint(s,x,(shoulder+.038f)*.5f,z-.076f,.033f,.076f,color);
        }

        static void FoodTin(Shape s,float x,float y,float z,int color,int row)
        {
            const float radius=.083f;
            s.Disc(Tin,x,y+.005f,z,.085f,.01f);
            ProductRing(s,color,x,z,y+.01f,radius,y+.04f,radius,steps:24);
            ProductRing(s,Milk,x,z,y+.04f,radius,y+.135f,radius,steps:24);
            ProductRing(s,color,x,z,y+.135f,radius,y+.167f,radius,steps:24);
            s.Disc(Tin,x,y+.171f,z,.085f,.008f);
            // Bord roulé et opercule embouti.
            ProductRing(s,Chalk,x,z,y+.175f,.085f,y+.181f,.079f,1,1,24);
            ProductRing(s,Zinc,x,z,y+.181f,.079f,y+.175f,.073f,-1,-1,24);
            s.Disc(Scuff,x,y+.175f,z,.065f,.002f);
            HarvestPrint(s,x,y+.084f,z-radius,.037f,radius,row%2==0?Brass:Clay);
        }

        // Motif sans texte, imprimé sur la surface cintrée ou le carton plat.
        // Les bandes étroites suivent le galbe au lieu de flotter devant le produit.
        static void HarvestPrint(Shape s,float x,float y,float z,float r,float radius,int ink)
        {
            Vector3 Spot(float u,float v)
            {
                float dx=u*r;
                float dz=radius==0?0:radius-Sqrt(radius*radius-dx*dx);
                return V(x+dx,y+v*r,z+dz-.0014f);
            }
            int shade=ink switch {Clay=>Rust,Jade=>Pine,Blue=>Deep,_=>Gold};
            if(ink==Blue)
            {
                // Une grappe de six baies, imprimée par bandes sur le flacon.
                for(int tier=0;tier<3;tier++)
                for(int j=0;j<3-tier;j++)
                {
                    float dx=(j-1+tier*.5f)*.615f,dy=.42f-tier*.534f;
                    for(int k=0;k<4;k++)
                    {
                        float a=.07f+k*.74f,b=a+.74f;
                        s.Panel((j+tier)%2==0?ink:shade,
                            Spot(dx-.297f*Cos(a),dy-.296f*Sin(a)),Spot(dx-.297f*Cos(a),dy+.296f*Sin(a)),
                            Spot(dx-.297f*Cos(b),dy+.296f*Sin(b)),Spot(dx-.297f*Cos(b),dy-.296f*Sin(b)));
                    }
                }
            }
            float u=-.982f,v=.19f;
            for(int i=1;ink!=Blue&&i<=8;i++)
            {
                float angle=2.95f-i*.345f;
                float next=Cos(angle),high=Sin(angle);
                float wide=ink==Jade?.76f:1;
                float top=ink==Jade?1.13f:.86f;
                s.Panel(i<4?ink:shade,
                    Spot(u*wide,-v*.86f-.1f),Spot(u*wide,v*top-.1f),
                    Spot(next*wide,high*top-.1f),Spot(next*wide,-high*.86f-.1f));
                u=next;v=high;
            }
            if(ink==Brass)
            {
                // Quartiers, y compris sur les conserves où le motif épouse le cylindre.
                Vector3 Pith(float a,float size)=>Spot(Cos(a)*size,Sin(a)*size*.84f-.1f)+Vector3.back*.0018f;
                for(int k=0;k<7;k++)
                {
                    float a=k*2*PI/7;
                    s.Panel(Milk,Pith(a-.17f,.114f),Pith(a+.17f,.114f),
                        Pith(a+.037f,.80f),Pith(a-.037f,.80f));
                }
            }
            s.Panel(Pine,Spot(0,.81f),Spot(.24f,1.14f),Spot(.74f,1.2f),Spot(.5f,.9f));
        }

        static void JuiceCarton(Shape s,float x,float z,float h,int color,int row)
        {
            const float w=.085f,d=.09f;
            s.Box(Milk,x,h*.5f,z,2*w,h,2*d,.004f);
            float peak=h+.071f;
            for(int side=-1;side<=1;side+=2)
            {
                // Les pans se rabattent sur les soufflets latéraux et se rejoignent au pincement.
                float u=w*side,v=z+d*side;
                s.Panel(Milk,V(x+u,h-.004f,v),V(x+u,peak,z+.003f*side),
                    V(x-u,peak,z+.003f*side),V(x-u,h-.004f,v));
                s.Panel(Bone,V(x+u,h-.004f,v),V(x+u,h-.004f,z-d*side),
                    V(x+u,peak,z-.003f*side),V(x+u,peak,z+.003f*side));
            }
            s.Box(color,x,peak+.009f,z,.171f,.021f,.008f);
            var cap=V(x+.03f,h+.0315f,z-.046f);
            var axis=V(0,.78f,-.625f);
            s.Rod(Chalk,cap-.004f*axis,cap+.007f*axis,.032f,sides:16);
            s.Rod(Pearl,cap+.006f*axis,cap+.024f*axis,.028f,sides:16);

            float front=z-d;
            float left=h*(row%2==0?.375f:.265f),right=h*.313f;
            s.Panel(color,V(x-w,.014f,front-.001f),V(x-w,left,front-.001f),
                V(x+w,right,front-.001f),V(x+w,.014f,front-.001f));
            s.Panel(color,V(x-w-.001f,.014f,z+d),V(x-w-.001f,left,z+d),
                V(x-w-.001f,left,front),V(x-w-.001f,.014f,front));
            s.Panel(color,V(x+w+.001f,.014f,front),V(x+w+.001f,right,front),
                V(x+w+.001f,right,z+d),V(x+w+.001f,.014f,z+d));
            HarvestPrint(s,x,.57f*h,front,.059f,0,color);
            s.Box(color,x,h*.887f,front-.001f,.118f,.012f,.002f);
            s.Box(Pearl,x-.04f,h*.14f,front-.002f,.049f,.009f,.002f);
        }

        static void PantryBag(Shape s,float x,float z,float h,int color,int row)
        {
            const float w=.111f,d=.092f;
            float shoulder=h*.68f,fold=h-.026f;
            int paper=row%2==0?Sand:Bone;
            s.Box(paper,x,shoulder*.5f,z,w*2,shoulder,d*2,.007f);
            for(int side=-1;side<=1;side+=2)
            {
                float u=w*side,v=z+d*side;
                // Épaulement et soufflet rentré du sac en papier.
                var a=V(x+u,shoulder-.007f,v);
                var b=V(x+.102f*side,fold,z+.009f*side);
                var c=V(x+u,shoulder-.007f,z-d*side);
                var e=V(x+.102f*side,fold,z-.009f*side);
                var seam=V(x+.064f*side,fold,z);
                var mid=V(x+u,shoulder-.007f,z);
                s.Panel(paper,a,b,V(x-.102f*side,fold,z+.009f*side),V(x-u,shoulder-.007f,v));
                s.Panel(Scuff,a,mid,seam,b);
                s.Panel(Scuff,mid,c,e,seam);
            }
            s.Box(paper,x,h-.013f,z,.214f,.026f,.023f,.004f);
            s.Box(color,x,h-.026f,z-.013f,.039f,.038f,.005f);
            // Bande imprimée et petit épi. Le papier clair reste apparent sur les côtés.
            float front=z-d;
            s.Box(color,x,h*.34f,front-.001f,.159f,.514f*h,.002f);
            s.Box(Milk,x,h*.537f,front-.003f,.104f,.011f,.002f);
            s.Box(Milk,x,h*.302f,front-.003f,.006f,.287f*h,.002f);
            for(int k=0;k<3;k++)
            for(int side=-1;side<=1;side+=2)
            {
                float y=h*(.202f+.084f*k),u=side*(.04f-.003f*k);
                var a=V(x,y,front-.004f);
                var b=V(x+.2f*u,y+.022f,front-.004f);
                var c=V(x+u,y+.036f,front-.004f);
                var e=V(x+.83f*u,y+.013f,front-.004f);
                if(side==1)s.Panel(Milk,a,b,c,e);
                else s.Panel(Bone,a,e,c,b);
            }
        }
    }
}
