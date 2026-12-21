using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        enum Vivace { Agapanthe, Ivoire, Soleil, Corail, Stipa }

        // Une seule matière recto verso, un maillage par jardin. Les touffes
        // n'ont ni composant de jeu ni collision et les traversées restent libres.
        void JardinsFleuris()
        {
            var leaves=owner.Own(new Material(Surface(Clay)){name="Jardins · vivaces"});
            leaves.SetFloat("_Cull",(float)CullMode.Off);
            // Réutiliser les plantations de CityFurniture, sans dupliquer les
            // positions du mail, ni semer dans une allée après déplacement.
            for(int i=0;i<CityPlan.Gardens.Length;i++)
            {
                Group("Massifs du quartier · "+(i+1));
                var lawn=CityPlan.Gardens[i];
                foreach(var tree in GardenTrees)
                {
                    if(tree.x<=lawn.west || tree.x>=lawn.east || tree.y<=lawn.south || tree.y>=lawn.north)continue;
                    // Le troène occupe déjà le quart nord-est du pied.
                    var p=new Vector3(tree.x,.009f,tree.y);
                    MeadowArc(p,.36f*PI,1.49f*PI,i==2||i==3||i==5);
                }
                switch(i)
                {
                    case 0:
                        Drift(Vivace.Ivoire,-22.36f,37.52f,-20.53f,38.68f,.31f);
                        Drift(Vivace.Agapanthe,-19.44f,36.33f,-16.51f,37.49f,-.35f);
                        break;
                    case 1:
                        Drift(Vivace.Agapanthe,-11.82f,36.77f,-7.74f,36.44f,-.22f);
                        Drift(Vivace.Ivoire,-7.37f,36.53f,-5.63f,36.94f,.08f);
                        Drift(Vivace.Stipa,-4.95f,38.59f,-2.75f,38.42f,-.17f);
                        Drift(Vivace.Agapanthe,-.38f,36.74f,3.37f,36.66f,-.42f);
                        break;
                    case 2:
                        Drift(Vivace.Soleil,18.46f,36.74f,22.17f,36.17f,-.32f);
                        Drift(Vivace.Corail,22.08f,38.46f,25.73f,38.45f,-.41f);
                        Drift(Vivace.Stipa,28.32f,36.52f,30.38f,36.96f,-.34f);
                        break;
                    case 3:
                        Drift(Vivace.Corail,2.35f,17.8f,4.36f,19.35f,.29f);
                        Drift(Vivace.Soleil,5.59f,16.53f,7.14f,16.32f,-.17f);
                        Drift(Vivace.Soleil,7.53f,19.58f,9.25f,18.92f,.12f);
                        Drift(Vivace.Corail,9.44f,18.71f,10.03f,17.21f,.13f);
                        break;
                    case 4:
                        Drift(Vivace.Ivoire,40.81f,31.78f,40.66f,35.37f,.24f);
                        Drift(Vivace.Agapanthe,42.53f,36.09f,42.69f,38.66f,-.18f);
                        break;
                    case 5:
                        Drift(Vivace.Stipa,2.33f,-37.14f,6.53f,-40.26f,.32f);
                        Drift(Vivace.Corail,4.73f,-39.89f,5.84f,-40.51f,-.1f);
                        Drift(Vivace.Stipa,10.22f,-37.41f,10.12f,-40.05f,-.19f);
                        break;
                    case 6:
                        Drift(Vivace.Stipa,15.22f,-39.37f,17.32f,-40.37f,-.26f);
                        Drift(Vivace.Ivoire,16.82f,-35.57f,19.06f,-35.35f,.08f);
                        Drift(Vivace.Stipa,21.1f,-39.91f,22.91f,-38.3f,-.41f);
                        break;
                    case 7:
                        Drift(Vivace.Stipa,44.45f,-38.1f,46.27f,-39.71f,-.35f);
                        Drift(Vivace.Agapanthe,46.95f,-35.26f,46.77f,-31.97f,-.26f);
                        break;
                }
                FinishBed();
            }
            // Les plantations s’interrompent avant les débouchés et laissent
            // toutes les planches libres. Aucune haie haute devant le canal.
            Group("Quai des Jardins · premier platelage");
            MeadowArc(V(11.22f,-.018f,53),.86f*PI,1.03f*PI,false);
            Drift(Vivace.Agapanthe,17.36f,51.3f,17.04f,54.29f,.26f);
            Drift(Vivace.Stipa,16.94f,54.52f,17.54f,56.45f,-.32f);
            Drift(Vivace.Ivoire,13.12f,55.08f,12.41f,57.12f,.21f);
            Drift(Vivace.Stipa,12.38f,57.56f,12.91f,59.89f,-.25f);
            FinishBed();
            Group("Quai des Jardins · passage des villas");
            MeadowArc(V(-37,-.018f,53),.71f*PI,1.13f*PI,true);
            Drift(Vivace.Stipa,-35.02f,54.29f,-35.16f,57.71f,.21f);
            Drift(Vivace.Corail,-35.18f,57.93f,-34.96f,59.35f,-.12f);
            Drift(Vivace.Ivoire,-35.08f,60.12f,-35.4f,62.42f,.17f);
            FinishBed();
            Group("Quai des Jardins · bout de promenade");
            MeadowArc(V(85.1f,-.018f,53),.69f*PI,1.19f*PI,false);
            Drift(Vivace.Stipa,80.66f,50.88f,80.36f,53.37f,.21f);
            Drift(Vivace.Soleil,80.26f,53.58f,80.49f,55.59f,.15f);
            FinishBed();
            Group("Quai de la Traverse · graminées");
            MeadowArc(V(9.2f,-.018f,-55),.14f*PI,1.04f*PI,true);
            Drift(Vivace.Stipa,9.4f,-57.17f,9.14f,-60.44f,-.1f);
            Drift(Vivace.Corail,9.05f,-60.72f,9.44f,-62.03f,.14f);
            FinishBed();

            Group("Quai des Jardins · entrée ouest");
            MeadowArc(V(-87.1f,-.018f,53),.73f*PI,1.12f*PI,false);
            FinishBed();
            Group("Quai des Jardins · cour des Pins");
            MeadowArc(V(-64,-.018f,53),.79f*PI,1.06f*PI,true);
            FinishBed();
            Group("Quai de la Traverse · entrée est");
            MeadowArc(V(87.66f,-.018f,-55),.08f*PI,.98f*PI,false);
            FinishBed();

            void FinishBed()
            {
                if(vertices.Count==0)return;
                Flush();
                var canopy=group.GetComponent<MeshRenderer>();
                canopy.sharedMaterial=leaves;
                canopy.shadowCastingMode=ShadowCastingMode.Off;
                var lod=group.gameObject.AddComponent<LODGroup>();
                lod.SetLODs(new[]{new LOD(.059f,new Renderer[]{canopy})});
                lod.RecalculateBounds();
            }

            // Deux rangs en quinconce le long d'une même courbe, avec des ports
            // et tailles variables. Ne pas décaler la graine de la ville.
            void Drift(Vivace species,float x,float z,float endX,float endZ,float bend)
            {
                var a=V(x,.009f,z);
                var b=V(endX,.009f,endZ);
                var along=(b-a).normalized;
                var cross=Vector3.Cross(along,Vector3.up);
                int count=CeilToInt((a-b).magnitude/.25f);
                for(int k=0;k<=count;k++)
                {
                    float t=k/(float)count;
                    float phase=2.39f*k+x+endZ;
                    float wave=Sin(PI*t);
                    float row=(k%2==0?-.17f:.17f)*(.54f+wave*.57f);
                    var p=Vector3.Lerp(a,b,t)+cross*(bend*wave+row+.041f*Cos(phase));
                    float scale=.86f+.19f*wave+.105f*Sin(phase*1.71f);
                    bool grass=species==Vivace.Stipa;
                    bool lily=species==Vivace.Agapanthe||species==Vivace.Ivoire;
                    Contact(p.x,p.z,.54f*scale,.54f*scale);
                    for(int j=0;j<(grass?21:14);j++)
                    {
                        var dir=Radial(j*2.4f+phase);
                        float s=scale*(.83f+.21f*Cos(j*1.19f+phase));
                        float arch=.5f+.42f*Sin(j*1.29f+phase);
                        float h=(grass?.46f:lily?.32f:.23f)*s;
                        float width=(grass?.012f:lily?.031f:.044f)*s;
                        float reach=(.13f+.236f*arch)*s;
                        int tint=grass?(j%2==0?0xa5ad52:0xcebb66):
                            lily?(j%2==0?0x498556:0x6cab58):(j%2==0?0x578037:0x849e48);
                        CurvedLeaf(p,dir,h,reach,width,arch,tint);
                    }
                    if(grass)FeatherStems(p,phase,scale);
                    else if(lily)
                    {
                        bool pale=species==Vivace.Ivoire || k%6==4;
                        Umbel(p,phase,scale,pale);
                    }
                    else
                    {
                        for(int j=0;j<3;j++)
                        {
                            var head=p+(Vector3.up*(.314f+.062f*Cos(j*2+phase))+Radial(phase+2.1f*j)*.142f)*scale;
                            Tube(p,head,.006f,.0035f,0x557336,Clay,5,false);
                            Daisy(head,phase+j,scale,species==Vivace.Corail);
                        }
                    }
                }
            }
        }

        // Au pied des platanes, des sauges en groupes irréguliers et des
        // touffes argentées plus basses. Les épis ne dépassent pas le genou.
        void MeadowArc(Vector3 root,float start,float sweep,bool warm)
        {
            int count=CeilToInt(sweep*2.65f);
            float seedAngle=root.x*1.71f+root.z*.86f;
            for(int i=0;i<count;i++)
            {
                float phase=seedAngle+i*2.4f;
                var radial=Radial(start+sweep*(i+.5f+.19f*Sin(phase))/count);
                var p=root+radial*(.57f+.116f*Cos(phase));
                float s=.88f+.19f*Sin(phase*1.43f);
                bool sage=i%4==1||i%4==2;
                Contact(p.x,p.z,s*.47f,s*.47f);
                for(int j=0;j<10;j++)
                {
                    float tilt=.54f+.42f*Cos(phase-j*1.46f);
                    var dir=Radial(phase+j*2.4f);
                    int tint=sage?(j%2==0?0x689b55:0x91ae60):(j%2==0?0xc0cf99:0x78a795);
                    CurvedLeaf(p,dir,(sage?.248f:.33f)*s,(.11f+.126f*tilt)*s,
                        (sage?.043f:.019f)*s,tilt,tint);
                }
                if(!sage)continue;
                for(int j=0;j<4;j++)
                {
                    var dir=Radial(phase+j*2.4f);
                    var stem=Vector3.up+dir*(.27f+.112f*Cos(phase-j));
                    var tip=p+stem*((.384f+.064f*Sin(j*3.5f+phase))*s);
                    var basePoint=tip-stem*(.142f*s);
                    Tube(p,basePoint,.005f,.003f,0x526b36,Clay,4,false);
                    // Deux rangs de bractées par étage, en quinconce autour de la tige.
                    for(int k=0;k<5;k++)
                    {
                        var a=Vector3.Lerp(basePoint,tip,k*.2f);
                        var b=Vector3.Lerp(basePoint,tip,(k+1)*.2f);
                        float width=(.032f-.0038f*k)*s;
                        var side=Radial(phase+k*1.2f)*width;
                        int dark=warm?0x94243b:0x473e91;
                        int light=k==4?0xf7c8c9:warm?0xff7261:0xb196ff;
                        for(int face=0;face<2;face++)
                        {
                            Smooth(a-side*.45f,b-side,b+side,a+side*.45f,Vector3.up,Vector3.up,
                                Vector3.up,Vector3.up,dark,Clay,light);
                            side=Vector3.Cross(side,Vector3.up);
                        }
                    }
                }
            }
        }

        // Feuilles en ruban et nervures des graminées, plus claires aux pointes.
        void CurvedLeaf(Vector3 p,Vector3 dir,float height,float length,float width,float arch,int tip)
        {
            var side=Vector3.Cross(dir,Vector3.up);
            var uv=Swatch(Tone(tip,.36f),tip);
            int start=vertices.Count;
            var faces=indices[(int)Clay];
            for(int j=0;j<=3;j++)
            {
                float t=j/3f;
                float rise=1.88f*t-(.84f+.62f*arch)*t*t;
                var centre=p+dir*(.028f+length*t*t)+Vector3.up*(height*rise);
                var span=side*(width*(j==0?.46f:j==1?1:j==2?.74f:.04f));
                var n=(dir*(.92f-t*1.45f)+Vector3.up*(.32f+t)).normalized;
                var tex=uv+Vector2.up*(t/256);
                Vertex(centre-span,(n-side*.18f).normalized,tex);
                Vertex(centre+span,(n+side*.18f).normalized,tex);
                if(j==0)continue;
                int k=start+2*j;
                faces.Add(k-2);faces.Add(k);faces.Add(k+1);
                faces.Add(k+1);faces.Add(k-1);faces.Add(k-2);
            }
        }

        void FeatherStems(Vector3 p,float phase,float scale)
        {
            for(int j=0;j<6;j++)
            {
                var d=Radial(phase+j*2.4f);
                var axis=V(.16f,1,0)+d*.29f;
                var basePoint=p+axis*((.34f+.11f*Sin(j+phase))*scale);
                var end=basePoint+(axis+d*.48f)*(.207f*scale);
                var w=Vector3.Cross(d,Vector3.up)*(.016f*scale);
                Tube(p,basePoint,.004f,.002f,0xa8a65e,Clay,4,false);
                var mid=Vector3.Lerp(basePoint,end,.32f);
                for(int l=0;l<2;l++)
                {
                    var side=l==0?w:Vector3.Cross(w,axis);
                    Smooth(basePoint,mid+side,end,mid-side,Vector3.up,Vector3.up,
                        Vector3.up,Vector3.up,0xb99c56,Clay,0xffe4a5);
                }
            }
        }

        void Umbel(Vector3 p,float phase,float scale,bool pale)
        {
            var centre=p+(Vector3.up*(.55f+.069f*Cos(phase))+Radial(phase)*.094f)*scale;
            Tube(p,centre,.009f,.006f,0x6d9a49,Clay,6,false);
            for(int j=0;j<17;j++)
            {
                float h=(j+.5f)/13f-.31f;
                var ray=Radial(j*2.4f+phase)*Sqrt(1-h*h)+Vector3.up*h;
                var side=Vector3.Cross(ray,Vector3.up).normalized;
                var axis=Vector3.Cross(side,ray);
                float r=.034f*scale;
                var bud=centre+ray*(r*2.17f);
                int tint=pale?(j%2==0?0xfff9df:0xe7e8ff):(j%2==0?0x9389fa:0x705ee2);
                int baseColor=pale?0xa8b67d:0x403593;
                var start=bud-side*r;
                for(int k=0;k<6;k++)
                {
                    float angle=(k+1)*(PI/3);
                    var end=bud-(side*Cos(angle)+axis*Sin(angle))*r;
                    var petal=Vector3.Lerp(start,end,.5f)+ray*(r*1.32f);
                    var n=(ray+Vector3.up*.39f).normalized;
                    Smooth(centre,start,petal,end,n,(n+(start-bud)*16).normalized,
                        n,(n+(end-bud)*16).normalized,baseColor,Clay,tint);
                    start=end;
                }
            }
        }

        void Daisy(Vector3 centre,float phase,float scale,bool coral)
        {
            var normal=(Vector3.up+Radial(phase)*.72f).normalized;
            var side=Vector3.Cross(normal,Vector3.up).normalized;
            var front=Vector3.Cross(normal,side);
            int tint=coral?0xff5547:0xffbc2c;
            for(int j=0;j<10;j++)
            {
                float a=j*PI*.2f;
                var dir=front*Cos(a)+side*Sin(a);
                var span=Vector3.Cross(dir,normal)*(.021f*scale);
                var tip=centre+(dir*.063f+normal*(.012f+.008f*Cos(j+phase)))*scale;
                var middle=Vector3.Lerp(centre,tip,.66f)-normal*.005f;
                Smooth(centre,middle+span,tip,middle-span,normal,normal,
                    (normal-dir*.35f).normalized,normal,Tone(tint,.7f),Clay,tint);
            }
            Oval(centre+normal*.006f,V(.023f,.016f,.023f)*scale,coral?0xffb52a:0x7a451a,Clay,6);
        }
    }
}
