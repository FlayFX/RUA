using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // L'atelier. Les deux vitrines se prolongent en têtes de rayon, puis
        // une boucle autour de chaque établi rejoint le comptoir du fond.
        void Outillage(CityPlan.Lot lot)
        {
            const int graphite=0x242d33, slate=0x38454a, pale=0xe9e4d4, steel=0xaab9b9,
                zinc=0x778382, ash=0xb88b55, orange=0xe87d2b, yellow=0xe2aa31,
                teal=0x21706f, red=0xb53f2e, blue=0x335573, white=0xf7f5db;
            const float floor=.04f, front=6.65f, mid=4.45f;
            float half=lot.w/2;
            void Block(float x,float y,float z,float w,float h,float d,int color)
            {
                B(x,y,z,w,h,d,color);
                Solid(x,y,z,w,h,d);
            }

            // Dalle et plafond nervuré. Les allées ont un marquage commun aux établis.
            Block(0,0,lot.d/2,lot.w,2*floor,lot.d,0x97968c);
            ShopWall(0,3.516f,lot.d/2,lot.w,.168f,lot.d,0xbbb9ac,0xcacac9,Vector3.down);
            ShopWall(0,1.73f,lot.d-.12f,lot.w,3.46f,.24f,0x928f7f,0x878888,Vector3.back);
            for(int j=1;j<5;j++)B(0,.041f,2*j,lot.w,.003f,.014f,0x746f65);
            for(int j=-3;j<=3;j++)B(2*j,.041f,5,.014f,.002f,10,0x746f65);
            B(0,.047f,.774f,2.49f,.014f,1.418f,graphite);
            for(int j=-4;j<=4;j++)B(0,.056f,.774f+.14f*j,2.434f,.006f,.04f,slate);
            for(int j=0;j<5;j++)
            {
                float z=.72f+2.03f*j;
                B(0,3.352f,z,15.64f,.17f,.129f,slate,Metal);
                B(0,3.257f,z,15.64f,.038f,.249f,zinc,Metal);
                for(int k=-1;k<=1;k++)
                {
                    float x=k*5.19f;
                    B(x,3.182f,z,2.46f,.114f,.331f,graphite,Metal);
                    B(x,3.11f,z,2.349f,.04f,.231f,white,Glow);
                }
            }
            owner.Lights.Lantern(group.TransformPoint(V(0,2.95f,6.32f)));
            owner.Lights.Lantern(group.TransformPoint(V(0,2.977f,2.71f)));

            // Portique d'entrée et vitrages. L'enseigne est une clé mixte émaillée.
            ShopWall(0,3.12f,.049f,lot.w,.96f,.38f,graphite,0x393a3b,Vector3.forward);
            B(0,3.427f,-.169f,lot.w,.066f,.083f,orange,Metal);
            B(0,2.702f,-.173f,lot.w,.075f,.104f,orange,Metal);
            B(0,2.579f,-.252f,3.42f,.123f,.97f,slate,Metal);
            B(0,2.505f,-.612f,2.72f,.038f,.051f,white,Glow);
            var jaw=V(.544f,3.16f,-.202f);
            var ring=V(-.533f,2.98f,-.202f);
            Tube(ring,jaw,.063f,.059f,orange,Display,14);
            Tube(ring,ring+V(0,0,-.032f),.186f,.186f,orange,Display,24);
            Tube(ring+V(0,0,-.033f),ring+V(0,0,-.048f),.098f,.098f,graphite,Metal,6);
            foreach(int s in new[]{-1,1})
            {
                var elbow=jaw+V(.092f,s*.131f,0);
                Tube(jaw,elbow,.062f,.049f,orange,Display,12);
                Tube(elbow,elbow+V(.179f,.026f,0),.049f,.04f,orange,Display,12);
                ShopWall(s*(half-.12f),1.73f,5,.24f,3.46f,10,0xc2bca6,0xb3b4b4,Vector3.left*s);
                B(s*7.564f,1.335f,.04f,.872f,2.67f,.34f,slate,Metal);
                B(s*1.411f,1.334f,.012f,.162f,2.668f,.291f,orange,Metal);
                B(s*4.636f,.168f,.002f,6.434f,.336f,.196f,graphite,Metal);
                B(s*4.636f,.326f,-.087f,6.41f,.052f,.079f,orange);
                B(s*4.636f,2.538f,.018f,6.416f,.19f,.18f,slate,Metal);
                Solid(s*4.665f,1.326f,.036f,6.67f,2.652f,.234f);
                if(shopGlass)
                {
                    var a=V(1.489f*s,.337f,.003f);var b=V(1.489f*s,2.454f,.003f);
                    var c=V(7.14f*s,2.454f,.003f);var d=V(7.14f*s,.337f,.003f);
                    Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                    Quad(d,c,b,a,Chalk,FinishType.StoreGlass);
                }
                // Le socle des anciennes vitrines était à 10 cm du sol.
                float bay=s*4.55f;
                B(bay,.071f,1.21f,6.432f,.066f,2.17f,graphite);
                ShopTools(bay,6.52f,false);
                Solid(bay,1.19f,1.33f,6.43f,2.38f,2.66f);
                owner.Lights.Showcase(group.TransformPoint(V(bay,2.475f,.064f)),group.forward,true);
                // Dos de vitrine habillé en panneau de rangement côté magasin.
                B(bay,1.238f,2.235f,6.407f,2.413f,.082f,graphite);
                B(bay,2.34f,2.307f,6.416f,.125f,.067f,s<0?orange:teal);
                B(bay,1.153f,2.422f,6.417f,2.178f,.321f,slate);
                for(int r=0;r<4;r++)
                {
                    float y=.27f+.48f*r;
                    B(bay,y-.029f,2.423f,6.406f,.058f,.489f,zinc,Metal);
                    for(int j=0;j<9;j++)
                    {
                        float x=bay+(j-4)*.681f;
                        int c=s<0?(j<3?red:j<6?orange:blue):Tone(r==0?0x374f6c:r==1?0x427363:r==2?0xa24f36:0xb68f52,.75f+.061f*j);
                        B(x,y+.166f,2.572f,.622f,.313f,.143f,c);
                        B(x,y+.166f,2.646f,.216f,.081f,.011f,pale);
                        B(x,y+.263f,2.655f,.117f,.035f,.022f,graphite);
                    }
                }
                SideRack(s);
            }

            void Case(float x,float y,float z,int paint)
            {
                B(x,y+.17f,z,.588f,.34f,.37f,paint);
                B(x,y+.162f,z,.606f,.041f,.383f,graphite);
                foreach(int s in new[]{-1,1})
                {
                    B(x+s*.179f,y+.177f,z-.19f,.074f,.088f,.025f,steel,Metal);
                    B(x+s*.08f,y+.376f,z,.039f,.073f,.061f,graphite);
                }
                B(x,y+.421f,z,.197f,.04f,.061f,graphite);
            }

            void SideRack(int s)
            {
                float x=7.423f*s;
                B(x,1.287f,4.653f,.661f,2.493f,3.985f,graphite);
                Solid(7.313f*s,1.276f,4.653f,.918f,2.5f,3.99f);
                B(x-s*.416f,2.436f,4.65f,.167f,.184f,3.988f,s>0?teal:orange);
                for(int k=-1;k<=1;k++)B(x-s*.386f,1.225f,4.65f+1.893f*k,.13f,2.31f,.083f,zinc,Metal);
                for(int i=0;i<4;i++)
                {
                    float y=.299f+i*.526f;
                    B(x-s*.414f,y-.033f,4.65f,.281f,.066f,3.82f,zinc,Metal);
                    for(int j=0;j<8;j++)
                    {
                        float z=3.015f+.469f*j;
                        if(s<0)
                        {
                            float h=.332f+.065f*Sin(j*7+i);
                            B(x-s*.417f,y+h*.5f,z,.189f,h,.392f,j<4?blue:0xb6976a);
                            B(x-s*.514f,y+.093f,z,.013f,.092f,.362f,j<4?steel:red);
                        }
                        else
                        {
                            float u=x-.417f;
                            int dye=i==0?blue:i==1?teal:i==2?red:yellow;
                            Shaft(u,y,z,.351f,.161f,.164f,pale,Clay,16);
                            Shaft(u,y+.065f,z,.19f,.165f,.166f,Tone(dye,.71f+j*.078f),Clay,16);
                            Shaft(u,y+.351f,z,.031f,.174f,.174f,steel,Metal,16);
                        }
                    }
                }
            }

            // Établis de démonstration. Le retour de rayon de part et d'autre
            // reste large de plus de 1,5 m, même avec les armoires latérales.
            const float deck=.89f;
            foreach(int s in new[]{-1,1})
            {
                float x=s*3.83f;
                int hue=s<0?0xae4629:teal;
                Solid(x,.918f,mid,2.56f,1.776f,1.18f);
                B(x,.115f,mid,2.407f,.15f,1.022f,graphite);
                B(x,.488f,mid,2.458f,.607f,1.074f,hue,Metal);
                B(x,.84f,mid,2.56f,.1f,1.18f,ash);
                for(int face=-1;face<=1;face+=2)
                {
                    for(int row=0;row<3;row++)
                    {
                        float y=.293f+row*.194f;
                        B(x,y,mid+face*.541f,2.334f,.167f,.022f,Tone(hue,1.17f));
                        B(x,y+.038f,mid+face*.565f,1.94f,.042f,.037f,graphite,Metal);
                        B(x,y+.052f,mid+face*.581f,1.916f,.017f,.015f,steel,Metal);
                    }
                    B(x,.839f,mid+face*.59f,2.47f,.06f,.009f,pale);
                    B(x,2.459f,mid+face*.033f,2.076f,.289f,.066f,hue);
                    for(int j=-1;j<=1;j++)B(x+j*.086f,2.46f,mid+face*.072f,.048f,.16f,.015f,pale);
                }
                for(int k=-1;k<=1;k+=2)
                    Shaft(x+.898f*k,2.579f,mid,.855f,.012f,.012f,graphite,Metal,8);
                B(x,2.285f,mid,2.073f,.063f,.224f,graphite,Metal);
                B(x,2.245f,mid,1.992f,.02f,.143f,white,Glow);
                owner.Lights.Lantern(group.TransformPoint(V(x,2.146f,mid)));
            }

            // Touret double, carters arrondis, deux grains de meule, pare-étincelles.
            const int casing=0x4f5052,shroud=0x252627,button=0x742c29;
            void Grinder(float x)
            {
                B(x,deck+.051f,mid,.81f,.102f,.597f,graphite,Metal);
                B(x,deck+.224f,mid,.47f,.273f,.417f,casing,Metal);
                B(x,deck+.18f,mid-.249f,.185f,.176f,.116f,steel);
                B(x,deck+.188f,mid-.313f,.127f,.108f,.052f,button,Gloss);
                var motor=V(x,deck+.439f,mid);
                Tube(motor-Vector3.right*.329f,motor+Vector3.right*.329f,.211f,.211f,casing,Metal,28);
                for(int h=-2;h<=2;h++)
                    Tube(motor+V(.093f*h-.019f,0,0),motor+V(.093f*h+.019f,0,0),.229f,.229f,casing,Metal,26);
                foreach(int s in new[]{-1,1})
                {
                    Vector3 P(float f)=>motor+Vector3.right*s*f;
                    Tube(P(.311f),P(.412f),.148f,.088f,zinc,Metal,22);
                    Tube(P(.401f),P(.458f),.309f,.309f,shroud,Metal,32);
                    Tube(P(.457f),P(.567f),.273f,.273f,s<0?0x6b6b6b:0x969697,Clay,36);
                    Tube(P(.567f),P(.585f),.118f,.118f,steel,Metal,22);
                    Tube(P(.585f),P(.617f),.069f,.069f,graphite,Metal,6);
                    float u=x+s*.516f;
                    B(u,deck+.298f,mid-.3f,.218f,.031f,.137f,steel,Metal);
                    B(x+s*.417f,deck+.358f,mid-.32f,.039f,.143f,.073f,graphite);
                    for(int j=0;j<12;j++)
                    {
                        float a=j*PI/12,b=(j+1)*PI/12;
                        Vector3 Hood(float offset,float angle)=>P(offset)+V(0,.312f*Sin(angle),.312f*Cos(angle));
                        var p=Hood(.409f,a);var q=Hood(.617f,a);
                        var r=Hood(.617f,b);var t=Hood(.409f,b);
                        Quad(p,q,r,t,shroud,Metal);
                        Quad(t,r,q,p,casing,Metal);
                    }
                }
            }
            Grinder(-3.436f);
            Case(-4.676f,deck,mid,blue);

            // Compresseur sur roulettes avec manomètre et grille de refroidissement.
            void Compressor(float x)
            {
                float y=deck+.349f;
                Tube(V(x-.543f,y,mid),V(x+.543f,y,mid),.269f,.269f,shroud,Gloss,34);
                foreach(int s in new[]{-1,1})
                {
                    Oval(V(x+.543f*s,y,mid),V(.182f,.269f,.269f),shroud,Gloss,22);
                    float z=mid+s*.221f;
                    Tube(V(x+.394f,deck+.136f,z-.076f),V(x+.394f,deck+.136f,z+.076f),
                        .136f,.136f,graphite,Clay,24);
                    Tube(V(x+.394f,deck+.136f,z),V(x+.394f,deck+.136f,z+.093f*s),
                        .06f,.06f,steel,Metal,18);
                    B(x-.388f,deck+.068f,mid+s*.11f,.119f,.134f,.109f,graphite);
                    Tube(V(x+.524f,y+.166f,mid+s*.121f),V(x+.836f,y+.457f,mid+s*.145f),.022f,.022f,steel,Metal);
                }
                Tube(V(x+.836f,y+.457f,mid-.165f),V(x+.836f,y+.457f,mid+.165f),.037f,.037f,graphite,Clay,16);
                B(x,y+.286f,mid,.893f,.074f,.388f,zinc,Metal);
                B(x+.11f,y+.424f,mid,.514f,.221f,.308f,graphite);
                for(int j=-3;j<=3;j++)
                    B(x+.11f+j*.061f,y+.417f,mid-.164f,.023f,.174f,.031f,zinc,Metal);
                Shaft(x-.278f,y+.321f,mid,.143f,.037f,.037f,zinc,Metal);
                var gauge=V(x-.278f,y+.501f,mid);
                Tube(gauge,gauge+V(0,0,-.092f),.102f,.102f,graphite,Metal,22);
                Tube(gauge+V(0,0,-.092f),gauge+V(0,0,-.099f),.083f,.083f,white,Display,22);
                Tube(gauge+V(0,0,-.104f),gauge+V(.038f,.052f,-.104f),.008f,.005f,button);
            }
            Compressor(3.426f);
            Case(4.716f,deck,mid,teal);

            // Les deux panneaux d'essai sont solidaires du comptoir.
            // Les machines se détachent sur l'acier sombre du râtelier.
            void Driver(float x,float y,float z,int body)
            {
                B(x,y+.052f,z,.354f,.104f,.209f,graphite);
                B(x,y+.132f,z,.331f,.069f,.18f,body);
                Tube(V(x+.048f,y+.158f,z),V(x-.008f,y+.395f,z),.077f,.069f,graphite,Clay,14);
                B(x-.084f,y+.342f,z,.091f,.085f,.109f,body);
                var c=V(x,y+.464f,z);
                Vector3 P(float u)=>c+Vector3.right*u;
                Tube(P(-.166f),P(.19f),.112f,.121f,body,Clay,18);
                Tube(P(.19f),P(.218f),.115f,.091f,graphite,Clay,18);
                Tube(P(-.219f),P(-.166f),.097f,.111f,steel,Metal,18);
                Tube(P(-.319f),P(-.219f),.054f,.087f,graphite,Metal,18);
                Tube(P(-.43f),P(-.312f),.011f,.023f,steel,Metal,10);
                for(int i=0;i<3;i++)B(x+.064f+.033f*i,y+.476f,z-.114f,.011f,.052f,.017f,graphite);
            }
            foreach(int s in new[]{-1,1})
            {
                float x=s*5.093f;
                int hue=s<0?orange:teal;
                B(x,1.583f,7.041f,5.306f,3.086f,.133f,graphite);
                B(x,1.558f,6.967f,5.115f,2.777f,.042f,0x393a3b);
                B(x,2.873f,6.927f,5.182f,.279f,.097f,hue);
                B(x,2.676f,6.814f,5.186f,.106f,.436f,graphite,Metal);
                B(x,2.61f,6.693f,4.955f,.03f,.073f,white,Glow);
                B(x,.455f,6.865f,5.31f,.83f,.43f,graphite,Metal);
                B(x,.896f,6.84f,5.342f,.087f,.504f,ash);
                for(int k=-3;k<=3;k++)Case(x+k*.711f,.94f,6.764f,k%3==0?slate:hue);
                B(x,1.547f,6.82f,5.136f,.093f,.458f,steel,Metal);
                for(int k=-2;k<=2;k++)
                {
                    float u=x+k*.953f;
                    if(s<0)Driver(u,1.593f,6.741f,k%2==0?0xb7b8b8:casing);
                    else
                    {
                        // Couronnes de câble sur des broches horizontales.
                        int cord=k%2==0?0x993d2a:0x256e78;
                        float radius=.379f-.028f*(k+2);
                        Tube(V(u,2.079f,6.962f),V(u,2.079f,6.629f),.045f,.045f,steel,Metal,12);
                        for(int h=0;h<4;h++)
                        {
                            float z=6.936f-.062f*h;
                            Tube(V(u,2.079f,z),V(u,2.079f,z-.052f),radius,radius,cord,Gloss,26);
                        }
                        Tube(V(u,2.079f,6.696f),V(u,2.079f,6.671f),radius*.68f,radius*.68f,ash,Clay,24);
                        Tube(V(u,2.079f,6.671f),V(u,2.079f,6.653f),radius*.31f,radius*.31f,graphite,Clay,18);
                    }
                }
                Solid(x,1.56f,front+.229f,5.396f,3.04f,.458f);
            }

            // Comptoir, lecteur de carte et rayonnage de retrait des commandes.
            Solid(0,1.217f,front+.5f,4.81f,2.354f,1);
            B(0,.57f,7.178f,4.829f,1.063f,.938f,graphite);
            B(0,.582f,6.721f,4.761f,.807f,.109f,teal);
            B(0,.898f,6.656f,4.766f,.075f,.059f,orange);
            B(0,1.101f,7.16f,4.914f,.104f,1.07f,ash);
            B(0,1.083f,6.612f,4.922f,.065f,.033f,pale);
            B(.962f,1.189f,7.284f,.39f,.061f,.289f,graphite);
            B(.962f,1.387f,7.316f,.089f,.366f,.103f,zinc,Metal);
            B(.962f,1.566f,7.237f,.654f,.409f,.088f,graphite);
            B(.962f,1.566f,7.184f,.307f,.243f,.047f,slate);
            B(-.692f,1.21f,6.857f,.181f,.115f,.261f,graphite);
            B(-.692f,1.271f,6.817f,.144f,.012f,.145f,0x89bdb5,Display);
            Case(-1.87f,1.153f,7.15f,orange);
            B(0,1.72f,9.668f,4.79f,3.352f,.258f,0x393a3b);
            for(int row=0;row<4;row++)
            {
                float y=.223f+.697f*row;
                B(0,y,9.385f,4.824f,.079f,.65f,orange,Metal);
                for(int k=-3;k<=3;k++)
                {
                    if((row+2*k)%7==0)continue;
                    float x=.641f*k,h=.351f+.053f*((k+3+row)%4);
                    B(x,y+.0395f+h*.5f,9.341f,.589f,h,.464f,k%3==0?0xb59264:0xa57b4c);
                    B(x,y+.0395f+h*.5f,9.104f,.077f,h,.014f,pale);
                    B(x+.142f,y+.167f,9.097f,.117f,.069f,.016f,white);
                }
            }
        }
    }
}
