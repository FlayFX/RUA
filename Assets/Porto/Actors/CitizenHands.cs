using UnityEngine;
using UnityEngine.Rendering;

namespace Porto
{
    // Only the local first-person player needs the extra knuckles and close cuff.
    // Everything is parented to the actor and uses the gameplay camera's projection.
    internal sealed class CitizenHands
    {
        internal sealed class Grip
        {
            internal Transform wrist, knuckles, tips, thumb;
        }

        readonly Grip left = new(), right = new();
        // Repère du modèle au repos : la paume droite regarde vers -X et les doigts vers -Y.
        internal static readonly Quaternion PalmUp = Quaternion.LookRotation(Vector3.right, Vector3.back);
        static readonly Quaternion CarryPose = Quaternion.Euler(-5, -32, 0) * PalmUp;
        internal Transform RightWrist => right.wrist;
        readonly Transform neutral, root;
        readonly Material cloth;
        readonly Texture2D palette;
        readonly Mesh mesh;

        internal CitizenHands(Transform actor, int look)
        {
            neutral = new GameObject("Bras première personne").transform;
            neutral.SetParent(actor, false);
            root = new GameObject("Repère de vue").transform;
            root.SetParent(neutral, false);
            var m = new CitizenModel(look);
            m.ViewArm(root, left, -1);
            m.ViewArm(root, right, 1);
            var render = m.Finish(root, "Manches et mains");
            render.shadowCastingMode = ShadowCastingMode.Off;
            render.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            render.sharedMaterial = cloth = m.Material(out palette);
            mesh = render.sharedMesh;
        }

        internal void SetVisible(bool visible)
        {
            if (neutral.gameObject.activeSelf != visible) neutral.gameObject.SetActive(visible);
        }

        internal void Release()
        {
            if (mesh) Object.Destroy(mesh);
            if (cloth) Object.Destroy(cloth);
            if (palette) Object.Destroy(palette);
        }

        internal void Pose(Camera cam, float cycle, float speed, float reach, bool carrying)
        {
            var actorScale = neutral.parent.lossyScale;
            neutral.localScale = new Vector3(1 / actorScale.x, 1 / actorScale.y, 1 / actorScale.z);
            root.SetPositionAndRotation(cam.transform.position, cam.transform.rotation);
            float tan = Mathf.Tan(.5f * cam.fieldOfView * Mathf.Deg2Rad);
            float scale = .25f * Mathf.Clamp(tan / .70f, .73f, 1.25f);
            root.localScale = Vector3.one * scale;
            float walk = Mathf.SmoothStep(0, 1, speed / 1.6f);
            float run = Mathf.SmoothStep(0, 1, (speed - 1.6f) / 2.9f);
            float down = Mathf.SmoothStep(0, 1, (-cam.transform.forward.y - .4f) * 2);
            float swing = Mathf.Cos((cycle - .03f) * 2 * Mathf.PI) * walk;
            float pulse = Mathf.Sin(Time.time * 2.17f);
            Animate(left, -1);
            Animate(right, 1);

            void Animate(Grip hand, int sign)
            {
                if (sign > 0 && carrying)
                {
                    // Le bras et l'objet partagent le même repère animé. Les rapprocher
                    // ensemble du joueur en grand angle, loin du centre de la visée.
                    float span = tan * cam.aspect;
                    float inset = Mathf.Clamp(1.28f / span, .65f, 1);
                    float across = Mathf.Min(.70f * span, 1.80f) + .014f * swing;
                    float level = -.785f + .012f * pulse + .026f * swing;
                    hand.wrist.localPosition = new Vector3(across, level * tan, 1) * (.112f * inset / scale);
                    hand.wrist.localScale = Vector3.one * inset;
                    // Le poignet amortit le pas avec l'objet. Le pouce reste sur
                    // le côté du socle et les dernières phalanges le soutiennent.
                    float sway = swing * (.65f + .45f * run);
                    hand.wrist.localRotation = CarryPose * Quaternion.Euler(0, sway, .65f * sway);
                    hand.thumb.localRotation = Quaternion.Euler(-11, 0, 5);
                    hand.knuckles.localRotation = Quaternion.Euler(0, 0, -5);
                    hand.tips.localRotation = Quaternion.Euler(0, 0, -12);
                    return;
                }
                if (sign > 0) hand.wrist.localScale = Vector3.one;
                float action = sign > 0 ? reach : 0;
                float lead = sign * swing;
                float rise = walk * .205f + run * .125f + lead * (.15f + run * .13f);
                float x = .74f - run * .07f - .068f * lead + down * .03f;
                float y = -1.55f + .09f*walk + rise + .02f * pulse + down * .12f;
                x = Mathf.Lerp(x, .30f, action);
                y = Mathf.Lerp(y, -.59f, action);
                // Keep fingertips inside the physical radius in front of walls.
                float distance = .135f + .004f * lead;
                hand.wrist.localPosition = new Vector3(sign * x * tan * cam.aspect, y * tan, 1) * (distance / scale);
                var direction = new Vector3(-sign * .42f,
                    Mathf.Lerp(.31f + .12f * run + .07f * lead, .23f, action), 1);
                hand.wrist.localRotation = Quaternion.LookRotation(direction, Vector3.up)
                    * Quaternion.AngleAxis(sign * Mathf.Lerp(94 - run * 13 + 6*lead, 136, action), Vector3.forward)
                    * Quaternion.Euler(-90, 0, 0);
                float curl = (1 - action) * (21 + run * 36 + 2 * pulse);
                hand.thumb.localRotation = Quaternion.Euler(curl * .59f, 0, -sign * curl * .24f);
                hand.knuckles.localRotation = Quaternion.Euler(0, 0, -sign * curl);
                hand.tips.localRotation = Quaternion.Euler(0, 0, -sign * (curl * 1.28f + 5));
            }
        }
    }

