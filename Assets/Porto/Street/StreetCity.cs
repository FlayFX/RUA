using UnityEngine;
using static UnityEngine.Mathf;
using Kind=Porto.CityPlan.Kind;
using Lot=Porto.CityPlan.Lot;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Enduit blanchi, terre cuite, tôle nervurée et sols. Les quatre mètres
        // de matière se raccordent à chaque bord et partagent un seul matériau par finition.
        Texture2D CitySurface(FinishType t)
        {
            const int n=256;
            var tex=owner.Own(new Texture2D(n,n,TextureFormat.RGBA32,true){
                name="Faubourg · "+t,filterMode=FilterMode.Trilinear,anisoLevel=6
            });
            var noise=new float[n*n];
            var rng=new System.Random(97631);
            for(int i=0;i<noise.Length;i++)noise[i]=(float)rng.NextDouble()-.5f;
            float GrainAt(int x,int y,int dx,int dy)
            {
                int a=x/dx,b=y/dy,c=(a+1)%(n/dx),d=(b+1)%(n/dy);
                float u=(float)(x%dx)/dx,v=(float)(y%dy)/dy;
                return Lerp(Lerp(noise[a+n*b],noise[c+n*b],u),Lerp(noise[a+n*d],noise[c+n*d],u),v);
            }
            Color tint=ArtPass.Paint(t switch{
                FinishType.Brick=>0xa36149,FinishType.Lime=>0xc6bfb2,FinishType.Ochre=>0xb58a60,
                FinishType.Graphite=>0x384450,FinishType.Moss=>0x738679,FinishType.Turf=>0x637a44,_=>0xaf9e82
            });
            var data=new Color32[n*n];
            for(int y=0;y<n;y++)for(int x=0;x<n;x++)
            {
                int p=x+n*y;
                float grit=noise[p],weather=GrainAt(x,y,32,32),streak=GrainAt(x,y,4,64);
                float f=1+.085f*grit+.10f*weather+.057f*streak;
                if(t==FinishType.Brick)
                {
                    int a=(x+8*(y/8%2))%16,b=y%8;
                    f+=noise[((x-a+n)%n)+y/8*n]*.16f;
                    if(a==0||b==0)f*=1.19f;
                    else if(a==1||b==7)f*=.86f;
                }
                else if(t==FinishType.Graphite)
                    f+=((x%10)==0?-.11f:(x%10)==1?.075f:0);
                else if(t==FinishType.Turf||t==FinishType.GravelPath)
                    f+=.24f*grit+.16f*GrainAt(x,y,4,4)+.13f*weather;
                Color c=tint*f;c.a=1;data[p]=c;
            }
            tex.SetPixels32(data);tex.Apply(true,true);return tex;
        }

        void CityTile(float l,float r,float near,float far,float y,FinishType type)
        {
            Panel(V(l,y,near),V(l,y,far),V(r,y,far),V(r,y,near),(r-l)*.25f,(far-near)*.25f,type);
        }

        void BuildCity()
        {
            // Le parc reste piéton. Le simple sol continu évite les accrocs de capsule
            // sur les joints de chaussée et les passages entre deux îlots.
            Group("Centre et faubourgs");
            const float x=CityPlan.X,z=CityPlan.Z;
            Solid(0,-.18f,0,2*x,.36f,2*z);
            CityTile(-x,x,-z,z,-.024f,FinishType.Limestone);
            CityTile(-x,x,50.12f,z,-.018f,FinishType.Turf);
            CityTile(-1.5f,92,-72,-51.12f,-.018f,FinishType.Turf);
            foreach(var row in CityPlan.EastWest)Boulevard(row,false);
            foreach(var row in CityPlan.NorthSouth)Boulevard(row,true);
            OpenStreets();
            foreach(int side in new[]{-1,1})
            {
                for(int j=0;j<2;j++)
                {
                    float w=j==0?184:2, d=j==0?2:144;
                    float gx=j==0?0:side*93,gz=j==0?side*73:0;
                    var tint=j==0&&side<0?0x9a9589:0x666d62;
                    if(j==1)
                    {
                        B(gx,.32f,gz,w,.68f,d,tint);
                        B(gx,.7f,gz,w+.06f,.12f,d+.06f,0x878780);
                    }
                    Solid(gx,1.75f,gz,w,3.5f,d);
                }
            }
            StationLane();
            foreach(var lot in CityPlan.Lots)BuildLot(lot);
            DecorShutter();
            CityPark();
            CityEdges();
            CanalPaths();
            VenelleForges();
            CityFurniture();
            PocketGardens();
            JardinsFleuris();
            // Les arceaux restent sur les places et les trottoirs, en retrait des parcours.
            BikeStand(-24.83f,-23.6f,0,1);
            BikeStand(-42f,40.35f,0,2);
            BikeStand(9f,22.41f,0,3);
            BikeStand(-59f,19.4f,0,4);
            BikeStand(40.9f,-12f,90,5);
            BikeStand(3f,-27f,90,6);
            BikeStand(10f,38f,0,7);
            BikeStand(-43.6f,-17.13f,0,8);
            CanalVistas();
            foreach(int id in CityPlan.TimedDoors)
                if(CityPlan.Supplier(id))SupplierShutter(id);else NightGrille(id);
        }

        void Boulevard(Vector4 lane,bool upright)
        {
            float h=lane.w*.5f;
            float start=lane.y,end=lane.z,at=lane.x;
            void Strip(float l,float r,float a,float b,int paint,float y)
            {
                if(upright)Stripe((l+r)/2,(a+b)/2,r-l,b-a,paint,y);
                else Stripe((a+b)/2,(l+r)/2,b-a,r-l,paint,y);
            }
            if(upright)CityTile(at-h,at+h,start,end,.002f,FinishType.Asphalt);
            else CityTile(start,end,at-h,at+h,0,FinishType.Asphalt);
            foreach(var crossing in CityPlan.Crossings)
            {
                if(!CityPlan.Crosses(crossing,lane,upright))continue;
                float along=upright?crossing.y:crossing.x;
                void Mark(float x,float y,float w,float d,int pigment,float height)=>
                    Strip(y-d/2,y+d/2,x-w/2,x+w/2,pigment,height);
                for(int i=0;i<CityPlan.BandCount(lane.w);i++)
                    Mark(along,at+CityPlan.BandHeight(lane.w,i),1.86f,.435f,i%3==1?0xc7c3b9:0xd4d0c4,.009f);
                foreach(int sign in new[]{-1,1})
                {
                    float z=at+sign*(h+.5f);
                    for(int i=-1;i<=1;i++)
                    {
                        float x=along+i*.605f;
                        Mark(x,z,.596f,.435f,0xc2b69c,.009f);
                        for(int m=-2;m<=2;m++)
                        for(int n=-1;n<=1;n++)
                            Mark(x+m*.115f+(n==0?.032f:0),z+n*.117f,.047f,.047f,0x978a73,.012f);
                    }
                }
            }
            bool ThroughCrossing(float x,float radius)
            {
                foreach(var c in CityPlan.Crossings)
                    if(CityPlan.Crosses(c,lane,upright)&&Abs((upright?c.y:c.x)-x)<radius+.96f)return true;
                return false;
            }
            // Marquage interrompu aux intersections.
            var cross=upright?CityPlan.EastWest:CityPlan.NorthSouth;
            bool Junction(float m,float r)
            {
                foreach(var other in cross)
                    if(at+h>=other.y && at-h<=other.z && Abs(other.x-m)<other.w*.5f+r)return true;
                return false;
            }
            for(float i=start;i<end;i+=1.2f)
            {
                var b=Min(i+1.19f,end);
                if(b-i<.015f||Junction((i+b)*.5f,.57f))continue;
                foreach(int s in new[]{-1,1})
                {
                    float e=at+s*(h+.081f);
                    Strip(e-.088f,e+.088f,i,b,0xaaa79c,.005f);
                }
            }
            // Caniveaux en fonte dans le fil d’eau. Les ouvertures suivent le sens du trottoir.
            for(float m=start+7;m<end-1.2f;m+=22.8f)
            {
                if(Junction(m,1.82f)||ThroughCrossing(m,.4f))continue;
                for(int side=-1;side<=1;side+=2)
                {
                    float rim=at+side*(h-.226f);
                    Strip(rim-.193f,rim+.193f,m-.358f,m+.358f,0x464342,.008f);
                    Strip(rim-.159f,rim+.159f,m-.314f,m+.314f,0x17191a,.009f);
                    for(int j=0;j<7;j++)
                    {
                        float q=m-.27f+.09f*j;
                        Strip(rim-.171f,rim+.171f,q-.016f,q+.016f,0x696460,.011f);
                    }
                }
            }
            if(lane.w>5)
                for(float i=start+1;i<end-1.6f;i+=4.2f)
                    if(!Junction(i+.68f,.98f)&&!ThroughCrossing(i+.68f,.89f))Strip(at-.046f,at+.046f,i,i+1.34f,0xc5bdad,.007f);
        }

        void OpenStreets()
        {
            // Aux quatre coudes de la rocade, arrondir la rive extérieure.
            foreach(float x in new[]{-89.4f,85})
            foreach(float z in new[]{-46f,45})
            {
                float radius=x<0?2.075f:2.65f;
                float sx=Mathf.Sign(x),sz=Mathf.Sign(z);
                Vector3 Arc(int i)=>V(x+sx*radius*Cos(i*PI/36),.0034f,z+sz*3.2f*Sin(i*PI/36));
                for(int j=0;j<18;j++)
                {
                    int k=vertices.Count;
                    void Corner(Vector3 p)=>Vertex(p,Vector3.up,new Vector2(p.x*.25f,p.z*.25f));
                    Corner(V(x,.0034f,z));Corner(Arc(j));Corner(Arc(j+1));
                    var road=indices[(int)FinishType.Asphalt];
                    road.Add(k);road.Add(k+(sx==sz?2:1));road.Add(k+(sx==sz?1:2));
                    var up=Vector3.up*.028f;
                    Tube(Arc(j)+up,Arc(j+1)+up,.049f,.049f,0xaba69a,Clay,8);
                }
            }
            // Fin de chaussée au jardin. Les piétons passent entre les plots.
            foreach(float x in new[]{-24f,1f})
            {
                Stripe(x,.0f,.19f,6.36f,0xbbb4a8,.011f);
                for(int i=-1;i<=1;i++)
                {
                    float z=i*2.43f;
                    if(i==0)continue;
                    Shaft(x,0,z,.73f,.086f,.071f,Iron,Metal,16);
                    Shaft(x,.57f,z,.071f,.081f,.081f,Chalk);
                    Solid(x,.35f,z,.157f,.7f,.157f);
                }
            }
        }

        // Surbaissement du trottoir, caniveau en fonte et repères de recul.
        // Le seuil affleure la voirie, sans marche devant le joueur.
        void LoadingApron(float centre,float width)
        {
            float half=width*.5f+.19f, left=centre-half,right=centre+half;
            CityTile(left,right,-2.864f,0,.009f,FinishType.Asphalt);
            Stripe(centre,-.49f,width+.08f,.214f,0x595953,.011f);
            int teeth=RoundToInt(width/.088f);
            for(int j=0;j<teeth;j++)
                Stripe(centre+((j+.5f)/teeth-.5f)*width,-.49f,.048f,.161f,0x23262a,.015f);
            for(int sign=-1;sign<=1;sign+=2)
            {
                float x=centre+sign*(half-.39f);
                Stripe(centre+sign*(half-.06f),-1.4f,.118f,2.8f,0x999990,.012f);
                Stripe(x,-1.493f,.085f,1.55f,0xe1b154,.011f);
                Stripe(x-sign*.245f,-2.22f,.414f,.094f,0xdab254,.011f);
                Stripe(x,-2.55f,.084f,.211f,0xdcb456,.011f);
            }
        }

        int cityWindowIndex;
        void BuildLot(Lot lot)
        {
            if(lot.name is "Les Ateliers" or "Dépôt municipal" or "Entrepôts")
            {
                Group(lot.name,lot.x,lot.z,lot.yaw);
                // Inclure les butoirs et le vitrage en relief pour protéger la caméra de près.
                Solid(0,3.5f,lot.d*.5f-.09f,lot.w+.14f,7,lot.d+.30f);
                Contact(lot.Center.x,lot.Center.z,lot.Width+1.55f,lot.Depth+1.54f);
                foreach(var bay in CityPlan.LoadingBays)
                    if(bay.building==lot.name)LoadingApron(bay.x,bay.width);
                if(lot.name=="Les Ateliers")HalleBrique(lot);
                else if(lot.name=="Dépôt municipal")DepotTechnique(lot);
                else PortDocks(lot);
                return;
            }
            if(lot.name=="Concessionnaire"){MotorHall(lot);return;}
            if(lot.name=="Halle des taxis"){TaxiRank(lot);return;}
            float w=lot.w,d=lot.d,eave=3.6f+(lot.floors-1)*3.09f;
            int id=Abs(RoundToInt(lot.x*11+lot.z*3));
            bool upper=lot.kind==Kind.Entresol, hall=lot.kind==Kind.Hall;
            bool living=lot.kind==Kind.Maison || lot.kind==Kind.Villa || lot.kind==Kind.Bloc;
            bool industrial=lot.kind==Kind.Atelier, night=lot.kind==Kind.Nuit;
            bool modern=industrial || night;
            var house=living?HouseAt(lot.name):default;
            var cladding=living?HouseFinish(house):null;
            int trim=lot.name=="Bar du Port"?0x334a45:night?0x27232c:industrial?0x425051:id%3==0?0x474338:id%3==1?0x425553:0x503a39;
            int stone=lot.kind==Kind.Public?0xdbd1bc:0xbba990;
            FinishType skin=lot.name=="Armurerie"?FinishType.Brick:lot.name=="Le Casse"?FinishType.Ochre:
                lot.name=="Casino Bellevue"?FinishType.Lime:lot.name=="Velours"?FinishType.Brick:
                lot.name=="Bar du Port"?FinishType.Ochre:night?FinishType.Graphite:industrial?FinishType.Brick:lot.kind==Kind.Villa?FinishType.Lime:
                (id%5) switch{0=>FinishType.Moss,1=>FinishType.Brick,2=>FinishType.Lime,3=>FinishType.Ochre,_=>FinishType.Lime};
            if(living){trim=house.paint;stone=house.stone;}
            Group(lot.name,lot.x,lot.z,lot.yaw);
            if(lot.PublicRoom)PublicInterior(lot);
            else if(!upper)
            {
                if(lot.name=="La Passerelle" || lot.name=="Les Roches")
                {
                    // Même enveloppe côté rue. Les pièces d’essai occupent le volume intérieur.
                    Solid(0,1.8f,.12f,w,3.6f,.24f);
                    Solid(0,1.8f,d-.12f,w,3.6f,.24f);
                    for(int side=-1;side<=1;side+=2)Solid(side*(w/2-.12f),1.8f,d/2,.24f,3.6f,d);
                }
                else if(!hall)Solid(0,1.8f,d/2,w,3.6f,d);
                if(hall)DecorShop(w,0xa89079);
                else if(lot.kind==Kind.Bloc)ApartmentEntry(lot,house);
                else if(living)ResidentialDoor(lot,house);
                else Arcade(lot,trim,stone,night,industrial);
            }
            B(0,(eave+3.6f)*.5f,d/2,w,eave-3.6f,d,stone);
            Solid(0,(eave+3.6f)*.5f,d/2,w,eave-3.6f,d);
            B(0,3.62f,d/2,w+.19f,.134f,d+.21f,trim);
            B(0,3.76f,d/2,w+.12f,.094f,d+.17f,stone);
            B(0,eave-.12f,d/2,w+.18f,.21f,d+.22f,trim);
            B(0,eave+.028f,d/2,w+.33f,.126f,d+.39f,stone);
            if(living)HouseRoof(lot,house,eave);
            else if(!modern)SlateRoof(w,d,eave,id);
            else
            {
                B(0,eave+.12f,d/2,w+.23f,.14f,d+.26f,Ink,Metal);
                B(w*.21f,eave+.74f,d*.61f,3.42f,1.21f,2.2f,0x626968,Metal);
                for(int j=0;j<6;j++)B(w*.21f,eave+.39f+.138f*j,d*.61f-1.11f,3.08f,.068f,.051f,Ink);
            }
            if(lot.name!="Maison de quartier")CityThreshold(lot,id,trim,stone,eave);
            if(lot.name=="Centre d’emploi")OfficeClock(StreetContent.Employment);
            if(lot.name=="Commissariat")OfficeClock(StreetContent.Police);
            var c=lot.Center;
            Contact(c.x,c.z,lot.Width+1.55f,lot.Depth+1.54f);
            // Les quatre façades existent réellement, y compris les pignons vus depuis les venelles.
            var turn=Quaternion.Euler(0,lot.yaw,0);
            for(int face=0;face<4;face++)
            {
                float span=face%2==0?w:d;
                var pos=lot.Front+turn*(face switch{0=>Vector3.zero,1=>V(-w*.5f,0,d*.5f),2=>V(0,0,d),_=>V(w*.5f,0,d*.5f)});
                Group(lot.name+" · façade",pos.x,pos.z,lot.yaw+90*face);
                if(living){HouseWall(lot,house,cladding,face,span,eave,id);continue;}
                if(face==0&&lot.name=="Maison de quartier"){ForgesEtage(eave);continue;}
                if(face==0&&lot.name=="Armurerie"){EtageBriqueterie(eave);continue;}
                if(face==0&&lot.name=="Le Casse"){EtageColombages(eave);continue;}
                if(face==0&&lot.name=="Casino Bellevue"){BellevueEtages(eave);continue;}
                if(face==0&&lot.name=="Velours"){VeloursEtage(eave);continue;}
                if(upper && face!=0)MarcheJardin(face,span);
                float y0=upper || face==0 ? 3.69f : 0;
                float edge=span*.5f;
                if(face!=0&&!upper)
                {
                    B(0,1.8f,.06f,span,3.60f,.115f,trim);
                    B(0,.26f,-.028f,span,.53f,.096f,0x685f58);
                }
                Panel(V(-edge,y0,-.012f),V(-edge,eave,-.012f),V(edge,eave,-.012f),V(edge,y0,-.012f),span/4,(eave-y0)/4,skin);
                int count=Max(2,RoundToInt(span/(industrial?4.6f:3.24f)));
                float pitch=span/count;
                for(int floor=face==0||upper?1:0;floor<lot.floors;floor++)
                {
                    if(face==1&&floor==0&&lot.name=="Maison de quartier")
                    {
                        MartinPecheur();
                        continue;
                    }
                    float y=floor==0?1.04f:4.21f+(floor-1)*3.09f;
                    for(int j=0;j<count;j++)
                    {
                        float u=(j+.5f-count*.5f)*pitch;
                        if(face%2==1&&j==count-1)continue;
                        int variant=(id+7*floor+3*j+face*3)%11;
                        float bw=industrial?pitch*.75f:modern?1.67f:1.3f;
                        if(industrial)y=floor==0?1.36f:4.56f;
                        Casement(u,y,bw,industrial?1.25f:1.83f,Style.Stucco,trim,variant);
                        if(floor>0)WindowLife(u,y,bw,industrial?1.25f:1.83f,11*(cityWindowIndex++)+variant,industrial);
                        if(face==0&&!industrial&&!night&&floor>0)
                        {
                            if(floor==1 && j%2==0)Balcony(u,y,bw+.47f,trim);
                            else if(!modern&&pitch>2.74f)
                                foreach(int k in new[]{-1,1})
                                {
                                    float b=u+k*(bw*.5f+.36f);
                                    B(b,y+.91f,-.077f,.47f,1.86f,.113f,trim);
                                    B(b,y+.91f,-.142f,.37f,1.68f,.03f,Tone(trim,1.21f));
                                    for(int t=0;t<2;t++)B(b,y+.35f+t*1.12f,-.168f,.43f,.061f,.04f,Iron,Metal);
                                }
                        }
                    }
                }
                if(face!=0 || !upper)
                {
                    float u=-edge+.22f;
                    Tube(V(u,.04f,-.133f),V(u,eave,-.133f),.057f,.057f,0x494b47,Metal,10);
                    for(float y=.72f;y<eave;y+=2.7f)B(u,y,-.12f,.17f,.057f,.17f,Iron,Metal);
                }
            }
        }

        void SlateRoof(float w,float d,float y,int i)
        {
            float ridge=y+Min(2.81f,d*.273f);
            float e=w*.5f+.16f;
            var a=V(-e,y,-.22f);var b=V(e,y,-.22f);var c=V(e,y,d+.22f);var q=V(-e,y,d+.22f);
            var l=V(-e+1.4f,ridge,d/2);var r=V(e-1.4f,ridge,d/2);
            int slate=i%4==0?0x714c42:0x383e46;
            Quad(a,l,r,b,slate);Quad(c,r,l,q,slate);Tri(a,q,l,slate);Tri(b,r,c,slate);
            Tube(l,r,.125f,.125f,Tone(slate,1.26f),Clay,12);
            foreach(int s in new[]{-1,1})
            {
                float u=s*w*.245f;
                B(u,ridge-.16f,d*.45f,.76f,1.52f,.61f,0x947367);
                B(u,ridge+.59f,d*.45f,.89f,.126f,.72f,0xb3a694);
                for(int k=0;k<2;k++)Shaft(u-.18f+k*.36f,ridge+.62f,d*.45f,.31f,.132f,.096f,0x99634a,Clay,12);
                float z=s<0?-.22f:d+.22f;
                Tube(V(-e,y,z),V(e,y,z),.083f,.083f,Iron,Metal);
            }
            // Rangs d’ardoise sur les deux versants et arêtiers sur les croupes.
            foreach(var p in new[]{a,q,b,c})
                Tube(p,p.x<0?l:r,.084f,.077f,Tone(slate,1.18f),Clay,10);
            for(int k=1;k<12;k++)
            {
                float t=k/12f;
                var v=Vector3.up*.016f;
                Tube(Vector3.Lerp(a,l,t)+v,Vector3.Lerp(b,r,t)+v,.026f,.026f,Tone(slate,.82f),Clay,6,false);
                Tube(Vector3.Lerp(q,l,t)+v,Vector3.Lerp(c,r,t)+v,.026f,.026f,Tone(slate,.82f),Clay,6,false);
                Tube(Vector3.Lerp(a,l,t)+v,Vector3.Lerp(q,l,t)+v,.026f,.026f,Tone(slate,.82f),Clay,6,false);
                Tube(Vector3.Lerp(b,r,t)+v,Vector3.Lerp(c,r,t)+v,.026f,.026f,Tone(slate,.82f),Clay,6,false);
            }
        }
        void Balcony(float x,float y,float w,int paint)
        {
            B(x,y-.095f,-.34f,w,.157f,.73f,0xc5baa2);
            B(x,y-.19f,-.32f,w-.14f,.059f,.62f,0x71665e);
            for(int j=0;j<=9;j++)
                B(x+w*(j/9f-.5f),y+.43f,-.668f,.027f,.91f,.031f,Iron,Metal);
            B(x,y+.14f,-.668f,w,.041f,.048f,Iron);
            Tube(V(x-w/2,y+.91f,-.668f),V(x+w/2,y+.91f,-.668f),.038f,.038f,paint,Metal);
            for(int j=-1;j<=1;j+=2)
            {
                B(x+j*w/2,y+.91f,-.35f,.059f,.055f,.65f,paint);
                B(x+j*w/2,y+.44f,-.35f,.031f,.91f,.028f,Iron);
            }
        }

        void Arcade(Lot lot,int trim,int stone,bool night,bool industrial)
        {
            float w=lot.w;
            int fascia=lot.kind==Kind.Public?0x213c5a:night?0x211d2d:industrial?0x664433:0x21433b;
            int accent=night?(lot.x>61?0xffb175:0xea7495):0xffdb9d;
            B(0,1.8f,lot.d/2,w,3.6f,lot.d,trim);
            B(0,.246f,-.083f,w,.49f,.17f,0x6f635b);
            B(0,3.043f,-.108f,w-.22f,.748f,.25f,fascia);
            B(0,3.447f,-.163f,w-.05f,.068f,.37f,stone);
            B(0,2.635f,-.193f,w-.22f,.055f,.45f,Iron,Metal);
            B(0,2.59f,-.316f,w-.44f,.026f,.062f,accent,Glow);
            float glass=w*.5f-1.52f;
            for(int k=-1;k<=1;k+=2)
            {
                B(k*(w/2-.19f),1.36f,-.117f,.36f,2.72f,.31f,stone);
                B(k*.51f,1.27f,-.193f,1,2.54f,.094f,fascia);
                B(k*.51f,1.51f,-.25f,.82f,1.78f,.044f,0x435561,Gloss);
                Shaft(k*.155f,.93f,-.341f,.48f,.025f,.025f,Brass,Metal);
                float x=k*(1.125f+glass/2);
                if(industrial && k==1)
                {
                    B(x,1.27f,-.123f,glass,2.54f,.16f,0x746f68,Metal);
                    for(int r=0;r<9;r++)
                    {
                        float h=.105f+r*.286f;
                        B(x,h,-.221f,glass,.038f,.038f,0x4b4945,Metal);
                        B(x,h+.026f,-.229f,glass,.015f,.042f,0x9b968a,Metal);
                    }
                    B(x,.063f,-.265f,glass,.102f,.145f,Ink);
                    B(x,.723f,-.244f,.65f,.072f,.21f,Iron,Metal);
                    B(x,.68f,-.349f,.41f,.084f,.041f,0x9c968c,Metal);
                    for(int r=-1;r<=1;r++)B(x+glass*.23f*r,1.66f,-.269f,.89f,.29f,.076f,Ink,Gloss);
                    continue;
                }
                B(x,.527f,-.163f,glass,.114f,.324f,stone);
                int count=Max(2,RoundToInt(glass/1.36f));
                for(int j=0;j<count;j++)
                {
                    float u=x-glass/2+glass/count*(j+.5f),h=glass/count*.5f-.031f;
                    Quad(V(u-h,.59f,-.136f),V(u-h,2.53f,-.136f),V(u+h,2.53f,-.136f),V(u+h,.59f,-.136f),
                         night?0x271e2d:0x273537,Gloss,night?0x633659:0x7d9398);
                    B(u-h,1.55f,-.172f,.053f,1.99f,.11f,trim,Metal);
                }
                B(x,2.12f,-.183f,glass,.052f,.063f,trim);
                if(night)B(x,1.99f,-.22f,glass-.3f,.031f,.05f,accent,Glow);
            }
            if(night)
            {
                B(0,2.535f,-.75f,3.31f,.184f,1.63f,Ink,Metal);
                B(0,2.54f,-1.591f,3.21f,.07f,.053f,accent,Glow);
            }
            if(lot.kind==Kind.Public || night)
                owner.Lights.Lantern(group.TransformPoint(V(0,2.27f,-1.47f)));
        }

        void CityEdges()
        {
            Canals();
            CanalBarge(16.4f,84.8f,-5,0);
            CanalBarge(-37.2f,105.36f,180,1);
            CanalBarge(71.85f,76.4f,180,2);
            CanalBarge(-56.8f,-76.6f,0,3);
            CanalBarge(16.1f,-89.5f,179,1);
            Group("Viaduc");
            for(int i=-7;i<=7;i++)
            {
                float x=i*16f;
                ViaductCap(x);
                B(x,3.45f,-97,2.8f,11,5,0x736e64);
                B(x,9.17f,-97,16.05f,1.34f,7,0x807973);
                B(x,10.18f,-93.54f,16.06f,.77f,.28f,Iron);
                B(x,10.18f,-100.46f,16.06f,.77f,.28f,Iron);
                Shaft(x,9.73f,-96,6.23f,.087f,.061f,Ink,Metal);
                Tube(V(x,15.75f,-96),V(x+16,15.75f,-96),.027f,.027f,Iron,Metal,6);
            }
            Horizon();
        }
        // Positions communes aux platanes et aux vivaces du mail.
        static readonly Vector2[] GardenTrees={
            new Vector2(-25.3f,7f),
            new Vector2(-25.5f,16f),
            new Vector2(-34.9f,32f),
            new Vector2(-25f,23f),
            new Vector2(-25.3f,-28f),
            new Vector2(-14f,23f),
            new Vector2(4f,17f),
            new Vector2(27f,36f),
            new Vector2(-55f,6f),
            new Vector2(40.62f,12f),
            new Vector2(-59.15f,27f),
            new Vector2(78f,29.5f),
            new Vector2(20f,-38f),
            new Vector2(-69f,-41f),
            new Vector2(20f,38f),
            new Vector2(-19f,38f),
            new Vector2(-7f,38.1f),
            new Vector2(1.4f,38.2f),
            new Vector2(-40f,31.5f),
            new Vector2(-84f,27.9f),
            new Vector2(-79f,40.4f),
            new Vector2(-70.5f,14f),
            new Vector2(-39f,-41f),
            new Vector2(-63f,-41.3f),
            new Vector2(2.5f,-40.1f),
            new Vector2(8.3f,-36.5f),
            new Vector2(45.22f,-36.5f),
            new Vector2(63.36f,-37f),
            new Vector2(52f,-28.55f),
            new Vector2(69.2f,-28.21f),
            new Vector2(41f,30.36f),
            new Vector2(-72.06f,-40.5f),
            new Vector2(40.55f,38f),
            new Vector2(48f,20.68f),
            new Vector2(15.5f,-36.92f)
        };

        void VenelleForges()
        {
            Group("Passage de la Rotonde");
            const float through=CityPlan.PassageZ;
            CityTile(-44.5f,-33.55f,through-.82f,through+.82f,.008f,FinishType.GravelPath);
            for(int side=-1;side<=1;side+=2)
                Stripe(-39.025f,through+side*.735f,10.95f,.1f,0x9e6351,.011f);
            Group("Venelle des Forges");
            const float x=CityPlan.ForgesLane,h=CityPlan.ForgesRadius;
            float z=CityPlan.ForgesTurn,door=CityPlan.Forges.x;
            // Pavés clairs et fils de brique, affleurant le trottoir. Pas de marche au seuil.
            CityTile(x-h,x+h,z-h,41.8f,.012f,FinishType.GravelPath);
            CityTile(x+h,door+h,z-h,z+h,.012f,FinishType.GravelPath);
            CityTile(door-h,door+h,z+h,CityPlan.Forges.z,.012f,FinishType.GravelPath);
            for(int side=-1;side<=1;side+=2)
            {
                float edge=side*(h-.085f);
                Stripe(x+edge,(28.2f+41.8f)*.5f,.105f,13.6f,0x9e6351,.015f);
                Stripe((door+x)*.5f,z+edge,door-x-2*h,.105f,0x9e6351,.015f);
            }
        }

        void CityFurniture()
        {
            Group("Alignement du canal");
            for(int i=-5;i<=5;i++)
            {
                float x=i*16.78f;
                float north=i switch{-2=>-35.22f,1=>17.1f,5=>85.1f,_=>x};
                float south=i switch{-4=>-68.42f,-2=>-32.50f,5=>82.55f,_=>x};
                PlaneTree(north,Min(67.1f,67+Cos(i)*1.2f),7.5f+Cos(3*i),-.018f,.95f);
                PlaneTree(south,-67,6.73f+Cos(i),x< -1.5f?-.024f:-.018f,.91f);
            }
            foreach(float x in new[]{-87.1f,-64f,-37f,-10f,11.22f,37f,60f,85.1f})
            {
                PlaneTree(x,53,7.2f,-.018f);
                ParkShrubs(x+1.63f,53,.92f,-.018f);
            }
            foreach(float x in new[]{-36.3f,-7f,9.2f,30f,51f,67f,87.66f})PlaneTree(x,-55,6.72f,x< -1.5f?-.024f:-.018f);
            // Les massifs restent entièrement hors de la chaussée et des bâtiments.
            foreach(var loc in GardenTrees)
            {
                float rise=Sin(loc.x*2+loc.y*.81f);
                PlaneTree(loc.x,loc.y,7.3f+rise*1.27f,.006f,.87f+rise*.095f);
                ParkShrubs(loc.x+.73f,loc.y+.42f,.88f,.006f);
                CityTile(loc.x-1.23f,loc.x+1.84f,loc.y-1.3f,loc.y+1.27f,.006f,FinishType.Turf);
            }
            foreach(var road in CityPlan.EastWest)
            {
                float s=road.x<0?-1:1;
                Group("Éclairage public",0,road.x+s*(road.w*.5f+.83f));
                for(float x=road.y< -80?-86:road.y+6;x<road.z-2;x+=16.5f)
                {
                    if(Abs(x+29.95f)<4.52f||Abs(x-36)<4.7f||Abs(x-14)<3.41f||Abs(x+47.5f)<3.2f)continue;
                    if(road.x==0 && (x< -34 && x> -44||Abs(x-40.27f)<1.45f||Abs(x-80.73f)<1.45f))continue;
                    if(road.x==-21&&x< -72)continue;
                    if(road.x==-24&&Abs(x-36)<5)continue;
                    // F-Market éclaire déjà son seuil. Laisser libres les deux
                    // files de passants et le guidage vers l’entrée.
                    if(road.x==0&&x==7)continue;
                    // Les mâts se placent entre les portes de livraison.
                    if(road.x==-46 && x==-69.5f)Lamp(-68.37f);
                    else if(road.x==-46 && x==-53)Lamp(-55.65f);
                    else if(road.x==23 && x==-53)
                    {
                        Group("Lampadaire des Forges",0,26.13f);
                        Lamp(x);
                        Group("Éclairage public",0,road.x+s*(road.w*.5f+.83f));
                    }
                    else Lamp(x);
                }
            }
            foreach(var pos in CityPlan.Parked)
                Stationnement(pos);
        }
    }

    public static partial class Rooms
    {
        internal static void DistrictSigns(Transform root)
        {
            foreach(var lot in CityPlan.Lots)
            {
                if(lot.kind!=Kind.Public&&lot.kind!=Kind.Nuit&&lot.kind!=Kind.Atelier&&lot.kind!=Kind.Boutique)continue;
                if(lot.name=="Halle des taxis")
                {
                    for(int i=0;i<3;i++)
                    {
                        float taxiX=lot.x+(i==0?6.7f:i==1?3.5f:-6.7f);
                        Lettering(root,"TAXI",taxiX,i!=1?1.698f:1.565f,lot.z-3.29f,.413f,.133f,0x151410,180);
                    }
                    continue;
                }
                if(lot.name=="Concessionnaire")
                {
                    Lettering(root,"VÉLA",lot.x+3.38f,5.33f,lot.z+.223f,4.7f,1.25f,0xfff7e7,lot.yaw);
                    Lettering(root,"AUTOMOBILES",lot.x-4.36f,5.16f,lot.z+.223f,3.4f,.43f,0xe2e9ea,lot.yaw);
                    continue;
                }
                // L’activité se lit dans la devanture. Seuls les commerces avec
                // un nom propre et les services d’accueil portent un lettrage.
                if(lot.name=="Commissariat")
                {
                    Lettering(root,"POLICE",lot.x-4.33f,3.05f,lot.z-.245f,3.42f,.42f,0xffefd5,0);
                    continue;
                }
                if(lot.name=="Poste")
                {
                    Lettering(root,"POSTE",lot.x-3.06f,3.04f,lot.z-.25f,1.8f,.41f,0xffefd5,0);
                    continue;
                }
                if(lot.name=="Centre d’emploi")
                {
                    // Inscription déportée sur la baie de l'attente. L'auvent
                    // du passage central la masquait depuis le trottoir opposé.
                    var p=lot.Front+Quaternion.Euler(0,lot.yaw,0)*new Vector3(-3.37f,3.057f,-.25f);
                    Lettering(root,"EMPLOI",p.x,p.y,p.z,2.63f,.397f,0xffefd5,lot.yaw);
                    continue;
                }
                if(lot.name=="Le Silo")
                {
                    Lettering(root,"SILO",lot.x,3.011f,lot.z-1.523f,2.24f,.398f,0xb6f6e7,lot.yaw);
                    continue;
                }
                if(lot.name=="Casino Bellevue")
                {
                    Lettering(root,"BELLEVUE",lot.x,3.04f,lot.z-1.675f,3.45f,.44f,0xffebc3,lot.yaw);
                    continue;
                }
                if(lot.name=="Velours")
                {
                    Lettering(root,"VELOURS",lot.x,3.025f,lot.z+1.898f,4.4f,.48f,0xffebc3,lot.yaw);
                    continue;
                }
                string label=lot.name switch {
                    "Chez Alma"=>"Chez Alma", "La Rotonde"=>"La Rotonde", "Bar du Port"=>"Le Port", _=>null };
                if(label==null)continue;
                bool night=lot.kind==Kind.Nuit;
                var sign=lot.Front+Quaternion.Euler(0,lot.yaw,0)*new Vector3(0,3.05f,-.245f);
                Lettering(root,label,sign.x,sign.y,sign.z,Mathf.Min(lot.w*.52f,night?5.1f:4.3f),
                    night?.63f:.46f,night?0xffac95:0xffe8bd,lot.yaw);
            }
        }
    }
}
