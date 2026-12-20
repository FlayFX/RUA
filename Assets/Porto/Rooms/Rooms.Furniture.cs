using UnityEngine;

namespace Porto
{
    public static partial class Rooms
    {
        // Local pivot on the floor, facing -Z. Each mesh and its single BoxCollider share a root.
        // Each shelf takes two crates at (±.31, y, 0) in rack space. Ignore the rack's own volume
        // for these eight sockets, keep checking neighbours and already occupied sockets.
        static readonly float[] ShelfY = { .18f, .70f, 1.22f, 1.74f };

        public static GameObject Furniture(int type, Transform parent)
        {
            if ((uint)type >= World.Names.Length) throw new System.ArgumentOutOfRangeException(nameof(type));
            Transform item = Child(parent, World.Names[type]);
            Render(item, assets.items[type]);
            Solid(item, Vector3.up * (World.Size[type].y / 2), World.Size[type]);
            return item.gameObject;
        }

        static void Catalog()
        {
            for (int type = 0; type < World.Names.Length; type++)
            {
                var s = new Shape();
                switch (type)
                {
                    case 0: Rack(s); break;
                    case 1: Crate(s); break;
                    case 2: Chair(s); break;
                    case 3: Lamp(s); break;
                    case 4: Closet(s); break;
                }
                assets.items[type] = s.Bake(World.Names[type]);
            }
        }

        static void Rack(Shape s)
        {
            const int metal = 0x3D5155;
            for (int side = -1; side <= 1; side += 2)
            {
                for (int back = -1; back <= 1; back += 2)
                {
                    s.Box(metal, side * .667f, .9f, back * .24f, .049f, 1.8f, .051f, .005f);
                    s.Box(Ink, side * .667f, .02f, back * .24f, .066f, .04f, .07f, .005f);
                }
                s.Rod(metal, V(-.64f * side, .18f, .243f + .01f * side), V(.64f * side, 1.69f, .243f + .01f * side), .012f);

                foreach (float y in ShelfY)
                {
                    s.Box(metal, .667f * side, y - .036f, 0, .05f, .072f, .46f, .004f);
                    s.Oval(Brass, .667f * side, y - .031f, -.265f, .011f, .011f, .008f, steps: 8);
                }
            }
            foreach (float y in ShelfY)
            {
                s.Box(Oak, 0, y - .028f, 0, 1.29f, .056f, .526f, .007f);
                s.Box(Ash, 0, y - .020f, -.263f, 1.29f, .022f, .004f);
                s.Box(Ink, 0, y - .066f, .235f, 1.29f, .027f, .029f);
            }
        }

        static void Crate(Shape s)
        {
            s.Box(Walnut, 0, .013f, 0, .44f, .026f, .39f, .004f);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                for (int t = -1; t <= 1; t += 2)
                {
                    s.Box(Rosewood, .181f * sign, .181f, .153f * t, .044f, .338f, .049f, .004f);
                    s.Box(Ash, .141f * sign, .264f, .19f * t, .168f, .071f, .02f, .004f);
                    for (int j = 0; j < 3; j++)
                        s.Oval(Ink, .181f * sign, .075f + .097f * j, .198f * t, .007f, .007f, .002f, steps: 8);
                }
                s.Box(Ash, 0, .325f, .19f * sign, .45f, .05f, .02f, .004f);
                for (int j = 0; j < 3; j++)
                {
                    s.Box(j == 1 ? Oak : Ash, .215f * sign, .079f + j * .109f, 0, .02f, .101f, .36f, .004f);
                    if (j < 2) s.Box(j == 0 ? Ash : Oak, 0, .075f + j * .103f, .19f * sign, .45f, .098f, .02f, .004f);
                }
            }
        }

        static void Chair(Shape s)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                for (int end = -1; end <= 1; end += 2)
                {
                    s.Rod(Walnut, V(.234f * side, .015f, .224f * end), V(.19f * side, .412f, .178f * end), .02f, .033f);
                    s.Disc(Brass, side * .234f, .019f, end * .224f, .022f, .038f);
                }
                s.Rod(Rosewood, V(.19f * side, .395f, .19f), V(.218f * side, .96f, .235f), .027f, .02f);
                s.Rod(Rosewood, V(.217f * side, .183f, -.2f), V(.217f * side, .183f, .2f), .014f);
            }
            s.Box(Walnut, 0, .393f, 0, .51f, .068f, .492f, .031f);
            s.Box(Jade, 0, .449f, -.022f, .534f, .062f, .499f, .03f);
            s.Box(Pine, 0, .431f, -.022f, .535f, .009f, .5f, .004f);
            s.Box(Rosewood, 0, .849f, .233f, .55f, .295f, .059f, .027f, pitch: 5);
            s.Box(Jade, 0, .847f, .197f, .49f, .233f, .052f, .025f, pitch: 5);
            for (int i = -1; i <= 1; i++) s.Oval(Brass, i * .122f, .846f, .172f, .008f, .008f, .005f, steps: 8);
        }

        static void Lamp(Shape s)
        {
            s.Disc(Ink, 0, .022f, 0, .20f, .044f, .19f, 40);
            s.Disc(Brass, 0, .047f, 0, .19f, .014f, .13f, 40);
            s.Disc(Ink, 0, .686f, 0, .019f, 1.27f);
            s.Disc(Brass, 0, .146f, 0, .035f, .184f, .025f);
            s.Disc(Brass, 0, 1.227f, 0, .021f, .122f, .048f);
            s.Disc(Glow | 0xFFE6A1, 0, 1.427f, 0, .224f, .337f, .152f, 48);
            s.Disc(Sand, 0, 1.263f, 0, .225f, .014f, .224f, 48);
            s.Disc(Sand, 0, 1.59f, 0, .155f, .02f, .153f, 48);
            for (int i = 0; i < 4; i++)
            {
                Vector3 ray = R(0, i * 90, 0) * Vector3.right;
                s.Rod(0xF2CC84, ray * .222f + Vector3.up * 1.265f, ray * .154f + Vector3.up * 1.582f, .003f);
            }
            s.Rod(Brass, V(.091f, 1.08f, 0), V(.091f, 1.26f, 0), .003f);
            s.Oval(Brass, .091f, 1.08f, 0, .013f, .02f, .013f);
        }

        static void Closet(Shape s)
        {
            s.Box(Walnut, 0, .084f, 0, 1.66f, .168f, .52f, .009f);
            s.Box(Rosewood, 0, 1.065f, .035f, 1.786f, 1.836f, .58f, .016f);
            s.Box(Oak, 0, 1.966f, .016f, 1.80f, .068f, .618f, .014f);
            s.Box(Oak, 0, .178f, .016f, 1.80f, .062f, .618f, .014f);
            for (int side = -1; side <= 1; side += 2)
            {
                s.Box(Ash, .427f * side, 1.07f, -.278f, .842f, 1.697f, .055f, .011f);
                s.Box(Oak, .483f * side, 1.07f, -.306f, .609f, 1.562f, .009f);
                for (int i = 0; i < 17; i++)
                    s.Box(Ash, (.207f + .0345f * i) * side, 1.07f, -.313f, .023f, 1.562f, .016f, .006f);
                s.Disc(Brass, .09f * side, 1.06f, -.31f, .015f, .232f, sides: 12);
            }
        }
    }
}
