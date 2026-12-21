using UnityEngine;

namespace Porto
{
    public static partial class Rooms
    {
        static readonly float[] shopPower = { 4.61f, 6.34f, 6.34f, 5.75f };
        static readonly Light[] shopLights = new Light[shopPower.Length];

        static void Display(Transform parent, int type, Vector3 pos, float yaw = 0)
        {
            Transform t = Furniture(type, parent).transform;
            t.localPosition = pos;
            t.localRotation = R(0, yaw, 0);
            // Display stands have a single collision volume, including the goods.
            t.GetComponent<BoxCollider>().enabled = false;
        }

        // D113. Les murs de rue gardent leur teinte extérieure. Le joint et
        // chaque carreau sont de simples faces du même maillage intérieur.
        const int MarketPlaster = Limewash | 0xD7D7D7;
        static void MarketTiles(Shape s)
        {
            const float left=-4.8f, right=4.8f, start=.164f, span=.4f, rise=.208f;
            const float gap=.003f, z=7.793f;
            s.Panel(0x909090,V(left,start,7.797f),V(left,3.29f,7.797f),
                V(right,3.29f,7.797f),V(right,start,7.797f));
            for(int row=0;row<15;row++)
            {
                float bottom=start+row*rise+gap,top=bottom+rise-2*gap;
                int half=row&1;
                for(int col=0;col<24+half;col++)
                {
                    float x=left+(col-.5f*half)*span;
                    float a=Mathf.Max(left,x)+gap,b=Mathf.Min(right,x+span)-gap;
                    int glaze=(col*13+row*3)%7<2?0xCECECE:0xD6D6D6;
                    s.Panel(glaze,V(a,bottom,z),V(a,top,z),V(b,top,z),V(b,bottom,z));
                }
            }
        }

        static void Store(Transform shop)
        {
            var architecture = Child(shop, "Finitions");
            var s = new Shape();
            // Gorge lumineuse et éclairages linéaires de la supérette.
            for (int side = -1; side <= 1; side += 2)
            {
                float x = 6 + side * 4.343f;
                s.Box(MarketPlaster, x, 3.22f, 10, .917f, .384f, 7.60f);
                s.Box(Charcoal, x, 3.05f, 10, .933f, .052f, 7.6f);
                s.Box(Glow | 0xFFF1BB, x - side * .472f, 3.085f, 10, .045f, .054f, 7.57f);
                s.Box(Zinc, 6 + side * 1.726f, 3.354f, 10, .114f, .12f, 7.60f);
                s.Box(IronCast, 6 + side * 4.775f, .521f, 10, .055f, .837f, 7.6f);
                s.Box(Tin, 6 + side * 4.753f, .936f, 10, .065f, .042f, 7.6f);
                for (int i = 0; i < 5; i++)
                {
                    float z = 6.89f + i * 1.477f;
                    s.Disc(Ink, x, 3.009f, z, .101f, .038f);
                    s.Disc(Glow | Milk, x, 2.989f, z, .079f, .013f);
                }
            }
            MarketFixtures(shop,s);
            // La traverse masque la fixation du caisson. Deux joues en métal nervuré encadrent le logo.
            s.Box(Charcoal,6,2.368f,13.748f,3.86f,.804f,.104f);
            for(int side=-1;side<=1;side+=2)
            for(int j=0;j<5;j++)
                s.Box(j%2==0?IronCast:Charcoal,6+side*(2.113f+j*.126f),1.686f,13.738f,.104f,3.285f,.124f,.007f);
            s.Box(Tin, 6, 2.368f, 13.628f, 4.047f, .939f, .171f, .068f);
            s.Box(Charcoal, 6, 2.368f, 13.538f, 3.956f, .85f, .092f, .043f);
            Lettering(shop, "F-Market", 6.422f, 2.368f, 13.477f, 2.819f, .712f, Pearl);
            ShopIdentity.Stamp(shop,V(4.673f,2.368f,13.477f),.801f);
            s.Box(Charcoal, 6, .439f, 13.264f, 4.803f, .877f, .703f, .027f);
            s.Box(Ash, 6, .896f, 13.247f, 4.918f, .083f, .75f, .021f);
            Solid(architecture, V(6, .474f, 13.26f), V(4.92f, .94f, .75f));
            for (int k = -1; k <= 1; k += 2)
            {
                Plant(s, 6 + 1.943f * k, .939f, 13.16f, .867f, Milk);
                for (int j = -1; j <= 1; j++)
                {
                    s.Box(IronCast, 6 + 1.164f * k + j * .766f, .475f, 12.902f, .744f, .726f, .034f, .013f);
                    s.Box(Brass, 6 + 1.164f * k + j * .766f, .688f, 12.871f, .183f, .034f, .052f, .012f);
                }
            }
            PackingBench(s);
            s.Finish(architecture);
            Counter(shop);
            Vitrines(shop);
            Essentials(shop, false);
            Essentials(shop, true);
            MarketIsland(shop,false);
            MarketIsland(shop,true);

            shopLights[0] = LightAt(shop, V(6, 2.529f, 10.153f), 0xFFF4E3, shopPower[0], 5.17f);
            shopLights[1] = LightAt(shop, V(3.199f, 2.591f, 9.261f), 0xEFF6FC, shopPower[1], 5.612f);
            shopLights[2] = LightAt(shop, V(8.801f, 2.591f, 9.261f), 0xFFEDCC, shopPower[2], 5.612f);
            shopLights[3] = LightAt(shop, V(6, 2.908f, 12.363f), 0xFFE6BE, shopPower[3], 4.09f);
        }

