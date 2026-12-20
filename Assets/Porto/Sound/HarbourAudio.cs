using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace Porto
{
    // Tout le son est local au joueur. Un seul Mix par image, y compris
    // dans les menus. Aucune modification du volume global ni de la simulation.
    internal sealed class HarbourAudio : IDisposable
    {
        readonly GameObject root;
        readonly List<AudioClip> owned = new List<AudioClip>(36);
        readonly Random random = new Random();
        readonly AudioSource[] loops, actions = new AudioSource[3], feet = new AudioSource[2];
        readonly AudioSource wildlife;
        readonly float[] levels;
        readonly AudioClip[][] effects;
        readonly int[] lastTake;
        readonly double[] cooldown;
        Cue? action, step;
        float actionLevel, stepLevel, focusLevel, wildlifeLevel, master = -1;
        double nextCall, nextStep;
        int foot;
        bool disposed;

        internal HarbourAudio(GameObject owner)
        {
            root = new GameObject("Les quais · son");
            root.transform.SetParent(owner.transform, false);
            var beds = (Bed[])Enum.GetValues(typeof(Bed));
            loops = new AudioSource[beds.Length];
            levels = new float[beds.Length];
            foreach (Bed bed in beds)
            {
                var source = loops[(int)bed] = Source();
                source.clip = Clip(bed.ToString(), HarbourSynth.Loop(bed), HarbourSynth.BedRate, HarbourSynth.Channels(bed));
                source.loop = true;
                if (source.clip) source.Play();
            }
            var cues = (Cue[])Enum.GetValues(typeof(Cue));
            effects = new AudioClip[cues.Length][];
            lastTake = new int[cues.Length];
            cooldown = new double[cues.Length];
            foreach (Cue cue in cues)
            {
                int count = HarbourSynth.Takes(cue);
                var takes = effects[(int)cue] = new AudioClip[count];
                lastTake[(int)cue] = random.Next(count);
                for (int i = 0; i < count; i++)
                    takes[i] = Clip(cue.ToString() + i, HarbourSynth.Effect(cue, i), HarbourSynth.EffectRate, 1);
            }
            for (int i = 0; i < actions.Length; i++) actions[i] = Source();
            for (int i = 0; i < feet.Length; i++) feet[i] = Source();
            wildlife = Source();
            nextCall = Time.unscaledTimeAsDouble + Range(4, 8);
        }

        AudioSource Source()
        {
            var source = root.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.volume = 0;
            source.spatialBlend = 0;
            source.dopplerLevel = 0;
            return source;
        }

        AudioClip Clip(string name, float[] data, int rate, int channels)
        {
            var clip = AudioClip.Create(name, data.Length / channels, channels, rate, false);
            if (!clip) return null;
            owned.Add(clip);
            return clip.SetData(data, 0) ? clip : null;
        }

        static int Priority(Cue cue) => cue switch
        {
            Cue.Click => 0, Cue.Denied => 3, Cue.Wake => 2, _ => 1
        };

        // Le bouton, le résultat de l'action et le message peuvent arriver
        // ensemble. Une seule réponse sonore, indépendante du bruit des pas.
        internal void Play(Cue cue, float strength = 1)
        {
            if (disposed || strength <= 0) return;
            if (HarbourSynth.IsStep(cue))
            {
                step = cue;
                stepLevel = Mathf.Clamp01(strength);
            }
            else if (!action.HasValue || Priority(cue) >= Priority(action.Value))
            {
                action = cue;
                actionLevel = Mathf.Clamp01(strength);
            }
        }

        float Range(float min, float max) => min + (max - min) * (float)random.NextDouble();

        void Strike(AudioSource source, Cue cue, float level, float spread, float pan)
        {
            int key = (int)cue;
            var takes = effects[key];
            int take = takes.Length == 1 ? 0 : (lastTake[key] + random.Next(1, takes.Length)) % takes.Length;
            lastTake[key] = take;
            source.pitch = Range(1 - spread, 1 + spread);
            source.panStereo = pan;
            if (takes[take]) source.PlayOneShot(takes[take], level * Range(.88f, 1));
        }

        void Dispatch(double now, bool shop)
        {
            if (step.HasValue && now >= nextStep)
            {
                Cue surface = shop && step.Value == Cue.IndoorStep ? Cue.TileStep : step.Value;
                Strike(feet[foot], surface, stepLevel, .055f, foot == 0 ? -.065f : .065f);
                foot ^= 1;
                nextStep = now + .16;
            }
            step = null;
            if (!action.HasValue) return;
            Cue cue = action.Value;
            action = null;
            if (now < cooldown[(int)cue]) return;
            foreach (AudioSource source in actions)
            {
                if (source.isPlaying) continue;
                Strike(source, cue, actionLevel, cue == Cue.Wake ? .008f : .036f, 0);
                cooldown[(int)Cue.Click] = now + .09;
                if (cue != Cue.Click)
                    cooldown[(int)cue] = now + (cue == Cue.Wake || cue == Cue.Sleep ? 1.4 : cue == Cue.Denied ? .27 : .13);
                break;
            }
        }

        internal float Ambience {get;set;}=1;
        void Blend(Bed bed, float target, float amount)
        {
            int i = (int)bed;
            levels[i] = Mathf.Lerp(levels[i], target, amount);
            if (Mathf.Abs(target - levels[i]) < .0001f) levels[i] = target;
            loops[i].volume = master * levels[i] * Ambience;
        }

        // day, focus et quay sont des poids de 0 à 1. Le gain des préférences
        // reste appliqué aux sons déjà lancés, même en pause ou en arrière-plan.
        internal void Mix(float gain, float day, bool home, bool shop, bool menu, bool paused,
                          float focus = 1, float quay = 0)
        {
            if (disposed) return;
            double now = Time.unscaledTimeAsDouble;
            float dt = Mathf.Min(Time.unscaledDeltaTime, .15f);
            focusLevel = Mathf.Lerp(focusLevel, Mathf.Clamp01(focus), 1 - Mathf.Exp(-15 * dt));
            if (Mathf.Abs(focusLevel - focus) < .0001f) focusLevel = Mathf.Clamp01(focus);
            float volume = float.IsNaN(gain) ? 0 : Mathf.Clamp01(gain) * focusLevel;
            if (master != volume)
            {
                master = volume;
                foreach (AudioSource source in actions) source.volume = master;
                foreach (AudioSource source in feet) source.volume = master;
            }
            day = Mathf.Clamp01(day);
            quay = Mathf.Clamp01(quay);
            bool inside = home || shop;
            float amount = 1 - Mathf.Exp(-5.5f * dt);
            float bed = paused ? .28f : menu ? .47f : 1;
            // Les rafales et la circulation s'éloignent à des rythmes différents
            // de ceux des boucles. Le clapot prend le relais en bout de rue.
            float breeze = .81f + .12f * (float)Math.Sin(now * .39) + .07f * (float)Math.Sin(now * .95);
            float traffic = (.82f + .18f * (float)Math.Sin(now * .25)) *
                            (inside ? (shop ? .37f : .22f) : 1 - .52f * quay);
            Blend(Bed.Palms, bed * breeze * (inside ? .085f : .68f + .32f * day), amount);
            Blend(Bed.Street, bed * traffic * (.24f + .76f * day), amount);
            Blend(Bed.Canal, bed * (inside ? .025f : .17f + .83f * quay), amount);
            Blend(Bed.Room, bed * (home ? 1 : shop ? .56f : 0), amount);
            Blend(Bed.Fan, shop ? bed : 0, amount);

            wildlifeLevel = Mathf.Lerp(wildlifeLevel, inside || paused || menu ? 0 : 1, amount);
            wildlife.volume = wildlifeLevel * master * Ambience;
            if (now >= nextCall)
            {
                if (master > 0 && !inside && !paused && !menu)
                {
                    Cue call = day < .35f ? Cue.Crickets : random.NextDouble() < .16f + .57f * quay ? Cue.Gull : Cue.Sparrow;
                    Strike(wildlife, call, 1, .085f, Range(-.48f, .48f));
                }
                nextCall = now + Range(9, 23);
            }
            if (master > 0) Dispatch(now, shop);
            else action = step = null;
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            if (root)
            {
                root.SetActive(false);
                UnityEngine.Object.Destroy(root);
            }
            foreach (var clip in owned)
                if (clip) UnityEngine.Object.Destroy(clip);
            owned.Clear();
        }
    }
}
