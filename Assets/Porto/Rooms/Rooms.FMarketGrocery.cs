using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // Deux meubles fixes. Leurs produits sont du décor, le comptoir garde le catalogue.
        static void Essentials(Transform shop,bool right)
        {
            var aisle=Child(shop,right?"Entretien et maison":"Épicerie et boissons",
                V(right?10.723f:1.277f,0,10.354f),right?90:-90);
            Solid(aisle,V(0,1.169f,-.391f),V(3.73f,2.338f,.782f));
            Lettering(aisle,right?"ENTRETIEN":"BOISSONS",-.893f,2.276f,-.788f,1.24f,.128f,Pearl);
            Lettering(aisle,right?"MAISON":"ÉPICERIE",.893f,2.276f,-.788f,1.07f,.128f,Pearl);

            var distant=Child(aisle,"Vue depuis la rue");
            BuildAisle(aisle,right,true);
            BuildAisle(distant,right,false);
            // Un seul maillage dessiné par mur. Pas de pièces minuscules depuis la rue.
            var lod=aisle.gameObject.AddComponent<LODGroup>();
            lod.SetLODs(new[]{
                new LOD(.176f,new Renderer[]{aisle.GetComponent<MeshRenderer>()}),
                new LOD(0,new Renderer[]{distant.GetComponent<MeshRenderer>()})});
            lod.RecalculateBounds();
        }

        static void BuildAisle(Transform root,bool right,bool close)
        {
            var s=new Shape();
            s.Box(Charcoal,0,1.142f,-.078f,3.622f,2.284f,.154f);
            s.Box(Undercoat,0,.092f,-.414f,3.618f,.184f,.639f);
            s.Box(Charcoal,0,2.269f,-.406f,3.72f,.194f,.749f,close?.014f:0);
            s.Box(Tin,0,2.18f,-.746f,3.69f,.023f,.053f);
            s.Box(Glow|Milk,0,2.166f,-.651f,3.61f,.026f,.041f);
            if(close)
            {
                // Socle en retrait, grilles d’aération et chants de tôle repliés.
                s.Box(Charcoal,0,.123f,-.738f,3.614f,.112f,.014f);
                for(int side=-1;side<=1;side+=2)
                {
                    for(int vent=0;vent<3;vent++)
                        s.Box(IronCast,side*1.226f,.09f+.025f*vent,-.747f,.713f,.011f,.006f);
                    s.Box(Tin,side*1.837f,2.27f,-.654f,.032f,.177f,.251f,.006f);
                    s.Box(Scuff,side*1.813f,2.27f,-.776f,.008f,.168f,.009f);
                }
                s.Box(Tin,0,2.269f,-.778f,.006f,.133f,.007f);
            }
            for(int i=-2;i<=2;i++)
            {
                float x=.893f*i;
                s.Box(Tin,x,1.129f,-.195f,.048f,2.246f,.088f);
                if(i%2!=0)continue;
                s.Box(Charcoal,x,1.148f,-.463f,.059f,2.088f,.576f);
                if(!close)continue;
                s.Box(Tin,x,1.148f,-.755f,.036f,2.088f,.012f);
                // Crémaillères perforées sur les trois montants.
                for(int j=0;j<20;j++)
                    s.Box(Charcoal,x,.296f+.0976f*j,-.762f,.012f,.034f,.004f);
            }
            for(int row=0;row<4;row++)
            {
                float y=.24f+.488f*row;
                s.Box(Undercoat,0,y-.031f,-.444f,3.663f,.062f,.607f);
                s.Box(Scuff,0,y-.008f,-.45f,3.677f,.016f,.61f);
                s.Box(Charcoal,0,y-.038f,-.757f,3.668f,.056f,.029f);
                if(close)
                {
                    s.Box(Tin,0,y-.009f,-.767f,3.663f,.007f,.019f);
                    s.Box(Tin,0,y-.064f,-.766f,3.663f,.005f,.017f);
                    // Fil de retenue en deux travées. Garde les étiquettes visibles.
                    for(int side=-1;side<=1;side+=2)
                    {
                        float center=.893f*side;
                        s.Rod(Scuff,V(center-.87f,y+.042f,-.746f),V(center+.87f,y+.042f,-.746f),.005f,sides:10);
                        for(int clip=-1;clip<=1;clip++)
                        {
                            float cx=center+.864f*clip;
                            s.Box(Tin,cx,y+.022f,-.746f,.015f,.051f,.014f);
                            s.Box(Charcoal,cx,y+.003f,-.749f,.032f,.012f,.022f);
                        }
                    }
                }
                for(int slot=0;slot<4;slot++)
                {
                    float x=.893f*(slot-1.5f);
                    int tint=slot switch {0=>row%2==0?Jade:Deep,1=>row%2==0?Clay:Brass,
                                          2=>row%2==0?Blue:Pine,_=>row%2==0?Clay:Jade};
                    if(close)StockCard(s,x,y,slot,row);
                    s.At(x,y,0);
                    if(!close)DistantGoods(s,right,slot,row,tint);
                    else if(right)HouseholdGoods(s,slot,row,tint);
                    else GroceryGoods(s,slot,row,tint);
                    s.At();
                }
            }
            s.Finish(root);
        }

        // Anneau de révolution ouvert. Les normales s’accordent aux deux raccords
        // de l’épaule, sans faces enfouies dans la bouteille entre deux sections.
        static void ProductRing(Shape s,int color,float x,float z,float y0,float r0,float y1,float r1,
            float slope0=0,float slope1=0,int steps=20)
        {
            float facing=y1>y0?1:-1;
            var n=Vector3.back;
            var a=V(x,y0,z-r0);
            var b=V(x,y1,z-r1);
            var na=facing*(n+Vector3.up*slope0).normalized;
            var nb=facing*(n+Vector3.up*slope1).normalized;
            for(int i=1;i<=steps;i++)
            {
                float angle=i*2*PI/steps;
                n=V(Sin(angle),0,-Cos(angle));
                var c=V(x,y1,z)+n*r1;
                var d=V(x,y0,z)+n*r0;
                var nc=facing*(n+Vector3.up*slope1).normalized;
                var nd=facing*(n+Vector3.up*slope0).normalized;
                s.SmoothPanel(color,a,b,c,d,na,nb,nc,nd);
                a=d;b=c;na=nd;nb=nc;
            }
        }

        static void StockCard(Shape s,float x,float y,int slot,int row)
        {
            // Papier dans le profilé métallique. Codes graphiques, sans tarif fictif.
            x-=.217f;y-=.036f;
            s.Box(Pearl,x,y,-.774f,.136f,.046f,.005f);
            void Mark(int color,float left,float top,float width,float height)
            {
                float l=x+left,b=y+top,r=l+width,t=b+height;
                const float z=-.7785f;
                s.Panel(color,V(l,b,z),V(l,t,z),V(r,t,z),V(r,b,z));
            }
            Mark(Clay,-.068f,-.023f,.018f,.046f);
            Mark(Charcoal,-.043f,.005f,.051f+.004f*slot,.008f);
            Mark(Tin,-.043f,-.007f,.033f+.005f*row,.005f);
            for(int i=0;i<7;i++)
                Mark(Charcoal,.027f+.0053f*i,-.015f,(i+row+slot)%3==0?.0039f:.0019f,.028f);
            s.Box(Tin,x-.125f,y+.017f,-.773f,.028f,.002f,.004f,roll:9);
            s.Box(Undercoat,x+.218f,y-.01f,-.773f,.063f,.003f,.004f,roll:-5);
        }

        // À distance, reprendre l’alignement, les teintes et les hauteurs des familles.
        static void DistantGoods(Shape s,bool right,int slot,int row,int tint)
        {
            int count=right ? (slot==2?1:slot==0||slot==3&&row==3?3:2) : slot==3?3:4;
            float pitch=.78f/count;
            for(int i=0;i<count;i++)
            {
                if(!right&&slot==0&&row==1&&i==2)continue;
                float x=(i-(count-1)*.5f)*pitch;
                float h=right ? (slot==3&&row<3?.21f:.35f) : slot==2&&i>=(row==3?0:3-row/2)?.18f:.35f;
                int body=right ? (slot==0||slot==1&&row<2?Milk:tint) :
                    slot switch{0=>row>1?Pine:Bottle,1=>Milk,2=>Tin,_=>tint};
                float w=pitch*.91f;
                s.Box(body,x,h/2,-.49f,w,h,.306f);
                s.Box(body==tint?Milk:tint,x,h*.56f,-.646f,w*.9f,.105f,.009f);
            }
        }
    }
}
