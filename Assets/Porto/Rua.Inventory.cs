using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        static readonly string[] itemHelp={
            "Range jusqu’à huit caisses sur quatre niveaux.",
            "Pose-la au sol ou range-la sur une étagère.",
            "Une assise pour meubler le logement.",
            "Une lumière chaude pour la pièce.",
            "Prévois deux cases libres côte à côte.",
            "Un peu de verdure pour le logement.",
            "Un trait de lumière pour les murs sombres.",
            "Une enceinte pour la pièce libre.",
            "Une pièce décorative à poser au sol.",
            "Un coin arcade dans l’appartement."
        };
        static readonly string[] kitNames={"TÊTE","HAUT","BAS","SAC"};
        static readonly int[] kitParts={4,2,3,5};
        Furnishing Picked => moving<0?null:world.items.Find(i=>i.id==moving&&i.slot>=0&&i.holder==identity);
        static readonly Color smoked=C(0x171719,.68f);

        void KitIcon(int i,float x,float y,Color ink)
        {
            if(i==0){Block(x-8,y-6,16,10,ink,6);Block(x-10,y+1,20,3,ink,1);}
            if(i==1)
            {
                Block(x-7,y-7,14,16,ink,2);
                Block(x-11,y-6,22,7,ink,2);
                Dot(x,y-7,3,A(dark,.95f));Block(x,y-4,1,13,dark);
            }
            if(i==2){Block(x-7,y-7,14,6,ink,2);Block(x-7,y-3,6,12,ink);Block(x+1,y-3,6,12,ink);}
            if(i==3){Border(x-4,y-9,8,9,ink,2,2);Block(x-8,y-5,16,14,ink,3);Block(x-5,y+1,10,1,dark);}
        }
        void Kit(float x,float y,Furnishing held)
        {
            for(int i=0;i<4;i++)
            {
                float row=y+i*61;
                bool active=Wardrobe.Label(me.look,kitParts[i])!="Aucun";
                var ink=active?milk:edge;
                Block(x,row,49,51,smoked,4);
                KitIcon(i,x+24,row+19,ink);
                Mid(kitNames[i],x,row+31,49,16,11,ink,1);
            }
            x+=58;
            Block(x,y,185,234,smoked,5);
            Text("Sur moi",x+10,y+4,159,23,13,milk,2);
            DrawPortrait(x+9,y+24,167,164);
            Mid(Wardrobe.Label(me.look,2),x+4,y+189,177,19,12,milk,1);
            Mid(Wardrobe.Label(me.look,3),x+4,y+207,177,18,12,muted);
            Mid("EN MAIN",x+192,y+158,55,21,11,muted,1);
            Block(x+195,y+184,49,50,smoked,4);
            if(held!=null)ItemIcon(held.kind,x+206,y+195,27);
            else Mid("—",x+195,y+184,49,50,16,edge);
        }
        void ItemSheet(float x,float y,Furnishing item)
        {
            Block(x,y,406,234,smoked,5);
            x+=15;
            if(item==null)
            {
                Text("Mains libres",x,y+11,340,29,22,milk,2);
                Text("Choisis un objet pour voir sa fiche.",x,y+43,380,23,14,muted);
                for(int i=0;i<3;i++)Border(x+i*56,y+94,48,48,A(milk,.12f),4);
                Block(x,y+163,376,1,A(milk,.14f));
                Text("Les achats du quartier arrivent ici.",x,y+179,370,32,13,muted);
                return;
            }
            int k=item.kind;
            Text(World.Names[k],x,y+9,250,29,22,milk,2);
            Text(k<World.DecorStart?"F-Market":"Décorative",x,y+36,234,20,13,muted);
            Block(x+260,y+13,116,23,milk,3);
            Mid(k<World.DecorStart?"MOBILIER":"DÉCORATION",x+260,y+13,116,23,12,dark,2);
            Text(itemHelp[k],x,y+56,380,26,13,milk);
            Block(x,y+93,56,56,sheet,4);
            ItemIcon(k,x+9,y+102,38);
            Text("Dimensions",x+71,y+95,288,23,13,muted);
            var size=World.Size[k];
            Text(string.Format("{0:0.##} × {1:0.##} × {2:0.##} m",size.x,size.y,size.z),x+71,y+117,288,25,16,milk,2);
            Block(x,y+163,376,1,A(milk,.14f));
            Text("Valeur",x,y+173,101,18,12,muted);
            Text(World.Cost[k]+" $",x,y+191,100,31,22,milk,2);
            Text("Place",x+119,y+173,100,18,12,muted);
            Text(item.Width==2?"2 cases":"1 case",x+119,y+192,94,28,15,milk,1);
            if(Picked==item&&Button("Aménager",x+230,y+178,146,37,true,14,Home(player.position)&&me.Allows(Member.Furniture)))
                StartPlace(item);
        }
        void Bag()
        {
            bool paired=page==Page.Rack;
            float x=X-(paired?580:380),y=Y-284;
            DisplayType("INVENTAIRE",X-580,y-60,215,51,32,milk);
            string location=Home(player.position)?(world.loft?"Studio 12":"Appartement 12"):world.loft&&Station.Inside(player.position)?"Gare routière":Shop(player.position)?"Boutique":"Centre-ville";
            Text(location+"  ·  Jour "+world.day+"  ·  "+world.Clock,X-366,y-48,655,39,14,muted,1);
            Block(x,y,760,568,C(0x0b0b0e,.61f),7);
            x+=18;
            var held=world.At(identity,selection);
            var pick=Picked;
            if(pick==null)moving=-1;
            Kit(x,y+18,held);
            Furnishing target=pick??held;
            for(int i=0;i<36;i++)
            {
                float left=x+i%9*50, top=y+(i<9?501:303+(i/9-1)*50);
                if(pick==null&&R(left,top,45,45).Contains(Event.current.mousePosition))
                    target=world.At(identity,i)??held;
                Slot(i,left,top,45,true);
            }
            ItemSheet(x+318,y+18,target);
            int occupied=0,worth=0;
            foreach(var item in world.items)
                if(item.slot>=0&&item.holder==identity){occupied+=item.Width;worth+=World.Cost[item.kind];}
            Text("Sac",x,y+272,41,22,16,milk,2);
            Text("27 cases   ·   "+(Wardrobe.Label(me.look,5)=="Aucun"?"Sans sac équipé":Wardrobe.Label(me.look,5)),x+44,y+272,395,22,13,muted);
            Text("Poches",x,y+471,73,22,16,milk,2);
            Text("1 à 9   ·   La case claire est en main",x+74,y+471,370,22,13,muted);
            x+=462;
            Block(x,y+303,262,243,smoked,4);
            void Total(float top,string label,string value,bool accent=false)
            {
                Text(label,x+15,y+top,234,22,13,muted);
                Text(value,x+15,y+top+21,234,39,accent?26:21,milk,2);
                if(top<450)Block(x+15,y+top+66,232,1,A(milk,.09f));
            }
            Total(314,"Valeur des objets",worth+" $",true);
            Total(392,"Espèces",me.cash+" $");
            Total(470,"Places libres",(36-occupied)+" / 36");
            float hint=X-289;
            MenuHint("Clic",pick==null?"Sélectionner":"Déplacer",ref hint);
            MenuHint("1 - 9","En poche",ref hint);
            MenuHint("Tab","Fermer",ref hint);
            if(EscButton("Fermer",X+163,height-70,140))Back();
        }
        void PocketInput()
        {
            for(int i=0;i<9;i++)
            {
                if(!Key((KeyCode)((int)KeyCode.Alpha1+i)))continue;
                var item=Picked;
                if(item!=null && !Act("move",item.id,i))return;
                moving=-1;selection=i;
                return;
            }
        }
    }
}
