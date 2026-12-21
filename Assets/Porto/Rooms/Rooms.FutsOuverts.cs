using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // Cinq études indépendantes de l’inventaire. Un récipient, une surface de
        // contenu mobile et, en façade, un témoin qui suit la même proportion.
        internal sealed class DrumView
        {
            internal Transform top, gauge;
            internal float lower,upper;
            float last=-1;
            internal void Level(float fraction)
            {
                float t=Clamp01(fraction);
                if(t==last)return;
                last=t;
                top.gameObject.SetActive(t>0);
                gauge.gameObject.SetActive(t>0);
                top.localPosition=Vector3.up*Lerp(lower,upper,t);
                gauge.localScale=V(1,t,1);
            }
        }

        static DrumView OpenStudy(Transform root,int id)
        {
            const int dark=0x151A1C,iron=0x343B40,edge=0x717779,shine=0xABB2AD;
            const int brass=0xAA8452,raw=0x6C5340;
            int body=id switch {1=>Limewash|0x393A38,2=>Grain|0x43332C,3=>0x22282B,_=>Rock|0x41474D};
            int band=id switch {1=>0x8A8679,2=>brass,3=>0x505C64,_=>0x6E7778};
            var skin=new Shape();
            var trim=new Shape();
            float height=id switch {0=>.86f,1=>.525f,2=>.75f,3=>.93f,_=>.69f};
            float radius=id switch {0=>.293f,1=>.39f,2=>.304f,3=>.279f,_=>.326f};
            float bottom=id==3?.115f:id==4?.085f:.03f;
            float inside=id==0?.28f:radius-.022f;
            if(id==0)
                BuildDrum(root);
            else
            {
                const int n=72;
                // Lèvre roulée avec raccord intérieur. Le fond reste visible à vide.
                float y=bottom-.014f,r=radius-.012f,normal=-80;
                Vector3 Ray(int i)=>V(Sin(2*PI*i/n),0,-Cos(2*PI*i/n));
                void Band(Shape m,int color,float h,float rad,float tilt=0)
                {
                    Vector3 N(Vector3 v,float a)=>v*Cos(a*Deg2Rad)+Vector3.up*Sin(a*Deg2Rad);
                    for(int i=0;i<n;i++)
                    {
                        var a=Ray(i);var b=Ray(i+1);
                        m.SmoothPanel(color,a*r+Vector3.up*y,a*rad+Vector3.up*h,b*rad+Vector3.up*h,b*r+Vector3.up*y,
                            N(a,normal),N(a,tilt),N(b,tilt),N(b,normal));
                    }
                    r=rad;y=h;normal=tilt;
                }
                trim.Disc(dark,0,bottom-.013f,0,r,.004f,sides:n);
                Band(trim,dark,bottom-.01f,radius+.005f,-40);
                Band(trim,band,bottom,radius+.011f);
                Band(trim,edge,bottom+.024f,radius+.011f,14);
                Band(trim,dark,bottom+.03f,radius,25);
                float bulge=id==2?.031f:id==1?.013f:0;
                Band(skin,body,bottom+.035f,radius);
                Band(skin,body,height*.5f,radius+bulge);
                Band(skin,body,height-.048f,radius);
                Band(trim,dark,height-.043f,radius+.009f,-50);
                Band(trim,band,height-.034f,radius+.016f);
                Band(trim,band,height-.015f,radius+.016f);
                Band(trim,shine,height-.006f,radius+.012f,51);
                Band(trim,band,height,radius+.004f,90);
                Band(trim,edge,height,inside+.004f,108);
                Band(trim,iron,height-.009f,inside,179);
                Band(skin,0x363A38,height-.07f,inside,180);
                Band(skin,dark,bottom+.009f,inside,180);
                skin.Disc(iron,0,bottom+.006f,0,inside,.008f,sides:n);
                // Cerclage riveté et patine. Les fibres du fût de bois suivent les douves.
                if(id==2)
                {
                    for(int k=0;k<32;k++)
                    {
                        skin.At(yaw:k*11.25f);
                        skin.Rod(dark,V(0,bottom+.02f,-radius),V(0,height*.5f,-radius-bulge),.0026f,sides:6);
                        skin.Rod(dark,V(0,height*.5f,-radius-bulge),V(0,height-.04f,-radius),.0026f,sides:6);
                    }
                    skin.At();
                }
                for(int k=0;k<2;k++)
                {
                    float h=k==0?bottom+.085f:height-.102f;
                    if(id==1)h=k==0?.072f:height-.070f;
                    float d=radius+bulge*.28f;
                    for(int j=0;j<n;j++)
                    {
                        var a=Ray(j);var b=Ray(j+1);
                        trim.Rod(band,a*d+Vector3.up*h,b*d+Vector3.up*h,id==2?.016f:.009f,sides:10);
                        if(j%6==0)trim.Rod(shine,a*d+Vector3.up*h,a*(d+.02f)+Vector3.up*h,.007f,.005f,10);
                    }
                }
                if(id==1||id==4)
                {
                    int bars=id==1?24:40;
                    for(int i=0;i<bars;i++)
                    {
                        skin.At(yaw:i*(360f/bars));
                        float ribLow=bottom+.055f,ribHigh=height-.076f;
                        skin.Box(id==1?iron:0x555957,0,(ribLow+ribHigh)*.5f,-radius-.004f,id==1?.042f:.017f,ribHigh-ribLow,id==1?.04f:.014f,.006f);
                    }
                }
                for(int k=0;k<46;k++)
                {
                    float h=Lerp(bottom+.047f,height-.055f,Repeat(k*.3741f,1));
                    float d=radius+bulge*(1-Abs(2*h/height-1));
                    skin.At(yaw:137.51f*k);
                    skin.Box(k%3==0?raw:edge,0,h,-d-.001f,.006f+.042f*Repeat(k*.638f,1),.0018f+.003f*Repeat(k*.342f,1),.002f,roll:13*Sin(k));
                }
                skin.At();
                if(id==3)
                {
                    // Cage et patins d’appui sur un châssis soudé.
                    for(int j=0;j<4;j++)
                    {
                        trim.At(yaw:90*j);
                        trim.Box(iron,0,.104f,-.30f,.64f,.065f,.036f,.005f);
                        trim.Box(edge,0,.869f,-.30f,.64f,.035f,.036f,.004f);
                        trim.Box(iron,.301f,.455f,-.301f,.046f,.91f,.046f,.006f);
                        trim.Box(dark,.301f,.026f,-.301f,.09f,.052f,.09f,.008f);
                        trim.Box(band,0,.5f,-.30f,.61f,.028f,.018f,.004f);
                        for(int i=0;i<5;i++)
                            trim.Rod(band,V(-.217f+i*.1085f,.132f,-.30f),V(-.217f+i*.1085f,.86f,-.30f),.008f);
                    }
                }
                if(id==4)
                {
                    for(int j=0;j<4;j++)
                    {
                        trim.At(yaw:45+j*90);
                        trim.Box(iron,0,.069f,-.29f,.052f,.045f,.066f,.005f);
                        trim.Rod(dark,V(-.019f,.038f,-.29f),V(.019f,.038f,-.29f),.038f,sides:24);
                        trim.Rod(edge,V(-.021f,.038f,-.29f),V(.021f,.038f,-.29f),.017f,sides:16);
                    }
                }
                for(int j=0;j<2;j++)
                {
                    trim.At(yaw:90+180*j);
                    float h=height-.083f;
                    float length=id==1?.148f:.097f;
                    for(int d=-1;d<=1;d+=2)
                    {
                        trim.Box(iron,d*.076f,h,-radius,.039f,.072f,.035f,.007f);
                        trim.Rod(band,V(d*.076f,h,-radius),V(d*.076f,h+.02f,-radius-length),.011f);
                        trim.Rod(shine,V(d*.076f,h-.021f,-radius),V(d*.076f,h-.021f,-radius-.022f),.006f);
                    }
                    trim.Rod(dark,V(-.084f,h+.02f,-radius-length),V(.084f,h+.02f,-radius-length),.019f);
                    trim.Rod(id==2?brass:edge,V(-.062f,h+.02f,-radius-length),V(.062f,h+.02f,-radius-length),.0198f);
                }
                skin.Finish(Child(root,"Cuve ouverte"));
                trim.Finish(Child(root,"Cerclages et anses"));
            }

            // Le témoin de face reste lisible à hauteur d’yeux. Pas de couvercle.
            var holder=Child(root,"Jauge",default,id==0?-23:0);
            float low=bottom+.065f,high=height-.088f;
            float dist=radius+(id==3?.05f:id==2?.044f:.026f);
            var panel=new Shape();
            panel.Box(iron,0,(high+low)*.5f,-dist,.071f,high-low+.058f,.029f,.007f);
            panel.Box(dark,0,(high+low)*.5f,-dist-.015f,.046f,high-low,.006f,.002f);
            for(int i=0;i<2;i++)
                panel.Rod(shine,V(0,i==0?low-.014f:high+.014f,-dist),V(0,i==0?low-.014f:high+.014f,-dist-.017f),.005f);
            for(int i=0;i<=8;i++)
                panel.Box(shine,.022f,Lerp(low,high,i/8f),-dist-.019f,i%2==0?.019f:.010f,.0026f,.003f);
            panel.Finish(Child(holder,"Échelle"));
            var gauge=Child(holder,"Niveau",V(0,low,-dist-.019f));
            var bar=new Shape();
            bar.Box(0xABC774,0,(high-low)*.5f,0,.022f,high-low,.003f);
            bar.Finish(gauge);
            var top=Child(root,"Vrac");
            var surface=new Shape();
            surface.Disc(0x233A2A,0,.004f,0,inside-.001f,.009f,sides:64);
            int clusters=RoundToInt(inside*inside*1750);
            for(int k=0;k<clusters;k++)
            {
                float theta=k*2.39996f+.029f*Sin(k*32);
                float t=Sqrt((k+.38f)/clusters);
                float x=Cos(theta)*t*(inside-.024f),z=Sin(theta)*t*(inside-.024f);
                float sy=.011f+.023f*(1-t*t)+.008f*Sin(k*43);
                surface.At(x,sy,z,theta*57,39*Sin(theta*11));
                int color=k%3==0?0x47643A:k%3==1?0x425C30:0x375338;
                surface.Oval(color,0,.003f,0,.023f,.031f,.022f,steps:8);
                // Feuillets de même famille que le vrac en main, moins de faces
                // sur la masse en retrait. Seul le relief visible descend.
                for(int j=0;j<17;j++)
                {
                    float a=j*2.40f+theta,h=.0022f*j;
                    var up=Vector3.up;
                    var n=V(Sin(a),0,Cos(a));
                    var side=V(Cos(a),0,-Sin(a))*(.011f-.00018f*j);
                    var ridge=n*(.030f-.00088f*j)+up*h;
                    var a0=ridge-up*.016f-n*.012f;
                    var b=ridge+n*.003f;
                    var end=ridge+up*(.013f+.005f*Sin(j*38+k))+n*.001f;
                    var lo=ridge-side-n*.003f;
                    var hi=ridge+side-n*.003f;
                    int tint=(k+j)%5==0?0x89AD58:(k+j)%2==0?0x54844D:0x47643A;
                    surface.Panel(tint,a0,b,end,lo);
                    surface.Panel((j%3==0?0x7D9F52:color),a0,hi,end,b);
                    if(j==13||j==15)surface.Rod(k%4==0?0xC99156:0xABC774,b,end+n*.009f,.0014f,.0003f,5);
                }
            }
            surface.Finish(top);
            var display=new DrumView{top=top,gauge=gauge,lower=bottom+.012f,upper=height-.043f};
            display.Level(1);
            return display;
        }
    }
}
