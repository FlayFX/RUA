using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Porto
{
    public static partial class Rooms
    {
        // Même couche de rendu pour les meubles et le studio. L'éclairage du joueur
        // reste au-dessus de la dalle sans six passes d'ombres par source ponctuelle.
        internal const uint InteriorLightMask = 1u << 3;
        internal const string FurnishingLightName = "Éclairage du mobilier";
        const int FixtureLimit = 6;
        static readonly (Furnishing item, float distance)[] fixtures = new (Furnishing, float)[FixtureLimit];
        // Les identifiants restent stables lorsque l'invité reçoit un nouvel
        // instantané. Les références de meubles ne survivent pas à une image.
        struct ActiveLamp
        {
            internal int id;
            internal float level;
            internal Furnishing item;
        }
        static readonly ActiveLamp[] lit = new ActiveLamp[FixtureLimit];
        static readonly Light[] portableLights = new Light[FixtureLimit * 2];

        static void MarkInterior(Transform studio)
        {
            foreach (var surface in studio.GetComponentsInChildren<Renderer>(true))
                surface.renderingLayerMask |= InteriorLightMask;
        }

        // Uniquement les objets posés dans l'état partagé. Les fantômes, vignettes,
        // mains et exemplaires du magasin emploient le même modèle sans l'allumer.
        internal static void SetFurnishingLights(World world, Vector3 observer, float night, float elapsed)
        {
            if (!assets) return;
            int count = 0, nearby = 0;
            if (world != null)
            {
                foreach (var item in world.items)
                {
                    if (item.slot != Furnishing.Placed || (item.kind != 3 && item.kind != 6)) continue;
                    float d = (observer - item.pos).sqrMagnitude;
                    if (d >= 24 * 24) continue;
                    nearby++;
                    for (int k = 0; k < FixtureLimit; ++k)
                        if (lit[k].id == item.id) lit[k].item = item;
                    int i = count;
                    while (i > 0 && d < fixtures[i - 1].distance)
                    {
                        if (i < FixtureLimit) fixtures[i] = fixtures[i - 1];
                        --i;
                    }
                    if (i == FixtureLimit) continue;
                    fixtures[i] = (item, d);
                    if (count < FixtureLimit) ++count;
                }
            }

            // Hors budget, libérer le projecteur par un court fondu avant de
            // le réaffecter. Un objet repris ou hors de portée s'éteint aussitôt.
            bool fading = nearby > FixtureLimit;
            for (int k = 0; k < FixtureLimit; ++k)
                if (lit[k].level > 0 && lit[k].level < 1) fading = true;
            float step = fading ? Mathf.Clamp01(elapsed / .12f) : 1f;
            for (int k = 0; k < FixtureLimit; ++k)
            {
                ref var lamp = ref lit[k];
                if (lamp.item == null) { lamp = default; continue; }
                bool selected = false;
                for (int i = 0; i < count; ++i)
                    if (fixtures[i].item.id == lamp.id) { selected = true; break; }
                lamp.level = Mathf.MoveTowards(lamp.level, selected ? 1f : 0f, step);
                if (lamp.level <= 0) lamp = default;
            }
            for (int i = 0; i < count; ++i)
            {
                var candidate = fixtures[i].item;
                fixtures[i] = default;
                int free = -1;
                for (int k = 0; k < FixtureLimit; ++k)
                {
                    if (lit[k].item == candidate) { free = -1; break; }
                    if (lit[k].item == null) free = k;
                }
                if (free >= 0) lit[free] = new ActiveLamp { id = candidate.id, item = candidate, level = step };
            }

            int used = 0;
            for (int i = 0; i < FixtureLimit; ++i)
            {
                var item = lit[i].item;
                if (item == null) continue;
                lit[i].item = null;
                float d = (observer - item.pos).sqrMagnitude;
                // Un peu plus de puissance en plein jour pour rester visible près des vitrages.
                float gain = Mathf.SmoothStep(0f, 1f, lit[i].level) * Mathf.Lerp(1f, .83f, night) * Mathf.InverseLerp(24f, 18f, Mathf.Sqrt(d));
                if (item.kind == 3)
                {
                    // Verrine du lampadaire sous le réflecteur.
                    Emit(used++, item.pos + V(0, 1.368f, 0), 0xFFC273, 2.55f * gain, 3.75f);
                }
                else
                {
                    // Deux hauteurs pour conserver les deux teintes du tube sur le mur et au sol.
                    Vector3 side = Quaternion.Euler(0, item.yaw, 0) * Vector3.right * .077f;
                    Emit(used++, item.pos + V(0, 1.05f, 0) - side, Lagoon, .92f * gain, 2.74f);
                    Emit(used++, item.pos + V(0, .5f, 0) + side, Punch, .69f * gain, 2.35f);
                }
            }
            for (int i = used; i < portableLights.Length; ++i)
            {
                var source = portableLights[i];
                if (source && source.enabled) source.enabled = false;
            }
        }

        static void Emit(int index, Vector3 position, int rgb, float power, float reach)
        {
            var source = portableLights[index];
            if (!source)
            {
                source = portableLights[index] = LightAt(assets.transform, Vector3.zero, rgb, power, reach);
                source.name = FurnishingLightName;
                if (IsLoft) source.GetUniversalAdditionalLightData().renderingLayers = InteriorLightMask;
            }
            Color tint = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
            if (source.transform.position != position) source.transform.position = position;
            if (source.color != tint) source.color = tint;
            if (source.range != reach) source.range = reach;
            if (source.intensity != power) source.intensity = power;
            if (!source.enabled) source.enabled = true;
        }
    }
}
