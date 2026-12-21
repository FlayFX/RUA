using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Bellevue, 21 × 14 m. Deux salons latéraux et un comptoir au fond.
        // Le seuil de 2,80 m et toute l'allée restent libres jusqu'à z = 9,80.
        void Bellevue(CityPlan.Lot lot)
        {
            const int stone=0xe5d4b9, cream=0xffefd2, bronze=0x47372c, gold=0xc89754,
                shell=0xffdb91, sea=0x174849, teal=0x266561, deep=0x113034, nut=0x734431;
            const float floor=.04f, desk=9.8f, aisle=7.8f;
            float half=lot.w*.5f;
            void Wall(float x,float y,float z,float w,float h,float d,int rgb)
            {
                B(x,y,z,w,h,d,rgb);
                Solid(x,y,z,w,h,d);
            }
            void Palm(float x,float z)
            {
                Shaft(x,.193f,z,.096f,.34f,.34f,bronze,Metal,20);
                Shaft(x,.289f,z,.57f,.225f,.40f,sea,Gloss,20);
                Shaft(x,.859f,z,.048f,.413f,.413f,gold,Metal,20);
                Shaft(x,.907f,z,.008f,.366f,.366f,0x45332a);
                for(int i=0;i<19;i++)
                {
                    var dir=Radial(2.4f*i+z);
                    float t=i/18f;
                    CurvedLeaf(V(x,.893f,z),dir,1.21f+.37f*t,.73f-.58f*t,.092f,
                        1.05f-t,i%3==0?0x78a864:i%3==1?0x508454:0x33674d);
                }
            }

            CityTile(-half,half,0,lot.d,floor,FinishType.Porcelain);
            Solid(0,0,lot.d/2,lot.w,2*floor,lot.d);
            Wall(0,3.48f,lot.d/2,lot.w,.24f,lot.d,stone);
            Wall(0,1.7f,lot.d-.12f,lot.w,3.4f,.24f,sea);
            Wall(0,3.10f,.03f,lot.w,1f,.35f,stone);
            B(0,3.48f,-.18f,lot.w,.15f,.17f,cream);
            B(0,3.34f,-.16f,lot.w,.045f,.105f,gold,Metal);
            B(0,2.68f,-.15f,lot.w,.144f,.16f,cream);

            // Marquise de laiton, frises à ressauts et sous-face à bandes lumineuses.
            B(0,2.69f,-.79f,6.56f,.147f,1.66f,bronze,Metal);
            B(0,3.04f,-1.572f,6.60f,.66f,.168f,bronze,Metal);
            B(0,3.384f,-1.57f,6.78f,.053f,.228f,gold,Metal);
            B(0,2.72f,-1.57f,6.78f,.053f,.228f,gold,Metal);
            for(int j=0;j<3;j++)B(0,2.612f,-.45f-j*.45f,5.72f,.021f,.074f,shell,Glow);
            owner.Lights.Lantern(group.TransformPoint(V(0,2.42f,-.93f)));
            for(int s=-1;s<=1;s+=2)
            {
                Wall(s*(half-.12f),1.7f,lot.d/2,.24f,3.4f,lot.d,stone);
                float mid=s*(half+1.4f)*.5f;
                Solid(mid,1.30f,.07f,half-1.4f,2.6f,.34f);
                B(mid,.225f,.04f,half-1.4f,.45f,.33f,sea);
                B(mid,.45f,.035f,half-1.4f,.071f,.41f,gold,Metal);
                B(mid,2.144f,.04f,half-1.4f,.055f,.16f,bronze,Metal);
                B(s*3.21f,3.035f,-.81f,.16f,.65f,1.55f,bronze,Metal);
                for(int j=-1;j<=1;j++)
                    B(s*(2.55f+.084f*Abs(j)),3.04f+j*.105f,-1.665f,
                        1.08f-.168f*Abs(j),.025f,.021f,gold,Metal);
                // Baies hautes avec imposte et pilastres cannelés.
                float span=(half-1.8f)/3;
                for(int j=0;j<=3;j++)
                {
                    float x=s*(1.6f+j*span);
                    B(x,1.34f,.035f,.4f,2.68f,.58f,cream);
                    B(x,.268f,.012f,.40f,.53f,.64f,bronze,Metal);
                    B(x,2.55f,.012f,j==0?.40f:.53f,.132f,.66f,gold,Metal);
                    for(int k=-1;k<=1;k++)B(x+k*.083f,1.51f,-.26f,.032f,1.92f,.037f,0xb59b7b);
                    if(j==0)
                    {
                        B(x,1.83f,-.295f,.28f,1.04f,.10f,bronze,Metal);
                        Shaft(x,1.462f,-.39f,.736f,.103f,.103f,shell,Glow);
                        for(int k=0;k<2;k++)
                            Shaft(x,1.409f+.789f*k,-.39f,.058f,.123f,.123f,gold,Metal);
                    }
                    if(j==3)continue;
                    float centre=x+s*span/2;
                    B(centre,1.52f,.04f,.064f,2.18f,.156f,bronze,Metal);
                    if(shopGlass)
                    {
                        float r=span/2-.18f;
                        var a=V(centre-r,.46f,.04f);var b=V(centre-r,2.6f,.04f);
                        var c=V(centre+r,2.6f,.04f);var d=V(centre+r,.46f,.04f);
                        Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                        Quad(d,c,b,a,Chalk,FinishType.StoreGlass);
                    }
                }

                // Massif latéral sur soubassement continu, causeuses en velours.
                float wing=half-aisle;
                float cx=s*(aisle+wing/2);
                Solid(cx,.61f,5,wing,1.20f,9.6f);
                B(cx,.109f,5,wing,.139f,9.6f,deep);
                B(cx,.175f,5,wing,.036f,9.6f,gold,Metal);
                B(s*10.255f,1.22f,5.1f,.248f,2.20f,9.76f,teal);
                B(s*10.19f,2.32f,5.1f,.18f,.063f,9.76f,gold,Metal);
                B(s*10.19f,3.18f,5.1f,.41f,.19f,9.76f,cream);
                B(s*9.14f,.351f,5.1f,1.09f,.34f,4.9f,nut);
                B(s*9.54f,.88f,5.1f,.30f,.92f,4.88f,deep);
                B(s*8.98f,.522f,5.1f,.94f,.195f,4.84f,teal);
                for(int i=0;i<9;i++)
                {
                    float z=2.94f+i*.54f;
                    Oval(V(s*9.39f,.929f,z),V(.206f,.498f,.314f),sea,Clay,12);
                    Tube(V(s*8.52f,.556f,z-.27f),V(s*8.52f,.556f,z+.27f),.103f,.103f,teal,Clay,10,false);
                }
                for(int k=-1;k<=1;k+=2)
                {
                    float z=5.1f+k*2.457f;
                    B(s*9.11f,.57f,z,1.07f,.642f,.155f,sea);
                    B(s*9.11f,.897f,z,1.10f,.046f,.171f,gold,Metal);
                    B(s*10.09f,1.66f,z,.27f,3.28f,.36f,cream);
                    Palm(s*9.03f,z+k*1.06f);
                }
                Tube(V(s*9.79f,2.68f,5.1f),V(s*10.32f,2.68f,5.1f),.035f,.035f,gold,Metal);
                Shaft(s*9.79f,2.45f,5.1f,.26f,.051f,.028f,gold,Metal);
                Oval(V(s*9.79f,2.28f,5.1f),V(.238f,.238f,.238f),shell,Glow,16);
                owner.Lights.Lantern(group.TransformPoint(V(s*9.40f,2.22f,5.1f)));
            }

            // Rose des vents incrustée dans le carrelage, sans ressaut de collision.
            var hub=V(0,floor+.004f,5);
            for(int i=0;i<48;i++)
            {
                var a=Radial(i*PI/24);var b=Radial((i+1)*PI/24);
                Tri(hub,hub+b*1.58f,hub+a*1.58f,deep);
                Quad(hub+a*1.58f,hub+b*1.58f,hub+b*1.633f,hub+a*1.633f,gold,Metal);
                Quad(hub+a*1.69f,hub+b*1.69f,hub+b*1.76f,hub+a*1.76f,sea);
            }
            hub.y+=.003f;
            for(int i=0;i<8;i++)
            {
                float angle=i*PI/4;
                var tip=hub+Radial(angle)*(i%2==0?1.52f:1.05f);
                Tri(hub,tip,hub+Radial(angle-PI/8)*.42f,cream);
                Tri(hub,hub+Radial(angle+PI/8)*.42f,tip,gold,Metal);
            }
            Shaft(0,hub.y,5,.004f,.135f,.135f,bronze,Metal,24);

            // Suspension à trois couronnes en verre opalin sous une rosace.
            Shaft(0,3.275f,5,.10f,1.84f,1.84f,cream,Clay,48);
            Shaft(0,3.264f,5,.032f,1.59f,1.59f,gold,Metal,48);
            Shaft(0,3.245f,5,.04f,1.54f,1.54f,deep,Clay,48);
            for(int i=0;i<3;i++)
            {
                float y=2.516f+i*.203f, r=.41f+i*.325f;
                Shaft(0,y,5,.047f,r+.033f,r+.033f,gold,Metal,36);
                Shaft(0,y+.047f,5,.161f,r,r,cream,Display,36);
            }
            Shaft(0,3.123f,5,.043f,1.12f,1.12f,bronze,Metal,36);
            for(int j=0;j<8;j++)
            {
                Vector3 arm=Radial(j*PI/4);
                Tube(V(0,3.149f,5)+arm,V(0,3.255f,5)+arm*1.25f,.023f,.023f,gold,Metal,6);
            }
            owner.Lights.Lantern(group.TransformPoint(V(0,2.37f,5)));

            // Deux portes de service à vantaux en noyer, encastrées et closes.
            for(int s=-1;s<=1;s+=2)
            {
                float door=s*5.51f;
                B(s*(half+3.28f)/2,1.7f,desk+.33f,half-3.28f,3.4f,.34f,stone);
                Solid(s*(half+3.28f)/2,1.7f,desk+.25f,half-3.28f,3.4f,.50f);
                B(door,1.336f,desk+.11f,2.24f,2.67f,.13f,bronze,Metal);
                B(door,2.708f,desk+.05f,2.38f,.09f,.099f,gold,Metal);
                B(door,2.795f,desk+.12f,2.59f,.086f,.186f,cream);
                for(int k=-1;k<=1;k+=2)
                {
                    float x=door+k*.511f;
                    B(x,1.31f,desk+.04f,1.007f,2.52f,.05f,nut);
                    B(x,1.53f,desk+.014f,.74f,1.70f,.02f,gold,Metal);
                    B(x,1.53f,desk+.004f,.70f,1.655f,.019f,deep,Gloss);
                    Shaft(door+k*.103f,.83f,desk-.033f,.525f,.026f,.026f,gold,Metal);
                    for(int j=0;j<2;j++)B(door+k*.103f,.874f+j*.435f,desk,.038f,.038f,.071f,gold,Metal);
                }
                // Liserés en retrait et joues de l'alcôve de réception.
                B(s*3.29f,1.7f,11.86f,.16f,3.4f,3.73f,sea);
                B(s*3.41f,1.7f,desk+.112f,.26f,3.35f,.201f,bronze,Metal);
                B(s*3.41f,1.77f,desk+.009f,.058f,2.83f,.019f,shell,Display);
                B(s*7.355f,1.95f,desk+.116f,.22f,1.02f,.125f,bronze,Metal);
                B(s*8.875f,1.69f,desk+.106f,1.72f,2.886f,.125f,sea);
                for(int j=-2;j<=2;j++)
                    B(s*(8.875f+j*.293f),1.69f,desk+.029f,.069f,2.61f-.38f*Abs(j),.065f,gold,Metal);
                Shaft(s*7.355f,1.553f,desk+.017f,.795f,.096f,.096f,shell,Glow);
            }
            // Éventail de laiton inspiré d'un coucher de soleil sur l'océan.
            B(0,1.7f,12.65f,6.51f,3.4f,.20f,deep);
            var origin=V(0,1.25f,12.526f);
            for(int i=0;i<24;i++)
            {
                float a=PI*i/24, b=PI*(i+1)/24;
                var p=origin+V(2.871f*Cos(a),1.793f*Sin(a),0);
                var q=origin+V(2.871f*Cos(b),1.793f*Sin(b),0);
                Tri(origin,q,p,i%2==0?teal:sea);
                Tube(p,q,.014f,.014f,gold,Metal,6,false);
                Tube(origin,p,.032f,.009f,gold,Metal,6,false);
            }
            Tube(origin,origin-Vector3.forward*.067f,.732f,.732f,shell,Display,40);
            for(int j=0;j<3;j++)
                B(0,1.25f-j*.133f,12.435f,6.46f-j*.59f,.056f,.034f,gold,Metal);

            // Comptoir. Le réceptionniste occupe le renfoncement derrière le plateau.
            Solid(0,.552f,desk+.402f,6.56f,1.104f,.804f);
            B(0,.543f,desk+.421f,6.54f,1.04f,.684f,sea);
            B(0,.143f,desk+.404f,6.54f,.162f,.716f,bronze,Metal);
            B(0,.238f,desk+.404f,6.54f,.042f,.744f,gold,Metal);
            B(0,1.025f,desk+.404f,6.54f,.041f,.744f,gold,Metal);
            B(0,1.081f,desk+.402f,6.56f,.081f,.804f,deep,Gloss);
            for(int j=-9;j<=9;j++)
                B(j*.34f,.634f,desk+.078f,.048f,.756f,.058f,gold,Metal);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*2.53f;
                Shaft(x,1.119f,10.19f,.063f,.183f,.098f,bronze,Metal,18);
                Shaft(x,1.18f,10.19f,.355f,.023f,.023f,gold,Metal);
                Shaft(x,1.504f,10.19f,.231f,.239f,.154f,cream,Glow,24);
                Shaft(x,1.497f,10.19f,.021f,.243f,.243f,gold,Metal,24);
                Shaft(x,1.732f,10.19f,.016f,.157f,.157f,gold,Metal,24);
                owner.Lights.Showcase(group.TransformPoint(V(s*.83f,2.84f,9.81f)),group.forward*.9f,false);
            }
            // Registre ouvert et sonnette d'hôtel.
            B(.944f,1.145f,10.22f,.591f,.046f,.386f,nut);
            for(int j=0;j<2;j++)B(.804f+j*.28f,1.179f,10.22f,.272f,.026f,.358f,cream);
            Shaft(-.847f,1.12f,10.14f,.032f,.119f,.113f,bronze,Metal);
            Oval(V(-.847f,1.153f,10.14f),V(.096f,.081f,.096f),gold,Metal,18);
            Shaft(-.847f,1.226f,10.14f,.03f,.018f,.021f,bronze,Metal);
        }
    }
}