        static void PackingBench(Shape s)
        {
            // Two kraft parcels and folded paper bags on the cabinet behind the shopkeeper.
            for (int i = 0; i < 2; i++)
            {
                s.At(4.888f + .067f * i, .938f + .236f * i, 13.207f, 6 - i * 15);
                float w = .528f - .135f * i, d = .409f - .095f * i;
                s.Box(i == 0 ? 0xBE8555 : Sand, 0, .117f, 0, w, .236f, d, .013f);
                s.Box(Pine, -.093f, .118f, 0, .023f, .239f, d + .003f);
                s.Box(Jade, 0, .141f, 0, w + .004f, .022f, d + .004f);
                s.Box(Milk, .067f, .141f, -d / 2 - .004f, .146f, .093f, .005f, roll: 6);
                s.Box(Brass, .069f, .19f, -d / 2 - .008f, .056f, .021f, .005f);
            }
            for (int i = 0; i < 2; i++)
            {
                s.At(7.04f + .381f * i, .938f, 13.228f - .077f * i, -14 + i * 21);
                float h = .482f - .129f * i;
                int paper = i == 0 ? 0xDCA16A : Milk;
                for (int k = -1; k <= 1; k += 2)
                {
                    s.Box(paper, 0, h / 2, k * .094f, .318f, h, .008f);
                    s.Box(paper, k * .155f, h / 2, 0, .008f, h, .184f);
                    s.Box(i == 0 ? Pine : Clay, 0, h * .206f, k * .099f, .32f, .033f, .004f);
                    for (int j = -1; j <= 1; j += 2)
                        s.Rod(Pine, V(.068f * j, h - .018f, k * .10f), V(.049f * j, h + .11f, k * .088f), .008f);
                    s.Rod(Pine, V(-.049f, h + .11f, k * .088f), V(.049f, h + .11f, k * .088f), .008f);
                }
            }
            s.At();
        }

