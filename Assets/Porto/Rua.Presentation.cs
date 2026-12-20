using System;
using System.IO;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        bool GUIFocusReset;
        float fov=72, sensitivity=2.15f, gain=.72f, width, height, unit;
        PurchaseGuard purchases;
        int profile=1;
        bool markers=true;
        static readonly Color dark=C(0x101114),pane=A(dark,.92f),sheet=C(0xf2f2f0,.08f),yellow=C(0xffcd55),
            milk=C(0xf2f2f0),muted=C(0xc3c6cc),mint=C(0x6ee7a0),coral=C(0xff8a80),edge=C(0x8a8e96);
        static Color C(int v,float alpha=1) => new Color((v>>16&255)/255f,(v>>8&255)/255f,(v&255)/255f,alpha);
        static Color A(Color c,float alpha) { c.a=alpha; return c; }
        Font regular;
        GUIStyle lettering,entry;
        Texture2D shade;
        float X=>width/2;
        float Y=>height/2;
        void RememberProfile() {if(!automated) { PlayerPrefs.SetInt("profile",profile);PlayerPrefs.Save(); } }
        void LoadOptions()
        {
            if(!automated)profile=Mathf.Clamp(PlayerPrefs.GetInt("profile",1),1,4);
            LoadUserSettings();
            regular=Resources.Load<Font>("Fonts/Inter-Regular");
            medium=Resources.Load<Font>("Fonts/Inter-SemiBold");
            bold=Resources.Load<Font>("Fonts/Inter-Bold");
            shade=new Texture2D(192,1);
            for(int i=0;i<192;i++) shade.SetPixel(i,0,A(Color.white,1-Mathf.SmoothStep(0,1,i/192f)));
            shade.wrapMode=TextureWrapMode.Clamp;shade.Apply();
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
            if(page==Page.Home) Landing();
            else if(InWorld) Hud();
            else if(page==Page.Style)StylePanel();
            else
            {
                Block(0,0,width,height,A(Color.black,page==Page.Disk?.45f:.19f));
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
                    case Page.Shop: Market();break;
                    case Page.Desk: Desk();break;
                case Page.Renovation: RenovationPanel();break;
                    case Page.Members: Members();break;
                    case Page.Disk: DiskPanel();break;
                    case Page.Org: EditorPanel();break;
                    case Page.Phone: Phone();break;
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
                Block(X-span*.5f,24,span,40,pane,6);
                Block(X-span*.5f+14,40,8,8,toastError?coral:mint,1);
                Text(toast,X-span*.5f+32,24,span-38,40,14,milk,1);
            }
            if(Event.current.rawType==EventType.MouseUp)GUIUtility.hotControl=0;
            GUI.matrix=Matrix4x4.identity;
        }

        void Landing()
        {
            GUI.DrawTexture(R(0,0,width*.70f,height),shade,ScaleMode.StretchToFill,true,0,A(dark,.84f),0,0);
            float x=64,y=Y-234;
            Emblem(x+12,y+12,24,1,mint);
            Kicker("Cais do Sol",x+38,y+5,265,milk);
            Text("RUA",x-9,y+16,337,139,112,milk,2);
            Kicker("Centre · Jardin des Tilleuls",x+2,y+147,318,milk);
            float t=Y-28;
            Block(x-14,t-14,344,252,A(dark,.84f),6);
            if(MenuRow(latest>0?"Continuer     ·     P"+profile:"Nouvelle partie",t,true))Begin(latest);
            if(MenuRow("Mes mondes",t+46,false))To(Page.Worlds);
            if(MenuRow("Rejoindre en local",t+92,false))To(Page.Invite);
            if(MenuRow("Options",t+138,false))To(Page.Options);
            if(MenuRow("Quitter",t+184,false))Application.Quit();

            Block(width-204,24,180,40,A(dark,.84f),6);
            if(Button("Profil local    ·    P"+profile,width-204,24,180,40)){profile=profile%4+1;RememberProfile();}
            Block(width-194,height-62,170,38,A(dark,.84f),6);
            Block(width-180,height-47,8,8,mint,1);
            Kicker("Sur cet ordinateur",width-162,height-50,138,milk);
            Kicker("P0   ·   0.1.0   ·   Version de travail",50,height-50,420,muted);
        }
        bool MenuRow(string label,float y,bool primary)
        {
            float x=64;
            bool hit=Button("",x,y,316,40,primary);
            var c=primary?dark:milk;
            Text(label,x+14,y,242,40,15,c,1);
            Tilt(45,new Vector2(x+294,y+20),()=>{
                Block(x+290,y+16,8,1.5f,c,.75f);
                Block(x+296.5f,y+16,1.5f,8,c,.75f);
            });
            return hit;
        }
        void Panel(string eyebrow,string title,float w,float h,bool market=false)
        {
            float l=X-w/2,t=Y-h/2;
            Block(l,t,w,h,pane,6);
            if(market)MarketLogo(l+17,t+16,52);
            Kicker(eyebrow,l+(market?80:20),t+19,w-102,muted);
            Text(title,l+(market?80:20),t+34,w-102,31,20,milk,2);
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
                Block(x,a,852,65,sheet,6);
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
        void PausePanel()
        {
            Panel(world.title,party.Hosting||party.Visiting?"Session locale":"Pause",386,416);
            float x=X-173,y=Y-128;
            if(Button("Reprendre",x,y,346,40,true))To(Page.None);
            if(Button("Commandes",x,y+46,346,40))To(Page.Guide);
            if(Button("Options",x,y+92,346,40))To(Page.Options);
            if(Button(party.Visiting?"Partie de l’hôte":"Coopération locale",x,y+138,346,40,false,14,!party.Visiting))To(Page.Invite);
            if(Button(party.Visiting?"Sauvegarde par l’hôte":"Sauvegarder",x,y+184,346,40,false,14,!party.Visiting))Save();
            if(Button("Retour à l’entrée",x,y+230,346,40,false,14,!Self.seated)) {Warp(V(-6,.06f,-3.35f),180);To(Page.None);}
            if(Button("Menu principal",x,y+276,346,40))QuitWorld();
        }
        void Bag()
        {
            Panel("Équipement · 36 emplacements","Inventaire",592,465);
            float x=X-276,y=Y-152;
            Kicker("Réserve",x,y,320,muted);
            for(int i=0;i<27;i++)Slot(i+9,x+i%9*62,y+22+i/9*62,56,true);
            Kicker("Barre rapide",x,y+221,320,muted);
            for(int i=0;i<9;i++)Slot(i,x+i*62,y+243,56,true);
            var pick=world.items.Find(i=>i.id==moving && i.holder==identity && i.slot>=0);
            if(pick==null)
            {
                Text("Choisis un objet puis une case libre pour le déplacer.",x,y+324,403,40,13,muted);
                if(EscButton("Fermer",x+413,y+324,139))Back();
            }
            else
            {
                Text(World.Names[pick.kind],x,y+319,360,25,15,milk,1);
                Text("Clique sur une case libre pour déplacer cet objet.",x,y+344,392,22,13,muted);
                if(Button("Aménager",x+405,y+324,147,40,true))StartPlace(pick);
            }
        }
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
        void Market()
        {
            if(shopIndex==1)Panel("Décorative · Objets de décoration","Catalogue",656,512);
            else Panel("F-Market · Meubles et essentiels","Catalogue",656,512,true);
            float x=X-308,y=Y-172;
            Right(me.cash+" $",x+416,y-62,144,40,22,mint,2);
            for(int row=0;row<World.DecorStart;row++)
            {
                int j=row+shopIndex*World.DecorStart;
                float a=y+row*62;
                Block(x,a,616,56,sheet,6);ItemIcon(j,x+16,a+13,30);
                Text(World.Names[j],x+60,a,196,56,15,milk,1);
                Text(j==4?"2 cases":"1 case",x+265,a,98,56,13,muted);
                Right(World.Cost[j]+" $",x+344,a,107,56,17,milk,1);
                int mode=delivering?1:0;
                bool busy=purchases.Repeats(j,mode,Time.unscaledTime)||Buying(j,mode);
                if(Button("Acheter",x+473,a+8,135,40,true,14,!busy&&me.cash>=World.Cost[j]))
                {
                    purchases.Remember(j,mode,Time.unscaledTime);
                    if(Act("buy",j,mode)&&!party.Visiting)
                    {
                        PurchaseFeedback(j,delivering);
                        if(!world.ShopOpen)To(Page.None);
                    }
                }
            }
            if(Button("Emporter",x,y+320,121,40,!delivering))delivering=false;
            if(Button("Livrer",x+127,y+320,121,40,delivering))delivering=true;
            Right(delivering?"Retrait en carton près de ta porte":"Les achats vont dans ton inventaire",x+252,y+320,364,40,13,muted,0);
            if(EscButton("Terminer",x+451,y+368,165,true))To(Page.None);
            Text(world.ShopOpen?"Ouvert de 7 h à 22 h":"Fermeture · Dernier achat",x,y+368,402,40,13,world.ShopOpen?muted:coral,1);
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
