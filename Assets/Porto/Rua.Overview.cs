using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        Page overviewReturn;
        float overviewZoom=1;
        Vector2 overviewOffset,overviewDown,overviewPan;
        int overviewPin;
        bool overviewDrag;

        void ResetOverview()
        {
            overviewOffset=Vector2.zero;
            overviewZoom=1;
            overviewDrag=false;
        }

        void OpenOverview()
        {
            overviewReturn=page;
            ResetOverview();
            To(Page.Overview);
        }

        void OverviewZoom(float factor,Vector2 pivot)
        {
            float next=Mathf.Clamp(overviewZoom*factor,1,4.5f);
            var offset=pivot-mapFrame.center;
            overviewOffset=offset+(overviewOffset-offset)*(next/overviewZoom);
            overviewZoom=next;
        }

        void Overview()
        {
            // Même plan et même réseau piéton que sur le mobile. Le nord reste
            // fixe et le point sous la souris reste en place pendant le zoom.
            var e=Event.current;
            bool draw=e.type==EventType.Repaint;
            float panel=width-326,top=74,h=height-top-70;
            Block(0,0,width,height,C(0x101115));
            Text("RUA",26,12,86,48,31,milk,2);
            Text("PLAN DE VILLE",117,16,232,41,17,muted,1);
            Right(world.Clock,panel-126,17,100,36,17,milk);
            if(CloseButton(width-60,19)){Back();return;}
            mapFrame=R(24,top,panel-36,h);
            float fit=Mathf.Min((mapFrame.width-32)/(2*CityPlan.X),(h-32)/(2*CityPlan.Z));
            Vector2 cursor=e.mousePosition;
            bool over=mapFrame.Contains(cursor);
            if(over&&e.type==EventType.ScrollWheel)
            {
                OverviewZoom(Mathf.Pow(1.095f,-e.delta.y),cursor);
                e.Use();
            }
            if(overviewDrag&&e.type==EventType.MouseDrag)
            {
                overviewOffset=overviewPan+(cursor-overviewDown);
                e.Use();
            }
            mapScale=fit*overviewZoom;
            Vector2 max=new(Mathf.Max(0,CityPlan.X*mapScale+16-mapFrame.width/2),
                Mathf.Max(0,CityPlan.Z*mapScale+16-h/2));
            overviewOffset=Vector2.Min(max,Vector2.Max(-max,overviewOffset));
            mapOrigin=mapFrame.center+overviewOffset;
            int hovered=0;
            var visible=R(mapFrame.x+12,top+12,mapFrame.width-24,h-24);
            float row=Mathf.Min(34,(h-38)/GuideCount);
            // Séparer la flèche des pictogrammes, en gardant les vraies portes
            // comme extrémités de trajet et comme cibles de clic secondaires.
            var here=MapPoint(player.position);
            int last=world.DrumTrial?RocksId:destination==PinId?PinId:GuideCount;
            float nearest=12*12;
            int doorHit=0;
            for(int id=1;id<=last;id++)
            {
                mapIcons[id]=Vector2.zero;
                if(id==PinId&&destination!=PinId)continue;
                if(id!=PinId && R(panel,top+38+row*(GuideRow(id)-1),302,row).Contains(cursor))hovered=id;
                var door=MapPoint(MapGoal(id));
                if(!visible.Contains(door))continue;
                var icon=door;
                if(id!=PinId && (door-here).sqrMagnitude<23*23)
                {
                    // Sur le pas de la porte, dégager la chaussée côté public.
                    var toRoof=(MapPoint(guideLots[id].Center)-door).normalized;
                    var onRoof=door+toRoof*25;
                    if(visible.Contains(onRoof)&&PinSpace(here,onRoof,id-1))icon=onRoof;
                }
                mapIcons[id]=icon=PinPosition(here,icon,id);
                if(!over||id==PinId)continue;
                float distance=(icon-cursor).sqrMagnitude;
                if(distance<=nearest){hovered=id;nearest=distance;}
                if((door-cursor).sqrMagnitude<=11*11)doorHit=id;
            }
            if(hovered==0)hovered=doorHit;
            // Le symbole de l'entrée prime sur le toit d'un voisin.
            if(over && hovered==0)
            {
                var xy=(cursor-mapOrigin)/mapScale;
                var site=V(xy.x,0,-xy.y);
                for(int i=1;i<=GuideCount;i++)
                    if(guideLots[GuideId(i)].Contains(site)){hovered=GuideId(i);break;}
            }
            if(over && e.type==EventType.MouseDown && e.button==0)
            {
                overviewDown=cursor;overviewPan=overviewOffset;
                overviewDrag=true;overviewPin=hovered;e.Use();
            }
            if(overviewDrag&&e.type==EventType.MouseUp)
            {
                if(over && hovered==overviewPin && (cursor-overviewDown).sqrMagnitude<25)
                {
                    var pick=(cursor-mapOrigin)/mapScale;
                    if(hovered>0){destination=hovered;Sound(0);}
                    else if(Mathf.Abs(pick.x)<=CityPlan.X && Mathf.Abs(pick.y)<=CityPlan.Z)
                    {
                        if(StreetNetwork.SetPin(V(pick.x,0,-pick.y))){destination=PinId;Sound(0);}
                    }
                }
                overviewDrag=false;e.Use();
            }
            int meters=0;
            if(draw)
            {
                Block(24,top,mapFrame.width,h,C(0x1c1d23));
                MapDistrict();
                int focus=hovered>0?hovered:destination;
                if(focus>0 && focus!=PinId)
                {
                    var lot=guideLots[focus];
                    var center=MapPoint(lot.Center);
                    var half=new Vector2(lot.Width,lot.Depth)*(mapScale*.5f);
                    var lo=Vector2.Max(mapFrame.min,center-half);
                    var hi=Vector2.Min(mapFrame.max,center+half);
                    if(hi.x>lo.x && hi.y>lo.y)
                        Block(lo.x,lo.y,hi.x-lo.x,hi.y-lo.y,A(focus==destination?MapPurple:milk,.4f),2);
                    Mid(GuideTitle(focus)+"  /  "+GuideStatus(focus),281,15,panel-424,42,16,milk,1);
                }
                if(destination>0)meters=Mathf.CeilToInt(MapGuide(destination,true));
                for(int i=1;i<=last;i++)
                    if(mapIcons[i]!=Vector2.zero)MapLeader(i,MapPoint(MapGoal(i)),mapIcons[i]);
                for(int i=1;i<=last;i++)
                {
                    var p=mapIcons[i];
                    if(p==Vector2.zero)continue;
                    if(i==hovered)Dot(p.x,p.y,15,A(MapPurple,.52f));
                    MapSymbol(i,p,i==destination);
                }
                foreach(var member in active)
                {
                    if(member.id==identity)continue;
                    var friend=world.Person(member.id);
                    if(friend==null)continue;
                    var p=MapPoint(friend.pos);
                    if(visible.Contains(p)){Dot(p.x,p.y,6,Color.black);Dot(p.x,p.y,4,coral);}
                }
                if(visible.Contains(here))MapHeading(here,player.eulerAngles.y);
                Block(34,top+10,36,36,A(Color.black,.74f),2);
                Mid("N",34,top+10,36,36,17,milk,2);
                float bar=(overviewZoom>2?5:10)*mapScale;
                Block(45,top+h-20,bar,2,milk);
                Text(overviewZoom>2?"5 m":"10 m",52+bar,top+h-32,58,24,13,milk,2);
            }
            Block(panel,top,302,h,C(0x1b1c21));
            Kicker("DESTINATIONS",panel+16,top+10,218,muted);
            Right(GuideCount.ToString(),panel+237,top+6,48,24,14,muted);
            for(int index=1;index<=GuideCount;index++)
            {
                int i=GuideId(index);
                float y=top+38+(index-1)*row;
                bool on=destination==i;
                if(on||i==hovered)Block(panel,y,302,row,on?MapPurple:C(0x393841));
                if(draw)
                {
                    MapSymbol(i,new Vector2(panel+20,y+row/2),on);
                    Text(GuideTitle(i),panel+41,y,226,row,15,on?dark:milk,on?2:1);
                }
                if(Hit(R(panel,y,302,row)))
                {
                    destination=i;Sound(0);
                    if(!visible.Contains(MapPoint(MapGoal(i))))ResetOverview();
                }
            }
            float by=height-54;
            if(Button("−",24,by,42,36,false,20))OverviewZoom(.8f,mapFrame.center);
            if(Button("+",72,by,42,36,false,20))OverviewZoom(1.25f,mapFrame.center);
            if(Button("Recentrer",122,by,119,36))ResetOverview();
            Text("Molette · Zoom    Glisser · Déplacer",265,by,388,36,14,muted);
            if(destination>0)
            {
                if(draw)Right(GuideTitle(destination)+"  /  "+meters+" m",panel-313,by,292,36,15,MapPurple,2);
                if(Button("Arrêter le guidage",panel,by,302,36))destination=0;
            }
            else Mid("Clique sur un lieu ou une rue",panel,by,302,36,14,muted,1);
        }
    }
}
