using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;

namespace Porto
{
    public sealed partial class Rua
    {
        static string Metric(double n) => n.ToString("0.0",CultureInfo.InvariantCulture);
        static float MemoryMB => Profiler.GetTotalAllocatedMemoryLong()/1048576f;

        // Captured on a private offscreen desktop. Pacing is capped as in a normal play session.
        IEnumerator Bench()
        {
            Begin(0); Warp(Station.Approach,0); Confirm(Act("open"),"Ouverture du studio");
            string[] names={"quais","studio","boutique","soir","rue-nuit","gare","bus","villas","serres","sorties","forges","canal","feuillage","silo","port","bellevue","velours","blason","bagagerie","vela","parvis-nuit"};
            Vector3[] points={V(-9,0,-2),Station.At(-8.41f,4.23f,-9.31f),V(6,0,7.6f),V(12,0,2),V(-6,0,-2.8f),V(-9.32f,0,-15.26f),V(-17,0,-23.1f),V(-38,0,44),V(-50,0,-1.6f),V(39,0,1),V(-53,0,1),V(63,0,69.75f),V(-15.23f,0,16.97f),V(50,.04f,10),V(72,.04f,-8),V(71,.04f,8.6f),V(51,.04f,-8.2f),V(-79,.04f,-8.2f),V(-43,.04f,-28.2f),V(-77.84f,.04f,-23.35f),V(-77.79f,.04f,-23.15f)};
            float[] facing={57,113,0,-110,76,215,150,62,121,77,290,49,287,0,180,0,180,180,180,145,144};
            float[] hours={13,14,9,19.3f,23,13,22,11,15,23,17,16,14,23.6f,19,23.7f,23.9f,15,21.3f,14,23.1f};
            var ms=new List<float>(950);
            Debug.Log("RUA_BENCH "+Screen.width+"x"+Screen.height+" "+SystemInfo.graphicsDeviceName+" "+SystemInfo.graphicsDeviceType);
            for(int j=0;j<names.Length;j++)
            {
                Warp(points[j],facing[j]);pitch=j==1?4:j==5?-12:j==11?9:j==12?-31:0;
                world.minute=hours[j]*60;
                screenView=j==3?1:0;
                yield return new WaitForSecondsRealtime(1.3f);
                float start=Time.realtimeSinceStartup;
                ms.Clear();
                while(Time.realtimeSinceStartup-start<8)
                {
                    float a=(Time.realtimeSinceStartup-start)*.7854f;
                    player.eulerAngles=V(0,facing[j]+Mathf.Sin(a)*(j==1||j==2?30:64),0);
                    FindFocus();
                    yield return null;
                    ms.Add(Time.unscaledDeltaTime*1000);
                }
                float duration=Time.realtimeSinceStartup-start;
                Confirm(ms.Count>2,"Mesures disponibles");
                ms.Sort();
                Debug.Log("RUA_BENCH "+names[j]+" fps="+Metric(ms.Count/duration)+" p50_ms="+Metric(ms[ms.Count/2])+
                    " p95_ms="+Metric(ms[(int)(ms.Count*.95f)])+" p99_ms="+Metric(ms[(int)(ms.Count*.99f)])+
                    " max_ms="+Metric(ms[ms.Count-1])+" alloc_MiB="+Metric(MemoryMB));
            }
            Debug.Log("RUA_BENCH_OK");
            Application.Quit();
        }

