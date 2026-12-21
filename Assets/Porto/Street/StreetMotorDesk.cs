using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Le vendeur regarde vers -Z. Deux cloisons basses séparent son bureau des allées.
        void MotorDesk()
        {
            const int carbon=0x171a1c, edge=0x3c4041, gold=0xffc11e, walnut=0x8e5937;
            const float z=6.37f, cx=-.70f, cz=7.83f;
            // Le portillon et les deux retours protègent le personnel. Le
            // même volume reste réservé pendant son absence le soir.
            Solid(0,.665f,7.54f,2.96f,1.13f,3.32f);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.402f;
                B(x,.654f,7.964f,.087f,1.052f,2.315f,carbon);
                B(x,1.191f,7.964f,.109f,.031f,2.315f,walnut,Metal);
                for(int k=0;k<20;k++)
                    B(x+side*.049f,.676f,6.907f+k*.111f,.023f,.941f,.079f,Tone(walnut,.98f+.08f*Sin(k)),Clay);
                B(x+side*.075f,1.071f,7.671f,.024f,.04f,.193f,Chrome,Metal);
            }

            // Les chants et la bande de lumière épousent le même rayon.
            Slab(.10f,.196f,2.704f,.78f,carbon,Metal);
            Slab(.196f,.22f,2.72f,.80f,gold,Display);
            Slab(.22f,1.085f,2.846f,.866f,carbon,Clay);
            Slab(1.085f,1.127f,2.872f,.898f,gold,Display);
            Slab(1.127f,1.212f,2.96f,.98f,carbon,Gloss);
            Slab(1.212f,1.23f,2.952f,.972f,edge,Metal);
            for(int i=-13;i<=13;i++)
            {
                float u=i*.09f;
                B(u,.655f,5.925f,.075f,.812f,.038f,Tone(walnut,.9f+.08f*Cos(i*3)),Display);
            }
            B(0,.652f,5.897f,.83f,.809f,.049f,carbon,Metal);
            // Trois diagonales rappelant les bandes d'une calandre.
            for(int j=-1;j<=1;j++)
            {
                float x=j*.157f;
                Quad(V(x-.143f,.474f,5.869f),V(x+.035f,.83f,5.869f),
                     V(x+.141f,.83f,5.869f),V(x-.037f,.474f,5.869f),gold,Display);
            }

            // Écran, pied, clavier, souris et registre relié.
            B(cx,1.244f,z,.331f,.028f,.184f,carbon,Metal);
            B(cx,1.362f,z,.085f,.208f,.065f,edge,Metal);
            B(cx,1.578f,z,.636f,.37f,.055f,carbon,Metal);
            B(cx,1.58f,z+.03f,.606f,.343f,.009f,0x344955,Display);
            B(cx,1.711f,z+.036f,.579f,.035f,.006f,gold,Display);
            for(int i=0;i<3;i++)
            {
                B(cx-.177f,1.625f-.068f*i,z+.036f,.193f,.028f,.006f,0xc0c8bf,Display);
                B(cx+.103f,1.625f-.068f*i,z+.036f,.311f,.028f,.006f,0x819497,Display);
            }
            B(cx,1.552f,z-.031f,.289f,.154f,.036f,edge,Metal);
            B(cx,1.55f,z-.052f,.133f,.011f,.008f,gold,Display);
            B(cx,1.245f,z+.305f,.447f,.03f,.136f,carbon);
            for(int j=-1;j<=1;j++)B(cx,1.261f,z+.307f+.032f*j,.418f,.009f,.022f,edge);
            Oval(V(cx+.339f,1.25f,z+.302f),V(.039f,.026f,.057f),carbon,Metal,16);
            B(.438f,1.247f,z,.404f,.034f,.302f,0xe5cdab);
            B(.438f,1.269f,z,.423f,.012f,.313f,carbon);
            B(.299f,1.277f,z,.019f,.005f,.314f,gold,Display);
            Tube(V(.35f,1.284f,z-.044f),V(.518f,1.284f,z+.03f),.008f,.008f,Chrome,Metal);
            Ficus(1.131f,1.23f,6.267f);
            Chair();
            KeyRack();

            void Slab(float lo,float hi,float width,float depth,int paint,FinishType material)
            {
                const int steps=9;
                const float radius=.174f;
                // Le coin avant droit et le coin arrière droit partagent la même abscisse.
                Vector3 Center(int k)=>V((k<2?1:-1)*(width*.5f-radius),lo,
                                          z+(k==0||k==3?-1:1)*(depth*.5f-radius));
                var up=Vector3.up*(hi-lo);
                var mid=V(0,lo,z);
                for(int k=0;k<4;k++)
                {
                    var o=Center(k);
                    for(int j=0;j<=steps;j++)
                    {
                        float a=(k-1+j/(float)steps)*PI*.5f;
                        var n=Radial(a);
                        var m=j<steps?Radial(a+PI*.5f/steps):n;
                        var p=o+n*radius;
                        var q=(j<steps?o:Center((k+1)%4))+m*radius;
                        Smooth(p,p+up,q+up,q,n,n,m,m,paint,material);
                        Tri(mid+up,q+up,p+up,paint,material);
                        Tri(mid,p,q,paint,material);
                    }
                }
            }

            void Chair()
            {
                for(int i=0;i<5;i++)
                {
                    var tip=V(cx,.189f,cz)+Radial(i*PI*.4f)*.302f;
                    Tube(V(cx,.239f,cz),tip,.033f,.023f,edge,Metal);
                    Tube(tip-V(.021f,.043f,0),tip+V(.021f,-.043f,0),.046f,.046f,carbon,Clay,16);
                }
                Shaft(cx,.183f,cz,.263f,.055f,.05f,carbon,Metal,20);
                Shaft(cx,.446f,cz,.191f,.036f,.036f,Chrome,Metal,18);
                Oval(V(cx,.647f,cz),V(.307f,.091f,.289f),carbon,Clay,24);
                for(int s=-1;s<=1;s+=2)
                {
                    float u=cx+s*.292f;
                    Tube(V(cx,.61f,cz),V(u,.654f,cz),.035f,.023f,Iron,Metal);
                    Shaft(u,.646f,cz,.233f,.022f,.022f,edge,Metal);
                    Oval(V(u,.885f,cz),V(.042f,.022f,.133f),carbon,Clay,16);
                    Tube(V(cx+s*.176f,.633f,cz+.168f),V(cx+s*.193f,1.227f,cz+.292f),.025f,.02f,edge,Metal);
                }
                Oval(V(cx,1.024f,cz+.269f),V(.299f,.336f,.083f),carbon,Clay,24);
                Oval(V(cx,1.05f,cz+.228f),V(.227f,.271f,.061f),edge,Clay,20);
            }

            void KeyRack()
            {
                // Panneau mural en acier mat, crochets en acier et clefs à télécommande.
                B(0,1.954f,9.094f,2.294f,1.147f,.104f,carbon,Metal);
                B(0,1.945f,9.033f,2.217f,1.048f,.034f,0x555657,Display);
                B(0,2.528f,9.024f,2.36f,.058f,.244f,carbon,Metal);
                B(0,2.49f,8.944f,2.23f,.019f,.051f,gold,Display);
                for(int row=0;row<2;row++)
                {
                    float y=2.336f-row*.457f;
                    B(0,y,9.003f,2.108f,.056f,.041f,edge,Metal);
                    for(int j=-3;j<=3;j++)
                    {
                        float u=.291f*j;
                        Tube(V(u,y,8.999f),V(u,y+.012f,8.906f),.013f,.013f,Chrome,Metal);
                        if(j==2-row*4)continue;
                        var top=V(u,y-.022f,8.93f);
                        for(int k=0;k<12;k++)
                        {
                            Vector3 Hoop(int n)=>top+V(Cos(n*PI/6)*.041f,Sin(n*PI/6)*.041f,0);
                            Tube(Hoop(k),Hoop(k+1),.006f,.006f,Chrome,Metal,6,false);
                        }
                        B(u,y-.125f,8.93f,.077f,.131f,.038f,carbon,Metal);
                        B(u,y-.106f,8.906f,.044f,.028f,.012f,gold,Display);
                        B(u,y-.233f,8.935f,.029f,.091f,.016f,Chrome,Metal);
                    }
                }
            }

            void Ficus(float x,float y,float depth)
            {
                Shaft(x,y,depth,.194f,.099f,.13f,carbon,Clay,24);
                Shaft(x,y+.182f,depth,.016f,.135f,.135f,Brass,Metal,24);
                Shaft(x,y+.198f,depth,.005f,.121f,.121f,Soil,Clay,24);
                Shaft(x,y+.2f,depth,.422f,.013f,.005f,Soil);
                for(int i=0;i<13;i++)
                {
                    float a=i*2.4f;
                    var root=V(x,y+.262f+i*.029f,depth);
                    var dir=Radial(a);
                    var side=Radial(a+PI*.5f);
                    var tip=root+dir*(.184f-.005f*i)+Vector3.up*(.038f+i*.004f);
                    Vector3 Rib(float t)=>Vector3.Lerp(root,tip,t)+Vector3.up*(.045f*Sin(t*PI));
                    Vector3 Spread(float t)=>side*(.045f*Sin(t*PI));
                    int leaf=i%2==0?0x446446:0x58714f;
                    for(int j=0;j<6;j++)
                    {
                        float t=j/6f,s=(j+1)/6f;
                        var p=Rib(t);var q=Rib(s);
                        var b=Spread(t);var c=Spread(s);
                        int underside=Tone(leaf,.73f);
                        if(j==0){Tri(p,q+c,q-c,leaf,Display);Tri(p,q-c,q+c,underside,Display);}
                        else if(j==5){Tri(p-b,p+b,q,leaf,Display);Tri(p+b,p-b,q,underside,Display);}
                        else
                        {
                            Quad(p-b,p+b,q+c,q-c,leaf,Display);
                            Quad(q-c,q+c,p+b,p-b,underside,Display);
                        }
                    }
                }
            }
        }
    }
}
