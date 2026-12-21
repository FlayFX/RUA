using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        GameObject ghost;
        Furnishing aimed;
        int placing, shelf;
        float turn;
        bool snap=true, legal;
        void CancelPlace()
        {
            ShowGuide(false);
            if(movingRack)EndRackMove();
            if(ghost){ghost.SetActive(false);Destroy(ghost);}
            ghost=null;placing=0;legal=false;
        }
        void StartPlace(Furnishing i)
        {
            if(!Home(player.position)) {Notice("Rejoins ton appartement pour aménager",true);return;}
            if(!me.Allows(Member.Furniture)){Notice("Aménagement désactivé",true);return;}
            To(Page.None);
            CancelPlace();
            ShowGuide(true);
            ghost=Rooms.Furniture(i.kind,map);
            ghost.GetComponent<Collider>().enabled=false;
            placing=i.id;turn=0;
            if(i.kind==0 && i.slot==Furnishing.Placed)BeginRackMove(i);
            if(pitch<19)pitch=28;
            Preview(false);
        }
        Ray Aim => new Ray(cam.transform.position,cam.transform.forward);
        int HitItem(out RaycastHit result)
        {
            if(Physics.Raycast(Aim,out result,screenView==0?4.5f:7.6f,~4))
            {
                foreach(var pair in decor) if(result.collider.gameObject==pair.Value)
                {
                    // A shelf collider surrounds its cargo. Pick cargo in the same ray first.
                    int pick=pair.Key;float best=result.distance+.64f;
                    foreach(var box in world.items)
                    {
                        if(box.support!=pair.Key || !decor.TryGetValue(box.id,out var obj))continue;
                        if(obj.GetComponent<Collider>().Raycast(Aim,out var behind,best))
                        {pick=box.id;best=behind.distance;result=behind;}
                    }
                    return pick;
                }
            }
            return 0;
        }
        void Preview(bool respond=true)
        {
            if(!Home(player.position)){CancelPlace();FindFocus();return;}
            var i=world.items.Find(x=>x.id==placing && (movingRack?
                x.slot==Furnishing.Placed&&x.kind==0&&rackRevision==x.change:
                x.slot>=0&&x.holder==identity));
            if(i==null){if(movingRack)Notice("La pièce a changé • déplacement annulé",true);CancelPlace();return;}
            if(!me.Allows(Member.Furniture)){CancelPlace();Notice("Aménagement désactivé",true);return;}
            if(Key(KeyCode.G)){snap=!snap;ShowGuide(true);}
            if(respond && Key(KeyCode.R)) turn=Mathf.Repeat(turn+(Input.GetKey(KeyCode.LeftShift)?15:90),360);
            var point=player.position+player.forward*2.45f;
            var ray=Aim;
            if(ray.direction.y<-.035f) point=ray.GetPoint((world.FloorY-ray.origin.y)/ray.direction.y);
            point=player.position+Vector3.ClampMagnitude(point-player.position,3.75f);
            point.y=world.FloorY;
            if(snap)point=V(Mathf.Round(point.x*4)*.25f,world.FloorY,Mathf.Round(point.z*4)*.25f);
            shelf=0;
            float yaw=turn;
            if(i.kind==1)
            {
                int id=HitItem(out var hit);
                var rack=world.items.Find(x=>x.id==id&&x.kind==0);
                if(rack!=null)
                {
                    var tr=decor[id].transform;
                    var local=tr.InverseTransformPoint(hit.point);
                    float height=.18f+.52f*Mathf.Clamp(Mathf.RoundToInt((local.y-.33f)/.52f),0,3);
                    point=tr.TransformPoint(V(local.x<0?-.31f:.31f,height,0));
                    yaw=rack.yaw;shelf=id;
                }
            }
            if(world.loft && shelf==0)point=StudioFloor.AgainstWall(point,i.kind,yaw);
            ghost.transform.SetPositionAndRotation(point,Quaternion.Euler(0,yaw,0));
            turnForPlacement=yaw;
            bool far=Distance(player.position,point)>4.25f || movingRack&&Distance(player.position,i.pos)>4.25f;
            bool blocked=OverlapsPlayer(point,yaw,i.kind);
            bool fits=!far && Home(player.position) && !blocked && world.Fits(i.kind,point,yaw,shelf,movingRack?i.id:0);
            bool clear=fits && world.KeepsAccess(i.kind,point,yaw,shelf,movingRack?i.id:0,active);
            legal=clear && CanSeePlacement(player.position,crouched,point,i.kind,shelf,movingRack?i.id:0)
                && (!movingRack||CanSeePlacement(player.position,crouched,i.pos,0,0,i.id));
            placeTip=far?"Rapproche-toi du meuble":blocked?"Un joueur se trouve ici":
                !fits?(shelf!=0?"Case occupée":"Vise un espace libre"):
                !clear?"Laisse un passage libre":
                !legal?"La vue est bloquée • change d’angle":
                shelf!=0?"Ranger sur l’étagère":"Placer ici";
            if(respond && !automated && (Input.GetMouseButtonDown(0)||Key(KeyCode.F))) ConfirmPlacement();
        }

        int closedVenue;
        void FindFocus()
        {
            var pos=player.position;
            aimed=null;tip="";focus="";closedVenue=0;
            if(Self.seated){focus="desk";tip="Table des affaires";return;}
            if(FindPassage(pos))return;
            if(!world.unlocked && (world.loft?Station.AtGate(pos):Distance(pos,DoorPoint)<2.85f)){focus="open";tip=world.loft?"Récupérer le studio 12":"Déverrouiller le n° 12";return;}
            if(world.loft)
                foreach(int venue in CityPlan.TimedDoors)
                    if(!world.DoorOpen(venue)&&(Street.GateClosed(venue)||CityPlan.OnThreshold(guideLots[venue],pos))&&Distance(pos,guideLots[venue].Front)<2.5f)
                    {
                        tip=guideNames[venue]+(CityPlan.Evening(venue)?"   •   23 h – 5 h":"   •   7 h – 22 h");
                        closedVenue=venue;
                        return;
                    }
            if(!world.ShopOpen && Distance(pos,V(6,0,6))<2.3f && !Shop(pos)){tip="F-Market fermé   •   7 h – 22 h";return;}
            if(!world.ShopOpen && Rooms.IsLoft && Distance(pos,Street.DecorFront)<2.3f && !Access.InDecor(pos))
            {tip="Décorative fermé   •   7 h – 22 h";return;}
            if(AtCounter(pos,1)){if(world.ShopOpen)focus="deco";tip=world.ShopOpen?"Décorative · Voir les objets":"Décorative fermé   •   7 h – 22 h";return;}
            if(Shop(pos)&&Distance(pos,Rooms.Vendor)<2.9f && world.ShopOpen){focus="shop";tip="Parler au vendeur";return;}
            if(AtNursery(pos))
            {
                if(world.ShopOpen)focus="nursery";
                tip=world.ShopOpen?"Les Serres · Pots et supports":"Les Serres fermées   •   7 h – 22 h";
                return;
            }
            if(world.DrumTrial && world.ShopOpen && NearDrum(pos))
            {focus="drum";tip=DrumHint;return;}
            if(!Home(pos))return;
            int id=HitItem(out _);
            aimed=world.items.Find(x=>x.id==id && Distance(pos,InteractionPoint(x))<3.1f);
            if(aimed!=null && aimed.kind==0){focus="rack";tip="Ouvrir l’étagère";return;}
            if(aimed!=null){focus="take";tip="Reprendre • "+World.Names[aimed.kind];return;}
            if(ReachTablet(me) && Vector3.Dot(cam.transform.forward,(Station.Tablet-cam.transform.position).normalized)>.74f)
            {focus="tablet";tip="Tablette murale";return;}
            if(Delivered!=null && Distance(pos,ParcelPoint)<1.65f){focus="delivery";tip="Retirer une livraison";return;}
            if(ByWardrobe(me)){focus="style";tip="Changer de tenue";return;}
            if(Distance(pos,Rooms.Bed)<(world.loft?1.65f:2.2f) && pos.z<(world.loft?-26.6f:-10.4f)){focus="bed";tip=world.Night?"Dormir jusqu’à 7 h":"Lit double   •   Dès 22 h";return;}
            if(ReachDesk(me)){focus="desk";tip="Table des affaires";return;}
        }
        bool creating;
        void Draft()
        {
            creating=world.org=="";
            orgDraft=world.org==""?"Casa Luz":world.org;
            badge=world.emblem;tone=world.ink;StartDesign();To(Page.Org);
        }
        void Use()
        {
            if(focus!=""&&avatar)avatar.Reach();
            switch(focus)
            {
                case "open": if(Act("open")) Notice(world.loft?"Studio 12 débloqué   ·   Monte l’escalier":"Appartement débloqué");break;
                case "villa": Act("roof",(int)Passage.FrontDoor);break;
                case "roof": Act("roof",(int)Passage.ToRoof);break;
                case "downstairs": Act("roof",(int)Passage.FromRoof);break;
                case "street": Act("roof",(int)Passage.ToStreet);break;
                case "drum": BeginDrum();To(Page.Drum);break;
                case "rack": rackId=aimed.id;To(Page.Rack);break;
                case "take": Act("take",aimed.id);break;
                case "delivery": Act("take",Delivered.id);break;
                case "style": TryOn();break;
                case "bed":
                    if(!world.Night){To(Page.Sleep);break;}
                    if(Act("bed",1)&&(Self.asleep||party.Visiting)) To(Page.Sleep);
                    break;
                case "tablet": if(ReachTablet(me))To(Page.Tablet);break;
                case "desk": if(world.org=="")Draft();else To(Page.Desk);break;
                case "nursery":
                case "deco":
                case "shop":
                    delivering=false;shopIndex=focus=="nursery"?World.GreenShop:focus=="deco"?1:0;
                    if(Act("shop",shopIndex)&&!party.Visiting) To(Page.Shop);
                    break;
            }
        }
        void Back()
        {
            if(page==Page.Overview){To(overviewReturn);return;}
            if(page==Page.Archives || page==Page.ArchiveConfirm){To(Page.Worlds);return;}
            if(page==Page.Disk){quitting=false;To(Page.Pause);return;}
            if(page==Page.Members||page==Page.Renovation||(page==Page.Org&&!creating&&world.loft))
            {To(ManagementPage);return;}
            if(page==Page.Options){CancelSettings();To(back);return;}
            if(page==Page.Guide){To(back);return;}
            if(!Running) {if(!joining)To(Page.Home);return;}
            if(page==Page.Sleep && (Self.asleep||party.Visiting)) Act("bed",0);
            if(page==Page.None && ghost){CancelPlace();return;}
            if(page==Page.None) To(Page.Pause);
            else To(Page.None);
        }

        static bool Key(KeyCode key)=>Input.GetKeyDown(key);
        static bool Down(KeyCode a,KeyCode b)=>Input.GetKey(a)||Input.GetKey(b);
        void MovePlayer(float dt,Vector3 target,bool jump)
        {
            wish=Vector3.MoveTowards(wish,target,dt*29);
            if(motor.isGrounded && velocityY<0)velocityY=-2;
            if(motor.isGrounded && !crouched && jump)velocityY=5.7f;
            velocityY-=16*dt;
            var old=player.position;
            var collision=motor.Move((wish+Vector3.up*velocityY)*dt);
            if((collision&CollisionFlags.Above)!=0 && velocityY>0)velocityY=0;
            lastWalk=Distance(player.position,old)/Mathf.Max(.001f,dt);
            if(world.BlockedVenue(old,player.position)!=0||!SafePoint(player.position))
            {
                lastWalk=0;
                if(SafePoint(old))Warp(old,player.eulerAngles.y);
                else Warp(world.loft?Station.Park:V(-6,.05f,-3.35f),180);
            }
            if(motor.isGrounded)
            {
                float prev=stride;
                stride+=lastWalk*dt;
                if((int)(prev/1.48f)!=(int)(stride/1.48f))Sound(2);
            }
        }

        void Controls(float dt)
        {
            if(Key(KeyCode.Escape)){Back();return;}
            if(FullMenu){MenuCommands();return;}
            if(!Running)return;
            if(page==Page.Overview)
            {
                if(Key(KeyCode.P)||Key(KeyCode.M))Back();
                else if(Key(KeyCode.Home))ResetOverview();
                return;
            }
            if(world.loft && (InWorld || page==Page.Phone) && Key(KeyCode.P)){OpenOverview();return;}
            if(page==Page.Phone&&Key(KeyCode.M)){Back();return;}
            if(Key(KeyCode.Tab)||Key(KeyCode.I))
            {
                if(Inspecting){To(Page.None);return;}
                if(InWorld){To(Page.Inventory);return;}
            }
            if(Inspecting)PocketInput();
            if(!InWorld){lastWalk=0;return;}
            if(Cursor.lockState!=CursorLockMode.Locked)
            {
                if(Input.GetMouseButtonDown(0))To(Page.None);
                return;
            }
            if(Key(KeyCode.KeypadPlus)||Key(KeyCode.KeypadMinus))
            {
                fov=Mathf.Clamp(fov+(Key(KeyCode.KeypadPlus)?2:-2),MinFov,MaxFov);
                Notice("Champ de vision   "+Mathf.RoundToInt(fov)+"°");
                OptionsSave();
            }
            if(Key(KeyCode.F5))screenView=(screenView+1)%3;
            if(Key(KeyCode.M)){To(Page.Phone);return;}
            if(Key(KeyCode.F1)){To(Page.Guide);return;}
            if(Key(KeyCode.F6)&&!party.Visiting) Save();
            if(Key(KeyCode.F8)&&!party.Visiting&&!world.Night)
            {
                world.minute=1320;world.revision++;RefreshMap();
                Notice("Essai • Horloge avancée à 22 h");
            }
            if(Key(KeyCode.T)&&ReachDesk(me))
            {
                Act("sit");return;
            }
            player.Rotate(Vector3.up*Input.GetAxisRaw("Mouse X")*sensitivity);
            pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*sensitivity*(invertY?-1:1),-75,76);
            if(!Self.seated && !Self.asleep)
            {
                bool duck=Down(KeyCode.C,KeyCode.LeftControl);
                if(!duck&&crouched)
                    duck=Physics.CheckCapsule(player.position+Vector3.up*1.02f,player.position+Vector3.up*1.53f,.26f,~4,QueryTriggerInteraction.Ignore);
                crouched=duck;
                if(!party.Visiting)Self.crouched=crouched;
                motor.height=crouched?1.28f:1.8f;
                motor.center=Vector3.up*(motor.height/2);
                Vector3 axes=V((Input.GetKey(KeyCode.D)?1:0)-(Down(KeyCode.A,KeyCode.Q)?1:0),0,
                    (Down(KeyCode.W,KeyCode.Z)?1:0)-(Input.GetKey(KeyCode.S)?1:0));
                float speed=crouched?1.9f:Input.GetKey(KeyCode.LeftShift)?5.9f:3.45f;
                MovePlayer(dt,player.TransformDirection(axes.normalized)*speed,Key(KeyCode.Space));
            }
            else lastWalk=0;
            me.pos=player.position;me.yaw=player.eulerAngles.y;
            if(ghost)
            {
                if(Input.GetMouseButtonDown(1))CancelPlace();else Preview();
                return;
            }
            for(int k=0;k<9;k++)if(Key((KeyCode)((int)KeyCode.Alpha1+k)))selection=k;
            float wheel=Input.mouseScrollDelta.y;
            if(wheel!=0)selection=(selection+9-(wheel>0?1:-1))%9;
            FindFocus();
            if(Key(KeyCode.R)&&focus=="rack"){StartPlace(aimed);return;}
            if(Key(KeyCode.F)||Key(KeyCode.E))Use();
            else if(Input.GetMouseButtonDown(0))
            {
                var i=world.At(identity,selection);
                if(i!=null)StartPlace(i);else if(focus!="")Use();
            }
        }
    }
}
