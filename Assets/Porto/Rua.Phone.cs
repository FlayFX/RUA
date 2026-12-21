using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        int app, destination, guidePage;
        static readonly string[] apps={"Plan","Quêtes","Messages","Contacts","Catalogue"};
        static readonly Vector3 marketDoor=V(6,0,6);

        void Phone()
        {
            float x=X-165,y=Y-320;
            Block(x,y,330,640,A(dark,.95f),18);
            Text(world.Clock,x+19,y+20,175,16,12,amber,1);
            bool cityMap=world.loft&&app==0;
            Text(app==0?"Cais do Sol":apps[app],x+19,y+38,cityMap?156:250,32,24,milk,2);
            if(cityMap&&Button("Carte  P",x+185,y+21,82,32,false,13)){OpenOverview();return;}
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

        // Les distances ne sont recalculées que pour la page visible, plus
        // le guidage en cours si le joueur feuillette un autre quartier.
        readonly int[] tripMeters=new int[RocksId+1];
        readonly string[] tripLabels=new string[RocksId+1];
        readonly string[] pageLabels=new string[guidePages.Length];
        int FirstGuide=>1+guidePage*3;
        // La dernière page peut être incomplète. Ne jamais y inclure le repère libre.
        int EndGuide=>Mathf.Min(FirstGuide+3,GuideCount+1);
        bool OtherGuide=>destination>0&&(destination==PinId||GuideRow(destination)<FirstGuide||GuideRow(destination)>=EndGuide);
        string GuideTitle(int id)=>id==PinId?"Repère libre":id==RoofId||id==RocksId?guideLots[id].name:
            id==1&&!world.loft?"Appartement 12":guideNames[id];

        string GuideStatus(int id)=>CityPlan.Evening(id)?(world.VenuesOpen?"Ferme à 5 h":"Ouvre à 23 h"):
            CityPlan.Supplier(id)?(world.ShopOpen?"Visite 7 h – 22 h":"Ouvre à 7 h"):
            id==1?"Logement":id==RoofId?"Villa et terrasse":id==RocksId?"Villa classique":
            VisitAddress(id)?"Entrée libre":id>3?"Vue de rue":
            world.ShopOpen?"Ouvert jusqu’à 22 h":"Ouvre à 7 h";

        void MapApp(float x,float y)
        {
            bool paint=Event.current.type==EventType.Repaint;
            if(world.loft)
            {
                if(Button("<",x,y+242,36,32,false,18))
                    guidePage=(guidePage+guidePages.Length-1)%guidePages.Length;
                if(Button(">",x+256,y+242,36,32,false,18))
                    guidePage=(guidePage+1)%guidePages.Length;
                string title=world.DrumTrial&&guidePage==guidePages.Length-1?"Forges et nord":guidePages[guidePage];
                Text(title,x+47,y+242,154,32,15,milk,2);
                if(paint)
                {
                    pageLabels[guidePage]??=(guidePage+1)+" / "+guidePages.Length;
                    Right(pageLabels[guidePage],x+199,y+242,46,32,13,muted);
                }
            }
            else Kicker("GUIDAGE",x,y+251,292,muted);

            int first=FirstGuide;
            if(paint)
            {
                mapFrame=R(x,y,292,232);
                mapScale=world.loft?Mathf.Min(272/(2*CityPlan.X),212/(2*CityPlan.Z)):3.5f;
                mapOrigin=mapFrame.center+(world.loft?Vector2.zero:new Vector2(0,31));
                Block(x,y,mapFrame.width,mapFrame.height,C(0x181a1d),2);
                MapDistrict();
                for(int index=first;index<EndGuide;index++)
                {
                    int id=GuideId(index);
                    int meters=Mathf.CeilToInt(MapGuide(id,destination==id));
                    if(tripMeters[id]==meters&&tripLabels[id]!=null)continue;
                    tripMeters[id]=meters;
                    tripLabels[id]=meters+" m";
                }
                if(OtherGuide)MapGuide(destination,true);
                MapMarkers(true);
            }
            if(world.loft&&Hit(R(x,y,292,232))){OpenOverview();return;}
            for(int index=first;index<EndGuide;index++)
            {
                int id=GuideId(index);
                int i=index-first;
                bool selected=destination==id;
                float top=y+280+i*56;
                Rect row=R(x,top,208,49);
                Block(x,top+52,292,1,A(milk,.15f));
                if(row.Contains(Event.current.mousePosition))Block(x,top,208,49,sheet,2);
                if(paint)
                {
                    MapSymbol(id,new Vector2(x+13,top+24),selected);
                    Text(GuideTitle(id),x+30,top+3,177,21,15,milk,2);
                    Text(GuideStatus(id),x+30,top+25,126,19,12,id>3?muted:id==1||world.ShopOpen?mint:coral);
                    Right(tripLabels[id],x+156,top+25,49,19,13,selected?amber:muted);
                }
                if(Hit(row)){destination=id;Sound(0);}
                if(Button(selected?"Arrêter":"Guider",x+213,top+8,79,32,selected,13))
                    destination=selected?0:id;
            }
            if(OtherGuide)
            {
                Kicker("EN ROUTE",x,y+456,202,amber);
                Text(GuideTitle(destination),x,y+472,204,24,14,milk,2);
                if(Button("Arrêter",x+213,y+460,79,32,true,13))destination=0;
            }
            else Text(destination==0?"Ta position en blanc, tes amis en corail.":"Le tracé suit les rues et les accès.",
                      x,y+459,292,24,12,muted);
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
            if(world.loft)Message("Studio 12","Au sud du parc, suis GARE.\nEscalier extérieur à droite.");
            else Message("Appartement 12","Tes clés débloquent ton logement\nune seule fois.");
        }

        void Addresses(float x,float y)
        {
            Kicker("RÉPERTOIRE LOCAL",x,y,292,muted);
            Block(x,y+96,292,1,A(milk,.15f));
            MarketLogo(x+12,y+43,32);
            Text("F-Market",x+56,y+37,148,22,15,milk,1);
            Text(world.ShopOpen?"Ouvert jusqu’à 22 h":"Ouverture à 7 h",x+56,y+60,148,18,13,world.ShopOpen?mint:muted);
            if(Button("Plan",x+212,y+43,68,32,true,13)){app=0;guidePage=0;destination=2;}

            Block(x,y+172,292,1,A(milk,.15f));
            ItemIcon(6,x+14,y+119,30);
            Text("Décorative",x+56,y+113,148,22,15,milk,1);
            Text(world.ShopOpen?"Ouvert jusqu’à 22 h":"Ouverture à 7 h",x+56,y+136,148,18,13,world.ShopOpen?mint:muted);
            if(Button("Plan",x+212,y+119,68,32,true,13)){app=0;guidePage=0;destination=3;}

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
            if(!world.loft && offerShop==World.GreenShop)offerShop=0;
            float tab=world.loft?94:143;
            int small=world.loft?13:14;
            if(Button("F-Market",x,y,tab,38,offerShop==0,small))offerShop=0;
            if(Button("Décorative",x+tab+5,y,tab,38,offerShop==1,small))offerShop=1;
            if(world.loft && Button("Serres",x+198,y,tab,38,offerShop==World.GreenShop,small))offerShop=World.GreenShop;
            float top=y+54;
            for(int row=0;row<World.DecorStart;row++,top+=74)
            {
                int i=row+offerShop*World.DecorStart;
                Block(x,top+70,292,1,A(milk,.15f));
                ItemIcon(i,x+12,top+14,40);
                Text(World.Names[i],x+64,top,148,68,14,milk,1);
                Right(World.Cost[i]+" $",x+212,top,68,68,15,mint,2);
            }
            if(Button(world.ShopOpen?"Guider vers la boutique":"Guider · Ouverture à 7 h",x,top+6,292,40,true,14)){destination=offerShop==World.GreenShop?CityPlan.Nursery:offerShop+2;guidePage=0;app=0;}
        }
    }
}
