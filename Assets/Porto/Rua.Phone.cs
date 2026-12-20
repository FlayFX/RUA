using System;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        int app, destination;
        static readonly string[] apps={"Plan","Quêtes","Messages","Contacts","Catalogue"};
        static readonly Vector3 marketDoor=V(6,0,6);

        void Phone()
        {
            float x=X-253, y=Y-382;
            Block(x+5,y+9,506,764,A(Color.black,.36f),46);
            Block(x,y,506,764,C(0x07171a),46);
            Block(x+8,y+8,490,748,pane,40);
            Text(world.Clock,x+39,y+11,100,47,17,milk,2);
            Block(x+201,y+20,104,23,C(0x08171a),13);
            for(int i=0;i<4;i++) Block(x+394+6*i,y+40-4*i,4,5+4*i,milk,1);
            Block(x+432,y+29,32,15,milk,4);Block(x+434,y+31,28,11,dark,3);
            Block(x+436,y+33,22,7,mint,2);
            Text(app==0?"Cais do Sol":apps[app],x+33,y+63,377,61,34,milk,2);
            if(Button("×",x+423,y+65,48,46,false,24))Back();
            switch(app)
            {
                case 0: MapApp(x+27,y+143);break;
                case 1: Milestones(x+27,y+143);break;
                case 2: Inbox(x+27,y+143);break;
                case 3: Addresses(x+27,y+143);break;
                case 4: Offers(x+27,y+143);break;
            }
            Block(x+12,y+635,482,2,sheet);
            for(int i=0;i<5;i++)
            {
                float left=x+24+i*92;
                if(Hit(R(left,y+643,91,82))){app=i;Sound(0);}
                Color c=i==app?yellow:muted;
                if(i==app)Block(left+6,y+646,79,74,dark,14);
                AppIcon(i,left+45,y+673,c);
                Mid(apps[i],left,y+691,91,27,14,c);
            }
            Block(x+186,y+737,134,4,milk,2);
        }
        static void AppIcon(int type,float x,float y,Color c)
        {
            switch(type)
            {
                case 0:
                    Tilt(45,new Vector2(x,y+4),()=>Block(x-7,y-3,14,14,c,2));Dot(x,y-3,10,c);Dot(x,y-3,4,dark);break;
                case 1:
                    for(int i=-1;i<=1;i++){Dot(x-10,y+i*8,2.5f,c);Block(x-4,y+i*8-1.5f,16,3,c,2);}break;
                case 2:
                    Block(x-13,y-10,26,18,c,6);Block(x-9,y+5,6,7,c,2);
                    for(int i=-1;i<=1;i++)Dot(x+i*6,y-1,1.6f,dark);break;
                case 3:
                    Dot(x,y-6,6,c);Block(x-11,y+2,22,9,c,6);break;
                case 4:
                    Dot(x,y-6,7,c);Dot(x,y-6,4,dark);Block(x-11,y-5,22,16,c,3);
                    Block(x-5,y,10,3,dark,1);break;
            }
        }
        void Pin(float x,float y,string title,Color color)
        {
            Block(x-70,y-20,140,40,color,10);
            Mid(title,x-69,y-21,138,40,16,dark);
        }
        void MapApp(float x,float y)
        {
            Block(x,y,452,236,C(0x0a4950),18);
            float cx=x+226,cy=y+116;
            Block(x+21,y+11,410,214,C(0x4b776b),15);
            Block(x+21,cy-43,410,86,C(0x96b3a6));
            Block(x+21,cy-28,410,56,C(0x325356));
            for(int i=0;i<16;i++)Block(x+30+i*25,cy-1,13,2,muted);
            for(int i=-2;i<=2;i++)Block(cx-9,cy+i*10-4,18,6,milk);
            for(int i=0;i<6;i++)
            {
                Block(x+36+i*65,y+25,56,42,C(0x395d5b),6);
                Block(x+36+i*65,y+166,56,42,C(0x395d5b),6);
            }
            Pin(cx+30,y+44,"F-Market",mint);
            Pin(cx-30,y+190,"Appartement 12",yellow);
            Vector2 Map(Vector3 p) => new Vector2(cx+Mathf.Clamp(p.x,-39,39)*5.08f,cy-p.z*6.15f);
            if(destination!=0)
            {
                var start=Map(player.position);
                var via=Map(V(0,0,0));
                var end=Map(destination==1?DoorPoint:marketDoor);
                void Path(Vector2 p,Vector2 q)
                {
                    Vector2 delta=q-p;
                    for(float j=0;j<delta.magnitude;j+=8)
                    {
                        var pt=p+delta.normalized*j;
                        Dot(pt.x,pt.y,2.3f,milk);
                    }
                }
                if(Mathf.Sign(player.position.z)==(destination==1?-1:1))Path(start,end);
                else {Path(start,via);Path(via,end);}
            }
            foreach(var member in active)
            {
                if(member.id==identity)continue;
                var pin=Map(world.Person(member.id).pos);
                Dot(pin.x,pin.y,6,dark);Dot(pin.x,pin.y,4,coral);
            }
            var dot=Map(player.position);
            Tilt(player.eulerAngles.y,dot,()=>Block(dot.x-2.5f,dot.y-18,5,16,milk,2));
            Dot(dot.x,dot.y,10,milk);Dot(dot.x,dot.y,7,C(0x369dc6));
            Text("GUIDAGE",x+6,y+255,300,30,14,muted,1);
            for(int n=1;n<=2;n++)
            {
                bool home=n==1;
                string label=home?"Appartement 12":"F-Market";
                int meters=Mathf.CeilToInt(Distance(player.position,home?DoorPoint:marketDoor));
                float top=y+295+(n-1)*64;
                if(Button(label+"    /    "+meters+" m",x,top,302,54,false,17))destination=n;
                if(Button(destination==n?"Arrêter":"Guider",x+314,top,138,54,destination==n,17))destination=destination==n?0:n;
            }
            Mid(destination==0?"Ta position en bleu, tes amis en corail.":"Destination indiquée dans le quartier.",x,y+433,452,40,16,muted);
        }
        void Milestones(float x,float y)
        {
            string[] captions={"Ouvrir la porte du 12","Créer l’organisation","Acheter un meuble","Aménager la pièce libre","Déposer des espèces","Dormir dans le lit"};
            bool[] done={world.unlocked,world.org!="",world.bought,world.arranged,world.deposited,world.slept};
            int count=0;
            for(int i=0;i<done.Length;i++)
            {
                if(done[i])count++;
                float top=y+57+i*61;
                Block(x,top,452,54,dark,12);
                Dot(x+27,top+27,12,done[i]?mint:sheet);
                if(done[i])Dot(x+27,top+27,5,dark);
                Text(captions[i],x+57,top+1,374,49,18,done[i]?mint:milk,1);
            }
            Text("PREMIERS PAS",x+5,y,211,34,16,yellow,1);
            Right(count+" / 6",x+296,y,153,34,17,milk);
            Block(x+6,y+37,440,5,sheet,2);
            if(count>0)Block(x+6,y+37,440*count/6f,5,mint,2);
            Mid("Le dépôt est facultatif pour explorer le quartier.",x,y+431,452,39,16,muted);
        }
        void Inbox(float x,float y)
        {
            int n=0;
            void Message(string from,string body)
            {
                if(n>=4)return;
                float top=y+n++*112;
                Block(x,top,452,102,dark,14);
                Text(from,x+20,top+10,406,33,16,mint,1);
                Text(body,x+20,top+41,410,46,17,milk);
            }
            if(Delivered!=null) Message("F-Market","Ton colis est à l’entrée du 12.");
            if(world.slept)Message("Les quais","Les boutiques ouvrent à 7 h.");
            if(world.arranged)Message("Appartement 12","Vise un meuble et utilise F pour le reprendre.");
            if(world.org!="")Message(world.org,"Tes dépôts sont communs à l’organisation.");
            Message("F-Market","Commande en caisse entre 7 h et 22 h.");
            Message("Appartement 12","Tes clés débloquent ton logement une seule fois.");
        }
        void Addresses(float x,float y)
        {
            Text("RÉPERTOIRE LOCAL",x+6,y,430,36,14,muted,1);
            Block(x,y+50,452,117,dark,14);
            MarketLogo(x+14,y+64,43);
            Text("F-Market",x+65,y+58,225,50,22,milk,1);
            Text(world.ShopOpen?"Ouvert jusqu’à 22 h":"Ouverture à 7 h",x+21,y+103,278,43,16,mint,1);
            if(Button("Plan",x+319,y+83,111,48,true,17)){app=0;destination=2;}
            Text("ORGANISATION",x+6,y+194,400,31,14,muted,1);
            int n=0;
            foreach(var a in active)
            {
                float top=y+238+n++*59;
                Block(x,top,452,51,dark,12);Dot(x+25,top+26,5,mint);
                Text("P"+a.id.Substring(6)+(a.id==identity?"   /   Toi":""),x+41,top,216,49,17,milk,1);
                Right(a.id==world.owner?"Patron":"Membre",x+272,top,158,49,16,muted);
            }
        }
        void Offers(float x,float y)
        {
            MarketLogo(x+3,y-2,44);
            Text("F-MARKET",x+54,y,205,42,18,mint,2);
            Right(world.ShopOpen?"Ouvert":"Fermé",x+256,y,190,42,17,world.ShopOpen?mint:coral);
            for(int j=0;j<World.Names.Length;j++)
            {
                float top=y+56+j*70;
                Block(x,top,452,61,dark,12);
                ItemIcon(j,x+12,top+10,39);
                Text(World.Names[j],x+70,top,226,59,18,milk,1);
                Right(World.Cost[j]+" $",x+297,top,131,59,19,yellow);
            }
            if(Button("Guider vers la boutique",x,y+416,452,52,true,18)){destination=2;app=0;}
        }
    }
}
