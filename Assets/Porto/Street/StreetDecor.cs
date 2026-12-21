using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        const int NightInk = 0x191923, Petrol = 0x254349, Copper = 0xB47047;
        const int Mint = 0x49FFDA, Guava = 0xFF427E, Honey = 0xFFCC80;

        // The north frontage keeps its original lot, upper floors and collision volume.
        // The two panes stop at the open serving hatch. Z = 0 is the sidewalk edge.
        void DecorShop(float width, int plaster)
        {
            if(Rooms.IsLoft){DecorInterior(width,plaster);return;}
            float edge = width / 2 - .44f;
            B(0, 1.8f, 5.1f, width, 3.6f, 5.8f, NightInk);
            B(0, 3.14f, 1.04f, width, .92f, 2.24f, plaster);
            B(0, .061f, 1.1f, width, .122f, 2.2f, NightInk);
            B(0, 2.638f, 1.04f, width, .085f, 2.45f, Petrol);
            B(0, 2.57f, -.123f, width - .62f, .063f, .145f, NightInk, Metal);
            B(0, .16f, .045f, width - .57f, .176f, .146f, Petrol);
            B(0, .243f, -.031f, width - .56f, .015f, .028f, Copper, Metal);
            for (int side = -1; side <= 1; side += 2)
            {
                float center = 3.48f * side;
                int neon = side < 0 ? Mint : Guava;
                int backdrop = side < 0 ? 0x444547 : 0x38393a;
                B((edge + .22f) * side, 1.8f, 1.08f, .44f, 3.6f, 2.2f, plaster);
                B((edge + .22f) * side, .261f, -.033f, .45f, .522f, .112f, Cream);
                B(center, 1.386f, 2.15f, 4.16f, 2.54f, .128f, NightInk);
                Quad(V(center-2, .125f, 2.074f), V(center-2, 2.6f, 2.074f),
                     V(center+2, 2.6f, 2.074f), V(center+2, .125f, 2.074f),
                     backdrop, Display, NightInk);
                // Oxidised brass uprights and recessed lighting tracks.
                foreach (float x in new[] { 1.444f * side, edge * side })
                {
                    B(x, 1.378f, 1.092f, .119f, 2.553f, 2.197f, NightInk, Metal);
                    B(x, 1.356f, .027f, .146f, 2.54f, .175f, Petrol, Metal);
                    B(x, 1.355f, -.067f, .044f, 2.511f, .017f, Copper, Metal);
                    for (int j = 0; j < 5; j++)
                        B(x, .454f + j * .477f, -.078f, .015f, .017f, .009f, Brass);
                }
                B(center, 2.572f, .304f, 3.99f, .071f, .167f, NightInk);
                B(center, 2.531f, .302f, 3.813f, .018f, .056f, Warm, Glow);
                B(center, .173f, -.033f, 3.878f, .015f, .014f, neon, Glow);
                if (shopGlass)
                {
                    float left = center - 2, right = center + 2;
                    Quad(V(left, .234f, .053f), V(left, 2.566f, .053f),
                         V(right, 2.566f, .053f), V(right, .234f, .053f), Chalk, FinishType.StoreGlass);
                }
                // A pair of fan-shaped brass inlays frames each luminous arch.
                for (int j = 0; j <= 7; j++)
                {
                    float offset = .113f * j;
                    foreach (int sign in new[] { -1, 1 })
                        B(center + sign * (1.888f - offset), 1.161f - offset * .368f,
                          2.026f, .025f, 2.12f - offset * .736f, .057f, Copper, Metal);
                }
                for (int j = 0; j < 2; j++)
                {
                    float r = 1.03f - j * .097f;
                    Vector3 Arc(int i)
                    {
                        float a = PI * i / 32;
                        return V(center + r * Cos(a), 1.404f + r * Sin(a), 2.017f);
                    }
                    int tint = j == 0 ? neon : Copper;
                    var finish = j == 0 ? Glow : Metal;
                    for (int i = 0; i < 32; i++)
                    {
                        var a = Arc(i);
                        var b = Arc(i + 1);
                        var overlap = (b - a).normalized * .002f;
                        Tube(a - overlap, b + overlap, .019f, .019f, tint, finish, 8, false);
                    }
                    for (int sign = -1; sign <= 1; sign += 2)
                        Shaft(center + r * sign, .1f, 2.017f, 1.31f, .019f, .019f, tint, finish, 8);
                }
            }
            foreach (var sample in Street.Samples)
            {
                float x = sample.x, h = sample.height;
                int edgeColor = x < 0 ? Mint : Guava;
                B(x, (.122f + h) / 2, .816f, 1.045f, h - .122f, 1.164f, Petrol);
                B(x, h - .032f, .815f, 1.106f, .064f, 1.194f, Copper, Metal);
                B(x, h - .041f, .209f, .954f, .012f, .02f, edgeColor, Glow);
                B(x, h - .142f, .219f, 1, .142f, .042f, NightInk, Metal);
            }
            DecorCounter();
            DecorSign(width - .44f);
        }

        void DecorCounter()
        {
            // The central opening is clear above the counter even at eye height.
            B(0, .527f, .308f, 2.826f, .883f, .556f, NightInk);
            B(0, .957f, .272f, 2.898f, .086f, .648f, Copper, Metal);
            B(0, .984f, .271f, 2.891f, .046f, .651f, 0x864F3E);
            B(0, .853f, .019f, 2.781f, .02f, .044f, Honey, Glow);
            for (int i = -14; i <= 14; i++)
            {
                int timber = i % 3 == 0 ? 0x795040 : 0x63372A;
                B(i * .094f, .508f, .025f, .075f, .673f, .074f, timber);
                B(i * .094f, 1.402f, 2.13f, .079f, 2.47f, .154f, i % 3 == 0 ? 0x535455 : 0x595a5b);
            }
            B(0, .53f, -.015f, 1.67f, .482f, .036f, Copper, Metal);
            B(0, .53f, -.031f, 1.64f, .454f, .019f, NightInk);
            for (int side = -1; side <= 1; side += 2)
            {
                Pendant(.926f * side, .623f, 2.143f);
                // Kraft paper bags with folded gussets and loop handles.
                B(side * .983f, .504f, 1.713f, .752f, .788f, .565f, Petrol);
                B(side * .983f, .908f, 1.713f, .756f, .044f, .568f, Copper);
                for (int j = 0; j < 2; j++)
                {
                    float x = side * (.803f + .342f * j), h = .343f + j * .143f;
                    B(x, .93f + h / 2, 1.716f, .289f, h, .208f, j == 0 ? 0xb57d50 : 0xC4996C);
                    B(x, 1.072f, 1.611f, .152f, .084f, .008f, NightInk);
                    B(x, 1.072f, 1.606f, .089f, .016f, .005f, j == 0 ? Mint : Guava);
                    for (int k = -1; k <= 1; k += 2)
                        Shaft(x + k * .064f, .925f + h, 1.716f, .101f, .007f, .007f, Soil);
                    B(x, 1.022f + h, 1.716f, .138f, .013f, .013f, Soil);
                }
            }
            // Cash terminal and bell sit to the sides, leaving a clear view of the seller.
            B(-.817f, 1.031f, .28f, .418f, .052f, .269f, Iron, Metal);
            B(-.817f, 1.128f, .308f, .067f, .17f, .088f, NightInk, Metal);
            B(-.817f, 1.248f, .314f, .51f, .294f, .067f, NightInk);
            B(-.817f, 1.247f, .278f, .423f, .174f, .013f, Petrol);
            B(-.94f, 1.187f, .267f, .078f, .009f, .012f, Mint, Glow);
            for (int j = -5; j <= 5; j++)
                B(-.817f + j * .026f, 1.27f, .268f, .012f, .054f, .009f, NightInk);
            Shaft(.606f, 1.007f, .183f, .034f, .115f, .099f, NightInk, Metal);
            Oval(V(.606f, 1.046f, .183f), V(.089f, .076f, .089f), Brass, Metal, 20);
            Shaft(.606f, 1.114f, .183f, .034f, .01f, .01f, NightInk);
            Shaft(.606f, 1.146f, .183f, .016f, .033f, .031f, Brass, Metal);
        }

        void DecorShutter()
        {
            Group("Décorative · rideau de nuit", Street.DecorFront.x, Street.DecorFront.z);
            owner.DecorShutter = group.gameObject;
            if(Rooms.IsLoft){DecorClosingGrille();return;}
            for (int i = 0; i < 22; i++)
            {
                float y = 1.04f + .071f * i;
                B(0, y, .071f, 2.819f, .072f, .06f, i % 3 == 0 ? Iron : Petrol, Metal);
                B(0, y + .033f, .041f, 2.816f, .011f, .017f, NightInk);
            }
            B(0, 1.76f, .022f, 1.49f, .461f, .039f, Copper, Metal);
            B(0, 1.76f, .004f, 1.453f, .426f, .021f, NightInk);
            B(0, 1.044f, .033f, 2.83f, .082f, .082f, NightInk, Metal);

        }

        // Hand-bent capitals and two starbursts use the street's shared emissive atlas.
        void DecorSign(float width)
        {
            B(0, 3.066f, -.141f, width, .932f, .282f, NightInk, Metal);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                B(0, 3.066f + sign * .43f, -.283f, width, .036f, .059f, Copper, Metal);
                B(sign * (width / 2 - .072f), 3.066f, -.283f, .043f, .866f, .059f, Copper, Metal);
                for (int i = -1; i <= 1; i++)
                    B(sign * 4.655f, 3.066f + i * .086f, -.302f, 1.588f - .34f * Abs(i), .023f, .039f, i == 0 ? Guava : Copper, i == 0 ? Glow : Metal);
                var star = V(3.44f * sign, 3.066f, -.323f);
                for (int i = 0; i < 8; i++)
                {
                    var dir = V(Cos(i * PI / 4), Sin(i * PI / 4), 0);
                    Tube(star, star + dir * (i % 2 == 0 ? .308f : .182f), .041f, .006f, i % 2 == 0 ? Mint : Honey, Glow, 8);
                }
            }
            void Stroke(int letter, params (float x, float y)[] path)
            {
                int color = letter == 0 || letter == 1 ? Guava : Mint;
                Vector3 previous = default;
                for (int i = 0; i < path.Length; i++)
                {
                    var (x, y) = path[i];
                    var p = V((letter - 4.5f) * .576f + x * .194f + y * .036f, 3.029f + y * .247f, -.345f);
                    if (i > 0) Tube(previous, p, .029f, .029f, color, Glow, 8, false);
                    Oval(p, Vector3.one * .029f, color, Glow, 8);
                    previous = p;
                }
            }
            Stroke(0, (-1,-1), (-1,1), (0,1), (.7f,.79f), (1,.4f), (1,-.4f), (.7f,-.79f), (0,-1), (-1,-1));
            foreach (int j in new[] { 1, 9 })
            {
                Stroke(j, (1,1), (-1,1), (-1,-1), (1,-1));
                Stroke(j, (-1,0), (.64f,0));
            }
            Stroke(1, (-.17f,1.27f), (.38f,1.603f));
            Stroke(2, (.91f,.735f), (.42f,1), (-.41f,1), (-.94f,.54f), (-.94f,-.54f), (-.41f,-1), (.42f,-1), (.91f,-.735f));
            Stroke(3, (.44f,1), (-.44f,1), (-1,.53f), (-1,-.53f), (-.44f,-1), (.44f,-1), (1,-.53f), (1,.53f), (.44f,1));
            Stroke(4, (-1,-1), (-1,1), (.45f,1), (.91f,.72f), (.91f,.26f), (.45f,0), (-1,0));
            Stroke(4, (0,0), (1,-1));
            Stroke(5, (-1,-1), (0,1), (1,-1));
            Stroke(5, (-.65f,-.31f), (.65f,-.31f));
            Stroke(6, (-1,1), (1,1));
            Stroke(6, (0,1), (0,-1));
            Stroke(7, (-.55f,1), (.55f,1));
            Stroke(7, (0,1), (0,-1));
            Stroke(7, (-.55f,-1), (.55f,-1));
            Stroke(8, (-1,1), (0,-1), (1,1));
        }
    }
}
