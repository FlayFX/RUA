using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // Forme de jeu en coordonnées locales. Le cadrage, la taille et l’orientation
        // viennent du présentoir ou de la branche. On ne touche pas à la pose de Shape.
        static void DrawFlower(Shape s,int id,Vector3 foot,Vector3 tip,float radius,bool macro,bool compact=false)
        {
            if(radius<=0 || (tip-foot).sqrMagnitude<.000001f)return;
            new FlowerMesh(s,Mathf.Clamp(id,0,9),macro,compact).Build(foot,tip,radius);
        }

        sealed class FlowerMesh
        {
            // Nuances communes aux deux distances. Les nervures, le duvet et
            // les plis sont en relief, avec une seule matière pour toute la tête.
            readonly struct Tones
            {
                public readonly int shadow,leaf,skin,edge,fibre;
                public Tones(int shadow,int leaf,int skin,int edge,int fibre)
                {
                    this.shadow=shadow;
                    this.leaf=Rock|leaf;
                    this.skin=Rock|skin;
                    this.edge=edge;
                    this.fibre=fibre;
                }
            }
            static readonly Tones[] Greens={
                new(0x315D3D,0x427642,0x739849,0xA5C36B,0xD0E7A0),
                new(0x234E34,0x38693F,0x5E9443,0x97C767,0xC5E892),
                new(0x305632,0x50833A,0x7FA656,0xAECF75,0xDCEBA3),
                new(0x245343,0x337555,0x569660,0x8DBD72,0xBAE69D),
                new(0x294E36,0x486942,0x78964F,0xA4BC66,0xCDDE93),
                new(0x294C35,0x47763A,0x6D994E,0x9BC260,0xCAE792),
                new(0x184733,0x296D4C,0x41925A,0x79B96D,0xBBE39B),
                new(0x285531,0x487A3B,0x6EA045,0x91BF57,0xC6E890),
                new(0x274931,0x3D6C43,0x59894B,0x8EBC5E,0xBFE593),
                new(0x254937,0x356F49,0x519660,0x8FC572,0xC6EEA1)
            };

            readonly Shape mesh;
            readonly Tones ink;
            readonly int style;
            readonly bool macro,compact;
            readonly float phase;
            public FlowerMesh(Shape s,int id,bool detail,bool compact)
            {
                mesh=s;
                style=id;
                macro=detail;
                this.compact=compact;
                ink=Greens[id];
                phase=id*1.73f;
            }

            // Même silhouette générale pour la fleur de la plante et le gros plan.
            // Les ramifications supplémentaires sont comprises dans le budget du modèle.
            public void Build(Vector3 foot,Vector3 tip,float radius)
            {
                var stem=tip-foot;
                var axis=stem.normalized;
                var right=Vector3.Cross(axis,Abs(axis.z)<.95f?Vector3.forward:Vector3.right).normalized;
                var side=Vector3.Cross(axis,right);
                void Head(float start,float end,float x,float z,float spread,float weight,int index=0)
                {
                    var offset=radius*(right*x+side*z);
                    var a=foot+stem*start+offset*start*.5f;
                    var b=foot+stem*end+offset;
                    Lobe(a,b,radius*spread,weight,index);
                }
                switch(style)
                {
                    case 1: // Coussin
                        Head(0,.70f,0,0,1.04f,1);
                        break;
                    case 2: // Chandelle
                        Head(0,1.03f,0,0,.61f,1);
                        break;
                    case 3: // Éventail
                        Head(0,.82f,0,.06f,.69f,.46f);
                        Head(.08f,.61f,-1.03f,-.08f,.51f,.27f,1);
                        Head(.08f,.68f,1.07f,-.22f,.49f,.27f,2);
                        break;
                    case 4: // Saule
                        Head(0,.88f,-.38f,.04f,.73f,1);
                        break;
                    case 5: // Couronne
                        Head(0,.79f,0,0,.60f,.40f);
                        for(int i=0;i<3;i++)
                        {
                            float a=2*PI*i/3+.37f;
                            Head(.04f,.70f+.045f*Sin(a),.91f*Cos(a),.91f*Sin(a),.43f,.2f,i+1);
                        }
                        break;
                    case 6: // Émeraude
                        Head(0,.90f,0,0,.93f,1);
                        break;
                    case 7: // Spirale
                        Head(0,1,.15f,0,.74f,1);
                        break;
                    case 8: // Fourche
                        Head(0,.94f,-.78f,.13f,.58f,.52f);
                        Head(.015f,.82f,.83f,-.15f,.59f,.48f,1);
                        break;
                    case 9: // Étoile
                        Head(0,.90f,0,0,.71f,1);
                        break;
                    default: // Flèche
                        Head(0,1,0,0,.91f,1);
                        break;
                }
            }

            void Lobe(Vector3 foot,Vector3 tip,float r,float weight,int index)
            {
                var up=(tip-foot).normalized;
                var u=Vector3.Cross(up,Abs(up.z)<.95f?Vector3.forward:Vector3.right).normalized;
                var v=Vector3.Cross(up,u);
                float seed=phase+index*3.89f;
                Vector3 Radial(float a)=>u*Cos(a)+v*Sin(a);
                Vector3 Axis(float h)
                {
                    var centre=Vector3.LerpUnclamped(foot,tip,h);
                    if(style==4)return centre+u*(r*.67f*Sin(PI*h)*h*1.7f);
                    if(style==7)return centre+Radial(h*PI*2.7f)*(.26f*r*Sin(PI*h));
                    return centre+u*(r*.055f*Sin(h*PI)*Cos(seed));
                }
                float Profile(float t,float a)
                {
                    float h=Clamp01(t);
                    float bulge=Max(0,Sin(PI*h));
                    float w=style switch
                    {
                        0=>Pow(bulge,.54f)*(1.15f-.71f*h),
                        1=>Pow(bulge,.52f),
                        2=>Pow(bulge,.39f)*(.93f-.22f*h),
                        3=>Pow(bulge,.53f)*(.87f-.16f*Abs(Sin(a))),
                        4=>Pow(bulge,.67f)*(.97f-.22f*h),
                        5=>Pow(bulge,.51f)*(.73f+.19f*h),
                        6=>Pow(bulge,.43f)*(.81f+.105f*Sin(h*6*PI-1.3f)),
                        7=>Pow(bulge,.56f)*(.80f+.14f*Cos(3*a-12*h)),
                        8=>Pow(bulge,.42f)*(.84f+.08f*Sin(PI*4*h)),
                        _=>Pow(bulge,.65f)*(.73f+.10f*Cos(5*a+1.22f))
                    };
                    return r*(.008f+w*(1+.057f*Sin(5*a+seed+7*h)+.034f*Cos(8*a-10*h)));
                }
                Vector3 Surface(float t,float a)=>Axis(t)+Radial(a)*(Profile(t,a)*.74f);
                Vector3 Normal(float t,float a)
                {
                    var tangent=(Surface(t,a+.035f)-Surface(t,a-.035f)).normalized;
                    var slope=(Surface(t+.02f,a)-Surface(t-.02f,a)).normalized;
                    return Vector3.Cross(tangent,slope).normalized;
                }

                // L’âme reste en retrait. Les plis démarrent à l’intérieur et
                // se recouvrent sur l’intégralité du profil, base et cime comprises.
                int rings=macro?20:8,sectors=macro?22:9;
                for(int j=0;j<sectors;j++)
                {
                    float a=2*PI*j/sectors,b=2*PI*(j+1)/sectors;
                    var left=Surface(0,a);var right=Surface(0,b);
                    var nl=-up;var nr=-up;
                    for(int i=1;i<=rings;i++)
                    {
                        float h=(float)i/rings;
                        var nextLeft=Surface(h,a);var nextRight=Surface(h,b);
                        var na=Normal(h,a);var nb=Normal(h,b);
                        int color=(j*17+i*19)%7<3?ink.shadow:ink.leaf;
                        mesh.SmoothPanel(color,left,right,nextRight,nextLeft,nl,nr,nb,na);
                        left=nextLeft;right=nextRight;nl=na;nr=nb;
                    }
                }

                var random=new System.Random(749+style*139+index*319);
                float Noise()=>(float)(2*random.NextDouble()-1);
                float gain=Pow(weight,-.31f);
                // La petite version sur plante conserve le même contour. Les plis un peu
                // plus larges compensent leur nombre réduit à distance de jeu.
                int many=RoundToInt((macro?518:compact?42:150)*weight);
                for(int i=0;i<many;i++)
                {
                    float h=Clamp(.015f+.957f*(i+.5f)/many+Noise()*.009f,.013f,.98f);
                    float a=seed+i*2.399963f+Noise()*(macro?.082f:.12f);
                    var radial=Radial(a);
                    var across=Vector3.Cross(up,radial);
                    float fill=Profile(h,a);
                    float variation=Noise();
                    float size=r*gain*(macro?.122f:compact?.266f:.206f)*(.97f+.24f*variation);
                    float breadth=size*(1.18f+.18f*Noise());
                    float lean=.97f+.36f*Noise();
                    float reach=size*(1.55f+.63f*Noise());
                    // Groupes de trois facettes repliées. L'axe principal suit
                    // le bombé de la tête, avec des saillies locales irrégulières.
                    float whirl=style==7?-.53f:0;
                    var offset=across*(size*(.66f*Noise()+whirl));
                    var root=Axis(h)+radial*(fill*.50f);
                    var next=Axis(h)+up*reach*lean+offset+radial*(fill*.93f+size*(.57f+.39f*Noise()));
                    int color=variation>.83f?ink.edge:variation<-.33f?ink.leaf:ink.skin;
                    Fold(root,next,across,breadth,color,Noise(),macro);
                    if(macro)
                    {
                        for(int sign=-1;sign<=1;sign+=2)
                        {
                            var cross=across*sign;
                            var apex=next+size*(cross*(.62f+.24f*Noise())+up*(.67f*Noise())
                                +radial*(.12f+.33f*Noise()));
                            Fold(root+cross*size*.37f,apex,across,size*(.49f+.12f*Noise()),
                                Noise()>.37f?ink.skin:ink.leaf,Noise(),false);
                        }
                    }
                    if(macro?Noise()>-.38f:i%5==0)
                    {
                        int segments=macro?5:2;
                        var stalk=Vector3.Lerp(root,next,.91f);
                        var last=stalk;
                        float skew=Noise(),twist=Noise();
                        float thickness=size*(macro?.087f:.084f);
                        var curl=radial*(.57f+.34f*Noise())+across*(.86f*skew);
                        for(int j=1;j<=segments;j++)
                        {
                            float t=(float)j/segments;
                            var p=stalk+size*(up*((1.14f+.67f*twist)*Sin(2.16f*t))
                                +curl*(1.47f*t)+across*(.39f*Sin(4.9f*t+skew)*t));
                            mesh.Rod(skew>.32f?ink.edge:ink.fibre,last,p,
                                thickness*(1-.85f*(j-1)/segments),thickness*(1-.85f*t),4);
                            last=p;
                        }
                    }
                }

                int leaves=RoundToInt((macro?61:compact?9:25)*weight);
                for(int i=0;i<leaves;i++)
                {
                    float h=Clamp(.04f+.9f*i/leaves+.009f*Noise(),.025f,.958f);
                    float a=seed+2.4f*i+.65f+.3f*Noise();
                    if(style==9)a=seed+i%5*2*PI/5+.42f*h+.45f*Noise();
                    var radial=Radial(a);
                    float skew=Noise();
                    float length=r*(style==9?1.26f:style==2?.74f:.94f)*(1.01f+.24f*Noise()-.44f*h);
                    float width=r*(style==6?.184f:style==9?.079f:.099f)*(1-.38f*h+.22f*Noise());
                    var origin=Axis(h)+radial*(.59f*Profile(h,a));
                    float lift=style==4?.09f:style==2?1.38f:.61f;
                    var direction=(radial+up*(lift+h*.66f+.40f*Noise())+Vector3.Cross(up,radial)*(.69f*skew)).normalized;
                    Blade(origin,direction,Vector3.Cross(up,direction).normalized,length,width,skew);
                }
            }

            // Un pli est une lame arquée à bords rentrants, jamais une bille.
            // La petite nervure déborde légèrement et les grains clairs ont
            // leur propre épaisseur sur le modèle rapproché.
            void Fold(Vector3 root,Vector3 apex,Vector3 across,float width,int tone,float skew,bool fine)
            {
                var forward=(apex-root).normalized;
                var normal=Vector3.Cross(across,forward).normalized;
                var side=Vector3.Cross(forward,normal);
                int rows=fine?5:compact?2:3;
                Vector3 Ridge(float t)=>Vector3.Lerp(root,apex,t)+width*Sin(PI*t)*
                    (normal*(.42f+.18f*skew)+side*(skew*.38f));
                for(int sign=-1;sign<=1;sign+=2)
                {
                    var lateral=sign*side;
                    Vector3 Rib(float t,float k)
                    {
                        float w=width*(.035f+.90f*Sin(PI*Pow(t,1.23f)))*(1+.16f*sign*skew);
                        return Ridge(t)+w*k*(lateral-normal*(.21f+.52f*k)+forward*(.11f*sign*skew));
                    }
                    int bands=fine?2:1;
                    for(int j=0;j<bands;j++)
                    {
                        float v0=(float)j/bands,v1=(float)(j+1)/bands;
                        if(sign<0)(v0,v1)=(v1,v0);
                        Vector3 N(float s,float t)=>(normal+lateral*(1.34f*s)-forward*(.58f*Cos(PI*t))).normalized;
                        var a=Rib(0,v0);var b=Rib(0,v1);
                        var na=N(v0,0);var nb=N(v1,0);
                        for(int k=1;k<=rows;k++)
                        {
                            float t=(float)k/rows;
                            var c=Rib(t,v1);var d=Rib(t,v0);
                            var nc=N(v1,t);var nd=N(v0,t);
                            int color=k==1?ink.leaf:j==1&&skew<.61f?ink.leaf:tone;
                            mesh.SmoothPanel(color,a,b,c,d,na,nb,nc,nd);
                            mesh.SmoothPanel(tone==ink.leaf?ink.shadow:ink.leaf,d,c,b,a,-nd,-nc,-nb,-na);
                            a=d;b=c;na=nd;nb=nc;
                        }
                    }
                    if(!fine)continue;
                    float y=.67f+.19f*skew*sign;
                    var glint=Rib(y,.27f);
                    mesh.Rod(skew>0?ink.edge:ink.fibre,glint-normal*(width*.135f),
                        glint+normal*(width*.138f),width*.043f,width*.073f,4);
                }
                if(fine)
                    mesh.Rod(ink.edge,Ridge(.62f)-normal*(width*.038f),
                        Ridge(.81f)+normal*(width*.036f),width*.055f,width*.026f,4);
            }

            void Blade(Vector3 root,Vector3 forward,Vector3 side,float length,float width,float turn)
            {
                var normal=Vector3.Cross(forward,side).normalized;
                int steps=macro?12:3;
                float droop=style==4?-.72f:-.31f+.24f*turn;
                Vector3 Center(float t)=>root+length*(forward*t+normal*(droop*t*t+.17f*t)+side*(.15f*turn*t*t));
                for(int sign=-1;sign<=1;sign+=2)
                {
                    var outwards=side*sign;
                    var tail=root;var edge=root+outwards*(width*.09f);
                    for(int i=1;i<=steps;i++)
                    {
                        float t=(float)i/steps;
                        float extent=width*(.025f+Pow(Max(0,Sin(PI*t)),.72f))*(i%2==0?.82f:1.08f);
                        var centre=Center(t);
                        var rim=centre+extent*(outwards-normal*(.21f+.17f*turn*sign)+forward*(i%2==0?0:.27f));
                        var n=(normal-forward*(droop*2*t+.17f)).normalized;
                        var nl=(n+outwards*.48f).normalized;
                        var left=sign>0?tail:edge;var right=sign>0?edge:tail;
                        var a=sign>0?centre:rim;var b=sign>0?rim:centre;
                        var na=sign>0?n:nl;var nb=sign>0?nl:n;
                        mesh.SmoothPanel(i<3?ink.shadow:ink.leaf,left,a,b,right,na,na,nb,nb);
                        mesh.SmoothPanel(ink.shadow,right,b,a,left,-nb,-nb,-na,-na);
                        if(macro && sign==1)mesh.Rod(ink.skin,tail,centre,width*.046f,width*.040f,4);
                        if(macro && i%2==1 && i>1 && i<steps-1)
                            mesh.Rod(ink.skin,Center(t-.082f),Vector3.Lerp(centre,rim,.84f),width*.022f,width*.009f,3);
                        edge=rim;tail=centre;
                    }
                }
            }
        }
    }
}
