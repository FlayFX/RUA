using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Boutique sportive de 12 × 11 m, les présentoirs longent les murs.
        void Blason(CityPlan.Lot lot)
        {
            const int fir=0x154239, pine=0x285847, shade=0x102f2b, oak=0x915736,
                walnut=0x563223, dark=0x321f1b, hide=0xa65b2c, gilt=0xd4a559,
                plaster=0xf1deba, milk=0xffdd9b, crimson=0x9b372b, felt=0x354145;
            const float floor=.04f, desk=7.30f, aisle=4.25f;
            float half=lot.w*.5f;

            void Wall(float x,float y,float z,float w,float h,float d,int color)
            {
                B(x,y,z,w,h,d,color);
                Solid(x,y,z,w,h,d);
            }
            void Target(float x,float y,float z,float r)
            {
                for(int i=0;i<6;i++)
                {
                    float radius=r*(i==0?1:i==1?.951f:i==2?.797f:i==3?.606f:i==4?.39f:.158f);
                    int color=i==0?gilt:i==5?crimson:i%2==1?plaster:shade;
                    Tube(V(x,y,z),V(x,y,z-.019f),radius,radius,color,i==0?Metal:Clay,32);
                    z-=.018f;
                }
            }

            // Socle, fonds et plafonds. Seuil centré de 2,80 m pour la grille.
            Solid(0,0,lot.d/2,lot.w,floor*2,lot.d);
            Wall(0,3.49f,lot.d/2,lot.w,.22f,lot.d,plaster);
            Wall(0,1.7f,lot.d-.11f,lot.w,3.4f,.22f,fir);
            Wall(0,3.10f,.10f,lot.w,1,.20f,fir);
            B(0,3.497f,-.094f,lot.w,.172f,.24f,pine);
            B(0,3.367f,-.084f,lot.w,.055f,.202f,gilt,Metal);
            B(0,2.676f,-.076f,lot.w,.14f,.205f,pine);
            B(0,2.78f,-.117f,lot.w,.037f,.114f,gilt,Metal);

            // Écu découpé, filet de laiton et cocarde. Aucun lettrage.
            void Shield(float scale,float z,int color)
            {
                var c=V(0,3.041f,z);
                var u=Vector3.up*scale;
                var v=Vector3.right*scale;
                Quad(c-v*.91f+u*.78f,c+v*.91f+u*.78f,c+v*.91f-u*.17f,c-v*.91f-u*.17f,color);
                for(int s=-1;s<=1;s+=2)
                {
                    var left=c-v*.91f-u*.17f;
                    var right=c+v*.91f-u*.17f;
                    var a=c+v*(s*.66f)-u*.59f;
                    if(s<0)Tri(left,c-u*.17f,a,color);
                    else Tri(right,a,c-u*.17f,color);
                    if(s<0)Tri(c-u*.17f,c-u*.99f,a,color);
                    else Tri(c-u*.17f,a,c-u*.99f,color);
                }
            }
            Shield(.44f,-.206f,gilt);
            Shield(.39f,-.216f,shade);
            Target(0,3.06f,-.22f,.216f);
            for(int s=-1;s<=1;s+=2)
            {
                Wall(s*(half-.11f),1.7f,lot.d/2,.22f,3.4f,lot.d,plaster);
                B(s*.995f,3.037f,-.063f,1.02f,.035f,.065f,gilt,Metal);
                B(s*.883f,2.963f,-.063f,.79f,.017f,.065f,gilt,Metal);
                float x=s*3.70f;
                Solid(x,1.30f,.1f,4.60f,2.60f,.2f);
                B(x,.262f,.04f,4.6f,.524f,.269f,fir);
                B(x,.097f,.01f,4.6f,.165f,.301f,shade);
                B(x,.533f,.027f,4.6f,.069f,.308f,gilt,Metal);
                for(int i=0;i<4;i++)
                {
                    float px=x+(i-1.5f)*.981f;
                    B(px,.332f,-.098f,.887f,.234f,.033f,pine);
                    B(px,.332f,-.117f,.802f,.159f,.012f,fir);
                }
                // Deux grandes baies à imposte et à petits bois.
                if(shopGlass)
                {
                    var a=V(x-2,.54f,.073f);var b=V(x-2,2.61f,.073f);
                    var c=V(x+2,2.61f,.073f);var d=V(x+2,.54f,.073f);
                    Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                    Quad(d,c,b,a,Chalk,FinishType.StoreGlass);
                }
                for(int k=-3;k<=3;k++)B(x+k*.493f,1.59f,.05f,k==0?.082f:.032f,2.07f,.108f,fir);
                for(int k=0;k<3;k++)B(x,1.050f+k*.52f,.049f,4.04f,k==2?.072f:.034f,.109f,fir);
                for(int k=-1;k<=1;k+=2)
                {
                    float p=x+k*2.126f;
                    B(p,1.35f,.02f,.348f,2.7f,.356f,pine);
                    B(p,.34f,-.012f,.348f,.673f,.371f,fir);
                    B(p,2.502f,-.02f,.348f,.125f,.395f,gilt,Metal);
                    B(p,1.52f,-.168f,.201f,1.57f,.027f,fir);
                    B(p,1.51f,-.186f,.051f,1.42f,.015f,gilt,Metal);
                }

                // Toile rayée sur tringles de laiton, feston en bordure.
                for(int k=-6;k<=6;k++)
                {
                    float p=x+.316f*k;
                    int cloth=k%2==0?pine:plaster;
                    var a=V(p-.158f,3.242f,-.077f);var b=V(p+.158f,3.242f,-.077f);
                    var c=V(p+.158f,2.75f,-1.021f);var d=V(p-.158f,2.75f,-1.021f);
                    Quad(a,b,c,d,cloth);
                    Quad(d,c,b,a,cloth);
                    B(p,2.672f,-1.015f,.316f,.157f,.025f,cloth);
                    Oval(V(p,2.595f,-1.015f),V(.158f,.067f,.014f),cloth,Clay,12);
                }
                Tube(V(x-2.085f,2.75f,-1.02f),V(x+2.085f,2.75f,-1.02f),.028f,.028f,gilt,Metal,10);
                for(int k=-1;k<=1;k+=2)
                {
                    float p=x+k*2.045f;
                    Tube(V(p,2.364f,-.127f),V(p,2.75f,-1.012f),.022f,.022f,gilt,Metal);
                }
            }

            // Lattes décalées et tapis tissé : même sol continu sous les accessoires.
            B(0,.006f,lot.d/2,lot.w,.056f,lot.d,dark);
            for(int row=0;row<40;row++)
            {
                float z=.1375f+row*.275f;
                for(int j=-1;j<6;j++)
                {
                    float start=-half+j*2+(row%3)*.624f;
                    float x0=Max(-half,start),x1=Min(half,start+2);
                    if(x0>=x1)continue;
                    int plank=Tone(oak,.85f+.023f*((row*7+j+2)%11));
                    Quad(V(x0,floor,z-.136f),V(x0,floor,z+.136f),
                        V(x1-.003f,floor,z+.136f),V(x1-.003f,floor,z-.136f),plank);
                }
            }
            B(0,.045f,3.83f,3.09f,.009f,6.16f,crimson);
            B(0,.052f,3.83f,2.85f,.007f,5.92f,0xb78e52);
            B(0,.057f,3.83f,2.78f,.006f,5.85f,0x793127);
            for(int s=-1;s<=1;s+=2)
                B(s*1.326f,.061f,3.83f,.028f,.004f,5.73f,0xbd845a);

            // Les deux types de présentoir ont le même socle bas qui matérialise
            // la limite du passage jusque sous la glace de la vitrine.
            void Etui(float x,float y,float z,int leather)
            {
                // Valisette et ses sangles, poignée rabattue au-dessus.
                B(x,y+.167f,z,.849f,.334f,.251f,leather);
                B(x,y+.133f,z,.856f,.022f,.26f,dark);
                for(int k=-1;k<=1;k+=2)
                {
                    B(x+k*.276f,y+.166f,z,.047f,.342f,.258f,dark);
                    B(x+k*.276f,y+.143f,z-.137f,.069f,.066f,.022f,gilt,Metal);
                    B(x+k*.108f,y+.368f,z,.034f,.084f,.037f,gilt,Metal);
                }
                Tube(V(x-.119f,y+.406f,z),V(x+.119f,y+.406f,z),.028f,.028f,walnut);
            }

            // Casques de sport, visière et coques d'oreille sur petits présentoirs.
            void Helmet(float y,float z,int shell)
            {
                const float x=4.79f;
                Shaft(x,y,z,.022f,.163f,.163f,dark,Metal,18);
                Shaft(x,y+.022f,z,.18f,.026f,.026f,gilt,Metal);
                Oval(V(x,y+.211f,z),V(.171f,.085f,.141f),shade,Clay,14);
                Oval(V(x,y+.259f,z),V(.176f,.152f,.151f),shell,Gloss,18);
                Oval(V(x-.134f,y+.243f,z),V(.161f,.024f,.159f),shell,Gloss,16);
                for(int k=-1;k<=1;k+=2)
                {
                    Oval(V(x+.016f,y+.208f,z+k*.139f),V(.077f,.094f,.032f),felt,Clay,12);
                    Tube(V(x+.016f,y+.21f,z+k*.164f),V(x+.016f,y+.21f,z+k*.179f),
                        .018f,.018f,gilt,Metal,8);
                }
            }
            // Vestes matelassées suspendues à la tringle du mur de droite.
            void Jacket(float z,int cloth)
            {
                const float x=-4.94f;
                Tube(V(x,2.08f,z),V(x,2.296f,z),.017f,.017f,gilt,Metal,8);
                Oval(V(x,1.975f,z),V(.113f,.113f,.266f),cloth,Clay,16);
                B(x,1.627f,z,.208f,.727f,.426f,cloth);
                B(x,1.267f,z,.218f,.065f,.431f,dark);
                B(x+.109f,1.642f,z,.014f,.715f,.018f,gilt,Metal);
                for(int k=-1;k<=1;k+=2)
                {
                    Tube(V(x,1.969f,z+k*.205f),V(x+.022f,1.351f,z+k*.299f),
                        .093f,.074f,cloth,Clay,12);
                    Shaft(x+.023f,1.317f,z+k*.299f,.051f,.077f,.077f,dark);
                    B(x+.118f,1.467f,z+k*.119f,.035f,.196f,.151f,Tone(cloth,.83f));
                    B(x+.142f,1.548f,z+k*.119f,.027f,.05f,.156f,cloth);
                    Tube(V(x+.076f,2.057f,z+k*.092f),V(x+.123f,1.911f,z+k*.021f),
                        .055f,.029f,hide,Clay,8);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*(aisle+half)*.5f;
                float span=desk-.2f,mid=(desk+.2f)*.5f;
                Solid(x,.66f,mid,half-aisle,1.32f,span);
                B(x,.128f,mid,half-aisle,.176f,span,dark);
                B(x,.502f,mid,half-aisle-.043f,.588f,span,walnut);
                B(x,.827f,mid,half-aisle,.091f,span,oak);
                for(int j=0;j<8;j++)
                {
                    float z=.2f+(j+.5f)*span/8;
                    B(s*4.275f,.489f,z,.049f,.466f,.822f,oak);
                    B(s*4.258f,.489f,z,.031f,.367f,.728f,walnut);
                    Tube(V(s*4.234f,.605f,z-.088f),V(s*4.234f,.605f,z+.088f),.019f,.019f,gilt,Metal,8);
                }
                B(s*5.572f,1.916f,mid,.376f,2.151f,span,shade);
                B(s*5.151f,2.733f,mid,1.18f,.161f,span,oak);
                B(s*5.151f,2.837f,mid,1.227f,.071f,span,walnut);
                B(s*4.758f,2.647f,mid,.157f,.023f,span-.14f,milk,Display);
                for(int j=0;j<5;j++)
                {
                    float z=.26f+j*1.738f;
                    B(s*5.11f,1.785f,z,1.067f,1.834f,.115f,walnut);
                    B(s*4.571f,1.785f,z,.045f,1.809f,.061f,gilt,Metal);
                }
                // Les malles de voyage s’alignent sur une estrade en chêne sous les carreaux.
                Solid(s*2.975f,.81f,.81f,2.55f,1.62f,1.22f);
                B(s*2.975f,.364f,.81f,2.55f,.648f,1.22f,fir);
                B(s*2.975f,.68f,.81f,2.55f,.06f,1.22f,gilt,Metal);
                B(s*2.975f,.728f,.81f,2.55f,.072f,1.22f,walnut);
                Etui(s*2.394f,.769f,.66f,s>0?hide:crimson);
                Etui(s*3.487f,.769f,1.061f,s>0?oak:hide);
                Etui(s*3.487f,1.189f,1.061f,s>0?crimson:oak);
                B(s*3.487f,1.145f,1.061f,.909f,.088f,.425f,dark);
                // La vitrine reste distincte des trois niches de vente.
                Etui(s*4.847f,.876f,.79f,s==1?hide:crimson);
                Etui(s*4.847f,.876f,1.315f,s==1?walnut:oak);
                for(int bay=0;bay<3;bay++)
                {
                    float z=2.867f+bay*1.738f;
                    if(s>0)
                    {
                        for(int tier=0;tier<3;tier++)
                        {
                            float y=.877f+tier*.56f;
                            if(tier!=0)B(5.02f,y-.034f,z,.954f,.066f,1.693f,walnut);
                            for(int k=-1;k<=1;k++)
                            {
                                int idx=(tier*3+bay+k+1)%6;
                                int shell=idx switch{0=>fir,1=>0xb4452c,2=>plaster,3=>felt,4=>0x334866,_=>0xc98d32};
                                if(tier==0&&(bay+k)%2==0)
                                {
                                    B(4.886f,y+.108f,z+k*.493f,.424f,.213f,.377f,oak);
                                    B(4.886f,y+.236f,z+k*.493f,.443f,.055f,.4f,dark);
                                    B(4.668f,y+.104f,z+k*.493f,.021f,.089f,.166f,plaster);
                                }
                                else Helmet(y,z+k*.493f,shell);
                            }
                        }
                    }
                    else
                    {
                        Tube(V(-4.94f,2.278f,z-.874f),V(-4.94f,2.278f,z+.874f),.036f,.036f,gilt,Metal);
                        Jacket(z-.376f,bay==0?pine:bay==1?crimson:0xb88742);
                        Jacket(z+.376f,bay==0?hide:bay==1?0x354456:0x65774b);
                    }
                }
                B(s*4.38f,.865f,mid,.043f,.025f,span,gilt,Metal);
            }

            // Comptoir continu, registre, alcôve du vendeur et deux armoires fermées.
            Solid(0,.546f,desk+.424f,lot.w,1.092f,.848f);
            B(0,.513f,desk+.439f,11.52f,.955f,.76f,walnut);
            B(0,.125f,desk+.414f,11.54f,.177f,.81f,dark);
            B(0,1.028f,desk+.426f,11.56f,.105f,.851f,oak);
            B(0,.934f,desk+.432f,11.52f,.028f,.827f,gilt,Metal);
            for(int j=-4;j<=4;j++)
            {
                float x=j*1.23f;
                B(x,.556f,desk+.045f,1.115f,.589f,.049f,oak);
                B(x,.556f,desk+.021f,1.013f,.487f,.024f,fir);
            }
            B(0,1.089f,7.71f,1.44f,.016f,.58f,fir);
            B(.951f,1.116f,7.695f,.48f,.068f,.358f,crimson);
            B(.951f,1.157f,7.698f,.45f,.019f,.33f,plaster);
            B(.951f,1.167f,7.698f,.012f,.007f,.329f,dark);
            Etui(-1.87f,1.084f,7.746f,hide);
            B(0,1.7f,9.397f,11.57f,3.38f,.223f,fir);
            B(0,2.24f,9.242f,2.705f,2.124f,.126f,shade);
            Target(0,2.46f,9.168f,.664f);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*3.364f;
                B(x,1.646f,8.937f,3.81f,3.206f,.763f,walnut);
                B(x,1.797f,8.514f,3.58f,2.519f,.141f,dark);
                for(int j=0;j<4;j++)
                {
                    float y=.683f+j*.599f;
                    B(x,y-.048f,8.303f,3.608f,.088f,.545f,oak);
                    B(x,y-.016f,8.017f,3.568f,.018f,.031f,gilt,Metal);
                    for(int k=-1;k<=1;k++)
                    {
                        float p=x+k*1.098f;
                        if((j+k+s+2)%3==0)
                        {
                            B(p,y+.127f,8.26f,.722f,.248f,.42f,plaster);
                            B(p,y+.27f,8.26f,.746f,.053f,.433f,pine);
                            B(p,y+.115f,8.044f,.184f,.068f,.02f,dark);
                        }
                        else Etui(p,y,8.258f,(j+k)%2==0?hide:walnut);
                    }
                }
                B(x,3.11f,8.286f,3.784f,.139f,.532f,oak);
                B(x,3.042f,8.237f,3.48f,.018f,.071f,milk,Display);
                B(s*1.512f,1.698f,8.091f,.187f,3.297f,.266f,walnut);
                B(s*1.512f,1.698f,7.947f,.054f,3.237f,.047f,gilt,Metal);
                B(s*1.058f,2.24f,9.16f,.033f,1.925f,.044f,gilt,Metal);
            }

            // Deux lignes de réflecteurs émaillés et une paire d'appliques en façade.
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*2.33f;
                B(x,3.334f,4.27f,.09f,.096f,7.91f,walnut);
                for(int j=0;j<3;j++)
                {
                    float z=1.42f+j*2.716f;
                    Shaft(x,2.907f,z,.42f,.021f,.021f,gilt,Metal);
                    Shaft(x,2.821f,z,.111f,.09f,.074f,gilt,Metal);
                    Shaft(x,2.653f,z,.183f,.317f,.092f,pine,Gloss,24);
                    Shaft(x,2.635f,z,.026f,.326f,.326f,gilt,Metal,24);
                    Shaft(x,2.609f,z,.029f,.293f,.292f,milk,Glow,24);
                }
                owner.Lights.Lantern(group.TransformPoint(V(x,2.45f,4.136f)));
                owner.Lights.Showcase(group.TransformPoint(V(s*2.063f,2.847f,6.28f)),
                    group.forward*.76f-group.right*(s*.476f),false);
                owner.Lights.Showcase(group.TransformPoint(V(s*3.53f,2.87f,3.45f)),
                    group.right*(s*.86f),false);
                float lamp=s*1.574f;
                B(lamp,2.076f,-.245f,.107f,.115f,.222f,gilt,Metal);
                Shaft(lamp,1.91f,-.34f,.367f,.076f,.098f,milk,Glow,16);
                Shaft(lamp,2.279f,-.34f,.075f,.141f,.064f,gilt,Metal,16);
                Shaft(lamp,1.875f,-.34f,.046f,.046f,.107f,gilt,Metal,16);
            }
            owner.Lights.Lantern(group.TransformPoint(V(0,2.84f,-.717f)));
        }
    }
}