        static int ReadDays()
        {
            var args=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(args,"-days");
            return i>=0 && i<args.Length-1 && int.TryParse(args[i+1],out int n)?Mathf.Clamp(n,1,6):1;
        }
        // L’invité déplace l’étagère chargée puis l’hôte retire et rétablit son accès.
        IEnumerator ShareRack(bool host,int players)
        {
            var initial=Station.At(-3,4.2f,-10);
            var moved=Station.At(-3.25f,4.2f,-10.5f);
            var desk=Station.At(-6.32f,4.23f,-9.13f);
            if(host)
            {
                yield return WaitUntilProof(()=>world.items[0].yaw==90,"Rotation de l’invité reçue");
                Confirm(world.items[1].support==1 && world.items[1].yaw==90 && world.Valid(),"Contenu partagé");
                Confirm(Act("rights",Member.Furniture,text:"local-2"),"Aménagement désactivé");
                yield return WaitUntilProof(()=>Distance(world.Person("local-2").pos,desk)<.2f,"Retour de l’invité à la table");
                Confirm(world.items[0].yaw==90 && Act("rights",Member.Furniture,text:"local-2"),"Seconde rotation refusée");
                Warp(Station.At(-4.84f,4.22f,-8.59f),128);
                Confirm(Act("relocate",1,0,world.items[0].change,point:initial,angle:0),"Retour de l’étagère par l’hôte");
                Warp(desk,270);
            }
            else
            {
                yield return WaitUntilProof(()=>Running&&world.items.Count==2&&active.Count==players,"Étagère accessible à l’invité");
                Warp(Station.At(-3,4.22f,-7.91f),180);
                Confirm(Act("relocate",1,0,world.items[0].change,point:moved,angle:90),"Déplacement par invité");
                yield return WaitUntilProof(()=>!Waiting("relocate")&&!me.Allows(Member.Furniture),"Restriction reçue");
                Confirm(world.items[1].yaw==90&&Act("relocate",1,0,world.items[0].change,point:initial,angle:0),"Tentative sans droit");
                yield return WaitUntilProof(()=>!Waiting("relocate"),"Réponse de l’hôte");
                Confirm(world.items[0].yaw==90&&toastError,"Déplacement non autorisé bloqué");
                Warp(desk,270);
                yield return WaitUntilProof(()=>world.items[0].yaw==0&&me.Allows(Member.Furniture),"Retour et droit rétabli");
            }
            Debug.Log("RUA_SHARED_RACK_OK");
        }

