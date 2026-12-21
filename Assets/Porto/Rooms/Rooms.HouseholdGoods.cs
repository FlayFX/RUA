using UnityEngine;

namespace Porto
{
    public static partial class Rooms
    {
        // Une travée du meuble de droite. Les pièces sortent dans le repère de
        // la tablette courante. Aucune collision ou source de lumière par produit.
        static void HouseholdGoods(Shape s,int slot,int row,int tint)
        {
            switch(slot)
            {
                case 0:
                    if(row<2)
                    {
                        for(int i=-1;i<=1;i++)
                            LaundryJug(s,i*.263f,-.58f+(i==row?.045f:0),row==0?Milk:Deep,row==0?tint:Brass);
                    }
                    else
                    {
                        for(int i=0;i<4;i++)
                            TriggerSpray(s,(i-1.5f)*.198f,-.59f+(i==row?.052f:0),row==2?Jade:Blue);
                    }
                    break;
                case 1:
                    if(row<2)
                    {
                        // Les mandrins visibles distinguent les rouleaux des flacons.
                        for(int i=-1;i<=1;i++)
                        for(int j=0;j<2;j++)
                        {
                            if(row==1&&j==1&&i==1)continue;
                            float x=i*.246f,y=.101f+j*.202f,z=i==0?-.665f:-.627f;
                            s.Rod(row==0?Milk:Pearl,V(x,y,-.311f),V(x,y,z),.101f);
                            s.Rod(Sand,V(x,y,z),V(x,y,z-.004f),.035f);
                            s.Rod(Undercoat,V(x,y,z-.004f),V(x,y,z-.007f),.029f);
                            s.Rod(Charcoal,V(x,y,z-.007f),V(x,y,z-.009f),.022f);
                            s.Rod(row==0?Deep:tint,V(x,y,-.504f),V(x,y,-.432f),.103f);
                        }
                    }
                    else
                    {
                        for(int i=-1;i<=1;i+=2)
                            UtilityPail(s,i*.188f,row==2?Ink:Jade);
                    }
                    break;
                case 2:
                    for(int i=0;i<3;i++)
                        FoldedLinen(s,row,i,tint);
                    break;
                case 3:
                    if(row==3)
                    {
                        for(int i=-1;i<=1;i++)
                            UtensilJar(s,i*.258f,i==0?Clay:Milk);
                    }
                    else
                    {
                        for(int i=-1;i<=1;i+=2)
                            EnamelPot(s,i*.201f,row==1?Milk:tint,row==0?.188f:row==1?.129f:.156f);
                    }
                    break;
            }
        }

        static void LaundryJug(Shape s,float x,float z,int body,int accent)
        {
            // Poignée traversante. Le bouchon doseur est décentré sur le col.
            s.Box(body,x,.111f,z,.224f,.222f,.155f,.031f);
            s.Box(body,x-.045f,.243f,z,.129f,.141f,.14f,.035f);
            s.Rod(body,V(x-.01f,.286f,z),V(x+.089f,.27f,z),.021f);
            s.Rod(body,V(x+.089f,.27f,z),V(x+.083f,.198f,z),.021f);
            s.Oval(body,x+.089f,.27f,z,.021f,.021f,.021f,steps:12);
            s.Disc(accent,x-.046f,.313f,z,.05f,.019f);
            s.Disc(accent,x-.046f,.347f,z,.042f,.05f,.047f);
            s.Disc(body,x-.046f,.362f,z,.047f,.006f);
            s.Box(accent,x,.115f,z-.078f,.16f,.116f,.005f);
            s.Rod(Milk,V(x-.032f,.124f,z-.08f),V(x-.032f,.124f,z-.084f),.031f);
            s.Box(body,x+.036f,.137f,z-.082f,.056f,.008f,.003f);
            s.Box(body,x+.029f,.121f,z-.082f,.042f,.005f,.003f);
            s.Box(Ink,x,.079f,z-.082f,.125f,.008f,.003f);
        }

        static void TriggerSpray(Shape s,float x,float z,int accent)
        {
            // Étiquette au nu du bidon. Un seul profil continu évite les bandes
            // intermittentes sur le flanc et l’épaule trop anguleuse.
            ProductRing(s,Milk,x,z,0,.057f,.012f,.067f,-1,-.28f);
            ProductRing(s,Milk,x,z,.012f,.067f,.039f,.069f,-.28f,.05f);
            ProductRing(s,accent,x,z,.039f,.069f,.128f,.0645f,.05f,.05f);
            ProductRing(s,Pearl,x,z,.128f,.0645f,.144f,.0637f,.05f,.05f);
            ProductRing(s,Milk,x,z,.144f,.0637f,.192f,.061f,.05f,.12f);
            ProductRing(s,Milk,x,z,.192f,.061f,.217f,.052f,.12f,.7f);
            ProductRing(s,Milk,x,z,.217f,.052f,.25f,.029f,.7f,.27f);
            ProductRing(s,Milk,x,z,.25f,.029f,.309f,.024f,.27f,0);
            s.Disc(accent,x,.311f,z,.034f,.026f,sides:16);
            // Motif de goutte, directement sur la partie colorée.
            var center=V(x,.08f,z-.0688f);
            s.Panel(Pearl,center+V(-.016f,0,.0018f),center+V(0,.033f,.0017f),
                center+V(.016f,0,.0018f),center+V(0,-.016f,-.001f));
            // Bec, levier incliné et buse contrastée.
            s.Box(Milk,x-.004f,.35f,z,.145f,.06f,.053f,.013f);
            s.Box(accent,x+.015f,.369f,z,.119f,.032f,.055f,.01f);
            s.Box(accent,x-.078f,.351f,z,.028f,.039f,.042f);
            s.Box(accent,x-.057f,.299f,z,.015f,.067f,.02f,roll:-20);
        }

