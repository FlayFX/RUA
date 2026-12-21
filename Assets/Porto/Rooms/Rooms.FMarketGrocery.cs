using UnityEngine;

namespace Porto
{
    public static partial class Rooms
    {
        // Les objets vendus restent exposés au fond et dans les baies. Les produits
        // de rayon sont des décors regroupés en un seul maillage par mur.
        static void Essentials(Transform shop,bool right)
        {
            var aisle=Child(shop,right?"Entretien et maison":"Épicerie et boissons",
                V(right?10.723f:1.277f,0,10.354f),right?90:-90);
            var s=new Shape();
            Solid(aisle,V(0,1.169f,-.391f),V(3.73f,2.338f,.782f));
            s.Box(Charcoal,0,1.142f,-.078f,3.622f,2.284f,.154f);
            s.Box(Undercoat,0,.092f,-.414f,3.618f,.184f,.639f);
            s.Box(Charcoal,0,2.281f,-.406f,3.72f,.211f,.749f,.018f);
            s.Box(Tin,0,2.18f,-.746f,3.69f,.023f,.053f);
            s.Box(Glow|Milk,0,2.166f,-.651f,3.61f,.026f,.041f);
            for(int i=-2;i<=2;i++)
            {
                float x=.893f*i;
                s.Box(Tin,x,1.129f,-.195f,.048f,2.246f,.088f);
                if(i%2==0)
                {
                    s.Box(Ink,x,1.148f,-.463f,.059f,2.088f,.576f);
                    s.Box(Tin,x,1.148f,-.755f,.026f,2.088f,.012f);
                }
            }
            Lettering(aisle,right?"ENTRETIEN":"BOISSONS",-.893f,2.289f,-.788f,1.24f,.148f,Pearl);
            Lettering(aisle,right?"MAISON":"ÉPICERIE",.893f,2.289f,-.788f,1.07f,.148f,Pearl);
            for(int row=0;row<4;row++)
            {
                float y=.24f+.488f*row;
                s.Box(Undercoat,0,y-.031f,-.444f,3.663f,.062f,.607f);
                s.Box(Scuff,0,y-.008f,-.45f,3.677f,.016f,.61f);
                s.Box(Charcoal,0,y-.042f,-.757f,3.668f,.061f,.029f);
                for(int slot=0;slot<4;slot++)
                {
                    float x=.893f*(slot-1.5f);
                    int tint=slot switch {0=>row%2==0?Jade:Deep,1=>row%2==0?Clay:Brass,
                                          2=>row%2==0?Blue:Pine,_=>row%2==0?Clay:Jade};
                    s.Box(Pearl,x,y-.042f,-.774f,.19f,.054f,.007f);
                    s.Box(Brass,x-.069f,y-.042f,-.779f,.046f,.049f,.005f);
                    s.Box(Ink,x+.016f,y-.04f,-.779f,.081f,.015f,.005f);
                    s.At(x,y,0);
                    if(right)HouseholdShelf(s,slot,row,tint);
                    else GroceryShelf(s,slot,row,tint);
                    s.At();
                }
            }
            s.Finish(aisle);
        }

