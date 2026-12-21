using System;
using System.Globalization;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        static readonly Color shopBlack=C(0x0a0a0a), shopCard=C(0x141414), shopTile=C(0x1b1b1b),
            shopWhite=C(0xf2f2f2), shopGrey=C(0x8a8a8a), shopLine=C(0xffffff,.08f);
        static readonly string[][] shopSections={
            new[]{"Tout","Rangement","Assises","Éclairage"},
            new[]{"Tout","Décoration","Éclairage","Loisirs"},
            new[]{"Tout","Pots","Ensembles","Supports"}
        };
        static readonly int[] shopGroups={1,1,2,3,1, 1,2,3,1,3, 1,1,2,2,3};
        readonly int[] shopResults=new int[World.DecorStart];
        string shopQuery="";
        int shopSection,shopFeature;

        void ResetMarket()
        {
            Array.Clear(basket,0,basket.Length);
            shopQuery="";
            shopSection=0;
            shopFeature=shopIndex*World.DecorStart;
            delivering=false;
        }

        static string ShopCount(int count)=>count+(count>1?" articles":" article");

        bool ShopButton(string label,Rect r,bool selected=false,bool enabled=true,int size=14,bool plain=false)
        {
            bool over=enabled&&r.Contains(Event.current.mousePosition);
            if(!plain||over||selected)ButtonSurface(r,selected,over,enabled,false);
            var ink=!enabled?shopGrey:selected?shopBlack:plain&&!over?shopGrey:shopWhite;
            Mid(label,r.x,r.y,r.width,r.height,size,ink);
            if(!enabled||!Hit(r))return false;
            Sound(0);
            return true;
        }

        void ShopHeader(float x,float y)
        {
            string title=shopIndex==0?"F-Market":shopIndex==1?"Décorative":"Les Serres";
            if(shopIndex==0)MarketLogo(x+39,y+37,29);
            Text(title,x+(shopIndex==0?76:40),y+22,150,61,22,shopWhite,2);
            Text(shopIndex==0?"Meubles et essentiels":shopIndex==1?"Objets de décoration":"Pots et supports",x+194,y+23,182,60,13,shopGrey);
            float left=x+393,top=y+33;
            Block(left,top,290,38,shopCard,7);
            GUI.SetNextControlName("Recherche boutique");
            shopQuery=GUI.TextField(R(left+35,top,218,38),shopQuery,24,entry);
            bool editing=GUI.GetNameOfFocusedControl()=="Recherche boutique";
            Border(left,top,290,38,editing?shopGrey:shopLine,7);
            Border(left+12,top+11,12,12,shopGrey,6,1.8f);
            Tilt(45,new Vector2(left+25,top+24),()=>Block(left+21,top+23,8,2,shopGrey,1));
            if(shopQuery.Length==0)
            {
                if(!editing)Text("Chercher un article",left+35,top,212,38,14,shopGrey);
            }
            else if(ShopButton("×",R(left+255,top+3,32,32),size:21,plain:true))
            {
                shopQuery="";
                GUI.FocusControl("Recherche boutique");
            }
            Right("ESPÈCES",x+945,y+22,102,61,13,shopGrey);
            Right(me.cash+" $",x+1055,y+22,136,61,20,shopWhite,2);
            if(ShopButton("×",R(x+1211,y+35,34,34),size:24,plain:true))Back();
        }

        void ShopRail(float x,float y,int first)
        {
            string[] sections=shopSections[shopIndex];
            for(int i=0;i<sections.Length;i++)
            {
                int n=0;
                for(int k=first;k<first+World.DecorStart;k++)
                    if(i==0||shopGroups[k]==i)n++;
                float top=y+97+40*i;
                bool current=i==shopSection;
                Rect r=R(x+20,top,150,40);
                if(current)Block(x+20,top+11,3,18,shopWhite,1);
                var ink=current||r.Contains(Event.current.mousePosition)?shopWhite:shopGrey;
                Text(sections[i],x+38,top,107,40,15,ink,1);
                Right(n.ToString(),x+143,top,12,40,13,ink);
                if(Hit(r)){shopSection=i;Sound(0);}
            }
            int used=me.looseGrams>0?1:0;
            foreach(var item in world.items)
                if(item.holder==identity&&item.slot>=0)used+=item.Width;
            Kicker("Inventaire",x+38,y+298,118,shopGrey);
            Text((world.Capacity-used)+" / "+world.Capacity+" libres",x+38,y+318,116,28,13,shopWhite,1);
            Block(x+38,y+352,114,3,shopLine,1);
            if(used>0)Block(x+38,y+352,114f*used/world.Capacity,3,shopGrey,1);
            Kicker("Horaires",x+38,y+586,115,shopGrey);
            Text("7 h - 22 h",x+38,y+603,120,26,13,shopWhite,1);
            Text(world.ShopOpen?"Ouvert":"Dernier achat",x+38,y+626,122,21,13,shopGrey);
        }

        void ChangeBasketItem(int k,int delta)
        {
            if(CheckoutBusy||basket[k]+delta<0)return;
            if(delta>0)
            {
                int count=0;
                foreach(int qty in basket)count+=qty;
                if(count>=128){Notice("Limite de mobilier atteinte",true);return;}
            }
            shopFeature=k;
            basket[k]+=delta;
        }

        void ShopRemove(int k,Rect bounds)
        {
            Event e=Event.current;
            if(e.type!=EventType.MouseDown||e.button!=1||!bounds.Contains(e.mousePosition))return;
            e.Use();
            if(!CheckoutBusy&&basket[k]>0){ChangeBasketItem(k,-1);Sound(0);}
        }

        void ShopQuantity(int k,float x,float y)
        {
            bool on=!CheckoutBusy;
            int n=basket[k];
            if(n==0)
            {
                if(ShopButton("Ajouter",R(x,y,78,36),enabled:on,size:13))ChangeBasketItem(k,1);
                return;
            }
            Block(x,y,78,36,shopLine,5);
            if(ShopButton("-",R(x,y,26,36),enabled:on,size:18,plain:true))ChangeBasketItem(k,-1);
            Mid(n.ToString(),x+26,y,26,36,14,shopWhite);
            if(ShopButton("+",R(x+52,y,26,36),enabled:on,size:18,plain:true))ChangeBasketItem(k,1);
        }

        void ShopFeature(int k,float x,float y)
        {
            Block(x,y,770,191,shopCard,7);
            Border(x,y,770,191,shopLine,7);
            ShopRemove(k,R(x,y,770,191));
            ShopPreview(k,x+14,y+12);
            float tx=x+200;
            Kicker(shopSections[shopIndex][shopGroups[k]],tx,y+20,480,shopGrey);
            Text(World.Names[k],tx,y+37,535,38,29,shopWhite,2);
            Text(itemHelp[k],tx,y+75,545,26,15,shopGrey);
            var size=World.Size[k];
            Text($"{size.x:0.##} × {size.y:0.##} × {size.z:0.##} m",tx,y+100,528,23,13,shopGrey);
            Text(World.Cost[k]+" $",tx,y+134,80,36,22,shopWhite,2);
            ShopQuantity(k,tx+84,y+134);
            Text(k==4?"2 cases":"1 case",tx+182,y+134,190,36,13,shopGrey);
        }

        void ShopProduct(int k,float x,float y)
        {
            Rect r=R(x,y,146,299);
            bool over=r.Contains(Event.current.mousePosition);
            Block(x,y,146,299,shopCard,7);
            Border(x,y,146,299,over?shopGrey:shopLine,7);
            Block(x+8,y+8,130,161,shopTile,5);
            ProductImage(k,x+13,y+28,120,120);
            if(basket[k]>0)
            {
                float w=basket[k]>99?32:24;
                Block(x+134-w,y+12,w,23,Color.white,12);
                Mid(basket[k].ToString(),x+134-w,y+12,w,23,13,shopBlack,2);
            }
            Text(World.Names[k],x+10,y+176,126,26,15,shopWhite,2);
            Text(shopSections[shopIndex][shopGroups[k]],x+10,y+201,126,20,12,shopGrey);
            Text(k==4?"2 cases":"1 case",x+10,y+220,126,19,12,shopGrey);
            Text(World.Cost[k]+" $",x+10,y+243,48,36,16,shopWhite,2);
            ShopRemove(k,r);
            ShopQuantity(k,x+60,y+243);
            if(!CheckoutBusy&&Hit(R(x,y,146,240),k+1)){ChangeBasketItem(k,1);Sound(0);}
        }

        void ShopBasket(float x,float y,int first)
        {
            bool busy=CheckoutBusy;
            int count=0,total=0,rows=0;
            Text("Panier",x,y+94,120,36,20,shopWhite,2);
            for(int k=first;k<first+World.DecorStart;k++)
            {
                int n=basket[k];
                if(n==0)continue;
                int price=n*World.Cost[k];
                count+=n;
                total+=price;
                float top=y+136+rows++*55;
                Block(x,top+6,42,42,shopTile,5);
                ProductImage(k,x+3,top+9,36,36);
                Text(World.Names[k],x+50,top+5,111,23,14,shopWhite,2);
                Text(n+" × "+World.Cost[k]+" $",x+50,top+26,111,23,12,shopGrey);
                Right(price+" $",x+162,top+5,58,44,15,shopWhite,2);
                ShopRemove(k,R(x,top,250,55));
                if(ShopButton("-",R(x+222,top+10,28,34),enabled:!busy,size:18,plain:true))
                    ChangeBasketItem(k,-1);
                Block(x,top+54,250,1,shopLine);
            }
            if(count==0)Text("Ton panier est vide.",x,y+135,250,30,14,shopGrey);
            else Right(ShopCount(count),x+122,y+94,128,36,13,shopGrey);
            if(ShopButton("Emporter",R(x,y+431,120,36),!delivering,!busy))delivering=false;
            if(ShopButton("Livrer",R(x+130,y+431,120,36),delivering,!busy))delivering=true;
            Text(delivering?"Retrait au n° 12, près de ta porte":"Ajout direct dans ton inventaire",
                x,y+470,250,31,13,shopGrey);
            Block(x,y+507,250,1,shopLine);
            Text("À payer",x,y+515,115,34,19,shopWhite,2);
            Right(total+" $",x+116,y+515,134,34,21,shopWhite,2);
            bool enough=me.cash>=total;
            Text(enough?"Après achat   "+(me.cash-total)+" $":"Il te manque "+(total-me.cash)+" $",
                x,y+547,250,22,13,enough?shopGrey:C(0xe5484d));
            string pay=busy?"Paiement en cours":count==0?"Payer":"Payer "+total+" $";
            if(ShopButton(pay,R(x,y+575,250,46),true,!busy&&count>0&&enough,17))PayBasket();
            if(count>0&&ShopButton("Vider le panier",R(x,y+626,250,32),enabled:!busy,size:13,plain:true))
                Array.Clear(basket,0,basket.Length);
        }

        void Market()
        {
            float x=X-640,y=Y-360;
            int first=shopIndex*World.DecorStart;
            Event e=Event.current;
            if(e.type==EventType.KeyDown&&e.keyCode==KeyCode.Tab)
            {
                int length=shopSections[shopIndex].Length;
                shopSection=(shopSection+(e.shift?length-1:1))%length;
                GUI.FocusControl(null);
                e.Use();
            }
            Block(0,0,width,height,A(Color.black,.45f));
            Block(x+20,y+22,1240,650,shopBlack,11);
            Block(x+20,y+83,1240,1,shopLine);
            Block(x+169,y+84,1,588,shopLine);
            Block(x+974,y+84,1,588,shopLine);
            ShopHeader(x,y);
            ShopRail(x,y,first);
            int count=0;
            bool visible=false;
            var query=shopQuery.Trim();
            var compare=CultureInfo.InvariantCulture.CompareInfo;
            for(int k=first;k<first+World.DecorStart;k++)
            {
                if(shopSection!=0&&shopGroups[k]!=shopSection)continue;
                if(query.Length>0&&compare.IndexOf(World.Names[k],query,CompareOptions.IgnoreCase|CompareOptions.IgnoreNonSpace)<0)continue;
                shopResults[count++]=k;
                if(k==shopFeature)visible=true;
            }
            if(count>0)
            {
                if(!visible)shopFeature=shopResults[0];
                for(int i=0;!turning&&i<count;i++)
                    if(R(x+186+156*i,y+345,146,299).Contains(e.mousePosition))shopFeature=shopResults[i];
                ShopFeature(shopFeature,x+186,y+104);
                Kicker(shopSection==0?"Tout le rayon":shopSections[shopIndex][shopSection],x+186,y+314,480,shopGrey);
                Right(ShopCount(count),x+791,y+306,165,30,13,shopGrey);
                for(int i=0;i<count;i++)ShopProduct(shopResults[i],x+186+156*i,y+345);
            }
            else
            {
                EndTurn();
                Mid("Aucun article trouvé",x+186,y+299,770,43,20,shopWhite);
                if(ShopButton("Voir tout le rayon",R(x+467,y+360,208,38))){shopQuery="";shopSection=0;}
            }
            ShopBasket(x+992,y,first);
            float left=X-(count>0?342:266);
            Block(left-12,y+679,count>0?700:548,33,A(Color.black,.70f),5);
            void Hint(string key,string label,float span)
            {
                Border(left,y+684,span,23,A(Color.white,.31f),4);
                Mid(key,left,y+684,span,23,12,shopWhite);
                Text(label,left+span+7,y+684,78,23,13,muted);
                left+=span+85;
            }
            if(count>0)Hint("Glisser","tourner",66);
            Hint("Clic","ajouter",43);
            Hint("Clic droit","retirer",89);
            Hint("Tab","rayon",36);
            Hint("Échap","fermer",52);
        }
    }
}
