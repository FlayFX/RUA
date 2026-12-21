using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        static void CafeStudio(Shape s)
        {
            // Le profil revient jusqu'au fond intérieur. Le bord roulé laisse voir
            // un peu de métal aux endroits où l'émail est parti.
            void Tasse(float x, float z, float yaw, float r, float h, int couleur, int bord, int eclat)
            {
                s.At(x, 1.8245f, z, yaw);
                const int n = 32;
                s.Disc(WornSteel, 0, .002f, 0, r - .005f, .004f, sides: n);
                s.Disc(couleur, 0, .006f, 0, r - .005f, .004f, r - .002f, n);
                for (int i = 0; i < n; i++)
                {
                    Vector3 Point(int j, float rayon, float y)
                    {
                        float a = j * (2 * PI / n);
                        return V(rayon * Cos(a), y, rayon * Sin(a));
                    }
                    void Bande(int ton, float r0, float y0, float r1, float y1)
                    {
                        var n0 = Point(i, y1 - y0, r0 - r1).normalized;
                        var n1 = Point(i + 1, y1 - y0, r0 - r1).normalized;
                        s.SmoothPanel(ton, Point(i, r0, y0), Point(i, r1, y1),
                            Point(i + 1, r1, y1), Point(i + 1, r0, y0), n0, n0, n1, n1);
                    }

                    int levre = i == eclat ? WornSteel : bord;
                    Bande(couleur, r - .002f, .008f, r, h - .005f);
                    Bande(levre, r, h - .005f, r + .0015f, h - .003f);
                    Bande(levre, r + .0015f, h - .003f, r, h);
                    Bande(levre, r, h, r - .003f, h);
                    Bande(i == eclat + 1 ? Steel : bord, r - .003f, h, r - .004f, h - .004f);
                    Bande(Milk, r - .004f, h - .004f, r - .006f, .008f);
                }

                // Une demi-ellipse tubulaire continue, avec deux attaches noyées dans la paroi.
                Vector3 Anse(int i, int j)
                {
                    float a = (i / 12f - .5f) * PI, b = j * PI / 4;
                    float t = .005f * Cos(b);
                    return V(r - .003f + (.031f + t) * Cos(a),
                        .52f * h + (.305f * h + t) * Sin(a), .005f * Sin(b));
                }
                Vector3 Normale(int i, int j)
                {
                    float a = (i / 12f - .5f) * PI, b = j * PI / 4;
                    return V(Cos(a) * Cos(b), Sin(a) * Cos(b), Sin(b));
                }
                for (int i = 0; i < 12; i++)
                for (int j = 0; j < 8; j++)
                    s.SmoothPanel(couleur, Anse(i, j), Anse(i + 1, j), Anse(i + 1, j + 1), Anse(i, j + 1),
                        Normale(i, j), Normale(i + 1, j), Normale(i + 1, j + 1), Normale(i, j + 1));
            }

            Tasse(-5.48f, -7.174f, 24, .046f, .094f, Milk, Deep, 21);
            Tasse(-5.26f, -7.138f, 154, .042f, .081f, Clay, Steel, 5);
            Tasse(-5.085f, -7.185f, -16, .048f, .098f, Enamel, Milk, 26);

            // Moka six tasses. Semelle, joint, soupape côté cuisine et chambre supérieure.
            s.At(-6.85f, .9005f, -7.32f, -37);
            const int fonte = IronCast, bakelite = Steel;
            s.Disc(WornSteel, 0, .0025f, 0, .056f, .005f, .06f);
            s.Disc(fonte, 0, .013f, 0, .06f, .017f, .063f);
            s.Panel(WornSteel, V(-.005f, .007f, -.0607f), V(-.004f, .011f, -.0613f),
                V(.001f, .010f, -.0611f), V(.006f, .007f, -.0607f));
            s.Disc(fonte, 0, .052f, 0, .063f, .062f, .043f);
            s.Disc(WornSteel, 0, .085f, 0, .044f, .005f);
            s.Disc(Soot, 0, .089f, 0, .042f, .004f);
            s.Disc(Brass, 0, .094f, 0, .045f, .007f);
            s.Rod(Brass, V(0, .059f, -.047f), V(0, .063f, -.055f), .007f, sides: 8);
            s.Rod(Steel, V(0, .063f, -.054f), V(0, .065f, -.059f), .0038f, sides: 8);
            s.Disc(fonte, 0, .141f, 0, .044f, .088f, .061f);
            s.Disc(WornSteel, 0, .186f, 0, .062f, .004f);
            s.Disc(Soot, 0, .189f, 0, .061f, .0025f);
            s.Disc(Zinc, 0, .196f, 0, .062f, .012f, .018f);
            s.Disc(WornSteel, 0, .203f, 0, .014f, .003f);
            s.Disc(bakelite, 0, .213f, 0, .009f, .018f, .016f, 16);
            s.Disc(bakelite, 0, .223f, 0, .016f, .003f, .013f, 16);

            // Bec ouvert, deux joues doubles et un filet d'inox sur la lèvre.
            for (int cote = -1; cote <= 1; cote += 2)
            {
                Vector3 a = V(.049f, .14f, .007f * cote), b = V(.056f, .187f, .019f * cote);
                Vector3 c = V(.085f, .194f, .007f * cote), d = V(.082f, .186f, .002f * cote);
                s.Panel(fonte, a, b, c, d);
                s.Panel(fonte, d, c, b, a);
                s.Rod(WornSteel, b, c, .0017f, sides: 6);
                s.Rod(WornSteel, c, d, .0017f, sides: 6);
            }
            Vector3 basG = V(.049f, .14f, .007f), basD = V(.049f, .14f, -.007f);
            Vector3 finG = V(.082f, .186f, .002f), finD = V(.082f, .186f, -.002f);
            s.Panel(Zinc, basG, basD, finD, finG);
            s.Panel(Steel, finG, finD, basD, basG);

            // Charnière, levier et poignée isolante en porte-à-faux.
            s.Box(Zinc, -.063f, .18f, 0, .021f, .017f, .023f);
            s.Rod(WornSteel, V(-.065f, .19f, -.014f), V(-.065f, .19f, .014f), .006f);
            s.Box(bakelite, -.076f, .197f, 0, .026f, .006f, .018f, roll: -22);
            Vector3 coude = V(-.103f, .175f, 0), bout = V(-.097f, .105f, 0);
            s.Rod(bakelite, V(-.067f, .178f, 0), coude, .009f, .013f);
            s.Rod(bakelite, coude, bout, .013f, .009f);
            s.Oval(bakelite, coude.x, coude.y, 0, .013f, .013f, .013f, steps: 10);
            s.Oval(bakelite, bout.x, bout.y, 0, .009f, .009f, .009f, steps: 8);
            s.At();
        }
    }
}
