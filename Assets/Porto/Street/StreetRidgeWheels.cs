using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        void RidgeWheels()
        {
            const int rubber=0x26272a, tread=0x323337, graphite=0x434950, alloy=0xb9bfc0;
            // Coupe (rayon, déport). Le flanc dépasse légèrement le bord de la jante.
            Vector2[] tyre={
                new(.229f,-.111f),new(.338f,-.135f),new(.377f,-.124f),
                new(.395f,-.097f),new(.397f,.096f),new(.380f,.121f),
                new(.345f,.136f),new(.316f,.139f),new(.268f,.134f),new(.232f,.116f)
            };
            Vector2[] barrel={new(.231f,.126f),new(.205f,.112f),new(.202f,.015f),new(.224f,-.113f)};
            Vector2[] lip={new(.244f,.119f),new(.241f,.130f),new(.226f,.131f),new(.222f,.120f)};
            Vector2[] bead={new(.288f,.135f),new(.283f,.138f),new(.279f,.134f)};
            const int slices=40;
            var radial=new Vector3[slices];
            for(int s=-1;s<=1;s+=2)
            {
                var axis=Vector3.forward*s;
                for(int i=0;i<slices;i++)
                {
                    float a=i*(2*PI/slices);
                    radial[i]=V(Cos(a),s*Sin(a),0);
                }
                for(int axle=-1;axle<=1;axle+=2)
                {
                    var centre=V(axle*1.48f,.407f,s*.846f);
                    Vector3 At(float z)=>centre+z*axis;
                    Vector3 On(float a,float r,float z)=>At(z)+V(r*Cos(a),s*r*Sin(a),0);

                    // Anneaux indexés. Une normale continue par sommet autour du profil.
                    void Turn(Vector2[] profile,int color,FinishType finish)
                    {
                        var uv=Swatch(color,color);
                        var faces=indices[(int)finish];
                        for(int j=0;j<profile.Length;j++)
                        {
                            var delta=(profile[Min(j+1,profile.Length-1)]-profile[Max(0,j-1)]).normalized;
                            var p=profile[j];
                            int start=vertices.Count;
                            for(int i=0;i<slices;i++)
                            {
                                Vector3 ray=radial[i];
                                Vertex(At(p.y)+p.x*ray,delta.y*ray-delta.x*axis,uv);
                                if(j==0)continue;
                                int m=start+i,n=start+(i+1)%slices;
                                faces.Add(m-slices);faces.Add(n-slices);faces.Add(n);
                                faces.Add(m-slices);faces.Add(n);faces.Add(m);
                            }
                        }
                    }
                    Turn(tyre,rubber,Clay);
                    Turn(bead,0x393a3d,Clay);
                    Turn(barrel,graphite,Metal);
                    Turn(lip,alloy,Metal);

                    // Deux rangées de pavés obliques, avec un épaulement qui mord sur le flanc.
                    for(int i=0;i<32;i++)
                    for(int row=-1;row<=1;row+=2)
                    {
                        float a=i*(2*PI/32)+row*.033f;
                        float sweep=.137f;
                        float z0=row<0?-.106f:.007f,z1=row<0?-.007f:.106f;
                        float a0=row<0?a+.033f:a,a1=row<0?a:a-.033f;
                        var l=On(a0,.407f,z0);var r=On(a0+sweep,.407f,z0);
                        var u=On(a1,.407f,z1);var v=On(a1+sweep,.407f,z1);
                        var lb=On(a0,.384f,z0);var rb=On(a0+sweep,.384f,z0);
                        var ub=On(a1,.384f,z1);var vb=On(a1+sweep,.384f,z1);
                        Quad(l,r,v,u,tread);
                        Quad(lb,rb,r,l,rubber);Quad(rb,vb,v,r,rubber);
                        Quad(ub,lb,l,u,rubber);
                        if(row<0){Quad(vb,ub,u,v,rubber);continue;}
                        float end=(i&1)==0?.355f:.369f;
                        var p=On(a1-.018f,end,.138f);var q=On(a1+.096f,end,.138f);
                        var e=On(a1-.018f,end,.121f);var f=On(a1+.096f,end,.121f);
                        Quad(u,v,q,p,tread);
                        Quad(p,q,f,e,rubber);
                        Quad(ub,u,p,e,rubber);
                        Quad(vb,f,q,v,rubber);
                    }

                    // Surface de freinage en retrait, étrier et moyeu à six goujons.
                    Tube(At(-.114f),At(.022f),.232f,.204f,0x1e2125,Clay,32);
                    Tube(At(.022f),At(.043f),.178f,.176f,0x939798,Metal,32);
                    Tube(At(.043f),At(.054f),.117f,.109f,0x555b5d,Metal,24);
                    Oval(At(.050f)+Vector3.left*.143f,V(.033f,.076f,.024f),0xc47227,Metal,12);
                    Tube(At(.048f),At(.099f),.091f,.083f,graphite,Metal,24);
                    Tube(At(.099f),At(.109f),.043f,.039f,alloy,Metal,20);
                    Tube(At(.109f),At(.113f),.035f,.033f,0x24282a,Metal,20);

                    // Branches en creux, chaque arête usinée capte un trait de lumière.
                    for(int i=0;i<6;i++)
                    {
                        float a=(i+.5f)*PI/3;
                        var spoke=V(Cos(a),s*Sin(a),0);
                        var tangent=Vector3.Cross(axis,spoke);
                        Vector3 P(float r,float w,float z)=>At(z)+spoke*r+tangent*w;
                        var l=P(.065f,-.027f,.101f);var r=P(.065f,.027f,.101f);
                        var u=P(.216f,-.039f,.119f);var v=P(.216f,.039f,.119f);
                        var g=P(.065f,-.035f,.090f);var h=P(.065f,.035f,.090f);
                        var j=P(.216f,-.047f,.108f);var k=P(.216f,.047f,.108f);
                        Quad(l,u,v,r,graphite,Metal);
                        Quad(g,l,r,h,graphite,Metal);
                        Quad(g,j,u,l,alloy,Metal);Quad(r,v,k,h,alloy,Metal);
                        Quad(P(.065f,-.035f,.08f),P(.216f,-.047f,.08f),j,g,graphite,Metal);
                        Quad(h,k,P(.216f,.047f,.08f),P(.065f,.035f,.08f),graphite,Metal);
                        var bolt=On(i*PI/3,.061f,.098f);
                        Tube(bolt,bolt+axis*.006f,.013f,.013f,0x171b20,Metal,10);
                        Tube(bolt+axis*.006f,bolt+axis*.015f,.009f,.008f,alloy,Metal,6);
                    }
                }
            }
        }
    }
}
