using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    // Lanterns keep their warm glass at any distance. Only the five nearest
    // useful pools of light use a real point source. No per-frame allocation.
    internal sealed class StreetLights
    {
        const int Budget = 5;
        readonly Light[] lights = new Light[Budget];
        readonly float[] distances = new float[Budget+1];
        readonly int[] nearest = new int[Budget+1];
        readonly List<Vector3> lanterns = new();
        Material bulbs, flats, displays;
        ReflectionProbe reflection;
        Camera viewer;
        float previousNight = -1;

        internal void Lantern(Vector3 position) => lanterns.Add(position);

        internal void Configure(Transform root, Material bulbs, Material flats, Material displays, ReflectionProbe reflection)
        {
            this.bulbs = bulbs;
            this.flats = flats;
            this.displays = displays;
            this.reflection = reflection;
            for (int i=0; i<Budget; ++i)
            {
                var lamp = new GameObject("Lueur de la promenade").AddComponent<Light>();
                lamp.enabled = false;
                lamp.transform.SetParent(root,false);
                lamp.type = LightType.Point;
                lamp.shadows = LightShadows.None;
                lamp.range = 7.8f;
                lamp.color = new Color(1,.734f,.446f);
                lights[i] = lamp;
            }
            SetNight(0);
        }

        internal void SetNight(float night)
        {
            night = Mathf.Clamp01(night);
            if (previousNight != night)
            {
                bulbs.SetColor("_EmissionColor", Color.white*Mathf.Lerp(.24f,2.85f,night));
                if (flats) flats.SetColor("_EmissionColor", new Color(1,.81f,.58f)*night*1.35f);
                if (displays) displays.SetColor("_EmissionColor", new Color(1,.87f,.71f)*Mathf.Lerp(.105f,.57f,night));
                if (reflection) reflection.intensity = Mathf.Lerp(.83f,.13f,night);
                if (night <= .005f)
                    foreach (var light in lights) light.enabled = false;
                previousNight = night;
            }
            if (night <= .005f) return;
            if (!viewer) viewer = Camera.main;
            if (!viewer) return;
            var eye = viewer.transform.position + viewer.transform.forward*2.5f;
            for (int i=0;i<=Budget;i++) distances[i]=24f*24f;
            for (int j=0;j<lanterns.Count;j++)
            {
                float distance = (lanterns[j]-eye).sqrMagnitude;
                if (distance >= distances[Budget]) continue;
                int k=Budget;
                while (k>0 && distance<distances[k-1])
                {
                    distances[k] = distances[k-1];
                    nearest[k] = nearest[k-1];
                    k--;
                }
                distances[k]=distance;
                nearest[k]=j;
            }
            float radius = Mathf.Sqrt(distances[Budget]);
            for (int k=0; k<Budget; k++)
            {
                var light = lights[k];
                // The rank cutoff moves along the street. Crossfade before a
                // source is replaced, rather than snapping at a fixed radius.
                float distance = Mathf.Sqrt(distances[k]);
                float fade = Mathf.SmoothStep(0,1,(radius-distance)/5f);
                if (distance>=24 || fade<.002f)
                {
                    if (light.enabled) light.enabled = false;
                    continue;
                }
                var p = lanterns[nearest[k]];
                if (light.transform.position != p) light.transform.position = p;
                light.intensity = 13.4f*night*fade;
                if (!light.enabled) light.enabled = true;
            }
        }
    }
}
