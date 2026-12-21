using UnityEngine;
using static UnityEngine.Mathf;
namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        void Avenue()
        {
            for(int s=-1;s<=1;s+=2)
            {
                foreach(float x in new []{-33.1f,-11.5f,11.64f,22.82f,34.7f})
                {
                    if(s>0 && x<0 || s<0 && x< -29) continue;
                    float site=ArtPass.Level>0 && s>0 && x==22.82f ? 20.08f : x*s;
                    Group("Platane de rue",site,s*3.96f);
                    Contact(site,s*3.96f,2.252f,1.13f);
                    float h=R(4.64f,5.65f);
                    Solid(0,.266f,0,1.64f,.532f,.672f);

                    B(0,.247f,0,1.58f,.465f,.612f,0xbda683);
                    B(0,.491f,0,1.64f,.076f,.666f,Cream);
                    B(0,.535f,0,1.56f,.019f,.585f,Soil);
                    for(int j=-1;j<=1;j+=2) Bloom(j*.468f,.534f,0,.265f,13);
                    Solid(0,(h+.6f)*.37f,0,.44f,(h+.6f)*.74f,.44f);
                    Plant(V(0,.5445f,0),h,.86f,false);
                    PlantFoot(0,.5445f,0,true);
                }
                Group("Lampes de promenade",0,s*3.924f);
                foreach(float x in new []{-25.6f,-13.1f,-3.5f,16.3f,27.7f})
                {
                    if(s>0 && x<1)continue;
                    Lamp(x*s);
                    Contact(x*s,s*3.924f,.688f,.688f);
                }
            }
        }

        void Lamp(float x)
        {
            owner.Lights.Lantern(group.TransformPoint(V(x,3.47f,0)));
            Solid(x,1.973f,0,.259f,3.946f,.259f);
            if(ArtPass.Level>=4)
            {
                Shaft(x,.005f,0,.33f,.133f,.108f,Ink,Metal);
                Shaft(x,.32f,0,3.24f,.074f,.059f,Ink,Metal);
                Shaft(x,3.51f,0,.084f,.098f,.158f,Ink,Metal);
                if(ArtPass.Level>=4)
                    Oval(V(x,3.78f,0),V(.216f,.267f,.216f),0xffe2a4,Glow,20);
                else
                {
                    Shaft(x,3.594f,0,.435f,.155f,.226f,0xffdc9e,Glow,8);
                    Shaft(x,4.02f,0,.148f,.29f,.051f,Ink,Metal,8);
                }
                return;
            }
            Shaft(x,.005f,0,.1f,.168f,.157f,Iron,Metal);
            Shaft(x,.083f,0,.573f,.131f,.101f,Ink,Metal);
            Shaft(x,.634f,0,.097f,.126f,.088f,Brass,Metal);
            Shaft(x,.716f,0,2.793f,.079f,.047f,Ink,Metal);
            Shaft(x,3.41f,0,.065f,.091f,.097f,Brass,Metal);
            Shaft(x,3.478f,0,.12f,.063f,.203f,Ink,Metal);
            Shaft(x,3.598f,0,.473f,.147f,.23f,0xffedbd,Glow,8);
            for(int j=0;j<6;j++)
            {
                Vector3 d=Radial(j*PI/3);
                Tube(V(x,3.568f,0)+d*.153f,V(x,4.095f,0)+d*.239f,.015f,.019f,Ink,Metal,5);
            }
            Shaft(x,4.068f,0,.076f,.302f,.284f,Ink,Metal);
            Shaft(x,4.144f,0,.21f,.287f,.047f,Iron,Metal);
            Oval(V(x,4.361f,0),Vector3.one*.067f,Brass,Metal,8);
        }

        void Basket(float x,float y,float z,float width)
        {
            B(x,y+.084f,z,width,.206f,.292f,0x9e5535);
            B(x,y+.177f,z,width+.04f,.055f,.325f,0xc67349);
            for(int i=-1;i<=1;i++) Bloom(x+width*i*.32f,y+.182f,z,.156f,6);
        }

        void Bloom(float x,float y,float z,float radius,int n)
        {
            if(ArtPass.Level>=4)return;
            if(ArtPass.Level>0)n=ArtPass.Level==1?3:1;
            int blossom=seed.Next(3) switch { 0=>0xef4056,1=>0xff9b17,_=>0xfff1ca };
            bool curb=radius>.2f;
            var soil=V(x,y,z);
            for(int j=0;j<n;j++)
            {
                var d=Radial(j*2.4f);
                var outward=curb ? d : (d+Vector3.back*1.3f).normalized;
                float height=radius*R(.88f,1.56f);
                var root=soil+d*radius*.414f;
                var flower=root+d*radius*.341f+Vector3.up*height;
                Tube(root,flower,radius*.034f,radius*.016f,0x4c6e23,Clay,4,false);
                for(int k=0;k<4;k++)
                {
                    var axis=Radial(j*2.4f+k*1.46f);
                    var a=Vector3.Lerp(root,flower,k*.154f);
                    var tip=a+axis*(radius*(.834f-k*.086f))+Vector3.up*height*(.28f+k*.047f);
                    var mid=(a+tip)*.5f+Vector3.up*radius*.165f;
                    var wing=Vector3.Cross(axis,Vector3.up)*(radius*.243f);
                    int green=(j+k)%3==0 ? 0x64872f : k==0 ? 0x304721 : 0x436d28;
                    Quad(a,mid+wing,tip,mid-wing,green);
                    Quad(a,mid-wing,tip,mid+wing,Tone(green,1.21f));
                }
                if(curb && j%3==0) continue;
                var normal=(outward+Vector3.up*(curb?.884f:.156f)).normalized;
                var u=Vector3.Cross(normal,Vector3.up).normalized;
                var v=Vector3.Cross(normal,u);
                float r=radius*(curb?.191f:.303f);
                var centre=flower+normal*r*.083f;
                for(int k=0;k<5;k++)
                {
                    float angle=PI*.4f*k+j;
                    var axis=Cos(angle)*u+Sin(angle)*v;
                    var tangent=Vector3.Cross(normal,axis);
                    var tip=flower+axis*r+normal*r*.29f;
                    var l=flower+(axis*.627f-tangent*.424f)*r;
                    var q=flower+(axis*.627f+tangent*.424f)*r;
                    Quad(centre,l,tip,q,Tone(blossom,k%2==0?1.12f:1));
                    Quad(centre,q,tip,l,blossom);
                }
                if(curb) Oval(centre+normal*r*.084f,Vector3.one*r*.241f,0xffcd43,Clay,6);
            }
        }

        void Palm(float height,int wallSide)
        {
            var top=V(R(-.133f,.133f),height,R(-.079f,.079f));
            var basePoint=Vector3.up*.5f;
            Tube(basePoint,top,.198f,.128f,0x5a3c29,Clay,14);
            int rings=(int)(height*6);
            for(int i=0;i<rings;i++)
            {
                float t=i/(float)rings;
                var p=Vector3.Lerp(basePoint,top,t);
                float r=Lerp(.19f,.128f,t);
                Tube(p,p+V(0,.157f,0),r+.007f,r+.024f,Tone(0x805538,R(.91f,1.09f)),Clay,14,false);
                Tube(p+V(0,.148f,0),p+V(0,.163f,0),r+.025f,r+.019f,0x593b24,Clay,14,false);
            }
            Oval(top-Vector3.up*.08f,V(.312f,.457f,.301f),0x735530);
            for(int j=0;j<18;j++)
            {
                float angle=j*2.39996f+R(-.151f,.151f);
                var axis=Radial(angle);
                var side=Vector3.Cross(axis,Vector3.up);
                float span=j<11?R(1.86f,2.435f):R(1.39f,1.972f);
                float drop=j<6 ? R(-1.73f,-.941f) : j<13?R(-.311f,.316f):R(.72f,1.673f);
                // Fronds on the balcony side grow upwards towards the light.
                float freeSpan=1.031f/Max(.01f,wallSide*axis.z);
                drop+=Max(0,span-freeSpan);
                span=Min(span,freeSpan);
                int hue=j<6 ? 0x52601d : j<13?0x6c8920:0x91aa2e;
                Vector3 Spine(float t) => top + axis*(span*t) + Vector3.up*(drop*t*t+3.32f*t*(1-t));
                for(int i=0;i<6;i++)
                    Tube(Spine(i/6f),Spine((i+1)/6f),.044f-i*.0065f,.0375f-i*.0065f,0x929336,Clay,4,false);
                // Folded, tapered pairs of leaflets cast their own distinct shadows.
                for(int i=1;i<=15;i++)
                {
                    float t=i/16f;
                    var a=Spine(t-.048f); var b=Spine(t+.036f);
                    float fan=.095f+.307f*Sin(t*PI);
                    for(int s=-1;s<=1;s+=2)
                    {
                        var tip=Spine(t+.125f) + (side*s-Vector3.up*R(.49f,1.33f))*fan;
                        var ridge=(a+b)*.5f+Vector3.up*.021f;
                        int green=Tone(hue,R(.82f,1.22f));
                        Tri(a,ridge,tip,green);
                        Tri(tip,ridge,b,Tone(green,.86f));
                        Tri(tip,ridge,a,Tone(green,.91f));
                        Tri(b,ridge,tip,green);
                    }
                }
            }
        }
    }
}
