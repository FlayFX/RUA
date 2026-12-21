using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // Études de silhouette. Ces paramètres décrivent uniquement l’aspect des maillages.
        static void DrawVariety(Shape s,int id,bool inGame=false)
        {
            var profile=Foliage.Studies[id];
            Foliage.Draw(s,inGame?new Foliage.Profile(profile):profile,id);
        }

        static class Foliage
        {
            internal enum Habit { Spire,Round,Spindle,Fan,Weeping,Crown,Layered,Spiral,Fork,Star }

            internal readonly struct Profile
            {
                internal readonly int branches, fingers, tone;
                internal readonly float height, spread, blade, width, droop, twist;
                internal readonly Habit form;
                internal readonly bool compact;
                // Garder le même profil en jeu et en planche de détail. Les petites
                // feuilles, nervures et ramifications sont allégées sur la version répétée.
                internal Profile(Profile study) { this=study; compact=true; }
                internal Profile(Habit form,float height,float spread,int branches,float blade,int fingers,
                    float width,float droop,float twist,int tone)
                {
                    compact=false;this.form=form;this.height=height;this.spread=spread;this.branches=branches;
                    this.blade=blade;this.fingers=fingers;this.width=width;
                    this.droop=droop;this.twist=twist;this.tone=tone;
                }
            }

            // Silhouette, hauteur, portée des branches, nombre de rameaux, longueur des feuilles,
            // folioles, demi-largeur relative, retombée, torsion, gamme des verts.
            internal static readonly Profile[] Studies={
                new(Habit.Spire,1.27f,.340f,10,.201f,7,.098f,.18f,.11f,1), // Flèche
                new(Habit.Round, .95f,.353f,11,.184f,7,.127f,.24f,.14f,0), // Coussin
                new(Habit.Spindle,1.43f,.177f, 9,.170f,7,.077f,.07f,.07f,2), // Chandelle
                new(Habit.Fan,1.12f,.390f, 9,.194f,7,.094f,.05f,.12f,1), // Éventail
                new(Habit.Weeping,1.32f,.293f, 8,.242f,7,.075f,.79f,.22f,0), // Saule
                new(Habit.Crown,1.08f,.329f,10,.171f,5,.121f,.20f,.12f,2), // Couronne
                new(Habit.Layered,1.23f,.316f, 9,.220f,7,.139f,.20f,.17f,0), // Émeraude
                new(Habit.Spiral,1.35f,.276f,10,.186f,7,.096f,.18f,.34f,1), // Spirale
                new(Habit.Fork,1.29f,.210f, 8,.179f,7,.114f,.11f,.16f,1), // Fourche
                new(Habit.Star,1.17f,.323f, 8,.212f,9,.082f,.04f,.09f,2)  // Étoile
            };

            // Les tons clairs de l’avers et du duvet des fleurs sont communs.
            // La texture mouchetée se poursuit sur le limbe jusqu’aux dents.
            const int Stem=0x416638, Rib=0x638948, Olive=0x396139, Deep=0x234830;
            static readonly int[] Greens={
                Limewash|0x143F2E,Limewash|0x245433,Limewash|0x346734,
                Limewash|0x407A38,Limewash|0x52803D,Limewash|0x628F43
            };
            static Vector3 Axis(float yaw) => V(Sin(yaw*Deg2Rad),0,Cos(yaw*Deg2Rad));

            internal static void Draw(Shape s,Profile p,int id)
            {
                var form=p.form;
                bool fork=form==Habit.Fork;
                Vector3 Spine(float t,int side)
                {
                    var pos=V(.036f*Sin(6*t+id),p.height,.023f*Cos(9*t+id))*t
                        +Axis(id*43+26)*(.031f*Sin(10*t)*Sin(PI*t));
                    if(form==Habit.Spiral)
                        pos+=Axis(455*t)*(.076f*Sin(PI*t));
                    if(fork)
                    {
                        float u=Clamp01((t-.20f)/.8f);
                        pos+=V(.191f*side,side==1?-.065f:0,.045f*side)*Sin(u*1.85f);
                    }
                    return pos;
                }

                // Une courbe supplémentaire pour la deuxième flèche de la fourche.
                for(int side=-1;side<=(fork?1:-1);side+=2)
                {
                    for(int n=side==1?4:0;n<18;n++)
                    {
                        float t=n*.05f;
                        var a=Spine(t,side);var b=Spine(t+.05f,side);
                        float r=Lerp(.0116f,.0028f,t);
                        if(fork && n>=4)r*=.72f;
                        s.Rod(Stem,a,b,r,r-.00045f,12);
                        // Petit renflement et fines stries longitudinales de l’écorce.
                        if(n>=2)s.Rod(Olive,a,a+(b-a)*.098f,r*1.14f,r,12);
                        for(int k=0;k<(p.compact?0:3);k++)
                        {
                            var offset=Axis(120*k+12*n);
                            s.Rod(k==1?Deep:Rib,a+offset*(r*.96f),b+Axis(120*k+12*n+12)*(r-.00055f),r*.088f,r*.07f,5);
                        }
                        if(n<4)continue;
                        float yaw=137.51f*n+id*31+side*19+13*Sin(n*5);
                        for(int d=0;d<(p.compact?1:2);d++)
                            Fan(s,p,a,yaw+166*d,p.blade*(1.17f-t*.40f)*(.97f+.14f*Sin(3.4f*n+d)),
                                t,n*21+side+d);
                    }
                    float radius=form==Habit.Spindle?.031f:fork?.035f:.041f;
                    var end=Spine(1,side);
                    var foot=Spine(1-3.22f*radius/p.height,side);
                    // Enfouir la fin de la tige dans la fleur, même sur le profil arrondi.
                    s.Rod(Stem,Spine(.90f,side),Vector3.Lerp(foot,end,.53f),.0036f,.002f,9);
                    DrawFlower(s,id,foot,end,radius,false,p.compact);
                    for(int n=0;n<3;n++)
                    {
                        float t=.754f+.056f*n;
                        Twig(s,p,Spine(t,side),137.51f*n+side*89+id*37,p.blade*.55f,.76f+t*.18f,n+id*791);
                    }
                    Collar(s,p,foot,end,id*79+side*9,radius);
                }

                for(int i=0;i<p.branches;i++)
                {
                    float u=(float)i/(p.branches-1);
                    float variation=Sin(4.17f*i+id);
                    int side=i%2==0?1:-1;
                    float yaw=137.51f*i+id*21+24+17*variation;
                    float from=.16f+.52f*u;
                    float summit=.483f+.41f*u+.044f*variation;
                    float reach=1-.42f*u;
                    switch(form)
                    {
                        case Habit.Round:
                            summit=.671f+.268f*u;
                            reach=1-.38f*u*u;
                            break;
                        case Habit.Spindle:
                            from=.19f+.53f*u;
                            summit=.401f+.468f*u;
                            reach=.85f+.11f*variation;
                            break;
                        case Habit.Fan:
                            yaw=90*side+29*Sin(i*2.29f)+13;
                            summit=.54f+.37f*u;
                            reach=1-.69f*u;
                            break;
                        case Habit.Weeping:
                            summit=.49f+.40f*u;
                            reach=.94f-.29f*u;
                            break;
                        case Habit.Crown:
                            from=.15f+.35f*u;
                            summit=.945f+.025f*variation;
                            reach=.87f+.12f*side;
                            yaw=360f*i/p.branches+12;
                            break;
                        case Habit.Layered:
                            float tier=i/3;
                            from=.15f+.207f*tier;
                            summit=.448f+.202f*tier;
                            yaw=120*i+56*tier+14;
                            reach=1-.149f*tier;
                            break;
                        case Habit.Spiral:
                            yaw=475*u+23;
                            reach=.99f-.25f*u;
                            break;
                        case Habit.Fork:
                            from=.31f+.32f*u;
                            summit=.55f+.30f*u;
                            yaw=side*90+74*Cos(i*2.13f);
                            reach=1-.38f*u;
                            break;
                        case Habit.Star:
                            yaw=360f*i/p.branches+19;
                            summit=(side>0?.705f:.56f)+.17f*u;
                            reach=side>0?.66f:1;
                            from=.21f+.27f*u;
                            break;
                    }

                    from=Round(from*20)*.05f;
                    var start=Spine(from,side);
                    var outward=Axis(yaw);
                    var tangent=Axis(yaw+90);
                    float rise=p.height*(summit-from+.019f*variation);
                    float length=reach*p.spread*(.961f+.081f*variation);
                    Vector3 Sweep(float t)
                    {
                        float arc=Sin(PI*t);
                        float sweep=form==Habit.Spiral?.078f:.053f*variation;
                        // Le départ suit l’axe de la branche, puis l’extrémité se redresse.
                        float curve=Sin(2*PI*t)*(.011f+.009f*variation);
                        return start+Vector3.up*((t-arc*(.146f+.045f*variation))*rise+curve*.55f)
                            +outward*(length*(t+.212f*arc))+tangent*(arc*sweep+curve);
                    }
                    float rad=(form==Habit.Spindle?.025f:form==Habit.Crown?.036f:.030f)+.004f*variation;
                    float size=Min(3.13f*rad,rise*.64f);
                    float joint=1-size/rise;
                    var head=Sweep(joint);
                    var end=Sweep(1);
                    for(int k=0;k<10;k++)
                    {
                        float t=k/10f;
                        s.Rod(Stem,Sweep(joint*t),Sweep(joint*(k+1)/10f),
                            .0057f-.0035f*t,.00535f-.0035f*t,9);
                    }
                    s.Rod(Stem,head,Vector3.Lerp(head,end,.44f),.0033f,.0018f,8);
                    DrawFlower(s,id,head,end,rad,false,p.compact);
                    // L’ombre du couvert varie sur chaque palme, sans matériau supplémentaire.
                    for(int k=0;k<8;k++)
                    {
                        if(p.compact && (k%4==1||k%4==2))continue;
                        float t=.18f+.11f*k;
                        float bearing=yaw+(k%2==0?-1:1)*(53+59*Cos(i*2.3f+k*1.17f));
                        if(k==2)bearing=yaw+7*variation;
                        float span=p.blade*(1.136f-.435f*t)*(.94f+.12f*Sin(i*3.7f+k));
                        var root=Sweep(t*joint);
                        Fan(s,p,root,bearing,span,root.y/p.height,i*79+k+id*53);
                    }
                    for(int k=p.compact?i%2:0;k<2;k+=p.compact?2:1)
                    {
                        var root=Sweep((.37f+.38f*k+.042f*variation)*joint);
                        float bearing=yaw+(k==0?-1:1)*side*(76+42*Sin(i+5*k));
                        Twig(s,p,root,bearing,p.blade*(.55f+.11f*variation),root.y/p.height,i*79+id*331+k);
                    }
                    Collar(s,p,head,end,i*11+id*13,rad);
                }
            }

            // Les pousses courtes occupent les interstices entre les grandes palmes.
            static void Twig(Shape s,Profile p,Vector3 root,float yaw,float reach,float height,int seed)
            {
                var forward=Axis(yaw);
                var right=Axis(yaw+90);
                var previous=root;
                float up=.56f+.26f*Sin(seed*.87f);
                for(int i=0;i<5;i++)
                {
                    float t=(i+1)*.2f;
                    var tip=root+reach*(forward*t*(1.21f-.36f*t)
                        +Vector3.up*(up*t+.46f*t*t)+right*(Sin(PI*t)*.165f*Cos(seed)));
                    s.Rod(Stem,previous,tip,.0032f-.0019f*t,.0028f-.0019f*t,7);
                    if(p.compact && i%2==1){previous=tip;continue;}
                    float turn=i==4?3*Sin(seed):(i%2==0?1:-1)*(78+26*Cos(seed+i));
                    float len=p.blade*(.69f-.23f*t)*(.95f+.082f*Sin(3.1f*i+seed));
                    Fan(s,p,tip,yaw+turn,len,height,seed*37+i);
                    previous=tip;
                }
            }

            static void Collar(Shape s,Profile p,Vector3 foot,Vector3 end,int seed,float radius)
            {
                for(int k=0;k<7;k+=p.compact?2:1)
                {
                    float t=.094f*k;
                    float yaw=k*137.51f+seed*24f;
                    var origin=Vector3.Lerp(foot,end,t);
                    float length=(.38f*p.blade+radius*2.12f)*(1-.84f*t);
                    Fan(s,p,origin,yaw,length,.93f,seed*41+k,true);
                }
            }

            static void Fan(Shape s,Profile p,Vector3 origin,float yaw,float length,float height,int seed,
                bool collar=false)
            {
                float phase=seed*4.17f;
                float lift=(collar?.36f:.015f)+.31f*height+.275f*Sin(phase);
                float bank=.42f*Sin(phase*.61f);
                var fanAxis=Axis(yaw);
                var knuckle=origin+(fanAxis+Vector3.up*(lift+.045f))*(length*(collar?.22f:.34f));
                s.Rod(Stem,origin,knuckle,.013f*length,.0065f*length,6);
                int pairs=collar?1:length<p.blade*.68f?2:p.fingers/2;
                int ink=Clamp(p.tone+(collar?1:0)+(Sin(phase*3)>.23f?1:0)-(height<.33f?1:0),0,4);
                for(int k=-pairs;k<=pairs;k++)
                {
                    float step=Abs(k)/(float)pairs;
                    float angle=yaw+k*(pairs==2?31:pairs==3?25:21)+2.1f*Sin(phase+k*5);
                    float len=length*(1-.59f*Pow(step,1.53f))*(.964f+.036f*Sin(phase+k*4));
                    float spread=lift+.14f*Sin(phase+k*1.05f)-.13f*step+bank*k/pairs;
                    float fall=p.droop+.15f*Sin(phase+k*2.6f)+.30f*(1-height);
                    if(collar)fall*=.52f;
                    int teeth=p.compact?Clamp(RoundToInt(25*len),2,6):Clamp(RoundToInt(61*len+1),4,15);
                    Leaflet(s,p,knuckle,angle,len,spread,fall,ink,phase+k*1.7f,teeth);
                }
            }

            readonly struct Slice
            {
                public readonly Vector3 center, across, normal;
                public readonly float radius;
                public Slice(Vector3 center,Vector3 across,Vector3 normal,float radius)
                {
                    this.center=center;this.across=across;this.normal=normal;this.radius=radius;
                }
                public Vector3 Flank(int sign)=>center+(across*sign+normal*.16f)*radius;
                public Vector3 FlankNormal(int sign)=>(normal-.16f*sign*across).normalized;
            }

            static void Leaflet(Shape s,Profile p,Vector3 origin,float yaw,float len,float lift,
                float fall,int ink,float phase,int teeth)
            {
                // Garder les extrémités des folioles tombantes au-dessus du pot.
                fall=Min(fall,.88f*origin.y/len+lift-.23f);
                var dir=Axis(yaw);
                var right=Axis(yaw+90);
                float bend=.043f*Sin(phase);
                float twist=p.twist*Sin(phase*2);
                float width=len*p.width*(1.12f+.092f*Cos(phase));
                float hook=.127f+.093f*Sin(phase);
                Slice Section(float t,bool tooth)
                {
                    // Trajectoire arquée et axe transversal progressivement vrillé.
                    float slope=lift-2*fall*t-3*hook*t*t;
                    var drift=dir*(1-.27f*t*t)+Vector3.up*slope+right*(bend*(1-2*t));
                    var mid=origin+len*(dir*(t-.09f*t*t*t)+Vector3.up*(lift*t-fall*t*t-hook*t*t*t)
                        +right*(bend*t*(1-t)));
                    var upper=Vector3.Cross(drift,right).normalized;
                    var side=Vector3.Cross(upper,drift).normalized;
                    float wave=twist*(t-.3f)+.096f*Sin(phase+8*t)+.032f*Sin(phase+37*t);
                    var across=side*Cos(wave)+upper*Sin(wave);
                    var normal=upper*Cos(wave)-side*Sin(wave);
                    float profile=Pow(Max(0,Sin(PI*Pow(t,.856f))),.815f);
                    float notch=tooth?1+.064f*Sin(t*35+phase):.82f;
                    return new Slice(mid,across,normal,width*Max(.006f,profile*notch));
                }

                void Span(Slice a,Slice b)
                {
                    // Deux nappes par côté pour que les feuilles restent lisibles depuis le dessous.
                    for(int side=-1;side<=1;side+=2)
                    {
                        var u=a.Flank(side);var v=b.Flank(side);
                        var na=a.FlankNormal(side);var nb=b.FlankNormal(side);
                        int top=Greens[ink+(side==1?1:0)];
                        int lower=Greens[Max(0,ink-1)];
                        if(side==1)
                        {
                            s.SmoothPanel(top,a.center,b.center,v,u,a.normal,b.normal,nb,na);
                            s.SmoothPanel(lower,u,v,b.center,a.center,-na,-nb,-b.normal,-a.normal);
                        }
                        else
                        {
                            s.SmoothPanel(top,u,v,b.center,a.center,na,nb,b.normal,a.normal);
                            s.SmoothPanel(lower,a.center,b.center,v,u,-a.normal,-b.normal,-nb,-na);
                        }
                    }
                }

                var last=Section(0,false);
                for(int i=0;i<teeth;i++)
                {
                    var point=Section((i+.74f)/teeth,true);
                    var next=Section((i+1f)/teeth,false);
                    Span(last,point);
                    Span(point,next);
                    // Nervures en relief posées à la surface, amincies aux extrémités.
                    if(len>(p.compact?.165f:.068f))
                    {
                        float w=width*(.052f-.032f*i/teeth);
                        var a=last.center+last.normal*(.51f*w);
                        var b=point.center+point.normal*(.51f*w);
                        var c=next.center+next.normal*(.51f*w);
                        void Stroke(Vector3 x,Vector3 y,Vector3 lateral,float r,int color)
                        {
                            s.SmoothPanel(color,x-lateral*r,y-lateral*(r*.66f),y+lateral*(r*.66f),
                                x+lateral*r,last.normal,point.normal,point.normal,last.normal);
                        }
                        int ridge=ink>2?0x85A656:Rib;
                        Stroke(a,b,last.across,w,ridge);
                        if(i+1<teeth)Stroke(b,c,point.across,.82f*w,ridge);
                        if(i>0 && i+1<teeth)
                            for(int sign=-1;sign<=1;sign+=2)
                            {
                                var end=Vector3.Lerp(b,point.Flank(sign),.87f)+point.normal*(.39f*w);
                                var cross=Vector3.Cross(last.normal,end-a).normalized;
                                Stroke(a,end,cross,.41f*w,Greens[Min(5,ink+2)]);
                            }
                    }
                    last=next;
                }
            }
        }
    }
}
