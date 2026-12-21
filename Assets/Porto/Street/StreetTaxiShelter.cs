using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Repère de la halle. Le passage public de quatre mètres suit +Z.
        void TaxiShelter()
        {
            const int basalt=0x22292a, zinc=0x53605d, enamel=0x266061;
            const int yellow=0xeeb649, porcelain=0xd6d0bb, lamp=0xffedc7;
            TaxiRoof();
            TaxiKiosk();
            TaxiWaiting();

            void Post(float x,float z)
            {
                B(x,.173f,z,.334f,.346f,.334f,0x8c887c);
                Solid(x,.173f,z,.334f,.346f,.334f);
                Shaft(x,.337f,z,.071f,.168f,.141f,zinc,Metal,20);
                Shaft(x,.408f,z,3.15f,.119f,.099f,enamel,Metal,20);
                Solid(x,1.952f,z,.235f,3.212f,.235f);
                Shaft(x,.856f,z,.114f,.122f,.122f,yellow,Gloss,20);
                Shaft(x,2.542f,z,.174f,.129f,.129f,basalt,Metal,20);
                for(int k=-1;k<=1;k+=2)
                    Tube(V(x,2.639f,z),V(x,3.532f,z+k*.876f),.062f,.047f,enamel,Metal,14);
            }

            void TaxiRoof()
            {
                // Deux ailes en porte-à-faux de part et d'autre d'une verrière cintrée.
                for(int s=-1;s<=1;s+=2)
                {
                    float x=s*5.573f;
                    B(x,3.93f,5,7.834f,.472f,9.975f,porcelain);
                    Solid(x,3.905f,5,7.834f,.616f,9.975f);
                    B(x,4.18f,5,7.834f,.065f,9.979f,zinc,Metal);
                    B(s*9.429f,3.875f,5,.135f,.731f,9.99f,basalt,Metal);
                    B(s*9.498f,3.689f,5,.004f,.095f,9.99f,yellow,Display);
                    B(x,3.649f,5,7.835f,.102f,9.934f,0xa6a18e);
                    for(int j=0;j<3;j++)
                    {
                        // Trois nervures métalliques courant sur la sous-face.
                        B(s*(3.015f+j*2.51f),3.58f,5,.055f,.056f,9.946f,porcelain,Metal);
                    }
                    foreach(float z in new[]{1.164f,6.102f})
                    {
                        Post(2.203f*s,z);
                        Post(9.035f*s,z);
                        B(x,3.539f,z,7.632f,.176f,.137f,enamel,Metal);
                        B(x,3.44f,z,7.675f,.036f,.224f,basalt,Metal);
                    }
                    B(s*2.203f,3.536f,5,.147f,.201f,9.901f,enamel,Metal);
                    B(s*9.035f,3.536f,5,.147f,.201f,9.901f,enamel,Metal);
                    B(s*1.685f,3.947f,5,.119f,.618f,9.981f,zinc,Metal);
                    for(int k=0;k<3;k++)
                    {
                        float z=2.187f+2.69f*k;
                        for(int j=0;j<2;j++)
                        {
                            float u=s*(3.502f+j*3.207f);
                            B(u,3.524f,z,.226f,.153f,1.871f,basalt,Metal);
                            B(u,3.424f,z,.156f,.061f,1.792f,lamp,Glow);
                        }
                    }
                    owner.Lights.Lantern(group.TransformPoint(V(x,3.239f,4.386f)));

                    // Le damier suffit à identifier les taxis.
                    B(6.8f*s,3.835f,-.006f,5.373f,.851f,.25f,enamel,Metal);
                    B(6.8f*s,3.84f,-.139f,5.368f,.616f,.029f,yellow,Gloss);
                    for(int j=0;j<17;j++)
                        B(s*(4.336f+.307f*j),3.84f+(j%2==0?.153f:-.153f),-.161f,.307f,.307f,.022f,basalt);
                    B(s*6.8f,3.433f,-.138f,5.374f,.043f,.046f,lamp,Glow);
                }
                B(0,3.835f,-.006f,8.232f,.851f,.25f,enamel,Metal);
                B(0,3.84f,-.139f,8.232f,.616f,.029f,yellow,Gloss);
                for(int j=0;j<27;j++)
                    B((j-13)*.3048f,3.84f+(j%2==0?-.153f:.153f),-.161f,.3048f,.307f,.022f,basalt);
                B(0,3.433f,-.138f,8.232f,.043f,.046f,lamp,Glow);
                B(0,3.844f,9.914f,18.933f,.646f,.141f,enamel,Metal);
                B(0,3.619f,9.984f,18.891f,.117f,.026f,yellow,Gloss);
                foreach(float z in new[]{.451f,9.535f})
                    B(0,3.976f,z,3.338f,.337f,.755f,porcelain);
                const int steps=24;
                Vector3 Vault(int seg,float z)
                {
                    float t=(seg*2f/steps-1)*.923f;
                    return V(2.09f*Sin(t),2.886f+2.09f*Cos(t),z);
                }
                for(int j=0;j<steps;j++)
                {
                    var a=Vault(j,.802f);var b=Vault(j+1,.802f);
                    var c=Vault(j+1,9.17f);var d=Vault(j,9.17f);
                    if(shopGlass)
                    {
                        Quad(a,d,c,b,Chalk,FinishType.StoreGlass);
                        Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                    }
                    for(int k=0;k<=6;k++)
                    {
                        float z=Lerp(.802f,9.17f,k/6f);
                        Tube(Vault(j,z),Vault(j+1,z),.039f,.039f,zinc,Metal,8,false);
                    }
                    if(j%6==0)Tube(a,d,.047f,.047f,basalt,Metal,12);
                    if(j==steps-1)Tube(b,c,.047f,.047f,basalt,Metal,12);
                }
                // Pignons opaques aux extrémités du lanterneau.
                for(int j=0;j<steps;j++)
                {
                    var a=Vault(j,.802f);var b=Vault(j+1,.802f);
                    var c=Vault(j+1,9.17f);var d=Vault(j,9.17f);
                    Quad(V(a.x,4.126f,a.z),a,b,V(b.x,4.126f,b.z),zinc,Metal);
                    Quad(V(c.x,4.126f,c.z),c,d,V(d.x,4.126f,d.z),zinc,Metal);
                }
                // Signal de point de rencontre double face, au-dessus du passage.
                B(0,3.831f,8.792f,3.449f,.163f,.153f,enamel,Metal);
                Shaft(0,3.405f,8.792f,.394f,.043f,.043f,basalt,Metal);
                Tube(V(0,2.994f,8.652f),V(0,2.994f,8.932f),.463f,.463f,basalt,Metal,48);
                for(int s=-1;s<=1;s+=2)
                {
                    float z=8.792f+s*.153f;
                    Tube(V(0,2.994f,z-.023f*s),V(0,2.994f,z),.415f,.415f,yellow,Display,48);
                    Tube(V(0,3.082f,z),V(0,3.082f,z+s*.023f),.202f,.202f,basalt,Metal,32);
                    Tri(V(-s*.178f,2.989f,z+s*.018f),V(0,2.681f,z+s*.018f),
                        V(s*.178f,2.989f,z+s*.018f),basalt,Metal);
                    Tube(V(0,3.082f,z+s*.023f),V(0,3.082f,z+s*.03f),.097f,.097f,yellow,Display,24);
                }
            }

            void TaxiKiosk()
            {
                const float x=-5.855f;
                const int wood=0xb38b5f, panel=0x385b57;
                // Guichet traversant le soubassement cannelé. Le local technique est fermé.
                B(x,.5f,8.539f,4.25f,1,2.314f,enamel,Metal);
                Solid(x,1.353f,8.539f,4.25f,2.706f,2.314f);
                B(x,.083f,8.539f,4.262f,.166f,2.329f,basalt);
                for(int k=-15;k<=15;k++)
                    B(x+k*.13f,.558f,7.366f,.036f,.746f,.042f,panel,Metal);
                B(x,.972f,7.479f,4.359f,.101f,.775f,wood);
                Solid(x,.972f,7.236f,4.359f,.101f,.289f);
                B(x,.962f,7.084f,4.361f,.035f,.025f,basalt,Metal);
                B(x,1.727f,9.637f,4.24f,1.466f,.119f,porcelain);
                B(x,1.451f,9.703f,4.243f,.199f,.041f,yellow,Gloss);
                for(int s=-1;s<=1;s+=2)
                {
                    float p=x+2.067f*s;
                    B(p,1.69f,8.54f,.108f,1.388f,2.296f,panel,Metal);
                    B(x+s*2.011f,1.711f,7.419f,.126f,1.424f,.126f,basalt,Metal);
                    B(x+s*.784f,1.747f,7.419f,.072f,1.481f,.095f,basalt,Metal);
                    if(shopGlass)
                    {
                        float l=x+s*1.4f;
                        Quad(V(l-.597f,1.008f,7.422f),V(l-.597f,2.404f,7.422f),
                            V(l+.597f,2.404f,7.422f),V(l+.597f,1.008f,7.422f),Chalk,FinishType.StoreGlass);
                    }
                }
                B(x,1.403f,7.414f,1.544f,.047f,.085f,zinc,Metal);
                if(shopGlass)Quad(V(x-.771f,1.4f,7.439f),V(x-.771f,2.4f,7.439f),
                    V(x+.771f,2.4f,7.439f),V(x+.771f,1.4f,7.439f),Chalk,FinishType.StoreGlass);
                B(x,2.433f,8.436f,4.394f,.273f,2.658f,basalt,Metal);
                B(x,2.482f,7.096f,4.392f,.063f,.032f,yellow,Display);
                B(x,2.267f,7.209f,3.826f,.068f,.128f,lamp,Glow);
                B(x,2.614f,8.445f,4.649f,.129f,2.879f,zinc,Metal);
                owner.Lights.Lantern(group.TransformPoint(V(x,2.138f,7.037f)));
                // Porte de service côté allée, serrure et poignée rapportées.
                B(x+2.135f,1.083f,8.714f,.055f,2.16f,1.055f,basalt,Metal);
                B(x+2.169f,1.078f,8.714f,.039f,2.084f,.987f,enamel);
                B(x+2.196f,1.584f,8.714f,.032f,.78f,.764f,0x566b6d,Gloss);
                B(x+2.216f,1.016f,8.359f,.078f,.201f,.042f,Chrome,Metal);

                // Derrière la vitre, plan de ligne graphique, meuble bas et standard du répartiteur.
                B(x-.537f,1.781f,9.546f,2.463f,.958f,.092f,panel);
                B(x-.537f,1.772f,9.487f,2.37f,.865f,.039f,0xe1d8be,Display);
                Vector3 Stop(int j)=>V(x-1.52f+j*.312f,1.81f+Sin(j*1.33f)*.199f,9.461f);
                for(int j=0;j<7;j++)
                {
                    var p=Stop(j);
                    if(j<6)Tube(p,Stop(j+1),.024f,.024f,0xa94e2c);
                    Tube(p,p+V(0,0,-.044f),.038f,.038f,basalt,Metal,12);
                }
                B(x+1.32f,1.558f,9.193f,1.015f,1.139f,.546f,wood);
                for(int k=0;k<4;k++)
                    B(x+1.323f,1.163f+k*.245f,8.907f,.953f,.19f,.033f,0x433c32);
                B(x-.879f,1.094f,7.767f,.481f,.156f,.332f,basalt,Metal);
                B(x-.879f,1.261f,7.803f,.431f,.193f,.212f,zinc,Metal);
                B(x-.879f,1.262f,7.686f,.331f,.096f,.029f,0x293b31,Gloss);
                for(int j=0;j<3;j++)
                    B(x-.985f+j*.1f,1.262f,7.666f,.059f,.026f,.012f,0x9ac596,Glow);
                B(x,1.039f,7.46f,.431f,.027f,.293f,zinc,Metal);
                Shaft(x+.376f,1.017f,7.299f,.027f,.092f,.092f,basalt,Metal);
                Oval(V(x+.376f,1.055f,7.299f),V(.078f,.062f,.078f),Brass,Gloss,16);
                Shaft(x+.376f,1.114f,7.299f,.023f,.016f,.022f,Chrome,Metal);
            }

            void TaxiWaiting()
            {
                const float centre=5.721f;
                // Écran pare-vent derrière les assises. Bande de visibilité à hauteur d'œil.
                for(int j=-2;j<=2;j++)
                {
                    float x=centre+j*1.202f;
                    B(x,1.262f,9.52f,.096f,2.524f,.112f,enamel,Metal);
                    if(j==2)break;
                    if(shopGlass)
                    {
                        var a=V(x,.304f,9.52f);
                        var b=a+V(0,2.135f,0);
                        var c=b+V(1.202f,0,0);
                        var d=a+V(1.202f,0,0);
                        Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                        Quad(d,c,b,a,Chalk,FinishType.StoreGlass);
                    }
                }
                B(centre,.169f,9.52f,4.893f,.338f,.127f,basalt,Metal);
                B(centre,1.344f,9.52f,4.854f,.093f,.124f,yellow,Gloss);
                B(centre,2.478f,9.52f,4.91f,.129f,.148f,enamel,Metal);
                Solid(centre,1.27f,9.52f,4.91f,2.54f,.127f);
                B(centre,2.528f,9.157f,5.027f,.139f,.906f,basalt,Metal);
                Solid(centre,2.528f,9.157f,5.027f,.139f,.906f);
                B(centre,2.447f,8.836f,4.664f,.053f,.117f,lamp,Glow);
                owner.Lights.Lantern(group.TransformPoint(V(centre,2.248f,8.599f)));

                // Coques moulées sur traverse commune. Le dossier se redresse sans cassure.
                var profile=new[]{
                    new Vector2(8.428f,.407f),new Vector2(8.434f,.445f),
                    new Vector2(8.458f,.467f),new Vector2(8.517f,.476f),
                    new Vector2(8.772f,.435f),new Vector2(8.831f,.437f),
                    new Vector2(8.879f,.45f),new Vector2(8.916f,.483f),
                    new Vector2(8.941f,.54f),new Vector2(8.987f,.793f),
                    new Vector2(9.018f,.921f),new Vector2(9.041f,.951f),
                    new Vector2(9.065f,.956f),new Vector2(9.089f,.95f)
                };
                B(centre,.362f,8.745f,4.242f,.109f,.168f,basalt,Metal);
                for(int j=-1;j<=1;j++)
                {
                    float x=centre+j*1.722f;
                    B(x,.045f,8.757f,.177f,.09f,.627f,basalt,Metal);
                    Shaft(x,.09f,8.745f,.267f,.071f,.058f,zinc,Metal);
                }
                for(int j=-3;j<=3;j++)
                {
                    int color=Abs(j)==2?yellow:enamel;
                    float x=centre+j*.622f;
                    B(x,.414f,8.749f,.276f,.052f,.309f,zinc,Metal);
                    Vector3 Corner(int k,int s,float t)
                    {
                        var p=profile[k];
                        float w=k<2?.241f:k>10?.233f:.271f;
                        return V(x+s*w,p.y,p.x)+N(k)*t;
                    }
                    Vector3 N(int k)
                    {
                        var d=profile[Min(k+1,profile.Length-1)]-profile[Max(k-1,0)];
                        return V(0,d.x,-d.y).normalized;
                    }
                    for(int k=0;k<profile.Length-1;k++)
                    {
                        var a=Corner(k,-1,0);var b=Corner(k+1,-1,0);
                        var c=Corner(k+1,1,0);var d=Corner(k,1,0);
                        var e=Corner(k,-1,-.03f);var f=Corner(k+1,-1,-.03f);
                        var g=Corner(k+1,1,-.03f);var h=Corner(k,1,-.03f);
                        var n=N(k);var m=N(k+1);
                        Smooth(a,b,c,d,n,m,m,n,color,Gloss);
                        Smooth(h,g,f,e,-n,-m,-m,-n,color,Gloss);
                        Quad(a,e,f,b,color,Gloss);Quad(d,c,g,h,color,Gloss);
                        if(k==0)Quad(a,d,h,e,color,Gloss);
                        if(k==profile.Length-2)Quad(b,f,g,c,color,Gloss);
                    }
                }
                Solid(centre,.224f,8.695f,4.269f,.448f,.545f);
                Solid(centre,.672f,8.997f,4.249f,.603f,.215f);

                // Pictogramme de correspondance sur le panneau central, sans texte imprimé.
                B(centre,1.879f,9.413f,2.106f,.762f,.148f,basalt,Metal);
                B(centre,1.879f,9.331f,2.001f,.678f,.027f,enamel);
                B(centre-.34f,1.841f,9.305f,.813f,.153f,.032f,Chalk,Display);
                Quad(V(centre-.626f,1.916f,9.297f),V(centre-.5f,2.051f,9.297f),
                    V(centre-.222f,2.051f,9.297f),V(centre-.091f,1.916f,9.297f),Chalk,Display);
                B(centre-.361f,2.082f,9.297f,.145f,.061f,.023f,yellow,Display);
                foreach(int side in new[]{-1,1})
                {
                    float x=centre-.346f+side*.236f;
                    Tube(V(x,1.764f,9.292f),V(x,1.764f,9.277f),.081f,.081f,basalt,Metal,18);
                    Tube(V(x,1.764f,9.276f),V(x,1.764f,9.266f),.051f,.051f,Chalk,Display,16);
                    Tube(V(centre+.532f,1.878f+side*.15f,9.302f),V(centre+.361f,1.878f,9.302f),
                        .038f,.038f,yellow,Display,12);
                }
                B(centre+.589f,1.878f,9.301f,.454f,.069f,.036f,yellow,Display);
            }
        }
    }
}
