using System;

namespace Porto
{
    internal enum Cue
    {
        Click, Denied, OutdoorStep, IndoorStep, Object, Buy, Key, Deposit, Sleep, Wake,
        TileStep, Sparrow, Gull, Crickets
    }

    internal enum Bed { Palms, Street, Canal, Room, Fan }

    // Génération au chargement uniquement. Les recettes restent indépendantes
    // d'Unity pour contrôler les échantillons et les raccords hors du jeu.
    internal sealed class HarbourSynth
    {
        internal const int EffectRate = 24000;
        internal const int BedRate = 16000;
        const double Tau = 2 * Math.PI;
        readonly int rate;
        readonly float[] pcm;
        uint state;

        HarbourSynth(int rate, int samples, int seed)
        {
            this.rate = rate;
            pcm = new float[samples];
            state = (uint)seed;
        }

        // Générateur local. La création des sons ne modifie aucun tirage du jeu.
        float White()
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return unchecked((int)state) * (1f / 2147483648f);
        }

        static float Ramp(float x) => x >= 1 ? 1 : x * x * (3 - 2 * x);

        // Bruit filtré. Seuils en Hz, montée et descente en fractions de la durée.
        void Brush(float at, float length, float level, float low, float high,
                   float rise = .08f, float fall = .91f)
        {
            int start = (int)(at * rate), n = (int)(length * rate);
            int end = Math.Min(pcm.Length, start + n);
            float up = 1f / (n * rise), down = 1f / (n * fall);
            float a = 1 - (float)Math.Exp(-Tau * high / rate);
            float b = 1 - (float)Math.Exp(-Tau * low / rate);
            float x = 0, y = 0, z = 0;
            level /= (float)Math.Sqrt(a);
            for (int i = start; i < end; i++)
            {
                x += a * (White() - x);
                y += a * (x - y);
                z += b * (y - z);
                float env = Ramp((i - start) * up) * Ramp((start + n - i) * down);
                pcm[i] += (y - z) * level * env;
            }
        }

        // Une résonance amortie. La frappe peut partir plus haut que le corps.
        void Mode(float at, float hz, float decay, float level, float bend = 0, float attack = .001f)
        {
            int start = (int)(at * rate), end = Math.Min(pcm.Length, start + (int)(7 * decay * rate));
            float up = 1 / (attack * rate);
            double phase = 0, step = Tau * hz / rate;
            double env = 1, damping = Math.Exp(-1 / (decay * rate));
            for (int i = start; i < end; i++)
            {
                phase += step * (1 + bend * env * env);
                pcm[i] += (float)(Math.Sin(phase) * env) * level * Ramp((i - start) * up);
                env *= damping;
            }
        }

        void Wood(float at, float hz, float level)
        {
            Mode(at, hz, .026f, level, .28f);
            Mode(at, hz * 2.17f, .017f, level * .58f, .07f);
            Mode(at, hz * 4.3f, .009f, level * .29f);
            Brush(at, .034f, level * 1.55f, 350, 2400, .035f);
        }

        void Brass(float at, float hz, float level, float decay)
        {
            Brush(at, .016f, level * 1.7f, 1500, 5600);
            Mode(at, hz, decay, level);
            Mode(at, hz * 1.013f, decay * .52f, level * .48f);
            Mode(at, hz * 2.64f, decay * .36f, level * .45f);
        }

        // Les deux contacts de la semelle sont décalés à chaque prise.
        void Step(Cue cue)
        {
            bool board = cue == Cue.IndoorStep, tile = cue == Cue.TileStep;
            float toe = .066f + White() * .015f, hz = (board ? 142 : 103) + White() * 12;
            float grit = board ? .38f : tile ? .55f : 1;
            Brush(0, .088f, .49f, 420, 1850, .38f, .55f);
            Brush(.016f, .076f, 1.35f, 95, 545);
            Mode(.017f, hz, .028f, .54f, .53f, .003f);
            Brush(toe, .115f, .91f, 115, 870);
            Brush(toe, .132f, grit * .49f, 935, 3600, .18f, .8f);
            if (board) Wood(.02f, hz * 1.59f, .28f);
            if (tile) Mode(.019f, 918, .021f, .2f);
            for (int i = 0; i < 9; i++)
                Brush(.086f + .061f * White(), .009f, grit * .4f, 1200, 4900);
            // Premières réflexions proches dans les deux pièces.
            if (board || tile)
                for (int i = pcm.Length - 1; i >= 303; i--)
                {
                    pcm[i] += pcm[i - 303] * (tile ? .25f : .14f);
                    if (i >= 702) pcm[i] -= pcm[i - 702] * .085f;
                }
        }

