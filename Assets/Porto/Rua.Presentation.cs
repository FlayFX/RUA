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
        static readonly Color dark=C(0x102325), pane=C(0x142e31), sheet=C(0x203e40), yellow=C(0xffcd55),
              milk=C(0xfff6df), muted=C(0xacbfba), mint=C(0x65d8af), coral=C(0xff8066);
        static readonly Color[] palette={yellow,mint,coral,C(0x94b8ff),milk};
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
            regular=Font.CreateDynamicFontFromOSFont(new[]{"Segoe UI","Arial"},24);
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
        void Text(string s,float x,float y,float w,float h,int size,Color color,int weight=0,TextAnchor align=TextAnchor.MiddleLeft)
        {
            if(Event.current.type!=EventType.Repaint)return;
            lettering.font=regular;
            lettering.fontSize=size;lettering.alignment=align;
            lettering.normal.textColor=color;
            lettering.fontStyle=weight>0?FontStyle.Bold:FontStyle.Normal;
            GUI.Label(R(x,y,w,h),s,lettering);
        }
        void Mid(string s,float x,float y,float w,float h,int size,Color c,int weight=1)
            =>Text(s,x,y,w,h,size,c,weight,TextAnchor.MiddleCenter);
        void Right(string s,float x,float y,float w,float h,int size,Color c,int weight=1)
            =>Text(s,x,y,w,h,size,c,weight,TextAnchor.MiddleRight);
        bool Hit(Rect r)
        {
            // GUI.matrix can recompute the device coordinates after rotating an icon.
            if(automated && Event.current.isMouse)Event.current.mousePosition=pointerPos/unit;
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        bool Button(string s,float x,float y,float w,float h,bool main=false,int size=18, bool on=true)
        {
            var r=R(x,y,w,h);
            bool hot=on&&r.Contains(Event.current.mousePosition);
            Block(x,y,w,h,!on?A(sheet,.6f):hot?milk:main?yellow:sheet,10);
            Mid(s,x,y-1,w,h,size,!on?A(muted,.55f):hot||main?dark:milk);
            if(!on)return false;
            if(!Hit(r))return false;
            Sound(0);return true;
        }
        string Field(string value,float x,float y,float w,int max)
        {
            Block(x,y,w,50,milk,9);
            return GUI.TextField(R(x+12,y,w-24,50),value,max,entry).Replace("<","").Replace(">","").Replace("\n","");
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
                entry=new GUIStyle(lettering){font=regular,fontStyle=FontStyle.Bold,fontSize=22,alignment=TextAnchor.MiddleLeft};
                entry.normal.textColor=entry.focused.textColor=entry.hover.textColor=entry.active.textColor=dark;
            }
            if(GUIFocusReset){ GUI.FocusControl(null); GUIFocusReset=false; }
            unit=Mathf.Min(Screen.width/1440f,Screen.height/810f);
            width=Screen.width/unit;height=Screen.height/unit;
            GUI.matrix=Matrix4x4.Scale(V(unit,unit,1));
            if(automated && Event.current.isMouse)Event.current.mousePosition=pointerPos/unit;
            GUI.skin.settings.cursorColor=dark;
            if(page==Page.Home) Landing();
            else if(InWorld) Hud();
            else if(page==Page.Style)StylePanel();
            else
            {
                Block(0,0,width,height,A(dark,.6f));
                switch(page)
                {
                    case Page.Worlds: WorldsPanel();break;
                    case Page.ArchiveConfirm: ConfirmArchive();break;
                    case Page.Archives: ArchivePanel();break;
                    case Page.Pause: PausePanel();break;
                    case Page.Options: OptionsPanel();break;
                    case Page.Guide: Guide();break;
                    case Page.Inventory: Bag();break;
                    case Page.Shop: Market();break;
                    case Page.Desk: Desk();break;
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
                Block(X-219,94,438,45,dark,12);
                Mid("Sauvegarde en attente   •   F6 pour réessayer",X-216,94,432,44,17,coral);
            }
            if(notice>Time.unscaledTime)
            {
                Block(X-235,30,470,49,dark,23);
                Dot(X-210,54,4,mint);
                Mid(toast,X-200,30,412,46,16,milk);
            }
            GUI.matrix=Matrix4x4.identity;
        }

        void Landing()
        {
            GUI.DrawTexture(R(0,0,width*.72f,height),shade,ScaleMode.StretchToFill,true,0,C(0x061f21,.96f),0,0);
            Block(0,0,9,height,yellow);
            float x=90, y=Y-308;
            Emblem(x+19,y+18,37,1,yellow);
            Text("CAIS  DO  SOL",x+56,y-4,400,42,20,milk,2);
            Text("RUA",x-12,y+9,600,201,160,milk,2);
            Block(x+4,y+195,51,6,yellow,3);
            Text("QUARTIER  DES  QUAIS",x+73,y+178,410,36,18,yellow,1);
            float top=y+277;
            if(Button("Profil local   •   P"+profile,width-243,36,203,42,false,16))
            {
                profile=profile%4+1; RememberProfile();
            }
            int resume=latest;
            if(MenuRow(resume>0?"Continuer    /    P"+profile:"Nouvelle partie",top,true))
            {
                if(resume>0)Begin(resume);else Begin(0);
            }
            if(MenuRow("Mes mondes",top+72,false)) To(Page.Worlds);
            if(MenuRow("Rejoindre en local",top+135,false)) To(Page.Invite);
            if(MenuRow("Options",top+198,false)) To(Page.Options);
            if(MenuRow("Quitter",top+261,false)) Application.Quit();
            Text("P0     /     0.1.0       •       VERSION DE TRAVAIL",x,height-62,600,30,14,A(milk,.76f),1);
            Block(width-250,height-75,209,41,A(dark,.87f),22);
            Dot(width-227,height-54,5,mint);
            Mid("SUR CET ORDINATEUR",width-215,height-76,165,42,13,milk);
            if(joining) Mid("Connexion…",X-140,Y-30,280,60,24,milk);
        }

        bool MenuRow(string s,float y,bool primary)
        {
            Rect r=R(90,y,345,primary?63:55);
            bool hot=r.Contains(Event.current.mousePosition)&&!joining;
            Block(r.x,r.y,r.width,r.height,hot?milk:primary?yellow:A(dark,.63f),11);
            Text(s,113,y-2,278,r.height,primary?24:21,hot||primary?dark:milk,1);
            var color=hot||primary?dark:muted;
            Tilt(45,new Vector2(401,y+r.height/2),()=>{
                Block(395,y+r.height/2-6,12,3,color,1);
                Block(404,y+r.height/2-6,3,12,color,1);
            });
            if(joining||!Hit(r))return false;
            Sound(0);return true;
        }
        void Panel(string eyebrow,string title,float w,float h,bool market=false)
        {
            float l=X-w/2, t=Y-h/2;
            Block(l+5,t+9,w,h,A(Color.black,.23f),21);
            Block(l,t,w,h,pane,20);
            if(market)MarketLogo(l+29,t+22,70);
            else Block(l+34,t+29,19,4,yellow,2);
            Text(eyebrow,l+(market?111:62),t+14,w-214,32,14,yellow,1);
            Text(title,l+(market?110:32),t+39,w-191,57,35,milk,2);
            if(Button("×",l+w-73,t+27,41,41,false,25))Back();
        }
        void WorldsPanel()
        {
            Panel("PARTIES  LOCALES","Mes mondes",924,682);
            if(Button("Archives",X-33,Y-309,165,47,false,16))OpenArchives();
            if(Button("Profil  P"+profile,X+144,Y-309,163,47,false,16)){profile=profile%4+1;RememberProfile();}
            float x=X-426,y=Y-216;
            for(int i=0;i<slots.Length;i++)
            {
                var s=slots[i];
                float a=y+i*73;
                Block(x,a,852,65,dark,9);
                Mid("0"+(i+1),x+3,a,54,64,16,muted);
                Text(s==null?(storage.Exists(i+1)?"Fichier à vérifier":"Emplacement libre"):s.title,x+64,a+2,373,32,19,s==null?muted:milk,1);
                if(s==null)continue;
                Text(recovered[i]?"Récupération disponible":"Jour "+s.day+"   /   "+s.Clock+"      "+s.org,x+64,a+31,390,27,15,recovered[i]?yellow:muted);
                if(Button("Archiver",x+483,a+10,119,44,false,16,!recovered[i]))
                {
                    archiveCandidate=s;archiveSlot=i+1;To(Page.ArchiveConfirm);
                }
                if(Button("Exporter",x+610,a+10,108,44,false,16))
                {
                    try{storage.ExportSlot(i+1);Notice("Copie créée • Transfert.json");}
                    catch(Exception){Notice("Échec de l’export",true);}
                }
                if(Button("Jouer",x+727,a+10,113,44,true,16)) Begin(i+1);
            }
            bool free=storage.FreeSlot()>0;
            FieldLabel(free?"NOM DU NOUVEAU MONDE":"ARCHIVE UN MONDE POUR LIBÉRER UNE PLACE",x,y+367);
            titleDraft=Field(titleDraft,x,y+400,406,24);
            if(Button("Créer",x+417,y+400,148,50,true,18,free))Begin(0);
            if(Button("Importer la copie",x+581,y+400,271,50,false,17,free&&File.Exists(storage.Exchange)))
            {
                try
                {
                    int n=storage.Import(); LoadSlots();
                    Notice(n==0?"Import refusé ou aucun espace libre":"Copie importée • emplacement "+n,n==0);
                }catch(Exception){Notice("Import impossible",true);}
            }
            if(Button("Dossier",x,y+477,118,43,false,16))
                System.Diagnostics.Process.Start("explorer.exe","\""+Path.GetDirectoryName(storage.Exchange)+"\"");
            Text("L’export remplace Transfert.json. L’import garde l’original.",x+138,y+478,709,42,16,muted);
        }
        void FieldLabel(string s,float x,float y)=>Text(s,x,y,550,30,14,muted,1);
        void PausePanel()
        {
            Panel(world.title.ToUpperInvariant(),party.Hosting||party.Visiting?"Session locale":"Pause",500,600);
            float x=X-209,y=Y-188;
            if(Button("Reprendre",x,y,418,54,true))To(Page.None);
            if(Button("Commandes",x,y+64,418,54))To(Page.Guide);
            if(Button("Options",x,y+128,418,54))To(Page.Options);
            if(Button(party.Visiting?"Partie de l’hôte":"Coopération locale",x,y+192,418,54,false,18,!party.Visiting))To(Page.Invite);
            if(Button(party.Visiting?"Sauvegarde par l’hôte":"Sauvegarder",x,y+256,418,54,false,18,!party.Visiting))Save();
            if(Button("Retour à l’entrée",x,y+320,418,54,false,18,!Self.seated)) {Warp(V(-6,.06f,-3.35f),180);To(Page.None);}
            if(Button("Menu principal",x,y+384,418,54))QuitWorld();
        }
        void DiskPanel()
        {
            Panel("SAUVEGARDE","Écriture impossible",735,414);
            float x=X-325,y=Y-89;
            Text("Le dernier enregistrement reste sur le disque.",x,y,656,41,20,milk,1);
            Text("Vérifie l’espace libre et l’accès au dossier, puis réessaie.",x,y+46,656,40,18,muted);
            Text("Si tu quittes, tu perdras les changements récents.",x,y+87,662,43,19,coral,1);
            if(Button("Revenir",x,y+174,144,58))Back();
            if(Button("Quitter sans enregistrer",x+155,y+174,294,58,false,17))
            {
                abandon=true;
                if(quitting)Application.Quit();else QuitWorld();
            }
            if(Button("Réessayer",x+460,y+174,191,58,true))
            {
                if(Save()){if(quitting)Application.Quit();else QuitWorld();}
            }
        }
        void Guide()
        {
            Panel("LES BASES","Commandes",790,674);
            string[] labels={"Se déplacer","Courir   /   Sauter   /   S’accroupir","Changer de vue","Interagir   /   S’asseoir à la table","Inventaire   /   Téléphone","Choisir un objet","Placer ou confirmer   /   Annuler","Rotation   /   Rotation fine   /   Grille","Sauvegarde rapide   /   Pause","Aide   /   Avancer à 22 h (test)"};
            string[] keys={"ZQSD ou WASD","Maj   /   Espace   /   Ctrl","F5","F ou E   /   T","Tab   /   M","1–9 ou molette","Clic gauche   /   Clic droit","R   /   Maj + R   /   G","F6   /   Échap","F1    /   F8"};
            for(int i=0;i<labels.Length;i++)
            {
                float y=Y-220+i*50;
                Text(labels[i],X-351,y,410,40,19,milk,1);
                Right(keys[i],X+53,y,299,40,18,yellow);
            }
        }
        void ItemIcon(int type,float x,float y,float s)
        {
            Color wood=C(0xd49658),light=C(0xf3ce8b), iron=C(0x719091),cream=C(0xffe7b3);
            void Part(float a,float b,float w,float h,Color col) => Block(x+a*s/50,y+b*s/50,w*s/50,h*s/50,col,s*.025f);
            if(type==0)
            {
                Part(6,1,4,48,iron);Part(40,1,4,48,iron);
                for(int j=0;j<4;j++){Part(3,4+j*12,44,5,wood);Part(3,4+j*12,44,2,light);}
            }
            if(type==1)
            {
                Part(3,9,44,34,wood);Part(3,9,44,8,light);Part(21,9,8,15,cream);Part(30,30,11,7,milk);
            }
            if(type==2)
            {
                Part(9,1,4,48,wood);Part(37,1,4,48,wood);Part(9,2,32,13,light);Part(6,23,38,7,mint);
            }
            if(type==3)
            {
                Part(23,12,4,31,iron);Part(10,43,30,4,cream);Part(12,4,26,17,yellow);Part(9,14,32,7,cream);
            }
            if(type==4)
            {
                Part(6,1,38,47,wood);Part(9,4,14,39,light);Part(26,4,14,39,light);
                Dot(x+.394f*s,y+.48f*s,s*.032f,dark);Dot(x+.584f*s,y+.48f*s,s*.032f,dark);
            }
        }
        string TaskName()
        {
            if(!world.unlocked)return "Ouvre l’appartement n° 12";
            if(world.org=="")return "Crée ton organisation à la table";
            if(!world.bought)return world.ShopOpen?"Achète un meuble chez F-Market":"Dors pour retrouver le vendeur";
            if(Delivered!=null)return "Retire ton colis au n° 12";
            if(!world.arranged)return "Aménage la pièce libre";
            if(!world.deposited && me.cash>0)return "Dépose de l’argent à la table";
            if(!world.slept)return "Passe la nuit dans ton lit";
            return "Quartier exploré";
        }
        void Mark(string name,Vector3 where,Color color)
        {
            Vector3 v=cam.WorldToScreenPoint(where);
            bool behind=v.z<=0;
            float x=v.x/unit, y=height-v.y/unit;
            if(behind){x=x>X?20:width-20;y=Y;}
            float dist=Distance(player.position,where);
            if(dist<2.5f)return;
            x=Mathf.Clamp(x,97,width-97); y=Mathf.Clamp(y,162,height-210);
            Block(x-84,y-18,168,37,A(dark,.9f),18);
            Mid(name+"   "+Mathf.CeilToInt(dist)+" m",x-81,y-19,162,37,15,color);
            Tilt(45,new Vector2(x,y+24),()=>Block(x-5,y+19,10,10,color,2));
        }
        void Hud()
        {
            Block(31,29,245,64,A(dark,.93f),14);
            Brand(65,61,36,world.emblem,world.ink,world.decals);
            Text(world.Clock,96,34,102,49,28,milk,2);
            Right("JOUR "+world.day,179,38,79,44,15,yellow);
            Block(31,102,319,72,A(dark,.92f),13);
            Text(world.org==""?"PREMIERS PAS":world.org.ToUpperInvariant(),49,106,285,28,13,mint,2);
            Text(TaskName(),49,129,288,35,16,milk,1);
            Block(width-253,29,222,65,A(dark,.93f),14);
            Text("EN POCHE",width-233,32,111,56,13,muted,1);
            Right(me.cash+" $",width-159,32,108,56,27,mint,2);
            if((markers||destination!=0)&&!ghost)
            {
                if(!Home(player.position)&&!Shop(player.position))
                {
                    if(destination!=2)Mark("N° 12",DoorPoint+Vector3.up*2.84f,yellow);
                    if(destination!=1)Mark("F-Market",V(6,3,6),mint);
                }
                if(Home(player.position))
                {
                    if(world.org==""||world.arranged&&!world.deposited)Mark("Affaires",Rooms.Table+Vector3.up*.61f,yellow);
                    if(Delivered!=null)Mark("Livraison",ParcelPoint+Vector3.up,mint);
                }
            }
            Dot(X,Y,4,A(dark,.73f));Dot(X,Y,2.3f,milk);
            if(ghost)
            {
                Block(X-300,height-214,600,78,A(dark,.96f),14);
                Mid(placeTip,X-294,height-214,588,39,19,legal?mint:coral);
                Mid("Clic   Poser     R   Tourner     G   Grille "+(snap?"oui":"non")+"     Clic droit   Annuler",X-299,height-178,598,31,15,milk);
            }
            else if(tip!="")
            {
                Block(X-182,Y+57,364,49,A(dark,.94f),13);
                if(focus!="")
                {
                    Block(X-171,Y+66,33,31,yellow,6);Mid("F",X-171,Y+65,33,31,18,dark);
                }
                Mid(tip,X-137,Y+56,309,49,17,milk);
            }
            if(focus=="desk"&&!ghost) Mid(Self.seated?"T    Se lever":"T    S’asseoir",X-94,Y+112,188,35,16,milk);
            var selected=world.At(identity,selection);
            if(selected!=null&&!ghost)
            {
                Block(X-161,height-144,322,37,A(dark,.94f),18);
                Mid(World.Names[selected.kind]+"    /    Clic pour placer",X-161,height-145,322,37,16,milk);
            }
            Block(X-298,height-93,596,77,A(dark,.91f),16);
            for(int i=0;i<9;i++) Slot(i,X-288+i*64,height-86,61,false);
            Block(31,height-86,300,59,A(dark,.85f),12);
            Text("TAB   Sac     M   Mobile     F1   Aide",46,height-87,276,59,14,milk,1);
            if(active.Count>1) Right(active.Count+" / 4   EN LOCAL",width-300,height-92,260,64,17,milk);
        }
        void Slot(int index,float x,float y,float sz,bool bag)
        {
            var item=world.At(identity,index);
            bool hover=bag&&R(x,y,sz,sz).Contains(Event.current.mousePosition);
            bool chosen=bag?moving>=0&&item!=null&&moving==item.id:index==selection;
            Block(x,y,sz,sz,chosen?yellow:hover?muted:sheet,9);
            Block(x+2,y+2,sz-4,sz-4,chosen?C(0x4e4934):bag?dark:pane,8);
            if(item!=null)
            {
                if(item.slot==index)ItemIcon(item.kind,x+sz*.18f,y+sz*.19f,sz*.65f);
                else Mid("+1",x,y,sz,sz,16,muted);
            }
            if(index<9)Text((index+1).ToString(),x+5,y,19,21,12,chosen?yellow:muted,1);
            if(bag&&Hit(R(x,y,sz,sz)))
            {
                if(moving>=0)
                {
                    if(item!=null&&moving==item.id) moving=-1;
                    else if(Act("move",moving,index)) moving=-1;
                }
                else if(item!=null){moving=item.id;selection=Mathf.Min(index,8);}
            }
        }
        void Bag()
        {
            Panel("ÉQUIPEMENT   /   36 EMPLACEMENTS","Inventaire",808,624);
            float x=X-365,y=Y-195;
            FieldLabel("RÉSERVE",x,y);
            for(int i=0;i<27;i++)Slot(i+9,x+i%9*82,y+34+i/9*77,73,true);
            FieldLabel("BARRE RAPIDE",x,y+268);
            for(int i=0;i<9;i++)Slot(i,x+i*82,y+307,73,true);
            var pick=world.items.Find(i=>i.id==moving);
            if(pick==null)Text("Choisis un objet puis une case libre pour le déplacer.",x,y+401,730,55,18,muted);
            else
            {
                Text(World.Names[pick.kind],x,y+399,359,52,22,milk,1);
                Text("Clique une case libre pour déplacer cet objet",x,y+437,470,36,15,muted);
                if(Button("Aménager",x+509,y+410,214,56,true))StartPlace(pick);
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
            Panel("F-MARKET     /     MEUBLES & ESSENTIELS","Catalogue",840,681,true);
            float x=X-378,y=Y-225;
            Right(me.cash+" $",x+522,y-78,176,50,27,mint,2);
            for(int j=0;j<5;j++)
            {
                float a=y+j*79;
                Block(x,a,756,70,dark,10);ItemIcon(j,x+20,a+11,46);
                Text(World.Names[j],x+90,a,265,68,21,milk,1);
                Text(j==4?"2 cases":"1 case",x+335,a,117,68,16,muted);
                Right(World.Cost[j]+" $",x+436,a,107,68,22,yellow);
                int mode=delivering?1:0;
                bool busy=purchases.Repeats(j,mode,Time.unscaledTime)||Buying(j,mode);
                if(Button("Acheter",x+569,a+11,173,48,true,17,!busy&&me.cash>=World.Cost[j]))
                {
                    purchases.Remember(j,mode,Time.unscaledTime);
                    if(Act("buy",j,mode)&&!party.Visiting)
                    {
                        PurchaseFeedback(j,delivering);
                        if(!world.ShopOpen)To(Page.None);
                    }
                }
            }
            if(Button(delivering?"Livrer chez moi":"Emporter",x,y+407,260,52,false,17))delivering=!delivering;
            Text(delivering?"Retrait en carton près de ta porte":"Les achats vont dans ton inventaire",x+276,y+407,469,51,16,muted);
            if(Button("Terminer",x+500,y+481,256,53,true)) To(Page.None);
            Text(world.ShopOpen?"Ouvert de 7 h à 22 h":"Fermeture • dernier achat",x,y+481,402,50,17,milk,1);
        }
        void Desk()
        {
            Panel("TABLE DES AFFAIRES",world.org,764,656);
            float x=X-340,y=Y-211;
            Brand(x+594,y-55,54,world.emblem,world.ink,world.decals);
            Block(x,y,680,118,dark,14);
            for(int j=0;j<3;j++)
            {
                float a=x+20+223*j;
                Text(new[]{"EN POCHE","SUR LA TABLE","BANQUE"}[j],a,y+19,195,30,14,muted,1);
                if(j<2) Text((j==0?me.cash:world.table)+" $",a,y+45,197,58,31,j==0?mint:milk,2);
                else Text("À venir",a,y+45,197,58,22,muted,1);
            }
            for(int i=0;i<3;i++)
            {
                int amount=i==0?5:i==1?25:me.cash;
                if(Button(i==2?"Tout déposer":"Déposer "+amount+" $",x+i*230,y+138,218,51,true,17,amount>0&&me.cash>=amount))
                    Act("cash",amount);
                int take=i==0?5:i==1?25:world.table;
                if(Button(i==2?"Tout retirer":"Retirer "+take+" $",x+i*230,y+199,218,51,false,17,take>0&&world.table>=take&&me.Allows(Member.Funds)))
                    Act("cash",-take);
            }
            FieldLabel("TABLETTE    /    ORGANISATION",x,y+270);
            if(Button("Identité",x,y+307,191,50,false,17,me.Allows(Member.Branding)))Draft();
            if(Button("Membres et accès",x+201,y+307,270,50,false,17))To(Page.Members);
            Text(active.Count+" / 4 en ligne",x+495,y+306,180,50,17,muted,1);
            FieldLabel("TÉLÉPHONE FIXE",x,y+388);
            Text("Pablo    /    Indisponible",x,y+422,340,49,19,milk);
            if(Button("Retour au salon",x+398,y+419,282,53,true))To(Page.None);
        }
        void Members()
        {
            Panel("TABLETTE    /    ORGANISATION","Membres et accès",920,620);
            float left=X-415, row=Y-157;
            var controls=new[]{Member.Funds,Member.Furniture,Member.Branding};
            string[] titles={"Retraits","Mobilier","Identité"};
            for(int i=0;i<3;i++) Mid(titles[i],left+324+i*170,row-55,160,55,17,muted);
            for(int n=1;n<=4;n++)
            {
                var m=world.Person("local-"+n);
                float y=row+(n-1)*84;
                Block(left,y,830,75,dark,11);
                bool connected=Here("local-"+n)!=null;
                Dot(left+28,y+38,6,connected?mint:sheet);
                string status=m==null?"Aucun personnage":connected?"En ligne":"Hors ligne";
                bool isOwner=m!=null&&world.owner==m.id;
                Text("P"+n+(isOwner?"    •    Patron":"")+(m?.id==identity?"    /    Toi":""),left+52,y+4,265,36,19,isOwner?yellow:milk,1);
                Text(status,left+52,y+37,245,30,16,muted);
                if(m==null)continue;
                for(int i=0;i<3;i++)
                {
                    bool on=m.Allows(controls[i]);
                    float x=left+324+i*170;
                    if(!isOwner && identity==world.owner)
                    {
                        if(Button(on?"Autorisé":"Limité",x,y+13,160,49,on,16))Act("rights",controls[i],text:m.id);
                    }
                    else Mid(on?"Autorisé":"Limité",x,y+13,160,49,16,on?mint:coral);
                }
            }
            Text(identity==world.owner?"Choisis les droits de chaque membre.":"Le patron règle les droits des membres.",left,Y+211,535,60,18,milk,1);
            if(Button("Retour à la table",left+565,Y+212,265,55,true))Back();
        }
        void RestPanel()
        {
            Panel("APPARTEMENT 12","Lit double",602,385);
            bool waiting=Self.asleep;
            Mid(waiting?"En attente du deuxième dormeur…":"Coucher dès 22 h   /   Réveil à 7 h",X-285,Y-47,570,54,22,milk);
            if(Button(waiting?"Se relever":"Retour",X-250,Y+79,500,61,true))Back();
        }
        void InvitePanel()
        {
            Panel("ESSAI SUR CE PC","Coopération locale",680,481);
            float x=X-300,y=Y-124;
            if(Running)
            {
                Text(party.Hosting?"Session ouverte    •    "+active.Count+" / 4":"Inviter jusqu’à trois joueurs locaux",x,y,600,54,23,mint,1);
                Text("Ouvre une autre instance de RUA sur cet ordinateur.",x,y+86,600,38,18,milk);
                Text("Sur son menu, choisis Rejoindre en local.",x,y+124,600,38,18,milk);
                if(Button(party.Hosting?"Retour au quartier":"Ouvrir la session",x,y+253,600,60,true))
                {if(party.Hosting)To(Page.None);else LaunchHost();}
            }
            else
            {
                Text("Prends un autre profil que celui de l’hôte.",x,y,600,55,21,milk,1);
                for(int i=1;i<=4;i++)if(Button("P"+i,x+(i-1)*153,y+84,140,60,guestIndex==i))guestIndex=i;
                Text("La session doit être ouverte depuis le menu Pause de l’hôte.",x,y+164,600,35,17,muted);
                if(Button(joining?"Connexion en cours…":"Rejoindre",x,y+253,600,60,true,18,!joining)) Connect();
            }
        }
    }
}
