using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Porto
{
    public sealed partial class Rua
    {
        Transform player, map;
        CharacterController motor;
        Camera cam;
        Light sun;
        Material sky;
        HarbourAudio sound;
        float pitch, velocityY, stride, lastWalk;
        Vector3 wish;
        bool crouched;
        Citizen vendor, avatar;
        readonly Citizen[] dayStaff=new Citizen[guideNames.Length];
        readonly Citizen[] walkers=new Citizen[Walks.Length];
        readonly Dictionary<string,Citizen> guests=new Dictionary<string,Citizen>();
        readonly Dictionary<int,GameObject> decor=new Dictionary<int,GameObject>();
        readonly List<GameObject> piles=new List<GameObject>();
        GameObject parcel,closed;
        int lastLook=-1;
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);

        void SetUpView()
        {
            map=new GameObject("Quai da Luz").transform;
            cam=new GameObject("Caméra").AddComponent<Camera>();
            cam.tag="MainCamera"; cam.nearClipPlane=.045f;cam.farClipPlane=210;
            cam.gameObject.AddComponent<AudioListener>();
            var settings=cam.GetUniversalAdditionalCameraData();
            settings.renderPostProcessing=true; settings.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            settings.antialiasingQuality=AntialiasingQuality.High;
            var volume=cam.gameObject.AddComponent<Volume>();
            volume.isGlobal=true;
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();
            color=profile.Add<ColorAdjustments>(true);
            vignette=profile.Add<Vignette>(true);
            vignette.smoothness.value=.46f;
            bloom=profile.Add<Bloom>(true);
            bloom.threshold.value=1.05f;
            volume.sharedProfile=profile;
            sky=new Material(Resources.Load<Shader>("Ceu"));
            RenderSettings.skybox=sky;
            RenderSettings.fog=true; RenderSettings.fogMode=FogMode.ExponentialSquared;
            sun=new GameObject("Soleil").AddComponent<Light>();
            sun.type=LightType.Directional; sun.shadows=LightShadows.Soft;
            sun.shadowBias=.045f;sun.shadowNormalBias=.29f;
            RenderSettings.sun=sun;
            BuildScenery();
            for(int j=0;j<CentrePhases.Length;j++) walkers[j]=Citizen.Create(map,2+j);
            closed=Access.MakeGate();
            var money=new Material(Resources.Load<Material>("Solid")){color=new Color(.35f,.6f,.37f)};
            var paper=new Material(money){color=new Color(1,.85f,.56f)};
            for(int i=0;i<8;i++)
            {
                var stack=GameObject.CreatePrimitive(PrimitiveType.Cube);
                stack.name="Liasse";stack.transform.position=Rooms.Table+V(i%3*.17f-.17f,.028f+.034f*(i/3),0);
                stack.transform.rotation=Quaternion.Euler(0,5*i,0);
                stack.transform.localScale=V(.15f,.031f,.084f);
                stack.GetComponent<Renderer>().sharedMaterial=money;
                stack.GetComponent<Collider>().enabled=false;
                var band=GameObject.CreatePrimitive(PrimitiveType.Cube);
                band.transform.SetParent(stack.transform,false);band.transform.localScale=V(.26f,1.05f,1.05f);
                band.GetComponent<Renderer>().sharedMaterial=paper;
                band.GetComponent<Collider>().enabled=false;
                piles.Add(stack);stack.SetActive(false);
            }
            player=new GameObject("Joueur local").transform;
            motor=Access.AddMotor(player.gameObject);
            player.gameObject.SetActive(false);
            sound=new HarbourAudio(gameObject);
        }
        static Material Tint(Color color)
        {
            var m=new Material(Resources.Load<Material>("Glass"));
            m.color=color;return m;
        }

        void Sound(int kind)
        {
            if(kind==2)
            {
                bool indoor=Home(player.position)||Shop(player.position)||Access.InDecor(player.position)||
                    (world!=null && world.InVilla(player.position)!=0);
                if(!indoor&&world!=null&&world.loft)
                    foreach(int id in PublicAddresses)
                        if(id!=TaxiId&&UnderHall(player.position,id)){indoor=true;break;}
                sound.Play(indoor?Cue.IndoorStep:Cue.OutdoorStep,crouched?.6f:1f);
            }
            else sound.Play(kind==1?Cue.Denied:kind==3?Cue.Object:Cue.Click);
        }
        void ActionSound(Request request)
        {
            switch(request.verb)
            {
                case "cash": sound.Play(Cue.Deposit);break;
                case "open": sound.Play(Cue.Key);break;
                case "basket": case "buy": sound.Play(Cue.Buy);break;
                case "take": case "place": case "move": case "look":sound.Play(Cue.Object);break;
                case "bed":if(request.a!=0&&Self.asleep)sound.Play(Cue.Sleep);break;
            }
        }
        void Spawn()
        {
            player.gameObject.SetActive(true);
            RefreshAvatar();
            if(world.loft)
            {
                Warp(Station.Park,180);
                pitch=4;wish=Vector3.zero;
                return;
            }
            var p=me.pos;
            if(Distance(p,V(-8.65f,0,-9.44f))<.24f)p=V(-7.29f,.05f,-9.67f);
            if(!SafePoint(p) || Physics.CheckCapsule(p+V(0,.39f,0),p+V(0,1.48f,0),.25f,~4))
                p=V(-6,.1f,-3.4f);
            Warp(p,me.yaw);
            pitch=4;wish=Vector3.zero;
        }
        bool SafePoint(Vector3 p)=>World.Finite(p) && p.y>-.45f && (world.loft
            ? world.VisitZone(p)!=0 || CityPlan.Free(p,world.unlocked)
            : Mathf.Abs(p.x)<39 && p.y<5 &&
                (Mathf.Abs(p.z)<=6.1f || (p.z>6&&p.z<=26.1f&&p.x<1.05f&&p.x> -38) || (Home(p)&&world.unlocked) || Shop(p)));
        void Warp(Vector3 point,float angle)
        {
            motor.enabled=false;
            player.SetPositionAndRotation(point,Quaternion.Euler(0,angle,0));
            motor.enabled=Self==null||!Self.seated;
            velocityY=0;
            me.pos=point;me.yaw=angle;
        }
        void HideMap()
        {
            EndRenovation();
            Street.SetDecorOpen(true);
            CancelPlace();
            player.gameObject.SetActive(false);
            foreach(var o in decor.Values) Destroy(o);
            decor.Clear();
            studioExit=null;
            foreach(var o in guests.Values) Destroy(o.gameObject);
            guests.Clear();guestHands.Clear();
            parcel.SetActive(false);Access.UpdateGate(closed,true,Vector3.zero); vendor.gameObject.SetActive(true);
            foreach(var p in piles)p.SetActive(false);
            Rooms.Door.gameObject.SetActive(true);
            lastRevision=-1;
        }
        Furnishing Delivered => world.items.Find(i=>i.slot==-2 && i.holder==identity);
        void RefreshMap()
        {
            lastRevision=world.revision;
            if(page!=Page.Renovation)ShowFinish(world.interior);
            Rooms.Door.gameObject.SetActive(!world.unlocked);
            vendor.gameObject.SetActive(world.ShopOpen || page==Page.Shop&&shopIndex==0);
            parcel.SetActive(Delivered!=null);
            for(int i=0;i<piles.Count;i++)
            {
                piles[i].transform.position=Rooms.Table+V(i%3*.17f-.17f,.028f+.034f*(i/3),0);
                piles[i].SetActive(world.table>i*12);
            }
            var gone=new List<int>();
            foreach(var pair in decor) if(!world.items.Exists(i=>i.id==pair.Key&&i.slot==-1)) gone.Add(pair.Key);
            foreach(int id in gone)
            {
                decor[id].SetActive(false);
                Destroy(decor[id]);decor.Remove(id);
                studioExit=null;
            }
            foreach(var i in world.items)
            {
                if(i.slot!=-1) continue;
                var rotation=Quaternion.Euler(0,i.yaw,0);
                if(!decor.TryGetValue(i.id,out var go))
                {
                    decor.Add(i.id,go=Rooms.Furniture(i.kind,scenery));
                    studioExit=null;
                }
                if(go.transform.position!=i.pos||go.transform.rotation!=rotation)studioExit=null;
                go.transform.SetPositionAndRotation(i.pos,rotation);
            }
        }

        void Daylight()
        {
            float hour=page==Page.Style?13.5f:Running?world.minute/60:20.52f;
            float day=Mathf.SmoothStep(0,1,Mathf.InverseLerp(5.6f,7.4f,hour))*Mathf.SmoothStep(0,1,Mathf.InverseLerp(21.4f,19,hour));
            float dusk=1-Mathf.Clamp01(Mathf.Abs(hour-19.2f)*.45f);
            sound.Ambience=ambience;
            sound.Mix(gain,day,Running&&Home(player.position),Running&&(Shop(player.position)||Access.InDecor(player.position)),!Running,Paused,
                (Application.isFocused||!quietBackground)?1f:.1f,Running?Mathf.InverseLerp(18f,38f,Mathf.Abs(player.position.x)):0);
            Street.SetNight(streetLights?1-day*(1-lanternFill):0,streetLights,Mathf.FloorToInt(hour*60+.0001f));
            Rooms.SetNight(1-day);
            Rooms.SetFurnishingLights(Running?world:null,player.position,1-day,Time.unscaledDeltaTime);
            sky.SetFloat("_Day",day); sky.SetFloat("_Dusk",dusk*.85f);
            sun.transform.rotation=Quaternion.Euler(52+14*Mathf.Cos((hour-13)*.25f),-55+(hour-13)*6,0);
            sun.color=Color.Lerp(new Color(.55f,.71f,1),Color.Lerp(new Color(1,.947f,.85f),new Color(1,.57f,.3f),dusk),day);
            sun.intensity=Mathf.Lerp(.29f,1.08f,day);
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=Color.Lerp(new Color(.2f,.26f,.43f),new Color(.67f,.735f,.83f),day);
            RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.15f,.22f,.38f),new Color(.63f,.675f,.73f),day);
            RenderSettings.ambientGroundColor=Color.Lerp(new Color(.18f,.17f,.26f),new Color(.52f,.46f,.415f),day);
            RenderSettings.fogColor=Color.Lerp(new Color(.1f,.18f,.31f),new Color(.59f,.66f,.73f),day);
            if(ArtPass.Level!=0) LightStyle(day);
        }
        readonly Citizen[] danceFloor=new Citizen[6];
        void VenueStaff(Citizen actor,int id)
        {
            if(!actor)return;
            bool open=CityPlan.Evening(id)?Running&&world.VenuesOpen:!Running||world.ShopOpen;
            if(actor.gameObject.activeSelf!=open)actor.gameObject.SetActive(open);
            if(open&&(!Running||(actor.transform.position-player.position).sqrMagnitude<400))
                actor.Pose(0,false);
        }
        void ShowTrial()
        {
            if(!Rooms.IsLoft)return;
            bool show=Running&&world.DrumTrial;
            Rooms.ShowVilla(show?world.InVilla(player.position):0);
            if(Rooms.DrumProp && Rooms.DrumProp.activeSelf!=show)Rooms.DrumProp.SetActive(show);
            if(show) Rooms.TrialDrum.Level((float)DrumUnits/World.SampleUnits);
            if(Rooms.RoofProp && Rooms.RoofProp.activeSelf!=show)Rooms.RoofProp.SetActive(show);
        }
        void View(float dt)
        {
            ShowTrial();
            Daylight();
            if(Running)
            {
                vendor.gameObject.SetActive(world.ShopOpen||page==Page.Shop&&shopIndex==0);
                Access.UpdateDecor(closed,world.ShopOpen||page==Page.Shop&&shopIndex==1,player.position);
                if(world.loft)Street.UpdateGates(world,player.position);
            }
            if(vendor.gameObject.activeSelf)vendor.Pose(0,false);
            foreach(int id in PublicAddresses)VenueStaff(dayStaff[id],id);
            if(Rooms.IsLoft)foreach(var dancer in danceFloor)VenueStaff(dancer,SiloId);
            MoveWalkers(dt);
            if(!Rooms.IsLoft)for(int i=0;i<CentrePhases.Length;i++)
            {
                float rate=1.04f+i%3*.15f;
                float t=Mathf.Repeat(simTime*rate+13.6f*i+16,120);
                var rig=walkers[i];
                if(i==2 || i==7)
                {
                    float p=Mathf.Repeat(t,54);
                    rig.transform.position=V(i==2?-6.56f:-5.52f,.02f,-3+Mathf.PingPong(p,27));
                    rig.transform.rotation=Quaternion.Euler(0,p>27?180:0,0);
                }
                else
                {
                    rig.transform.position=V(-30+Mathf.PingPong(t,60),.02f,(i%2==0?1:-1)*(4.57f+.55f*(i%3)*.7f));
                    rig.transform.rotation=Quaternion.Euler(0,t>60?-90:90,0);
                }
                rig.Pose(rate,false);
            }
            if(!Running)
            {
                cam.fieldOfView=page==Page.Options?fov:59;
                cam.transform.position=V(-7.65f+Mathf.Sin(simTime*.088f)*.44f,2.15f,-3.3f);
                cam.transform.LookAt(V(-15.4f,3.07f,9.16f));return;
            }
            RefreshAvatar();
            if(page==Page.Style){FittingView();return;}
            if(page==Page.Renovation){RenovationView();return;}
            Access.UpdateGate(closed,world.ShopOpen,player.position);
            foreach(var a in active)
            {
                if(a.id==identity)continue;
                var other=world.Person(a.id);
                if(guests.TryGetValue(a.id,out var rig) && rig.Look!=other.look)
                {
                    Destroy(rig.gameObject);guests.Remove(a.id);
                }
                if(!guests.TryGetValue(a.id,out rig))
                {
                    guests.Add(a.id,rig=Citizen.Create(map,other.look));
                    guestHands[a.id]=new HeldModel();
                    rig.transform.position=other.pos;
                }
                rig.gameObject.SetActive(true);
                float dist=Vector3.Distance(rig.transform.position,other.pos);
                rig.transform.position=Vector3.Lerp(rig.transform.position,other.pos,1-Mathf.Exp(-18*dt));
                rig.transform.rotation=Quaternion.Slerp(rig.transform.rotation,Quaternion.Euler(0,other.yaw,0),18*dt);
                var remote=ReadPocket(a);
                rig.Carrying=remote!=null;
                rig.Pose(Mathf.Min(6,dist*13),false,a.seated,null,a.crouched);
                ShowHeld(guestHands[a.id],rig,remote,1,rig.transform.localScale);
            }
            foreach(var pair in guests) if(Here(pair.Key)==null)pair.Value.gameObject.SetActive(false);
            bool sitting=Self.seated;
            float scale=crouched&&!sitting?.72f:1;
            avatar.transform.localScale=proportions;
            Vector3 anchor=player.position+Vector3.up*(sitting?1.26f:scale*1.64f);
            var rot=Quaternion.Euler(pitch,player.eulerAngles.y,0);
            bool first=screenView==0;
            var held=HandItem(me,EquippedPocket-1);
            if(!first)
            {
                Vector3 center=anchor-Vector3.up*.25f;
                Quaternion orbit=screenView==2?Quaternion.Euler(pitch,player.eulerAngles.y+180,0):rot;
                Vector3 ray=orbit*Vector3.back;
                float length=Physics.SphereCast(center,.17f,ray,out var hit,3.1f,~4)?Mathf.Max(.06f,hit.distance-.05f):3.1f;
                float minimum=.82f;
                if(screenView==2 && held!=null)
                {
                    // En face, le bras tendu est plus près de l’objectif que le torse.
                    // Garder le volume de la main et de l’objet dans les deux axes.
                    float halfSpan=Mathf.Max(.58f/cam.aspect,.30f);
                    float tangent=Mathf.Tan((fov-10)*.5f*Mathf.Deg2Rad);
                    minimum=Mathf.Max(minimum,.52f+halfSpan/tangent);
                }
                if(length<minimum)first=true;
                else
                {
                    cam.fieldOfView=fov-10;
                    cam.transform.SetPositionAndRotation(center+length*ray,orbit);
                }
            }
            avatar.Carrying=held!=null;
            avatar.Pose(lastWalk,first,sitting,cam,crouched);
            ShowHeld(myHand,avatar,held,first?0:screenView,proportions);
            if(first)
            {
                cam.fieldOfView=fov;
                cam.transform.SetPositionAndRotation(anchor+player.forward*.085f+Vector3.up*((bob?.017f:0)*Mathf.Sin(stride*6)*Mathf.Clamp01(lastWalk)),rot);
            }
        }
    }
}
