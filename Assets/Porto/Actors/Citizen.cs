using UnityEngine;
using UnityEngine.Rendering;

namespace Porto
{
    // The controller owns translation and heading. This rig is purely visual.
    public sealed class Citizen : MonoBehaviour
    {
        internal sealed class Side
        {
            internal Transform thigh, shin, shoe, arm, elbow, hand, fingers;
        }

        readonly Side left = new(), right = new();
        Transform hips, chest, head, eyes, gaze;
        internal Transform Chest => chest;
        SkinnedMeshRenderer upper, lower;
        Material fabric;
        Texture2D palette;
        Mesh upperMesh, lowerMesh;
        CitizenHands hands;
        Camera view;
        internal bool Carrying { get; set; }
        internal Transform RightWrist => view ? hands.RightWrist : right.hand;
        float cycle, pace, offset, reach, headroom, reachTime = -1;
        public int Look { get; private set; }

        public static Citizen Create(Transform parent, int variant) => Create(parent, variant, Uniform.None);

        // Le tablier reste un costume de scène, hors du vestiaire et des sauvegardes.
        internal enum Uniform { None, Bakery, Brasserie, Advisor, Mail, Workshop, Mechanic, Gardener, Reception, Archivist, DJ }
        internal static Citizen Create(Transform parent, int variant, Uniform uniform)
        {
            if (variant != 1 && !Wardrobe.IsValid(variant)) variant = 0;
            var actor = new GameObject(variant == 1 ? "Vendeur" : "Habitant").AddComponent<Citizen>();
            actor.transform.SetParent(parent, false);
            actor.Look = variant;
            actor.cycle = Mathf.Repeat((variant % 997) * .618034f, 1);
            actor.offset = actor.cycle * 17;
            actor.Dress(uniform);
            actor.Pose(0, false);
            return actor;
        }

        internal bool Dancing { get; set; }
        bool mixing;
        void Dress(Uniform uniform)
        {
            mixing=uniform==Uniform.DJ;
            var m = new CitizenModel(Look, uniform);
            hips = m.Joint(transform, "Bassin", 0, 940, 0);
            chest = m.Joint(hips, "Buste", 0, 1030, 0);
            head = m.Joint(chest, "Tête", 0, 1544, 16);
            eyes = m.Joint(head, "Paupières", 0, 1650, 115);
            gaze = m.Joint(eyes, "Regard", 0, 1650, 115);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                var side = sign < 0 ? left : right;
                float x = sign * 99;
                side.thigh = m.Joint(hips, "Cuisse", x, 940, 0);
                side.shin = m.Joint(side.thigh, "Genou", x, 520, 0);
                side.shoe = m.Joint(side.shin, "Cheville", x, 100, 0);
                x = sign * m.Shoulder;
                side.arm = m.Joint(chest, "Épaule", x, 1435, 0);
                side.elbow = m.Joint(side.arm, "Coude", x, 1135, 0);
                side.hand = m.Joint(side.elbow, "Poignet", x, 871, 0);
                side.fingers = m.Joint(side.hand, "Doigts", x, 782, 0);
            }

            m.Trousers(hips);
            m.Leg(-1, left);
            m.Leg(1, right);
            lower = m.Finish(transform, "Jambes");
            m.Jacket(chest);
            m.Sleeve(-1, left);
            m.Sleeve(1, right);
            m.Portrait(head, eyes, gaze);
            upper = m.Finish(transform, "Portrait et tenue");
            fabric = m.Material(out palette);
            lower.sharedMaterial = upper.sharedMaterial = fabric;
            upperMesh = upper.sharedMesh;
            lowerMesh = lower.sharedMesh;
            float h = m.Slim ? .94f : Look == 1 ? .975f : 1f;
            float w = m.Broad ? 1.06f : 1f;
            transform.localScale = new Vector3(w, h, w);
            headroom = Mathf.Max(0, m.TopHeight - 1.82f - 1.28f * (1-h));
        }

        void OnDestroy()
        {
            hands?.Release();
            if (upperMesh) Destroy(upperMesh);
            if (lowerMesh) Destroy(lowerMesh);
            if (fabric) Destroy(fabric);
            if (palette) Destroy(palette);
        }

        public void Reach() => reachTime = Time.time;

        void LateUpdate()
        {
            if (view && hands != null) hands.Pose(view, cycle, pace, reach, Carrying);
        }

