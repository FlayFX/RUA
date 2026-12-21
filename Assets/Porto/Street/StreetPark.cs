using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        const int ParkIron = 0x223436, Sandstone = 0xb9ab94, Patina = 0x38645c;
        const float Gravel = .022f;

        void CityPark()
        {
            // Two long promenades meet the axis of the apartment at x = -6.
            // The low islands leave the view to the fountain clear from the door.
            Group("Square • sable stabilisé");
            if(Rooms.IsLoft)CityTile(-23,-1,-3.35f,20.6f,Gravel,FinishType.GravelPath);
            else Stripe(-12, 8.625f, 22, 23.95f, 0x998d7a, Gravel);
            if(ArtPass.Level==0)for (int i = 0; i < 2800; ++i)
            {
                var p = V(R(-22.93f,-1.07f), Gravel+.002f, R(-3.28f,20.53f));
                var a = Radial(i*2.4f)*R(.012f,.055f);
                var b = Vector3.Cross(a,Vector3.up)*R(.36f,.98f);
                Tri(p-a,p+b,p+a,i%3 == 0 ? 0xbbae98 : 0x847663);
            }
            // A double row of granite setts frames the entrance.
            if(ArtPass.Level<2)for (int j = 0; j < 2; ++j)
                for (int i = 0; i < 55; ++i)
                    Stripe(-22.8f+i*.4f,-3.24f+j*.201f,.392f,.192f,
                        Tone(0x756e62, R(.90f,1.10f)), Gravel+.005f);

            Group("Parterres • côté rue");
            ParkLawn(-22,-13,-1.10f,2.02f);
            ParkLawn(-10,-7.42f,-1.10f,2.02f);
            ParkLawn(-4.58f,-1.63f,-1.10f,2.02f);
            ParkShrubs(-20.2f,.74f,1.15f);
            ParkShrubs(-14.45f,.22f,.86f);
            ParkShrubs(-3.17f,.9f,.93f);
            for (int i = 0; i < 5; ++i)
                Bloom(-9.59f+i*.43f,.063f,-.54f,.19f,5);
            PlaneTree(-19.17f,.14f,7.2f,.048f);
            PlaneTree(-3.02f,.04f,6.52f,.048f);

            Group("Parterres • mail des platanes");
            ParkLawn(-4.58f,-1.63f,5.98f,11.26f);
            ParkLawn(-4.58f,-1.63f,13.14f,19.67f);
            ParkLawn(-14.34f,-7.42f,12.72f,19.67f);
            ParkShrubs(-3.15f,7,.97f);
            ParkShrubs(-3.27f,15.18f,1);
            ParkShrubs(-12.97f,18.61f,1.2f);
            ParkShrubs(-8.8f,13.75f,.86f);
            PlaneTree(-3.1f,9.05f,7.2f,.048f);
            PlaneTree(-3.1f,17.75f,6.83f,.048f);
            PlaneTree(-9.01f,17.75f,8.42f,.048f);
            PlaneTree(-13.03f,14.54f,6.54f,.048f);

            Group("Parterres • côté kiosque");
            ParkLawn(-22,-15.64f,5.98f,10.01f);
            ParkLawn(-22,-15.64f,17.28f,19.67f);
            ParkShrubs(-20.53f,6.82f,.91f);
            ParkShrubs(-16.95f,8.74f,.79f);
            ParkShrubs(-17.21f,18.1f,.88f);
            PlaneTree(-20.61f,8.39f,7.43f,.048f);
            PlaneTree(-20.1f,18.43f,7.62f,.048f);

            Group("Réverbères • entrée",0,-.91f);
            Lamp(-13.13f); Lamp(-4.34f);
            Group("Réverbères • fontaine",0,6.16f);
            Lamp(-15.87f); Lamp(-7.73f);
            Group("Réverbères • roseraie",0,12.97f);
            Lamp(-8.02f); Lamp(-14.13f);
            Group("Réverbères • fond du square",0,19.25f);
            Lamp(-16.03f); Lamp(-4.12f);

            ParkBench(-16.69f,1.76f,180);
            ParkBench(-18.18f,6.25f,0);
            ParkBench(-15.53f,8.38f,-90);
            ParkBench(-4.45f,9.08f,90);
            ParkBench(-11.36f,12.86f,0);
            ParkBench(-4.45f,16.95f,90);
            ParkFountain(-11.36f,8.46f);
            ParkBandstand(-18.67f,13.63f);
        }

        void ParkLawn(float left,float right,float near,float far)
        {
            // Chamfered beds with flush stone kerbs, open to pedestrians.
            const float y = .048f, corner = .49f;
            float Span(float z) => Max(0,corner-Min(z-near,far-z));
            var corners = new[] {
                V(left+corner,y,near), V(left,y,near+corner),
                V(left,y,far-corner), V(left+corner,y,far),
                V(right-corner,y,far), V(right,y,far-corner),
                V(right,y,near+corner), V(right-corner,y,near)
            };
            for (int j = 0; j < 8; ++j)
            {
                var a = corners[j]; var b = corners[(j+1)%8];
                var outward = Vector3.Cross(b-a,Vector3.up).normalized*.09f;
                // Vertices wind clockwise viewed from above.
                Quad(a,a+outward,b+outward,b,0x807969);
                Quad(a+outward,a+outward-Vector3.up*.03f,b+outward-Vector3.up*.03f,b+outward,0x5e574c);
            }
            int bands = 2+CeilToInt((far-near-2*corner)/.56f);
            float Edge(int j) => j==0 ? near : j==bands ? far :
                Lerp(near+corner,far-corner,(j-1f)/(bands-2));
            for (int j = 0; j < bands; ++j)
            {
                float a = Edge(j), b = Edge(j+1);
                if(Rooms.IsLoft)
                {
                    var pts=new[]{V(left+Span(a),y,a),V(left+Span(b),y,b),V(right-Span(b),y,b),V(right-Span(a),y,a)};
                    foreach(var p in pts)Vertex(p,Vector3.up,new Vector2(p.x*.25f,p.z*.25f));
                    FaceIndices(FinishType.Turf);
                    continue;
                }
                Quad(V(left+Span(a),y,a),V(left+Span(b),y,b),V(right-Span(b),y,b),
                    V(right-Span(a),y,a), j%2 == 0 || ArtPass.Level>=2 ? 0x50603c : 0x53643e);
            }

            // Separate seed so grass never changes the layout of the street.
            var grass = new System.Random(RoundToInt(2317 * left + 151 * near));
            int patches = CeilToInt((right-left)*(far-near)*1.44f);
            for (int j=0; j<patches; ++j)
            {
                float z = Lerp(near+.12f,far-.12f,(float)grass.NextDouble());
                float x = Lerp(left+Span(z)+.12f,right-Span(z)-.12f,(float)grass.NextDouble());
                float h = Lerp(.041f,.104f,(float)grass.NextDouble());
                Tuft(V(x,y,z),j*1.07f,h);
            }

            int tufts = CeilToInt((right-left)*(far-near)*(ArtPass.Level==0?8:ArtPass.Level==1?.6f:0));
            for (int i = 0; i < tufts; ++i)
            {
                float z = R(near+.06f,far-.06f);
                float x = R(left+Span(z)+.07f,right-Span(z)-.07f);
                var p = V(x,y,z);
                var dir = Radial(i*2.4f);
                var side = Vector3.Cross(dir,Vector3.up);
                int green = i%3 == 0 ? 0x75814b : i%3 == 1 ? 0x394e2e : 0x63713d;
                float length = R(.035f,.115f);
                Tri(p-side*.033f,p+dir*length+Vector3.up*length,p+side*.033f,green);
                Tri(p-dir*.033f,p+side*length+Vector3.up*length*.75f,p+dir*.033f,green);
                if (i%7 != 0) continue;
                var leaf = p+Vector3.up*.008f;
                Quad(leaf-dir*.071f,leaf+side*.043f,leaf+dir*.08f,leaf-side*.032f,
                    i%2==0 ? 0xb78645 : 0x84603e);
            }
        }

        void ParkShrubs(float x,float z,float scale,float ground=.048f)
        {
            // Raised window boxes have clear space underneath. Keep the original
            // walkable beds and their obstacle dimensions exactly as before.
            if (ground>.16f)
                Solid(x,ground+.42f*scale-.08f,z,1.18f*scale,.84f*scale+.16f,1.02f*scale);
            else Solid(x,.42f*scale,z,1.46f*scale,.84f*scale,1.02f*scale);
            Plant(V(x,ground,z),scale,1,true);
            for (int i=-1;i<=1;++i)
            {
                Tuft(V(x+i*.48f*scale,ground,z-.43f*scale),i+x,.148f*scale);
                Tuft(V(x-i*.42f*scale,ground,z+.45f*scale),i+z,.165f*scale);
                if (ArtPass.Level==0)
                    Bloom(x+i*.52f*scale,ground+.039f,z-.5f*scale,.205f*scale,6);
            }
            if (ArtPass.Level==1) Bloom(x,ground+.039f,z-.48f*scale,.235f*scale,3);
        }

        void ParkBench(float x,float z,float yaw)
        {
            Group("Banc • chêne et fonte",x,z,yaw);
            Solid(0,.257f,0,1.86f,.514f,.57f);
            Solid(0,.69f,.244f,1.86f,.46f,.107f);
            if(ArtPass.Level>=4)
            {
                B(0,.481f,0,1.86f,.078f,.546f,0x93593c);
                B(0,.77f,.244f,1.86f,.292f,.076f,0x93593c);
                for(int side=-1;side<=1;side+=2)
                {
                    B(side*.716f,.24f,0,.091f,.47f,.425f,ParkIron,Metal);
                    B(side*.716f,.57f,.276f,.063f,.54f,.07f,ParkIron,Metal);
                }
                return;
            }
            for (int i=0;i<5;++i)
            {
                B(0,.495f,-.23f+.097f*i,1.88f,.047f,.084f,i%2==0 ? 0x825033 : 0x955937);
                if (i<3) B(0,.623f+i*.125f,.205f+.022f*i,1.88f,.107f,.039f,0x875238);
            }
            for (int s=-1;s<=1;s+=2)
            {
                float a = s*.716f;
                B(a,.438f,0,.066f,.072f,.55f,ParkIron,Metal);
                for (int j=-1;j<=1;j+=2)
                {
                    Tube(V(a,.03f,j*.219f),V(a,.419f,j*.149f),.046f,.032f,ParkIron,Metal,7);
                    B(a,.057f,j*.219f,.125f,.07f,.125f,ParkIron,Metal);
                }
                Tube(V(a,.394f,.208f), V(a,.949f,.315f),.038f,.03f,ParkIron,Metal,8);
                Tube(V(a,.47f,-.19f),V(a,.687f,-.232f),.027f,.024f,ParkIron,Metal,7);
                Tube(V(a,.688f,-.235f),V(a,.688f,.25f),.032f,.03f,ParkIron,Metal,8);
                for (int j=0;j<3;++j)
                    Oval(V(a,.62f+j*.125f,.183f+.022f*j), Vector3.one*.014f,Brass,Metal,6);
            }
        }

        void ParkFountain(float x,float z)
        {
            Group("Fontaine • les huit sources",x,z);
            // Clipped corners approximate the circular plinth without blocking
            // the diagonals of the promenade.
            Solid(0,.305f,0,3.98f,.61f,1.51f);
            Solid(0,.305f,0,2.98f,.61f,2.98f);
            Solid(0,.305f,0,1.51f,.61f,3.98f);
            Solid(0,1.37f,0,.69f,1.62f,.69f);

            // Four concentric courses of individually cut stone around the pool.
            Shaft(0,.0225f,0,.006f,3.52f,3.52f,0x615b53,Clay,56);
            if(ArtPass.Level>=2)
                Shaft(0,.027f,0,.006f,3.31f,3.31f,0x928878,Clay,64);
            else for (int j=0;j<4;++j)
            {
                float inner = 2.02f+.37f*j;
                int count = 34+j*5;
                for (int i=0;i<count;++i)
                {
                    float a = (i+.017f+j*.47f)*2*PI/count;
                    float b = (i+.983f+j*.47f)*2*PI/count;
                    var p = V(0,.032f,0);
                    Quad(p+Radial(a)*inner,p+Radial(b)*inner,
                        p+Radial(b)*(inner+.357f),p+Radial(a)*(inner+.357f),
                        Tone(j is 0 or 3 ? 0x7b7266 : 0xb0a795,R(.9f,1.08f)));
                }
            }
            Shaft(0,.027f,0,.126f,2.07f,2.03f,0x847d6f,Clay,48);
            Shaft(0,.153f,0,.11f,2.01f,1.93f,Sandstone,Clay,48);
            Shaft(0,.263f,0,.19f,1.93f,1.93f,0x978d7c,Clay,48);
            Shaft(0,.453f,0,.041f,1.91f,1.91f,0x38797b,Gloss,48);

            // The coping is a true annulus. The inner face remains visible
            // above the water and the little radial seams follow each joint.
            for (int i=0;i<32;++i)
            {
                var a = Radial(i*PI/16); var b = Radial((i+1)*PI/16);
                int stone = ArtPass.Level>=2 ? Sandstone : Tone(Sandstone,R(.95f,1.07f));
                Vector3 P(Vector3 d,float r,float h) => d*r + Vector3.up*h;
                Quad(P(a,1.93f,.44f),P(a,2.04f,.52f),P(b,2.04f,.52f),P(b,1.93f,.44f),0x807562);
                Quad(P(a,2.04f,.52f),P(a,2.04f,.622f),P(b,2.04f,.622f),P(b,2.04f,.52f),stone);
                Quad(P(a,2.04f,.622f),P(a,2.01f,.65f),P(b,2.01f,.65f),P(b,2.04f,.622f),Cream);
                Quad(P(a,1.77f,.65f),P(b,1.77f,.65f),P(b,2.01f,.65f),P(a,2.01f,.65f),stone);
                Quad(P(a,1.77f,.65f),P(a,1.77f,.445f),P(b,1.77f,.445f),P(b,1.77f,.65f),0x71695b);
                if(ArtPass.Level<=1) Tube(P(a,1.77f,.65f),P(a,2.015f,.65f),.005f,.005f,0x766c60,Clay,4,false);
            }
            if(ArtPass.Level>=3)
            {
                Shaft(0,.48f,0,.93f,.435f,.183f,Patina,Metal,36);
                Shaft(0,1.4f,0,.286f,.234f,.849f,Patina,Metal,40);
                Shaft(0,1.68f,0,.076f,.85f,.85f,Sandstone,Clay,40);
                Shaft(0,1.755f,0,.014f,.795f,.795f,0x559396,Gloss,40);
                if(ArtPass.Level==3)
                {
                    Shaft(0,1.763f,0,.4f,.153f,.108f,Patina,Metal,24);
                    Oval(V(0,2.215f,0),Vector3.one*.156f,Brass,Metal,20);
                }
                int jets=ArtPass.Level==3?6:4;
                for(int j=0;j<jets;j++)
                    ParkWaterJet(Radial((j+.5f)*2*PI/jets),.799f,1.76f,1.375f,.496f,.115f,.027f);
                return;
            }
            // Fluted pedestal and verdigris cups.
            Shaft(0,.485f,0,.186f,.51f,.46f,Sandstone,Clay,24);
            Shaft(0,.67f,0,.148f,.46f,.27f,0x8f8270,Clay,24);
            Shaft(0,.818f,0,.512f,.26f,.17f,Patina,Metal,24);
            Shaft(0,1.305f,0,.077f,.22f,.26f,Brass,Metal,24);
            Shaft(0,1.38f,0,.18f,.26f,.69f,Patina,Metal,32);
            Shaft(0,1.56f,0,.138f,.69f,.83f,0x4b756a,Metal,32);
            Shaft(0,1.686f,0,.06f,.85f,.85f,Brass,Metal,32);
            Shaft(0,1.746f,0,.016f,.814f,.814f,0x548c8e,Gloss,32);
            Shaft(0,1.76f,0,.319f,.148f,.092f,Patina,Metal,20);
            Shaft(0,2.078f,0,.11f,.127f,.322f,Patina,Metal,20);
            Shaft(0,2.187f,0,.039f,.337f,.337f,Brass,Metal,20);
            Shaft(0,2.226f,0,.015f,.31f,.31f,0x578e8b,Gloss,20);
            Oval(V(0,2.27f,0),V(.112f,.142f,.112f),Patina,Metal,12);
            for (int i=0;i<8;++i)
            {
                var d = Radial((i+.5f)*PI/4);
                Tube(d*.26f+Vector3.up*.81f,d*.18f+Vector3.up*1.32f,.029f,.019f,Brass,Metal,7);
                Tube(d*.29f+Vector3.up*1.415f,d*.72f+Vector3.up*1.611f,.036f,.028f,0x5d9183,Metal,7);
                Oval(d*.825f+Vector3.up*1.695f,Vector3.one*.064f,Brass,Metal,8);
                ParkWaterJet(d,.816f,1.732f,1.403f,.496f,.096f,.022f);
                if (i%2==0) ParkWaterJet(d,.27f,2.237f,.605f,1.766f,.058f,.016f);
            }
            for (int i=0;i<5;++i)
                ParkWaterJet(Radial(i*.4f*PI),.02f,2.383f,.24f,2.245f,.43f,.018f);

            if(ArtPass.Level==0)for (int i=0;i<115;++i)
            {
                var p = Radial(R(0,2*PI))*R(.58f,1.65f) + Vector3.up*.497f;
                var w = Vector3.right*R(.019f,.087f);
                var d = Vector3.forward*R(.008f,.024f);
                Quad(p-w,p+d,p+w,p-d,i%3==0 ? 0x8abcd0 : 0x296568,Gloss);
            }
        }

        void ParkWaterJet(Vector3 direction,float from,float height,float to,float level,float rise,float size)
        {
            // Horizontal velocity is constant. The square roots set the apex
            // above the lip and put the impact at the exact height of the pool.
            float span = Sqrt(rise)+Sqrt(height+rise-level);
            Vector3 Point(float t)
            {
                float v = Sqrt(rise)-span*t;
                return direction*Lerp(from,to,t)+Vector3.up*(height+rise-v*v);
            }
            var last = Point(0);
            for (int j=1;j<=10;++j)
            {
                var next = Point(j*.1f);
                Tube(last,next,size*(1.06f-.047f*j),size*(1-.047f*j),
                    j%3==0 ? 0xb7e4db : 0x7dbcbf,Gloss,6,false);
                last = next;
            }
            Oval(last,V(3.1f,1.8f,3.1f)*size,0xb4d7cf,Gloss,8);
            if (level>1||ArtPass.Level>0) return;
            for (int j=0;j<2;++j)
            {
                float r = .105f+j*.089f;
                for (int k=0;k<13;++k)
                {
                    if ((k+j)%5==0) continue;
                    var a = Radial(k*2*PI/13);
                    var b = Radial((k+1)*2*PI/13);
                    Quad(last+a*r,last+b*r,last+b*(r+.018f),last+a*(r+.018f),
                        j==0 ? 0xaddbd2 : 0x639999,Gloss);
                }
            }
        }

        void ParkBandstand(float x,float z)
        {
            Group("Kiosque à musique • zinc et fonte",x,z);
            const int zinc = 0x355455;
            // Low stage, open towards the fountain and the street.
            Solid(0,.043f,0,4.46f,.086f,2.04f);
            Solid(0,.043f,0,3.32f,.086f,3.32f);
            Solid(0,.043f,0,2.04f,.086f,4.46f);
            Solid(0,3.35f,0,4.56f,.31f,4.56f);
            Shaft(0,3.067f,0,.212f,.223f,.339f,ParkIron,Metal,12);
            Shaft(0,2.795f,0,.292f,.036f,.036f,Brass,Metal,8);
            Oval(V(0,2.671f,0),V(.231f,.219f,.231f),Warm,Glow,12);
            Shaft(0,2.434f,0,.064f,.072f,.112f,Brass,Metal,12);
            owner.Lights.Lantern(group.TransformPoint(V(0,2.58f,0)));

            for (int i=0;i<8;++i)
            {
                var a = Radial((i+.5f)*PI/4);
                var b = Radial((i+1.5f)*PI/4);
                Vector3 A(float r,float y) => a*r+Vector3.up*y;
                Vector3 Bp(float r,float y) => b*r+Vector3.up*y;
                Quad(A(2.43f,.02f),A(2.43f,.086f),Bp(2.43f,.086f),Bp(2.43f,.02f),Sandstone);
                Tri(Vector3.up*.086f,Bp(2.43f,.086f),A(2.43f,.086f),i%2==0 ? 0x96765a : 0x866749);
                Quad(A(2.27f,.09f),Bp(2.27f,.09f),Bp(2.41f,.09f),A(2.41f,.09f),Cream);
                var p = a*2.164f;
                Solid(p.x,1.61f,p.z,.224f,3.22f,.224f);
                Shaft(p.x,.084f,p.z,.195f,.166f,.152f,ParkIron,Metal,8);
                Shaft(p.x,.279f,p.z,.52f,.113f,.094f,Patina,Metal,8);
                Shaft(p.x,.798f,p.z,.07f,.117f,.092f,Brass,Metal,8);
                Shaft(p.x,.868f,p.z,2.103f,.07f,.057f,ParkIron,Metal,10);
                Shaft(p.x,2.881f,p.z,.082f,.088f,.109f,Brass,Metal,8);
                Shaft(p.x,2.96f,p.z,.187f,.098f,.175f,Patina,Metal,8);
                Vector3 Span(float t,float h) => Vector3.Lerp(a,b,t)*2.164f+Vector3.up*h;
                // The west and north bays have cross-braced cast iron balustrades.
                if (i is 1 or 3)
                {
                    var mid = Span(.5f,.52f);
                    Solid(mid.x,mid.y,mid.z,i==1?1.67f:.08f,.92f,i==1?.08f:1.67f);
                    Tube(Span(0,.25f),Span(1,.25f),.035f,.035f,ParkIron,Metal,7);
                    Tube(Span(0,.98f),Span(1,.98f),.047f,.047f,Patina,Metal,8);
                    for (int j=0;j<3;++j)
                    {
                        float t = j/3f, u = (j+1)/3f;
                        Tube(Span(t,.25f),Span(u,.98f),.017f,.017f,ParkIron,Metal,5);
                        Tube(Span(t,.98f),Span(u,.25f),.017f,.017f,ParkIron,Metal,5);
                        Oval(Span((t+u)/2,.615f),Vector3.one*.061f,Brass,Metal,8);
                    }
                }
                // The brackets of each arch spring from the capitals.
                Vector3 Arch(float t) => Span(.5f-.5f*Cos(PI*t),2.36f+.673f*Sin(PI*t));
                if(ArtPass.Level<3)for (int j=0;j<12;++j)
                {
                    var u = Arch(j/12f); var v = Arch((j+1)/12f);
                    Tube(u,v,.031f,.031f,Patina,Metal,6,false);
                    if (j%2==1)
                        Tube(u,V(u.x,3.14f,u.z),.013f,.013f,ParkIron,Metal,5,false);
                }
                if(ArtPass.Level<3)Oval(Span(.5f,2.963f),Vector3.one*.073f,Brass,Metal,8);
                // Wood soffits. Each ridge of the folded zinc roof has its own seam.
                Tri(Vector3.up*3.156f,A(2.73f,3.156f),Bp(2.73f,3.156f),0x8b6748);
                Tube(Vector3.up*3.124f,A(2.708f,3.124f),.056f,.052f,ParkIron,Metal,7);
                Quad(A(2.74f,3.132f),A(2.74f,3.32f),Bp(2.74f,3.32f),Bp(2.74f,3.132f),ParkIron,Metal);
                Tube(A(2.74f,3.28f),Bp(2.74f,3.28f),.031f,.031f,Brass,Metal,8);
                Quad(A(2.78f,3.32f),A(1.64f,3.64f),Bp(1.64f,3.64f),Bp(2.78f,3.32f),zinc,Metal);
                Quad(A(1.64f,3.64f),A(.405f,4.36f),Bp(.405f,4.36f),Bp(1.64f,3.64f),0x3a5c5d,Metal);
                Tube(A(2.78f,3.32f),A(1.64f,3.653f),.044f,.039f,Patina,Metal,7);
                Tube(A(1.64f,3.653f),A(.405f,4.365f),.039f,.029f,Patina,Metal,7);
                if(ArtPass.Level<4)for (int j=0;j<6;++j)
                {
                    Vector3 Cord(float t) => Vector3.Lerp(a,b,t)*2.64f
                        +Vector3.up*(3.136f-.279f*Sin(t*PI));
                    var q = Cord(j/6f);
                    Tube(q,Cord((j+1)/6f),.008f,.008f,ParkIron,Clay,4,false);
                    if (j%2==0) continue;
                    Oval(q-Vector3.up*.049f,V(.042f,.056f,.042f),0xffc478,Glow,8);
                }
            }
            Shaft(0,4.34f,0,.124f,.468f,.428f,ParkIron,Metal,16);
            Shaft(0,4.464f,0,.373f,.438f,.069f,Patina,Metal,16);
            Oval(V(0,4.857f,0),Vector3.one*.103f,Brass,Metal,12);
            Shaft(0,4.859f,0,.464f,.042f,.004f,Brass,Metal,10);
        }
    }
}
