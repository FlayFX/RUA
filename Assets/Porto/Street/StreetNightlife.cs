using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        enum NightSpot { Bar, Club, Vinyl }

        // Local -Z faces the promenade. Displays remain behind the glass.
        void NightDisplay(float x, float width, bool bar)
        {
            int accent = bar ? 0x51ffd6 : 0xff4081;
            int frame = bar ? 0x113831 : 0x20182f;
            B(x,1.4f,2.016f,width,2.36f,.12f,frame,Display);
            B(x,.625f,.82f,width,.94f,.64f,frame,Display);
            B(x,1.1f,.82f,width,.076f,.69f,bar ? Brass : Ink,Metal);
            B(x,1.008f,.487f,width,.024f,.025f,accent,Glow);
            if(bar)
            {
                for(int tier=0;tier<2;tier++)
                {
                    float y=1.18f+tier*.57f;
                    B(x,y,1.69f,width,.06f,.42f,Soil,Display);
                    B(x,y-.035f,1.594f,width,.024f,.028f,Warm,Glow);
                    for(int j=-4;j<=4;j++)
                    {
                        float cx=x+j*width*.1f;
                        float h=.207f+.038f*((j+4+tier)%3);
                        int glass=(j+tier)%2==0 ? 0x216558 : 0x9e512b;
                        Shaft(cx,y+.03f,1.65f,h,.074f,.07f,glass,Gloss,8);
                        Shaft(cx,y+.03f+h,1.65f,.063f,.07f,.028f,glass,Gloss,8);
                        Shaft(cx,y+.093f+h,1.65f,.101f,.028f,.028f,glass,Gloss,8);
                        Shaft(cx,y+.079f,1.65f,.089f,.075f,.075f,Cream,Display,8);
                    }
                }
                for(int j=-1;j<=1;j++)
                {
                    float cx=x+j*width*.31f;
                    Shaft(cx,.15f,.305f,.61f,.034f,.034f,Brass,Metal,8);
                    Shaft(cx,.76f,.305f,.09f,.216f,.216f,0x723228,Gloss,12);
                }
                return;
            }
            for(int i=-7;i<=7;i++)
            {
                float h=.18f+.11f*((i*i+3*i+19)%7);
                B(x+i*width*.06f,1.13f+h*.5f,1.83f,width*.042f,h,.04f,
                  (i&1)==0 ? accent : 0x9567ff,Glow);
            }
            for(int side=-1;side<=1;side+=2)
            {
                float cx=x+side*width*.36f;
                B(cx,1.65f,.794f,.589f,1.024f,.458f,0x14131e,Display);
                foreach(float y in new[]{1.434f,1.917f})
                {
                    Tube(V(cx,y,.557f),V(cx,y,.532f),.213f,.213f,accent,Glow,20);
                    Tube(V(cx,y,.529f),V(cx,y,.495f),.191f,.147f,Ink,Gloss,20);
                    Tube(V(cx,y,.495f),V(cx,y,.457f),.088f,.071f,0x110f18,Metal,12);
                }
            }
        }
        void Nightlife()
        {
            Group("Quai est · bar", 24.5f, 6);
            NightFront(NightSpot.Bar, "BAR", -4.21f, 0xFFB147, 0x51FFD6);
            Group("Quai est · club", 24.5f, -6, 180);
            NightFront(NightSpot.Club, "CLUB", -4.18f, 0xFF4081, 0x9F79FF);
            Group("Quai est · disquaire", 34, 6);
            NightFront(NightSpot.Vinyl, "VINIL", 2.65f, 0xFFF0BA, 0xFF533D);
        }

        void NightFront(NightSpot spot, string title, float bladeX, int tubes, int accent)
        {
            bool bar = spot == NightSpot.Bar, vinyl = spot == NightSpot.Vinyl;
            int paint = bar ? 0x123C3A : vinyl ? 0x4C2830 : 0x221B36;
            int level=ArtPass.Level;
            if (level>0)
            {
                // Mount below the balconies. Leave an uninterrupted line of type.
                float height=level==1 ? 3.446f : 3.098f;
                float width=bar ? 3.23f : vinyl ? 4.34f : 3.772f;
                int light=level==1 ? tubes : bar ? 0xf4b467 : vinyl ? 0xdbc497 :
                    level==2 ? 0xe48096 : 0xa4abd4;
                if (level==1) B(0,height,-.116f,width,.816f,.317f,paint);
                if (level<=2)
                {
                    B(0,height-.357f,level==1?-.283f:-.136f,width,.044f,.049f,accent,Glow);
                    if (level==1) BladeSign(spot,bladeX,paint,tubes,accent);
                }
                NeonTitle(title,height,level==1?-.331f:level==2?-.159f:-.136f,light,bar?.86f:.724f,level==1 && !vinyl);
                return;
            }
            const float y = 4.04f;
            float z = vinyl ? -1.032f : -.783f;
            float w = bar ? 4.17f : 4.58f;
            // Steel saddles anchored in the cornice, clear of the windows and pots.
            for (int side = -1; side <= 1; side += 2)
            {
                float x = 1.529f * side, wall = vinyl ? -.746f : 0;
                B(x, 3.835f, wall, .235f, .429f, .129f, Iron, Metal);
                Tube(V(x, 3.812f, wall), V(x, 3.812f, z), .057f, .057f, Ink, Metal, 8);
                Tube(V(x, 3.949f, wall), V(x, 4.303f, z), .035f, .035f, Iron, Metal, 8);
            }
            B(0, y, z, w, .989f, .197f, Ink, Metal);
            B(0, y, z - .101f, w - .08f, .924f, .047f, paint, Metal);
            for (int i = 0; i < 24; i++)
            {
                float x = (i - 11.5f) * (w - .17f) / 24;
                B(x, y, z - .124f, .017f, .858f, .016f, Tone(paint, i % 3 == 0 ? .64f : .78f));
            }
            for (int side = -1; side <= 1; side += 2)
            {
                B(0, y + side * .467f, z - .112f, w + .053f, .054f, .098f, bar ? Brass : Iron, Metal);
                B(side * (w / 2 - .024f), y, z - .117f, .048f, .939f, .054f, Iron, Metal);
                for (int k = -1; k <= 1; k += 2)
                    Oval(V(side * (w / 2 - .025f), y + k * .394f, z - .143f),
                         V(.013f, .013f, .011f), Brass, Metal, 8);
                if (bar)
                {
                    // Three brass fins and incandescent chaser bulbs.
                    for (int j = -1; j <= 1; j++)
                    {
                        float length = 1.036f - .277f * Abs(j);
                        B(side * 1.704f, y + j * .136f, z - .166f, length, .067f, .081f, Brass, Metal);
                        B(side * 1.704f, y + j * .136f, z - .21f, length - .06f, .021f, .025f, accent, Glow);
                    }
                    for (int j = -8; j <= 8; j++)
                        Oval(V(j * .224f, y + side * .392f, z - .157f), Vector3.one * .024f, Warm, Glow, 8);
                }
                else if (vinyl)
                {
                    // A pair of 45s on the outboard ends of the fascia.
                    float x = side * 1.811f;
                    void Disc(float depth, float radius, int color, FinishType surface)
                        => Tube(V(x, y, z - depth), V(x, y, z - depth - .015f), radius, radius, color, surface, 28);
                    Disc(.13f, .346f, tubes, Glow);
                    Disc(.145f, .321f, 0x171722, Gloss);
                    Disc(.16f, .157f, accent, Glow);
                    Disc(.175f, .032f, Ink, Metal);
                    B(0, y + side * .37f, z - .156f, 2.632f, .018f, .023f, accent, Glow);
                }
                else
                {
                    // Staggered meter lights, full on only at the loudest channels.
                    for (int i = 0; i < 6; i++)
                    {
                        int count = (side > 0 ? i : 5 - i) switch
                        {
                            0 => 3, 1 => 6, 2 => 4, 3 => 7, 4 => 5, _ => 2
                        };
                        for (int j = 0; j < 7; j++)
                        {
                            bool on = j < count;
                            B(side * (1.443f + i * .124f), y - .283f + j * .095f, z - .166f,
                              .086f, .064f, .046f, on ? (j < 4 ? accent : tubes) : 0x453755, on ? Glow : Metal);
                        }
                    }
                    B(0, y + side * .409f, z - .166f, w - .18f, .023f, .025f, accent, Glow);
                }
                if (!vinyl)
                    NightPoster(side * 1.831f, 5.429f, side, tubes, accent, paint);
            }
            NeonTitle(title, y, z - .186f, tubes, bar ? .754f : vinyl ? .565f : .653f, !vinyl);
            BladeSign(spot, bladeX, paint, tubes, accent);
        }

        // A cold cathode with rounded joins, batched into the same mesh as its housing.
        void NeonLine(int color, float radius, params Vector3[] points)
        {
            for (int i = 0; i < points.Length; i++)
            {
                Oval(points[i], Vector3.one * radius, color, Glow, 8);
                if (i > 0)
                    Tube(points[i-1], points[i], radius, radius, color, Glow, 8, false);
            }
        }

        void NeonTitle(string title, float y, float z, int color, float pitch, bool italic)
        {
            for (int i = 0; i < title.Length; i++)
            {
                float x = (i - (title.Length - 1) / 2f) * pitch;
                void Stroke(params (float x, float y)[] path)
                {
                    var points = new Vector3[path.Length];
                    for (int j = 0; j < path.Length; j++)
                    {
                        var p = path[j];
                        points[j] = V(x + p.x * pitch * .343f + (italic ? p.y * .047f : 0),
                                      y + p.y * .273f, z);
                    }
                    if (ArtPass.Level<3) NeonLine(color, .032f, points);
                    else
                    {
                        // Flat strokes with square caps read clearly across the street.
                        for (int j=1; j<points.Length; ++j)
                        {
                            var unit=(points[j]-points[j-1]).normalized;
                            var edge=Vector3.Cross(Vector3.forward,unit)*.043f;
                            var a=points[j-1]-unit*.037f;
                            var b=points[j]+unit*.037f;
                            Quad(a-edge,a+edge,b+edge,b-edge,color,Glow);
                        }
                    }
                }
                switch (title[i])
                {
                    case 'A':
                        Stroke((-1,-1), (-.12f,1), (.12f,1), (1,-1));
                        Stroke((-.673f,-.27f), (.673f,-.27f));
                        break;
                    case 'B':
                        Stroke((-1,-1), (-1,1), (.415f,1), (.834f,.782f), (.834f,.263f),
                               (.415f,.049f), (-1,.049f));
                        Stroke((.415f,.049f), (1,-.264f), (1,-.753f), (.52f,-1), (-1,-1));
                        break;
                    case 'C':
                        Stroke((1,.75f), (.594f,1), (-.495f,1), (-1,.56f), (-1,-.56f),
                               (-.495f,-1), (.594f,-1), (1,-.75f));
                        break;
                    case 'I':
                        Stroke((-.676f,1), (.676f,1));
                        Stroke((0,1), (0,-1));
                        Stroke((-.676f,-1), (.676f,-1));
                        break;
                    case 'L':
                        Stroke((-1,1), (-1,-1), (1,-1));
                        break;
                    case 'N':
                        Stroke((-1,-1), (-1,1), (1,-1), (1,1));
                        break;
                    case 'R':
                        Stroke((-1,-1), (-1,1), (.437f,1), (1,.714f), (1,.338f), (.437f,0), (-1,0));
                        Stroke((0,0), (1,-1));
                        break;
                    case 'U':
                        Stroke((-1,1), (-1,-.611f), (-.584f,-1), (.584f,-1), (1,-.611f), (1,1));
                        break;
                    case 'V':
                        Stroke((-1,1), (0,-1), (1,1));
                        break;
                }
            }
        }

        // Double-sided badges hang perpendicular to the walls so they can be read
        // while walking east or west. The arms tie back into the balcony slabs.
        void BladeSign(NightSpot spot, float x, int paint, int primary, int accent)
        {
            const float y = 4.364f, z = -1.691f;
            if (ArtPass.Level==1) B(x,3.857f,-.36f,.121f,.118f,.83f,Ink,Metal);
            B(x, 3.857f, -.764f, .208f, .148f, .128f, Iron, Metal);
            B(x, 3.858f, -1.18f, .102f, .09f, .862f, Ink, Metal);
            Tube(V(x, 3.88f, -.816f), V(x, 4.319f, -1.309f), .048f, .048f, Brass, Metal, 8);
            Tube(V(x, 3.872f, -1.451f), V(x, 4.192f, -1.811f), .048f, .048f, Ink, Metal, 8);
            Tube(V(x - .091f, y, z), V(x + .091f, y, z), .596f, .596f, Ink, Metal, 40);
            for (int face = -1; face <= 1; face += 2)
            {
                // From -X, a viewer looking east has local -Z to their right.
                Vector3 P(float u, float v, float depth = .153f) => V(x + face * depth, y + v, z + face * u);
                void Disk(float depth, float r, int color, FinishType surface)
                    => Tube(P(0, 0, depth), P(0, 0, depth + .016f), r, r, color, surface, 40);
                Disk(.091f, .569f, Brass, Metal);
                Disk(.107f, .545f, accent, Glow);
                Disk(.123f, .511f, spot == NightSpot.Vinyl ? 0x19151F : paint, Gloss);
                if (spot == NightSpot.Bar)
                {
                    // Citrus wheel, straw, cocktail bowl and foot.
                    Tube(P(.247f, .206f, .141f), P(.247f, .206f, .158f), .107f, .107f, primary, Glow, 18);
                    NeonLine(accent, .021f, P(-.326f,.146f), P(.326f,.146f), P(0,-.119f), P(-.326f,.146f));
                    NeonLine(accent, .021f, P(0,-.119f), P(0,-.321f));
                    NeonLine(accent, .021f, P(-.146f,-.321f), P(.146f,-.321f));
                    NeonLine(primary, .018f, P(-.1f,.078f), P(-.222f,.307f), P(-.29f,.337f));
                    NeonLine(primary, .018f, P(-.22f,.069f), P(.22f,.069f));
                }
                else if (spot == NightSpot.Club)
                {
                    NeonLine(primary, .029f, P(-.116f,-.223f), P(-.116f,.194f), P(.244f,.284f), P(.244f,-.135f));
                    NeonLine(primary, .024f, P(-.116f,.103f), P(.244f,.193f));
                    Oval(P(-.202f,-.219f), V(.026f,.08f,.121f), primary, Glow, 14);
                    Oval(P(.158f,-.135f), V(.026f,.08f,.121f), primary, Glow, 14);
                    NeonLine(accent, .015f, P(-.372f,.059f), P(-.3f,.059f));
                    NeonLine(accent, .015f, P(-.336f,.009f), P(-.336f,.109f));
                }
                else
                {
                    Disk(.139f, .208f, accent, Glow);
                    Disk(.155f, .056f, primary, Glow);
                    for (int i = 0; i < 3; i++)
                    {
                        float r = .29f + i * .065f;
                        Vector3 Groove(int j)
                        {
                            float angle = 1.964f + j * .115f;
                            return P(r * Cos(angle), r * Sin(angle));
                        }
                        for (int j = 0; j < 12; j++)
                            Tube(Groove(j), Groove(j+1), .009f, .009f, primary, Glow, 6, false);
                    }
                    NeonLine(primary, .019f, P(.306f,.267f), P(.306f,-.111f), P(.173f,-.291f));
                    Oval(P(.306f,.267f), V(.021f,.05f,.05f), primary, Glow, 12);
                }
            }
        }

        // Screenprinted posters between shutter pairs, kept dim next to the neon.
        void NightPoster(float x, float y, int side, int bright, int accent, int paper)
        {
            B(x, y, -.027f, .855f, 1.419f, .074f, Ink, Metal);
            B(x, y, -.066f, .813f, 1.375f, .017f, Cream);
            B(x, y, -.077f, .753f, 1.313f, .014f, paper, Display);
            float cx = x - side * .063f;
            Tube(V(cx, y + .134f, -.085f), V(cx, y + .134f, -.092f), .274f, .274f, bright, Display, 28);
            for (int i = 0; i < 6; i++)
            {
                float a = y - .251f + i * .061f;
                float b = x + side * (.334f - .041f * i);
                Tube(V(b, a, -.106f), V(b - side * .418f, a + .21f, -.106f),
                     .016f, .016f, accent, Display, 6);
            }
            B(x, y + .532f, -.094f, .632f, .069f, .013f, accent, Display);
            for (int j = 0; j < 4; j++)
                B(x - side * .041f * j, y - .375f - .061f * j, -.096f,
                  .61f - .082f * j, .019f, .015f, Cream, Display);
            for (int i = -1; i <= 1; i += 2)
                B(x + i * .285f, y + .677f, -.089f, .112f, .065f, .015f, 0xC29B64);
        }
    }
}