        // Courbe de hauteur et souffle d'un appel au loin.
        void Call(float at, float length, float hz, float sweep, float arch, float level)
        {
            int start = (int)(at * rate), n = (int)(length * rate);
            double phase = 0;
            for (int j = 0; j < n && start + j < pcm.Length; j++)
            {
                float t = j / (float)n;
                float f = hz + sweep * t + arch * 4 * t * (1 - t);
                phase += Tau * f * (1 + .017 * Math.Sin(36 * t)) / rate;
                double body = Math.Sin(phase) + .22 * Math.Sin(2 * phase) + .09 * Math.Sin(3 * phase);
                pcm[start + j] += (float)body * level * Ramp(t * 5) * Ramp((1 - t) * 2);
            }
            Brush(at, length, level * .36f, hz * .7f, hz * 1.6f, .25f, .65f);
        }

        float Paint(Cue cue, int take)
        {
            switch (cue)
            {
                case Cue.OutdoorStep:
                case Cue.IndoorStep:
                case Cue.TileStep:
                    Step(cue);
                    return cue == Cue.OutdoorStep ? .143f : .122f;
                case Cue.Click:
                    Wood(0, 524, .75f);
                    Brush(.017f, .026f, .53f, 570, 3100);
                    return .12f;
                case Cue.Denied:
                    Wood(0, 248, .9f);
                    Wood(.081f, 172, 1);
                    return .165f;
                case Cue.Object:
                    Brush(0, .11f, .73f, 330, 2500, .51f, .45f);
                    Wood(.059f, 108, 1);
                    Wood(.12f, 227, .38f);
                    Brush(.069f, .18f, .6f, 95, 620);
                    return .197f;
                case Cue.Buy:
                    // Cloche de comptoir de F-Market et glissière de caisse.
                    Wood(0, 196, .73f);
                    Brass(.042f, 1236, .49f, .127f);
                    Brush(.102f, .192f, .81f, 180, 1210, .25f, .51f);
                    Wood(.241f, 157, .36f);
                    return .18f;
                case Cue.Key:
                    Brass(0, 1760, .36f, .069f);
                    Brass(.032f, 2220, .28f, .078f);
                    Brush(.07f, .156f, .72f, 800, 3540, .25f, .48f);
                    Wood(.186f, 337, .77f);
                    Brass(.19f, 1277, .25f, .046f);
                    Wood(.283f, 106, .9f);
                    return .199f;
                case Cue.Deposit:
                    // Liasse feuilletée puis posée à plat sur la table.
                    for (int i = 0; i < 4; i++)
                        Brush(i * .036f, .065f, .7f, 830, 4260, .19f, .71f);
                    Brush(.098f, .14f, 1.13f, 280, 2590, .44f, .54f);
                    Wood(.164f, 138, .62f);
                    return .157f;
                case Cue.Sleep:
                    Brush(0, .65f, .87f, 240, 1690, .3f, .67f);
                    Brush(.26f, .64f, 1.25f, 55, 440, .1f, .89f);
                    Mode(.278f, 81, .115f, .27f, .34f, .04f);
                    return .119f;
                case Cue.Wake:
                    Brush(0, .64f, .85f, 170, 1250, .36f, .6f);
                    Mode(.086f, 392, .24f, .37f, 0, .054f);
                    Mode(.242f, 587, .21f, .23f, 0, .049f);
                    Call(.46f, .12f, 1760, 679, 145, .14f);
                    Call(.62f, .17f, 2110, -620, 269, .095f);
                    return .127f;
                case Cue.Sparrow:
                    Call(0, .12f, 1740, 755, 197, 1);
                    if (take == 0)
                    {
                        Call(.17f, .175f, 2120, -623, 362, .68f);
                        Call(.49f, .093f, 1830, 566, 300, .51f);
                    }
                    else Call(.26f, .13f, 1840, 230, 412, .74f);
                    return .016f;
                case Cue.Gull:
                    if (take == 0)
                    {
                        Call(0, .53f, 935, -273, 410, .92f);
                        Call(.75f, .29f, 981, -170, 294, .54f);
                    }
                    else Call(.02f, .77f, 757, -107, 316, 1);
                    return .021f;
                case Cue.Crickets:
                    for (int i = 0; i < 3 - take; i++)
                        for (int j = 0; j < 4 + take; j++)
                            Call(i * .51f + j * .046f + .004f * (1 + White()), .034f,
                                 3350 + White() * 44, 43, 88, .7f + .24f * White());
                    return .011f;
                default: throw new ArgumentOutOfRangeException(nameof(cue));
            }
        }

        internal static bool IsStep(Cue cue) => cue == Cue.OutdoorStep || cue == Cue.IndoorStep || cue == Cue.TileStep;
        internal static int Takes(Cue cue) => cue switch
        {
            Cue.Sparrow or Cue.Gull or Cue.Crickets or Cue.Click => 2,
            _ => IsStep(cue) ? 4 : 1
        };

