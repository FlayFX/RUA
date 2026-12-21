using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    /// <summary>
    /// Continuous street interiors. Build once on the unscaled district root at world origin
    /// before requesting Furniture. Floor = y 0, upper storey begins at 3.60.
    /// </summary>
    public static partial class Rooms
    {
        public static Transform Door;
        public static Vector3 Bed = new(-8.85f, .58f, -12.52f);
        public static Vector3 Wardrobe = new(-10.66f, 1.48f, -11.60f);
        public static Vector3 Table = new(-8.65f, .79f, -8.35f);
        public static Vector3 Vendor = new(6, 0, 11.30f);
        static RoomAssets assets;
        internal static MarketBrand ShopIdentity => assets.market;

        public static bool IsLoft {get; private set;}
        internal static void SelectHome(bool loft)
        {
            IsLoft=loft;
            Bed=loft ? Station.At(Station.BedX,Station.Height+.41f,Station.BedZ) : V(-8.85f,.58f,-12.52f);
            Table=loft ? Station.At(-6,4.99f,-10) : V(-8.65f,.79f,-8.35f);
            Wardrobe=loft ? Station.At(-5.28f,Station.Height+1.4f,Station.South+.31f) : V(-10.66f,1.48f,-11.60f);
        }

        public static void Build(Transform parent)
        {
            var rooms = Child(parent, "Rez-de-chaussée");
            assets = rooms.gameObject.AddComponent<RoomAssets>();
            assets.Begin();
            Catalog();

            // Both envelopes face local -Z. Furniture and interaction markers use world axes.
            var home = Child(rooms, IsLoft ? "Gare routière · Studio 12" : "Appartement n° 12");
            var shop = Child(rooms, "F-Market");
            if (IsLoft)
            {
                BuildTerminal(home);
                BuildStudio(home);
                home.localPosition=Station.Offset;
                Lettering(rooms,"GARE", -8.31f,3.31f,-6.16f,1.56f,.43f,0xFFDC9A,180);
                Lettering(rooms,"RUE DE LA GARE", -7.6f,3.07f,-21.85f,1.75f,.21f,0xFCEDCF,180);
            }
            else
            {
                Shell(Child(home, "Maison", V(-6, 0, -6), 180), false);
                Apartment(home);
                PrepareRenovation(home);
            }
            Shell(Child(shop, "Boutique", V(6, 0, 6)), true);
            Renovate(0, 0, 0, 0, 0);
            Store(shop);
            if(IsLoft)GrowDisplay(parent);
            assets.Finish();
        }

        static void Shell(Transform root, bool shop)
        {
            var s = new Shape();
            int walls = shop ? MarketPlaster : Soot;
            int trim = shop ? Charcoal : Steel;
            int accent = shop ? 0x316B63 : Soot;
            int cornice = shop ? MarketPlaster : Steel;

            void Wall(int color, float x, float y, float z, float w, float h, float d)
            {
                s.Box(color, x, y, z, w, h, d);
                Solid(root, V(x, y, z), V(w, h, d));
            }

            s.Box(shop ? 0xB5AC98 : Soot, 0, -.063f, 4, 10, .106f, 8);
            Solid(root, V(0, -.06f, 4), V(10, .12f, 8));
            Wall(shop ? MarketPlaster : Soot, 0, 3.507f, 4, 10, .186f, 8);
            Wall(accent, 0, 1.71f, 7.9f, 10, 3.42f, .2f);
            if (shop) MarketTiles(s);
            float gap = shop ? 1.4f : .8f;
            for (int side = -1; side <= 1; side += 2)
            {
                Wall(walls, 4.9f * side, 1.7f, 4, .2f, 3.4f + .03f, 7.6f);
                s.Box(trim, 4.78f * side, .082f, 4, .04f, .164f, 7.6f);
                s.Box(cornice, 4.746f * side, 3.35f, 4, .108f, .128f, 7.6f, .012f);
                // Fixed bays (including transparent parts) block both player and camera.
                Solid(root, V((5 + gap) * .5f * side, 1.7f, .10f), V(5 - gap, 3.4f, .20f));
                s.Box(trim, (4.80f + gap) * .5f * side, .072f, .218f, 4.80f - gap, .144f, .04f);
            }
            Solid(root, V(0, 3.02f, .10f), V(gap * 2, .8f, .2f));
            s.Box(trim, 0, .082f, 7.78f, 9.6f, .164f, .04f);
            s.Box(cornice, 0, 3.35f, 7.746f, 9.6f, .128f, .108f, .012f);
            s.Box(cornice, 0, 3.35f, .252f, 9.6f, .126f, .10f, .012f);
            s.Box(Brass, 0, .004f, .1f, gap * 2, .008f, .06f);
            s.Finish(Child(root, "Murs et moulures"));
            if (shop) ShopFlooring(root);
            Glazing(root, shop);
            if (shop) ShopFront(root);
            else HomeFront(root);
        }

        static void ShopFlooring(Transform root)
        {
            var s = new Shape();
            var rng = new System.Random(1819);
            int[] stone = { 0xDFDAC9, 0xE7E0CE, 0xE3DDCE, 0xEEE8D7 };
            if (Style >= 2) stone = new[] { Style >= 4 ? 0x939FAB : 0xB6B8B5 };
            int rows = Style switch { 2 => 8, 3 => 5, 4 => 3, 5 => 1, _ => 13 };
            float width = Style switch { 2 => .96f, 3 => 1.6f, 4 => 2.4f, 5 => 9.6f, _ => .6f };
            float d = 7.8f / rows;
            for (int j = 0; j < rows; j++)
            {
                float start = -4.8f;
                float end = start + width;
                while (start < 4.799f)
                {
                    int color = Rock | stone[rng.Next(stone.Length)];
                    float u = start + .003f, v = j * d + .003f;
                    float x = end - .003f, z = (j + 1) * d - .003f;
                    s.Panel(color, V(u, 0, z), V(x, 0, z), V(x, 0, v), V(u, 0, v));
                    start = end;
                    end = Min(start + width, 4.8f);
                }
            }
            if (Style == 0)
            {
                // Glazed inlays follow the grout from the mat to the till.
                for (int side = -1; side <= 1; side += 2)
                for (int i = 2; i < 7; i++)
                {
                    float x = side * 1.255f, z = (i + .5f) * d;
                    s.Box(0x639894, x, .001f, z, .103f, .002f, d - .007f);
                    s.Box(Bone, x, .003f, z, .062f, .002f, d - .007f);
                    s.Box(Pine, x, .005f, z, .127f, .002f, .127f, yaw: 45);
                    s.Box(Brass, x, .007f, z, .083f, .002f, .083f, yaw: 45);
                    s.Box(Milk, x, .009f, z, .049f, .002f, .049f, yaw: 45);
                }
            }
            s.Finish(Child(root, "Dalles en calcaire"));
        }

        static Light LightAt(Transform t, Vector3 position, int tint, float power, float reach)
        {
            var l = Child(t, "Éclairage", position).gameObject.AddComponent<Light>();
            l.type = LightType.Point;
            l.shadows = LightShadows.None;
            l.color = new Color32((byte)(tint >> 16), (byte)(tint >> 8), (byte)tint, 255);
            l.intensity = power;
            l.range = reach;
            return l;
        }

        static void Pendant(Shape s, float x, float y, float z, int color)
        {
            s.Disc(Ink, x, 3.384f, z, .1f, .056f);
            s.Disc(Ink, x, (3.38f + y) / 2, z, .009f, 3.38f - y);
            s.Disc(Brass, x, y + .254f, z, .068f, .135f);
            s.Disc(color, x, y + .108f, z, .354f, .221f, .112f, 40);
            s.Disc(Brass, x, y + .006f, z, .354f, .028f, .347f, 40);
            s.Disc(Glow | 0xFFECBD, x, y - .01f, z, .337f, .012f, sides: 40);
            s.Oval(Glow | Pearl, x, y - .025f, z, .081f, .071f, .081f);
        }

        static void Plant(Shape s, float x, float y, float z, float h, int pot)
        {
            s.Disc(pot, x, y + h * .143f, z, h * .119f, h * .286f, h * .16f);
            s.Disc(pot, x, y + h * .264f, z, h * .165f, h * .051f, h * .169f);
            s.Disc(0x543226, x, y + h * .29f, z, h * .149f, h * .005f);
            if (Style >= 2)
            {
                // Broader leaves share a common base at the pot rim.
                int count = Style switch { 2 => 9, 3 => 7, 4 => 5, _ => 3 };
                for (int i = 0; i < count; i++)
                {
                    float tilt = 52f * i / (count - 1), yaw = i * 137.5f;
                    Vector3 p = V(x, y + h * .282f, z) + R(tilt, yaw, 0) * Vector3.up * (h * .33f);
                    s.Oval(i % 2 == 0 ? Jade : Pine, p.x, p.y, p.z, h * .086f, h * .34f, h * .03f, tilt, yaw, 0, 12);
                }
                return;
            }
            s.Disc(Brass, x, y + h * .213f, z, h * .151f, h * .01f);
            int[] leaf = { 0x60983B, 0x388154, 0x83AA46, 0x20664B };
            for (int i = 0; i < 13; i++)
            {
                float a = i * 137.5f;
                Vector3 dir = R(0, a, 0) * Vector3.forward;
                float height = h * (.44f + .032f * i);
                Vector3 center = V(x, y + height, z) + dir * (h * (.214f - .014f * i));
                s.Rod(0x497437, V(x, y + .28f * h, z), center, .009f * h, sides: 6);
                s.Oval(leaf[i % 4], center.x, center.y, center.z, .064f * h, .179f * h, .022f * h, 74 - i * 5, a, 9, 10);
            }
        }
    }
}
