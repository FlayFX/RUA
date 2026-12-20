using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Local -Z faces the park. On the west bank local X increases with world Z.
        void QuarterWings()
        {
            WingBlock();
            WingCottage(19.425f, 5.67f, 0x947465, 0x364a4c, -1);
            WingCottage(23.475f, 3.18f, 0x8c8a70, 0x6c342d, 1);
            WingResidence();
            WingMarketGable();
        }

        void WingBlock()
        {
            int level=ArtPass.Level;
            const int concrete = 0x7e7b72, dark = 0x404548, rail = 0x3b4245;
            const float width = 10.76f, h = 15.34f;
            Group("Résidence des Forges · cage B", -29.2f, 12.02f, -90);
            B(0, h/2, 4.25f, width, h, 8.5f, concrete);
            Solid(0, h/2, 4.25f, width, h, 8.5f);
            B(0, .264f, -.061f, width, .528f, .135f, dark);
            B(0, h+.18f, 4.11f, width, .36f, 8.78f, dark);
            B(0, h+.392f, 4.08f, width, .076f, 8.82f, 0x92918c, Metal);
            B(0, h+1.08f, 1.98f, 2.64f, 1.8f, 3.83f, 0x696458);
            B(0, h+2.03f, 1.95f, 2.91f, .126f, 4.21f, dark);
            if (level<2)
                for (int j=0; j<7; j++) B(0, h+.93f+j*.092f, .021f, 1.54f, .062f, .13f, Iron, Metal);
            WingAerial(-.87f, h+2.09f, 1.1f);
            WingAerial(4.32f, h+.43f, 2.25f);

            // Ribbed concrete stairwell, half-level glazing and recessed entrance panel.
            B(0, 8.99f, -.202f, 2.23f, 12.88f, .46f, 0x623e34);
            for (int j=0; j<4; j++)
            {
                float y = 3.03f+j*3.06f;
                B(0, y+1.21f, -.438f, 1.69f, 1.88f, .049f, j%3==0 ? 0x956748 : 0x2e3839, j%3==0 ? Apartment : Gloss);
                if (level>=2) continue;
                for (int k=-3; k<=3; ++k)
                    B(.232f*k, y+1.21f, -.505f, .056f, 1.9f, .126f, 0x908579);
                B(0, y+1.24f, -.508f, 1.76f, .069f, .134f, dark);
            }
            for (int side=-1; side<=1; side+=2)
            {
                B(side*1.168f, 7.68f, -.278f, .182f, 15.36f, .612f, 0x858479);
                if (level<2) Shaft(side*5.22f, .06f, -.174f, 15.45f, .062f, .062f, rail, Metal, 8);
                for (int j=0; j<5; ++j)
                {
                    float y = 3.08f + j*3.06f;
                    if (level<3) B(3.32f*side, y-.098f, -.053f, 4.12f, .19f, .147f, 0xa49c8e);
                    if (level<2)
                    {
                        B(3.32f*side, y-.241f, -.057f, 4.12f, .091f, .124f, 0x5b564d);
                        Shaft(side*5.22f, y-.15f, -.174f, .074f, .087f, .087f, 0x704132, Metal, 8);
                    }
                    if (j==4) break;
                    float x = side*3.123f;
                    bool loggia = level<3 ? side<0 || j%2==0 : level==3 && side<0;
                    Window(x, y+(loggia?.22f:.88f), 3.03f, loggia?2.23f:1.56f, Style.Modern, Ink);
                    if (level>=2)
                    {
                        if (loggia)
                        {
                            B(x,y+.038f,-.529f,3.66f,.181f,1.136f,0x757975);
                            B(x,y+.576f,-1.03f,3.62f,.91f,.133f,dark);
                            for (int k=-1; k<=1; k+=2)
                                B(x+k*1.753f,y+.576f,-.514f,.108f,.91f,1.04f,dark);
                        }
                        continue;
                    }
                    if (!loggia)
                    {
                        B(x, y+.786f, -.136f, 3.26f, .09f, .34f, dark);
                        continue;
                    }
                    B(x, y+.038f, -.529f, 3.66f, .181f, 1.136f, 0x9e9a8d);
                    B(x, y-.061f, -.545f, 3.54f, .027f, 1.08f, 0x494845);
                    B(x, y+.546f, -1.03f, 3.62f, .84f, .133f, j%2==0 ? 0x685247 : 0x405354);
                    B(x, y+1.14f, -1.042f, 3.72f, .048f, .068f, rail, Metal);
                    for (int k=-3; k<=3; ++k)
                        B(x+k*.593f, y+.64f, -1.105f, .042f, 1.044f, .042f, rail, Metal);
                    for (int k=-1; k<=1; k+=2)
                        B(x+k*1.785f, y+.627f, -.514f, .105f, 1.005f, 1.04f, 0x8e897a);
                    if (level==0 && (j==0 && side<0 || j==2 && side>0))
                    {
                        // Laundry hung from a line behind the parapet.
                        Tube(V(x-1.77f, y+1.69f, -.82f), V(x+1.77f, y+1.69f, -.82f), .012f, .012f, Ink, Metal, 5);
                        for (int k=-1; k<=1; ++k)
                        {
                            float px = x+k*.814f;
                            B(px, y+1.3f, -.82f, .65f, .794f, .023f, k==0 ? 0x783d35 : 0x978d81);
                            B(px, y+1.56f, -.837f, .65f, .044f, .013f, k==0 ? 0xb69373 : 0x565e6b);
                            for (int p=-1; p<=1; p+=2)
                                B(px+p*.233f, y+1.668f, -.844f, .032f, .094f, .045f, 0xad8457);
                        }
                    }
                    if (level==0 && j==3 && side<0)
                    {
                        Tube(V(x, y+.87f, -.63f), V(x, y+1.48f, -.866f), .036f, .036f, Iron, Metal);
                        Tube(V(x, y+1.48f, -.866f), V(x, y+1.516f, -.935f), .174f, .394f, 0xbab5a9, Metal, 20);
                    }
                }
            }

            // Buzzers and letter boxes under the rain hood.
            B(0, 1.29f, -.079f, 2.08f, 2.58f, .194f, Ink, Metal);
            B(0, 2.68f, -.517f, 2.74f, .18f, 1.158f, 0x8a8272);
            B(0, 2.582f, -.622f, 1.17f, .046f, .112f, 0xffd297, Glow);
            for (int k=-1; k<=1; k+=2)
            {
                B(k*.491f, 1.42f, -.185f, .869f, 1.889f, .046f, 0x333e42, Gloss);
                B(k*.491f, 1.35f, -.22f, .898f, .172f, .043f, 0x8e7256, Metal);
                B(k*.108f, 1.12f, -.247f, .042f, .534f, .064f, 0xada493, Metal);
            }
            B(1.365f, 1.394f, -.136f, .19f, .472f, .276f, dark);
            for (int k=0; k<5; k++) B(1.365f, 1.25f+k*.055f, -.282f, .13f, .022f, .02f, Cream);
            Window(3.35f, .878f, 2.49f, 1.52f, Style.Modern, Ink);
            if (level<2)
                for (int k=-5; k<=5; k++) B(3.35f+k*.233f, 1.66f, -.243f, .028f, 1.692f, .034f, rail, Metal);
            B(-3.3f, 2.36f, -.067f, 3.413f, .42f, .148f, dark);
            for (int k=0; k<4; ++k) B(-3.3f, 2.21f+k*.096f, -.147f, 3.306f, .042f, .057f, 0x737777, Metal);
            WingPaint(-3.21f, 1.18f, -.035f, 1f);
            WingDamp(-5.09f, 5.08f, 2.854f, -.018f, 0x68665d);
            Solid(0, 1.29f, -.227f, 2.54f, 2.58f, .455f);

            // The end wall is the first view from the avenue. Keep it inside the lot.
            Group("Pignon des Forges", -33.45f, 6.64f);
            B(-2.66f, 7.675f, -.053f, 2.24f, 15.35f, .114f, 0x525a57);
            for (int j=0; j<5; ++j)
            {
                float y = j*3.06f;
                if (level<3) B(.18f, y+2.977f, -.054f, 8.05f, .13f, .126f, 0x9c9487);
                if (j>0) Window(-2.66f, y+.91f, 1.367f, 1.52f, Style.Modern, Ink);
                Window(2.14f, y+.91f, 2.449f, 1.52f, Style.Modern, Ink);
            }
            WingPaint(-2.54f, 1.2f, -.124f, .71f);
            WingDamp(-1.51f, 4.19f, 2.9f, -.011f, 0x67655d);
        }

        void WingAerial(float x, float y, float z)
        {
            if (ArtPass.Level>=2) return;
            Shaft(x, y, z, 2.12f, .024f, .019f, Iron, Metal, 6);
            Tube(V(x-.78f, y+1.85f, z), V(x+.78f, y+1.85f, z), .025f, .025f, Iron, Metal, 6);
            for (int i=-3; i<=3; ++i)
                Tube(V(x+.231f*i, y+1.85f, z-.34f), V(x+.231f*i, y+1.85f, z+.34f), .014f, .014f, Iron, Metal, 5);
        }

        void WingDamp(float left, float right, float y, float z, int tint)
        {
            if (ArtPass.Level>0) return;
            for (int i=0; i<(right-left)*4; ++i)
            {
                float x = R(left+.085f, right-.085f), len = R(.089f, .758f), w = R(.012f, .076f);
                float depth = z-i*.00011f;
                Quad(V(x-w*.27f,y-len,depth), V(x-w,y,depth), V(x+w,y,depth), V(x+w*.31f,y-len,depth),
                    tint, Clay, Tone(tint,.68f));
            }
        }

        void WingPaint(float x, float y, float z, float size)
        {
            if (ArtPass.Level>=2) return;
            // Two passes of spray paint, overspray and drips. No floating text objects.
            Vector3 Point(float u, float v, int pass) => V(x+u*size, y+(v+u*.075f)*size, z-pass*.005f);
            void Stroke(float u, float v, float a, float b, int pass)
            {
                var p = Point(u,v,pass);
                var q = Point(a,b,pass);
                var edge = Vector3.Cross(Vector3.forward,q-p).normalized * (size*(pass==0?.093f:.044f));
                Quad(p-edge, p+edge, q+edge, q-edge, pass==0 ? 0x29363c : 0xd09067);
            }
            for (int j=0; j<2; j++)
            {
                Stroke(-1.42f,-.37f,-.91f,.52f,j);
                Stroke(-.91f,.52f,-.75f,-.39f,j);
                Stroke(-1.4f,-.08f,-.45f,.01f,j);
                Stroke(-.57f,.485f,-.19f,-.379f,j);
                Stroke(-.19f,-.379f,.257f,.501f,j);
                Stroke(.141f,-.31f,.762f,.48f,j);
                Stroke(.762f,.48f,.695f,-.312f,j);
                Stroke(.695f,-.312f,1.358f,.407f,j);
                Stroke(-1.17f,-.554f,1.41f,-.383f,j);
            }
            for (int j=0; j<17; ++j)
            {
                float u = R(-.89f,1.26f), v = -.47f+.068f*u;
                Tri(Point(u,v,2),Point(u+.019f,v,2),Point(u,v-R(.071f,.304f),2),0xc68762);
            }
        }

        void WingCottage(float center, float h, int wall, int timber, int hand)
        {
            const float w = 4.05f;
            Group(hand<0 ? "Petite cour des Forges" : "Maison du contremaître", -29.56f, center, -90);
            B(0, h/2, 3.94f, w, h, 7.88f, wall);
            Solid(0, h/2, 3.94f, w, h, 7.88f);
            B(0, .208f, -.665f, w, .416f, 1.33f, 0x58544d);
            B(0, .425f, -.693f, w, .064f, 1.397f, 0x988574);
            Solid(0, .228f, -.69f, w, .456f, 1.38f);
            B(0, .62f, -.042f, w, .337f, .1f, 0x66605a);
            float door = hand*1.103f;
            B(door, 1.584f, -.058f, 1.231f, 2.262f, .136f, 0xb8ac92);
            B(door, 1.522f, -.144f, 1.019f, 2.132f, .077f, timber);
            B(door, 2.028f, -.192f, .797f, .823f, .026f, 0x303e45, Gloss);
            for (int i=-1; i<=1; ++i)
            {
                B(door+.2f*i, 2.028f, -.217f, .034f, .84f, .032f, timber);
                B(door+.281f*i, .988f, -.195f, .197f, .796f, .036f, Tone(timber,.7f));
            }
            Oval(V(door-.386f, 1.446f, -.234f), Vector3.one*.062f, Brass, Metal, 8);
            Window(-hand*.774f, 1.117f, 1.264f, 1.381f, Style.Stucco, timber);
            if (h>4)
            {
                B(0, 2.876f, -.074f, w, .117f, .179f, 0xaa9384);
                Window(0, 3.597f, 1.58f, 1.443f, Style.Stucco, timber);
            }
            B(0, .655f, -1.296f, w, .466f, .187f, 0x71635b);
            B(0, .911f, -1.296f, w, .052f, .232f, 0xaaa08f);
            WingFence(0, .899f, -1.297f, 3.86f, 0x3a403d);
            Solid(0, 1.118f, -1.303f, w, 1.4f, .18f);
            if (ArtPass.Level<2) Basket(-hand*.881f, 1.58f, -1.278f, 1.01f);
            if (ArtPass.Level<3) Shaft(1.865f, .421f, -.169f, h-.307f, .061f, .061f, 0x67594f, Metal, 8);
            WingDamp(-1.81f, 1.78f, h-.13f, -.018f, Tone(wall,.885f));

            // Slate and clay village roofs. A short gutter takes the water to the downpipe.
            float peak = h+1.651f;
            const float r = w/2;
            int roof = hand<0 ? 0x573a30 : 0x874a38;
            for (int side=-1; side<=1; side+=2)
            {
                float edge = 3.86f+side*4.21f;
                Quad(V(side*r,h,edge), V(side*r,peak,3.86f), V(-side*r,peak,3.86f), V(-side*r,h,edge),roof);
                Tri(V(side*r,h,3.86f-side*4.21f), V(side*r,peak,3.86f), V(side*r,h,3.86f+side*4.21f),wall);
                for(int i=1; i<15 && ArtPass.Level==0; ++i)
                    B(0,Lerp(h,peak,i/15f),Lerp(edge,3.86f,i/15f),w,.053f,.063f,Tone(roof,1.15f));
            }
            Tube(V(-r,h,-.349f), V(r,h,-.349f), .088f,.088f, Iron, Metal, 10);
            Tube(V(-r,peak,3.86f), V(r,peak,3.86f), .117f,.117f, roof);
            B(1.155f,peak,2.643f,.58f,1.437f,.681f,0x855040);
            B(1.155f,peak+.754f,2.643f,.67f,.098f,.763f,0x4f4847);
            Shaft(1.155f,peak+.781f,2.643f,.374f,.181f,.152f,0x79402d);
            if (h>4) WingAerial(-1.31f,peak-.02f,3.86f);
        }

        void WingFence(float x,float y,float z,float w,int paint)
        {
            if (ArtPass.Level<2)
            {
                Rail(x,y,z,w,paint);
                return;
            }
            if (ArtPass.Level>=5)
            {
                B(x,y+.477f,z,w,.954f,.101f,paint);
                return;
            }
            int count=ArtPass.Level==2 ? 13 : 8;
            B(x,y+.931f,z,w,.096f,.101f,paint);
            for(int i=0;i<=count;i++) B(x+w*(i/(float)count-.5f),y+.46f,z,.077f,.923f,.077f,paint);
        }

        void WingResidence()
        {
            int level=ArtPass.Level;
            const float w = 11.6f, h = 10.81f;
            const int ashlar = 0xab9f8b, pale = 0xd4c4a9, zinc = 0x343c46, gate = 0x222a31;
            Group("Hôtel particulier du square", 2.58f, 19.875f, 90);
            B(0, h/2, 4.18f, w, h, 8.36f, ashlar);
            Solid(0, h/2, 4.18f, w, h, 8.36f);
            B(0, .12f, -.758f, w, .241f, 1.519f, 0x796e65);
            Solid(0, .12f, -.758f, w, .241f, 1.519f);
            // Alternating stone courses cut around a taller central entrance.
            for (int j=0; j<25 && level==0; ++j)
            {
                const float step = 1.279f;
                for (float x=-w/2-(j%2)*step*.5f; x<w/2-.023f; x+=step)
                {
                    float a = Max(x,-w/2), b = Min(x+step,w/2);
                    int stone = (RoundToInt(x*3)+j)%4==0 ? 0xb8aa95 : 0xbeb29e;
                    B((a+b)*.5f, .216f+j*.432f, -.008f, b-a-.012f, .418f, .022f, stone);
                }
            }
            for (int side=-1; side<=1; side+=2)
            {
                for (int j=0; j<25 && level<2; ++j)
                {
                    float span = j%2==0 ? .59f : .451f;
                    B(side*(w-span)*.5f, .216f+j*.432f, -.067f, span, .413f, .143f, pale);
                }
                if (level<2) Shaft(side*5.103f,.131f,-.137f,h-.094f,.057f,.062f,0x716e62,Metal,8);
                for (int j=0; j<6 && level<2; ++j)
                    Shaft(side*5.103f,.686f+j*1.779f,-.137f,.053f,.081f,.081f,gate,Metal,8);
                for (int k=1; k<=2; ++k)
                {
                    if (level>=4 && k==2) continue;
                    float x = side*(level>=4 ? 3.554f : k*2.102f);
                    Window(x, .814f, level>=4 ? 1.782f : 1.177f, 2.128f, Style.Mansard, gate);
                    if (level>=2) continue;
                    B(x, 3.03f, -.095f, 1.437f, .16f, .218f, pale);
                    B(x, 3.057f, -.151f, .256f, .311f, .222f, 0xcfbc97);
                }
            }
            for (int floor=1; floor<=2; ++floor)
            {
                float y = 3.61f*floor;
                if (level<4) B(0, y-.119f, -.12f, w, .256f, .283f, pale);
                if (level<2) B(0, y-.271f, -.153f, w, .072f, .361f, 0x938778);
                for (int k=-2; k<=2; ++k)
                {
                    if (level>=4 && Abs(k)==2) continue;
                    float x = k*(level>=4?3.554f:2.102f);
                    bool balcony = level<2 ? floor==1 || k==0 : level<4 && k==0 && floor==1;
                    Window(x, y+(balcony?.272f:.53f), level>=4 ? 1.782f : 1.226f, balcony?2.358f:2.1f, Style.Mansard, gate);
                    if (level>=2)
                    {
                        if (balcony)
                        {
                            B(x,y+.11f,-.423f,2.636f,.192f,1.057f,pale);
                            WingFence(x,y+.195f,-.89f,2.456f,gate);
                            for (int s=-1; s<=1; s+=2) B(x+s*1.226f,y+1.126f,-.482f,.074f,.096f,.843f,gate);
                        }
                        continue;
                    }
                    B(x, y+2.767f, -.168f, 1.594f, .147f, .334f, pale);
                    B(x, y+2.854f, -.146f, 1.73f, .05f, .383f, 0xc7b497);
                    if (!balcony) continue;
                    bool broad = k==0;
                    float span = broad ? 2.274f : 1.654f;
                    float edge = broad ? -.991f : -.703f;
                    B(x,y+.105f,edge/2,span+.156f,.158f,-edge+.21f,pale);
                    Rail(x,y+.18f,edge,span,gate);
                    for (int s=-1; s<=1; s+=2)
                    {
                        float end = x+s*span*.5f;
                        B(end, y+1.117f, edge*.5f, .056f, .062f, -edge, gate, Metal);
                        B(end, y+.31f, edge*.5f, .039f, .041f, -edge, gate, Metal);
                        B(end, y+.663f, edge*.49f, .034f, .947f, .034f, gate, Metal);
                        Tube(V(x+s*.5f,y-.445f,-.08f), V(x+s*.5f,y+.048f,edge+.076f),
                            .093f,.147f,0xb3a38c,Clay,8);
                    }
                    for (int j=-1; j<=1; ++j)
                        WingRosette(x+j*.438f, y+.72f, edge-.044f, .171f);
                    if (k==-2 || k==1) Basket(x,y+.941f,edge-.054f,1.08f);
                }
            }
            WingPortal();
            // Overhanging dentilled cornice under the mansard.
            for (int i=-20; i<=20 && level==0; ++i)
                B(i*.276f, h-.36f, -.183f, .116f, .24f, .32f, pale);
            if (level<2) B(0,h-.205f,-.121f,w,.177f,.429f,pale);
            if (level<2) B(0,h-.073f,-.157f,w,.11f,.638f,0x958878);
            B(0,h+.012f,-.154f,w,.103f,.768f,pale);
            float ridge = h+2.89f;
            const float l = -w/2, r=w/2;
            Quad(V(l,h,-.452f),V(l,ridge,1.326f),V(r,ridge,1.326f),V(r,h,-.452f),zinc,Metal,0x515663);
            B(0, h+1.39f, 4.796f, w, 2.98f, 7.1f, zinc);
            for (int side=-1; side<=1; side+=2)
                Tri(V(side*r,h,.444f-side*.896f),V(side*r,ridge,1.34f),V(side*r,h,.444f+side*.896f),zinc,Metal);
            for (int i=-13; i<=13 && level==0; i++)
                Tube(V(i*.433f,h,-.461f), V(i*.433f,ridge,1.318f), .024f,.024f,0x666d73,Metal,5);
            B(0,ridge,1.332f,w,.154f,.137f,0x727778, Metal);
            for (int k=-2; k<=2; ++k)
            {
                if (level>=4 || level>=2 && Abs(k)==1) continue;
                float x = k*2.102f;
                B(x,h+.91f,.395f,1.121f,1.682f,1.332f,0xb1a58f);
                B(x,h+.887f,-.287f,.814f,1.227f,.076f,0x253445,Gloss);
                if (level>=2)
                {
                    B(x,h+1.732f,.221f,1.348f,.151f,1.283f,zinc);
                    continue;
                }
                B(x,h+.887f,-.338f,.043f,1.238f,.046f,pale);
                B(x,h+1.14f,-.343f,.827f,.043f,.047f,pale);
                B(x,h+1.732f,.221f,1.348f,.122f,1.283f,0x777876,Metal);
                Tri(V(x-.672f,h+1.785f,-.42f), V(x,h+2.203f,-.42f), V(x+.672f,h+1.785f,-.42f), pale);
                for(int side=-1; side<=1; side+=2)
                {
                    float end = x+.726f*side;
                    Quad(V(x,h+2.23f,.275f-side*.735f), V(x,h+2.23f,.275f+side*.735f), V(end,h+1.802f,.275f+side*.735f),V(end,h+1.802f,.275f-side*.735f),zinc,Metal);
                    Tube(V(x,h+2.238f,-.457f),V(end,h+1.802f,-.457f),.044f,.044f,0x8a8d88,Metal,6);
                }
            }
            for (int k=-1; k<=1; k+=2)
            {
                B(k*4.764f,ridge+.307f,2.737f,.819f,1.451f,1.186f,0x854637);
                B(k*4.764f,ridge+1.046f,2.737f,.937f,.142f,1.256f,pale);
                for(int j=-1; j<=1 && level<2; ++j)
                    Shaft(k*4.764f,ridge+1.084f,2.737f+j*.329f,.384f,.129f,.111f,0x673729);
            }
        }

        void WingRosette(float x,float y,float z,float radius)
        {
            if (ArtPass.Level>0) return;
            Vector3 P(int i) => V(x+radius*Cos(i*PI/6), y+radius*Sin(i*PI/6), z);
            for (int i=0; i<12; ++i)
                Tube(P(i), P(i+1), .014f, .014f, 0x252a2d, Metal, 5, false);
            Oval(V(x,y,z), V(.039f,.056f,.032f), Brass, Metal, 8);
        }

        void WingPortal()
        {
            int level=ArtPass.Level;
            const int frame = 0x272b2e, stone = 0xc8bca4, panel = 0x512f26;
            B(0,1.462f,-.082f,1.838f,2.476f,.157f,frame);
            Vector3 Arch(int i,float r) => V(r*Cos(i*PI/20),2.641f+r*Sin(i*PI/20),-.182f);
            for (int i=0; i<20; ++i)
            {
                Tri(V(0,2.628f,-.182f),Arch(i+1,.851f),Arch(i,.851f),0x6d5540,Apartment);
                Tube(Arch(i,.899f),Arch(i+1,.899f),.084f,.084f,stone,Clay,8,false);
                if (level<2 && i%3==1) Tube(V(0,2.64f,-.211f),Arch(i,.85f),.018f,.018f,frame,Metal,5);
            }
            B(0,2.658f,-.212f,1.734f,.096f,.086f,frame,Metal);
            for (int side=-1; side<=1; side+=2)
            {
                float x = side*.421f;
                B(x,1.42f,-.176f,.817f,2.37f,.127f,panel);
                for (int k=0; k<3 && level<2; ++k)
                {
                    B(x,.699f+k*.754f,-.246f,.613f,.627f,.058f,0x804a35);
                    B(x,.699f+k*.754f,-.284f,.498f,.518f,.041f,panel);
                }
                Oval(V(side*.156f,1.406f,-.344f),Vector3.one*.066f,Brass,Metal,10);
                Shaft(side*1.044f,.122f,-.254f,2.788f,.161f,.136f,stone);
                B(side*1.044f,2.921f,-.225f,.417f,.153f,.466f,stone);
                B(side*1.044f,.416f,-.225f,.417f,.35f,.466f,stone);
                // Gate posts, fine wrought iron and paired octagonal lanterns.
                foreach (float offset in new[]{1.286f,5.57f})
                {
                    B(side*offset,.941f,-1.238f,.369f,1.882f,.381f,stone);
                    Solid(side*offset,.941f,-1.238f,.369f,1.882f,.381f);
                    if (level>=2)
                    {
                        if (level<4 && offset<2) B(side*offset,2.046f,-1.238f,.229f,.354f,.229f,0xe2af72,Glow);
                        continue;
                    }
                    B(side*offset,1.896f,-1.238f,.451f,.143f,.479f,0x867d70);
                    Shaft(side*offset,1.968f,-1.238f,.155f,.128f,.064f,frame,Metal,8);
                    Shaft(side*offset,2.111f,-1.238f,.318f,.127f,.178f,0xffc378,Glow,8);
                    Shaft(side*offset,2.425f,-1.238f,.185f,.212f,.029f,frame,Metal,8);
                    Oval(V(side*offset,2.634f,-1.238f),Vector3.one*.047f,Brass,Metal,8);
                }
                // Return the fence to the house so neither end opens behind the locked gate.
                B(side*5.57f,.394f,-.552f,.23f,.508f,1.097f,0x887d70);
                Solid(side*5.57f,.887f,-.552f,.23f,1.774f,1.108f);
                B(side*5.57f,1.608f,-.552f,.077f,.069f,1.109f,frame,Metal);
                for (int i=1; i<8; ++i)
                    B(side*5.57f,1.121f,-i*.133f,.034f,.977f,.034f,frame,Metal);
                float center=side*3.395f;
                B(center,.376f,-1.238f,3.94f,.511f,.264f,0x887d70);
                B(center,.636f,-1.238f,3.967f,.086f,.345f,stone);
                Solid(center,.886f,-1.238f,3.94f,1.773f,.264f);
                WingFence(center,.666f,-1.238f,3.963f,frame);
                for (int i=0; i<13 && level<2; ++i)
                    Shaft(center+(i-6)*.301f,1.631f,-1.238f,.156f,.044f,.002f,frame,Metal,6);
                for (int i=0; i<3; ++i)
                    WingRosette(center+(i-1)*.894f,1.144f,-1.278f,.228f);
            }
            Solid(0,1.052f,-1.238f,2.207f,2.104f,.098f);
            if (level>=3)
            {
                for(int k=-1;k<=1;k+=2)
                    B(k*.552f,1.143f,-1.238f,1.084f,1.836f,.097f,frame);
                return;
            }
            B(0,.434f,-1.238f,2.2f,.44f,.082f,frame,Metal);
            for (int j=-7; j<=7; ++j)
            {
                float x = j*.146f, top = 2.194f-.446f*x*x;
                B(x,(top+.612f)/2,-1.238f,.038f,top-.612f,.038f,frame,Metal);
                Shaft(x,top,-1.238f,.133f,.039f,.004f,Brass,Metal,6);
                if (j==7) continue;
                float u = x+.146f;
                Tube(V(x,top,-1.238f), V(u,2.194f-.446f*u*u,-1.238f),.034f,.034f,frame,Metal,6);
            }
            B(0,1.315f,-1.238f,2.208f,.054f,.083f,frame,Metal);
        }

        // Shallow enamel mural on the existing blind flank. Nothing enters the shop.
        void WingMarketGable()
        {
            int level=ArtPass.Level;
            Group("Pignon du marché · fresque des vergers",1,10.05f,90);
            B(0,1.767f,-.025f,7.654f,3.527f,.067f,0x776853);
            B(0,.268f,-.061f,7.668f,.532f,.063f,0x484844);
            B(0,3.411f,-.074f,7.66f,.168f,.114f,0x54574f);
            if (level>=5) return;
            for (int k=-1; k<=1 && level<3; k+=2)
            {
                B(k*3.614f,1.921f,-.084f,.274f,2.858f,.062f,0x9e9279);
                B(k*2.757f,1.848f,-.069f,.784f,1.884f,.045f,0x3a433e);
                for (int j=0; j<14 && level==0; ++j)
                    B(k*2.757f,1.035f+j*.124f,-.105f,.719f,.076f,.044f,0x606a5f,Metal);
            }
            if (level>=3)
            {
                Tube(V(0,1.684f,-.057f),V(0,1.684f,-.104f),.844f,.844f,0xad6842,Clay,32);
                Oval(V(.397f,2.454f,-.11f),V(.421f,.172f,.039f),0x617561,Clay,14);
                return;
            }
            B(0,1.913f,-.068f,4.096f,2.35f,.043f,0xceae7c);
            B(0,1.913f,-.096f,3.946f,2.191f,.019f,0x284747);
            // Faded orchard poster: round fruit and broad painted leaves.
            for (int j=-1; j<=1; ++j)
            {
                float x = j*1.09f, y = j==0 ? 1.633f : 1.856f;
                Tube(V(x,y,-.108f),V(x,y,-.115f),.472f,.472f,
                    j==0 ? 0xc65636 : j<0 ? 0xc69340 : 0xad6842,Clay,24);
                Tube(V(x,y+.351f,-.117f),V(x+.076f,y+.581f,-.117f),.023f,.023f,0x9a7651,Clay,6);
                Quad(V(x+.055f,y+.557f,-.13f), V(x+.262f,y+.742f,-.13f),
                    V(x+.562f,y+.751f,-.13f), V(x+.327f,y+.565f,-.13f),0x90955d);
                Tube(V(x-.247f,y+.178f,-.119f),V(x-.151f,y+.261f,-.119f),.032f,.032f,0xf5cb8e,Clay,6);
            }
            B(0,1.041f,-.111f,3.631f,.042f,.02f,0xc8a16d);
        }
    }
}
