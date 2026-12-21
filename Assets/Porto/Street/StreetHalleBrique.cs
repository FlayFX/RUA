using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Les Ateliers. Une seule enveloppe fermée, partagée par le boulevard et le quai.
        void HalleBrique(CityPlan.Lot lot)
        {
            const int steel=0x1d454a, enamel=0x216777, zinc=0x718286, sill=0xd4c3a2;
            const float gutter=6.48f, ridge=8.87f;
            owner.Lights.Lantern(group.TransformPoint(V(2.55f,4.98f,-.77f)));
            float w=lot.w, d=lot.d, half=w*.5f, span=w/3;
            B(0,gutter*.5f,d*.5f,w,gutter,d,0x8c4936);
            B(0,gutter+.018f,d*.5f,w+.16f,.102f,d+.21f,steel,Metal);

            // Trois sheds. La pente courte reçoit une verrière, la longue une tôle à joints debout.
            for(int i=0;i<3;i++)
            {
                float left=i*span-half, peak=left+1.18f, right=left+span;
                float a=-.081f,b=d+.081f;
                Vector3 Pane(float t,float z) => V(Lerp(left,peak,t),Lerp(gutter,ridge,t),z);
                Quad(Pane(0,a),Pane(0,b),Pane(1,b),Pane(1,a),0x46788b,Gloss,0x80a9ac);
                Quad(Pane(1,a),Pane(1,b),V(right,gutter,b),V(right,gutter,a),0x495d62,Metal);
                for(int j=0;j<=12;j++)
                {
                    float z=Lerp(a,b,j/12f);
                    Tube(Pane(0,z),Pane(1,z),.064f,.064f,steel,Metal,6,false);
                }
                Tube(Pane(.5f,a),Pane(.5f,b),.048f,.048f,steel,Metal,6,false);
                for(int j=1;j<9;j++)
                {
                    float t=j/9f;
                    float x=Lerp(peak,right,t),y=Lerp(ridge,gutter,t);
                    B(x,y+.015f,d*.5f,.042f,.059f,d+.154f,zinc,Metal);
                }
                B(peak,ridge,d*.5f,.20f,.115f,d+.23f,zinc,Metal);
            }

            // Dans chaque repère de façade, une profondeur positive va vers la rue.
            for(int side=0;side<4;side++)
            {
                bool front=side==0, wide=side%2==0;
                float length=wide?w:d, edge=length*.5f;
                Vector3 P(float x,float y,float outwards) => side switch {
                    0=>V(x,y,-outwards),1=>V(-half-outwards,y,d*.5f-x),
                    2=>V(-x,y,d+outwards),_=>V(half+outwards,y,d*.5f+x)
                };
                void Box(float x,float y,float z,float sx,float sy,float sz,int color,FinishType mat=Clay)
                {
                    Vector3 p=P(x,y,z);
                    B(p.x,p.y,p.z,wide?sx:sz,sy,wide?sz:sx,color,mat);
                }
                void Bar(float ax,float ay,float bx,float by,float z,float r,int color)
                    => Tube(P(ax,ay,z),P(bx,by,z),r,r,color,Metal,8,false);
                void Sheet(float x,float bottom,float top,float width,float z,int lo,int hi,FinishType mat)
                {
                    Quad(P(x-width*.5f,bottom,z),P(x-width*.5f,top,z),
                         P(x+width*.5f,top,z),P(x+width*.5f,bottom,z),lo,mat,hi);
                }

                Panel(P(-edge,0,.009f),P(-edge,gutter,.009f),P(edge,gutter,.009f),P(edge,0,.009f),
                    length/4,gutter/4,FinishType.Brick);
                Box(0,6.21f,.044f,length+.071f,.16f,.09f,0x763e30);
                Box(0,6.32f,.041f,length+.094f,.055f,.104f,sill);
                if(wide)
                {
                    for(int i=0;i<3;i++)
                    {
                        float l=span*i-edge,r=l+span,p=front?l+1.18f:r-1.18f;
                        // Pignon fermé de chaque côté, avec parement de briques et rive en zinc.
                        int first=vertices.Count;
                        var outward=P(0,0,1)-P(0,0,0);
                        Vertex(P(l,gutter,.022f),outward,new Vector2(0,gutter/4));
                        Vertex(P(p,ridge,.022f),outward,new Vector2((p-l)/4,ridge/4));
                        Vertex(P(r,gutter,.022f),outward,new Vector2(span/4,gutter/4));
                        var brick=indices[(int)FinishType.Brick];
                        brick.Add(first);brick.Add(first+1);brick.Add(first+2);
                        Bar(l,gutter,p,ridge,.082f,.088f,zinc);
                        Bar(p,ridge,r,gutter,.082f,.088f,zinc);
                        float vent=p+(front?1.17f:-1.17f);
                        Box(vent,7.22f,.054f,1.37f,.78f,.054f,sill);
                        Box(vent,7.22f,.083f,1.21f,.63f,.033f,Ink);
                        for(int j=0;j<5;j++)Box(vent,6.98f+j*.12f,.111f,1.18f,.054f,.044f,steel,Metal);
                    }
                }

                int bays=wide?6:3;
                float pitch=length/bays;
                for(int j=0;j<=bays;j++)
                {
                    if(front && j==3)continue;
                    float x=-edge+j*pitch;
                    if(j==0)x+=.145f;
                    if(j==bays)x-=.145f;
                    Box(x,3.13f,.043f,.36f,6.26f,.085f,0x934a35);
                    Box(x,.364f,.059f,.425f,.728f,.103f,0x897b6d);
                    Box(x,5.985f,.065f,.47f,.144f,.109f,sill);
                    if(wide && j%2==0 && j>0 && j<bays)
                    {
                        float offset=front?.186f:.11f;
                        Bar(x,.089f,x,6.47f,offset,front?.067f:.035f,steel);
                        for(int k=0;k<3;k++)
                        {
                            float y=.42f+2.45f*k;
                            Box(x,y,offset,.157f,.067f,front?.158f:.079f,zinc,Metal);
                            if(front)Box(x,y,.095f,.103f,.058f,.147f,Iron,Metal);
                        }
                    }
                }
                for(int j=0;j<bays;j++)
                {
                    if(front && (j==2 || j==3))continue;
                    float x=(j+.5f)*pitch-edge;
                    bool lit=side switch{0=>j==1||j==4,1=>j==0,2=>j==1||j==2,_=>j==2};
                    float bw=pitch-.97f;
                    Box(x,.303f,.026f,pitch-.30f,.606f,.061f,0x77675a);
                    Box(x,3.102f,.033f,bw+.269f,4.092f,.043f,0x643a2d);
                    Box(x,1.055f,.073f,bw+.40f,.145f,.127f,sill);
                    Box(x,3.112f,.058f,bw+.108f,3.984f,.027f,steel,Metal);
                    // Allèges dépolies, reflets hauts, petits fers et ouvrant central à soufflet.
                    Sheet(x,1.17f,2.48f,bw,.076f,lit?0x76523b:0x33424b,lit?0xc9935e:0x768b8d,lit?Apartment:Clay);
                    Sheet(x,2.48f,5.06f,bw,.076f,lit?0xb07144:0x233342,lit?0xffdda0:0x6c919c,lit?Apartment:Gloss);
                    for(int k=1;k<6;k++)
                        Box(x,1.17f+k*.65f,.09f,bw+.032f,k==2?.075f:.037f,.027f,Ink,Metal);
                    for(int k=-2;k<=2;k++)
                        Box(x+k*bw/6,3.117f,.098f,k==0?.069f:.034f,3.918f,.043f,steel,Metal);
                    if((side+j)%3==1)
                    {
                        float m=bw/6;
                        Quad(P(x-m,3.78f,.143f),P(x-m,4.42f,.111f),P(x+m,4.42f,.111f),P(x+m,3.78f,.143f),
                            0x68848b,Gloss,0x425763);
                        Box(x,3.78f,.13f,2*m+.05f,.057f,.036f,Ink,Metal);
                    }
                    // Arc surbaissé et joints rayonnants.
                    Vector3 Arch(float t,float over,float z) =>
                        P(x+Cos(t)*(bw*.5f+.04f+over),5.079f+Sin(t)*(.46f+over),z);
                    for(int k=0;k<16;k++)
                    {
                        float l=PI*k/16,r=PI*(k+1)/16;
                        Tri(P(x,5.077f,.073f),Arch(r,0,.072f),Arch(l,0,.072f),lit?0xecc890:0x587886,lit?Apartment:Gloss);
                        int stone=k==7||k==8?sill:k%2==0?0xad583b:0xca764b;
                        Quad(Arch(l,0,.104f),Arch(r,0,.104f),Arch(r,.195f,.104f),Arch(l,.195f,.104f),stone);
                        Quad(Arch(r,0,.104f),Arch(l,0,.104f),Arch(l,0,.024f),Arch(r,0,.024f),0x733f2e);
                        Quad(Arch(l,.195f,.104f),Arch(r,.195f,.104f),Arch(r,.195f,.006f),Arch(l,.195f,.006f),stone);
                    }
                    for(int k=-2;k<=2;k++)
                    {
                        float u=k/3f;
                        Box(x+u*bw*.5f,5.075f+.23f*Sqrt(1-u*u),.094f,.04f,.46f*Sqrt(1-u*u),.034f,steel,Metal);
                    }
                }
                if(!front)continue;

                // Vantaux coulissants sur rail apparent. Portillon de service intégré au vantail droit.
                Box(0,2.57f,.036f,6.63f,5.14f,.061f,Ink);
                Box(0,5.29f,.127f,6.86f,.28f,.218f,steel,Metal);
                for(int s=-1;s<=1;s+=2)
                {
                    float x=1.625f*s;
                    Box(x,2.528f,.094f,3.224f,5.034f,.053f,enamel,Metal);
                    for(int k=-4;k<=4;k++)Box(x+.337f*k,1.688f,.121f,.031f,3.306f,.04f,steel,Metal);
                    Sheet(x,3.388f,4.773f,2.99f,.137f,0x354748,0x8eaaa2,Gloss);
                    for(int k=-2;k<=2;k++)Box(x+k*.50f,4.083f,.143f,.051f,1.421f,.056f,steel,Metal);
                    foreach(float y in new[]{.128f,3.362f,4.071f,4.812f})
                        Box(x,y,.16f,3.248f,.096f,.052f,steel,Metal);
                    foreach(int k in new[]{-1,1})
                    {
                        Box(x+1.534f*k,2.53f,.152f,.104f,5.031f,.078f,steel,Metal);
                        Box(x+1.23f*k,4.997f,.189f,.167f,.435f,.051f,Iron,Metal);
                        Tube(P(x+1.23f*k,5.195f,.184f),P(x+1.23f*k,5.195f,.24f),.116f,.116f,zinc,Metal,12);
                    }
                    Tube(P(3.12f*s,6.172f,.048f),P(2.884f*s,5.53f,1.11f),.036f,.036f,Iron,Metal,8);
                    Box(2.55f*s,5.336f,.713f,.86f,.136f,.203f,Ink,Metal);
                    Box(2.55f*s,5.249f,.715f,.785f,.05f,.183f,0xffdd9a,Glow);
                }
                // Traverse rivetée et ferrure de verrouillage du rail.
                Box(-1.625f,1.236f,.145f,3.014f,.147f,.069f,steel,Metal);
                for(int k=-3;k<=3;k++)
                    Tube(P(-1.625f+k*.39f,1.236f,.174f),P(-1.625f+k*.39f,1.236f,.204f),.026f,.022f,zinc,Metal,8);
                Box(-.272f,1.23f,.193f,.125f,.454f,.047f,Ink,Metal);
                Bar(-.272f,1.12f,-.272f,1.348f,.254f,.026f,zinc);
                for(int k=-1;k<=1;k+=2)Box(-.272f,1.231f+k*.115f,.226f,.054f,.05f,.074f,zinc,Metal);
                Box(.918f,1.24f,.171f,1.389f,2.474f,.057f,Ink,Metal);
                Box(.918f,1.207f,.202f,1.253f,2.378f,.042f,0x357480,Metal);
                Sheet(.918f,1.448f,2.206f,1.004f,.227f,0x20343e,0x748987,Gloss);
                Box(.918f,1.81f,.24f,1.049f,.042f,.028f,steel,Metal);
                Box(.515f,1.127f,.249f,.25f,.057f,.062f,Brass,Metal);
                Box(0,5.461f,.59f,7.084f,.116f,1.235f,steel,Metal);
                Box(0,5.452f,1.186f,7.127f,.197f,.102f,zinc,Metal);
            }
        }
    }
}
