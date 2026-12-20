using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        static readonly Rect MapBounds=R(24,24,150,150);
        const float MapScale=4;
        Vector2 mapOrigin;

        // Nord (+Z) en haut. Les coordonnées hors cadre restent utiles pour couper les rues.
        Vector2 MapPoint(float x,float z) => mapOrigin+new Vector2(x,-z)*MapScale;
        Vector2 MapPoint(Vector3 p) => MapPoint(p.x,p.z);
        static Vector2 MapClamp(Vector2 p,float margin) => new Vector2(
            Mathf.Clamp(p.x,MapBounds.xMin+margin,MapBounds.xMax-margin),
            Mathf.Clamp(p.y,MapBounds.yMin+margin,MapBounds.yMax-margin));

        void MapBlock(float west,float east,float south,float north,Color color)
        {
            var a=MapClamp(MapPoint(west,north),0);
            var b=MapClamp(MapPoint(east,south),0);
            if(b.x>a.x&&b.y>a.y)Block(a.x,a.y,b.x-a.x,b.y-a.y,color);
        }
        void MapRoad(float left,float right)
        {
            MapBlock(left,right,-3.6f,3.6f,A(Color.black,.4f));
            for(float x=left+1.2f;x+1.8f<right;x+=4)
                MapBlock(x,x+1.8f,-.15f,.15f,A(HudPaper,.42f));
        }
        void MapDistrict()
        {
            Block(MapBounds.x,MapBounds.y,MapBounds.width,MapBounds.height,A(Color.black,.56f));
            var paving=A(HudPaper,.21f);
            MapBlock(-38,38,-6,6,paving);
            MapBlock(-29,1,6,26,paving);
            MapRoad(-34,-24);
            MapRoad(1,34);
            var building=A(HudPaper,.12f);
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
            if(world.loft)
            {
                MapBlock(-7,-1,-14,-6,building);
                MapBlock(-11.65f,-7,-14,-6,paving);
                MapBlock(-26,1,-22,-14,paving);
                MapBlock(-26,1,-20.4f,-15.6f,A(Color.black,.32f));
                MapBlock(-26,-20.4f,-30,-22,building);
                MapBlock(-9.6f,1,-30,-22,building);
                MapBlock(-20,-10,-32.8f,-22,A(HudPaper,.31f));
                MapBlock(-15.1f,-11,-30.6f,-23.1f,A(Color.black,.48f));
                MapBlock(-19,-17.94f,-31.06f,-25.65f,A(Color.black,.68f));
            }
            else MapBlock(-11,-1,-14,-6,A(HudPaper,.31f));
            MapBlock(1,11,6,14,A(HudPaper,.31f));

            // Jardin des Tilleuls, deux allées, fontaine et kiosque.
            MapBlock(-23,-1,-3.35f,20.6f,C(0x436951,.75f));
            var path=A(HudPaper,.31f);
            MapBlock(-6.9f,-5.1f,-3.35f,20.6f,path);
            MapBlock(-23,-1,3.1f,4.9f,path);
            var water=MapPoint(-11.36f,8.46f);
            if(water==MapClamp(water,6))
            {
                Dot(water.x,water.y,6,path);
                Dot(water.x,water.y,4.5f,C(0x6ca5b6));
            }
            var kiosk=MapPoint(-18.67f,13.63f);
            if(kiosk==MapClamp(kiosk,5))Border(kiosk.x-5,kiosk.y-5,10,10,path,5,2);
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

        // Le guidage du mobile suit le seuil à la sortie d'un intérieur.
        void MapGuide(Vector2 here,Vector2 end)
        {
            if(Home(player.position)||Shop(player.position))
            {
                var exit=MapPoint(Home(player.position)?DoorPoint:marketDoor);
                MapLine(here,exit,2,HudLime);
                here=exit;
            }
            float y=Mathf.Clamp(here.y,MapPoint(0,4).y,MapPoint(0,-4.8f).y);
            if(Mathf.Abs(here.x-end.x)<6)y=here.y;
            var a=new Vector2(here.x,y);
            var b=new Vector2(end.x,y);
            MapLine(here,a,2,HudLime);
            MapLine(a,b,2,HudLime);
            MapLine(b,end,2,HudLime);
        }
        // Même parcours sur le téléphone et la mini-carte. Les segments proches
        // de la gare restent sur la chaussée, le quai puis l'escalier.
        void StationRoute(Vector3 goal,System.Func<Vector3,Vector2> project,Color ink,float size)
        {
            var p=player.position;
            var a=project(p);
            void Via(Vector3 point)
            {
                var b=project(point);
                MapLine(a,b,size,ink);a=b;
            }
            var path=Station.Trail;
            int at=Station.Progress(p);
            bool inbound=destination==1;
            if(inbound)
            {
                if(at==0)
                {
                    if(Shop(p))Via(marketDoor);
                    if(p.z>4.5f)Via(V(p.x,0,4));
                    if(p.z> -3.6f)Via(V(-6,0,Mathf.Min(4,p.z)));
                    if(p.z> -3.6f)Via(path[0]);
                }
                if(at==2)Via(V(p.x,0,-18));
                if(at==3)Via(V(-17,0,p.z));
                if(at==4)Via(V(p.x,0,-31.86f));
                if(!Home(p))
                    for(int i=at+1;i<=(world.unlocked?6:5);i++)Via(path[i]);
                Via(goal);
            }
            else
            {
                if(at>0)
                {
                    if(Home(p))Via(Station.Landing);
                    if(at==2)Via(V(p.x,0,-18));
                    for(int i=at;i>=1;i--)Via(path[i]);
                    p=path[1];
                }
                if(Shop(p)){Via(marketDoor);p=marketDoor;}
                if(destination==3 && p.z<20)
                {
                    if(p.z< -3.6f)Via(path[0]);
                    Via(V(-6,0,Mathf.Max(p.z,-4.68f)));
                    Via(V(-6,0,21.6f));
                    Via(V(goal.x,0,21.6f));
                }
                else if(destination==2)
                {
                    float cross=Mathf.Clamp(p.z,-4.68f,4);
                    Via(V(p.x,0,cross));
                    Via(V(goal.x,0,cross));
                }
                Via(goal);
            }
        }
        Vector2 ProjectMini(Vector3 p)=>MapClamp(MapPoint(p),3);

        void MapPin(int id,Vector3 goal,Vector2 here)
        {
            if(!markers&&destination!=id)return;
            bool guiding=destination==id;
            var color=guiding?HudLime:HudPaper;
            var p=MapPoint(goal);
            var door=MapClamp(p,3);
            // Les icônes restent dans des bandes distinctes, même aux extrémités de la rue.
            var icon=MapClamp(p+(id==1?new Vector2(-16,22):id==2?new Vector2(16,-22):new Vector2(22,0)),12);
            float dy=here.y-icon.y;
            if(Mathf.Abs(dy)<21)
            {
                float gap=Mathf.Sqrt(21*21-dy*dy);
                icon.x=id==1?Mathf.Min(icon.x,here.x-gap):Mathf.Max(icon.x,here.x+gap);
                icon=MapClamp(icon,12);
            }
            if(guiding)
            {
                if(world.loft)StationRoute(goal,ProjectMini,HudLime,2);
                else MapGuide(here,door);
            }
            MapLine(door,icon,1.2f,A(color,.78f));
            Dot(door.x,door.y,2,color);
            float x=icon.x,y=icon.y;
            if(guiding)Dot(x,y,11,HudLime);
            Dot(x,y,9,A(Color.black,.88f));
            if(id==1)Mid("12",x-10,y-10,20,20,11,color,2);
            else if(id==2)
            {
                Border(x-3,y-6,6,7,color,3,1.5f);
                Block(x-5,y-2,10,7,color,1.5f);
            }
            else
            {
                // Losange ajouré de Décorative.
                var old=GUI.matrix;
                GUI.matrix=old*Matrix4x4.TRS(icon,Quaternion.Euler(0,0,45),Vector3.one);
                Border(-4.5f,-4.5f,9,9,color,1.5f,2);
                GUI.matrix=old;
            }
        }
        void Minimap()
        {
            var position=player.position;
            mapOrigin=MapBounds.center-new Vector2(Mathf.Clamp(position.x,-24,24),
                -Mathf.Clamp(position.z,world.loft?-20:1.5f,11.5f))*MapScale;
            var here=MapPoint(position);
            MapDistrict();
            if(markers)foreach(var member in active)
            {
                if(member.id==identity)continue;
                var friend=world.Person(member.id);
                if(friend==null)continue;
                var p=MapClamp(MapPoint(friend.pos),4);
                Dot(p.x,p.y,4,Color.black);
                Dot(p.x,p.y,2.8f,coral);
            }
            MapPin(1,HomeTarget,here);
            MapPin(2,marketDoor,here);
            MapPin(3,Street.DecorVendor,here);
            float north=MapPoint(Street.DecorVendor).x>MapBounds.center.x?MapBounds.x+10:MapBounds.xMax-10;
            if(Mathf.Abs(here.x-north)>16||here.y>MapBounds.y+29)
                Mid("N",north-7,MapBounds.y+3,14,15,10,HudPaper,2);
            MapHeading(here,player.eulerAngles.y);
        }
    }
}
