using System;
using System.IO;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        bool GUIFocusReset;
        float fov=72, sensitivity=2.15f, gain=.72f, width, height, unit;

        int profile=1;
        bool markers=true;
        static Color pane=>A(UiBase,.94f);
        static readonly Color dark=C(0x0a0a0a),sheet=C(0xf2f2f2,.075f),yellow=C(0xeaeaea),
            milk=C(0xf2f2f2),muted=C(0xbcbcbc),mint=C(0xb3dbc7),coral=C(0xff8a80),edge=C(0x8a8e96);
        static Color C(int v,float alpha=1) => new Color((v>>16&255)/255f,(v>>8&255)/255f,(v&255)/255f,alpha);
        static Color A(Color c,float alpha) { c.a=alpha; return c; }
        Font regular;
        GUIStyle lettering,entry;
        float X=>width/2;
        float Y=>height/2;
        void RememberProfile() {if(!automated) { PlayerPrefs.SetInt("profile",profile);PlayerPrefs.Save(); } }
        void LoadOptions()
        {
            if(!automated)profile=Mathf.Clamp(PlayerPrefs.GetInt("profile",1),1,4);
            if(!automated)uiStyle=Mathf.Clamp(PlayerPrefs.GetInt("rua.ui",0),0,4);
            LoadUserSettings();
            regular=GameType.Regular;
            medium=bold=GameType.Bold;
        }
        static Rect R(float x,float y,float w,float h)=>new Rect(x,y,w,h);
        static void Block(float x,float y,float w,float h,Color c,float radius=0)
        {
            if(Event.current.type!=EventType.Repaint)return;
            GUI.DrawTexture(R(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);
        }
        static void Dot(float x,float y,float r,Color c) => Block(x-r,y-r,2*r,2*r,c,r);
        static void Tilt(float degrees,Vector2 pivot,Action paint)
        {
            if(Event.current.type!=EventType.Repaint)return;
            Matrix4x4 matrix=GUI.matrix;
            GUI.matrix=matrix*Matrix4x4.TRS(pivot,Quaternion.Euler(0,0,degrees),Vector3.one)*Matrix4x4.Translate(-pivot);
            paint();GUI.matrix=matrix;
        }
        void Emblem(float x,float y,float s,int shape,Color c)
        {
            if(shape==0||shape==3)Dot(x,y,s*.5f,c);
            else if(shape==1)Tilt(45,new Vector2(x,y),()=>Block(x-s*.36f,y-s*.36f,s*.72f,s*.72f,c,s*.09f));
            else Block(x-s*.45f,y-s*.45f,s*.9f,s*.9f,c,s*.18f);
            if(shape==3)
            {
                Dot(x,y,s*.32f,dark);Dot(x,y,s*.17f,c);
            }
            else
            {
                Tilt(-25,new Vector2(x,y),()=>{
                    for(int i=-1;i<=1;i++)Block(x+s*(i*.16f-.047f),y-s*.23f,s*.094f,s*(i==0?.51f:.37f),dark,s*.03f);
                });
            }
        }
        void OnGUI()
        {
            if(clean) return;
            if(automated && pointer!=null && Event.current.type==EventType.Layout)
            {
                Event old=Event.current;
                try {Event.current=pointer;Event.current.mousePosition=pointerPos;pointer=null;DrawInterface();}
                finally {Event.current=old;}
            }
            DrawInterface();
        }
        void DrawInterface()
        {
            if(lettering==null)
            {
                lettering=new GUIStyle(GUIStyle.none){clipping=TextClipping.Clip,richText=false};
                entry=new GUIStyle(lettering){font=medium,fontSize=15,alignment=TextAnchor.MiddleLeft};
                entry.normal.textColor=entry.focused.textColor=entry.hover.textColor=entry.active.textColor=QualitySettings.activeColorSpace==ColorSpace.Linear?milk.gamma:milk;
            }
            if(GUIFocusReset){ GUI.FocusControl(null); GUIUtility.keyboardControl=0;GUIFocusReset=false; }
            if(Event.current.type==EventType.KeyDown)keyboardMode=true;
            if(Event.current.type==EventType.MouseDown)keyboardMode=false;
            unit=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            width=Screen.width/unit;height=Screen.height/unit;
            GUI.matrix=Matrix4x4.Scale(V(unit,unit,1));
            if(automated && Event.current.isMouse)Event.current.mousePosition=pointerPos/unit;
            GUI.skin.settings.cursorColor=milk;
            if(FullMenu||Inspecting)DrawVeil();
            if(page==Page.Home) Landing();
            else if(page==Page.Credits) Credits();
            else if(InWorld) Hud();
            else if(page==Page.Style)StylePanel();
            else
            {
                if(!FullMenu)Block(0,0,width,height,A(Color.black,page==Page.Disk?.45f:.19f));
                switch(page)
                {
                    case Page.Worlds: WorldsPanel();break;
                    case Page.ArchiveConfirm: ConfirmArchive();break;
                    case Page.Archives: ArchivePanel();break;
                    case Page.Pause: PausePanel();break;
                    case Page.Options: OptionsPanel();break;
                    case Page.Guide: Guide();break;
                    case Page.Inventory: Bag();break;
                    case Page.Rack: RackPanel();break;
                    case Page.Drum: Hotbar();DrumPanel();break;
                    case Page.Shop: Market();break;
                    case Page.Desk: Desk();break;
                    case Page.Tablet: TabletPanel();break;
                    case Page.Renovation: RenovationPanel();break;
                    case Page.Members: Members();break;
                    case Page.Disk: DiskPanel();break;
                    case Page.Org: EditorPanel();break;
                    case Page.Phone: Phone();break;
                    case Page.Overview: Overview();break;
                    case Page.Invite: InvitePanel();break;
                    case Page.Sleep: RestPanel();break;
                }
            }
            if(unwritten && page!=Page.Disk && !party.Visiting)
            {
                Block(X-219,88,438,45,pane,6);
                Mid("Sauvegarde en attente   •   F6 pour réessayer",X-216,88,432,44,14,coral);
            }
            if(notice>Time.unscaledTime)
            {
                float span=Mathf.Min(480,TextWidth(toast,14,1)+52);
                Block(X-span*.5f,24,span,40,A(Color.black,.74f),2);
                Block(X-span*.5f+14,40,8,8,toastError?coral:amber,1);
                Text(toast,X-span*.5f+32,24,span-38,40,14,milk,1);
            }
            if(Event.current.rawType==EventType.MouseUp)GUIUtility.hotControl=0;
            GUI.matrix=Matrix4x4.identity;
        }

        void Panel(string eyebrow,string title,float w,float h,bool market=false)
        {
            float l=X-w/2,t=Y-h/2;
            Block(l,t,w,h,pane,3);
            if(market)MarketLogo(l+17,t+16,52);
            Kicker(eyebrow,l+(market?80:20),t+19,w-102,amber);
            Text(title.ToUpperInvariant(),l+(market?80:20),t+34,w-102,33,24,milk,2);
            Border(l,t,w,h,A(milk,.2f),3);
            if(CloseButton(l+w-52,t+20))Back();
        }
        void WorldsPanel()
        {
            Panel("PARTIES  LOCALES","Mes mondes",924,672);
            if(Button("Archives",X-33,Y-313,165,40))OpenArchives();
            if(Button("Profil  P"+profile,X+144,Y-313,163,40)){profile=profile%4+1;RememberProfile();}
            float x=X-426,y=Y-216;
            for(int i=0;i<slots.Length;i++)
            {
                var s=slots[i];
                float a=y+i*73;
                Block(x,a,852,65,sheet,2);
                Mid("0"+(i+1),x+3,a,54,64,16,muted);
                Text(s==null?(storage.Exists(i+1)?"Fichier à vérifier":"Emplacement libre"):s.title,x+64,a+2,402,32,15,s==null?muted:milk,1);
                if(s==null)continue;
                Text(recovered[i]?"Récupération disponible":"Jour "+s.day+"   /   "+s.Clock+"      "+s.org,x+64,a+31,407,27,13,recovered[i]?coral:muted);
                if(Button("Archiver",x+483,a+12,119,40,false,14,!recovered[i]))
                {
                    archiveCandidate=s;archiveSlot=i+1;To(Page.ArchiveConfirm);
                }
                if(Button("Exporter",x+610,a+12,108,40))
                {
                    try{storage.ExportSlot(i+1);Notice("Copie créée • Transfert.json");}
                    catch(Exception){Notice("Échec de l’export",true);}
                }
                if(Button("Jouer",x+727,a+12,113,40,true)) Begin(i+1);
            }
            bool free=storage.FreeSlot()>0;
            FieldLabel(free?"NOM DU NOUVEAU MONDE":"ARCHIVE UN MONDE POUR LIBÉRER UNE PLACE",x,y+367);
            titleDraft=Field(titleDraft,x,y+400,406,24);
            if(Button("Créer",x+417,y+400,148,40,true,14,free))Begin(0);
            if(Button("Importer la copie",x+581,y+400,271,40,false,14,free&&File.Exists(storage.Exchange)))
            {
                try
                {
                    int n=storage.Import(); LoadSlots();
                    Notice(n==0?"Import refusé ou aucun espace libre":"Copie importée • emplacement "+n,n==0);
                }catch(Exception){Notice("Import impossible",true);}
            }
            if(Button("Dossier",x,y+477,118,40))
                System.Diagnostics.Process.Start("explorer.exe","\""+Path.GetDirectoryName(storage.Exchange)+"\"");
            Text("L’export remplace Transfert.json. L’import garde l’original.",x+138,y+477,709,40,13,muted);
        }
        void FieldLabel(string s,float x,float y)=>Kicker(s,x,y+8,520,muted);
        void PurchaseFeedback(int kind,bool ship)
        {
            Notice(World.Names[kind]+(ship?" • Livraison au n° 12":" • Ajout au sac"));
            var purchase=world.items.FindLast(it=>it.kind==kind&&it.holder==identity);
            if(!ship && purchase!=null && purchase.slot>=0 && purchase.slot<9)selection=purchase.slot;
        }
        void MarketLogo(float x,float y,float side)
        {
            if(Event.current.type==EventType.Repaint && Rooms.ShopIdentity.logo)
                GUI.DrawTexture(R(x,y,side,side),Rooms.ShopIdentity.logo,ScaleMode.ScaleToFit,true,0,yellow,0,0);
        }
        readonly int[] basket=new int[World.Names.Length];
        bool CheckoutBusy => Waiting("basket");
        void PayBasket()
        {
            if(CheckoutBusy||page!=Page.Shop)return;
            int mode=delivering?1:0;
            string counts=string.Join(",",basket);
            if(!Act("basket",shopIndex,mode,text:counts)||party.Visiting)return;
            Paid(shopIndex,delivering);
        }
        void Paid(int store,bool shipped)
        {
            if(page!=Page.Shop||store!=shopIndex)return;
            Array.Clear(basket,0,basket.Length);
            var last=world.items.FindLast(i=>i.holder==identity);
            if(last!=null&&!shipped&&last.slot>=0&&last.slot<9)selection=last.slot;
            Notice(shipped?"Commande livrée au n° 12":"Achat ajouté au sac");
            if(!world.ShopOpen)To(Page.None);
        }
        void RestPanel()
        {
            Panel("Appartement · 12","Lit double",440,205);
            bool waiting=Self.asleep;
            Text(waiting?"En attente du deuxième dormeur…":"Coucher dès 22 h    ·    Réveil à 7 h",X-200,Y-24,400,32,15,milk);
            if(EscButton(waiting?"Se relever":"Retour",X-200,Y+42,400,true))Back();
        }
        void InvitePanel()
        {
            Panel("Essai sur ce PC","Coopération locale",514,284);
            float x=X-237,y=Y-64;
            if(Running)
            {
                Text(party.Hosting?"Session ouverte    ·    "+active.Count+" / 4":"Inviter jusqu’à trois joueurs locaux",x,y,474,32,16,mint,1);
                Text("Ouvre une autre instance de RUA sur cet ordinateur.",x,y+48,474,28,14,milk);
                Text("Sur son menu, choisis Rejoindre en local.",x,y+76,474,28,14,milk);
                if(Button(party.Hosting?"Retour au quartier":"Ouvrir la session",x,y+146,474,40,true))
                {if(party.Hosting)To(Page.None);else LaunchHost();}
            }
            else
            {
                Text("Prends un autre profil que celui de l’hôte.",x,y,474,32,15,milk,1);
                for(int i=1;i<=4;i++)if(Button("P"+i,x+(i-1)*120,y+44,114,40,guestIndex==i,14,!joining))guestIndex=i;
                Text("La session doit être ouverte depuis le menu Pause de l’hôte.",x,y+94,474,29,13,muted);
                if(Button(joining?"Connexion en cours…":"Rejoindre",x,y+146,474,40,true,14,!joining))Connect();
            }
        }
    }
}
