using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Quatre ensembles statiques, dans les axes locaux du quai. +Z va vers
        // la campagne. Aucun obstacle, éclairage ponctuel ni tirage de la rue.
        void Horizon()
        {
            for (int side = 0; side < 4; side++)
            {
                bool canal = side % 2 == 0;
                float bank = canal ? (side == 0 ? 110 : 107) : 94;
                float span = canal ? 125 : 72;
                var origin = Quaternion.Euler(0, side * 90, 0) * Vector3.forward * bank;
                Group(canal ? "Faubourg · quais" : "Faubourg · jardins", origin.x, origin.z, side * 90);

                var foliage = new System.Random(6813 + side*107);
                float Pick(float lo,float hi) => Lerp(lo,hi,(float)foliage.NextDouble());
                CityTile(-span, span, 0, 125 - bank, 0, FinishType.Turf);
                if (canal)
                {
                    B(0,-.91f,0,250,1.8f,.53f,0x645e57);
                    B(0,.06f,0,250,.23f,.67f,0xa39782);
                    CityTile(-span,span,.25f,3,.015f,FinishType.GravelPath);
                    // Retour de berge face aux extrémités du canal.
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float end = 72 - bank;
                        B(s*124.5f,-.96f,end/2,1,1.9f,-end,0x545d51);
                        B(s*124.5f,.04f,end/2,1.05f,.12f,-end,0x777767);
                        // Petits bosquets aux deux coudes du canal.
                        float start = Pick(5,9);
                        for (int k = 0; k < 3; k++)
                        {
                            float depth = k==2 ? end+Pick(5,11) : -start-4*k;
                            Plant(V(s*124.5f,.1f,depth),Pick(5.5f,9.4f),Pick(.73f,1.04f),false);
                        }
                    }
                }
                else
                {
                    // Le terre-plein prolonge le muret et se termine sur les deux canaux.
                    CityTile(-span, span, 5, 10, .012f, FinishType.GravelPath);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        B(s*72,-.96f,15.5f,1.15f,1.9f,31,0x695f55);
                        B(s*72,.06f,15.5f,1.24f,.19f,31,0x948b79);
                    }
                    for (int j = -2; j <= 2; j++)
                    {
                        float u = j*28 + Pick(-4,10), depth = Pick(1.7f,4.3f);
                        Plant(V(u,0,depth),Pick(5.4f,7.8f),Pick(.76f,1.08f),false);
                        PlantFoot(u,0,depth,false);
                        if (j%2==0) Plant(V(u+1.3f,0,depth-.7f),Pick(.82f,1.36f),1.28f,true);
                    }
                }

                int count = canal ? 15 : 9;
                float pitch = 2*span/count, previous = -span;
                for (int j = 0; j < count; j++)
                {
                    int key = side * 79 + j * 17;
                    float x = (j + .5f) * pitch - span + .82f * Cos(key);
                    float z = (canal ? 4.6f : 12.2f) + 1.32f * Sin(key*2.3f);
                    float w = 9.1f + key % 5;
                    float d = 7f + key % 3;
                    int floors = 2 + (key % 7 < 3 ? 0 : key % 7 < 6 ? 1 : 2);
                    BankHouse(x,z,w,d,floors,key);
                    // Un grand arbre en retrait dans les cours larges, de petits
                    // groupes au bord de l'eau. Les portes restent dégagées.
                    float gap = x - w/2 - previous, u = previous + gap/2;
                    previous = x + w/2;
                    if (j==0) continue;
                    float edge = canal ? Pick(.92f,2.7f) : Pick(8.1f,10.7f);
                    if (gap>5.65f)
                        Plant(V(u,0,z+Pick(2.3f,5.1f)),Pick(7.9f,10.6f),Pick(.66f,.84f),false);
                    if (canal || Pick(0,1)<.69f)
                        Plant(V(u+Pick(-1.42f,1.42f),.01f,edge),Pick(5.8f,9.2f),Pick(.78f,1.14f),false);
                    if(canal && j%3==0)
                        Plant(V(u+Pick(2.65f,3.84f),.01f,1.02f),Pick(3.8f,6.3f),.89f,false);
                    if (canal && Pick(0,1)<.84f)
                    {
                        float depth = Pick(.94f,1.72f);
                        Plant(V(u-1.66f,.015f,depth),Pick(1.15f,1.72f),1.62f,true);
                        if (gap>4.6f) Plant(V(u+.67f,.015f,depth+.27f),Pick(.91f,1.34f),1.21f,true);
                    }
                }
                if (side == 1) Belfry(-44,25.7f);
                if (side == 3)
                {
                    // Ancienne briqueterie dans l'axe du garage.
                    for (int j = 0; j < 2; j++)
                    {
                        float x = -24 + j*4, h = 22 - 5*j;
                        Shaft(x,0,26,h,1.34f,.72f,0x8b5742,Clay,16);
                        Shaft(x,h-1.2f,26,.41f,.81f,.78f,0xb79876,Clay,16);
                        Shaft(x,h-.3f,26,.42f,.85f,.85f,0x463a34,Clay,16);
                    }
                }
            }
            Group("Coteaux boisés");
            Hills();
        }

        void BankHouse(float x,float z,float w,float d,int floors,int key)
        {
            float y = .41f + floors*3.02f, mid = z+d/2;
            int trim = (key%3) switch { 0=>0x3f524f, 1=>0x70473a, _=>0x394552 };
            var surface = (key%6) switch {
                0=>FinishType.Brick, 1=>FinishType.Moss, 2=>FinishType.Ochre, _=>FinishType.Lime
            };
            var front = V(x,0,z);
            BankFace(front,Vector3.right,w,y,floors,key,surface,trim,true);
            BankFace(V(x-w/2,0,mid),Vector3.back,d,y,floors,key+1,surface,trim,false);
            BankFace(V(x+w/2,0,mid),Vector3.forward,d,y,floors,key+2,surface,trim,false);
            Quad(V(x+w/2,0,z+d),V(x+w/2,y,z+d),V(x-w/2,y,z+d),V(x-w/2,0,z+d),0xa49882);
            B(x,.22f,mid,w+.15f,.49f,d+.15f,0x766e63);
            B(x,y-.16f,mid,w+.24f,.23f,d+.25f,0xd2bfa2);
            B(x,y,mid,w+.46f,.18f,d+.46f,Ink);

            float e = w*.5f+.2f, f = z-.2f, b = z+d+.2f;
            float ridge = y+2.22f+.36f*(key%4);
            int tile = key%3==1 ? 0x924f3b : key%3==2 ? 0x515358 : 0x3b434d;
            var a=V(x-e,y,f); var c=V(x+e,y,f); var p=V(x+e,y,b); var q=V(x-e,y,b);
            if (key%4 == 2)
            {
                // Pignon sur le quai.
                var l=V(x,ridge,f); var r=V(x,ridge,b);
                Tri(a,l,c,0xb69e81); Tri(q,p,r,0xa5907a);
                Quad(a,q,r,l,tile); Quad(c,l,r,p,tile);
                B(x,y+.94f,f-.03f,.84f,1.11f,.11f,Ink);
                B(x,y+.94f,f-.1f,.65f,.94f,.05f,0x667580);
                B(x,ridge,mid,.19f,.17f,d+.54f,tile);
            }
            else
            {
                float inset = key%4==0 ? 2.95f : 1.21f;
                var l=V(x-e+inset,ridge,mid); var r=V(x+e-inset,ridge,mid);
                Quad(a,l,r,c,tile); Quad(p,r,l,q,tile);
                Tri(a,q,l,tile); Tri(c,r,p,tile);
                B(x,ridge,mid,2*(e-inset)+.12f,.17f,.21f,Tone(tile,1.2f));
                if (key%2==1)
                {
                    // Lucarnes découpées dans la pente.
                    for (int s=-1; s<=1; s+=2)
                    {
                        float u=x+s*w*.21f;
                        B(u,y+1,z+1.72f,1.48f,1.57f,2.03f,0xbdae98);
                        B(u,y+1.8f,z+1.71f,1.79f,.18f,2.32f,Ink);
                        B(u,y+1.17f,z+.68f,1.02f,.94f,.08f,0x354450);
                    }
                }
            }
            float stack = key%4==2 ? x+.75f : x-w*.17f;
            B(stack,ridge-.18f,mid+.52f,.84f,2.15f,.66f,0x976a55);
            B(stack,ridge+.92f,mid+.52f,.99f,.18f,.81f,0xc2ad93);
            B(stack-.17f,ridge+1.16f,mid+.52f,.29f,.37f,.29f,0x604239);
        }

        void BankFace(Vector3 center,Vector3 right,float width,float eave,int floors,int key,
                      FinishType skin,int trim,bool front)
        {
            // Trois faces visibles. Les vitrages utilisent la même transition
            // jour/nuit que les logements de la rue, sans source supplémentaire.
            var outward = Vector3.Cross(Vector3.up,right);
            Vector3 At(float u,float y,float relief) => center + right*u + Vector3.up*y + outward*relief;
            void Detail(float x,float y,float w,float h,float relief,int color,int top=-1,FinishType mat=Clay)
            {
                Quad(At(x-w/2,y,relief),At(x-w/2,y+h,relief),At(x+w/2,y+h,relief),
                    At(x+w/2,y,relief),color,mat,top);
            }
            float half = width/2;
            Panel(At(-half,0,0),At(-half,eave,0),At(half,eave,0),At(half,0,0),width/4,eave/4,skin);
            int n = front ? RoundToInt(width/3) : 2;
            int door = key%n;
            if (front) Detail(0,3.04f,width,.17f,.05f,0xb29e81);
            for (int f = 0; f < floors; f++)
            for (int j = 0; j < n; j++)
            {
                float x = ((j+.5f)/n-.5f)*width, y = .84f+f*3.02f;
                int id = key + 13*j + 7*f;
                if (front && f==0 && j==door)
                {
                    Detail(x,0,1.56f,2.73f,.09f,0xcab59c);
                    Detail(x,0,1.26f,2.58f,.10f,trim);
                    Detail(x,1.96f,1.06f,.43f,.12f,0x2a3435,0x82898b);
                    Detail(x,.43f,.94f,1.2f,.12f,Tone(trim,.7f));
                    continue;
                }
                bool lit = id%8==0;
                Detail(x,y,1.34f,1.74f,.045f,Ink);
                Detail(x,y+.09f,1.14f,1.54f,.075f,lit?0x76492d:0x233142,
                    lit?0xe8ac6b:id%3==1?0x83909b:0x687e8e,lit?Apartment:Clay);
                Detail(x,y+.08f,.078f,1.57f,.094f,Ink);
                Detail(x,y-.081f,1.53f,.14f,.14f,0xd6c5aa);
                if (!front) continue;
                Detail(x,y+1.21f,1.18f,.083f,.098f,Ink);
                if (key%3!=1 || id%5==1) continue;
                Detail(x-.97f,y,.49f,1.74f,.086f,trim);
                Detail(x+.97f,y,.49f,1.74f,.086f,trim);
            }
        }

        void Belfry(float x,float z)
        {
            const int stone=0xc7b79d, slate=0x37424b;
            B(x,8.7f,z,5.4f,17.4f,5.4f,stone);
            B(x,13.1f,z,5.77f,.35f,5.77f,0x898273);
            B(x,17.35f,z,5.9f,.49f,5.9f,0x887b64);
            B(x,17.7f,z,6.34f,.32f,6.34f,slate);
            for (int j=0; j<4; j++)
            {
                var axis = Quaternion.Euler(0,90*j,0);
                Vector3 P(float u,float y,float depth) => V(x,y,z)+axis*V(u,0,-depth);
                for (int s=-1; s<=1; s+=2)
                {
                    float a=s*.92f-.47f, b=s*.92f+.47f;
                    Quad(P(a,13.86f,2.74f),P(a,16.12f,2.74f),P(b,16.12f,2.74f),P(b,13.86f,2.74f),Ink);
                    Tri(P(a,16.12f,2.74f),P(s*.92f,16.74f,2.74f),P(b,16.12f,2.74f),Ink);
                }
                Quad(P(-3.19f,17.85f,3.19f),P(-1.67f,19.6f,1.67f),
                     P(1.67f,19.6f,1.67f),P(3.19f,17.85f,3.19f),slate);
                Tri(P(-1.67f,19.6f,1.67f),V(x,26,z),P(1.67f,19.6f,1.67f),slate);
            }
            Shaft(x,25.8f,z,1.43f,.095f,.043f,Ink);
            Oval(V(x,26.26f,z),V(.27f,.27f,.27f),Brass);
        }

        void Hills()
        {
            // Les deux rubans se referment sur eux-mêmes. Une pente de référence
            // par plan évite que le profil de la crête imprime de grands plis
            // triangulaires jusque dans le fond des vallées.
            const int count = 768;
            var feet = new Vector3[count];
            var crest = new Vector3[count];
            var light = new Vector3[count];
            for (int layer=0; layer<2; layer++)
            {
                bool near = layer==0;
                for (int i=0; i<count; i++)
                {
                    var dir = Radial(i*2*PI/count);
                    float bank = 123.84f/Max(Abs(dir.x),Abs(dir.z));
                    float distance = near ? bank*.54f+86 : 198;
                    float Noise(float scale) => PerlinNoise(80+scale*dir.x,layer*26+60+scale*dir.z)-.5f;
                    float relief = Noise(3)*.81f + Noise(7)*.32f + Noise(14)*.14f + Noise(28)*.045f;
                    float height = near ? 11+18*relief : 20+28*relief;
                    feet[i] = dir*(bank+layer*8) - Vector3.up*.4f;
                    crest[i] = dir*(distance+5*Noise(5)) + Vector3.up*height;
                    light[i] = (Vector3.up-dir*(near ? .72f : .48f)).normalized;
                }
                for (int i=0; i<count; i++)
                {
                    int j=(i+count-1)%count;
                    Smooth(feet[i],crest[i],crest[j],feet[j],light[i],light[i],light[j],light[j],
                        near?0x364d41:0x5a696b,Clay,near?0x5d7259:0x889a9d);
                }
            }
        }
    }
}
