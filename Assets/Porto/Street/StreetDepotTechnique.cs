using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Deux corps de bâtiment. Le nu de la façade est à z=0, la chaussée côté -z.
        // Les portails sont fermés, le volume de collision est celui du lot.
        void DepotTechnique(CityPlan.Lot lot)
        {
            const int pine=0x195548, moss=0x548874, mint=0xb1ce95, steel=0x25363a,
                concrete=0xb2ab9e, flashing=0xabb6af, birch=0xdfb687, white=0xf0ead8;
            float half=lot.w*.5f, back=lot.d, mid=back*.5f;
            const float office=7.38f, shed=6.12f;
            B(-half/2,office/2,mid,half,office,back,0x845d42);
            B(half/2,shed/2,mid,half,shed,back,pine);
            B(0,.231f,mid,lot.w+.07f,.462f,back+.062f,concrete);

            // Parement bois posé verticalement. La variation se répète indépendamment
            // de la génération des arbres et des voitures dans le reste de la ville.
            void Cladding(float origin,float span,float low,float high,int side)
            {
                int n=RoundToInt(span/.22f);
                float pitch=span/n;
                for(int i=0;i<n;i++)
                {
                    float u=origin+(i+.5f)*pitch;
                    int tone=Tone(birch,.866f+.021f*((i*7+side*3)%11));
                    float y=(low+high)*.5f,h=high-low;
                    if(side==0||side==2)B(u,y,side==0?-.012f:back+.012f,pitch-.014f,h,.051f,tone);
                    else B(-half-.012f,y,u,.051f,h,pitch-.014f,tone);
                }
            }
            Cladding(-half,half,3.39f,office-.12f,0);
            Cladding(-half,half,.462f,office-.12f,2);
            Cladding(0,back,.462f,office-.12f,1);
            B(-half*.5f,1.89f,-.018f,half-.009f,2.856f,.072f,pine);
            B(-half*.5f,3.35f,-.04f,half,.13f,.163f,steel,Metal);
            // Acrotères sur les deux niveaux, retour de zinc sur le décroché.
            for(int s=-1;s<=1;s+=2)
            {
                float y=s<0?office:shed;
                B(s*half*.5f,y-.077f,mid,half+.149f,.225f,back+.222f,steel,Metal);
                B(s*half*.5f,y+.052f,mid,half+.208f,.045f,back+.272f,flashing,Metal);
                B(s*half*.5f,y+.087f,mid,half-.274f,.048f,back-.306f,0x404745);
                Shaft(s*(half-.19f),.035f,back+.081f,y-.2f,.052f,.052f,steel,Metal,10);
                for(int k=0;k<3;k++)B(s*(half-.19f),.7f+k*2.44f,back+.069f,.128f,.045f,.139f,flashing,Metal);
            }
            B(.03f,(office+shed)/2,mid,.072f,office-shed,back,pine,Metal);
            for(int i=0;i<22;i++)B(.071f,(office+shed)/2,.225f+i*.45f,.024f,office-shed-.24f,.05f,moss,Metal);

            // Châssis en applique sur les bureaux et les deux murs donnant sur le canal.
            // Le matériau Apartment n'émet que la nuit, avec les autres baies du quartier.
            void Ribbon(float x,float y,float w,float h,int panes,int lit=-1,bool rear=false)
            {
                float z=rear?back:0, sign=rear?1:-1;
                B(x,y,z+sign*.054f,w+.136f,h+.134f,.063f,steel,Metal);
                float step=w/panes;
                for(int j=0;j<panes;j++)
                {
                    float a=x-w*.5f+step*j+.024f,b=a+step-.048f;
                    if(rear) (a,b)=(b,a);
                    float t=z+sign*.092f,low=y-h*.5f,high=y+h*.5f;
                    bool warm=j==lit;
                    Quad(V(a,low,t),V(a,high,t),V(b,high,t),V(b,low,t),
                        warm?0x625448:0x253c45,warm?Apartment:Gloss,warm?0xe4cd9f:0x859ea8);
                }
                B(x,y-h*.5f-.043f,z+sign*.094f,w+.21f,.067f,.101f,flashing,Metal);
            }
            Ribbon(-5.25f,5.275f,8.98f,1.798f,8,5);
            for(int i=0;i<4;i++)
            {
                float x=-9.57f+.274f*i;
                B(x,5.301f,-.159f,.071f,2.11f,.208f,birch);
            }
            B(-5.25f,6.284f,-.211f,9.35f,.099f,.529f,pine,Metal);
            Ribbon(-3.616f,1.765f,3.692f,1.487f,3,1);
            Ribbon(-7,1.447f,1.8f,2.704f,2);
            B(-7,2.305f,-.115f,1.881f,.064f,.055f,steel,Metal);
            B(-7,.167f,-.108f,1.825f,.156f,.049f,steel,Metal);
            for(int s=-1;s<=1;s+=2)
            {
                float x=-7+s*.105f;
                Shaft(x,.88f,-.204f,.666f,.017f,.017f,flashing,Metal,10);
                for(int i=0;i<2;i++)B(x,.936f+.542f*i,-.154f,.025f,.027f,.107f,flashing,Metal);
                B(-7+s*.452f,1.333f,-.102f,.798f,.056f,.01f,mint);
            }
            B(-7,.033f,-.13f,2.18f,.066f,.33f,concrete);
            B(-5.767f,1.312f,-.117f,.184f,.344f,.116f,steel,Metal);
            B(-5.767f,1.36f,-.181f,.119f,.074f,.014f,mint,Glow);

            // Marquise suspendue et emblème à deux feuilles, sans enseigne textuelle.
            B(-6.59f,3.11f,-.735f,5.18f,.147f,1.63f,steel,Metal);
            B(-6.59f,3.113f,-1.556f,5.23f,.157f,.049f,moss,Metal);
            B(-6.59f,3.018f,-.75f,4.843f,.045f,1.367f,birch);
            B(-7,2.985f,-1.21f,1.542f,.033f,.088f,white,Glow);
            for(int i=0;i<2;i++)
            {
                float x=-8.67f+i*4.168f;
                Tube(V(x,3.978f,-.067f),V(x,3.178f,-1.377f),.026f,.026f,steel,Metal,8);
                B(x,3.961f,-.08f,.138f,.162f,.093f,steel,Metal);
            }
            owner.Lights.Lantern(group.TransformPoint(V(-7,2.83f,-1.15f)));
            Tube(V(-9.197f,1.803f,-.096f),V(-9.197f,1.803f,-.152f),.594f,.594f,white,Clay,40);
            for(int s=-1;s<=1;s+=2)
            {
                var start=V(-9.197f+.013f*s,1.667f,-.162f);
                var end=V(-9.197f+.387f*s,s<0?1.942f:2.105f,-.162f);
                var bend=V(-.166f*s,.15f,0);
                for(int j=0;j<9;j++)
                {
                    float a=j/9f,b=(j+1)/9f;
                    var p=start+(end-start)*a;
                    var q=start+(end-start)*b;
                    var u=bend*(4*a*(1-a));var v=bend*(4*b*(1-b));
                    int color=s<0?moss:pine;
                    if(j==0)Tri(p,q+v*s,q-v*s,color);
                    else if(j==8)Tri(p+u*s,q,p-u*s,color);
                    else Quad(p+u*s,q+v*s,q-v*s,p-u*s,color);
                }
            }
            B(-9.197f,1.579f,-.168f,.048f,.243f,.018f,pine);

            // Deux portes sectionnelles devant les travées de remisage.
            // Leurs axes correspondent aux marques du seuil, à 3 et 7,5 m.
            B(5.25f,2.289f,-.03f,10.12f,4.578f,.072f,0x447462);
            for(int gate=0;gate<2;gate++)
            {
                float x=3+4.5f*gate;
                B(x,2.16f,-.072f,4.086f,4.32f,.043f,steel,Metal);
                for(int j=0;j<8;j++)
                {
                    float y=.34f+j*.516f;
                    B(x,y,-.107f,3.8f,.499f,.044f,Tone(moss,1.041f+.021f*(j%2)),Metal);
                    if(j==3)
                    {
                        for(int k=-1;k<=1;k++)
                        {
                            float center=x+k*1.197f;
                            B(center,y,-.138f,1.126f,.395f,.034f,steel,Metal);
                            Quad(V(center-.524f,y-.159f,-.16f),V(center-.524f,y+.159f,-.16f),
                                V(center+.524f,y+.159f,-.16f),V(center+.524f,y-.159f,-.16f),
                                0x1d313a,Gloss,0x738c96);
                        }
                    }
                    else
                    {
                        B(x,y+.202f,-.135f,3.79f,.025f,.019f,0x729e8b,Metal);
                        B(x,y-.182f,-.133f,3.79f,.019f,.017f,0x3e6559);
                    }
                }
                B(x,.059f,-.123f,3.806f,.105f,.079f,steel);
                B(x,.432f,-.154f,.412f,.077f,.068f,steel,Metal);
                for(int s=-1;s<=1;s+=2)
                {
                    float rail=x+1.97f*s;
                    B(rail,2.135f,-.152f,.133f,4.27f,.168f,steel,Metal);
                    B(rail,.403f,-.223f,.155f,.806f,.125f,0x192327);
                    for(int k=0;k<2;k++)B(rail,.307f+k*.302f,-.287f,.138f,.118f,.022f,0xe8ac43);
                }
                B(x,4.26f,-.152f,4.134f,.174f,.186f,steel,Metal);
                B(x,4.453f,-.268f,1.796f,.112f,.476f,steel,Metal);
                B(x,4.386f,-.388f,1.593f,.044f,.112f,white,Glow);
            }
            // Claire-voie en bois au-dessus des linteaux, avec bande de jour.
            Cladding(0,half,4.611f,shed-.156f,0);
            Ribbon(5.25f,5.254f,8.613f,.73f,8,1);
            B(5.25f,4.581f,-.086f,10.53f,.072f,.215f,steel,Metal);

            // Façades latérales. Fenêtres de bureaux dans le bois et lanterneau
            // filant dans le bardage de la halle côté passage piéton.
            for(int i=0;i<3;i++)
            {
                float z=1.906f+i*3.094f;
                for(int floor=0;floor<2;floor++)
                {
                    float y=1.86f+3.387f*floor;
                    B(-half-.061f,y,z,.06f,1.727f,1.876f,steel,Metal);
                    bool lit=i==2&&floor==0;
                    B(-half-.097f,y,z,.015f,1.568f,1.734f,lit?0xc7ab7c:0x435663,lit?Apartment:Gloss);
                    B(-half-.112f,y,z-.272f,.032f,1.618f,.061f,steel,Metal);
                    B(-half-.093f,y-.866f,z,.106f,.069f,1.981f,flashing,Metal);
                }
            }
            for(int j=0;j<26;j++)
            {
                float z=.202f+j*(back-.404f)/25;
                B(half+.019f,3.224f,z,.057f,5.509f,.053f,0x376c59,Metal);
                B(.189f+j*(half-.578f)/25,3.224f,back+.02f,.051f,5.509f,.062f,0x376c59,Metal);
            }
            B(half+.072f,4.32f,mid,.054f,1.671f,8.725f,steel,Metal);
            for(int j=0;j<6;j++)
                B(half+.108f,4.32f,mid+(j-2.5f)*1.424f,.024f,1.515f,1.364f,
                    j==4?0xac9676:0x4f6970,j==4?Apartment:Gloss);

            // Côté canal, reprendre les baies de bureaux et les grilles de
            // ventilation sous le bandeau des ateliers.
            Ribbon(-5.25f,5.263f,8.51f,1.75f,6,2,true);
            Ribbon(-5.25f,1.825f,6.964f,1.474f,5,-1,true);
            Ribbon(5.25f,4.386f,8.54f,1.395f,7,4,true);
            for(int i=0;i<3;i++)
            {
                float x=2.19f+i*3.054f;
                B(x,1.583f,back+.075f,2.128f,1.626f,.058f,steel,Metal);
                for(int k=0;k<11;k++)
                    B(x,.922f+.133f*k,back+.122f,1.968f,.069f,.052f,0x688079,Metal);
            }
        }
    }
}