        static void Counter(Transform shop)
        {
            var till = Child(shop, "Comptoir", V(6, 0, 10.50f));
            var s = new Shape();
            Solid(till, V(0, .481f, 0), V(2.909f, .962f, .733f));
            s.Box(Ink, 0, .079f, 0, 2.684f, .158f, .591f, .027f);
            s.Box(Pine, 0, .522f, 0, 2.813f, .79f, .648f, .04f);
            s.Box(Brass,0,.772f,-.328f,2.57f,.021f,.019f);
            s.Box(Tin,0,.184f,-.328f,2.57f,.046f,.018f);
            s.Box(Rock|0xADA995, 0, .921f, 0, 2.909f, .078f, .733f, .025f);
            s.Box(Tin, 0, .84f, 0, 2.84f, .067f, .677f, .018f);
            // Bord de zinc éraflé par le passage des colis et angles vissés.
            s.Box(Undercoat,0,.92f,-.365f,2.86f,.046f,.012f,.005f);
            for(int i=-5;i<=5;i++) s.Rod(Tin,V(i*.275f,.92f,-.37f),V(i*.275f,.92f,-.375f),.008f);
            var rng=new System.Random(981);
            float F()=>(float)rng.NextDouble();
            for(int i=0;i<31;i++)
            {
                float x=F()*2.61f-1.35f, y=.904f+F()*.031f, z=-.372f-i*.00004f;
                float span=.008f+.072f*F();
                s.Panel(i%4==0?Scuff:Charcoal,V(x,y,z),V(x,y+.006f,z),
                    V(x+span*.67f,y+.005f,z),V(x+span,y+.003f,z));
            }
            for(int i=0;i<2;i++)
            {
                float x=i==0?-1.31f:1.31f;
                s.Box(Tin,x,.52f,-.35f,.054f,.706f,.012f,.003f);
                for(int j=0;j<3;j++)s.Rod(Zinc,V(x,.21f+.31f*j,-.353f),V(x,.21f+.31f*j,-.362f),.009f,sides:6);
            }
            for(int k=-1;k<=1;k+=2)
            for(int i=0;i<5;i++)
                s.Box(i%2==0?Oak:Rosewood,k*(.856f+i*.089f),.478f,-.332f,.071f,.532f,.028f,.009f);
            s.Box(Rock|0x154640, 0, .481f, -.373f, 1.529f, .396f, .085f, .034f);
            Lettering(till, "CAISSE", 0, .481f, -.421f, 1.175f, .266f, Milk);
            EnamelWear(s,0,.481f,-.4168f,1.529f,.396f,727);
            // Écran orienté vers le vendeur. Le tiroir est sur le plan de travail.
            s.At(-.774f, 1.038f, .014f, 18);
            s.Disc(Ink, 0, .021f, 0, .132f, .044f);
            s.Disc(Ink, 0, .172f, 0, .04f, .269f);
            s.Box(Ink, 0, .33f, 0, .541f, .353f, .071f, .024f, pitch: 8);
            s.Box(0x394850, 0, .339f, -.037f, .348f, .167f, .033f, .012f, pitch: 8);
            for (int i = -5; i <= 5; i++)
                s.Box(Ink, .022f * i, .376f, -.053f, .01f, .054f, .013f, pitch: 8);
            s.Box(Glow | 0x6EDBBA, -.113f, .294f, -.063f, .042f, .009f, .005f, pitch: 8);
            s.Box(0x123148, 0, .33f, .035f, .495f, .304f, .01f, pitch: 8);
            // Printed ticket curling over the receipt slot.
            s.At(-.353f, .96f, .08f, 13);
            s.Box(Ink, 0, .064f, 0, .211f, .128f, .245f, .024f);
            s.Box(0x465B5F, 0, .126f, 0, .204f, .036f, .22f, .014f);
            s.Box(Ink, 0, .146f, -.024f, .158f, .009f, .032f);
            s.Box(Pearl, 0, .182f, -.038f, .114f, .096f, .006f, pitch: -18);
            s.Box(Pearl, 0, .246f, -.081f, .114f, .069f, .006f, pitch: -55);
            for (int i = 0; i < 4; i++)
                s.Box(Ink, 0, .165f + i * .015f, -.037f - i * .005f, i == 3 ? .048f : .081f, .004f, .003f, pitch: -18);
            // Brass counter bell beside the terminal.
            s.At(.167f, .96f, .092f);
            s.Disc(Ink, 0, .016f, 0, .094f, .032f, .088f, 32);
            s.Disc(Brass, 0, .037f, 0, .083f, .01f, sides: 32);
            s.Oval(Brass, 0, .043f, 0, .077f, .067f, .077f, steps: 24);
            s.Disc(Ink, 0, .116f, 0, .01f, .027f);
            s.Disc(Brass, 0, .134f, 0, .031f, .013f);
            s.At(.516f, .96f, -.14f, -20);
            s.Box(Ink, 0, .049f, 0, .166f, .111f, .218f, .018f);
            s.Box(Deep, 0, .104f, 0, .153f, .08f, .26f, .016f, pitch: -21);
            s.Box(Glow | 0x6EDBBA, 0, .174f, .058f, .114f, .015f, .084f, .006f, pitch: -21);
            s.Box(Ink, 0, .183f, .054f, .059f, .004f, .01f, pitch: -21);
            for (int j = 0; j < 3; j++)
            for (int i = -1; i <= 1; i++)
                s.Box(i == 1 && j == 0 ? Aqua : Milk, .039f * i, .123f + j * .012f, -.08f + j * .031f, .03f, .011f, .021f, pitch: -21);
            s.At();
            CheckoutDetails(s);
            s.Finish(till);
        }

