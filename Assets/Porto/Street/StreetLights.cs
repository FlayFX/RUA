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
        ReflectionProbe reflection, motorProbe;
        Camera viewer;
        float previousNight = -1;

        // Deux spots partagés entre les vitrines, orientés vers le fond.
        readonly List<(Vector3 position,Quaternion rotation,bool cool)> showrooms = new();
        readonly Light[] spots = new Light[2];
        internal void Showcase(Vector3 p,Vector3 direction,bool cool)
            =>showrooms.Add((p,Quaternion.LookRotation(direction-Vector3.up*.72f),cool));

        void ShopLights(bool enabled)
        {
            if(showrooms.Count==0)return;
            if(!viewer)viewer=Camera.main;
            if(!enabled||!viewer)
            {
                foreach(var spot in spots)if(spot.enabled)spot.enabled=false;
                return;
            }
            Vector3 eye=viewer.transform.position;
            float d0=18,d1=18,d2=18;
            int a=0,b=0;
            for(int k=0;k<showrooms.Count;k++)
            {
                float d=Vector3.Distance(eye,showrooms[k].position);
                if(d>=d2)continue;
                if(d>=d1){ d2=d;continue; }
                d2=d1;
                if(d<d0){d1=d0;b=a;d0=d;a=k;}
                else{d1=d;b=k;}
            }
            for(int i=0;i<2;i++)
            {
                var spot=spots[i];
                float distance=i==0?d0:d1;
                float fade=Mathf.SmoothStep(0,1,(d2-distance)*.28f);
                if(fade<.002f){if(spot.enabled)spot.enabled=false;continue;}
                var model=showrooms[i==0?a:b];
                if(spot.transform.position!=model.position)
                {
                    spot.transform.SetPositionAndRotation(model.position,model.rotation);
                    spot.color=model.cool?new Color(.91f,.961f,1):new Color(1,.879f,.721f);
                }
                spot.intensity=fade*6.4f;
                if(!spot.enabled)spot.enabled=true;
            }
        }

        internal void Lantern(Vector3 position) => lanterns.Add(position);

        internal void Configure(Transform root, Material bulbs, Material flats, Material displays,
                                ReflectionProbe reflection, ReflectionProbe motorProbe)
        {
            this.bulbs = bulbs;
            this.flats = flats;
            this.displays = displays;
            this.reflection = reflection;
            this.motorProbe = motorProbe;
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
            if(showrooms.Count>0)
                for(int i=0;i<spots.Length;i++)
                {
                    var spot=spots[i]=new GameObject("Éclairage des vitrines").AddComponent<Light>();
                    spot.enabled=false;
                    spot.transform.SetParent(root,false);
                    spot.type=LightType.Spot;
                    spot.shadows=LightShadows.None;
                    spot.range=4.65f;
                    spot.spotAngle=127;
                    spot.innerSpotAngle=75;
                }
            SetNight(0,false);
        }

        internal void SetNight(float night,bool lamps)
        {
            ShopLights(lamps);
            night = Mathf.Clamp01(night);
            if (previousNight != night)
            {
                bulbs.SetColor("_EmissionColor", Color.white*Mathf.Lerp(.24f,2.85f,night));
                if (flats) flats.SetColor("_EmissionColor", new Color(1,.81f,.58f)*night*1.35f);
                if (displays) displays.SetColor("_EmissionColor", new Color(1,.87f,.71f)*Mathf.Lerp(.105f,.57f,night));
                if (reflection) reflection.intensity = Mathf.Lerp(.83f,.13f,night);
                if (motorProbe) motorProbe.intensity = Mathf.Lerp(.64f,.12f,night);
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