        static void GroceryShelf(Shape s,int slot,int row,int tint)
        {
            // Les étiquettes restent grandes à hauteur d'œil. Les produits du fond
            // n'ont ni petite impression ni pièce de fermeture rapportée.
            if(slot==0||slot==1&&row==0)
            {
                for(int i=-2;i<=2;i++)
                {
                    float x=i*.157f;
                    float h=row==0?.282f:.229f;
                    int glass=slot==0?Bottle:0x85583b;
                    s.Disc(glass,x,h/2,-.575f,.066f,h,sides:16);
                    s.Disc(glass,x,h+.022f,-.575f,.066f,.044f,.028f,16);
                    s.Disc(glass,x,h+.074f,-.575f,.028f,.062f,sides:16);
                    s.Disc(tint,x,h+.117f,-.575f,.031f,.026f,sides:16);
                    s.Disc(Milk,x,h*.53f,-.575f,.067f,h*.54f,sides:16);
                    s.Disc(tint,x,h*.29f,-.575f,.068f,.019f,sides:16);
                    s.Box(tint,x,h*.57f,-.643f,.052f,.052f,.006f,roll:45);
                    s.Disc(glass,x,h/2,-.365f,.066f,h,sides:16);
                    s.Disc(glass,x,h+.039f,-.365f,.066f,.078f,.023f,16);
                    s.Disc(tint,x,h+.092f,-.365f,.025f,.028f,sides:16);
                }
            }
            else if(slot==1)
            {
                // Briques à soufflet, pli supérieur et bouchon excentré.
                for(int j=-1;j<=1;j++)
                {
                    float x=j*.256f;
                    s.Box(Milk,x,.153f,-.521f,.213f,.306f,.213f,.008f);
                    s.Box(tint,x,.122f,-.521f,.216f,.171f,.217f);
                    s.Box(Milk,x,.127f,-.632f,.089f,.074f,.009f,roll:12);
                    s.Box(tint,x,.254f,-.632f,.137f,.016f,.008f);
                    for(int k=-1;k<=1;k+=2)
                        s.Box(Milk,x,.348f,-.521f+k*.053f,.214f,.012f,.136f,pitch:38*k);
                    s.Box(tint,x,.403f,-.521f,.211f,.029f,.009f);
                    s.Rod(Pearl,V(x+.045f,.35f,-.574f),V(x+.045f,.369f,-.589f),.03f,sides:16);
                }
            }
            else if(slot==2)
            {
                // Familles de conserves par rang, cartons de transport derrière.
                s.Box(Sand,0,.13f,-.321f,.737f,.26f,.224f);
                for(int j=0;j<4;j++)
                for(int k=0;k<(row==3&&j%2==0?1:2);k++)
                {
                    float x=(j-1.5f)*.194f,y=k*.193f;
                    s.Disc(tint,x,y+.094f,-.567f,.083f,.186f);
                    s.Disc(Tin,x,y+.008f,-.567f,.086f,.016f);
                    s.Disc(Tin,x,y+.185f,-.567f,.086f,.016f);
                    s.Disc(Milk,x,y+.096f,-.567f,.084f,.101f);
                    s.Box(tint,x,y+.102f,-.651f,.072f,.032f,.006f);
                }
            }
            else
            {
                for(int j=-1;j<=1;j++)
                {
                    float x=j*.257f,h=row==1?.322f:.397f;
                    s.Box(tint,x,h/2,-.472f,.231f,h,.354f);
                    s.Box(Sand,x,h-.011f,-.472f,.233f,.022f,.356f);
                    s.Box(Pearl,x,h*.652f,-.652f,.174f,.083f,.012f,roll:-5);
                    s.Box(Brass,x,h*.272f,-.652f,.232f,.032f,.008f);
                    s.Box(Ink,x,h*.657f,-.659f,.106f,.013f,.006f,roll:-5);
                }
            }
        }

        static void HouseholdShelf(Shape s,int slot,int row,int tint)
        {
            if(slot==0)
            {
                for(int i=-1;i<=1;i++)
                {
                    float x=i*.256f;
                    s.Box(Milk,x,.135f,-.505f,.183f,.27f,.241f,.032f);
                    s.Box(Milk,x+.027f,.271f,-.505f,.129f,.091f,.211f,.035f);
                    s.Disc(tint,x+.05f,.338f,-.506f,.044f,.063f,sides:16);
                    s.Box(tint,x,.136f,-.627f,.152f,.114f,.011f);
                    s.Box(Pearl,x,.15f,-.636f,.072f,.03f,.01f,roll:-10);
                    if(row>1)
                    {
                        s.Box(tint,x+.006f,.383f,-.505f,.171f,.049f,.069f,.011f);
                        s.Box(Ink,x-.044f,.346f,-.505f,.021f,.089f,.038f,roll:-21);
                    }
                }
            }
            else if(slot==1)
            {
                // Paires de rouleaux avec mandrins visibles vers l'allée.
                for(int i=-1;i<=1;i++)
                for(int k=0;k<2;k++)
                {
                    float x=i*.229f,y=.106f+k*.212f;
                    s.Rod(k==1?Milk:Bone,V(x,y,-.302f),V(x,y,-.643f),.106f,sides:20);
                    s.Rod(Undercoat,V(x,y,-.644f),V(x,y,-.648f),.035f,sides:16);
                    s.Rod(Charcoal,V(x,y,-.648f),V(x,y,-.651f),.026f,sides:16);
                }
            }
            else if(slot==2)
            {
                for(int layer=0;layer<3;layer++)
                {
                    float h=.063f+layer*.126f;
                    s.Box(Canvas|(layer==1?Milk:tint),0,h,-.447f,.693f,.126f,.44f,.042f);
                    s.Box(layer==1?tint:Milk,.193f,h,-.668f,.029f,.082f,.006f);
                }
            }
            else
            {
                for(int k=-1;k<=1;k+=2)
                {
                    float x=k*.198f;
                    for(int j=0;j<3;j++)s.Disc(j==1?Milk:tint,x,.09f+j*.077f,-.461f,.089f,.18f,.172f);
                    s.Disc(Milk,x,.337f,-.461f,.173f,.01f);
                    s.Disc(Pine,x,.343f,-.461f,.158f,.004f);
                }
            }
        }
    }
}
