using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Les Serres du Canal. Les présentoirs du fond sont montés par Rooms.GrowDisplay.
        void SerresOuvertes(CityPlan.Lot lot)
        {
            const int sapin=0x214c42,sauge=0x71917a,gris=0x465652,os=0xf2e5be,
                pin=0xb48253,terre=0xc5613b,acier=0x99a7a4,soleil=0xffbe41,feu=0xe85243;
            void Bloc(float x,float y,float z,float w,float h,float d,int c)
            {
                B(x,y,z,w,h,d,c);
                Solid(x,y,z,w,h,d);
            }

            Bloc(0,0,5,lot.w,.08f,lot.d,0x978e7b);
            ShopWall(0,3.527f,5,lot.w,.138f,lot.d,0xc5c7b2,0xe4e4e2,Vector3.down);
            ShopWall(0,1.73f,9.88f,lot.w,3.46f,.24f,sauge,0xd9dad9,Vector3.back);
            // Grès mural à joints fins derrière les dessertes. Aucun relief de collision.
            for(int i=1;i<6;i++)B(0,.04f+i*.56f,9.756f,15.56f,.009f,.008f,0xb6b7b7);
            for(int j=-6;j<=6;j++)B(j*1.12f,1.743f,9.757f,.009f,3.406f,.004f,0xb6b7b7);
            for(int i=1;i<10;i++)B(0,.041f,i,15.68f,.003f,.01f,0x7f7566);
            for(int j=-7;j<=7;j++)B(j,.041f,5,.012f,.002f,9.82f,0x7f7566);
            B(0,.049f,.79f,2.53f,.014f,1.5f,sapin);
            for(int i=0;i<15;i++)B(0,.056f,.122f+i*.095f,2.36f,.006f,.026f,gris);

            // Verrière d'imposte, consoles du petit auvent et médaillon à deux feuilles.
            ShopWall(0,3.05f,0,2.84f,1.01f,.33f,sapin,0xa2a4a5,Vector3.forward);
            B(0,2.53f,-.42f,3.37f,.1f,1.03f,sauge,Metal);
            B(0,2.474f,-.69f,2.71f,.026f,.072f,os,Glow);
            Tube(V(0,3.048f,-.144f),V(0,3.048f,-.204f),.424f,.424f,0x14372e,Metal,40);
            Shaft(0,2.755f,-.23f,.49f,.021f,.018f,os,Display);
            foreach(int s in new[]{-1,1})
            {
                var origin=V(0,s<0?2.84f:2.975f,-.236f);
                var tip=origin+V(s*.344f,.268f,0);
                var mid=(origin+tip)*.5f;
                var edge=V(s*.067f,-.147f,0);
                Quad(origin,mid-edge*s,tip,mid+edge*s,s<0?soleil:os,Display);
                Tube(V(1.47f*s,3.23f,-.11f),V(1.47f*s,2.56f,-.92f),.023f,.023f,sapin,Metal);
                float bay=s*4.68f;
                ShopWall(s*7.89f,1.73f,5,.22f,3.46f,10,0xd6ccb1,0xd9dad9,Vector3.left*s);
                B(s*7.76f,.46f,5,.09f,.92f,9.6f,0x858788);
                B(s*7.76f,2.43f,5,.114f,.12f,9.61f,0x969899);
                Solid(s*4.672f,1.767f,.011f,6.657f,3.52f,.22f);
                B(bay,.165f,0,6.62f,.33f,.29f,sapin);
                B(bay,.341f,-.04f,6.62f,.084f,.334f,sauge);
                B(bay,3.476f,0,6.62f,.179f,.27f,sapin);
                B(bay,2.523f,0,6.62f,.091f,.19f,sauge,Metal);
                for(int i=0;i<=5;i++)B(s*(1.409f+i*1.294f),1.82f,0,i==0||i==5 ? .135f : .045f,3.37f,.18f,sapin,Metal);
                if(shopGlass)
                {
                    var a=V(1.412f*s,.369f,0);var b=V(1.412f*s,3.424f,0);
                    var c=V(7.87f*s,3.424f,0);var d=V(7.87f*s,.369f,0);
                    Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                    Quad(d,c,b,a,Chalk,FinishType.StoreGlass);
                }
                // Châssis bas sur lattes de pin, suspensions au-dessus des agrumes.
                Solid(bay,1.17f,.91f,6.52f,2.34f,1.48f);
                B(bay,.255f,.9f,6.39f,.43f,1.357f,sapin);
                for(int i=0;i<6;i++)B(bay,.489f,.32f+i*.231f,6.45f,.046f,.218f,pin);
                for(int i=0;i<9;i++)
                {
                    float x=s*(1.91f+.681f*i);
                    if(i%3==1)
                    {
                        Pot(x,.512f,.953f,.248f,terre);
                        Plant(V(x,.906f,.953f),1.48f,.69f,false);
                    }
                    else Bouquet(x,.512f,.763f,.212f,i+10+s,true);
                }
                for(int j=0;j<3;j++)
                {
                    float x=s*(3.249f+j*2.043f);
                    var hook=V(x,3.239f,1.209f);
                    for(int i=0;i<3;i++)
                        Tube(hook,V(x,2.007f,1.209f)+Radial(i*2.0944f)*.199f,.009f,.009f,gris,Metal,6);
                    Bouquet(x,1.735f,1.209f,.182f,17+j+s,true);
                }
                owner.Lights.Showcase(group.TransformPoint(V(bay,2.44f,.114f)),group.forward*.5f,false);

                // Tables indépendantes disposées de part et d'autre du passage.
                float table=4.05f*s;
                Solid(table,.775f,4.6f,3.12f,1.55f,1.4f);
                foreach(int i in new[]{-1,1})
                {
                    B(table,.797f,4.6f+i*.672f,3.102f,.144f,.046f,sauge,Metal);
                    B(table+.25f*i,.815f,4.6f+i*.702f,.43f,.092f,.018f,os);
                    B(table+.28f*i,.816f,4.6f+i*.714f,.228f,.022f,.01f,sapin);
                    foreach(int j in new[]{-1,1})
                        B(table+i*1.417f,.422f,4.6f+j*.566f,.067f,.764f,.067f,gris,Metal);
                }
                B(table,.774f,4.6f,3.078f,.08f,1.338f,pin);
                B(table,.234f,4.6f,2.94f,.068f,1.18f,sauge);
                for(int i=-2;i<=2;i++)
                {
                    float x=table+i*.569f;
                    B(x,.397f,4.6f,.516f,.26f,.984f,i%2==0?sapin:gris);
                    for(int j=-1;j<=1;j+=2)
                    {
                        B(x,.456f,4.6f+j*.499f,.258f,.058f,.018f,0x1e2423);
                        Bouquet(x,.814f,4.6f+j*.311f,.151f+.026f*Cos(3*i+s*j),21+s*4+j+i,j==s||i==0);
                    }
                }
                Rayon(s);
            }

            // Plafond opalin sur profils d’acier mat. Deux suspensions partagent
            // les sources déjà allouées à l'ensemble des éclairages de la rue.
            for(int i=0;i<5;i++)
            {
                float z=1.21f+1.926f*i;
                B(0,3.335f,z,15.65f,.209f,.091f,0x353738,Metal);
                B(0,3.212f,z,15.65f,.045f,.174f,0x828587,Metal);
                for(int j=-3;j<=3;j++)
                {
                    float x=2.21f*j;
                    B(x,3.446f,z,2.151f,.048f,1.774f,0xd0d1d0,Display);
                    B(x+1.103f,3.393f,z,.051f,.084f,1.926f,gris,Metal);
                }
                if(i!=1&&i!=3)continue;
                Shaft(0,2.983f,z,.217f,.018f,.018f,gris,Metal);
                Shaft(0,2.78f,z,.211f,.341f,.105f,terre,Metal,24);
                Shaft(0,2.759f,z,.024f,.329f,.329f,os,Glow,24);
                owner.Lights.Lantern(group.TransformPoint(V(0,2.663f,z)));
            }

            // Comptoir central, espace du vendeur et meuble bas entre les deux dessertes Canal.
            Solid(0,1.04f,7.255f,1.8f,2.07f,2.93f);
            Solid(0,1.04f,9.241f,2.9f,2.07f,1.042f);
            B(0,.492f,6.24f,1.737f,.904f,.804f,sapin);
            for(int i=-8;i<=8;i++)B(i*.098f,.493f,5.819f,.067f,.801f,.048f,sauge);
            B(0,.974f,6.24f,1.8f,.076f,.897f,pin);
            B(.451f,1.032f,6.21f,.27f,.04f,.222f,gris);
            Shaft(.451f,1.038f,6.21f,.228f,.025f,.025f,acier,Metal);
            B(.451f,1.334f,6.21f,.439f,.274f,.059f,gris);
            B(.451f,1.334f,6.241f,.394f,.227f,.01f,0x719c91,Display);
            Bouquet(-.607f,1.012f,6.12f,.108f,3,true);
            foreach(int s in new[]{-1,1})
            {
                B(s*.866f,.484f,7.684f,.061f,.887f,2.086f,pin);
                B(s*.866f,.928f,7.684f,.08f,.061f,2.086f,sapin);
                B(s*.906f,.483f,7.62f,.023f,.865f,.009f,gris);
                B(s*.923f,.771f,7.503f,.039f,.041f,.118f,acier,Metal);
            }
            B(0,.571f,9.25f,2.89f,1.062f,.997f,sapin);
            B(0,1.13f,9.25f,2.89f,.059f,1.018f,pin);
            for(int i=-3;i<=3;i++)Pot(i*.383f,1.16f,9.17f,.148f,i%2==0?os:terre);

            void Pot(float x,float y,float z,float r,int color)
            {
                Shaft(x,y,z,r*1.402f,.701f*r,r,color,Clay,16);
                Shaft(x,y+r*1.387f,z,r*.212f,1.076f*r,1.088f*r,Tone(color,1.075f),Clay,16);
                Shaft(x,y+r*1.595f,z,.006f,.924f*r,.924f*r,0x372f26,Clay,16);
            }

            // Les deux faces partagent le profil mais gardent des normales opposées.
            // Chaque ligne de sommets sert à deux bandes du même limbe.
            void Lame(Vector3 origin,Vector3 direction,float reach,float height,float arch,
                float width,float bend,int color)
            {
                var faces=indices[(int)Display];
                var cross=Vector3.Cross(Vector3.up,direction);
                var uv=Swatch(Tone(color,.68f),Tone(color,1.21f));
                const int steps=6;
                for(int j=0;j<=steps;j++)
                {
                    float t=j/(float)steps;
                    float curve=t*t*(3-2*t);
                    float half=width*(.024f+Sin(PI*curve)*(.78f+.39f*t));
                    var center=origin+direction*(reach*t*(.58f+.42f*t))
                        +Vector3.up*(height*t+4*arch*t*(1-t))+cross*(bend*t*t);
                    var tangent=direction*(reach*(.58f+.84f*t))
                        +Vector3.up*(height+4*arch*(1-2*t))+cross*(2*bend*t);
                    var normal=Vector3.Cross(tangent,cross).normalized;
                    for(int k=-1;k<=1;k++)
                    {
                        // Une nervure claire en creux, bords légèrement relevés.
                        var p=center+cross*(k*half)+normal*(Abs(k)*half*.17f);
                        var n=(normal-cross*(k*.274f)).normalized;
                        var tint=uv+Vector2.up*((.51f*t+(k==0 ? .45f:.08f))/256);
                        Vertex(p,n,tint);
                        Vertex(p,-n,tint);
                        if(k==-1||j==0)continue;
                        int c=vertices.Count-2,b=c-2,d=c-6,a=d-2;
                        faces.Add(a);faces.Add(b);faces.Add(c);
                        faces.Add(a);faces.Add(c);faces.Add(d);
                        faces.Add(a+1);faces.Add(c+1);faces.Add(b+1);
                        faces.Add(a+1);faces.Add(d+1);faces.Add(c+1);
                    }
                }
            }

            // Pétale arrondi et creusé en cuillère. Le bord et le cœur sont
            // partagés par tout l'éventail, sans objet Unity par pétale.
            void Petale(Vector3 center,Vector3 direction,Vector3 normal,float length,float spread,float lift,int color)
            {
                var faces=indices[(int)Display];
                var uv=Swatch(Tone(color,.74f),Tone(color,1.16f));
                var tangent=Vector3.Cross(normal,direction);
                int first=vertices.Count;
                var p=center+direction*(length*.55f)+normal*(length*.065f);
                Vertex(p,normal,uv+Vector2.up*(.6f/256));
                Vertex(p,-normal,uv+Vector2.up*(.6f/256));
                const int edges=10;
                for(int j=0;j<edges;j++)
                {
                    float a=2*PI*j/edges;
                    float t=.5f+.5f*Cos(a);
                    float side=Sin(a)*(.43f+.94f*t);
                    var pos=center+direction*(length*t)+tangent*(spread*side)
                        +normal*(length*(lift*t*t+.08f*side*side));
                    var n=(normal-direction*(2*lift*t)-tangent*(side*.235f)).normalized;
                    Vertex(pos,n,uv+Vector2.up*(t/256));
                    Vertex(pos,-n,uv+Vector2.up*(t/256));
                    int k=first+2+2*j,l=first+2+2*((j+1)%edges);
                    faces.Add(first);faces.Add(k);faces.Add(l);
                    faces.Add(first+1);faces.Add(l+1);faces.Add(k+1);
                }
            }

            void Bouquet(float x,float y,float z,float r,int variation,bool bloom)
            {
                int pot=variation%3==0?os:variation%3==1?terre:sapin;
                Pot(x,y,z,r,pot);
                var root=V(x,y+r*1.61f,z);
                bool suspendu=y>1.65f, dense=variation%3==0;
                int leaf=(variation%3) switch{0=>0x4e844a,1=>0x2f7661,_=>0x699446};
                int blades=bloom?8:11;
                for(int j=0;j<blades;j++)
                {
                    float level=j/(float)(blades-1);
                    float angle=variation+j*2.4f;
                    var ray=Radial(angle);
                    float reach=r*(1.63f-.945f*level+.1f*Cos(angle*3));
                    float height=r*((bloom?1.37f:2.58f)*level+.12f+.21f*Sin(angle));
                    float arch=r*(.749f-.57f*level);
                    if(suspendu&&j<4)
                    {
                        height-=r*(1.52f-.27f*j);
                        reach+=.254f*r;
                        arch+=.956f*r;
                    }
                    float radius=r*((dense ? .475f:.328f)+.073f*Cos(angle*.68f));
                    Lame(root+ray*(r*.14f),ray,reach,height,arch,
                        radius,r*.35f*Sin(angle*4),Tone(leaf,.741f+level*.39f));
                }
                if(!bloom)return;
                int paint=(variation%5) switch{0=>0xe478ac,1=>feu,2=>0x987ed5,3=>0xffca53,_=>0xfff0bf};
                int count=dense?10:5;
                int heads=r<.175f?2:3;
                for(int i=0;i<heads;i++)
                {
                    float angle=variation*1.78f+2.0944f*i;
                    var d=Radial(angle);
                    float height=(dense?2.49f:2.03f)-i*.243f+.175f*Cos(angle);
                    var head=root+(d*(i==0 ? .279f:.968f)+Vector3.up*height)*r;
                    var elbow=Vector3.Lerp(root,head,.58f)+Radial(angle+.975f)*(.153f*r);
                    Tube(root,elbow,.042f*r,.036f*r,leaf,Clay,6,false);
                    Tube(elbow,head,.036f*r,.028f*r,leaf,Clay,6,false);
                    var normal=(d*(.39f+i*.427f)+Vector3.up).normalized;
                    var u=Vector3.Cross(normal,d).normalized;
                    var v=Vector3.Cross(normal,u);
                    float size=r*(.528f-i*.039f);
                    for(int j=0;j<count;j++)
                    {
                        float a=angle+j*(2*PI/count);
                        var dir=u*Cos(a)+v*Sin(a);
                        float reach=size*(1+.05f*Sin(a*3));
                        Petale(head,dir,normal,reach,size*(dense ? .235f:.483f),
                            .18f+.061f*Cos(a*2),Tone(paint,1+.051f*Cos(a)));
                    }
                    Oval(head+normal*(size*.071f),Vector3.one*(size*.261f),dense?0xaf581f:soleil,Display,8);
                }
            }

            // Deux linéaires différents. Outils et tuyaux à gauche, contenants à droite.
            void Rayon(int s)
            {
                float x=s*7.393f;
                Solid(x,1.13f,5.23f,.739f,2.26f,6.92f);
                B(s*7.688f,1.185f,5.23f,.082f,2.27f,6.92f,0x3d3e3f);
                for(int i=0;i<=4;i++)
                    B(s*7.652f,1.16f,1.818f+i*1.705f,.142f,2.24f,.069f,acier,Metal);
                B(x,2.271f,5.23f,.728f,.076f,6.92f,sauge,Metal);
                B(x,2.221f,5.23f,.12f,.026f,6.682f,os,Glow);
                B(x,.166f,5.23f,.728f,.211f,6.92f,pin);
                if(s<0)
                {
                    B(x,.779f,5.23f,.721f,.067f,6.92f,pin);
                    for(int i=0;i<10;i++)
                    {
                        float z=2.17f+i*.664f;
                        int c=i%3==0?sauge:i%3==1?terre:soleil;
                        B(x,.451f,z,.527f,.351f,.582f,c);
                        B(x+.268f,.497f,z,.014f,.129f,.355f,os);
                        B(x+.279f,.503f,z,.016f,.021f,.219f,sapin);
                        if(i%2==0)
                        {
                            // Tuyau enroulé sur un support cylindrique.
                            Tube(V(-7.655f,1.548f,z),V(-7.239f,1.548f,z),.124f,.124f,acier,Metal,16);
                            for(int k=0;k<3;k++)
                            {
                                var from=V(-7.49f,1.548f,z);
                                float radius=.153f+k*.048f;
                                from.z+=radius;
                                for(int n=1;n<=20;n++)
                                {
                                    float a=n*PI*.1f;
                                    var to=V(-7.49f,1.548f+Sin(a)*radius,z+Cos(a)*radius);
                                    Tube(from,to,.025f,.025f,i==4?soleil:0x37977e,Clay,6,false);
                                    from=to;
                                }
                            }
                            continue;
                        }
                        // Pelle et fourche à main avec crochets de suspension.
                        for(int k=-1;k<=1;k+=2)
                        {
                            float dz=z+k*.133f;
                            Tube(V(-7.66f,1.988f,dz),V(-7.303f,1.988f,dz),.013f,.013f,acier,Metal,6);
                            Shaft(-7.446f,1.561f,dz,.464f,.022f,.022f,pin,Clay,8);
                            Shaft(-7.446f,1.742f,dz,.291f,.04f,.041f,c,Clay,10);
                            if(k<0)
                            {
                                B(-7.446f,1.406f,dz,.044f,.326f,.174f,acier,Metal);
                                Tube(V(-7.469f,1.246f,dz),V(-7.423f,1.246f,dz),.088f,.088f,acier,Metal,14);
                            }
                            else
                            {
                                B(-7.446f,1.553f,dz,.038f,.062f,.184f,acier,Metal);
                                for(int tine=-1;tine<=1;tine++)
                                    Tube(V(-7.446f,1.548f,dz+.076f*tine),V(-7.382f,1.175f,dz+.076f*tine),.015f,.006f,acier,Metal,6);
                            }
                        }
                    }
                    return;
                }
                for(int j=0;j<3;j++)
                {
                    float y=.272f+j*.641f;
                    B(x,y-.033f,5.23f,.72f,.066f,6.92f,pin);
                    for(int i=0;i<10;i++)
                    {
                        float z=2.155f+i*.676f;
                        int c=i%4==0?sapin:i%4==1?terre:i%4==2?os:sauge;
                        if(j!=1)
                        {
                            float r=j==0 ? .226f : .172f;
                            Pot(x,y,z,r,c);
                            for(int k=1;k<=(i%3)+1;k++)
                                Shaft(x,y+r*(1.404f+.237f*k),z,.211f*r,r*1.069f,r*1.089f,
                                    Tone(c,k%2==0?1.085f:.919f),Clay,14);
                            continue;
                        }
                        // Arrosoir en zinc peint avec bec évasé et anse arquée.
                        Shaft(x,y,z,.286f,.143f,.13f,c,Metal,16);
                        Shaft(x,y+.284f,z,.009f,.1f,.1f,gris,Metal,16);
                        Tube(V(x,y+.091f,z),V(x,y+.326f,z+.281f),.059f,.024f,c,Metal,10);
                        Tube(V(x,y+.315f,z+.27f),V(x,y+.353f,z+.309f),.025f,.054f,acier,Metal,10);
                        var from=V(x,y+.228f,z-.118f);
                        for(int n=1;n<=10;n++)
                        {
                            float a=n*PI*.1f;
                            var to=V(x,y+.228f+Sin(a)*.213f,z-.118f*Cos(a));
                            Tube(from,to,.013f,.013f,c,Metal,6,false);
                            from=to;
                        }
                    }
                }
            }
        }
    }
}
