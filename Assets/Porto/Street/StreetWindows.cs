namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Après Casement en stuc. Le reste de la graine modulo 11 est sa variante.
        // Les panneaux rejoignent le maillage de la façade et sa palette jour/nuit.
        void WindowLife(float x, float y, float w, float h, int seed, bool workshop)
        {
            int level = ArtPass.Level, variant = seed % 11;
            bool lit = variant == 0 || (level == 1 && variant == 1);
            uint bits = unchecked((uint)seed * 2654435761u);
            bits ^= bits >> 16;
            int dress = (int)(bits & 15);
            int cut = (int)(bits >> 4 & 3);
            bool right = (bits & 64) != 0;

            // De la vitre vers la rue, dans les 5 cm disponibles derrière les montants.
            float glass = level >= 4 ? -.027f : level == 3 ? -.075f : -.143f;
            float z = glass - .012f;
            UnityEngine.Vector3 P(float u, float v) => V(x + w*(u-.5f), y + h*v, z);
            void Band(float left, float rightEdge, float low, float high, int bottom, int top, FinishType mat = Clay)
                => Quad(P(left,low), P(left,high), P(rightEdge,high), P(rightEdge,low), bottom, mat, top);

            if (workshop)
            {
                // Verre dépoli en partie basse, surmonté d'une fine traverse métallique.
                if (dress >= 12) return;
                float rail = .37f + cut*.06f;
                Band(0,1,0,rail,lit ? 0x523e31 : 0x394850,lit ? 0x997856 : 0x809097,lit ? Apartment : Clay);
                Band(0,1,rail,rail+.032f,Ink,Iron);
                return;
            }

            if (lit)
            {
                // Les pans lumineux de Casement restent visibles autour du chevet.
                if (dress >= 7) return;
                float c = right ? .67f : .31f;
                Band(c-.14f,c+.14f,0,.105f,0x1c232b,0x453832);
                Band(c-.015f,c+.015f,.105f,.207f,Ink,Soil);
                Quad(P(c-.099f,.207f),P(c-.06f,.306f),P(c+.06f,.306f),P(c+.099f,.207f),
                     0xffd49a,Apartment,0xc59461);
                return;
            }
            if (dress >= 12) return;

            // Quelques pièces en lumière indirecte, plus discrètes que les baies allumées.
            bool dim = dress < 2;
            if (dim)
            {
                if (cut == 0) Band(0,1,0,1,0x293b4a,0x6891ae,Apartment);
                else Band(0,1,0,1,0x51362a,0xa4794e,Apartment);
                z -= .012f;
            }

            FinishType fabric = dim ? Apartment : Clay;
            int cloth = dim ? 0x795941 : (bits >> 7 & 3) switch {
                0 => 0x8b6154, 1 => 0x627f80, 2 => 0x85909b, _ => 0xa19784
            };
            if (dress == 1 || dress >= 8)
            {
                // Store à enrouleur, ombre portée du coffre et barre de lestage.
                float hem = .12f + .17f*cut;
                Band(0,1,hem,1,cloth,Tone(cloth,.56f),fabric);
                Band(0,1,hem-.024f,hem,Tone(cloth,.43f),Tone(cloth,.71f),fabric);
                return;
            }

            // Ampleur différente de part et d'autre. Le dernier pli s'écarte au pied.
            float l = right ? .11f + .075f*cut : .17f;
            float r = right ? .17f : .11f + .075f*cut;
            Band(0,l-.065f,0,1,Tone(cloth,.44f),Tone(cloth,.78f),fabric);
            Band(1-r+.065f,1,0,1,Tone(cloth,.44f),Tone(cloth,.78f),fabric);
            int shade = Tone(cloth,.62f);
            Quad(P(l-.065f,0),P(l-.065f,1),P(l+.06f,1),P(l,0),shade,fabric,cloth);
            Quad(P(1-r,0),P(.94f-r,1),P(1-r+.065f,1),P(1-r+.065f,0),shade,fabric,cloth);
        }
    }
}