        static void Plaque(Transform parent, Shape s, int type, float x, float y, float z, float yaw = 0)
        {
            float width = yaw == 0 ? 1.636f : 1.143f;
            float height = yaw == 0 ? .304f : .23f;
            var facing = R(0, yaw, 0) * Vector3.back;
            s.Box(Tin, x, y, z, width, height, .038f, .014f, yaw: yaw);
            Vector3 t = V(x, y, z) + facing * .019f;
            s.Box(Charcoal, t.x, y, t.z, width - .032f, height - .032f, .013f, .005f, yaw: yaw);
            t += facing * .014f;
            Lettering(parent, $"{World.Names[type]}   {World.Cost[type]} $", t.x, y, t.z, width * .9f, height * .73f, Milk, yaw);
        }

        static void Vitrines(Transform shop)
        {
            var display = Child(shop, "Mobilier en exposition");
            var s = new Shape();
            for (int side = -1; side <= 1; side += 2)
            {
                float x = 6 + side * 3.007f;
                s.Box(Walnut, x, .139f, 6.959f, 2.849f, .277f, 1.292f, .043f);
                s.Box(Ash, x, .306f, 6.959f, 2.906f, .09f, 1.324f, .027f);
                s.Box(Brass, x, .243f, 6.959f, 2.87f, .031f, 1.304f, .013f);
                Solid(display, V(x, .186f, 6.963f), V(2.9f, .372f, 1.324f));
                Plant(s, x + side * 1.108f, .351f, 6.969f, 1.175f, Milk);

                float back = 6 + 3.584f * side;
                if (side < 0)
                {
                    Display(display, 4, V(back, 0, 13.322f));
                    Solid(display, V(back, 1, 13.322f), World.Size[4]);
                    Plaque(display, s, 4, back, 2.389f, 13.781f);
                }
                else
                {
                    Display(display, 0, V(back, 0, 13.341f));
                    Solid(display, V(back, .9f, 13.341f), World.Size[0]);
                    for (int i = 0; i < 3; i++)
                    for (int j = -1; j <= 1; j += 2)
                        Display(display, 1, V(back + .31f * j, ShelfY[i], 13.341f));
                    Plaque(display, s, 1, back, 2.389f, 13.781f);
                }
            }
            Display(display, 2, V(3.149f, .351f, 6.861f), -23);
            Display(display, 3, V(3.945f, .351f, 7.092f));
            Solid(display, V(3.138f, .851f, 6.861f), V(.679f, 1, .679f));
            Solid(display, V(3.945f, 1.151f, 7.092f), World.Size[3]);
            Plaque(display, s, 2, 2.541f, .205f, 7.626f, 180);
            Plaque(display, s, 3, 3.746f, .205f, 7.626f, 180);

            Display(display, 0, V(8.779f, .351f, 6.995f));
            Solid(display, V(8.779f, 1.251f, 6.995f), World.Size[0]);
            Display(display, 1, V(8.469f, .531f, 6.995f));
            Display(display, 1, V(9.089f, .531f, 6.995f));
            Display(display, 1, V(9.089f, 1.051f, 6.995f));
            Plant(s, 8.469f, 1.051f, 6.947f, .413f, Clay);
            Plant(s, 9.089f, 1.571f, 6.947f, .337f, Milk);
            Plaque(display, s, 0, 8.689f, .205f, 7.626f, 180);
            s.Finish(display);
        }

    }
}
