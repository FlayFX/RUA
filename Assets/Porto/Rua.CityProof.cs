using System.Collections;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        sealed partial class StreetRoutes
        {
            // L’itinéraire est calculé hors de la physique. Vérifier ici la place
            // réelle pour un joueur sur chaque liaison, même dans les impasses.
            internal int AuditSpans()
            {
                int blocks=0;
                foreach(var (a,b) in spans)
                {
                    var step=b.at-a.at;
                    Vector3 feet=a.at+Vector3.up*.43f, head=a.at+Vector3.up*1.4f;
                    if(Physics.CheckCapsule(feet,head,.28f,~4,QueryTriggerInteraction.Ignore)||
                        Physics.CapsuleCast(feet,head,.28f,step.normalized,step.magnitude,~4,QueryTriggerInteraction.Ignore))
                    {
                        blocks++;
                        Debug.Log("RUA_LANE_BLOCKED "+a.at+" -> "+b.at);
                    }
                }
                foreach(var crossing in CityPlan.Crossings)
                {
                    var road=System.Array.Find(CityPlan.EastWest,l=>CityPlan.Crosses(crossing,l,false));
                    bool vertical=road.w==0;
                    if(vertical)road=System.Array.Find(CityPlan.NorthSouth,l=>CityPlan.Crosses(crossing,l,true));
                    var across=vertical?Vector3.right:Vector3.forward;
                    var start=V(crossing.x,0,crossing.y)-across*(road.w/2+.72f);
                    var width=road.w+1.44f;
                    bool clear=road.w>0;
                    foreach(float flank in new[]{-.54f,0,.54f})
                    {
                        var foot=start+(vertical?Vector3.forward:Vector3.right)*flank;
                        var low=foot+Vector3.up*.43f;
                        var high=foot+Vector3.up*1.4f;
                        if(Physics.CheckCapsule(low,high,.28f,~4,QueryTriggerInteraction.Ignore)||
                            Physics.CapsuleCast(low,high,.28f,across,width,~4,QueryTriggerInteraction.Ignore))clear=false;
                    }
                    if(clear)continue;
                    Debug.Log("RUA_CROSSING_BLOCKED "+crossing);
                    blocks++;
                }
                Debug.Log("RUA_CROSSINGS "+CityPlan.Crossings.Length);
                Debug.Log("RUA_LANES "+spans.Count+" / obstacles "+blocks);
                return blocks;
            }
        }

        // Parcourir les artères au sol avec la capsule du joueur et ses vrais contrôles,
        // y compris les limites de sécurité. Un obstacle ou un retour de secours fait échouer le test.
        void DistrictCircuit()
        {
            GateAt(world.minute);
            float total=0;
            void Leg(float x,float z)
            {
                var goal=V(x,0,z);
                float length=Distance(player.position,goal);
                int budget=60+Mathf.CeilToInt(length*12);
                for(int j=0;j<budget;j++)
                {
                    var delta=goal-player.position;delta.y=0;
                    if(delta.magnitude<.11f)break;
                    float speed=Mathf.Min(5.9f,Mathf.Sqrt(32*delta.magnitude));
                    MovePlayer(1f/50,delta.normalized*speed,false);
                }
                for(int j=0;j<13;j++)MovePlayer(1f/50,Vector3.zero,false);
                Confirm(Distance(player.position,goal)<.26f&&SafePoint(player.position),"Ville · rue "+goal+" atteinte à "+player.position);
                total+=length;
            }
            Warp(Station.Park,180);wish=Vector3.zero;
            Leg(-6,-4.1f);Leg(-9.32f,-4.1f);Leg(-9.32f,-18);Leg(-29.95f,-18);
            Leg(-29.95f,0);Leg(-82,0);Leg(-47.5f,0);Leg(-47.5f,23);
            Leg(-89.4f,23);Leg(-89.4f,45);Leg(85,45);Leg(85,0);
            Leg(36,0);Leg(36,-24);Leg(85,-24);Leg(85,-46);Leg(-89.4f,-46);
            Leg(-89.4f,-21);Leg(-82,-21);Leg(-33,-21);Leg(-29.95f,-21);Leg(-29.95f,-18);
            Leg(-9.32f,-18);Leg(-9.32f,-4.1f);Leg(-6,-4.1f);Leg(-6,9);
            Debug.Log("RUA_CIRCUIT_OK "+Mathf.RoundToInt(total)+" m");
            float initial=total;
            foreach(var path in CityPlan.QuayPaths)
            {
                // Vérifier les deux bords du passage en plus de marcher dans
                // l’axe. Un arbre peut laisser le guidage libre et gêner le pas.
                for(int k=-1;k<=1;k+=2)
                {
                    var p=V(path.x+k*(path.w*.5f-.33f),0,path.y);
                    var lo=p+Vector3.up*.43f;
                    var hi=p+Vector3.up*1.4f;
                    Confirm(!Physics.CheckCapsule(lo,hi,.306f,~4,QueryTriggerInteraction.Ignore)&&
                        !Physics.CapsuleCast(lo,hi,.306f,Vector3.forward,path.z-path.y,~4,QueryTriggerInteraction.Ignore),
                        "Accès au canal · largeur à "+p);
                }
                float bank=path.y>0?path.z:path.y,road=path.y>0?path.y:path.z;
                Warp(V(path.x,.04f,road),bank>0?0:180);wish=Vector3.zero;
                Leg(path.x,bank);Leg(path.x,road);
            }
            Debug.Log("RUA_QUAYS_OK "+CityPlan.QuayPaths.Length+" sentiers / "+Mathf.RoundToInt(total-initial)+" m");
            int porches=0,facades=0;
            var fronts=FindObjectsByType<MeshFilter>();
            foreach(var house in CityPlan.Lots)
            {
                if(house.kind is not (CityPlan.Kind.Maison or CityPlan.Kind.Villa))continue;
                int walls=0;
                string expected=house.name+" · façade";
                foreach(var front in fronts)
                    if(front.name==expected && front.sharedMesh && front.sharedMesh.vertexCount>160)walls++;
                Confirm(walls==4,"Maisons · quatre façades de "+house.name);
                facades+=walls;
                var turn=Quaternion.Euler(0,house.yaw,0);
                // Entre les piliers et jusqu’au seuil, sans ouvrir le logement privé.
                var path=turn*Vector3.forward;
                // Commencer sur le trottoir, en retrait des voitures garées.
                float reach=5.4f;
                foreach(var street in CityPlan.EastWest)
                {
                    float distance=(house.z-street.x)*path.z;
                    if(distance>0 && house.x>=street.y && house.x<=street.z)
                        reach=Mathf.Min(reach,distance-street.w*.5f-.58f);
                }
                var approach=house.Front-path*reach;
                foreach(float dx in new[]{-.48f,0,.48f})
                {
                    var p=approach+turn*Vector3.right*dx;
                    var foot=p+Vector3.up*.43f;
                    var head=p+Vector3.up*1.4f;
                    Confirm(!Physics.CheckCapsule(foot,head,.284f,~4,QueryTriggerInteraction.Ignore)&&
                        !Physics.CapsuleCast(foot,head,.284f,path,reach-.84f,~4,QueryTriggerInteraction.Ignore),
                        "Maisons · seuil de "+house.name+" à "+dx);
                }
                Warp(approach+Vector3.up*.04f,house.yaw);wish=Vector3.zero;
                var end=house.Front-path*.91f;
                Leg(end.x,end.z);Leg(approach.x,approach.z);
                porches++;
            }
            Debug.Log("RUA_RIVES_OK entrées="+porches+" murs="+facades);
            int doors=0,buildings=0;
            foreach(var site in CityPlan.Lots)
            {
                bool seen=false;
                foreach(var bay in CityPlan.LoadingBays)
                {
                    if(bay.building!=site.name)continue;
                    if(!seen)
                    {
                        var shell=GameObject.Find(site.name);
                        var mesh=shell?shell.GetComponent<MeshFilter>():null;
                        Confirm(mesh&&mesh.sharedMesh.bounds.size.y>6 && mesh.sharedMesh.bounds.size.x>=site.w-.01f,
                            "Traverse · volume de "+site.name);
                        seen=true;buildings++;
                    }
                    float x=site.x-bay.x;
                    // Le milieu et les deux bords doivent rester libres depuis la route,
                    // même si une place ou un réverbère a changé de côté.
                    float side=bay.width*.5f-.37f;
                    foreach(float off in new[]{-side,0,side})
                    {
                        Vector3 p=V(x+off,0,-46);
                        Confirm(!Physics.CapsuleCast(p+Vector3.up*.42f,p+Vector3.up*1.5f,.313f,Vector3.back,
                            -46-site.z-.75f,~4,QueryTriggerInteraction.Ignore),"Traverse · livraison "+site.name+" à "+(x+off));
                    }
                    Warp(V(x,.04f,-46),180);wish=Vector3.zero;
                    Leg(x,site.z+.81f);Leg(x,-46);doors++;
                }
            }
            Confirm(doors==6 && buildings==3,"Traverse · six portes dégagées");
            Warp(V(-85,.04f,-50.97f),90);wish=Vector3.zero;
            Leg(-11,-50.97f);Leg(-85,-50.97f);
            foreach(float x in new[]{-66f,-34.48f})
            {
                Warp(V(x,.04f,-41.9f),180);wish=Vector3.zero;
                Confirm(streets.SetPin(V(x,0,-68)),"Traverse · repère sur le quai");
                BuildRoute(player.position,PinId);
                var steps=route.ToArray();
                Confirm(steps.Length>1&&Distance(steps[steps.Length-1],V(x,0,-68))<.1f,
                    "Traverse · guidage jusqu’au canal");
                for(int j=1;j<steps.Length;j++)Leg(steps[j].x,steps[j].z);
                Leg(x,-41.9f);
            }
            Debug.Log("RUA_DOCKS_OK bâtiments="+buildings+" portes="+doors+" traversées=2");
            // Contourner le 4×4 côté garage et revenir à la porte derrière la
            // rangée. Les deux accès coexistent avec la traversée axiale.
            Warp(V(-80.1f,.02f,-21),180);wish=Vector3.zero;
            Leg(-80.1f,-24.28f);Leg(-72.54f,-24.28f);Leg(-72.89f,-26.6f);
            Leg(-72.94f,-27.22f);Leg(-72.94f,-31.33f);Leg(-80.1f,-31.33f);
            Leg(-80.1f,-34.55f);Leg(-80.1f,-21);
            var suv=GameObject.Find("Véla · tout-terrain");
            Confirm(suv && suv.GetComponent<MeshFilter>().sharedMesh.bounds.size.y>1.99f,
                "Véla · 4×4 sur le parvis après recharge");
            foreach(var normal in new[]{Vector3.right,Vector3.forward,Vector3.left,Vector3.back})
            {
                var start=suv.transform.TransformPoint(normal*(normal.x==0?1.37f:2.94f)+Vector3.up*.73f);
                Confirm(Physics.Raycast(start,-suv.transform.TransformDirection(normal),out var hit,.55f,~4,
                    QueryTriggerInteraction.Ignore)&&hit.transform==suv.transform,"Véla · contact sur le 4×4 "+normal);
            }
            // Vérifier aussi les départs que le balayage du parvis écarte.
            // Le premier tronçon est testé en repartant du point libre, car
            // le contrôleur peut déjà frôler la tôle ou le mur au départ.
            int tightStarts=0, gaps=0;
            void CheckDeparture(Vector3 from, int id)
            {
                from.y=0;
                BuildRoute(from,id);
                bool ok=route.Count>=2&&Distance(route[route.Count-1],MapGoal(id))<.035f;
                for(int i=1;i<route.Count&&ok;i++)
                {
                    var p=route[i];
                    var d=route[i-1]-p;
                    if(d.sqrMagnitude<.00001f)continue;
                    float radius=i==1?motor.radius-motor.skinWidth:motor.radius;
                    ok=!Physics.CapsuleCast(p+Vector3.up*.426f,p+Vector3.up*1.399f,radius,d.normalized,out var hit,
                        d.magnitude,~4,QueryTriggerInteraction.Ignore);
                    if(!ok&&gaps<10)Debug.Log("RUA_TIGHT_HIT "+i+" "+hit.transform.name+" depuis "+p);
                }
                tightStarts++;
                if(!ok && ++gaps<=10)Debug.Log("RUA_TIGHT_GAP "+from+" cible "+id+" via "+string.Join(" / ",route));
            }
            foreach(var normal in new[]{Vector3.right,Vector3.forward,Vector3.left,Vector3.back})
            {
                float body=normal.x==0?1.01f:2.466f;
                var stop=suv.transform.TransformPoint(normal*(body+.285f));
                foreach(var id in new[]{MotorsId,GarageId})CheckDeparture(stop,id);
                Warp(suv.transform.TransformPoint(normal*(body+.35f)+Vector3.up*.04f),0);
                for(int j=0;j<12;j++)motor.Move(-suv.transform.TransformDirection(normal)*.045f+Vector3.down*.03f);
                float gap=Vector3.Dot(suv.transform.InverseTransformPoint(player.position),normal)-body;
                Confirm(gap>.233f&&gap<=.31f,"Véla · appui réel sur la carrosserie "+normal);
                foreach(var id in new[]{MotorsId,GarageId})CheckDeparture(player.position,id);
            }
            foreach(float side in new[]{-1f,1f})
            {
                // Appui sur le bout des rétros puis sur les coins arrondis par la capsule.
                void Press(Vector3 anchor,Vector3 normal)
                {
                    Warp(suv.transform.TransformPoint(anchor+normal*.36f+Vector3.up*.04f),0);
                    for(int j=0;j<10;j++)motor.Move(-suv.transform.TransformDirection(normal)*.035f+Vector3.down*.03f);
                    float gap=Vector3.Dot(suv.transform.InverseTransformPoint(player.position)-anchor,normal);
                    Confirm(gap>.233f&&gap<=.31f,"Véla · contact coin ou rétroviseur "+anchor+" écart "+gap);
                    foreach(var id in new[]{MotorsId,GarageId})CheckDeparture(player.position,id);
                }
                Press(V(.735f,0,side*1.115f),Vector3.forward*side);
                foreach(float end in new[]{-1f,1f})Press(V(2.466f*end,0,1.01f*side),V(end,0,side).normalized);
            }
            Warp(V(-72.8f,.03f,-31.33f),180);wish=Vector3.zero;
            Leg(-72.8f,-35);Leg(-72.8f,-38.8f);Leg(-72.8f,-31.33f);
            foreach(var id in new[]{MotorsId,GarageId})
            {
                for(float z=-32.21f;z>=-37.99f;z-=.2f)CheckDeparture(V(-72.8f,0,z),id);
                foreach(float x in new[]{-88.15f,-86.32f,-75.55f,-73.50f,-72.81f})CheckDeparture(V(x,0,-24.17f),id);
            }
            Debug.Log("RUA_TIGHT_AUDIT tests "+tightStarts+" / bloqués "+gaps);
            Confirm(gaps==0&&tightStarts>=96,"Véla · trajectoires au contact et dans la ruelle");

            // Contre les quatre flancs de chaque îlot et le long des gondoles.
            // Le joueur part vers Décorative, donc doit sortir par la porte centrale.
            tightStarts=gaps=0;
            int occupied=0;
            void MarketDeparture(float x,float z)
            {
                var p=V(x,0,z);
                if(Physics.CheckCapsule(p+Vector3.up*.426f,p+Vector3.up*1.399f,
                    motor.radius,~4,QueryTriggerInteraction.Ignore)){occupied++;return;}
                CheckDeparture(p,3);
            }
            foreach(float side in new[]{-1f,1f})
            {
                float mid=6+side*2.22f;
                for(int i=-6;i<=6;i++)
                {
                    // Le bord du comptoir impose 28,5 cm à la dernière sonde.
                    float d=i*.08f;
                    MarketDeparture(mid-.89f,9.29f+d);
                    MarketDeparture(mid+.89f,9.29f+d);
                    MarketDeparture(mid+d,8.43f);
                    MarketDeparture(mid+d,10.15f);
                }
                for(int i=-9;i<=9;i++)MarketDeparture(6+side*3.66f,10.354f+.19f*i);
            }
            Debug.Log("RUA_MARKET_EXIT tests "+tightStarts+" / bloqués "+gaps);
            Confirm(occupied==0,"F-Market · départs libres pour la capsule");
            Confirm(gaps==0&&tightStarts==142,"F-Market · départs le long des îlots et rayons");
            int glazed=0;
            foreach(var renderer in FindObjectsByType<MeshRenderer>())
            {
                if(renderer.name is not ("Véla · tout-terrain" or "Véla · familiale" or "Véla · sport"
                    or "Véla · utilitaire" or "Coupé sur le pont"))continue;
                foreach(var mat in renderer.sharedMaterials)
                    if(mat && mat.name=="Vitrage fumé" && mat.GetColor("_BaseColor").a is >0 and <1)
                    {
                        glazed++;
                        break;
                    }
            }
            Debug.Log("RUA_CABINS vitres "+glazed);
            Confirm(glazed==7,"Vitrages des six véhicules chez Véla et du coupé au garage");
            var probe=GameObject.Find("Reflets de Véla");
            if(SystemInfo.SupportsTextureFormat(TextureFormat.RGBAHalf))
            {
                var mirror=probe.GetComponent<ReflectionProbe>();
                Confirm(mirror.customBakedTexture && mirror.bounds.Contains(suv.transform.position) &&
                    mirror.bounds.Contains(V(-80.1f,1.5f,-36)) && !mirror.bounds.Contains(V(-70,1,-33)),
                    "Véla · reflets limités au parvis et au hall");
            }
            int traced=0,missing=0;
            foreach(int target in new[]{MotorsId,GarageId})
            for(float x=-87.59f;x<=-72.61f;x+=.205f)
            for(float z=-32.19f;z<=-24.8f;z+=.205f)
            {
                var from=V(x,0,z);
                if(!SafePoint(from)||Physics.CheckCapsule(from+Vector3.up*.426f,from+Vector3.up*1.399f,
                    .313f,~4,QueryTriggerInteraction.Ignore))continue;
                traced++;
                BuildRoute(from,target);
                bool ok=route.Count>1 && Distance(route[route.Count-1],MapGoal(target))<.035f;
                for(int j=1;ok && j<route.Count;j++)
                {
                    var origin=route[j-1];
                    var delta=route[j]-origin;
                    if(delta.sqrMagnitude<.00001f)continue;
                    ok=!Physics.CapsuleCast(origin+Vector3.up*.426f,origin+Vector3.up*1.399f,.306f,
                        delta.normalized,delta.magnitude,~4,QueryTriggerInteraction.Ignore);
                }
                if(!ok && ++missing<=8)Debug.Log("RUA_PARKING_GAP "+from+" vers "+target+" via "+(route.Count>1?route[1]:from));
            }
            Debug.Log("RUA_PARKING_AUDIT tests "+traced+" / bloqués "+missing);
            Confirm(missing==0 && traced>1600,"Parvis · guidage entre les voitures");
            Debug.Log("RUA_VELA_OK sommets="+suv.GetComponent<MeshFilter>().sharedMesh.vertexCount);
            Warp(V(-80.1f,.02f,-21),180);wish=Vector3.zero;
            Leg(-80.1f,-37.22f);
            Confirm(SafePoint(player.position)&&player.position.z< -36.9f,"Véla · accès entre les véhicules puis accueil");
            void LeaveHall(int venue,int id,float streetZ)
            {
                BuildRoute(player.position,venue);
                Confirm(route.Count==1,"Déjà arrivé dans "+guideNames[venue]);
                BuildRoute(player.position,id);
                var steps=route.ToArray();
                var stop=MapGoal(venue);
                var road=V(stop.x,0,streetZ);
                int last=System.Array.FindIndex(steps,s=>Distance(s,road)<.04f);
                Confirm(last>0 && Distance(steps[last-1],stop)<.035f &&
                    Distance(steps[steps.Length-1],MapGoal(id))<.035f,"Sortie guidée de "+guideNames[venue]);
                for(int j=1;j<=last;j++)Leg(steps[j].x,steps[j].z);
            }
            LeaveHall(MotorsId,TaxiId,-21);
            Warp(V(-84.5f,.11f,-39.1f),0);wish=Vector3.zero;
            LeaveHall(MotorsId,2,-21);
            Warp(V(15,.025f,-18),180);wish=Vector3.zero;
            Leg(15,-34.1f);Leg(15,-31.5f);
            LeaveHall(TaxiId,MotorsId,-18);
            void CheckRoom(int venue,int next,Vector3 inside)
            {
                BuildRoute(player.position,venue);
                Confirm(route.Count==1 && SafePoint(player.position) && Distance(player.position,inside)<.3f,
                    "Visite de "+guideNames[venue]);
                BuildRoute(player.position,next);
                var points=route.ToArray();
                var exit=MapGoal(venue);
                int last=System.Array.FindIndex(points,v=>Distance(v,exit)<.02f);
                Confirm(last>0 && Distance(points[points.Length-1],MapGoal(next))<.035f,
                    "Guidage au départ de "+guideNames[venue]);
                for(int i=1;i<=last;i++)Leg(points[i].x,points[i].z);
            }
            Warp(V(11,.03f,0),180);wish=Vector3.zero;
            Leg(11,-9.82f);Leg(9.31f,-9.82f);
            CheckRoom(AlmaId,RotondeId,V(9.31f,0,-9.82f));
            Warp(V(-29.95f,.03f,24),270);wish=Vector3.zero;
            Leg(-38.65f,24);Leg(-38.65f,25.86f);
            CheckRoom(RotondeId,AlmaId,V(-38.65f,0,25.86f));
            Confirm(!SafePoint(V(11,0,-13.4f))&&!SafePoint(V(-42,0,24)),"Réserves et comptoirs hors parcours");
            Debug.Log("RUA_CAFES_OK");

            Warp(V(-19,.03f,21.6f),0);wish=Vector3.zero;
            Leg(-19,30.42f);Leg(-19,29.55f);Leg(-20.5f,29.55f);
            CheckRoom(RealtyId,EmploymentId,V(-20.5f,0,29.55f));
            Warp(V(-29.95f,.03f,10),270);wish=Vector3.zero;
            Leg(-38.5f,10);Leg(-37.55f,10);Leg(-37.55f,11.7f);
            CheckRoom(EmploymentId,RealtyId,V(-37.55f,0,11.7f));
            Confirm(!SafePoint(V(-19,.04f,32.39f))&&!SafePoint(V(-40.6f,.045f,9.7f)),
                "Guichets · personnel séparé des visiteurs");
            Warp(V(-13.76f,.04f,28),270);wish=Vector3.zero;
            CheckRoom(RealtyId,EmploymentId,V(-13.76f,0,28));
            void AuditOffice(int id)
            {
                var lot=guideLots[id];
                var turn=Quaternion.Euler(0,lot.yaw,0);
                int checkedCount=0,blocked=0;
                for(float x=-lot.w*.5f+.57f;x<lot.w*.5f-.39f;x+=.26f)
                for(float z=.41f;z<lot.VisitorDepth;z+=.26f)
                {
                    var at=lot.Front+turn*V(x,0,z);
                    if(Physics.CheckCapsule(at+Vector3.up*.426f,at+Vector3.up*1.399f,.313f,~4,
                        QueryTriggerInteraction.Ignore))continue;
                    route.Clear();route.Add(at);
                    venueExits[id].Leave(route);
                    checkedCount++;
                    // Une sortie visible doit aussi être acceptée par les limites du monde.
                    bool reachable=route.Count>1 && Distance(route[route.Count-1],forecourts[id])<.02f;
                    for(int j=1;j<route.Count && reachable;j++)
                    {
                        Vector3 a=route[j-1],b=route[j];
                        int steps=Mathf.CeilToInt(Distance(a,b)/.17f);
                        for(int k=0;k<=steps;k++)
                            if(!SafePoint(Vector3.Lerp(a,b,(float)k/Mathf.Max(steps,1)))){reachable=false;break;}
                    }
                    if(reachable)continue;
                    if(++blocked<=8)Debug.Log("RUA_OFFICE_GAP "+id+" "+x+" / "+z);
                }
                Debug.Log("RUA_OFFICE_AUDIT "+id+" tests "+checkedCount+" / bloqués "+blocked);
                Confirm(blocked==0&&checkedCount>240,"Guidage en salle de "+guideNames[id]);
            }
            AuditOffice(RealtyId);AuditOffice(EmploymentId);AuditOffice(MotorsId);
            Debug.Log("RUA_OFFICES_OK");

            Warp(V(24,.035f,22),0);wish=Vector3.zero;
            Leg(24,30.42f);Leg(24,29.55f);Leg(20.9f,29.55f);
            CheckRoom(PostId,ToolsId,V(20.9f,0,29.55f));
            Warp(V(-62,.035f,0),180);wish=Vector3.zero;
            // Faire le tour de l’îlot avant le retour depuis le rayon.
            Leg(-62,-9.19f);Leg(-67.98f,-9.19f);Leg(-67.98f,-11.8f);
            Leg(-62,-11.8f);Leg(-56.02f,-11.8f);Leg(-56.02f,-10.4f);
            CheckRoom(ToolsId,PostId,V(-56.02f,0,-10.4f));
            Confirm(!SafePoint(V(23.64f,.04f,32.53f))&&!SafePoint(V(-62,.04f,-13.99f)),
                "Services · espaces du personnel hors de la zone de visite");
            AuditOffice(PostId);AuditOffice(ToolsId);
            Debug.Log("RUA_SERVICES_OK");
            // Parcourir les deux côtés de la jardinerie jusqu’aux collections,
            // puis contourner le pont du garage et repartir depuis l’accueil.
            Warp(V(-43,.035f,0),180);wish=Vector3.zero;
            Leg(-43,-8.76f);Leg(-49.3f,-8.76f);Leg(-49.3f,-13.87f);
            Leg(-44.5f,-13.87f);Leg(-44.5f,-8.76f);Leg(-36.7f,-8.76f);
            Leg(-36.7f,-13.87f);Leg(-38.66f,-13.87f);
            CheckRoom(NurseryId,GarageId,V(-38.66f,0,-13.87f));
            Warp(V(-63,.035f,-21),180);wish=Vector3.zero;
            Leg(-63,-28.19f);Leg(-70.98f,-28.19f);Leg(-70.98f,-34.72f);
            Leg(-63,-34.72f);Leg(-63,-29.62f);Leg(-57.9f,-29.62f);
            CheckRoom(GarageId,NurseryId,V(-57.9f,0,-29.62f));
            Warp(V(-66.8f,.04f,-34.2f),0);wish=Vector3.zero;
            CheckRoom(GarageId,ToolsId,V(-66.8f,0,-34.2f));
            Confirm(!SafePoint(dayStaff[GarageId].transform.position)&&!SafePoint(dayStaff[NurseryId].transform.position)&&
                !SafePoint(V(-68.2f,0,-31.6f)),"Ateliers · comptoirs et pont réservés au personnel");
            AuditOffice(GarageId);AuditOffice(NurseryId);
            Debug.Log("RUA_WORKSHOPS_OK");
            Warp(V(24,.035f,3.55f),0);wish=Vector3.zero;
            Leg(24,12.6f);Leg(19.8f,12.6f);
            CheckRoom(PoliceId,ArchivesId,V(19.8f,0,12.6f));
            Warp(V(-18.85f,.04f,-3.86f),180);wish=Vector3.zero;
            Leg(-18.85f,-7.11f);Leg(-24.53f,-7.11f);Leg(-24.53f,-11.23f);Leg(-13.17f,-11.23f);
            CheckRoom(ArchivesId,PoliceId,V(-13.17f,0,-11.23f));
            Confirm(!SafePoint(dayStaff[ArchivesId].transform.position)&&!SafePoint(dayStaff[PoliceId].transform.position),
                "Accueils publics · comptoirs réservés");
            AuditOffice(PoliceId);AuditOffice(ArchivesId);
            Debug.Log("RUA_CIVIC_OK");

            // L'itinéraire depuis le quai doit emprunter la venelle, pas le tour de la cité.
            var corner=V(CityPlan.ForgesLane,0,CityPlan.ForgesTurn);
            var threshold=MapGoal(ForgesId);
            const float edgeMargin=CityPlan.ForgesRadius-.33f;
            foreach(float side in new[]{-edgeMargin,0,edgeMargin})
            {
                var bend=corner+V(side,0,side);
                foreach(var end in new[]{V(bend.x,0,45),V(threshold.x,0,bend.z)})
                {
                    var d=end-bend;
                    Confirm(!Physics.CheckCapsule(bend+Vector3.up*.42f,bend+Vector3.up*1.5f,.313f,
                        ~4,QueryTriggerInteraction.Ignore)&&!Physics.CapsuleCast(bend+Vector3.up*.42f,bend+Vector3.up*1.5f,.313f,
                        d.normalized,d.magnitude,~4,QueryTriggerInteraction.Ignore),"Forges · largeur de la venelle "+side);
                }
            }
            foreach(var start in new[]{V(-33,0,CityPlan.Towpath),Station.Park})
            {
                Warp(start+Vector3.up*.04f,180);wish=Vector3.zero;
                BuildRoute(player.position,ForgesId);
                var path=route.ToArray();
                float length=0;
                for(int j=1;j<path.Length;j++)
                {
                    length+=Distance(path[j-1],path[j]);
                    Leg(path[j].x,path[j].z);
                }
                Confirm(Distance(player.position,threshold)<.32f&&length>5&&
                    length<(start.z==CityPlan.Towpath?74:71),"Forges · trajet depuis "+start);
                Debug.Log("RUA_FORGES_ROUTE "+start+" mètres="+length);
                Leg(-49,30.6f);Leg(-52.32f,30.6f);Leg(-52.32f,34.42f);
                Leg(-45.68f,34.42f);Leg(-45.68f,30.6f);
                CheckRoom(ForgesId,ArchivesId,V(-45.68f,0,30.6f));
            }
            Confirm(!SafePoint(dayStaff[ForgesId].transform.position)&&!SafePoint(V(-53.2f,0,32))&&
                !SafePoint(V(-44.8f,0,32)),"Forges · comptoir et étagères hors visite");
            AuditOffice(ForgesId);
            Debug.Log("RUA_FORGES_OK");
            float previousTime=world.minute;
            void GateAt(float minute)
            {
                world.minute=minute;
                Street.UpdateGates(world,player.position);
                Physics.SyncTransforms();
            }
            Warp(V(72,.04f,-3.9f),180);wish=Vector3.zero;
            Leg(72,-11);Leg(69.7f,-11);
            CheckRoom(PortId,SiloId,V(69.7f,0,-11));
            AuditOffice(PortId);
            Warp(V(50,.03f,4.18f),0);wish=Vector3.zero;
            GateAt(1379.99f);
            Confirm(Street.GateClosed(SiloId)&&GuideStatus(SiloId)=="Ouvre à 23 h","Le Silo · grille et plan avant 23 h");
            void PushGate(int room,float sign)
            {
                // Vérifier le collider seul, sans le retour en arrière du contrôleur.
                for(int j=0;j<45;j++)motor.Move(V(0,-.035f,.055f*sign));
                me.pos=player.position;
                float outside=(guideLots[room].z-player.position.z)*sign;
                Confirm(outside>.06f&&outside<.55f,"Grille physique · "+guideNames[room]);
            }
            PushGate(SiloId,1);
            GateAt(1380);
            Confirm(!Street.GateClosed(SiloId)&&GuideStatus(SiloId)=="Ferme à 5 h","Le Silo · ouverture à 23 h");
            Leg(50,14.4f);Leg(45.6f,14.4f);
            CheckRoom(SiloId,PortId,V(45.6f,0,14.4f));
            AuditOffice(SiloId);
            GateAt(0);
            Confirm(!Street.GateClosed(SiloId),"Le Silo · reste ouvert à minuit");
            Leg(50,9.4f);
            GateAt(299.99f);
            Confirm(world.VenuesOpen,"Le Silo · ouvert jusqu’à 5 h");
            GateAt(300);
            Confirm(!world.VenuesOpen&&!Street.GateClosed(SiloId),"Le Silo · sortie après fermeture");
            Leg(50,5.84f);
            GateAt(300);
            Confirm(!Street.GateClosed(SiloId),"Le Silo · seuil dégagé pour la capsule");
            RebuildDistrict();
            GateAt(300);
            FindFocus();
            Confirm(!Street.GateClosed(SiloId)&&closedVenue==SiloId,"Le Silo · horaires et sortie après reconstruction au seuil");
            for(int i=0;i<10;i++)MovePlayer(.02f,Vector3.forward*4,false);
            Confirm(!CityPlan.Silo.Contains(player.position),"Le Silo · demi-tour interdit après 5 h");
            Leg(50,4);
            GateAt(300);
            Confirm(Street.GateClosed(SiloId),"Le Silo · grille refermée après le départ");
            GateAt(previousTime);
            Debug.Log("RUA_SILO_OK");
            foreach(int room in new[]{BellevueId,VeloursId})
            {
                float x=guideLots[room].x,sign=room==BellevueId?1:-1;
                Warp(V(x,.04f,4.18f*sign),guideLots[room].yaw);wish=Vector3.zero;
                GateAt(1379.99f);
                Confirm(Street.GateClosed(room)&&GuideStatus(room)=="Ouvre à 23 h","Accès avant 23 h · "+guideNames[room]);
                PushGate(room,sign);
                GateAt(1380);
                Confirm(!Street.GateClosed(room)&&GuideStatus(room)=="Ferme à 5 h","Ouverture · "+guideNames[room]);
                Leg(x,12*sign);Leg(x-3,12*sign);
                CheckRoom(room,SiloId,V(x-3,0,12*sign));
                AuditOffice(room);
                Leg(x,10*sign);
                GateAt(300);
                Confirm(!Street.GateClosed(room)&&Street.GateClosed(SiloId),"Sortie à 5 h · "+guideNames[room]);
                Leg(x,4*sign);
                GateAt(300);
                Confirm(Street.GateClosed(room),"Fermeture · "+guideNames[room]);
            }
            GateAt(previousTime);
            Debug.Log("RUA_NIGHT_HALLS_OK");
            foreach(int room in new[]{ToolsId,NurseryId,BlasonId,BagagerieId})
            {
                var lot=guideLots[room];
                float x=lot.x,z=lot.z;
                Warp(V(x,.04f,z+1.72f),180);wish=Vector3.zero;
                GateAt(419.99f);
                Confirm(Street.GateClosed(room)&&GuideStatus(room)=="Ouvre à 7 h","Avant 7 h · "+lot.name);
                PushGate(room,-1);
                GateAt(420);
                Confirm(!Street.GateClosed(room)&&GuideStatus(room)=="Visite 7 h – 22 h","Service à 7 h · "+lot.name);
                Leg(x,z-2.7f);
                if(room==BlasonId||room==BagagerieId)
                {
                    Leg(x,z-5.7f);Leg(x-3.41f,z-5.7f);
                    CheckRoom(room,GarageId,V(x-3.41f,0,z-5.7f));
                    AuditOffice(room);
                    Leg(x,z-2.7f);
                }
                GateAt(1319.99f);
                Confirm(world.ShopOpen&&!Street.GateClosed(room),"Dernière minute · "+lot.name);
                GateAt(1320);
                Confirm(!Street.GateClosed(room)&&Street.GateClosed(room==BlasonId?BagagerieId:BlasonId)
                    &&world.BlockedVenue(forecourts[room],player.position)==room
                    &&world.BlockedVenue(player.position,forecourts[room])==0,"Sortie seule à 22 h · "+lot.name);
                Leg(x,z+.16f);
                GateAt(1320);
                FindFocus();
                Confirm(!Street.GateClosed(room)&&closedVenue==room,"Horaires sur le seuil · "+lot.name);
                for(int j=0;j<12;j++)MovePlayer(.02f,Vector3.back*4,false);
                Confirm(!lot.Contains(player.position),"Retour refusé · "+lot.name);
                Leg(x,z+1.72f);
                GateAt(1320);
                Confirm(Street.GateClosed(room)&&!SafePoint(dayStaff[room].transform.position),"Fermeture et réserve · "+lot.name);
            }
            GateAt(previousTime);
            FindFocus();
            Debug.Log("RUA_SUPPLIER_HALLS_OK");
            Debug.Log("RUA_HALLS_OK");
            Warp(Station.Park,180);
            for(int i=4;i<guideNames.Length;i++)
            {
                BuildRoute(Station.Park,i);
                Confirm(route.Count>=2 && Distance(route[route.Count-1],MapGoal(i))<.035f &&
                        SafePoint(MapGoal(i)),"Ville · itinéraire "+guideNames[i]);
            }
        }

        // Utilise exclusivement le profil de contrôle créé par -ruaVille.
        IEnumerator CityProof()
        {
            classicFixture=false;
            Rect Footprint(CityPlan.Lot l)=>new(l.Center.x-l.Width/2+.01f,l.Center.z-l.Depth/2+.01f,l.Width-.02f,l.Depth-.02f);
            for(int i=0;i<CityPlan.Lots.Length;i++)
            {
                var lot=CityPlan.Lots[i];
                var rect=Footprint(lot);
                bool clear=true;
                for(int j=0;j<i;j++)clear&=!rect.Overlaps(Footprint(CityPlan.Lots[j]));
                foreach(var r in CityPlan.EastWest)clear&=!rect.Overlaps(new Rect(r.y,r.x-r.w/2,r.z-r.y,r.w));
                foreach(var r in CityPlan.NorthSouth)clear&=!rect.Overlaps(new Rect(r.x-r.w/2,r.y,r.w,r.z-r.y));
                foreach(var r in CityPlan.QuayPaths)clear&=!rect.Overlaps(new Rect(r.x-r.w/2,r.y,r.w,r.z-r.y));
                Confirm(clear,"Ville · emprise "+lot.name);
            }
            for(int k=0;k<UiNames.Length;k++){uiStyle=k;yield return Shot("ville-menu-"+k);}
            uiStyle=0;
            Begin(0);
            Confirm(Running&&world.loft&&world.Capacity==18,"Ville · nouveau monde de 18 emplacements");
            Confirm((streets??=new StreetRoutes()).AuditSpans()==0,"Carte · gabarit des liaisons piétonnes");
            var away=world.Join("ville-invite");
            away.pos=V(CityPlan.X+.01f,0,0);
            Confirm(!world.Valid(),"Ville · rejet d’un visiteur au-delà de la carte");
            away.pos=V(70,.035f,0);
            away.canManage=true;away.denied=1;
            Warp(V(75,.035f,-46),0);
            Confirm(SafePoint(away.pos)&&SafePoint(me.pos)&&Save(false),"Ville · sauvegarde des membres éloignés");
            string valid=System.IO.File.ReadAllText(storage.FileAt(slot));
            foreach(string key in new[]{"denied","interior","loft","decals"})
            {
                string incomplete=valid.Replace("\""+key+"\"","\"obsolete\"");
                System.IO.File.WriteAllText(storage.Exchange,incomplete);
                Confirm(incomplete!=valid && storage.Read(storage.Exchange)==null,"Ville · import incomplet "+key);
            }
            // Profil jetable uniquement. Un secours valide ne doit jamais masquer un monde Preview.
            string spare=storage.FileAt(5);
            world.version=1;
            string preview=JsonUtility.ToJson(world,true);
            world.version=2;
            System.IO.File.WriteAllText(spare,preview);
            System.IO.File.WriteAllText(spare+".bak",valid);
            Confirm(storage.Load(5,out bool recovered)==null&&!recovered,"Ville · préservation Preview");
            bool rejected=false;
            try{storage.Save(world,5);}catch(System.IO.IOException){rejected=true;}
            Confirm(rejected&&System.IO.File.ReadAllText(spare)==preview&&System.IO.File.ReadAllText(spare+".bak")==valid,
                "Ville · aucun écrasement de la gare Preview ou de son secours");
            int citySlot=slot;
            QuitWorld();Begin(citySlot);
            Confirm(Running&&world.people.Exists(m=>m.id=="ville-invite"&&m.pos.x==70&&m.denied==1)&&
                Distance(me.pos,Station.Park)<.5f,"Ville · invité hors ligne conservé et départ au parc");
            DistrictCircuit();
            world.minute=858;clean=true;notice=0;
            var scenes=new System.Collections.Generic.HashSet<string>();
            IEnumerator Scene(string name,float x,float z,float angle,float look)
            {
                if(!scenes.Add(name))throw new System.InvalidOperationException("Capture en double "+name);
                Warp(V(x,.04f,z),angle);pitch=look;
                Confirm(SafePoint(player.position),"Ville · position "+name);
                yield return Shot("ville-"+name);
            }
            yield return Scene("jardin",-6,-1.9f,328,-6);
            yield return Scene("centre",-15,22,119,-3);
            yield return Scene("passage",-6,-2.4f,213,-5);
            yield return Scene("gare",-18.4f,-14.87f,196,-12);
            yield return Scene("villas",-38,44,62,-4);
            yield return Scene("docks",-84.5f,-42.3f,145,-13);
            yield return Scene("quai-colis",-79.42f,-46.71f,153,-6);
            yield return Scene("sheds",-60.53f,-40.83f,143,-15);
            yield return Scene("portillon",-47.68f,-45.78f,208,-5);
            yield return Scene("regie",-13.47f,-40f,211,-11);
            yield return Scene("sectionnelles",-32.17f,-46.32f,139,-9);
            yield return Scene("traverse-ouest",-66f,-41.75f,180,-4);
            yield return Scene("traverse-est",-34.48f,-42.5f,180,-3);
            yield return Scene("arriere-docks",-66f,-66.31f,301,-12);
            yield return Scene("arriere-sheds",-35.78f,-67.36f,300,-14);
            yield return Scene("verriere",-43f,45f,329,-11);
            yield return Scene("roches",4.3f,43.55f,337,-13);
            yield return Scene("belvedere",-28.54f,42.73f,30,-15);
            yield return Scene("passerelle",20f,44f,33,-11);
            yield return Scene("moulin",45.2f,43.2f,23,-17);
            yield return Scene("arcades",54f,-42f,152,-15);
            yield return Scene("lucarnes",-4f,-43.4f,152,-16);
            yield return Scene("entree-marees",36.09f,-27.6f,157,2);
            yield return Scene("porte-pins",-75.08f,49.3f,15,1);
            yield return Scene("soleils",15f,51.12f,300,16);
            yield return Scene("sauges",-33f,50.7f,300,13);
            yield return Scene("graminees",-18f,41.2f,198,19);
            world.minute=1275;
            yield return Scene("docks-nuit",-84.5f,-42.3f,145,-13);
            yield return Scene("sheds-nuit",-60.53f,-40.83f,143,-15);
            yield return Scene("regie-nuit",-13.47f,-40f,211,-11);
            yield return Scene("arcades-nuit",55.3f,-42.4f,158,-13);
            yield return Scene("rives-nuit",-43f,44f,326,-10);
            world.minute=858;
            yield return Scene("blocs",-53,1,287,-6);
            yield return Scene("alizes",52.6f,-21.54f,164,-10);
            yield return Scene("azulejos",22,2.51f,158,-12);
            yield return Scene("forges",-58,-.85f,340,-14);
            yield return Scene("maisons",-66,44,340,-9);
            yield return Scene("rue",10,-45.2f,123,-3);
            yield return Scene("fronton",76,-4.79f,335,-17);
            yield return Scene("theatre",54.7f,4.64f,199,-12);
            yield return Scene("devanture-blason",-77.2f,1.51f,194,-13);
            yield return Scene("blason",-79,-7.2f,180,0);
            yield return Scene("sellerie",-79.7f,-10.7f,89,4);
            yield return Scene("ecusson",-77.3f,-10.7f,205,2);
            yield return Scene("devanture-casse",-46.3f,-17.6f,159,-8);
            yield return Scene("bagagerie",-43,-27.35f,180,0);
            yield return Scene("sangles",-46.03f,-29.75f,89,3);
            yield return Scene("maroquinerie",-42.1f,-30.1f,211,3);
            Confirm(dayStaff[BlasonId].gameObject.activeSelf&&dayStaff[BagagerieId].gameObject.activeSelf,
                "Fournisseurs · accueil de jour");
            yield return Scene("commerce",-49,.5f,141,-4);
            yield return Scene("port",76,3.28f,205,-5);
            yield return Scene("marine",72,-7.9f,184,2);
            Confirm(dayStaff[PortId].gameObject.activeSelf,"Bar du Port · accueil en journée");
            yield return Scene("cotre",74.65f,-11.25f,207,-3);
            yield return Scene("hublots",70.04f,-10.27f,98,6);
            yield return Scene("passage-serres",-51.87f,4.33f,164,17);
            yield return Scene("utilitaire",-60.5f,1.4f,129,9);
            yield return Scene("cabriolet",-24.35f,39.2f,48,10);
            yield return Scene("break",-43.5f,-1.34f,50,9);
            yield return Scene("curcuma",-53.9f,-18.6f,228,9);
            yield return Scene("passage-garage",-62.5f,-17.38f,190,18);
            yield return Scene("passage-poste",21.86f,18.38f,27,16);
            yield return Scene("passage-taxis",14.33f,-14.75f,169,18);
            yield return Scene("horticulture",-43,-7.5f,180,3);
            yield return Scene("fleurs",-44.4f,-8.68f,232,12);
            yield return Scene("vitrine",-47.4f,-12.44f,180,9);
            yield return Scene("atelier",-38.66f,-12.44f,180,9);
            yield return Scene("semoirs",-41.56f,-12.4f,108,6);
            yield return Scene("tablier",-43,-10.31f,180,5);
            yield return Scene("baie-fleurie",-48.8f,-8.65f,0,2);
            yield return Scene("garage",-51,-20,232,-3);
            yield return Scene("entree-garage",-63,-18,180,0);
            yield return Scene("mecanicien",-58.6f,-27.4f,169,5);
            yield return Scene("pont",-64,-27.33f,225,5);
            yield return Scene("elevateur",-64.2f,-32.9f,290,4);
            yield return Scene("roues",-65.6f,-34.26f,192,9);
            yield return Scene("jantes",-57.3f,-36.3f,0,6);
            Confirm(dayStaff[NurseryId].gameObject.activeSelf&&dayStaff[GarageId].gameObject.activeSelf,
                "Ateliers · deux personnes en journée");
            yield return Scene("auto",-85.8f,-18.76f,158,-6);
            yield return Scene("parvis",-73.45f,-21.08f,213,-5);
            yield return Scene("tout-terrain",-77.84f,-23.35f,145,9);
            yield return Scene("jante-terrain",-72.9f,-26.90f,292,43);
            yield return Scene("cabine-terrain",-72.94f,-28.31f,294,7);
            yield return Scene("console-terrain",-76.094f,-28.43f,58,22);
            yield return Scene("sieges-terrain",-72.95f,-27.47f,252,19);
            yield return Scene("cabine-break",-79.42f,-28.28f,71,16);
            yield return Scene("cabine-sport",-80.96f,-28.3f,283,20);
            yield return Scene("hayon-terrain",-72.9f,-31.51f,333,11);
            yield return Scene("galerie-vela",-76.44f,-31.45f,179,1);
            yield return Scene("coupe",-81,-33.02f,134,7);
            yield return Scene("cockpit",-75.12f,-34.39f,210,20);
            yield return Scene("cabine-fourgon",-84.72f,-34.07f,154,9);
            yield return Scene("hall",-80.1f,-35.03f,180,4);
            Confirm(dayStaff[MotorsId].gameObject.activeSelf&&!SafePoint(dayStaff[MotorsId].transform.position),
                "Véla · accueil du jour derrière le comptoir");
            yield return Scene("conseiller",-80.32f,-37.12f,186,7);
            yield return Scene("fourgon",-79.77f,-33.59f,237,6);
            yield return Scene("alma",9.2f,1.1f,165,-6);
            Confirm(dayStaff[AlmaId].gameObject.activeSelf&&dayStaff[RotondeId].gameObject.activeSelf,"Personnel des cafés en journée");
            yield return Scene("terrasse",11.46f,-3.46f,126,14);
            yield return Scene("pain",11,-6.57f,180,5);
            yield return Scene("gateaux",11,-9.56f,145,12);
            yield return Scene("salon-the",11,-9.56f,250,8);
            yield return Scene("rotonde",-27.26f,21.87f,286,-4);
            yield return Scene("bistrot",-34.63f,24,270,5);
            yield return Scene("zinc",-38.52f,25.67f,238,6);
            yield return Scene("banquettes",-36.83f,24.31f,352,8);
            yield return Scene("epicerie",6,6.55f,0,7);
            // Même hauteur de vue et même focale que le joueur, dans les deux passages.
            IEnumerator SampleAisle(string name)
            {
                // Laisser passer la lecture GPU et l’encodage PNG de la capture.
                for(int i=0;i<12;i++)yield return null;
                var times=new float[120];
                for(int i=0;i<times.Length;i++)
                {
                    yield return null;
                    times[i]=Time.unscaledDeltaTime*1000;
                }
                System.Array.Sort(times);
                Debug.Log("RUA_AISLE_FRAME "+name+" n="+times.Length+" p50_ms="+Metric(times[59])+" p95_ms="+Metric(times[113]));
            }
            yield return Scene("provisions",3.70f,11.28f,244,13);
            yield return Scene("boissons",2.75f,9.52f,267,18);
            yield return SampleAisle("boissons");
            yield return Scene("vaisselle",8.30f,11.28f,116,13);
            yield return Scene("entretien",9.22f,11.19f,91,17);
            yield return SampleAisle("entretien");
            int aisles=0;
            foreach(var unit in scenery.GetComponentsInChildren<MeshFilter>(true))
            {
                if(unit.name!="Épicerie et boissons"&&unit.name!="Entretien et maison")continue;
                var mesh=unit.sharedMesh;
                var box=unit.GetComponent<BoxCollider>();
                Confirm(mesh&&box&&box.enabled&&unit.GetComponentsInChildren<Collider>(true).Length==1&&
                    (box.size-V(3.73f,2.338f,.782f)).sqrMagnitude<.00001f&&
                    (box.center-V(0,1.169f,-.391f)).sqrMagnitude<.00001f,"F-Market · passage conservé "+unit.name);
                Debug.Log("RUA_RAYON "+unit.name+" sommets="+mesh.vertexCount+" triangles="+mesh.GetIndexCount(0)/3+
                    " limites="+mesh.bounds.min.ToString("F3")+" à "+mesh.bounds.max.ToString("F3"));
                var levels=unit.GetComponent<LODGroup>().GetLODs();
                Confirm(levels.Length==2&&levels[0].renderers.Length==1&&levels[1].renderers.Length==1,
                    "F-Market · un seul rendu de marchandises par mur");
                var far=levels[1].renderers[0].GetComponent<MeshFilter>().sharedMesh;
                Debug.Log("RUA_RAYON_RUE "+unit.name+" sommets="+far.vertexCount+" triangles="+far.GetIndexCount(0)/3);
                foreach(var model in new[]{mesh,far})
                    Confirm(model.bounds.min.x>=-1.8651f&&model.bounds.max.x<=1.8651f&&
                        model.bounds.min.z>=-.7821f&&model.bounds.max.z<=.0001f,
                        "F-Market · rayons dans leur emprise au sol");
                Confirm(far.GetIndexCount(0)<6000&&mesh.vertexCount<=65535,"F-Market · budget des rayons");
                aisles++;
            }
            Confirm(aisles==2,"F-Market · deux rayons muraux");
            Debug.Log("RUA_RAYONS_OK");
            yield return Scene("frais",5.2f,8.25f,285,12);
            yield return Scene("maison",6.8f,8.25f,75,12);
            yield return Scene("boutique",-5,20.42f,0,-5);
            yield return Scene("deco",-5,26.32f,0,8);
            yield return Scene("salon",-5.72f,28.21f,303,6);
            yield return Scene("etal",-4.15f,28.22f,58,6);
            yield return Scene("taxis",11.73f,-14.88f,165,-4);
            yield return Scene("station-taxi",15.78f,-22.56f,137,5);
            yield return Scene("abri",14.08f,-28.4f,228,2);
            yield return Scene("poste",22.67f,19.99f,11,-4);
            yield return Scene("courrier",24,27.15f,0,3);
            yield return Scene("automate",22.31f,26.71f,323,11);
            yield return Scene("paquets",25.36f,27.16f,57,16);
            yield return Scene("tri",24,29.55f,16,5);
            yield return Scene("police",20,-1.98f,19,-5);
            yield return Scene("veille",24,7.45f,0,4);
            yield return Scene("brigade",24,11.16f,352,5);
            yield return Scene("coques",23,7.7f,315,13);
            yield return Scene("borne",25.75f,7.25f,28,9);
            yield return Scene("beffroi",-14,12,194,-27);
            yield return Scene("archives",-17,1.7f,192,-9);
            yield return Scene("lecture",-18.85f,-7.09f,180,3);
            yield return Scene("registres",-20.18f,-8.8f,258,15);
            yield return Scene("fonds",-18.85f,-10.46f,180,3);
            yield return Scene("classeurs",-23.09f,-7.18f,232,4);
            Confirm(dayStaff[PoliceId].gameObject.activeSelf&&dayStaff[ArchivesId].gameObject.activeSelf,
                "Les deux accueils sont tenus en journée");
            yield return Scene("maison-forges",-54.58f,19.65f,29,-9);
            yield return Scene("traverse-rotonde",-31.62f,17.48f,270,5);
            yield return Scene("venelle",-56.23f,40.4f,172,2);
            yield return Scene("martin-pecheur",-57.43f,33.95f,96,-7);
            yield return Scene("porche-forges",-49.33f,25.19f,5,-6);
            yield return Scene("agora",-49.04f,29.84f,1,4);
            yield return Scene("benevole",-49.66f,33.36f,17,9);
            yield return Scene("bibliotheque",-48.33f,30.69f,288,7);
            yield return Scene("poterie",-50.17f,33.58f,108,8);
            Confirm(dayStaff[ForgesId].gameObject.activeSelf,"Forges · accueil en journée");
            yield return Scene("jardin-marche",10.98f,21.48f,207,14);
            yield return Scene("treille",-2.08f,12.89f,131,1);
            yield return Scene("livraisons",14.26f,15.4f,226,1);
            yield return Scene("ateliers-cour",6.42f,-42.14f,334,-4);
            yield return Scene("ateliers-velos",4.6f,-32.6f,314,-12);
            yield return Scene("agapanthes",-11.62f,34.24f,32,20);
            yield return Scene("stipas",6.42f,-42.14f,334,19);
            yield return Scene("poste-fleurs",22.92f,34.66f,319,23);
            yield return Scene("mail",-12.9f,36.6f,93,3);
            yield return Scene("prairie",3.25f,-37.2f,80,0);
            yield return Scene("tournant",-89.37f,-39.5f,152,4);
            yield return Scene("outils",-60.1f,-2.93f,158,8);
            yield return Scene("facade-outils",-64.84f,2.31f,161,-4);
            yield return Scene("quincaillerie",-62,-8.96f,180,3);
            yield return Scene("compresseur",-63.25f,-9.20f,243,9);
            yield return Scene("touret",-60.75f,-9.20f,117,9);
            yield return Scene("rayons",-67.88f,-11.74f,58,6);
            yield return Scene("comptoir-outils",-61.25f,-11.49f,191,4);
            Confirm(dayStaff[ToolsId].gameObject.activeSelf&&dayStaff[PostId].gameObject.activeSelf,
                "Services · accueil de jour");
            yield return Scene("peinture",-67.3f,-3.39f,168,8);
            yield return Scene("emploi",-27.33f,8.76f,281,-4);
            yield return Scene("offres",-37.34f,8.59f,225,1);
            yield return Scene("agence",-18.26f,19.68f,354,-3);
            yield return Scene("biens",-22.37f,24.11f,0,7);
            yield return Scene("immobilier",-19,27.14f,0,4);
            yield return Scene("maquette",-17.96f,27.27f,70,12);
            yield return Scene("emploi-accueil",-35.52f,10,270,3);
            yield return Scene("bornes",-37.05f,11.45f,319,10);
            yield return Scene("attente",-36.28f,7.35f,242,7);
            Confirm(dayStaff[RealtyId].gameObject.activeSelf&&dayStaff[EmploymentId].gameObject.activeSelf,"Accueil des agences en journée");
            var district=scenery.GetComponentInChildren<StreetContent>();
            Confirm(district.Hands[0]&&district.Hands[1]&&Distance(district.Hands[0].position,V(-41.81f,0,11.75f))<.04f,
                "Centre d’emploi · aiguilles rattachées à la nouvelle horloge");
            void Cadrans()
            {
                for(int h=0;h<2;h++)
                {
                    Confirm(Quaternion.Angle(district.Hands[StreetContent.Police+h].localRotation,district.Hands[h].localRotation)<.1f,
                        "L’horloge du commissariat suit les horaires du centre d’emploi");
                    var needle=Quaternion.Euler(0,90,0)*district.Hands[h].localRotation;
                    Confirm(Quaternion.Angle(district.Hands[StreetContent.ArchivesFront+h].localRotation,Quaternion.Euler(0,180,0)*needle)<.1f&&
                        Quaternion.Angle(district.Hands[StreetContent.ArchivesBack+h].localRotation,needle)<.1f,
                        "Les deux faces du beffroi indiquent la même heure que le centre d’emploi");
                }
            }
            Cadrans();
            var hourHand=district.Hands[0].localRotation;
            yield return Scene("velos",-23.12f,-20.86f,211,17);
            yield return Scene("canal",9,70.74f,27,4);
            yield return Scene("allee-tilleuls",-33,46.48f,0,5);
            yield return Scene("platelage",15,51.12f,2,8);
            yield return Scene("jalon",15,48.44f,0,44);
            yield return Scene("passage-sud",-66,-47.68f,181,7);
            yield return Scene("rive-nord",15,69,345,6);
            yield return Scene("rive-sud",11.45f,-69,168,2);
            yield return Scene("amarrage-nord",63,69.75f,49,13);
            yield return Scene("amarrage-sud",-49,-69.8f,226,14);
            yield return Scene("feuillage",-15.23f,16.97f,287,-31);
            yield return Scene("taquet",65.1f,70.85f,24,22);
            for(int i=Walks.Length-4;i<Walks.Length;i++)
            {
                Confirm(walkClear[i]&&Walks[i].At(832,out var p,out _,out _)&&
                    Walks[i].At(840,out var q,out _,out _)&&Distance(p,q)>0.1f&&
                    !Walks[i].At(1380,out _,out _,out _),"Promenade libre, active le jour et terminée à 23 h");
            }
            Debug.Log("RUA_QUAY_WALKS_OK");
            yield return Scene("viaduc",-7,-70.72f,147,0);
            yield return Scene("rive-ne",75,69,56,-2);
            yield return Scene("rive-no",-80,69,302,-2);
            yield return Scene("rive-se",76,-69,109,-8);
            yield return Scene("rive-so",-80,-69,247,-1);
            yield return Scene("serres",-45.4f,-1.3f,162,-2);
            world.minute=409;
            yield return Scene("fermeture-outils",-60.8f,-2.1f,196,-3);
            world.minute=518;
            yield return Scene("promenade",44.12f,68.72f,81,3);
            var riverWalker=walkers[Walks.Length-3];
            Confirm(riverWalker&&riverWalker.gameObject.activeSelf&&
                Mathf.Abs(riverWalker.transform.position.z-69.7f)<.01f,
                "Promeneur présent sur le quai des Jardins au matin");
            world.minute=1050;
            yield return Scene("quai-nord",0,39.75f,64,-4);
            world.minute=1368;
            yield return Scene("fermeture-serres",-44.1f,-2.3f,163,-3);
            yield return Scene("fermeture-blason",-80.41f,-2.3f,160,-3);
            yield return Scene("fermeture-casse",-44.7f,-22.9f,151,-4);
            foreach(int id in new[]{ToolsId,NurseryId,BlasonId,BagagerieId})
                Confirm(Street.GateClosed(id)&&!dayStaff[id].gameObject.activeSelf,"Vitrine fermée · "+guideNames[id]);
            yield return Scene("garage-nuit",-63.05f,-25.65f,211,4);
            yield return Scene("serres-nuit",-43,-7.56f,159,3);
            Confirm(!dayStaff[GarageId].gameObject.activeSelf&&!dayStaff[NurseryId].gameObject.activeSelf,
                "Ateliers · départ du personnel le soir");
            yield return Scene("archives-nuit",-18.85f,-7.09f,180,3);
            yield return Scene("maison-forges-nuit",-54.58f,19.65f,29,-9);
            yield return Scene("agora-nuit",-49.04f,29.84f,1,4);
            Confirm(!dayStaff[ForgesId].gameObject.activeSelf,"Forges · accueil vide le soir");
            yield return Scene("police-nuit",24,7.45f,0,4);
            Confirm(!dayStaff[PoliceId].gameObject.activeSelf&&!dayStaff[ArchivesId].gameObject.activeSelf,
                "Départ du personnel des deux accueils le soir");
            Cadrans();
            Debug.Log("RUA_CLOCKS_OK");
            yield return Scene("poste-nuit",24.67f,24.22f,344,2);
            yield return Scene("bricolage-nuit",-62,-9.18f,180,3);
            Confirm(!dayStaff[ToolsId].gameObject.activeSelf&&!dayStaff[PostId].gameObject.activeSelf,
                "Services · guichets inoccupés de nuit");
            yield return Scene("agence-nuit",-17.62f,21.32f,346,-3);
            yield return Scene("emploi-nuit",-34.27f,10,270,2);
            Confirm(!dayStaff[RealtyId].gameObject.activeSelf&&!dayStaff[EmploymentId].gameObject.activeSelf&&
                Quaternion.Angle(hourHand,district.Hands[0].localRotation)>80,"Agences · départ et horloge en soirée");
            yield return Scene("alma-nuit",13.24f,1.1f,201,-3);
            yield return Scene("bistrot-nuit",-35.63f,23.1f,280,6);
            Confirm(!dayStaff[AlmaId].gameObject.activeSelf&&!dayStaff[RotondeId].gameObject.activeSelf,"Fin du service des cafés");
            yield return Scene("taxis-nuit",19.55f,-13.9f,204,-3);
            Confirm(!dayStaff[MotorsId].gameObject.activeSelf,"Véla · absence du conseiller la nuit");
            yield return Scene("auto-nuit",-75.19f,-18.31f,200,-5);
            yield return Scene("tout-terrain-nuit",-77.79f,-23.15f,144,8);
            yield return Scene("coupe-nuit",-78.83f,-34.59f,115,7);
            yield return Scene("sorties",39,1,72,-4);
            yield return Scene("grille",49.11f,2.2f,13,-4);
            Confirm(Street.GateClosed(SiloId)&&!dayStaff[SiloId].gameObject.activeSelf,"Le Silo · veille");
            Confirm(Street.GateClosed(BellevueId)&&Street.GateClosed(VeloursId)&&
                !dayStaff[BellevueId].gameObject.activeSelf&&!dayStaff[VeloursId].gameObject.activeSelf,"Halls fermés");
            world.minute=1395;
            yield return Scene("bellevue",75,-2,334,-6);
            Confirm(dayStaff[BellevueId].gameObject.activeSelf&&dayStaff[VeloursId].gameObject.activeSelf,"Accueil nocturne");
            yield return Scene("atrium",71,7.7f,0,0);
            yield return Scene("concierge",68.1f,12.6f,31,1);
            yield return Scene("salon-or",73.7f,11.3f,86,5);
            yield return Scene("velours",47.5f,2.1f,155,-6);
            yield return Scene("foyer",51,-7.1f,180,-3);
            yield return Scene("guichet",54,-11.7f,156,1);
            yield return Scene("tentures",49.1f,-12,210,-1);
            yield return Scene("silo",46,-2,26,-4);
            Confirm(!Street.GateClosed(SiloId)&&dayStaff[SiloId].gameObject.activeSelf&&System.Array.TrueForAll(danceFloor,d=>d.gameObject.activeSelf),"Le Silo · régie et piste occupées");
            yield return Scene("piste",48.6f,8.6f,10,1);
            yield return Scene("danse",52.12f,8.47f,334,2);
            yield return Scene("vestiaire",51,10.3f,242,4);
            yield return Scene("platines",50.4f,15.33f,342,-7);
            yield return Scene("marine-nuit",72.63f,-7.45f,192,3);
            yield return Scene("nuit",-6,9,180,0);
            world.minute=844;
            clean=false;
            Warp(V(15,.035f,52.14f),0);pitch=6;
            Confirm(streets.SetPin(V(45,0,69)),"Repère sur la promenade");
            destination=PinId;
            yield return Shot("ville-radar-quais");
            Confirm(symbolIds[1]==PinId&&MapGuide(PinId,false)<48,"Radar · trajet direct par le chemin de halage");
            Warp(V(-66,.035f,-41.9f),180);pitch=1;
            Confirm(streets.SetPin(V(-66,0,-68)),"Traverse · repère au sud");
            destination=PinId;
            yield return Shot("ville-radar-docks");
            Confirm(symbolIds[1]==PinId&&MapGuide(PinId,false)<27,"Traverse · radar vers la rive");
            Warp(V(-56.25f,.035f,37.9f),180);pitch=3;destination=ForgesId;
            yield return Shot("ville-radar-forges");
            Confirm(symbolIds[1]==ForgesId&&MapGuide(ForgesId,false)<19,"Forges · radar jusqu’au parvis");
            Warp(V(-73.04f,.035f,-31.20f),278);pitch=2;
            destination=GarageId;
            yield return Shot("ville-radar-vela");
            Confirm(drawnSymbols>=2&&symbolIds[1]==GarageId,"Radar · départ du 4×4 vers le garage");
            // Au seuil, le pictogramme s’écarte vers le toit. Le symbole et
            // la porte restent cliquables, la rue reçoit toujours un point libre.
            Warp(MapGoal(GarageId)+Vector3.up*.04f,180);
            OpenOverview();yield return null;yield return null;
            for(int zoom=0;zoom<2;zoom++)
            {
                var at=MapPoint(MapGoal(GarageId));
                var icon=mapIcons[GarageId];
                Confirm((icon-MapPoint(player.position)).magnitude>=23&&icon.y>at.y,
                    "Carte · flèche dégagée devant le garage");
                destination=0;
                yield return Tap(icon.x,icon.y);
                Confirm(destination==GarageId,"Carte · cliquer sur le symbole décalé");
                if(zoom==0)yield return Shot("ville-carte-seuil");
                var crossing=MapPoint(-71,-21);
                yield return Tap(crossing.x,crossing.y);
                Confirm(destination==PinId&&Distance(streets.Pin,V(-71,0,-21))<.48f,"Carte · placer un point à côté du garage");
                yield return Tap(at.x,at.y);
                Confirm(destination==GarageId,"Carte · cliquer sur la porte réelle");
                if(zoom!=0)continue;
                yield return Tap(91,height-35);
                var oldOffset=overviewOffset;
                foreach(var action in new[]{EventType.MouseDown,EventType.MouseDrag,EventType.MouseUp})
                {
                    pointerPos=(mapFrame.center+(action==EventType.MouseDown?Vector2.zero:Vector2.down*31))*unit;
                    pointer=new Event{type=action,button=0,clickCount=1};
                    for(int wait=0;pointer!=null&&wait<10;wait++)yield return null;
                    Confirm(pointer==null,"Carte · geste "+action);
                }
                yield return null;
                Confirm(destination==GarageId && (oldOffset-overviewOffset).magnitude>25 && !overviewDrag,
                    "Carte · glisser sans changer la destination");
            }
            Back();yield return null;
            Confirm(destination==0,"Carte · arrivée prise en compte à la fermeture du plan");
            Debug.Log("RUA_MAP_DOOR_OK");
            Warp(V(24,.035f,19),0);pitch=2;
            destination=2;
            yield return Shot("ville-radar-poste");
            Confirm(symbolIds[1]==2&&symbolIds[2]==PostId,"Radar · guidage et service le plus proche");
            Warp(V(-43,.04f,-20.33f),180);pitch=-3;
            destination=GarageId;
            FindFocus();
            Confirm(closedVenue==0,"Radar · aucune indication de fermeture pendant la visite");
            yield return Shot("ville-radar-bagagerie");
            Confirm(symbolIds[2]==BagagerieId,"Radar · Le Casse ouvert parmi les suggestions");
            world.minute=1330;
            FindFocus();
            yield return Shot("ville-radar-fermeture");
            Confirm(drawnSymbols>=2&&symbolIds[1]==GarageId,"Radar · destination et au moins un service de nuit");
            for(int j=2;j<=drawnSymbols;j++)Confirm(world.DoorOpen(symbolIds[j])&&symbolIds[j]!=2&&symbolIds[j]!=3,
                "Radar · les boutiques fermées quittent les suggestions");
            destination=BagagerieId;
            yield return Shot("ville-radar-horaires");
            Confirm(symbolIds[1]==BagagerieId,"Radar · guidage manuel conservé le soir");
            world.minute=844;
            FindFocus();
            Warp(Station.Approach,90);pitch=7;
            destination=2;
            yield return Shot("ville-palier");
            To(Page.Phone);app=0;
            yield return Shot("ville-plan");
            To(Page.None);
            Warp(V(75,.035f,-46),0);destination=3;
            yield return Shot("ville-residentiel");
            To(Page.Phone);
            yield return Shot("ville-plan-loin");
            yield return Tap(X+128,Y+16);
            Confirm(guidePage==1,"Plan · page des ateliers");
            yield return Tap(X+107,Y+118);
            Confirm(destination==5,"Plan · destination concessionnaire");
            yield return Shot("ville-guide-auto");
            yield return Tap(X+54,Y-275);
            Confirm(page==Page.Overview,"Carte · agrandir depuis le téléphone");
            yield return Shot("ville-carte");
            foreach(int id in new[]{ToolsId,NurseryId,BlasonId,BagagerieId})
            {
                var hall=MapPoint(guideLots[id].Center);
                yield return Tap(hall.x,hall.y);
                Confirm(destination==id&&GuideStatus(id)=="Visite 7 h – 22 h","Carte · horaires de jour "+guideNames[id]);
            }
            yield return Shot("ville-carte-bagagerie");
            foreach(int id in new[]{SiloId,PortId,BellevueId,VeloursId})
            {
                var hall=MapPoint(guideLots[id].Center);
                yield return Tap(hall.x,hall.y);
                Confirm(destination==id&&GuideStatus(id)==(CityPlan.Evening(id)?"Ouvre à 23 h":"Entrée libre"),
                    "Carte · horaires "+guideNames[id]);
            }
            foreach(int id in new[]{PoliceId,ArchivesId})
            {
                var hall=MapPoint(guideLots[id].Center);
                yield return Tap(hall.x,hall.y);
                Confirm(destination==id&&GuideStatus(destination)=="Entrée libre","Carte · accès à "+guideNames[id]);
            }
            yield return Shot("ville-carte-archives");
            var community=MapPoint(guideLots[ForgesId].Center);
            yield return Tap(community.x,community.y);
            Confirm(destination==ForgesId&&GuideStatus(ForgesId)=="Entrée libre","Forges · clic sur le bâtiment");
            yield return Shot("ville-carte-forges");
            var building=MapPoint(guideLots[PostId].Center);
            yield return Tap(building.x,building.y);
            Confirm(destination==PostId&&GuideStatus(destination)=="Entrée libre","Carte · sélectionner le bâtiment de la poste");
            yield return Shot("ville-carte-poste");
            var quayPin=MapPoint(15,64);
            yield return Tap(quayPin.x,quayPin.y);
            Confirm(destination==PinId&&Distance(streets.Pin,V(15,0,64))<.46f,"Plan · au bout du platelage");
            BuildRoute(player.position,PinId);
            Confirm(route.Exists(p=>Distance(p,V(15,0,45))<.05f)&&Distance(route[route.Count-1],streets.Pin)<.02f,
                "Plan · rejoindre le canal par le chemin piéton");
            yield return Shot("ville-plan-quais");
            var delivery=MapPoint(-34.48f,-66);
            yield return Tap(delivery.x,delivery.y);
            Confirm(destination==PinId&&Distance(streets.Pin,V(-34.48f,0,-66))<.48f,"Traverse · carte vers le quai sud");
            yield return Shot("ville-plan-docks");
            var chosen=MapPoint(58.5f,-46);
            yield return Tap(chosen.x,chosen.y);
            Confirm(destination==PinId && Distance(streets.Pin,V(58.5f,0,-46))<.45f,"Carte · cliquer sur une rue");
            BuildRoute(player.position,PinId);
            Confirm(route.Count>=2 && Distance(route[route.Count-1],streets.Pin)<.01f &&
                MapGuide(PinId,false)<17.2f,"Carte · pas de détour sur une même rue");
            chosen=MapPoint(-52,45);
            yield return Tap(chosen.x,chosen.y);
            Confirm(destination==PinId && Distance(streets.Pin,V(-52,0,45))<.45f &&
                MapGuide(PinId,false)>200 && Distance(route[route.Count-1],streets.Pin)<.01f,"Carte · replacer le repère de l’autre côté de la ville");
            yield return Shot("ville-repere");
            Back();yield return null;
            Confirm(OtherGuide && GuideTitle(destination)=="Repère libre","Mobile · guidage vers un repère libre");
            yield return Shot("ville-repere-mobile");
            yield return Tap(X-128,Y+16);
            yield return Tap(X-128,Y+16);
            Confirm(guidePage==guidePages.Length-1&&FirstGuide==ForgesId&&EndGuide==PinId&&
                OtherGuide&&drawnSymbols==2&&symbolIds[1]==PinId&&symbolIds[2]==ForgesId,
                "Forges · page partielle avec repère libre");
            yield return Shot("ville-repere-forges");
            yield return Tap(X+128,Y+16);yield return Tap(X+128,Y+16);
            OpenOverview();yield return null;yield return null;
            Debug.Log("RUA_PIN_OK");
            var taxiPin=MapPoint(MapGoal(TaxiId));
            yield return Tap(taxiPin.x,taxiPin.y);
            Confirm(destination==TaxiId,"Carte · itinéraire par clic sur un repère");
            yield return Tap(91,height-35);
            Confirm(overviewZoom>1,"Carte · zoom");
            yield return Shot("ville-zoom");
            yield return Tap(width-230,112+(ForgesId-.5f)*Mathf.Min(34,(height-182)/(guideNames.Length-1)));
            Confirm(destination==ForgesId,"Forges · dernière ligne de la carte");
            yield return Tap(width-230,112+(5-.5f)*Mathf.Min(34,(height-182)/(guideNames.Length-1)));
            Confirm(destination==5,"Carte · itinéraire depuis la liste");
            Back();
            Confirm(page==Page.Phone&&guidePage==1,"Carte · retour au téléphone");
            yield return Tap(X+128,Y+16);
            Confirm(guidePage==2&&destination==5,"Plan · guidage conservé sur une autre page");
            yield return Tap(X+107,Y+234);
            Confirm(destination==0,"Plan · arrêt sur une autre page");
            for(int k=3;k<guidePages.Length;k++)yield return Tap(X+128,Y+16);
            yield return Tap(X+107,Y+62);
            Confirm(destination==ForgesId&&!OtherGuide,"Forges · guidage sur mobile");
            yield return Shot("ville-mobile-forges");
            yield return Tap(X+107,Y+62);
            Confirm(destination==0,"Forges · arrêt du guidage");
            yield return Tap(X+128,Y+16);
            Confirm(guidePage==0,"Plan · retour aux essentiels");
            To(Page.None);
            // Figer le passage des piétons durant les comparaisons des cinq interfaces.
            artReview=true;simTime=16;world.minute=870;
            Warp(V(-5.85f,.035f,5),193);pitch=0;
            destination=1;
            me.cash=800;
            Confirm(world.Checkout(me,0,"1,1,1,1,1,0,0,0,0,0",false)==null &&
                world.Checkout(me,1,"0,0,0,0,0,1,1,1,1,1",false)==null,"Ville · panier des dix objets");
            Confirm(world.Valid() && world.At(identity,0)==world.At(identity,1),"Ville · armoire sur deux emplacements");
            // Les deux derniers achats sont en réserve. Libérer une case
            // pendant la preuve puis rétablir le panier avant de tester le sac.
            var savedFov=fov;
            for(int i=0;i<11;i++)
            {
                var item=world.At(identity,i);
                selection=i<9?i:8;
                var displaced=world.At(identity,8);
                if(i>=9)Confirm(world.Move(me,displaced,11)==null&&world.Move(me,item,8)==null,"Ville · équiper la réserve");
                foreach(float angle in new[]{MinFov,MaxFov,savedFov})
                {
                    fov=angle;
                    yield return null;yield return null;
                    Confirm(myHand.body&&myHand.body.enabled&&myHand.mesh.transform.parent==avatar.RightWrist&&
                        myHand.mesh.sharedMesh==heldAssets.items[item.kind],"Ville · main "+i);
                    var p=cam.WorldToViewportPoint(myHand.body.bounds.center);
                    Confirm(p.x>0&&p.x<1&&p.y>0&&p.y<1&&p.z>cam.nearClipPlane&&Mathf.Abs(cam.fieldOfView-angle)<.01f,
                        "Objet en main "+i+" à "+angle+"° "+p);
                }
                if(i!=1)yield return Shot("ville-main-"+i);
                if(i>=9)Confirm(world.Move(me,item,i)==null&&world.Move(me,displaced,8)==null,"Ville · restaurer la réserve");
            }
            CheckProductAtlas();
            Debug.Log("RUA_HELD_FOV_OK");
            selection=4;
            for(screenView=1;screenView<=2;screenView++)yield return Shot("ville-vue-"+screenView);
            screenView=0;
            To(Page.Inventory);yield return null;yield return null;
            Confirm(!myHand.body.enabled && productAtlas && productAtlas.IsCreated(),"Ville · inventaire 3D");
            for(int k=0;k<UiNames.Length;k++)
            {
                uiStyle=k;
                yield return Shot("ville-sac-"+k);
                yield return Tap(BagCell(4).x+33,BagCell(4).y+33);
                Confirm(Picked!=null&&Picked.kind==2,"Ville · sélection dans "+UiNames[k]);
                moving=-1;
            }
            uiStyle=0;
            yield return Tap(BagCell(4).x+33,BagCell(4).y+33);
            yield return Tap(BagCell(17).x+33,BagCell(17).y+33);
            Confirm(world.At(identity,4)==null && world.At(identity,17)?.kind==2,"Ville · transfert à la dernière case");
            Confirm(!Act("move",world.At(identity,17).id,18),"Ville · refus hors sac");
            To(Page.None);notice=0;
            yield return null;yield return null;
            Confirm(!myHand.body.enabled,"Ville · main libre");
            selection=2;
            for(int k=0;k<UiNames.Length;k++)
            {
                uiStyle=k;
                To(Page.None);
                yield return Shot("ville-hud-"+uiStyle);
                To(Page.Pause);
                yield return Shot("ville-pause-"+uiStyle);
                To(Page.Options);
                yield return Shot("ville-options-"+uiStyle);
                Back();
            }
            uiStyle=0;
            To(Page.None);
            artReview=false;
            int previous=slot;
            QuitWorld();Begin(previous);
            Confirm(Running&&world.loft&&world.Capacity==18&&world.At(identity,17)?.kind==2,"Ville · reprise de l’inventaire");
            world.minute=833;
            Warp(Station.Approach,90);
            Confirm(Act("open"),"Ville · accès à la table");
            Warp(Station.At(-6.32f,4.23f,-9.13f),270);
            Confirm(Act("org",1,2,0,"La Jetée")&&Act("sit")&&Self.seated,"Ville · organisation");
            To(Page.Desk);notice=0;
            for(int k=0;k<UiNames.Length;k++){uiStyle=k;yield return Shot("ville-table-"+k);}
            To(Page.None);
            if(Self.seated)Confirm(Act("sit"),"Ville · quitter la table");
            Warp(V(6,.02f,9.4f),0);
            Confirm(Act("shop",0),"Ville · catalogue du quartier");
            shopIndex=0;ResetMarket();To(Page.Shop);notice=0;
            ChangeBasketItem(1,2);ChangeBasketItem(2,1);
            for(int k=0;k<UiNames.Length;k++){uiStyle=k;yield return Shot("ville-magasin-"+k);}
            uiStyle=0;
            yield return ShopProof();
            Debug.Log("RUA_VILLE_OK");
        }
    }
}
