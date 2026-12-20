using UnityEngine;

namespace Porto
{
    public static partial class Rooms
    {
        static void Rack(Shape s)
        {
            // Cornières embouties. Les diagonales passent derrière les huit logements.
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * .667f;
                for (int end = -1; end <= 1; end += 2)
                {
                    float z = end * .24f;
                    s.Box(Steel, x, .02f, z, .066f, .04f, .07f, .005f);
                    s.Box(IronCast, x, .045f, z, .061f, .019f, .063f);
                    s.Box(Enamel, x, .927f, .257f * end, .052f, 1.746f, .012f, .003f);
                    s.Box(Enamel, .687f * side, .927f, z, .012f, 1.746f, .05f);
                    s.Box(WornSteel, x, 1.796f, z, .053f, .008f, .052f);
                }
                for (int n = 0; n < 3; n++)
                for (int i = 0; i < 7; i++)
                {
                    float y = ShelfY[n] + .039f + i * .065f;
                    s.Box(Soot, x, y, -.2633f, .011f, .024f, .001f);
                    s.Box(Soot, side * .6933f, y, .24f, .001f, .024f, .011f);
                }
                float rear = .242f + side * .011f;
                s.Rod(Zinc, V(-side * .65f, .154f, rear), V(side * .65f, 1.71f, rear), .009f);
                foreach (float y in ShelfY)
                {
                    s.Box(Enamel, x, y - .037f, 0, .048f, .074f, .506f);
                    s.Box(Steel, x, y - .071f, 0, .052f, .009f, .504f);
                    s.Rod(IronCast, V(x, y - .04f, -.262f), V(x, y - .04f, -.267f), .016f);
                    s.Rod(WornSteel, V(x, y - .04f, -.266f), V(x, y - .04f, -.274f), .012f, sides: 6);
                    s.Rod(Zinc, V(x, y - .04f, .26f), V(x, y - .04f, .271f), .013f, sides: 6);
                }
                WearMark(s, Oxide, x, side < 0 ? .079f : .613f, -.264f, .024f, .011f, .004f);
            }
            s.Rod(WornSteel, V(0, .932f, .252f), V(0, .932f, .271f), .016f, sides: 6);
            for (int i = 0; i < ShelfY.Length; i++)
            {
                float top = ShelfY[i];
                // Dessus affleurant à ShelfY, sans ferrure dans le volume des caisses.
                s.Box(i % 2 == 0 ? Timber : TimberLight, 0, top - .028f, -.132f, 1.29f, .056f, .261f, .004f);
                s.Box(Timber, 0, top - .028f, .132f, 1.29f, .056f, .261f, .004f);
                s.Box(Zinc, 0, top - .064f, .23f, 1.29f, .022f, .033f);
                s.Box(Enamel, 0, top - .06f, -.24f, 1.29f, .02f, .051f);
                s.Box(WornSteel, 0, top - .052f, -.266f, 1.28f, .004f, .004f);
                float nick = -.52f + i * .238f;
                WearMark(s, WoodWear, nick, top - .017f, -.263f, .153f, .004f, -.004f);
                WearMark(s, Heartwood, nick + .083f, top - .024f, -.263f, .057f, .003f, .001f);
                WearMark(s, Oxide, -.72f * nick, top - .061f, -.266f, .086f, .006f, .003f);
                // Porte-étiquette agrafé dans l'axe de chaque caisse.
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    float center = sign * .31f;
                    s.Box(Zinc, center, top - .031f, -.264f, .118f, .039f, .006f);
                    s.Box(Chalk, center, top - .031f, -.267f, .099f, .025f, .002f);
                    s.Box(IronCast, center - .017f, top - .03f, -.268f, .045f, .004f, .001f);
                }
            }
        }

        static void Crate(Shape s)
        {
            // Fond plein et claire-voie. Les poignées traversent les deux faces courtes.
            s.Box(Heartwood, 0, .013f, 0, .44f, .026f, .39f, .003f);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int end = -1; end <= 1; end += 2)
                {
                    s.Box(Timber, .184f * side, .185f, .158f * end, .044f, .33f, .047f);
                    // Le feuillard replie ses deux ailes sur l'angle du bois.
                    s.Box(IronCast, .193f * side, .181f, .195f * end, .048f, .316f, .006f);
                    s.Box(Zinc, .221f * side, .181f, .171f * end, .006f, .316f, .053f);
                    s.Box(IronCast, .216f * side, .181f, .194f * end, .016f, .316f, .008f);
                    for (int j = 0; j < 3; j++)
                    {
                        float y = .077f + j * .105f;
                        s.Rod(j == 0 ? Oxide : WornSteel, V(.185f * side, y, .197f * end),
                            V(.185f * side, y, .2f * end), .006f, sides: 8);
                    }
                }
                for (int j = 0; j < 3; j++)
                {
                    int tint = j == 1 ? Timber : j == 0 ? TimberLight : Honey;
                    s.Box(tint, .212f * side, .078f + .11f * j, 0, .019f, .104f, .361f, .0025f);
                    if (j < 2) s.Box(tint, 0, .075f + j * .103f, .185f * side, .45f, .098f, .018f, .003f);
                }
                s.Box(TimberLight, .145f * side, .264f, -.185f, .16f, .072f, .018f, .003f);
                s.Box(TimberLight, .145f * side, .264f, .185f, .16f, .072f, .018f, .003f);
                s.Box(Honey, 0, .325f, .185f * side, .45f, .05f, .018f, .006f);
                s.Box(WoodWear, 0, .305f, .185f * side, .124f, .011f, .019f, .004f);
                WearMark(s, Oxide, side * .194f, side < 0 ? .128f : .033f, -.1986f, .028f, .007f, .003f);
            }
            WearMark(s, Heartwood, -.068f, .066f, -.1946f, .157f, .004f, -.008f);
            WearMark(s, WoodWear, -.05f, .071f, -.1946f, .101f, .002f, -.005f);
            WearMark(s, WoodWear, .095f, .202f, -.1946f, .124f, .004f, -.023f);
            WearMark(s, Heartwood, .097f, .197f, -.1946f, .061f, .002f, -.01f);
        }

        static void Chair(Shape s)
        {
            const int cloth = Canvas | 0x68715F, seam = Canvas | 0x414D47;
            // Tubes évasés soudés au cadre. Les embouts restent à hauteur du sol.
            for (int side = -1; side <= 1; side += 2)
            {
                for (int end = -1; end <= 1; end += 2)
                {
                    float x = .234f * side, z = .224f * end;
                    s.Disc(Steel, x, .015f, z, .021f, .03f, .019f);
                    if (Style < 2) s.Disc(Oxide, x, .029f, z, .02f, .006f);
                    s.Rod(Enamel, V(x, .021f, z), V(.19f * side, .409f, .178f * end), .016f, sides: 16);
                    s.Disc(Zinc, .192f * side, .365f, .183f * end, .022f, .025f);
                }
                s.Rod(Enamel, V(.194f * side, .37f, .184f), V(.217f * side, .953f, .235f), .017f, sides: 16);
                if (Style < 3) s.Rod(Zinc, V(.216f * side, .183f, -.204f), V(.216f * side, .183f, .204f), .011f);
                s.Rod(Zinc, V(.193f * side, .379f, -.199f), V(.193f * side, .379f, .197f), .016f);
            }
            s.Rod(Enamel, V(-.207f, .379f, -.19f), V(.207f, .379f, -.19f), .016f);
            s.Rod(Enamel, V(-.212f, .619f, .206f), V(.212f, .619f, .206f), .013f);
            s.Box(Timber, 0, .409f, -.014f, .518f, .039f, .487f, .012f);
            s.Box(seam, 0, .433f, -.022f, .535f, .029f, .5f, .013f);
            s.Box(cloth, 0, .453f, -.022f, .534f, .052f, .499f, .025f);
            // Pièce de toile reprise au bord de l'assise. Le sommet reste à 48 cm.
            s.Panel(Canvas | 0x81816B, V(-.218f, .4798f, -.194f), V(-.208f, .4798f, -.136f),
                V(-.135f, .4798f, -.158f), V(-.128f, .4798f, -.217f));
            for (int i = 0; i < 4; i++)
                s.Box(seam, -.21f + .019f * i, .4795f, -.186f - .005f * i, .01f, .001f, .002f, yaw: 14);
            WearMark(s, WoodWear, .102f, .407f, -.258f, .078f, .004f, -.002f);
            s.Box(TimberLight, 0, .851f, .232f, .55f, .294f, .058f, .022f, pitch: 5);
            // Têtes des boulons traversant le dossier en contreplaqué.
            for (int sign = -1; sign <= 1; sign += 2)
            for (int row = -1; row <= 1; row += 2)
            {
                float x = .214f * sign, y = .85f + .088f * row, z = .261f + .0077f * row;
                s.Rod(WornSteel, V(x, y, z - .004f), V(x, y, z + .005f), .01f, sides: 8);
                s.Box(Steel, x, y, z + .005f, .012f, .002f, .001f, roll: 17 * sign);
            }
            if (Style >= 4) return;
            s.Box(seam, 0, .847f, .197f, .495f, .24f, .041f, .019f, pitch: 5);
            s.Box(cloth, 0, .847f, .186f, .483f, .228f, .04f, .019f, pitch: 5);
            if (Style > 0) return;
            for (int i = -1; i <= 1; i++)
                s.Rod(WornSteel, V(i * .122f, .846f, .169f), V(i * .122f, .846f, .163f), .008f);
        }

        static void Lamp(Shape s)
        {
            // Socle en fonte, mât télescopique et vis papillon.
            s.Disc(Steel, 0, .009f, 0, .194f, .018f, .199f, 40);
            s.Disc(IronCast, 0, .029f, 0, .2f, .024f, .187f, 40);
            s.Disc(Enamel, 0, .05f, 0, .188f, .021f, .106f, 40);
            s.Disc(IronCast, 0, .079f, 0, .071f, .043f, .044f);
            s.Disc(Oxide, 0, .103f, 0, .043f, .007f, .041f);
            s.Disc(Zinc, 0, .404f, 0, .029f, .599f, .026f);
            s.Disc(Steel, 0, .692f, 0, .036f, .061f);
            s.Disc(WornSteel, 0, .723f, 0, .036f, .008f, .03f);
            s.Disc(WornSteel, 0, .982f, 0, .018f, .519f);
            s.Rod(Zinc, V(.024f, .696f, 0), V(.067f, .696f, 0), .009f);
            for (int side = -1; side <= 1; side += 2)
            {
                s.Rod(IronCast, V(.062f, .696f, 0), V(.074f, .696f + .024f * side, 0), .006f, .012f);
                s.Disc(WornSteel, .117f * side, .055f, 0, .01f, .014f, sides: 6);
            }

            // Verrine opaline protégée par une cage sous le réflecteur émaillé.
            s.Disc(Zinc, 0, 1.233f, 0, .024f, .069f, .06f);
            s.Disc(IronCast, 0, 1.265f, 0, .117f, .023f, .122f, 40);
            s.Oval(Glow | 0xFFE6A1, 0, 1.368f, 0, .128f, .1f, .128f, steps: 32);
            const int ribs = 10;
            Vector3 Ray(int n) => R(0, n * 360f / ribs, 0) * Vector3.right;
            for (int n = 0; n < ribs; n++)
            {
                Vector3 bend = Ray(n) * .156f + Vector3.up * 1.311f;
                s.Rod(Zinc, Ray(n) * .106f + Vector3.up * 1.263f, bend, .0045f, sides: 8);
                s.Rod(Zinc, bend, Ray(n) * .183f + Vector3.up * 1.447f, .0045f, sides: 8);
                s.Rod(Zinc, bend, Ray(n + 1) * .156f + Vector3.up * 1.311f, .0037f, sides: 8);
            }
            s.Disc(Chalk, 0, 1.442f, 0, .216f, .012f, .22f, 48);
            s.Disc(Steel, 0, 1.45f, 0, .225f, .014f, .225f, 48);
            s.Disc(Enamel, 0, 1.474f, 0, .224f, .035f, .191f, 48);
            s.Disc(Enamel, 0, 1.515f, 0, .191f, .047f, .103f, 48);
            s.Disc(Enamel, 0, 1.546f, 0, .103f, .015f, .074f, 48);
            s.Disc(IronCast, 0, 1.568f, 0, .061f, .034f, .061f, 32);
            s.Disc(Zinc, 0, 1.591f, 0, .066f, .018f, .045f, 32);
            for (int n = 0; n < ribs; n++)
            {
                var p = Ray(n) * .061f;
                s.Box(Soot, p.x, 1.568f, p.z, .002f, .013f, .011f, yaw: n * 360f / ribs);
            }
            s.Rod(Steel, V(.17f, 1.08f, -.094f), V(.17f, 1.44f, -.094f), .0027f, sides: 8);
            s.Oval(Timber, .17f, 1.08f, -.094f, .012f, .022f, .012f);
        }

        static void Closet(Shape s)
        {
            // Vestiaire double en tôle pliée sur une plinthe en retrait.
            const int paint = 0x66766E, dull = 0x586A63;
            s.Box(IronCast, 0, .084f, 0, 1.66f, .168f, .52f, .008f);
            s.Box(Steel, 0, 1.065f, .029f, 1.786f, 1.836f, .568f, .01f);
            s.Box(Enamel, 0, 1.966f, .016f, 1.80f, .068f, .618f, .009f);
            s.Box(Enamel, 0, .178f, .016f, 1.80f, .062f, .618f, .009f);
            s.Box(Zinc, 0, .214f, -.259f, 1.74f, .015f, .029f);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * .427f;
                int leaf = side < 0 ? paint : 0x61716A;
                s.Box(Enamel, side * .872f, 1.07f, -.268f, .048f, 1.733f, .048f, .005f);
                s.Box(dull, side * .893f, 1.07f, .019f, .01f, 1.727f, .589f);
                s.Box(dull, x, 1.07f, .315f, .843f, 1.68f, .012f);
                for (int k = -1; k <= 1; k += 2)
                {
                    s.Box(Enamel, .898f * side, 1.07f, .014f + .225f * k, .004f, 1.64f, .032f);
                    s.Box(Zinc, x + .366f * k, 1.07f, .321f, .012f, 1.633f, .008f);
                }
                s.Box(dull, x, 1.07f, -.264f, .842f, 1.697f, .036f, .009f);
                s.Box(leaf, x, 1.07f, -.281f, .798f, 1.645f, .012f, .005f);

                // Les ouïes ont une fente sombre et une lèvre inclinée qui reçoit la lumière.
                for (int i = 0; i < 8; i++)
                {
                    float y = i < 5 ? 1.775f - i * .053f : .384f + (i - 5) * .053f;
                    s.Box(Steel, x, y, -.288f, .503f, .028f, .004f);
                    s.Box(Enamel, x, y + .013f, -.297f, .518f, .012f, .03f, pitch: -32);
                    s.Box(dull, x, y + .005f, -.309f, .503f, .006f, .006f);
                }
                for (int i = 0; i < 3; i++)
                {
                    float y = .367f + i * .694f, edge = side * .848f;
                    s.Box(Enamel, edge, y, -.285f, .052f, .088f, .01f);
                    s.Disc(Zinc, edge, y, -.294f, .014f, .121f, sides: 12);
                    s.Disc(i == 0 ? Oxide : WornSteel, edge, y + .041f, -.294f, .015f, .013f);
                }

                // Poignée en U et serrure à barillet. Le tirant s'arrête à Z −0,325.
                float handle = side * .09f;
                s.Box(Enamel, handle, 1.022f, -.29f, .085f, .361f, .014f, .006f);
                s.Disc(Zinc, handle, 1.06f, -.31f, .015f, .232f, sides: 16);
                for (int i = -1; i <= 1; i += 2)
                {
                    float y = 1.06f + i * .106f;
                    s.Rod(Zinc, V(handle, y, -.293f), V(handle, y, -.31f), .015f);
                    s.Oval(Zinc, handle, y, -.31f, .015f, .015f, .015f, steps: 12);
                }
                s.Rod(WornSteel, V(handle, .893f, -.297f), V(handle, .893f, -.305f), .019f);
                s.Box(Soot, handle, .893f, -.3056f, .005f, .02f, .002f);

                // Cartouches 12 et 13, lisibles sans police ni objet de texte.
                s.Box(Zinc, x, 1.368f, -.292f, .226f, .108f, .014f, .005f);
                s.Box(Chalk, x, 1.368f, -.299f, .176f, .076f, .004f);
                for (int i = -1; i <= 1; i += 2)
                    s.Rod(WornSteel, V(x + i * .101f, 1.368f, -.298f), V(x + i * .101f, 1.368f, -.302f), .006f, sides: 6);
                void Digit(float dx, float dy, float w, float h, float angle = 0) =>
                    s.Box(Steel, x + dx, 1.368f + dy, -.3015f, w, h, .0015f, roll: angle);
                Digit(-.021f, 0, .009f, .056f);
                Digit(-.028f, .019f, .019f, .008f, 31);
                for (int i = -1; i <= 1; i++) Digit(.019f, .024f * i, .035f, .008f);
                Digit(.032f, .012f, .009f, .024f);
                Digit(.019f + side * .013f, -.012f, .009f, .024f);

                WearMark(s, WornSteel, side * .174f, 1.105f, -.2876f, .069f, .004f, side * .025f);
                WearMark(s, Oxide, side * .373f, 1.54f, -.2876f, .084f, .007f, -.003f);
                WearMark(s, Oxide, side * .392f, 1.512f, -.2877f, .006f, .061f, .009f);
                WearMark(s, Oxide, side * .726f, .262f, -.2877f, .107f, .009f, .005f);
                WearMark(s, WornSteel, side * .66f, .269f, -.2876f, .042f, .004f, -.001f);
            }
            WearMark(s, Oxide, -.508f, .183f, -.2936f, .178f, .008f, .002f);
            WearMark(s, Zinc, .346f, .291f, -.2876f, .151f, .003f, .022f);
            WearMark(s, WornSteel, .324f, .284f, -.2876f, .088f, .002f, .012f);
        }

        const int IronCast = Rock | 0x393E3D, WornSteel = 0x999D92, Oxide = Rock | 0x87563F,
            Timber = Grain | 0x805F42, TimberLight = Grain | 0x9D7853, WoodWear = Grain | 0xC49B6B;

        // Éclat effilé sur la face avant, deux triangles incorporés au maillage du meuble.
        static void WearMark(Shape s, int tint, float x, float y, float z, float w, float h, float rise)
        {
            float lo = x - .5f * w, hi = x + .5f * w;
            s.Panel(tint, V(lo, y - .5f * h, z), V(lo + .12f * w, y + .12f * rise + .5f * h, z),
                V(hi, y + rise + .16f * h, z), V(hi - .17f * w, y + .83f * rise - .12f * h, z));
        }
    }
}