        static void UtilityPail(Shape s,float x,int body)
        {
            const float z=-.474f;
            s.Disc(body,x,.122f,z,.117f,.244f,.151f);
            s.Disc(Tin,x,.244f,z,.155f,.012f);
            s.Disc(Charcoal,x,.251f,z,.144f,.004f);
            // Deux bords emboîtés, anse de fil repliée sur le devant.
            ProductRing(s,body,x,z,.25f,.138f,.323f,.15f,steps:32);
            ProductRing(s,body,x,z,.323f,.15f,.328f,.156f,-.3f,0,32);
            ProductRing(s,body,x,z,.328f,.156f,.334f,.147f,0,3,32);
            ProductRing(s,Charcoal,x,z,.334f,.147f,.314f,.14f,-.8f,0,32);
            ProductRing(s,Ink,x,z,.314f,.14f,.25f,.13f,steps:32);
            for(int side=-1;side<=1;side+=2)
            {
                var joint=V(x+side*.15f,.215f,z);
                var bend=V(x+side*.132f,.11f,z-.106f);
                s.Rod(Tin,V(x+side*.137f,.215f,z),joint,.012f,sides:8);
                s.Rod(Scuff,joint,bend,.004f,sides:8);
                s.Rod(Scuff,bend,V(x+side*.052f,.087f,z-.154f),.004f,sides:8);
            }
            s.Rod(Milk,V(x-.056f,.087f,z-.154f),V(x+.056f,.087f,z-.154f),.013f);
        }

        static void FoldedLinen(Shape s,int row,int layer,int tint)
        {
            // Les deux épaisseurs s’écrasent au pli. Décaler les ourlets et
            // la profondeur évite une tranche parfaitement droite sur toute la pile.
            int cloth=Canvas|(layer==1?Milk:tint);
            int hem=layer==1?tint:Bone;
            float x=(layer-1)*(row%2==0?.014f:-.019f);
            float y=layer*.121f,z=-.466f+((row+layer)%3)*.013f;
            float width=(row==3?.536f:.682f)-layer*.014f;
            s.Box(cloth,x,y+.031f,z,width,.062f,.452f,.029f);
            s.Box(cloth,x+.005f,y+.090f,z+.012f,width-.014f,.062f,.45f,.028f);
            s.Box(hem,x+.005f,y+.091f,z-.213f,width-.066f,.013f,.005f);
            s.Box(hem,x,y+.031f,z-.226f,width-.07f,.009f,.005f);
            float band=x+(row%2==0?1:-1)*(width*.5f-.104f);
            s.Box(hem,band,y+.12f,z+.012f,.025f,.005f,.408f);
            s.Box(hem,band,y+.087f,z-.216f,.025f,.046f,.004f);
            for(int i=-8;i<=8;i++)
            {
                float u=x+i*width*.048f,front=z-.2165f;
                s.Panel(cloth,V(u-.006f,y+.087f,front),V(u-.005f,y+.095f,front),
                    V(u+.004f,y+.095f,front),V(u+.003f,y+.087f,front));
            }
        }

        static void EnamelPot(Shape s,float x,int body,float height)
        {
            const float z=-.502f;
            float lip=.024f+height;
            s.Disc(Tin,x,.012f,z,.117f,.024f,.139f);
            s.Disc(body,x,.024f+height*.5f,z,.139f,height,.143f);
            s.Disc(body==Milk?Clay:Bone,x,lip-.046f,z,.143f,.012f);
            s.Disc(Tin,x,lip,z,.149f,.014f);
            s.Disc(body,x,lip+.023f,z,.144f,.032f,.112f);
            s.Disc(Ink,x,lip+.046f,z,.023f,.015f);
            s.Disc(Charcoal,x,lip+.063f,z,.034f,.023f,.038f);
            for(int side=-1;side<=1;side+=2)
            {
                float y=lip-.032f;
                var outer=V(x+side*.179f,y,z);
                s.Rod(body,outer-Vector3.forward*.046f,outer+Vector3.forward*.046f,.009f);
                for(int end=-1;end<=1;end+=2)
                {
                    var p=outer+Vector3.forward*(end*.041f);
                    s.Rod(body,V(x+side*.125f,y-.008f,p.z),p,.009f);
                }
            }
        }

        static void UtensilJar(Shape s,float x,int body)
        {
            const float z=-.551f;
            s.Disc(body,x,.092f,z,.082f,.184f,.089f);
            s.Disc(Deep,x,.184f,z,.093f,.011f);
            s.Disc(Charcoal,x,.19f,z,.081f,.004f);
            for(int i=-1;i<=1;i++)
            {
                // Spatule et cuillères en bois de deux tailles dans un pot émaillé.
                int wood=i<0?Walnut:Ash;
                float h=i==0?.355f:i<0?.313f:.33f;
                var tip=V(x+i*.073f,h,z+(i==0?.039f:-.031f));
                s.Rod(wood,V(x+i*.029f,.18f,tip.z),tip,.009f,.013f);
                if(i==0)s.Box(Oak,tip.x,tip.y,tip.z,.073f,.088f,.018f,.008f,yaw:12);
                else s.Oval(wood,tip.x,tip.y,tip.z,.031f,.047f,.013f,roll:-i*16);
            }
        }
    }
}