        public void Pose(float speed, bool firstPerson, bool seated = false, Camera camera = null, bool crouched = false)
        {
            view = firstPerson ? camera : null;
            if (view && hands == null) hands = new CitizenHands(transform, Look);
            hands?.SetVisible(view != null);
            float elapsed = Time.time - reachTime;
            reach = Mathf.SmoothStep(0, 1, elapsed / .18f) * Mathf.SmoothStep(1, 0, (elapsed - .24f) / .27f);
            // Preserve the character's complete shadow when looking through their eyes.
            var mode = firstPerson ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
            if (upper.shadowCastingMode != mode) upper.shadowCastingMode = mode;
            float dt = Time.deltaTime;
            pace = seated ? 0 : Mathf.Lerp(pace, Mathf.Clamp(speed, 0, 6), 1 - Mathf.Exp(-16 * dt));
            float walk = Mathf.SmoothStep(0, 1, pace / 1.1f);
            bool squat = crouched && !seated;
            float run = squat ? 0 : Mathf.SmoothStep(0, 1, (pace - 1.8f) * .43f);
            float hz = squat ? 1.22f + .28f * pace : .69f + .205f * pace + .16f * run;
            cycle = Mathf.Repeat(cycle + dt * hz * Mathf.Clamp01(pace * 8), 1);
            float t = Time.time + offset;
            float breath = Mathf.Sin(t * 2.17f);
            float stride = Mathf.Cos(cycle * 2 * Mathf.PI) * walk;
            float sway = Mathf.Sin(cycle * 2 * Mathf.PI) * walk;
            float idle = Mathf.Sin(t * 1.32f) * (1 - walk);
            // Settle the weight on one leg. The other foot rests a little
            // farther forward and the shoulders counterbalance the hips.
            float relax = seated || Look == 1 ? 0 : 1 - walk;
            float shift = relax * ((Look & 1) == 0 ? 1 : -1);
            float glanceAt = Mathf.Repeat(t, 8.9f);
            float glance = Mathf.SmoothStep(0, 1, (glanceAt - 2) * 3) * Mathf.SmoothStep(1, 0, (glanceAt - 3.7f) * 2);
            glance *= (Look == 1 ? .35f : 1) * (1 - run);
            float y = seated ? .568f : .934f - walk * (.014f + stride * stride * .042f)
                - run * (.013f + Mathf.Sin(4 * Mathf.PI * cycle) * .046f);
            // Keep the feet planted as the hips settle behind the ankles.
            // Account for taller hairstyles and hats below the 1.28 m capsule.
            float back = squat ? .218f : 0;
            // Sur la piste les genoux suivent le rythme sans faire glisser les pieds.
            float pulse=Dancing?Mathf.Sin(12.36f*Time.time+.14f*offset):0;
            float rock=Dancing?Mathf.Sin(6.18f*Time.time+.24f*offset):0;
            if(Dancing)y-=.049f+.032f*pulse;
            if (squat) y = .449f - .021f*stride*stride - headroom;
            hips.localPosition = new Vector3(.011f*sway + idle*.006f + .019f*shift, y, -back);
            chest.localRotation = Quaternion.Euler((squat ? 27 : 2) + .8f*breath + 10*run, 8 * stride + 1.5f*idle + shift*4.5f, -2*sway - idle + shift*2);
            head.localRotation = Quaternion.Euler((squat ? -24 : -1) - 8 * run + Mathf.Sin(t * 1.72f) - breath,
                2 * idle + glance*11 - shift*4 - 7*stride, 1.8f*sway + .9f*idle - shift*1.4f);
            if(Dancing)
            {
                chest.localRotation=Quaternion.Euler(6+4*pulse,13*idle,7*rock);
                head.localRotation=Quaternion.Euler(-6+6*pulse,6*glance,-4*rock);
            }
            if(mixing)
            {
                float beat=Mathf.Sin(t*6.18f);
                chest.localRotation=Quaternion.Euler(18+1.4f*beat,4*idle,2*shift);
                head.localRotation=Quaternion.Euler(13+3*beat,-7*glance,1.7f*idle);
            }
            gaze.localPosition = new Vector3(.0019f*glance + .00055f*Mathf.Sin(2.1f*t), .00047f*breath, 0);
            float blink = Mathf.Abs(Mathf.Repeat(t, 3.85f) - 2);
            eyes.localScale = new Vector3(1, Mathf.SmoothStep(.05f, 1, blink / .093f), 1);

            float stance = squat ? .43f : Mathf.Lerp(.50f, .265f, run);
            float stepDistance = Mathf.Min(squat ? .235f : .40f, pace * stance / (2 * hz));
            Animate(left, -1, cycle);
            Animate(right, 1, Mathf.Repeat(cycle + .5f, 1));

            void Animate(Side side, int s, float p)
            {
                // One planted phase at ground speed, then lift, toe-off and heel strike.
                float swing = Mathf.Clamp01((p - stance) / (1 - stance));
                float lift = Mathf.Sin(swing * Mathf.PI);
                float forward = p < stance ? 1 - 2 * p / stance : -Mathf.Cos(swing * Mathf.PI);
                float z = seated ? .462f : stepDistance * forward + back - s * (squat ? .060f : .062f) * shift;
                float pitch = walk * (-12 * Mathf.Max(0, forward * 3 - 2) +
                    (17 + 12 * run) * Mathf.Max(0, -forward * 2 - 1) + (11 + 19 * run) * lift);
                if (squat) pitch *= .55f;
                float r = pitch * Mathf.Deg2Rad;
                float cos = Mathf.Cos(r), sin = Mathf.Sin(r);
                // Contact switches from the flat tread to the rounded toe at push-off.
                float ankle = Mathf.Max(.100f * cos + (r > 0 ? .171f : -.077f) * sin,
                    .092f * cos + (r > 0 ? .191f : -.093f) * sin)
                    + walk * lift * lift * (squat ? .048f : .077f + run * .178f);
                // Analytical two-link solve in the sagittal plane. Positive X folds the calf back.
                float dy = y - ankle;
                float maxReach = Mathf.Sqrt(Mathf.Max(0, .839f * .839f - dy * dy));
                z = Mathf.Clamp(z, -maxReach, maxReach);
                float knee = Mathf.Acos(Mathf.Clamp01(Mathf.Sqrt(dy * dy + z * z) / .84f)) * Mathf.Rad2Deg;
                float thigh = -Mathf.Atan2(z, dy) * Mathf.Rad2Deg - knee;
                side.thigh.localRotation = Quaternion.Euler(thigh, squat ? s*10 : 0, s * (1.8f - walk + 1.5f * relax) + shift * 1.35f);
                side.shin.localRotation = Quaternion.Euler(2 * knee, 0, 0);
                side.shoe.localRotation = Quaternion.Inverse(side.thigh.localRotation * side.shin.localRotation)
                    * Quaternion.Euler(pitch, s * (6 + 3 * relax), 0);

                if(Dancing)
                {
                    float liftArm=(s==1&&Look%2==0)?Mathf.SmoothStep(0,1,.65f+.65f*idle):0;
                    side.arm.localRotation=Quaternion.Euler(-21-12*s*rock-98*liftArm,0,s*(19+6*pulse));
                    side.elbow.localRotation=Quaternion.Euler(-57+20*s*rock+23*liftArm,0,-s*15);
                    side.hand.localRotation=Quaternion.Euler(6*pulse,-s*27,s*7);
                    side.fingers.localRotation=Quaternion.Euler(0,0,-s*22);
                    return;
                }
                if(mixing)
                {
                    // Une main sur la tranche de mixage, l’autre sur le disque.
                    float f=Mathf.Sin(t*1.57f+s);
                    side.arm.localRotation=Quaternion.Euler(-14+3*f,s*6,s*(6+f));
                    side.elbow.localRotation=Quaternion.Euler(-23-4*f,-s*4,s*(s>0?22:-23));
                    side.hand.localRotation=Quaternion.Euler(4*f,-s*65,-s*10);
                    side.fingers.localRotation=Quaternion.Euler(0,0,-s*(18+6*f));
                    return;
                }
                if (s > 0 && Carrying)
                {
                    // Écarter le coude pour que l'objet reste visible de dos.
                    // La paume reste horizontale, même en position accroupie.
                    side.arm.localRotation = Quaternion.Euler(-7 + stride * 3, 0, 30 + breath);
                    side.elbow.localRotation = Quaternion.Euler(-82 - stride * 3, 0, 10);
                    var bendToWrist = chest.localRotation * side.arm.localRotation * side.elbow.localRotation;
                    side.hand.localRotation = Quaternion.Inverse(bendToWrist) * CitizenHands.PalmUp;
                    side.fingers.localRotation = Quaternion.identity;
                    return;
                }

                float shoulder = seated ? -27 : 7 - s * stride * (23 + 16 * run) + breath * 1.3f + 1.8f*idle + 6*s*shift;
                float bend = seated ? -62 : -19 - 52 * run + s * 6 * stride + s * 4 * shift;
                float wrist = seated ? -s * 71 : s * (12 - 30 * run);
                if (squat)
                {
                    shoulder = -6 - s*stride*16;
                    bend = -58 + s*stride*5;
                    wrist = -s*40;
                }
                if (Look == 1)
                {
                    shoulder = -20 + breath * 1.1f;
                    bend = -56 - breath;
                    wrist = -s * 74;
                }
                if (s > 0 && reach > 0)
                {
                    shoulder = Mathf.Lerp(shoulder, -58, reach);
                    bend = Mathf.Lerp(bend, -38, reach);
                    wrist = Mathf.Lerp(wrist, -68, reach);
                }
                side.arm.localRotation = Quaternion.Euler(shoulder, 0, s * ((squat ? 14 : 7) + 2*run + .8f * idle) - shift * 1.7f);
                side.elbow.localRotation = Quaternion.Euler(bend, 0, -s * 6);
                side.hand.localRotation = Quaternion.Euler(-4 + s * 5 * stride, wrist, -s * 3);
                float fist = (5 + 39*run) * (s > 0 ? 1-reach : 1);
                side.fingers.localRotation = Quaternion.Euler(0, 0, -s * fist);
            }
        }
    }
}
