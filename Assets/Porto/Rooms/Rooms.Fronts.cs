using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        static GameObject grille;
        static readonly Light[] porch = new Light[3];
        static float lastNight;

        public static void SetNight(float night)
        {
            night = Clamp01(night);
            if (lastNight == night || !assets) return;
            lastNight = night;
            for (int i = 0; i < porch.Length; ++i)
            {
                porch[i].enabled = night > .01f;
                porch[i].intensity = night * (i == 2 ? 3.1f : 1.28f);
            }
        }

        // The session controls collision and leaves this open until the local player exits.
        public static void SetClosed(bool closed)
        {
            if (!grille || grille.activeSelf == closed) return;
            grille.SetActive(closed);
            for (int i = 0; i < shopLights.Length; i++)
                shopLights[i].intensity = shopPower[i] * (closed ? .19f : 1);
        }

        static void Lettering(Transform root, string text, float x, float y, float z, float w, float h, int color, float yaw = 0)
        {
            Transform t = Child(root, text, V(x, y, z), yaw);
            var label = t.gameObject.AddComponent<TextMesh>();
            label.font = GameType.Bold;
            label.fontSize = 112;
            label.fontStyle = FontStyle.Normal;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.characterSize = 1;
            label.text = text;
            var renderer = t.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = assets.Letters(label.font, color);
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            Bounds bounds = renderer.localBounds;
            float scale = bounds.size.x > 0 && bounds.size.y > 0
                ? Min(w / bounds.size.x, h / bounds.size.y) : h / 9;
            t.localScale = Vector3.one * scale;
            t.localPosition -= t.localRotation * (bounds.center * scale);
        }

        static void Glazing(Transform root, bool shop)
        {
            if (!assets.glass) return;
            float inner = shop ? 1.46f : 2.032f;
            float outer = shop ? 4.674f : 3.843f;
            float low = shop ? .424f : .835f;
            float high = shop ? 2.59f : 2.746f;
            var s = new Shape();
            for (int k = -1; k <= 1; k += 2)
            {
                var a = V(k * inner, low, .101f);
                var b = V(k * outer, low, .101f);
                var c = V(k * outer, high, .101f);
                var d = V(k * inner, high, .101f);
                s.Panel(Pearl, a, b, c, d);
                s.Panel(Pearl, d, c, b, a);
            }
            var windows = Child(root, "Verre");
            s.Finish(windows);
            var renderer = windows.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = assets.glass;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        static void HomeFront(Transform root)
        {
            int Apricot = Style switch { 2 => 0xB39477, 3 => 0xAF7662, 4 => 0x956659, 5 => 0x605C68, _ => 0xEBA855 };
            var s = new Shape();
            s.Box(Apricot, 0, 3.18f, .1f, 10, .48f, .2f);
            s.Box(Bone, 0, 3.495f, .093f, 10, .20f, .247f);
            s.Box(Milk, 0, 3.402f, .016f, 10, .065f, .16f, .012f);
            s.Box(Bone, 0, 2.805f, .1f, 1.60f, .45f, .2f);
            s.Box(Pine, 0, 2.65f, .067f, 1.67f, .16f, .178f, .018f);
            s.Box(Milk, 0, 2.756f, .028f, 2.18f, .113f, .18f, .018f);
            s.Box(Bone, 0, 2.879f, .041f, 2.04f, .154f, .151f);
            s.Box(Deep, 0, 3.064f, -.034f, 1.08f, .579f, .13f, .038f);
            s.Box(Milk, 0, 3.064f, -.101f, 1.013f, .535f, .024f, .011f);
            s.Box(Blue, 0, 3.064f, -.114f, .969f, .482f, .008f);
            Lettering(root, "12", 0, 3.064f, -.123f, .58f, .377f, Pearl);

            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 2.94f;
                s.Box(Apricot, side * 1.39f, 1.47f, .10f, 1.18f, 2.94f, .20f);
                s.Box(Apricot, side * 4.45f, 1.47f, .10f, 1.10f, 2.94f, .20f);
                s.Box(Apricot, x, .419f, .1f, 1.92f, .838f, .2f);
                s.Box(Apricot, x, 2.839f, .1f, 1.92f, .202f, .2f);
                s.Box(Milk, side * .9f, 1.36f, .076f, .198f, 2.72f, .194f, .015f);
                s.Box(Bone, side * .903f, .235f, .065f, .233f, .47f, .216f, .012f);
                s.Box(Jade, side * .830f, 1.294f, .129f, .061f, 2.588f, .209f);
                s.Box(Milk, side * .391f, 3.06f, -.12f, .08f, .08f, .009f, roll: 45);
                s.Box(Gold, side * .391f, 3.06f, -.126f, .042f, .042f, .01f, roll: 45);
                s.Box(Bone, side * 2.9f, .14f, .04f, 4.198f, .28f, .121f);

                // Cobalt and ochre azulejo frieze between curb and window.
                s.Box(Deep, side * 3, .513f, .002f, 3.998f, .50f, .033f);
                for (int i = 0; Style < 2 && i < 16; i++)
                for (int j = 0; j < 2; j++)
                {
                    float u = side * (1.125f + .25f * i), v = .389f + j * .248f;
                    s.Box(Milk, u, v, -.018f, .243f, .239f, .01f);
                    s.Box(Blue, u, v, -.025f, .147f, .147f, .01f, roll: 45);
                    s.Box(Blue, u, v, -.028f, .147f, .147f, .01f);
                    s.Box(0x82C6C8, u, v, -.032f, .109f, .109f, .01f, roll: 45);
                    s.Box(i % 2 == j ? Milk : Gold, u, v, -.036f, .052f, .052f, .01f);
                }

                // Recessed sash windows and slatted folding shutters.
                s.Box(Milk, x, .806f, .043f, 2.18f, .123f, .36f, .016f);
                s.Box(Milk, x, 2.797f, .043f, 2.2f, .16f, .291f, .018f);
                s.Box(Pine, x, 1.776f, .092f, .077f, 1.924f, .096f);
                s.Box(Pine, x, 2.24f, .092f, 1.95f, .075f, .096f);
                if (Style < 2) s.Box(Milk, x, 1.562f, .092f, 1.95f, .036f, .053f);
                for (int k = -1; k <= 1; k += 2)
                {
                    s.Box(Milk, x + k * .981f, 1.79f, .083f, .114f, 1.913f, .235f);
                    s.Box(Pine, x + k * .904f, 1.79f, .091f, .065f, 1.913f, .098f);
                    s.Box(Pine, x + k * 1.25f, 1.79f, -.035f, .403f, 1.866f, .057f, .011f);
                    for (int slat = 0; Style < 3 && slat < 16; slat++)
                        s.Box(Jade, x + k * 1.25f, .962f + .11f * slat, -.077f, .347f, .085f, .034f, pitch: 19);
                    if (Style >= 4) continue;
                    if (Style >= 2)
                    {
                        s.Box(Bone, x + k * .81f, 1.82f, .245f, .279f, 1.975f, .076f, .037f);
                        continue;
                    }
                    for (int fold = 0; fold < 4; fold++)
                        s.Disc(fold % 2 == 0 ? Milk : Bone, x + k * (.69f + .068f * fold), 1.82f, .245f, .046f, 1.975f, .04f, 10);
                    s.Box(Brass, x + k * .8f, 1.415f, .273f, .28f, .066f, .049f);
                }
                if (Style < 4) s.Rod(Brass, V(x - 1.087f, 2.819f, .243f), V(x + 1.087f, 2.819f, .243f), .022f);
                s.Box(Ink, x, 1.145f, -.096f, 2.035f, .039f, .049f, .01f);
                for (int bar = -6; bar <= 6; bar += Style >= 3 ? 3 : 1)
                    s.Box(Ink, x + bar * .164f, .998f, -.095f, .018f, .28f, .018f);

                // Brass wall lanterns flanking the entrance.
                float lamp = side * 1.239f;
                s.Box(Ink, lamp, 2.01f, -.028f, .228f, .495f, .09f, .027f);
                s.Disc(Glow | 0xFFE0A1, lamp, 2.008f, -.112f, .078f, .34f);
                for (int k = -1; k <= 1; k += 2)
                    s.Disc(Brass, lamp, 2.008f + k * .197f, -.112f, .09f, .054f);
                porch[(side + 1) / 2] = LightAt(root, V(lamp, 2.005f, -.496f), 0xFFD594, 0, 2.69f);
            }
            s.Box(Ink, -.984f, 1.183f, -.046f, .107f, .171f, .034f, .01f);
            s.Oval(Brass, -.984f, 1.183f, -.067f, .025f, .025f, .011f);
            s.Finish(Child(root, "Faïence et persiennes"));
            Door = Child(root, "Porte n° 12", V(0, 0, .12f));
            Solid(Door, V(0, 1.3f, 0), V(1.6f, 2.6f, .12f));
            var door = new Shape();
            door.Box(Pine, 0, 1.296f, 0, 1.60f, 2.592f, .11f);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int j = 0; j < 2; j++)
                {
                    float h = j == 0 ? .746f : 1.18f, y = j == 0 ? .629f : 1.826f;
                    door.Box(Jade, side * .39f, y, -.07f, .605f, h, .049f, .019f);
                    door.Box(Pine, side * .39f, y, -.093f, .515f, h - .096f, .019f, .007f);
                    door.Box(0x165F57, side * .39f, y, -.107f, .45f, h - .164f, .021f, .01f);
                }
            }
            door.Box(Brass, 0, .103f, -.06f, 1.51f, .149f, .029f);
            door.Box(Brass, 0, 1.122f, -.073f, .435f, .105f, .034f, .014f);
            door.Box(Ink, 0, 1.12f, -.093f, .38f, .044f, .01f);
            door.Box(Brass, .669f, 1.107f, -.092f, .102f, .264f, .062f, .021f);
            door.Oval(Brass, .66f, 1.165f, -.156f, .065f, .065f, .062f);
            door.Oval(Ink, .667f, 1.031f, -.124f, .012f, .024f, .009f);
            door.Finish(Door);
        }

        static void ShopFront(Transform root)
        {
            var s = new Shape();
            s.Box(Milk, 0, 3.084f, .1f, 10, 1.032f, .2f);
            // Revers du linteau et des allèges, sans modifier l’enseigne côté rue.
            s.Box(MarketPlaster, 0, 2.991f, .201f, 9.6f, .846f, .006f);
            s.Box(Bone, 0, 3.5f, -.007f, 10, .188f, .127f);
            s.Box(Pine, 0, 3.076f, -.064f, 9.92f, .837f, .19f, .028f);
            s.Box(Jade, 0, 3.113f, -.161f, 9.73f, .68f, .035f, .012f);
            s.Box(Gold, 0, 2.799f, -.185f, 9.7f, .044f, .012f);
            s.Box(Pine, 0, 3.1f, -.392f, 4.266f, .88f, .519f, .066f);
            s.Box(Brass, 0, 3.1f, -.652f, 4.14f, .828f, .034f, .016f);
            s.Box(Pine, 0, 3.1f, -.675f, 4.068f, .76f, .036f, .016f);
            Lettering(root, "F-Market", .414f, 3.1f, -.704f, 2.923f, .686f, Pearl);
            ShopIdentity.Stamp(root,V(-1.425f,3.1f,-.705f),.767f);

            // Potence à deux faces, lisible dans les deux sens de la rue.
            const float blade = 3.73f;
            s.Box(Brass,blade,3.484f,-.78f,.078f,.06f,1.52f,.012f);
            s.Rod(Brass,V(blade,3.104f,-.19f),V(blade,3.478f,-.76f),.022f);
            s.Box(Brass,blade,3.057f,-1.087f,.124f,.837f,.837f,.048f);
            s.Box(Pine,blade,3.057f,-1.087f,.145f,.772f,.772f,.041f);
            for(int k=-1;k<=1;k+=2)
                ShopIdentity.Stamp(root,V(blade+.079f*k,3.057f,-1.087f),.716f,-90*k);

            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 3.064f;
                s.Box(Bone, side * 4.841f, 1.294f, .088f, .318f, 2.59f, .245f);
                s.Box(Jade, x, .192f, .1f, 3.304f, .384f, .20f);
                s.Box(Charcoal, x, .192f, .201f, 3.304f, .384f, .006f);
                s.Box(Ink, x, .405f, .095f, 3.33f, .078f, .252f);
                s.Box(Ink, x, 2.169f, .1f, 3.29f, .071f, .086f);
                for (int j = -1; j <= 1; j++)
                    s.Box(Ink, x + j * 1.612f, 1.453f, .098f, .089f, 2.328f, .143f);
                s.Box(Brass, side * 1.404f, 1.301f, .102f, .04f, 2.60f, .202f);
                s.Box(Pine, side * 1.551f, 1.04f, -.012f, .044f, .763f, .061f, .01f);
                s.Box(Brass, side * 1.551f, 1.04f, -.055f, .026f, .705f, .026f, .01f);
                // Cream and mint canvas over the display windows, suspended from brass stays.
                int stripes = Style >= 4 ? 1 : (Style >= 2 ? 5 : 9);
                float span = 3.249f / stripes;
                for (int j = -stripes / 2; j <= stripes / 2; j++)
                {
                    float u = x + j * span;
                    int canvas = j % 2 == 0 ? 0x38A48F : Milk;
                    s.Box(canvas, u, 2.568f, -.557f, span + .002f, .06f, 1.119f, pitch: -14);
                    s.Box(canvas, u, 2.363f, -1.089f, span + .002f, .178f, .055f, .02f);
                }
                s.Rod(Ink, V(x - 1.62f, 2.405f, -1.066f), V(x + 1.62f, 2.405f, -1.066f), .028f);
                for (int k = -1; k <= 1; k += 2)
                    s.Rod(Brass, V(x + k * 1.527f, 2.109f, 0), V(x + k * 1.527f, 2.4f, -1.057f), .016f);
            }
            s.Box(Brass, 0, 2.579f, .129f, 2.886f, .083f, .271f, .016f);
            s.Box(Ink, 0, 2.61f, -.329f, 2.74f, .088f, .435f, .028f);
            s.Box(Glow | Milk, 0, 2.562f, -.33f, 2.551f, .022f, .273f, .009f);
            porch[2] = LightAt(root, V(0, 2.29f, -.852f), 0xFFEAAD, 0, 3.51f);
            lastNight = -1;
            SetNight(0);
            s.Box(Pine, 0, .01f, .7f, 2.841f, .019f, 1.005f);
            s.Box(Jade, 0, .02f, .7f, 2.731f, .009f, .89f);
            for (int i = -8; Style < 2 && i <= 8; i++) s.Box(Pine, i * .143f, .026f, .7f, .033f, .006f, .847f);
            s.Finish(Child(root, "Vitrines et stores"));
            Shutter(root);
        }

        static void Shutter(Transform root)
        {
            var gate = Child(root, "Grille de fermeture", V(0, 0, .04f));
            var s = new Shape();
            s.Box(Ink, 0, .073f, 0, 2.785f, .146f, .071f, .008f);
            s.Box(Brass, 0, .099f, -.036f, 2.739f, .025f, .007f);
            for (int row = 0; row < 16; row++)
            {
                float y = .14f + row * .15f;
                s.Box(0x465B5F, 0, y, 0, 2.786f, .037f, .049f);
                for (int i = 0; i < 9; i++)
                {
                    float x = (i - 4) * .302f + (row % 2 == 0 ? .075f : -.075f);
                    s.Box(Ink, x, y + .075f, 0, .032f, .184f, .057f);
                }
            }
            s.Box(Brass, 0, 1.42f, -.045f, 1.35f, .608f, .045f, .021f);
            s.Box(0x8D3228, 0, 1.42f, -.071f, 1.298f, .56f, .021f, .01f);
            Lettering(gate, "FERMÉ", 0, 1.496f, -.091f, 1.168f, .304f, Milk);
            Lettering(gate, "7 h – 22 h", 0, 1.282f, -.091f, 1.035f, .173f, Milk);
            s.Finish(gate);
            grille = gate.gameObject;
            grille.SetActive(false);
        }
    }
}