    internal sealed partial class CitizenModel
    {
        internal void ViewArm(Transform root, CitizenHands.Grip hand, int s)
        {
            float x = s * Shoulder;
            hand.wrist = Joint(root, "Poignet", x, 871, 0);
            hand.thumb = Joint(hand.wrist, "Pouce", x-s*21, 804, 37);
            hand.knuckles = Joint(hand.wrist, "Articulations", x, 785, 0);
            hand.tips = Joint(hand.knuckles, "Phalanges", x, 757, 0);
            Skin(hand.wrist);
            if (Short)
            {
                Loft(skin, x, .95f, 0, new(861, 28, 32), new(958, 36, 42), new(1062, 46, 53), new(1166, 43, 48));
                ForearmInk(s, x);
            }
            else
            {
                Loft(SleeveColor, x, .94f, 2.6f, new(919, 42, 48), new(932, 54, 60), new(949, 60, 67),
                    new(969, 53, 59, 0, 0, .88f), new(1000, 63, 67), new(1057, 60, 69),
                    new(1123, 65, 75), new(1196, 62, 70));
                Loft(rib, x, .97f, 0, new(877, 39, 44), new(882, 42, 47), new(911, 44, 52), new(923, 47, 54), new(927, 44, 52));
                Loft(top == 0 ? accent : Mix(rib, Ivory, .18f), x, .97f, 0,
                    new(888, 43, 49), new(895, 44, 50));
            }
            Hand(s, x, hand);
        }

