using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        static readonly Rect MapBounds=R(24,24,190,132);
        static readonly Color MapPurple=C(0xb47aff);
        static readonly Color MapBlack=C(0x0a0c0e);
        Rect mapFrame;
        float mapScale, mapBearing;
        Vector2 mapOrigin;
        Vector2? guideEdge;
        Quaternion chartAngle=Quaternion.identity;

        Vector2 MapPoint(float x,float z)
        {
            var at=mapOrigin+new Vector2(x,-z)*mapScale;
            return mapBearing==0?at:mapFrame.center+(Vector2)(chartAngle*(at-mapFrame.center));
        }
        Vector2 MapPoint(Vector3 p)=>MapPoint(p.x,p.z);
        Vector2 MapClamp(Vector2 p,float margin)=>new(
            Mathf.Clamp(p.x,mapFrame.xMin+margin,mapFrame.xMax-margin),
            Mathf.Clamp(p.y,mapFrame.yMin+margin,mapFrame.yMax-margin));

        // Le plan complet et le mobile restent au nord. Seul le fond de la minicarte
        // pivote avec le joueur, les pictogrammes et le N restent toujours debout.
        void MapDistrict(bool radar=false)
        {
            EnsureChart();
            guideEdge=null;
            float w=ChartW*mapScale/ChartDensity,h=ChartH*mapScale/ChartDensity;
            Rect Uv(Rect r)=>R(.5f+(r.xMin-mapOrigin.x)/w,.5f+(mapOrigin.y-r.yMax)/h,r.width/w,r.height/h);
            if(!radar)
            {
                GUI.DrawTextureWithTexCoords(mapFrame,chart,Uv(mapFrame));
                return;
            }
            // Le masque IMGUI tournerait avec la texture et déborderait sur les
            // quêtes. Faire pivoter uniquement la carte dans un tampon de taille fixe.
            if(Event.current.type!=EventType.Repaint)return;
            var previous=RenderTexture.active;
            bool wasSrgb=GL.sRGBWrite;
            GL.PushMatrix();
            try
            {
                RenderTexture.active=chartView;
                GL.sRGBWrite=chartView.sRGB;
                GL.LoadPixelMatrix(0,mapFrame.width,mapFrame.height,0);
                GL.MultMatrix(Matrix4x4.TRS(mapFrame.size*.5f,chartAngle,Vector3.one));
                float d=mapFrame.size.magnitude+2;
                var source=R(mapFrame.center.x-d*.5f,mapFrame.center.y-d*.5f,d,d);
                Graphics.DrawTexture(R(-d*.5f,-d*.5f,d,d),chart,Uv(source),0,0,0,0);
            }
            finally
            {
                GL.PopMatrix();
                RenderTexture.active=previous;
                GL.sRGBWrite=wasSrgb;
            }
            GUI.DrawTexture(mapFrame,chartView);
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

        void ChartGlyph(int id,Vector2 p,float size,Color ink)
        {
            var old=GUI.color;
            GUI.color=ink;
            GUI.DrawTextureWithTexCoords(R(p.x-size*.5f,p.y-size*.5f,size,size),chartIcons,
                R((id%IconCols)/(float)IconCols,(id/IconCols)/(float)IconRows,1f/IconCols,1f/IconRows));
            GUI.color=old;
        }

        void MapHeading(Vector2 p,float yaw)
        {
            EnsureChart();
            var old=GUI.matrix;
            GUI.matrix=old*Matrix4x4.TRS(p,Quaternion.Euler(0,0,yaw),Vector3.one);
            ChartGlyph(0,Vector2.zero,23,MapBlack);
            ChartGlyph(0,Vector2.zero,15,Color.white);
            GUI.matrix=old;
        }

        // Couper chaque tronçon sans dessiner de faux parcours le long du cadre.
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
            // Contour sombre continu sous tout le tracé, y compris aux virages.
            for(int pass=0;pass<(draw?2:1);pass++)
            for(int i=1;i<route.Count;i++)
            {
                // Ne compter et tracer que les tronçons à pied entre les portes.
                if(i==serviceTransition||i==streetTransition)continue;
                if(pass==0)length+=Vector3.Distance(route[i-1],route[i]);
                if(!draw)continue;
                var a=MapPoint(route[i-1]);
                var delta=MapPoint(route[i])-a;
                float start=0,end=1;
                if(ClipAxis(a.x,delta.x,mapFrame.xMin+3,mapFrame.xMax-3,ref start,ref end)&&
                   ClipAxis(a.y,delta.y,mapFrame.yMin+3,mapFrame.yMax-3,ref start,ref end))
                {
                    MapLine(a+delta*start,a+delta*end,pass==0?6:3.7f,pass==0?C(0x351d50):MapPurple);
                    if(end<1&&!guideEdge.HasValue)guideEdge=a+delta*end;
                }
            }
            return length;
        }

        void MapSymbol(int id,Vector2 icon,bool guiding,bool otherPage=false)
        {
            EnsureChart();
            float x=icon.x,y=icon.y;
            if(guiding)
            {
                Dot(x,y,11.5f,MapBlack);
                Dot(x,y,10,MapPurple);
            }
            else Dot(x,y,9.5f,MapBlack);
            if(id==PinId)
            {
                Dot(x,y,5.5f,MapBlack);
                Dot(x,y,2.5f,Color.white);
            }
            else ChartGlyph(id==RoofId||id==RocksId?1:id,icon,13,guiding?MapBlack:Color.white);
        }

        // Les emplacements correspondent aux identifiants sur la carte P.
        // Le radar et le téléphone n’utilisent que les quatre premières places.
        readonly Vector2[] mapIcons=new Vector2[RocksId+1];
        void MapLeader(int id,Vector2 door,Vector2 icon)
        {
            if((icon-door).sqrMagnitude<=100)return;
            var color=destination==id?MapPurple:Color.white;
            MapLine(door,icon,2.5f,MapBlack);
            MapLine(door,icon,1.2f,color);
            Dot(door.x,door.y,2,color);
        }
        bool PinSpace(Vector2 here,Vector2 point,int count)
        {
            if((point-here).sqrMagnitude<23*23)return false;
            for(int i=1;i<=count;i++)if((mapIcons[i]-point).sqrMagnitude<23*23)return false;
            return true;
        }
        Vector2 PinPosition(Vector2 here,Vector2 anchor,int slotIndex)
        {
            var desired=MapClamp(anchor,12);
            if(PinSpace(here,desired,slotIndex-1))return desired;
            // Écarter les repères uniquement si les emplacements réels se recouvrent.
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

        Vector2 MapRim(Vector2 delta,float margin)
        {
            var half=mapFrame.size*.5f-Vector2.one*margin;
            float extent=Mathf.Max(Mathf.Abs(delta.x)/half.x,Mathf.Abs(delta.y)/half.y);
            return mapFrame.center+delta/Mathf.Max(.0001f,extent);
        }

        int drawnSymbols;
        readonly int[] symbolIds=new int[5];
        // Sur le radar, laisser trois places aux portes proches et en réserver
        // une pour le trajet choisi. Le téléphone garde ses pages thématiques.
        readonly int[] localDoors=new int[3];
        readonly float[] localDistances=new float[3];
        int NearbyDoors(Vector2 here)
        {
            int n=0;
            void Offer(int id)
            {
                if(id==destination)return;
                var door=MapPoint(MapGoal(id));
                if(!mapFrame.Contains(door))return;
                float distance=(here-door).sqrMagnitude;
                int k=n;
                while(k>0&&distance<localDistances[k-1])
                {
                    if(k<localDoors.Length)
                    {
                        localDoors[k]=localDoors[k-1];
                        localDistances[k]=localDistances[k-1];
                    }
                    k--;
                }
                if(k==localDoors.Length)return;
                localDoors[k]=id;
                localDistances[k]=distance;
                if(n<localDoors.Length)n++;
            }
            Offer(1);
            if(world.ShopOpen){Offer(2);Offer(3);}
            if(world.loft)foreach(int id in PublicAddresses)
                if(world.DoorOpen(id))Offer(id);
            if(world.DrumTrial){Offer(RoofId);Offer(RocksId);}
            return n;
        }
        void MapMarkers(bool phone)
        {
            var here=MapPoint(player.position);
            if(phone||markers)foreach(var member in active)
            {
                if(member.id==identity)continue;
                var friend=world.Person(member.id);
                if(friend==null)continue;
                var mark=MapPoint(friend.pos);
                var p=MapClamp(mark,5);
                if(!phone && p!=mark)p=MapRim(mark-here,5);
                Dot(p.x,p.y,5,MapBlack);
                Dot(p.x,p.y,3.3f,coral);
            }

            int count=0;
            void Pin(int id)
            {
                var door=MapPoint(MapGoal(id));
                if(!phone&&!mapFrame.Contains(door))
                {
                    // Garder uniquement la sortie utile au bord du radar.
                    if(destination!=id)return;
                    door=guideEdge??MapRim(door-here,3);
                }
                ++count;
                symbolIds[count]=id;
                var icon=mapIcons[count]=PinPosition(here,door,count);
                MapLeader(id,door,icon);
            }
            if(destination>0)Pin(destination);
            if(phone)
            {
                for(int i=FirstGuide;i<EndGuide;i++)
                {
                    int id=GuideId(i);
                    if(id!=destination)Pin(id);
                }
            }
            else if(markers)
            {
                int nearby=NearbyDoors(here);
                for(int j=0;j<nearby;j++)Pin(localDoors[j]);
            }
            drawnSymbols=count;
            for(int i=1;i<=count;i++)MapSymbol(symbolIds[i],mapIcons[i],destination==symbolIds[i]);
            if(!phone)
            {
                var north=MapRim(chartAngle*Vector3.down,9);
                if(PinSpace(here,north,count))
                {
                    Dot(north.x,north.y,7,MapBlack);
                    Mid("N",north.x-7,north.y-7.5f,14,15,10,Color.white,2);
                }
            }
            MapHeading(here,phone?player.eulerAngles.y:0);
        }

        void Minimap()
        {
            mapFrame=MapBounds;
            mapScale=3.05f;
            mapOrigin=mapFrame.center-new Vector2(player.position.x,-player.position.z)*mapScale;
            mapBearing=player.eulerAngles.y;
            chartAngle=Quaternion.Euler(0,0,-mapBearing);
            Block(mapFrame.x-2,mapFrame.y-2,mapFrame.width+4,mapFrame.height+4,A(MapBlack,.78f));
            var old=GUI.color;
            GUI.color=A(Color.white,.9f);
            MapDistrict(true);
            GUI.color=old;
            if(destination>0)MapGuide(destination,true);
            MapMarkers(false);
            mapBearing=0;
            chartAngle=Quaternion.identity;
        }
    }
}
