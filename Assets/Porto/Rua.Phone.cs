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
            float x=X-165,y=Y-320;
            Block(x,y,330,640,A(dark,.95f),18);
            Text(world.Clock,x+19,y+20,175,16,12,amber,1);
            Text(app==0?"Cais do Sol":apps[app],x+19,y+38,250,32,24,milk,2);
            if(CloseButton(x+279,y+21)){Back();return;}

            // Les onglets gardent leur ordre de focus quel que soit le nombre de boutons de l'écran.
            Block(x+1,y+590,328,1,A(milk,.14f));
            float tabWidth=328f/apps.Length;
            for(int i=0;i<apps.Length;i++)
            {
                float tab=x+1+i*tabWidth;
                Rect area=R(tab,y+591,tabWidth,48);
                if(Hit(area)){app=i;Sound(0);}
                if(area.Contains(Event.current.mousePosition))
                    Block(tab+4,y+600,tabWidth-8,30,sheet,2);
                if(i==app)Block(tab+6,y+590,tabWidth-12,3,amber);
                Mid(apps[i],tab,y+591,tabWidth,48,11,i==app?milk:muted,i==app?2:1);
            }

            float left=x+19,top=y+78;
            switch(app)
            {
                case 0: MapApp(left,top);break;
                case 1: Milestones(left,top);break;
                case 2: Inbox(left,top);break;
                case 3: Addresses(left,top);break;
                case 4: Offers(left,top);break;
            }
        }

        void MapApp(float x,float y)
        {
            Block(x,y,292,190,C(0x1f2226),2);
            Color road=A(milk,.22f);
            Vector2 Map(Vector3 p) => world.loft ? new Vector2(x+146+p.x*3.5f,y+90-p.z*2.72f) : new Vector2(x+146+p.x*3.5f,y+115-p.z*3.15f);
            if(world.loft)
            {
                void Area(float west,float east,float bottom,float top,Color ink)
                {
                    Vector2 a=Map(V(west,0,top)),b=Map(V(east,0,bottom));
                    Block(a.x,a.y,b.x-a.x,b.y-a.y,ink);
                }
                Area(-38,38,-6,6,road);
                Area(-38,1,6,26,C(0x292e30));
                Area(-23,-1,-3.35f,20.6f,C(0x344f42));
                Area(-6.9f,-5.1f,-3.35f,20.6f,road);
                Area(-23,-1,3.1f,4.9f,road);
                Area(-11.65f,-7,-14,-6,road);
                Area(-26,1,-22,-14,road);
                Area(-20,-10,-32.8f,-22,A(milk,.12f));
                Area(1,11,6,14,A(milk,.16f));
                Mid("Jardin",x+65,y+48,55,16,11,C(0xcde0d0),1);
                Mid("Rue de la Gare",x+111,y+115,118,16,11,muted,1);
                Mid("Fête",x+222,y+49,53,25,11,muted,0);
            }
            else
            {
            Block(x,y+97,292,2,road);
            Block(x,y+131,292,2,road);
            for(int i=0;i<292;i+=6)Block(x+i,y+115,4,2,road);
            Block(x+48,y+33,102,99,C(0x292e30),4);
            Block(x+65,y+50,78,75,C(0x344f42),4);
            Block(x+124,y+32,2,100,road);
            Block(x+65,y+100,78,2,road);
            Dot(x+106,y+88,7,C(0x548390));
            Mid("Jardin",x+67,y+59,74,16,11,C(0xcde0d0),1);
            Mid("Fête",x+223,y+103,53,25,11,muted,0);
            Mid("Résidentiel",x+210,y+146,74,24,11,muted,0);
            Mid("Blocs",x+1,y+55,48,22,11,muted,0);
            Mid("Villas",x+152,y+46,48,22,11,muted,0);
            }
            Vector2 here=Map(player.position);
            for(int n=1;n<=3;n++)
            {
                bool home=n==1,selected=destination==n;
                string label=home?(world.loft?"Studio 12":"Appartement 12"):n==2?"F-Market":"Décorative";
                Vector3 door=home?HomeTarget:n==2?marketDoor:Street.DecorVendor;
                float pin=Map(door).x,tagTop=y+(home?153:n==2?68:9),tagWidth=home?101:n==2?65:84;
                if(n==2)pin+=18;
                if(world.loft)tagTop=y+(home?145:n==2?40:3);
                if(selected&&world.loft)StationRoute(door,Map,amber,2);
                else if(selected)
                {
                    float end=home?tagTop-2:tagTop+24;
                    Block(Mathf.Min(here.x,pin)-1.5f,here.y-1.5f,Mathf.Abs(here.x-pin)+3,3,amber);
                    Block(pin-1.5f,Mathf.Min(here.y,end),3,Mathf.Abs(here.y-end),amber);
                }
                Block(pin-tagWidth/2,tagTop,tagWidth,22,selected?amber:A(milk,.15f),2);
                Mid(label,pin-tagWidth/2,tagTop,tagWidth,22,11,selected?dark:milk);

                float top=y+231+(n-1)*50;
                int meters=Mathf.CeilToInt(Distance(player.position,door));
                Rect row=R(x,top,211,44);
                Block(x,top+46,292,1,A(milk,.15f));
                if(row.Contains(Event.current.mousePosition))Block(x,top,211,44,sheet,2);
                Text(label,x+12,top,118,44,14,milk,1);
                Right(meters+" m",x+132,top,71,44,14,selected?amber:muted);
                if(Hit(row)){destination=n;Sound(0);}
                float w=selected?71:68;
                if(Button(selected?"Arrêter":"Guider",x+284-w,top+6,w,32,selected,13))
                    destination=selected?0:n;
            }
            foreach(var member in active)
            {
                if(member.id==identity)continue;
                Vector2 friend=Map(world.Person(member.id).pos);
                Dot(friend.x,friend.y,6,dark);
                Dot(friend.x,friend.y,4,coral);
            }
            Dot(here.x,here.y,7,dark);
            Dot(here.x,here.y,4,milk);
            Kicker("GUIDAGE",x,y+203,292,muted);
            Text(destination==0?"Ta position en blanc, tes amis en corail.":"Destination indiquée dans le quartier.",
                 x,y+387,292,18,12,muted);
        }

        void Milestones(float x,float y)
        {
            int current=CurrentStep(),count=0;
            for(int i=0;i<FirstSteps.Length;i++)
            {
                float top=y+39+i*50;
                bool done=StepDone(i),chosen=i==current;
                Block(x,top+46,292,1,A(milk,.15f));
                if(chosen)
                {
                    Block(x,top,292,44,sheet,2);
                    Tilt(15,new Vector2(x+18,top+22),()=>Block(x+16,top+13,4,18,amber));
                }
                else if(done)
                {
                    count++;
                    Vector2 tick=new Vector2(x+16,top+25);
                    Tilt(-48,tick,()=>{
                        Block(tick.x-1,tick.y-5,2,6,mint);
                        Block(tick.x-1,tick.y-1,11,2,mint);
                    });
                }
                else Border(x+14,top+18,8,8,edge,0,1.5f);
                Text(StepLabel(i),x+34,top,246,44,14,done?muted:milk,chosen?2:0);
                if(done)Block(x+34,top+22,TextWidth(StepLabel(i),14),1,muted);
            }
            Kicker("PREMIERS PAS",x,y,218,muted);
            Right(count+"  /  "+FirstSteps.Length,x+220,y,72,14,11,muted);
            Block(x,y+21,292,4,A(milk,.14f));
            if(count>0)Block(x,y+21,292f*count/FirstSteps.Length,4,mint);
            Text("Le dépôt est facultatif pour explorer le quartier.",x,y+345,292,18,12,muted);
        }

        void Inbox(float x,float y)
        {
            int n=0;
            void Message(string from,string body)
            {
                if(n>=4)return;
                float top=y+n++*92;
                Block(x,top+88,292,1,A(milk,.15f));
                FittedName(from,x+12,top+10,268,20,15);
                Text(body,x+12,top+33,268,42,13,muted,0,TextAnchor.UpperLeft);
            }
            if(Delivered!=null)Message("F-Market","Ton colis est à l’entrée du 12.");
            if(world.slept)Message("Les quais","Les boutiques ouvrent à 7 h.");
            if(world.arranged)Message(world.loft?"Studio 12":"Appartement 12","Étagère · E pour ouvrir,\nR pour déplacer.");
            if(world.org!="")Message(world.org,"Tes dépôts sont communs\nà l’organisation.");
            Message("F-Market","Commande en caisse entre 7 h et 22 h.");
            if(world.loft)Message("Studio 12","Au sud du parc, suis GARE.\nEscalier au fond à droite.");
            else Message("Appartement 12","Tes clés débloquent ton logement\nune seule fois.");
        }

        void Addresses(float x,float y)
        {
            Kicker("RÉPERTOIRE LOCAL",x,y,292,muted);
            Block(x,y+96,292,1,A(milk,.15f));
            MarketLogo(x+12,y+43,32);
            Text("F-Market",x+56,y+37,148,22,15,milk,1);
            Text(world.ShopOpen?"Ouvert jusqu’à 22 h":"Ouverture à 7 h",x+56,y+60,148,18,13,world.ShopOpen?mint:muted);
            if(Button("Plan",x+212,y+43,68,32,true,13)){app=0;destination=2;}

            Block(x,y+172,292,1,A(milk,.15f));
            ItemIcon(6,x+14,y+119,30);
            Text("Décorative",x+56,y+113,148,22,15,milk,1);
            Text(world.ShopOpen?"Ouvert jusqu’à 22 h":"Ouverture à 7 h",x+56,y+136,148,18,13,world.ShopOpen?mint:muted);
            if(Button("Plan",x+212,y+119,68,32,true,13)){app=0;destination=3;}

            Kicker("ORGANISATION",x,y+190,292,muted);
            int n=0;
            foreach(var a in active)
            {
                float top=y+214+n++*50;
                Block(x,top+46,292,1,A(milk,.15f));
                Dot(x+16,top+22,4,mint);
                Text("P"+a.id.Substring(6)+(a.id==identity?" · Toi":""),x+30,top,156,44,14,milk,1);
                Right(a.id==world.owner?"Patron":"Membre",x+188,top,92,44,13,muted,0);
            }
        }

        void Offers(float x,float y)
        {
            if(Button("F-Market",x,y,143,38,!decorOffers,14))decorOffers=false;
            if(Button("Décorative",x+149,y,143,38,decorOffers,14))decorOffers=true;
            float top=y+54;
            for(int row=0;row<World.DecorStart;row++,top+=74)
            {
                int i=row+(decorOffers?World.DecorStart:0);
                Block(x,top+70,292,1,A(milk,.15f));
                ItemIcon(i,x+12,top+14,40);
                Text(World.Names[i],x+64,top,148,68,14,milk,1);
                Right(World.Cost[i]+" $",x+212,top,68,68,15,mint,2);
            }
            if(Button(world.ShopOpen?"Guider vers la boutique":"Guider · Ouverture à 7 h",x,top+6,292,40,true,14)){destination=decorOffers?3:2;app=0;}
        }
    }
}