        void Hand(int s, float x, CitizenHands.Grip grip = null)
        {
            // In bind pose the thumb points forwards, palm towards the thigh.
            Loft(skin, x, .76f, 0, new(775, 14, 33), new(786, 18, 41), new(806, 20, 44),
                new(830, 22, 41), new(852, 23, 34), new(877, 27, 33), new(900, 28, 34));
            if (!vendor)
            {
                int tattoo = Mix(Ink, skin, .17f);
                // The same ink follows the hand bone in both camera rigs.
                Vector3 Back(float y, float z) => new(x+s*(23+(y-828)*.045f-z*z*.006f), y, z);
                if (s > 0)
                {
                    Seam(tattoo, 2.3f, Back(845, -3), Back(825, -21), Back(803, -4));
                    Seam(tattoo, 2.3f, Back(845, 3), Back(825, 21), Back(803, 4));
                    Seam(tattoo, 3.2f, Back(807, -7), Back(841, 8));
                    for (int i = -1; i <= 1; i += 2)
                    {
                        Seam(tattoo, 1.3f, Back(838, 17*i), Back(825, 28*i), Back(815, 21*i));
                        Oval(tattoo, Back(825, 33*i), 1.7f, 2, 2);
                    }
                    Loft(Brass, x, .9f, 0, new(857, 27, 36), new(861, 30, 39),
                        new(869, 30, 38), new(873, 27, 35));
                    for (int i = 0; i < 14; ++i)
                    {
                        float a = i * Mathf.PI / 7;
                        Seam(0xFFE4A5, 2, new(x+30*Mathf.Sin(a), 861, 39*Mathf.Cos(a)),
                            new(x+30*Mathf.Sin(a+.13f), 869, 39*Mathf.Cos(a+.13f)));
                    }
                }
                else
                {
                    int scar = Mix(skin, Ivory, .35f);
                    Seam(scar, 1.2f, Back(811, -16), Back(824, 1), Back(830, 17));
                    Seam(scar, 1.1f, Back(806, -14), Back(816, 1));
                }
            }
            int nail = Mix(skin, 0xC7948B, .44f);
            if (grip != null) Skin(grip.wrist, grip.thumb, 827, 790);
            Sweep(skin, 15, 17, Vector3.right, new Vector3[] {
                new(x-s*10, 841, 17), new(x-s*16, 825, 26), new(x-s*21, 804, 37),
                new(x-s*25, 785, 47), new(x-s*29, 767, 47), new(x-s*29, 760, 46)
            }, new[] { .72f, 1.12f, .97f, .81f, .71f, .25f });
            if (grip != null)
            {
                Oval(nail, new(x-s*30, 771, 57), 7, 9, 2, -s*12);
                Skin(grip.wrist, grip.knuckles, 797, 775);
                tips = bones.IndexOf(grip.tips);
            }
            for (int i = 0; i < 4; ++i)
            {
                float z = 29 - 19 * i;
                float length = i == 3 ? 55 : i == 1 ? 78 : 71;
                float curl = grip == null ? 27 + i * 2 : 10;
                float startY = 786 + (i == 3 ? 5 : 0);
                float endY = startY - length;
                float baseX = x + s * 3;
                float width = i == 3 ? 8.1f : 9.8f;
                Sweep(skin, width, width * 1.1f, Vector3.forward, new Vector3[] {
                    new(baseX, startY + 9, z), new(baseX, startY - 5, z),
                    new(baseX-s*curl*.18f, startY - length*.40f, z),
                    new(baseX-s*curl*.39f, startY - length*.68f, z*1.08f),
                    new(baseX-s*curl*.78f, endY + 7, z*1.16f), new(baseX-s*curl, endY, z*1.16f)
                }, new[] { .93f, 1.03f, 1, .9f, .81f, .47f });
                if (!vendor && i == (s > 0 ? 0 : 2))
                {
                    int metal = s > 0 ? Brass : Steel;
                    float cx = baseX - s*curl*.12f;
                    Loft(metal, cx, .86f, 0, new(763, 11, 12, z), new(765, 12, 12.4f, z),
                        new(774, 12, 12.4f, z), new(776, 11, 12, z));
                    Oval(metal, new(cx+s*11, 770, z), 4, 9, 9);
                    Oval(Edge, new(cx+s*14, 770, z), 2, 6, 6);
                }
                if (grip != null)
                    Oval(nail, new(baseX+s*2, endY+12, z*1.145f), 2, 7, 5.8f, -s * 13);
            }
            if (grip != null) Skin(grip.wrist);
            if (s < 0)
            {
                Loft(Ink, x, .94f, 0, new(846, 30, 39), new(868, 31, 39));
                Oval(Brass, new(x - 30, 857, 3), 6, 19, 19, n: 14);
                Oval(Ink, new(x - 35, 857, 3), 3, 15, 15, n: 14);
                if (grip != null)
                    Seam(Ivory, 1.5f, new(x-38, 865, 0), new(x-38, 857, 3), new(x-38, 851, 10));
            }
        }
    }
}