        // Long-running soak with actual network traffic, a fresh folder and no access to player saves.
        IEnumerator Endurance()
        {
            Application.targetFrameRate=20;
            int players=Arg("-four")?4:Arg("-three")?3:Arg("-solo")?1:2;
            int days=ReadDays();
            bool host=Arg("-ruaHost"), quick=Arg("-accelerate");
            int seat=host?1:Arg("-p4")?4:Arg("-p3")?3:2;
            if(host)
            {
                Begin(0);
                Warp(Station.Approach,0); Confirm(Act("open"),"Ouverture du studio");
                Warp(Station.At(-6.32f,4.23f,-9.13f),270);
                Confirm(Act("org",1,2,0,"Lumière du port"),"Organisation");
                Warp(V(6,.02f,9.4f),0);
                Confirm(Act("shop")&&Act("basket",0,0,text:"1,1,0,0,0,0,0,0,0,0")&&Act("leave"),"Mobilier de contrôle");
                Warp(Station.At(-4.84f,4.22f,-8.59f),128);
                Confirm(Act("place",1,point:Station.At(-3,4.2f,-10)) && Act("place",2,1,point:Station.At(-2.69f,4.9f,-10)),"Installation");
                Warp(Station.At(-6.32f,4.23f,-9.13f),270);
                if(players>1)LaunchHost();
                Debug.Log("RUA_NET_READY");
                yield return WaitUntilProof(()=>active.Count==players,"Session complète");
                if(players>1)yield return ShareRack(true,players);
                world.minute=420;world.day=1;
                Confirm(Act("cash",25),"Frontière de départ");
            }
            else
            {
                guestIndex=seat; Connect();
                if(seat==2)yield return ShareRack(false,players);
                yield return WaitUntilProof(()=>Running&&world.deposited&&active.Count==players,"Session au complet");
            }
            double start=Time.realtimeSinceStartupAsDouble;
            float memory=MemoryMB,peak=memory;
            int last=-1,frames=0,closedCount=0,openCount=0,returns=0;
            double shortHanded=-1;
            bool wasOpen=true;
            while(true)
            {
                if(!Running){Confirm(false,"Session perdue");yield break;}
                if(active.Count!=players)
                {
                    if(shortHanded<0)shortHanded=Time.realtimeSinceStartupAsDouble;
                    if(Time.realtimeSinceStartupAsDouble-shortHanded>7)Confirm(false,"Effectif non rétabli");
                }
                else shortHanded=-1;
                float elapsed=(world.day-1)*1440+world.minute-420;
                int hour=Mathf.FloorToInt(elapsed/60);
                if(wasOpen!=world.ShopOpen)
                {
                    if(wasOpen)closedCount++;else openCount++;
                    wasOpen=!wasOpen;
                    Debug.Log("RUA_BOUNDARY "+world.day+" "+world.Clock+" open="+wasOpen);
                }
                if(elapsed>=1440*days+1)break;
                if(hour!=last)
                {
                    last=hour;
                    int sum=world.table;
                    foreach(var member in world.people)sum+=member.cash;
                    foreach(var furniture in world.items)sum+=World.Cost[furniture.kind];
                    Confirm(sum==100 && world.items.Count==2 && world.items[1].support==1 && world.Valid() && world.people.Count==players && world.org=="Lumière du port","Données à h+"+hour);
                    if(seat==2 && hour%24==7)
                    {
                        QuitWorld();
                        yield return new WaitForSecondsRealtime(.32f);Connect();
                        yield return WaitUntilProof(()=>Running&&active.Count==players&&me.id=="local-2"&&
                            me.cash==0&&world.items.Count==2&&world.unlocked,"Retour quotidien de P2");
                        returns++;
                    }
                    if(host && hour<24*days)
                    {
                        if(hour%4==2)
                        {
                            Warp(Station.At(-4.84f,4.22f,-8.59f),128);
                            int move=hour/4;
                            var point=Station.At(-3+(move%2==0?-.31f:.31f),4.38f+.52f*(move%4),-10);
                            Confirm(Act("take",2)&&Act("place",2,1,point:point),"Rangement h+"+hour);
                        }
                        Warp(Station.At(-6.32f,4.23f,-9.13f),270);
                        Confirm(Act("cash",hour%2==0?5:-5),"Transfert h+"+hour);
                        var loaded=storage.Load(slot);
                        Confirm(loaded!=null&&loaded.table==world.table&&loaded.revision==world.revision&&loaded.day==world.day,"Lecture h+"+hour);
                        if(hour%6==0)
                        {
                            storage.Export(world);
                            var exchange=storage.Read(storage.Exchange);
                            Confirm(exchange!=null && exchange.table==world.table && exchange.people.Count==players,"Export h+"+hour);
                        }
                    }
                    float mem=MemoryMB;
                    peak=Mathf.Max(peak,mem);
                    Debug.Log("RUA_HOUR h="+hour+" day="+world.day+" time="+world.Clock+" real_s="+Metric(Time.realtimeSinceStartupAsDouble-start)+
                        " members="+active.Count+" frames="+frames+" rev="+world.revision+" memory_MiB="+Metric(mem));
                }
                // Walk round the central crossing. Each player has an individual lane.
                float path=Time.unscaledTime*.66f+seat;
                float lane=-.75f+(seat-1)*.5f;
                var pos=V(lane,.02f,Mathf.Sin(path)*3.55f);
                player.SetPositionAndRotation(pos,Quaternion.Euler(0,Mathf.Cos(path)>0?0:180,0));
                me.pos=pos;me.yaw=player.eulerAngles.y;
                lastWalk=Mathf.Abs(Mathf.Cos(path))*2.34f;
                if(quick&&host)world.Advance(Mathf.Min(10,Time.unscaledDeltaTime*59));
                frames++;
                yield return null;
            }
            double duration=Time.realtimeSinceStartupAsDouble-start;
            Confirm(closedCount==days&&openCount==days,"Jours, nuits et ouvertures");
            if(seat==2)Confirm(returns==days,"Nombre de reconnexions");
            if(!quick) Confirm(duration>days*1439-1 && duration<days*1500+50,"Temps de session");
            if(host)
            {
                Confirm(world.table==25 && me.cash==40 && Save(false) && storage.Load(slot)?.table==25,"Solde de fin");
                yield return new WaitForSecondsRealtime(1.8f);
            }
            Debug.Log("RUA_CYCLE_OK players="+players+" days="+days+" quick="+quick+" seconds="+Metric(duration)+
                " frames="+frames+" memory_start="+Metric(memory)+" memory_peak="+Metric(peak)+" memory_end="+Metric(MemoryMB));
            Application.Quit();
        }
    }
}