        internal static float[] Effect(Cue cue, int take)
        {
            float seconds = cue switch
            {
                Cue.Click => .095f, Cue.Deposit => .36f, Cue.Key => .49f,
                Cue.Buy or Cue.Sleep => .95f, Cue.Wake or Cue.Crickets => 1.35f,
                Cue.Gull => 1.12f, Cue.Sparrow => .63f, _ => .29f
            };
            var synth = new HarbourSynth(EffectRate, (int)(seconds * EffectRate), 941 + (int)cue * 367 + take * 1171);
            float peak = synth.Paint(cue, take);
            var data = synth.pcm;
            for (int i = 0; i < 360; i++) data[data.Length - 1 - i] *= Ramp(i / 360f);
            float max = .0001f;
            double power = 0;
            for (int i = 0; i < data.Length; i++)
            {
                max = Math.Max(max, Math.Abs(data[i]));
                power += data[i] * data[i];
            }
            float gain = peak / max;
            // Un grain très bref ne doit pas rendre un appui bien plus faible
            // que le suivant. Rapprocher les niveaux moyens des quatre prises.
            if (IsStep(cue))
            {
                float rms = (float)Math.Sqrt(power / data.Length);
                gain = Math.Min(gain * 1.14f, peak * .151f / rms);
            }
            for (int i = 0; i < data.Length; i++) data[i] *= gain;
            return data;
        }

        float Ambience(Bed bed)
        {
            float length = pcm.Length / (float)rate;
            switch (bed)
            {
                case Bed.Palms:
                    Brush(0, length, .73f, 100, 600, .006f, .006f);
                    for (float t = .14f; t < length; t += 1.77f + White() * .76f)
                        Brush(t, 2.7f + White(), .39f + .14f * White(), 630, 2300, .33f, .66f);
                    return .0071f;
                case Bed.Street:
                    Brush(0, length, 1, 68, 287, .009f, .009f);
                    Brush(.3f, 5.6f, .72f, 133, 702, .56f, .43f);
                    Brush(6.6f, 5.2f, .63f, 228, 880, .34f, .62f);
                    return .009f;
                case Bed.Canal:
                    Brush(0, length, .46f, 124, 540, .008f, .008f);
                    for (float t = .05f; t < length; t += 1.58f + White() * .72f)
                    {
                        float level = .83f + White() * .18f;
                        Brush(t, 2.2f, level, 165, 855, .32f, .67f);
                        Brush(t + .27f, 1.51f, level * .66f, 785, 3050, .19f, .8f);
                        for (int i = 0; i < 14; i++)
                            Mode(t + .69f + .42f * White(), 923 + White() * 490, .012f, .13f, -.37f);
                    }
                    return .0091f;
                case Bed.Room:
                    Brush(0, length, 1, 62, 316, .016f, .016f);
                    Brush(0, length, .28f, 355, 1190, .012f, .012f);
                    return .0042f;
                case Bed.Fan:
                    Brush(0, length, .86f, 223, 1110, .014f, .014f);
                    Brush(0, length, .72f, 87, 437, .014f, .014f);
                    for (int i = 0; i < pcm.Length; i++)
                        pcm[i] += (float)(.07 * Math.Sin(Tau * 149 * i / rate) + .039 * Math.Sin(Tau * 298 * i / rate));
                    return .0052f;
                default: throw new ArgumentOutOfRangeException(nameof(bed));
            }
        }

        internal static int Channels(Bed bed) => bed == Bed.Palms || bed == Bed.Canal ? 2 : 1;

        internal static float[] Loop(Bed bed)
        {
            // Durées décalées pour que les couches ne se répètent pas ensemble.
            float seconds = bed switch
            {
                Bed.Palms => 9.37f, Bed.Street => 12.83f, Bed.Canal => 11.69f, Bed.Room => 6.29f, _ => 5
            };
            const int overlap = BedRate / 3;
            int frames = (int)(seconds * BedRate), channels = Channels(bed);
            var data = new float[frames * channels];
            var synth = new HarbourSynth(BedRate, frames + overlap, 7319 + (int)bed * 877);
            for (int ch = 0; ch < channels; ch++)
            {
                var mono = synth.pcm;
                if (ch > 0) Array.Clear(mono, 0, mono.Length);
                float target = synth.Ambience(bed);
                for (int i = 0; i < overlap; i++)
                {
                    double angle = i * .25 * Tau / overlap;
                    mono[i] = (float)(mono[i + frames] * Math.Cos(angle) + mono[i] * Math.Sin(angle));
                }
                double power = 0;
                for (int i = 0; i < frames; i++) power += mono[i] * mono[i];
                float gain = target / (float)Math.Sqrt(power / frames);
                for (int i = 0; i < frames; i++) data[channels * i + ch] = mono[i] * gain;
            }
            return data;
        }
    }
}
