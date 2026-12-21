using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public sealed partial class Rua
    {
        // Une carte par décor. Le fond et les pictogrammes sont libérés avec RoomAssets.
        // Coordonnées des pixels en mètres, origine au milieu, nord vers les V croissants.
        const int ChartDensity=6;
        const int ChartW=200*ChartDensity, ChartH=160*ChartDensity;
        Texture2D chart, chartIcons;
        Transform chartOwner;
        RenderTexture chartView;

        void EnsureChart()
        {
            if(chart&&chartOwner==scenery)return;
            var owner=scenery.GetComponentInChildren<RoomAssets>();
            chart=owner.Keep(BakeTown(world.loft));
            chartIcons=owner.Keep(BakeSymbols());
            chartView=owner.Keep(new RenderTexture((int)MapBounds.width*2,(int)MapBounds.height*2,0)
                {name="Cartographie · cadre du radar",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp});
            chartOwner=scenery;
        }

        static Texture2D ChartImage(string title,int w,int h,Color32[] pixels)
        {
            var result=new Texture2D(w,h,TextureFormat.RGBA32,true)
            {
                name=title,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp
            };
            result.SetPixels32(pixels);
            result.Apply(true,true);
            return result;
        }

        static Texture2D BakeTown(bool loft)
        {
            const int ground=0x1c1e20, water=0x3d6273, path=0x7b817d, turf=0x395445;
            const int roof=0x383b40, wall=0x4c4f53, kerb=0x101214, avenue=0xc3c5c4, street=0xa9adad;
            var pixels=new Color32[ChartW*ChartH];
            // Coins adoucis sur le trottoir, sans fermer les débouchés des rues.
            void Area(float west,float east,float south,float north,int ink,float radius=0)
            {
                int l=Clamp(RoundToInt(west*ChartDensity)+ChartW/2,0,ChartW);
                int r=Clamp(RoundToInt(east*ChartDensity)+ChartW/2,0,ChartW);
                int b=Clamp(RoundToInt(south*ChartDensity)+ChartH/2,0,ChartH);
                int t=Clamp(RoundToInt(north*ChartDensity)+ChartH/2,0,ChartH);
                int rad=Min(RoundToInt(radius*ChartDensity),Min(r-l,t-b)/2);
                Color32 color=C(ink);
                for(int j=b;j<t;j++)
                {
                    float v=rad-Min(j-b,t-j-1)-.5f;
                    int cut=v>0?RoundToInt(rad-Sqrt(rad*rad-v*v)):0;
                    int start=l+cut+j*ChartW,end=r-cut+j*ChartW;
                    for(int i=start;i<end;i++)pixels[i]=color;
                }
            }
            void Roof(float x,float z,float w,float d,bool publicDoor=false)
            {
                float l=x-w/2,r=x+w/2,b=z-d/2,t=z+d/2;
                Area(l,r,b,t,publicDoor?0x8e9394:wall,.46f);
                Area(l+.3f,r-.3f,b+.3f,t-.3f,publicDoor?0x565c60:roof,.26f);
            }
            Area(-100,100,-80,80,ground);
            if(loft)
            {
                foreach(int side in new[]{-1,1})
                {
                    Area(-100,100,side*76-4,side*76+4,water);
                    Area(-92,92,side*71.65f-.29f,side*71.65f+.29f,wall);
                    Area(-92,92,side*CityPlan.Towpath-.91f,side*CityPlan.Towpath+.91f,path);
                }
                foreach(var garden in CityPlan.Gardens)
                    Area(garden.west,garden.east,garden.south,garden.north,turf,garden.radius);

                foreach(var lane in CityPlan.QuayPaths)
                    Area(lane.x-lane.w*.5f,lane.x+lane.w*.5f,lane.y,lane.z,path,.12f);

                Area(-47.5f,-29.95f,CityPlan.PassageZ-.82f,CityPlan.PassageZ+.82f,path);
                var home=CityPlan.Forges;
                const float mid=CityPlan.ForgesLane, margin=CityPlan.ForgesRadius;
                float turn=CityPlan.ForgesTurn;
                Area(mid-margin,mid+margin,turn-margin,45,path);
                Area(mid,home.x+margin,turn-margin,turn+margin,path);
                Area(home.x-margin,home.x+margin,turn,home.z,path);

                // D'abord tous les contours, puis les chaussées afin d'ouvrir les carrefours.
                void Road(Vector4 road,bool vertical,bool outline)
                {
                    int ink=outline?kerb:road.w>5?avenue:street;
                    float h=road.w*.48f+(outline?.53f:0);
                    float start=road.y-h,end=road.z+h;
                    if(vertical)Area(road.x-h,road.x+h,start,end,ink,h);
                    else Area(start,end,road.x-h,road.x+h,ink,h);
                }
                Area(-10.33f,-8.32f,-16,-3.35f,path);
                Area(-10.33f,-5.1f,-5.54f,-3.8f,path);
                for(int pass=0;pass<2;pass++)
                {
                    foreach(var h in CityPlan.EastWest)Road(h,false,pass==0);
                    foreach(var v in CityPlan.NorthSouth)Road(v,true,pass==0);
                    Road(CityPlan.StationLane,false,pass==0);
                }
                // Garder les traversées plus discrètes que le tracé du guidage.
                void CrossingBands(Vector4[] lanes,bool vertical)
                {
                    foreach(var crossing in CityPlan.Crossings)
                    foreach(var lane in lanes)
                    {
                        if(!CityPlan.Crosses(crossing,lane,vertical))continue;
                        for(int i=0;i<CityPlan.BandCount(lane.w);i++)
                        {
                            float offset=CityPlan.BandHeight(lane.w,i);
                            float x=crossing.x+(vertical?offset:0),z=crossing.y+(vertical?0:offset);
                            float rx=vertical?.215f:.93f,rz=vertical?.93f:.215f;
                            Area(x-rx,x+rx,z-rz,z+rz,0xe2e3dd);
                        }
                    }
                }
                CrossingBands(CityPlan.EastWest,false);
                CrossingBands(CityPlan.NorthSouth,true);
                for(int i=0;i<6;i++)Area(-10.17f,-8.43f,-16.245f-.77f*i,-15.875f-.77f*i,0xe2e3dd);
                foreach(var lot in CityPlan.Lots)
                {
                    var p=lot.Center;
                    foreach(var bay in CityPlan.LoadingBays)
                        if(bay.building==lot.name)
                            Area(lot.x-bay.x-bay.width*.5f,lot.x-bay.x+bay.width*.5f,lot.z,lot.z+2.8f,path);
                    if(lot.name=="Concessionnaire")
                    {
                        // Les deux bandes libres attestent le passage entre
                        // l'allée du garage et l'entrée de la galerie.
                        Area(lot.x-1,lot.x+1,lot.z,lot.z+8.25f,path);
                        Area(lot.x-7.1f,lot.x+7.1f,lot.z+.21f,lot.z+1.49f,wall);
                        foreach(var car in CityPlan.ShowCars)
                        {
                            float x=lot.x-car.x,z=lot.z-car.z;
                            Area(x-car.width*.5f,x+car.width*.5f,z-car.length*.5f,z+car.length*.5f,roof,.38f);
                        }
                    }
                    Roof(p.x,p.z,lot.Width,lot.Depth,lot.kind==CityPlan.Kind.Entresol||lot.kind==CityPlan.Kind.Hall||
                        lot.PublicRoom||lot.name=="Concessionnaire"||lot.name=="Halle des taxis");
                }
                var annex=CityPlan.Annex;
                Roof(annex.center.x,annex.center.y,annex.width,annex.height);
                var hangar=CityPlan.Hangar;
                float stair=Station.Foot.x,front=Station.Offset.z+Station.StreetZ;
                Roof(hangar.center.x,hangar.center.y,hangar.width,hangar.height,true);
                Area(stair-.91f,stair+.91f,front-7.5f,front,avenue);
                for(float z=front-.9f;z>front-Station.StairRun;z-=1.2f)
                    Area(stair-.91f,stair+.91f,z-.45f,z,roof);
            }
            else
            {
                // Carte du quartier historique pour les anciens mondes.
                Area(-38,-24,-3.6f,3.6f,avenue);
                Area(1,38,-3.6f,3.6f,avenue);
                Area(-38,-29.5f,6.5f,26,roof);
                Area(1.5f,11,14.5f,26,roof);
                for(int i=0;i<3;i++)
                {
                    float x=16+i*9;
                    Roof(x,10.25f,8,7.5f);
                    Roof(x,-10.25f,8,7.5f);
                    Roof(-x,-10.25f,8,7.5f);
                }
                Roof(6,-10.25f,10,7.5f);
                Roof(-6,-10,10,8,true);
                Roof(6,10,10,8,true);
                Roof(-5,30,12,8,true);
            }

            var park=CityPlan.GrandJardin;
            Area(park.xMin,park.xMax,park.yMin,park.yMax,turf,2.2f);
            Area(-6.9f,-5.1f,-4.35f,21.6f,path);
            Area(-23.5f,-.5f,3.1f,4.9f,path);
            Area(-13.7f,-9.02f,6.12f,10.8f,path,2.34f);
            Area(-13.15f,-9.57f,6.67f,10.25f,0x5096af,1.79f);
            Area(-20.73f,-16.61f,11.57f,15.69f,wall,2.06f);
            Area(-20.35f,-16.99f,11.95f,15.31f,roof,1.68f);
            return ChartImage("RUA · Plan de ville",ChartW,ChartH,pixels);
        }

        // Un seul atlas, même dessin dans le HUD, sur le mobile et dans la légende.
        // Les formes utilisent une grille de 16 unités lissée par les niveaux de détail.
        const int IconCols=6,IconRows=4,IconSize=64;
        static Texture2D BakeSymbols()
        {
            const int w=IconCols*IconSize,h=IconRows*IconSize;
            var pixels=new Color32[w*h];
            Color32 white=new(255,255,255,255);
            System.Array.Fill(pixels,new Color32(255,255,255,0));
            int Origin(int id)=>id%IconCols*IconSize+(id/IconCols+1)*IconSize*w-w;
            int at=0;
            void Line(params float[] points)
            {
                for(int i=2;i<points.Length;i+=2)
                {
                    var a=new Vector2(points[i-2],points[i-1]);
                    var d=new Vector2(points[i],points[i+1])-a;
                    float inv=1/Max(.0001f,d.sqrMagnitude);
                    for(int y=0;y<IconSize;y++)for(int x=0;x<IconSize;x++)
                    {
                        var q=new Vector2((x+.5f)/4,(y+.5f)/4)-a;
                        if((q-d*Clamp01(Vector2.Dot(q,d)*inv)).sqrMagnitude<=.84f)
                            pixels[at+x-y*w]=white;
                    }
                }
            }
            void Ring(float cx,float cy,float r)
            {
                for(int y=0;y<IconSize;y++)for(int x=0;x<IconSize;x++)
                {
                    var q=new Vector2((x+.5f)/4-cx,(y+.5f)/4-cy);
                    if(Abs(q.magnitude-r)<.96f)pixels[at+x-y*w]=white;
                }
            }
            void Box(float l,float t,float r,float b)=>Line(l,t,r,t,r,b,l,b,l,t);
            // La pointe indique la direction et l’encoche situe le joueur.
            at=Origin(0);
            for(int y=0;y<IconSize;y++)for(int x=0;x<IconSize;x++)
            {
                float dx=Abs(x-31.5f);
                if(dx<y*.43f&&y<50+dx*.4f)pixels[at+x-y*w]=white;
            }
            at=Origin(1);Line(1.6f,8,8,2,14.4f,8);Line(3,7,3,14,6,14,6,10,10,10,10,14,13,14,13,7);
            at=Origin(2);Box(2,6,14,14);Line(5,8,5,4,7,2,9,2,11,4,11,8);
            at=Origin(3);Line(2,9,5,2,11,2,14,9,2,9);Line(8,9,8,14);Line(5,14,11,14);
            at=Origin(4);Line(9,3,7,5,7,8,2,13,3,14,8,9,11,9,14,6,14,5,11,7,9,5,10,2,9,3);
            at=Origin(5);Box(2,7,14,12);Line(3,7,5,3,11,3,13,7);Line(3,12,3,14);Line(13,12,13,14);
            Line(4,9.5f,5,9.5f);Line(11,9.5f,12,9.5f);
            at=Origin(6);Line(2,14,9,7,10,8,4,14,2,14);Line(5,3,7,2,14,9,12,11,5,4);
            at=Origin(7);Ring(11,5,3.4f);Line(8.5f,7.5f,2,14);Line(3,13,4,14);Line(5,11,6,12);
            at=Origin(8);Box(2,5,14,13);Box(6,2,10,5);Line(2,8,8,10,14,8);
            at=Origin(9);Box(1.5f,3,14.5f,13);Line(2,4,8,9,14,4);
            at=Origin(10);Line(2,14,10,6);Line(4,12,3,7,6,4,14,2,12,10,9,13,4,12);
            at=Origin(11);Ring(8,8,5);Line(8,1,8,5);Line(8,11,8,15);Line(1,8,5,8);Line(11,8,15,8);
            at=Origin(12);Box(2,2,14,14);Ring(7,8,2.6f);Line(12,7,12,9);
            at=Origin(13);Box(2,2,14,14);Ring(8,8,.44f);
            foreach(int i in new[]{5,11})foreach(int j in new[]{5,11})Ring(i,j,.44f);
            at=Origin(14);Line(6,11,6,4,13,2,13,10);Line(6,6,13,4);Ring(4,12,1.6f);Ring(11,11,1.6f);
            at=Origin(15);Line(8,1,10,6,15,6,11,9,12,14,8,11,4,14,5,9,1,6,6,6,8,1);
            at=Origin(16);Line(8,2,14,4,13,10,8,14,3,10,2,4,8,2);Line(6,7,8,9,11,6);
            at=Origin(17);Box(2,3,5,13);Box(5,3,8,13);Line(9,4,12,3,14,12,11,13,9,4);
            at=Origin(18);Box(1.5f,8,14.5f,13);Line(3,8,5,4,11,4,13,8);Line(7,2,9,2);
            Line(4,10.5f,5,10.5f);Line(11,10.5f,12,10.5f);
            at=Origin(19);Line(2,6,11,6,11,10,9,12,4,12,2,10,2,6);Line(11,6,14,6,14,9,11,10);
            Line(4,2,4,3);Line(8,2,8,3);Line(2,14,12,14);
            at=Origin(20);Line(5,2,5,14);Line(2,2,2,6,5,8,8,6,8,2);Line(13,14,13,2,11,5,11,9,13,9);
            // Deux personnes sous un toit pour la Maison de quartier.
            at=Origin(ForgesId);Line(1,6,8,2,15,6);Ring(5,8,1.25f);Ring(11,8,1.25f);
            Line(2,14,2,12,5,11,8,12,11,11,14,12,14,14);Line(8,12,8,14);
            at=Origin(21);Line(2,3,14,3,8,9,2,3);Line(8,9,8,14);Line(5,14,11,14);
            return ChartImage("RUA · Repères",w,h,pixels);
        }
    }
}
