using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        static readonly Rect MapBounds=R(24,24,150,150);
        Rect mapFrame;
        float mapScale;
        Vector2 mapOrigin;
        Vector2? guideEdge;

        // Même projection, nord en haut, sur le téléphone et sur la minicarte.
        Vector2 MapPoint(float x,float z)=>mapOrigin+new Vector2(x,-z)*mapScale;
        Vector2 MapPoint(Vector3 p)=>MapPoint(p.x,p.z);
        Vector2 MapClamp(Vector2 p,float margin)=>new(
            Mathf.Clamp(p.x,mapFrame.xMin+margin,mapFrame.xMax-margin),
            Mathf.Clamp(p.y,mapFrame.yMin+margin,mapFrame.yMax-margin));

        void MapBlock(float west,float east,float south,float north,Color color)
        {
            var a=MapClamp(MapPoint(west,north),0);
            var b=MapClamp(MapPoint(east,south),0);
            if(b.x>a.x&&b.y>a.y)Block(a.x,a.y,b.x-a.x,b.y-a.y,color);
        }

        void MapDistrict()
        {
            var road=A(HudPaper,.28f);
            var building=A(HudPaper,.12f);
            var address=A(HudPaper,.36f);
            if(world.loft)
            {
                MapBlock(-CityPlan.X,CityPlan.X,-CityPlan.Z,CityPlan.Z,A(HudPaper,.045f));
                foreach(var h in CityPlan.EastWest)
                    MapBlock(h.y,h.z,h.x-h.w/2,h.x+h.w/2,road);
                foreach(var v in CityPlan.NorthSouth)
                    MapBlock(v.x-v.w/2,v.x+v.w/2,v.y,v.z,road);
                foreach(var zone in CityPlan.Gardens)
                    MapBlock(zone.west,zone.east,zone.south,zone.north,C(0x436951,.75f));
                foreach(var lot in CityPlan.Lots)
                {
                    Vector3 p=lot.Center;
                    bool shop=lot.kind==CityPlan.Kind.Entresol||lot.kind==CityPlan.Kind.Hall;
                    MapBlock(p.x-lot.Width/2,p.x+lot.Width/2,p.z-lot.Depth/2,p.z+lot.Depth/2,shop?address:building);
                }

                MapBlock(-11.65f,-7,-14,-6,road);
                MapBlock(-26,1,-20.43f,-15.57f,road);
                MapBlock(-8.8f,1,-30,-22,building);
                float stair=Station.Foot.x,front=Station.Offset.z+Station.StreetZ;
                MapBlock(-15-Station.HallWidth/2,-15+Station.HallWidth/2,front-10.8f,front,address);
                MapBlock(stair-.9f,stair+.9f,front-7.5f,front,address);
                if(mapScale>2)
                {
                    MapBlock(-14.03f,-11.65f,-30.44f,-22.92f,A(Color.black,.45f));
                    for(float z=front-.9f;z>front-Station.StairRun;z-=1.2f)
                        MapBlock(stair-.9f,stair+.9f,z-.36f,z,A(Color.black,.65f));
                }
            }
            else
            {
                // Les anciennes sauvegardes gardent le 12 en face du parc.
                MapBlock(-38,-24,-3.6f,3.6f,road);
                MapBlock(1,38,-3.6f,3.6f,road);
                MapBlock(-38,-29.5f,6.5f,26,building);
                MapBlock(1.5f,11,14.5f,26,building);
                for(int i=0;i<3;i++)
                {
                    float x=12+i*9;
                    MapBlock(x,x+8,6.5f,14,building);
                    MapBlock(x,x+8,-14,-6.5f,building);
                    MapBlock(-x-8,-x,-14,-6.5f,building);
                }
                MapBlock(1,11,-14,-6.5f,building);
                MapBlock(-11,-1,-14,-6,address);
                MapBlock(1,11,6,14,address);
                MapBlock(-11,1,26,34,address);
            }
            MapBlock(-23,-1,-3.35f,20.6f,C(0x436951,.75f));
            var path=A(HudPaper,.31f);
            MapBlock(-6.9f,-5.1f,-3.35f,20.6f,path);
            MapBlock(-23,-1,3.1f,4.9f,path);
            var water=MapPoint(-11.36f,8.46f);
            float radius=mapScale*1.7f;
            if(water==MapClamp(water,radius))
            {
                Dot(water.x,water.y,radius,path);
                Dot(water.x,water.y,radius*.75f,C(0x6ca5b6));
            }
            var kiosk=MapPoint(-18.67f,13.63f);
            if(mapScale>2&&kiosk==MapClamp(kiosk,5))Border(kiosk.x-5,kiosk.y-5,10,10,path,5,2);
        }

        static void MapLine(Vector2 a,Vector2 b,float thickness,Color ink)
        {
            Vector2 d=b-a;
            if(d.sqrMagnitude<.01f)return;
            var old=GUI.matrix;
            GUI.matrix=old*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg),Vector3.one);
            Block(-thickness/2,-thickness/2,d.magnitude+thickness,thickness,ink,thickness/2);
            GUI.matrix=old;
        }
        static void MapHeading(Vector2 p,float yaw)
        {
            var rotation=Quaternion.Euler(0,0,yaw);
            Vector2 front=rotation*Vector3.down;
            MapLine(p,p+front*9,5,Color.black);
            Dot(p.x,p.y,7,Color.black);
            MapLine(p,p+front*9,2,HudLime);
            Dot(p.x,p.y,5.3f,HudLime);
        }

        // Couper chaque tronçon, sans dessiner de faux parcours le long du cadre.
        static bool ClipAxis(float a,float d,float lo,float hi,ref float start,ref float end)
        {
            if(Mathf.Abs(d)<.0001f)return a>=lo&&a<=hi;
            float l=(lo-a)/d,h=(hi-a)/d;
            start=Mathf.Max(start,Mathf.Min(l,h));
            end=Mathf.Min(end,Mathf.Max(l,h));
            return start<end;
        }
        float MapGuide(int id,bool draw)
        {
            BuildRoute(player.position,id);
            float length=0;
            for(int i=1;i<route.Count;i++)
            {
                length+=Vector3.Distance(route[i-1],route[i]);
                if(!draw)continue;
                var a=MapPoint(route[i-1]);
                var delta=MapPoint(route[i])-a;
                float start=0,end=1;
                if(ClipAxis(a.x,delta.x,mapFrame.xMin+2,mapFrame.xMax-2,ref start,ref end)&&
                   ClipAxis(a.y,delta.y,mapFrame.yMin+2,mapFrame.yMax-2,ref start,ref end))
                {
                    MapLine(a+delta*start,a+delta*end,2,HudLime);
                    if(end<1)guideEdge=a+delta*end;
                }
            }
            return length;
        }

        void MapSymbol(int id,Vector2 icon,bool guiding,bool otherPage=false)
        {
            var color=guiding?HudLime:HudPaper;
            float x=icon.x,y=icon.y;
            if(guiding)Dot(x,y,11,HudLime);
            Dot(x,y,9,A(Color.black,.92f));
            if(id>3)
            {
                if(otherPage)Dot(x,y,4,HudLime);
                else Mid(placeLetters[(id-1)%3],x-9,y-10,18,20,13,color,2);
            }
            else if(id==1)Mid("12",x-10,y-10,20,20,11,color,2);
            else if(id==2)
            {
                Border(x-3,y-6,6,7,color,3,1.5f);
                Block(x-5,y-2,10,7,color,1.5f);
            }
            else
            {
                var old=GUI.matrix;
                GUI.matrix=old*Matrix4x4.TRS(icon,Quaternion.Euler(0,0,45),Vector3.one);
                Border(-4.5f,-4.5f,9,9,color,1.5f,2);
                GUI.matrix=old;
            }
        }

        readonly Vector2[] mapIcons=new Vector2[5];
        bool PinSpace(Vector2 here,Vector2 point,int count)
        {
            if((point-here).sqrMagnitude<23*23)return false;
            for(int i=1;i<=count;i++)if((mapIcons[i]-point).sqrMagnitude<23*23)return false;
            return true;
        }
        Vector2 PinPosition(Vector2 here,Vector2 anchor,int slotIndex)
        {
            Vector2 offset=slotIndex switch{1=>new(-18,16),2=>new(18,-13),3=>new(-18,-14),_=>new(18,16)};
            var desired=MapClamp(anchor+offset,12);
            if(PinSpace(here,desired,slotIndex-1))return desired;
            // Répartir les repères sur le bord, même si les trois visent le même coin.
            var best=desired;
            float distance=float.PositiveInfinity;
            for(int x=-3;x<=3;x++)for(int y=-3;y<=3;y++)
            {
                var p=MapClamp(desired+new Vector2(x,y)*24,12);
                float cost=(p-desired).sqrMagnitude+(p-anchor).sqrMagnitude;
                if(cost>=distance||!PinSpace(here,p,slotIndex-1))continue;
                distance=cost;
                best=p;
            }
            return best;
        }

        void MapMarkers(bool phone)
        {
            var here=MapPoint(player.position);
            if(phone||markers)foreach(var member in active)
            {
                if(member.id==identity)continue;
                var friend=world.Person(member.id);
                if(friend==null)continue;
                var p=MapClamp(MapPoint(friend.pos),5);
                Dot(p.x,p.y,5,Color.black);
                Dot(p.x,p.y,3.3f,coral);
            }
            // Le mobile affiche trois adresses et, au besoin, le guidage
            // hors page. La minicarte se limite aux essentiels ou au seul lieu visité.
            bool onlyGuide=!phone&&(!markers||destination>3);
            int first=phone?FirstGuide:1;
            int count=onlyGuide?(destination>0?1:0):phone&&OtherGuide?4:3;
            int MarkerAt(int slotIndex)=>onlyGuide||slotIndex==4?destination:first+slotIndex-1;
            for(int index=1;index<=count;index++)
            {
                int id=MarkerAt(index);
                var door=MapPoint(MapGoal(id));
                if(!phone)
                {
                    var delta=door-here;
                    float extent=Mathf.Max(Mathf.Abs(delta.x),Mathf.Abs(delta.y));
                    // Hors champ, accrocher l’icône guidée à la sortie effective de la rue.
                    float reach=mapFrame.width/2-3;
                    if(extent>reach)door=destination==id&&guideEdge.HasValue?
                        guideEdge.Value:here+delta*(reach/extent);
                }
                var icon=mapIcons[index]=PinPosition(here,door,index);
                var color=destination==id?HudLime:HudPaper;
                MapLine(door,icon,1.2f,A(color,.74f));
                Dot(door.x,door.y,2,color);
            }
            for(int index=1;index<=count;index++)
            {
                int id=MarkerAt(index);
                MapSymbol(id,mapIcons[index],destination==id,index==4);
            }
            if(phone)
            {
                Dot(here.x,here.y,6,dark);
                Dot(here.x,here.y,3.6f,milk);
            }
            else
            {
                for(int i=0;i<3;i++)
                {
                    var n=new Vector2(mapFrame.x+11+i*64,mapFrame.y+11);
                    if(!PinSpace(here,n,count))continue;
                    Mid("N",n.x-7,n.y-7,14,15,10,HudPaper,2);
                    break;
                }
                MapHeading(here,player.eulerAngles.y);
            }
        }

        void Minimap()
        {
            mapFrame=MapBounds;
            mapScale=3.3f;
            mapOrigin=mapFrame.center-new Vector2(player.position.x,-player.position.z)*mapScale;
            Block(mapFrame.x,mapFrame.y,mapFrame.width,mapFrame.height,A(Color.black,.64f));
            MapDistrict();
            guideEdge=null;
            if(destination>0)MapGuide(destination,true);
            MapMarkers(false);
        }
    }
}
