using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua : MonoBehaviour
    {
        enum Page { Home, Worlds, Pause, Options, Inventory, Shop, Desk, Org, Phone, Invite, Sleep, None, Guide, Style, Members, Disk, ArchiveConfirm, Archives, Rack, Renovation, Credits, Overview, Drum, Tablet }
        Page page=Page.Home, back=Page.Home;
        World world;
        Member me;
        string identity="local-1", toast="", orgDraft="", titleDraft="Les quais", focus="", tip="";
        float notice, saveAt, netAt, simTime;
        int slot, selection, moving=-1, screenView, edition, guestIndex=2, badge, tone;
        readonly Dictionary<int,Request> pending=new Dictionary<int,Request>();
        readonly Queue<Snapshot> confirmed=new Queue<Snapshot>();
        bool toastError, joining, delivering, automated, unwritten, abandon, quitting;
        Storage storage;
        FileStream lease;
        LocalParty party=new LocalParty();
        readonly List<Presence> active=new List<Presence>();
        readonly Dictionary<string,int> shopping=new Dictionary<string,int>();
        Presence Here(string id)
        {
            foreach(var a in active)if(a.id==id)return a;
            return null;
        }
        Presence Self => Here(identity);
        bool Running => world!=null && me!=null;
        bool away;
        int resumeFrame;
        bool Paused => Running && !party.Hosting && !party.Visiting && (away||page==Page.Pause||page==Page.Options||page==Page.Guide||page==Page.Disk);
        bool InWorld => Running && page==Page.None && !joining;
        readonly World[] slots=new World[5];
        readonly bool[] recovered=new bool[5];
        int latest;
        bool classicFixture;
        static Vector3 DoorPoint => Rooms.IsLoft ? Station.Gate : new Vector3(-6,0,-6);
        Vector3 HomeTarget => !world.loft ? DoorPoint : world.unlocked ? Station.Landing : Station.Approach;
        static Vector3 ParcelPoint => Rooms.IsLoft ? Station.Parcel : new Vector3(-6.98f,0,-6.78f);

        void Awake()
        {
            Application.targetFrameRate=90;
            QualitySettings.vSyncCount=0;
            Application.runInBackground=true;
            automated=Arg("-ruaSerres") || Arg("-ruaFut") || Arg("-ruaVille") || Arg("-ruaStation") || Arg("-ruaArt") || Arg("-ruaCheck") || Arg("-ruaHost") || Arg("-ruaClient") || Arg("-ruaBench") || Arg("-ruaCycle");
            if(automated)
            {
                party=new LocalParty(Arg("-ruaCycle")?43874:43873);
                AudioListener.volume=0;
            }
            var dir=automated ? Path.Combine(Application.temporaryCachePath,"RuaChecks",Guid.NewGuid().ToString("N")) :
                Path.Combine(Application.persistentDataPath,Arg("-ruaVrac")?"Mondes-Essai-Vrac":"Mondes-Ville");
            storage=new Storage(dir);
            LoadOptions();
            SetUpView();
            ApplyDisplay();
            LoadSlots();
            if(automated) StartCoroutine(Proof());
            else Application.wantsToQuit+=CanClose;
        }

        static bool Arg(string flag) => Array.IndexOf(Environment.GetCommandLineArgs(),flag)>=0;
        void LoadSlots()
        {
            latest=0;
            DateTime newest=DateTime.MinValue;
            for(int i=0;i<5;i++)
            {
                slots[i]=storage.Load(i+1,out recovered[i]);
                if(slots[i]==null)continue;
                DateTime written=DateTime.MinValue;
                try{ written=File.GetLastWriteTimeUtc(storage.FileAt(i+1)); }
                catch(Exception e) when(e is IOException || e is UnauthorizedAccessException){}
                if(latest==0||written>newest){latest=i+1;newest=written;}
            }
        }
        void Notice(string text,bool error=false)
        {
            if(string.IsNullOrEmpty(text)) return;
            toast=text;toastError=error; notice=Time.unscaledTime+3.3f; Sound(error ? 1 : 0);
        }
        void To(Page p)
        {
            if(page==Page.Shop && p!=Page.Shop && Running) Act("leave");
            if(page==Page.Style && p!=Page.Style)ClearFitting();
            if(page==Page.Renovation && p!=Page.Renovation)EndRenovation();
            if(p==Page.Worlds){archiveCandidate=null;LoadSlots();}
            if(p==Page.Invite&&!Running)guestIndex=profile;
            if(p==Page.Options || p==Page.Guide) back=page;
            if(p==Page.Options)StartSettings();
            if(p==Page.Shop)ResetMarket();
            if(p==Page.Home||p==Page.Pause)menuChoice=0;
            page=p; moving=-1;
            if(p!=Page.None) CancelPlace();
            bool locked=InWorld&&!automated;
            Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=!locked;
            GUIFocusReset=true;
        }
        bool Acquire(int n,bool fresh)
        {
            try
            {
                lease=storage.Acquire(n,fresh);
                return true;
            }
            catch(IOException){LoadSlots(); Notice("Ce monde est déjà ouvert ou réservé",true);return false;}
            catch(UnauthorizedAccessException){Notice("Accès au dossier refusé",true);return false;}
        }
        void Begin(int n)
        {
            bool fresh=n==0;
            if(fresh) n=storage.FreeSlot();
            if(n<1) { Notice("Les cinq emplacements sont occupés",true);return; }
            if(!Acquire(n,fresh)) return;
            bool rescued=false;
            world=fresh ? new World{version=classicFixture?1:2,loft=!classicFixture,title=string.IsNullOrWhiteSpace(titleDraft)?"Les quais":titleDraft.Trim()} : storage.Load(n,out rescued);
            if(fresh && world.loft && (Arg("-ruaFut") || Arg("-ruaVrac")))world.drumUnits=World.SampleUnits;
            if(world==null) { lease.Dispose();lease=null;Notice("Sauvegarde indisponible",true);return;}
            identity="local-"+profile;
            slot=n;
            me=world.Join(identity);
            if(me==null) { lease.Dispose();lease=null;world=null; Notice("Registre des joueurs plein",true);return; }
            if(!Save(false))
            {
                lease.Dispose();lease=null;slot=0;world=null;me=null;unwritten=false;
                LoadSlots();
                return;
            }
            active.Add(new Presence{id=identity});
            Enter();
            if(rescued)Notice("Monde récupéré depuis la copie de secours");
        }
        void Enter()
        {
            selection=0;screenView=0;crouched=false;lastWalk=0;app=0;guidePage=0;destination=world.loft&&!world.unlocked?1:0;
            if(Rooms.IsLoft!=world.loft)RebuildDistrict();
            saveAt=Time.unscaledTime+55;
            ShowTrial();
            RefreshMap();
            Physics.SyncTransforms();
            Spawn();
            To(Page.None);
            Notice(world.unlocked?"Bienvenue sur les quais":world.loft?"Clé du studio 12   ·   Rue de la Gare":"Clés reçues   •   Appartement 12");
        }
        bool Save(bool alert=true)
        {
            if(!Running||party.Visiting||lease==null) return true;
            try
            {
                storage.Save(world,slot,lease);
                if(alert || unwritten)Notice("Partie sauvegardée");
                unwritten=false;
                return true;
            }
            catch(Exception e)
            {
                unwritten=true;
                Debug.LogWarning((testHold&&automated?"RUA_SAVE_EXPECTED ":"RUA_SAVE_ERROR ")+e.Message);
                Notice("Écriture impossible • vérifie le dossier",true);
                return false;
            }
        }
        void QuitWorld()
        {
            if(!abandon&&!Save(false)){quitting=false;To(Page.Disk);return;}
            unwritten=abandon=quitting=false;
            party.Dispose(); lease?.Dispose();lease=null;
            if(page==Page.Shop) page=Page.None;
            active.Clear(); shopping.Clear();pending.Clear();confirmed.Clear();world=null;me=null;joining=false;
            identity="local-"+profile; selection=0; edition=0;slot=0;
            HideMap(); LoadSlots();To(Page.Home);
        }
        void OnApplicationFocus(bool focus)
        {
            if(automated||storage==null)return;
            if(focus && !Running && !joining)LoadSlots();
            SetWindowFocus(focus);
        }
        // Impr. écran et les outils de capture retirent brièvement le focus.
        // Geler la simulation solo sans ouvrir de menu ni perdre la pose en cours.
        void SetWindowFocus(bool focus)
        {
            away=!focus;
            if(!focus) {turning=false;wish=Vector3.zero;lastWalk=0;return;}
            resumeFrame=Time.frameCount+1;
            if(InWorld&&!automated)
            {
                Cursor.lockState=CursorLockMode.Locked;
                Cursor.visible=false;
            }
        }
        bool CanClose()
        {
            if(abandon || Save(false))return true;
            quitting=true;To(Page.Disk);
            return false;
        }
        void OnApplicationQuit()
        {
            if(!abandon)Save(false);
            party.Dispose();lease?.Dispose();lease=null;
        }
        void OnDestroy()
        {
            Application.wantsToQuit-=CanClose;
            party.Dispose();lease?.Dispose();
            ReleaseGuide();
            ReleaseContacts();
            ReleaseVeil();
            ReleaseProducts();
            sound?.Dispose();
            if(display){QualitySettings.renderPipeline=originalPipeline;Destroy(display);}
        }
        void LaunchHost()
        {
            try { if(!party.Hosting) party.Host();Notice("Session ouverte sur ce PC"); }
            catch(Exception){Notice("Une session locale est déjà ouverte",true);}
        }
        float waitUntil;
        void Connect()
        {
            identity="local-"+guestIndex;
            try {party.Connect(identity); joining=true; waitUntil=Time.unscaledTime+6; edition=0; Notice("Connexion en cours…");}
            catch(Exception){ identity="local-"+profile; Notice("Aucun hôte local disponible",true);}
        }
        void Handle(LocalParty.Peer p, Request r)
        {
            if(r==null) throw new InvalidDataException();
            if(p.id==null)
            {
                if(r.verb!="join"||r.a!=LocalParty.Protocol||string.IsNullOrEmpty(r.text)||r.text.Length!=7||!r.text.StartsWith("local-")||
                    r.text[6]<'1'||r.text[6]>'4'||Here(r.text)!=null||world.Join(r.text)==null)
                    throw new InvalidDataException();
                // Comme Spawn, une reconnexion en ville repart du parc.
                var arriving=world.Person(r.text);
                if(world.VisitZone(arriving.pos)!=0){arriving.pos=Station.Park;arriving.yaw=180;}
                p.id=r.text;active.Add(new Presence{id=p.id}); Notice("Un membre a rejoint le quartier"); return;
            }
            if(r.number<=p.last) return;
            p.last=r.number;
            if(r.verb=="buy" || r.verb=="basket")
            {
                int product=r.verb=="basket"?-1-r.a:r.a;
                if(p.purchases.Repeats(product,r.b,Time.unscaledTime))
                {
                    p.Send(new Snapshot{ticket=r.number,note="Attends la fin de l’achat",sequence=world.revision});
                    return;
                }
                p.purchases.Remember(product,r.b,Time.unscaledTime);
            }
            var member=world.Person(p.id);
            string result=Apply(member,r);
            if(r.verb!="walk")
            {
                p.Send(new Snapshot{note=result==null?"OK":result,ticket=r.number,sequence=world.revision});
            }
        }
        void Receive(Snapshot s)
        {
            if(s==null) throw new InvalidDataException();
            if(s.ticket>0)
            {
                if(!pending.ContainsKey(s.ticket)) return;
                if(s.note!="OK")
                {
                    var failed=pending[s.ticket]; pending.Remove(s.ticket);
                    Notice(s.note,true);
                    if(failed.verb=="bed" && page==Page.Sleep)To(Page.None);
                }
                else confirmed.Enqueue(s);
                return;
            }
            if(s.world==null || s.online==null) return;
            if(s.world.version!=(s.world.loft?2:1))throw new InvalidDataException();
            var old=Self;
            bool wasNight=world!=null&&world.Night;
            world=s.world; me=world.Person(identity);
            active.Clear();active.AddRange(s.online);
            if(me==null || Self==null) throw new InvalidDataException();
            if(joining) {joining=false;profile=guestIndex;Enter();}
            else
            {
                bool changed=old!=null && old.seated!=Self.seated;
                int blocked=world.BlockedVenue(me.pos,player.position);
                if(changed) Warp(me.pos,me.yaw);
                // Si l'entrée prédite côté invité atteint l'hôte juste après 5 h,
                // ramener sa capsule au parvis et non dans les montants de la grille.
                else if(blocked!=0)
                {
                    Warp(forecourts[blocked],player.eulerAngles.y);
                    wish=Vector3.zero;
                }
                if(page==Page.Sleep && !Self.asleep && ((old!=null && old.asleep) || wasNight&&!world.Night))To(Page.None);
                if(wasNight&&!world.Night)sound.Play(Cue.Wake);
                if(lastRevision!=world.revision) RefreshMap();
            }
            while(confirmed.Count>0 && confirmed.Peek().sequence<=world.revision)
            {
                var ticket=confirmed.Dequeue().ticket;
                if(!pending.Remove(ticket,out var accepted))continue;
                switch(accepted.verb)
                {
                    case "shop":
                        if(InWorld && AtCounter(player.position,accepted.a)){shopIndex=accepted.a;To(Page.Shop);}
                        else Act("leave");
                        break;
                    case "renovate": if(page==Page.Renovation)To(ManagementPage);Notice("Logement rénové");break;
                    case "org": if(page==Page.Org)To(creating?Page.Desk:ManagementPage);break;
                    case "relocate":
                    case "place": if(placing==accepted.a)CancelPlace();break;
                    case "look":
                        if(page==Page.Style){To(Page.None); Notice("Tenue enregistrée");}
                        break;
                    case "roof": ArriveRoof();break;
                    case "withdraw": DrumFeedback(accepted.a);break;
                    case "basket": Paid(accepted.a,accepted.b==1);break;
                    case "buy":
                        PurchaseFeedback(accepted.a,accepted.b==1);
                        if(!world.ShopOpen && page==Page.Shop)To(Page.None);
                        break;
                    case "bed":
                        if(page==Page.Sleep && !Self.asleep)To(Page.None);
                        break;
                }
                ActionSound(accepted);
            }
        }
        bool Waiting(string verb)
        {
            foreach(var r in pending.Values)if(r.verb==verb)return true;
            return false;
        }
        bool Buying(int kind,int mode)
        {
            foreach(var r in pending.Values)
                if(r.verb=="buy" && r.a==kind && r.b==mode)return true;
            return false;
        }
        int lastRevision=-1;
        void Network()
        {
            if(!party.Visiting&&!party.Hosting) return;
            try
            {
                bool send=Time.unscaledTime>=netAt;
                if(send) netAt=Time.unscaledTime+.075f;
                if(joining&&Time.unscaledTime>waitUntil) throw new TimeoutException();
                if(send && Running && party.Visiting && !Self.seated && !Self.asleep)
                    Act("walk",point:player.position,angle:player.eulerAngles.y);
                if(send&&Running&&party.Hosting)Self.pocket=EquippedPocket;
                var snap=send&&party.Hosting ? new Snapshot{world=world,online=active}:null;
                party.Tick(Handle,Receive,id=>{
                    active.RemoveAll(a=>a.id==id);shopping.Remove(id);
                    Notice("Un membre est parti"); TryRest();
                },snap);
            }
            catch(Exception e)
            {
                Debug.LogWarning("Session locale • "+e.Message);
                QuitWorld(); Notice("Session locale terminée",true);
            }
        }
        bool Act(string verb,int a=0,int b=0,int c=0,string text=null,Vector3 point=default,float angle=0,List<Decal> decals=null)
        {
            if(party.Visiting && verb!="walk")
            {
                if(verb=="basket" && CheckoutBusy)return false;
                if(verb=="buy" && Buying(a,b))return false;
                if((verb=="roof" || verb=="withdraw" || verb=="shop" || verb=="renovate" || verb=="org" || verb=="place" || verb=="relocate" || verb=="sit" || verb=="look") && Waiting(verb))return false;
                // Même flux TCP. La position de l'action doit arriver avant l'action elle-même.
                if(Running && !Self.seated && !Self.asleep && !Act("walk",point:player.position,angle:player.eulerAngles.y)) return false;
            }
            if(verb=="walk"){a=crouched?1:0;b=EquippedPocket;}
            var r=new Request{verb=verb,a=a,b=b,c=c,text=text,point=point,angle=angle,decals=decals,number=++edition};
            if(party.Visiting)
            {
                try { party.Send(r); if(verb!="walk")pending.Add(r.number,r); return true; }
                catch(Exception) {Notice("Connexion interrompue",true);return false;}
            }
            var error=Apply(me,r);
            if(error!=null) {Notice(error,true);return false;}
            ActionSound(r);
            return true;
        }
        static float Distance(Vector3 a,Vector3 b) {a.y=b.y=0;return Vector3.Distance(a,b);}
        static bool Home(Vector3 p) => Rooms.IsLoft ? Station.Upstairs(p) : Access.InHome(p);
        static bool Shop(Vector3 p) => Access.InShop(p);
        static Vector3 NurseryTill=>CityPlan.DoorLots[CityPlan.Nursery].Front+V(0,0,-5.82f);
        static bool AtNursery(Vector3 pos)
        {
            var d=pos-NurseryTill;
            return Rooms.IsLoft && Mathf.Abs(d.x)<=1.03f && Mathf.Abs(d.y)<1.6f && d.z>=.04f && d.z<=2.12f;
        }
        static bool AtCounter(Vector3 pos,int shop) => shop==World.GreenShop?AtNursery(pos):shop==0 ? Shop(pos)&&Distance(pos,Rooms.Vendor)<=3.1f :
            shop==1 && (Rooms.IsLoft ?
                pos.z>=29.82f && pos.z<=31.16f && Mathf.Abs(pos.x+5)<=1.63f && pos.y<1.6f :
                pos.z<=26.1f && pos.z>=23.95f && Distance(pos,Street.DecorVendor)<=2.9f);
        static bool ReachDesk(Member m) => Home(m.pos)&&Distance(m.pos,Rooms.Table)<2.55f;

        // Dans les anciens appartements, le terminal est toujours sur la table.
        Page ManagementPage=>world.loft?Page.Tablet:Page.Desk;
        bool ReachManagement(Member m)=>world.loft?ReachTablet(m):ReachDesk(m);
        bool ReachTablet(Member m)=>world.loft && world.unlocked && world.org!="" &&
            Station.Upstairs(m.pos) && Distance(m.pos,Station.Tablet)<1.85f &&
            !Physics.Linecast(m.pos+Vector3.up*1.45f,Station.Tablet+Vector3.right*.02f,~4,QueryTriggerInteraction.Ignore);

        string Apply(Member m,Request r)
        {
            var status=Here(m.id);
            string error=null;
            const string denied="Action indisponible";
            if(status==null || !World.Finite(r.point) || !World.Finite(r.angle) || Mathf.Abs(r.angle)>100000) return denied;
            if(r.verb=="walk")
            {
                if(!status.asleep&&!status.seated&&SafePoint(r.point) && (!Home(r.point)||world.unlocked)
                    && world.BlockedVenue(m.pos,r.point)==0
                    && (!world.DrumTrial || world.VisitZone(m.pos)==world.VisitZone(r.point) ||
                        (r.point-Station.Park).sqrMagnitude<.25f))
                {
                    m.pos=r.point;m.yaw=r.angle;status.crouched=r.a==1;
                    // Le joueur ne peut désigner qu’une poche de son propre inventaire.
                    status.pocket=r.b>=1 && r.b<=9 && world.Occupied(m,r.b-1)?r.b:0;
                }
                return null;
            }
            var item=world.items.Find(it=>it.id==r.a);
            switch(r.verb)
            {
                case "roof":
                    if(status.seated || status.asleep || !TakePassage(m,(Passage)r.a))return denied;
                    break;
                case "open":
                    if(world.loft ? !Station.AtGate(m.pos) : Distance(m.pos,DoorPoint)>2.9f) return denied;
                    world.unlocked=true;break;
                case "sit":
                    if(!ReachDesk(m)||(!status.seated&&active.Exists(a=>a.seated))) return "Siège indisponible";
                    status.seated=!status.seated;status.crouched=false;
                    m.pos=world.loft ? (status.seated?Station.Seat:Station.Stand) : status.seated?new Vector3(-8.65f,0,-9.44f):new Vector3(-7.29f,.05f,-9.67f);
                    m.yaw=0;
                    if(m==me) Warp(m.pos,0);break;
                case "org":
                    if(!(r.c==0?ReachDesk(m):ReachManagement(m))||!m.Allows(Member.Branding)||string.IsNullOrWhiteSpace(r.text)||r.text.Length>24||
                        !Decal.ValidSet(r.decals)||r.a<0 || r.a>3 || r.b<0 || r.b>4 || (r.c==0 && world.org!="") || (r.c!=0 && world.org=="")) return denied;
                    if(world.org=="")world.owner=m.id;
                    world.org=r.text.Trim();world.emblem=r.a;world.ink=r.b;
                    world.decals=r.decals==null?new List<Decal>():new List<Decal>(r.decals);break;
                case "look":
                    if(!ByWardrobe(m)|| !Wardrobe.IsValid(r.a))return denied;
                    m.look=r.a;break;
                case "rights":
                    if(!ReachManagement(m)||m.id!=world.owner||r.text==world.owner) return denied;
                    var guest=world.Person(r.text);
                    if(guest==null||world.org==""||!(r.a==0||r.a==Member.Branding||r.a==Member.Funds||r.a==Member.Furniture))return denied;
                    guest.Toggle(r.a);break;
                case "renovate":
                    if(!ReachManagement(m))return denied;
                    error=world.Renovate(m,r.b,r.a);break;
                case "cash":
                    if(!ReachDesk(m)||world.org=="") return denied;
                    error=world.Transfer(m,r.a);break;
                case "shop":
                    if(!AtCounter(m.pos,r.a)||!world.ShopOpen) return "Le magasin est fermé";
                    shopping[m.id]=r.a;if(r.a==0)world.visited=true;break;
                case "leave": shopping.Remove(m.id);return null;
                case "basket":
                    if(!shopping.TryGetValue(m.id,out int store)||store!=r.a||!AtCounter(m.pos,store)
                       || (r.b!=0 && r.b!=1))return denied;
                    error=world.Checkout(m,store,r.text,r.b==1);
                    if(error==null&&!world.ShopOpen)shopping.Remove(m.id);
                    break;
                case "buy":
                    if(!shopping.TryGetValue(m.id,out int counter)||!AtCounter(m.pos,counter)
                       || r.a<0 || r.a>=World.Names.Length || r.a/World.DecorStart!=counter
                       || (r.b!=0 && r.b!=1))return denied;
                    error=world.Buy(m,r.a,r.b==1);
                    if(error==null&&!world.ShopOpen) shopping.Remove(m.id);
                    break;
                case "withdraw":
                    if(status.seated || status.asleep || !NearDrum(m.pos))return denied;
                    error=world.WithdrawLoose(m,r.a,r.b);break;
                case "move": error=r.a==0?world.MoveLoose(m,r.b):world.Move(m,item,r.b);break;
                case "relocate":
                    if(item==null || item.kind!=0 || !Home(m.pos) || Distance(m.pos,item.pos)>4.25f ||
                        Distance(m.pos,r.point)>4.25f || OverlapsPlayer(r.point,r.angle,0))return denied;
                    if(r.c!=item.change)return "L’étagère a changé, réessaie";
                    if(!CanSeePlacement(m.pos,status.crouched,item.pos,0,0,item.id) ||
                       !CanSeePlacement(m.pos,status.crouched,r.point,0,0,item.id))return "La vue est bloquée";
                    error=world.MoveRack(m,item,r.point,r.angle,active);break;
                case "place":
                    if(item==null||!Home(m.pos)||Distance(m.pos,r.point)>4.25f||OverlapsPlayer(r.point,r.angle,item.kind))return denied;
                    if(!CanSeePlacement(m.pos,status.crouched,r.point,item.kind,r.b))return "La vue est bloquée";
                    error=world.Place(m,item,r.point,r.angle,r.b,active);break;
                case "take":
                    if(item==null||!Home(m.pos)||Distance(m.pos,InteractionPoint(item))>3.2f) return denied;
                    if(item.support!=0 && !CanSeePlacement(m.pos,status.crouched,InteractionPoint(item),0,0,item.support))return denied;
                    error=world.Take(m,item);break;
                case "bed":
                    if(r.a==0){status.asleep=false;return null;}
                    if(!Home(m.pos)||Distance(m.pos,Rooms.Bed)>2.45f || !world.Night) return "Coucher dès 22 h";
                    status.asleep=true;TryRest();break;
                default:return denied;
            }
            if(error==null)
            {
                world.revision++;
                RefreshMap();
                Save(false);
            }
            return error;
        }
        void TryRest()
        {
            if(!world.Night || active.FindAll(a=>a.asleep).Count<World.Quorum(active.Count)) return;
            if(world.minute>=1320 && world.day<World.MaxDay) world.day++;
            world.minute=420;world.slept=true;world.revision++;
            Wake(); RefreshMap(); Save(false);
            Notice("7 h • Une nouvelle journée commence");
        }
        void Wake()
        {
            foreach(var a in active)a.asleep=false;
            sound.Play(Cue.Wake);
            if(page==Page.Sleep)To(Page.None);
        }
        bool OverlapsPlayer(Vector3 pos,float yaw,int type)
        {
            foreach(var a in active)
            {
                var p=Quaternion.Euler(0,-yaw,0)*(world.Person(a.id).pos-pos);
                // Un visiteur du quai sous le studio n’occupe pas son plancher.
                if(p.y >= World.Size[type].y || p.y+(a.crouched?1.28f:1.8f)<=0)continue;
                if(Mathf.Abs(p.x)<World.Size[type].x*.5f+.32f && Mathf.Abs(p.z)<World.Size[type].z*.5f+.32f) return true;
            }
            return false;
        }
        void Update()
        {
            Network();
            float dt=Mathf.Min(Time.unscaledDeltaTime,.08f);
            if(!artReview)simTime+=dt;
            if(!artReview && Running && !Paused && !party.Visiting)
            {
                bool open=world.ShopOpen;
                world.Advance(Mathf.Min(.5f,Time.unscaledDeltaTime));
                if(open!=world.ShopOpen){ if(world.ShopOpen) Wake(); RefreshMap(); }
                if(Time.unscaledTime>=saveAt){Save(false);saveAt=Time.unscaledTime+55;}
            }
            // Laisser le joueur consulter l’entrée qu’il vient de sélectionner.
            // Le guidage se termine à l’arrivée dès la fermeture du plan.
            if(Running && page!=Page.Overview && ((destination==1 && Home(player.position)) || (destination==2 && Shop(player.position)) || (destination==3 && AtCounter(player.position,1))
                || (!world.ShopOpen && (destination==2||destination==3) && Distance(player.position,MapGoal(destination))<.71f)
                || (VisitAddress(destination) && UnderHall(player.position,destination))
                || (destination==RoofId && (world.OnRoof(player.position)||Rooftop.AtStreet(player.position)||world.InVilla(player.position)==1))
                || (destination==RocksId && (Rooftop.AtStreet(player.position,2)||world.InVilla(player.position)==2))
                || (destination>3 && destination!=RoofId && destination!=RocksId && Distance(player.position,MapGoal(destination))<1.4f)))
                destination=0;
            if(Running && page==Page.Drum && (!world.DrumTrial||!NearDrum(player.position)||!world.ShopOpen))To(Page.None);
            if(Running && page==Page.Rack && !CanBrowseRack())To(Page.None);
            if(queuedStyle>=0){SelectStyle(queuedStyle);queuedStyle=-1;}
            else if(!automated && !away && Time.frameCount>resumeFrame)
            {
                if(Key(KeyCode.F9))SwitchInterface(Down(KeyCode.LeftShift,KeyCode.RightShift)?-1:1);
                else if((page==Page.Home || page==Page.Pause || InWorld) && Key(KeyCode.F7))
                    SelectStyle(ArtPass.Next(Down(KeyCode.LeftShift,KeyCode.RightShift)?-1:1));
                else Controls(dt);
            }
            View(dt);
            UpdateContacts();
            UpdateTag();
            PrepareVeil();
            UpdateProducts();
        }
    }
}
