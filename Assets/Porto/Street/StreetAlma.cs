using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Chez Alma. Le fond du local est à +Z et la rue à -Z dans le repère du lot.
        // L'allée traverse la salle sans obstacle jusqu'à la vitrine de pâtisseries.
        void Alma(CityPlan.Lot lot)
        {
            const int fir=0x205648, sage=0x497762, plaster=0xedd5b0, oak=0xb07243, nut=0x69402d,
                edge=0x332820, ivory=0xffefcd, brass=0xc89852, apricot=0xc36442, light=0xffde94;
            const float floor=.04f;
            float half=lot.w*.5f;
            void Wall(float x,float y,float z,float w,float h,float d,int finish)
            {
                B(x,y,z,w,h,d,finish);
                Solid(x,y,z,w,h,d);
            }
            void Glass(float left,float right,float low,float high,float z)
            {
                if(!shopGlass)return;
                var a=V(left,low,z);var b=V(left,high,z);
                var c=V(right,high,z);var d=V(right,low,z);
                Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                Quad(d,c,b,a,Chalk,FinishType.StoreGlass);
            }

            // Les jardinières et les stores de toile sur rue appartiennent au seuil du quartier.
            CityTile(-half,half,0,lot.d,floor,FinishType.Porcelain);
            Solid(0,0,4,lot.w,floor*2,lot.d);
            Wall(0,3.49f,4,lot.w,.22f,lot.d,plaster);
            Wall(0,1.7f,lot.d-.115f,lot.w,3.4f,.23f,fir);
            Wall(0,3.092f,.025f,lot.w,1.016f,.389f,fir);
            B(0,3.483f,-.178f,lot.w,.089f,.119f,nut);
            B(0,2.701f,-.178f,lot.w,.05f,.115f,brass,Metal);
            B(0,2.581f,.064f,lot.w,.095f,.348f,edge);
            Glass(-1.19f,1.19f,2.296f,2.533f,.065f);
            B(0,2.268f,.058f,2.42f,.058f,.117f,fir);
            Solid(0,2.401f,.058f,2.42f,.327f,.117f);
            B(0,.048f,.654f,2.123f,.014f,1.204f,edge);
            B(0,.056f,.654f,2.03f,.005f,1.111f,0x8f6842);
            for(int s=-1;s<=1;s+=2)
            {
                Wall(s*(half-.115f),1.7f,4,.23f,3.4f,8,plaster);
                B(s*5.756f,.556f,4,.078f,1.112f,7.64f,fir);
                B(s*5.696f,1.139f,4,.131f,.057f,7.64f,oak);
                B(s*5.689f,.12f,4,.104f,.162f,7.64f,nut);
                for(int k=0;k<12;k++)B(s*5.706f,.639f,.484f+.62f*k,.033f,.893f,.04f,sage);
                B(s*5.48f,3.279f,4,.649f,.223f,7.78f,oak);
                B(s*5.13f,3.186f,4,.071f,.062f,7.78f,nut);
                B(s*5.552f,3.157f,4,.075f,.022f,7.78f,light,Glow);
                B(s*5.771f,1.353f,0,.452f,2.694f,.327f,fir);
                Solid(s*3.6f,1.33f,.032f,4.8f,2.66f,.173f);
                B(s*3.402f,.302f,.036f,4.451f,.604f,.177f,fir);
                B(s*3.402f,.602f,.036f,4.48f,.059f,.3f,nut);
                B(s*3.402f,2.192f,.036f,4.48f,.056f,.125f,oak);
                foreach(float u in new[]{1.267f,2.699f,4.129f,5.558f})
                {
                    B(s*u,1.317f,.034f,u<2?.134f:.054f,2.579f,.143f,fir);
                    B(s*u,1.35f,-.043f,.021f,2.411f,.02f,brass,Metal);
                }
                Glass(s*3.41f-2.13f,s*3.41f+2.13f,.613f,2.531f,.036f);
                B(s*1.276f,1.291f,.072f,.077f,2.48f,.2f,nut);
            }
            for(int k=0;k<4;k++)B(0,3.297f,.902f+k*2.09f,10.311f,.179f,.143f,nut);
            for(int i=0;i<3;i++)Pendant(-3.16f+i*2.39f,4.923f,2.37f);
            foreach(float x in new[]{-2.71f,2.485f})
                owner.Lights.Showcase(group.TransformPoint(V(x,3.087f,3.42f)),group.forward*.82f,false);
            owner.Lights.Lantern(group.TransformPoint(V(-2.818f,2.316f,4.922f)));
            owner.Lights.Lantern(group.TransformPoint(V(4.628f,2.118f,2.471f)));

            void Pendant(float x,float z,float bottom)
            {
                Shaft(x,bottom+.244f,z,3.38f-bottom-.244f,.012f,.012f,edge,Metal,8);
                Shaft(x,bottom+.189f,z,.102f,.06f,.039f,brass,Metal);
                Shaft(x,bottom+.003f,z,.207f,.229f,.074f,apricot,Metal,24);
                Shaft(x,bottom-.009f,z,.021f,.235f,.235f,brass,Metal,24);
                Shaft(x,bottom-.014f,z,.01f,.216f,.216f,light,Glow,24);
                Oval(V(x,bottom-.007f,z),V(.064f,.057f,.064f),ivory,Glow,12);
            }

            // Trois niches arquées, plateaux de campagne, panières hautes et café.
            B(0,.504f,7.381f,11.513f,.959f,.773f,nut);
            B(0,1.006f,7.351f,11.497f,.086f,.819f,ivory);
            for(int k=-1;k<=1;k++)
            {
                float cx=3.103f*k;
                const float r=1.292f, y=1.926f;
                B(cx,1.486f,7.694f,2*r,.905f,.09f,oak);
                for(int n=0;n<20;n++)
                {
                    float a=PI*n/20, b=PI*(n+1)/20;
                    var p=V(cx+r*Cos(a),y+r*Sin(a),7.649f);
                    var q=V(cx+r*Cos(b),y+r*Sin(b),7.649f);
                    Tri(V(cx,y,7.649f),q,p,oak);
                    Tube(p,q,.05f,.05f,nut,Clay,8,false);
                }
                for(int s=-1;s<=1;s+=2)Shaft(cx+s*r,1.03f,7.649f,.9f,.05f,.05f,nut);
                for(int row=0;row<2;row++)
                {
                    float shelf=1.509f+.491f*row;
                    B(cx,shelf,7.413f,2.621f,.069f,.513f,nut);
                    B(cx,shelf-.038f,7.223f,2.497f,.011f,.05f,light,Glow);
                    for(int j=0;j<5;j++)
                    {
                        float x=cx+(j-2)*.475f;
                        if(k<1)
                        {
                            Oval(V(x,shelf+.141f,7.365f),V(.207f,.107f,.169f),
                                (j+row)%2==0?0xcb8033:0xe3a959,Clay,14);
                            for(int t=-1;t<=1;t++)Tube(V(x+t*.094f-.023f,shelf+.218f,7.27f),
                                V(x+t*.094f+.024f,shelf+.245f,7.376f),.011f,.015f,0xf4d18e,Clay,7);
                        }
                        else
                        {
                            Shaft(x,shelf+.035f,7.352f,.259f,.087f,.095f,j%2==0?ivory:apricot,Gloss,16);
                            Shaft(x,shelf+.293f,7.352f,.031f,.098f,.091f,brass,Metal,16);
                            B(x,shelf+.167f,7.258f,.093f,.051f,.005f,fir);
                        }
                    }
                }
            }
            for(int k=0;k<2;k++)
            {
                float x=-5.212f+.564f*k;
                Shaft(x,1.049f,7.327f,.381f,.171f,.244f,oak,Clay,18);
                for(int j=0;j<4;j++)Shaft(x,1.086f+j*.101f,7.327f,.026f,.188f+.019f*j,.193f+.019f*j,nut,Clay,18);
                for(int j=-2;j<=2;j++)
                {
                    var end=V(x+j*.138f,1.963f+.092f*Cos(3*j+k),7.344f+.093f*Sin(2*j));
                    Tube(V(x+j*.067f,1.178f,7.331f),end,.061f,.057f,0xe39e4e,Clay,12);
                    Oval(end,V(.057f,.066f,.057f),0xe39e4e);
                }
            }

            // À gauche, l'étal réfrigéré. Le retour articulé ferme l'accès au fournil.
            float tillX=-.66f;
            B(tillX,.126f,5.512f,9.77f,.18f,.794f,edge);
            B(tillX,.54f,5.512f,9.91f,.762f,.892f,fir);
            B(tillX,.202f,5.068f,9.911f,.051f,.061f,brass,Metal);
            for(int j=0;j<11;j++)
            {
                float x=tillX+(j-5)*.895f;
                B(x,.537f,5.059f,.805f,.527f,.027f,sage);
                B(x,.537f,5.041f,.715f,.447f,.017f,fir);
            }
            B(tillX,.884f,5.493f,9.987f,.078f,1.005f,oak);
            B(tillX,.934f,5.493f,9.988f,.034f,1.009f,ivory);
            Solid(tillX,.478f,5.504f,10.02f,.952f,1.014f);
            Wall(5.03f,.651f,5.47f,1.466f,.643f,.092f,fir);
            B(5.03f,1.007f,5.469f,1.481f,.069f,.162f,oak);
            for(int n=0;n<3;n++)
            {
                float l=-5.433f+n*1.636f;
                B(l+.818f,.984f,5.464f,1.603f,.066f,.821f,edge);
                B(l+.818f,1.019f,5.464f,1.561f,.015f,.777f,ivory);
                for(int k=0;k<4;k++)
                {
                    float x=l+.267f+k*.369f;
                    for(int t=0;t<2;t++)
                    {
                        float z=5.302f+t*.343f;
                        if(n==0)
                        {
                            // Croissants en quartiers torsadés aux pointes effilées.
                            for(int j=-3;j<=3;j++)
                            {
                                float d=Abs(j);
                                Oval(V(x+j*.038f,1.081f-.007f*d,z+.048f-.012f*j*j),
                                    V(.046f-.004f*d,.056f-.01f*d,.086f-.013f*d),
                                    j%2==0?0xdf912f:0xb85f26,Clay,10);
                            }
                        }
                        else if(n==1)
                        {
                            Shaft(x,1.027f,z,.046f,.101f,.123f,0xc5803c,Clay,16);
                            Shaft(x,1.071f,z,.015f,.109f,.104f,ivory,Clay,16);
                            for(int j=0;j<6;j++)
                                Oval(V(x,1.09f,z)+Radial(j*PI/3)*.07f,V(.033f,.03f,.033f),
                                    j%2==0?0xcc2c35:0x8d1627,Gloss,8);
                            Oval(V(x,1.104f,z),V(.048f,.051f,.048f),ivory,Clay,10);
                        }
                        else
                        {
                            B(x,1.089f,z,.24f,.121f,.183f,nut);
                            B(x,1.082f,z,.242f,.02f,.185f,0xe5ab65);
                            B(x,1.157f,z,.243f,.02f,.186f,0x431c14,Gloss);
                            Oval(V(x-.063f,1.176f,z),V(.035f,.03f,.035f),0xd92a46,Gloss,8);
                        }
                    }
                }
                B(l+.818f,.955f,5.016f,.322f,.096f,.021f,edge);
                B(l+.818f,.963f,5.003f,.174f,.009f,.006f,ivory);
            }
            for(int j=0;j<=3;j++)
            {
                float x=-5.433f+j*1.636f;
                B(x,1.213f,5.043f,.029f,.53f,.027f,brass,Metal);
                B(x,1.478f,5.46f,.029f,.031f,.861f,brass,Metal);
                if((j==0||j==3)&&shopGlass)
                {
                    Quad(V(x,.979f,5.043f),V(x,1.478f,5.043f),V(x,1.478f,5.88f),V(x,.979f,5.88f),Chalk,FinishType.StoreGlass);
                    Quad(V(x,.979f,5.88f),V(x,1.478f,5.88f),V(x,1.478f,5.043f),V(x,.979f,5.043f),Chalk,FinishType.StoreGlass);
                }
            }
            Glass(-5.433f,-.525f,.974f,1.478f,5.039f);
            if(shopGlass)
                Quad(V(-5.433f,1.478f,5.04f),V(-5.433f,1.478f,5.88f),V(-.525f,1.478f,5.88f),
                    V(-.525f,1.478f,5.04f),Chalk,FinishType.StoreGlass);
            B(-2.979f,1.478f,5.043f,4.948f,.034f,.035f,brass,Metal);
            B(-2.979f,1.453f,5.065f,4.88f,.015f,.021f,light,Glow);
            Solid(-2.979f,1.213f,5.46f,4.922f,.527f,.856f);
            B(.434f,.991f,5.664f,.463f,.08f,.363f,edge);
            B(.434f,1.127f,5.664f,.101f,.231f,.112f,0x77817b,Metal);
            B(.434f,1.251f,5.644f,.413f,.277f,.051f,edge);
            B(.434f,1.251f,5.614f,.352f,.207f,.011f,0x155352,Display);
            B(.491f,1.251f,5.605f,.158f,.024f,.009f,0xa1d9ad,Display);

            // Machine deux groupes, petits verres empilés et moulin à grains.
            const int enamel=0xad3925;
            B(2.598f,1.021f,5.556f,1.306f,.14f,.719f,enamel,Gloss);
            B(2.598f,1.27f,5.81f,1.227f,.476f,.214f,0x77817b,Metal);
            B(2.598f,1.509f,5.556f,1.304f,.272f,.709f,enamel,Gloss);
            B(2.598f,1.629f,5.555f,1.321f,.038f,.724f,brass,Metal);
            foreach(float x in new[]{2.338f,2.858f})
            {
                Shaft(x,1.294f,5.398f,.096f,.093f,.101f,0xa8a99d,Metal,18);
                Tube(V(x,1.326f,5.381f),V(x+.098f,1.316f,5.129f),.017f,.027f,edge);
                Tube(V(x,1.507f,5.206f),V(x,1.507f,5.18f),.086f,.086f,brass,Metal,20);
                Tube(V(x,1.507f,5.179f),V(x,1.507f,5.172f),.068f,.068f,ivory,Clay,20);
                Tube(V(x,1.507f,5.169f),V(x-.031f,1.547f,5.169f),.007f,.004f,edge);
                AlmaCup(x,1.091f,5.378f);
            }
            for(int i=0;i<4;i++)Shaft(2.202f+i*.234f,1.648f,5.457f,.117f,.088f,.063f,ivory,Gloss,14);
            B(3.722f,1.004f,5.531f,.383f,.106f,.464f,edge);
            Shaft(3.722f,1.056f,5.604f,.436f,.147f,.158f,fir,Metal,22);
            Shaft(3.722f,1.492f,5.604f,.24f,.08f,.19f,0x512d1e,Gloss,22);
            Shaft(3.722f,1.732f,5.604f,.034f,.198f,.191f,edge,Clay,22);

            void AlmaCup(float x,float y,float z)
            {
                Shaft(x,y,z,.014f,.094f,.11f,ivory,Gloss,18);
                Shaft(x,y+.014f,z,.107f,.056f,.078f,ivory,Gloss,18);
                Shaft(x,y+.121f,z,.001f,.066f,.067f,nut,Clay,18);
                Vector3 p=V(x+.067f,y+.104f,z);
                for(int i=1;i<=6;i++)
                {
                    var q=V(x+.067f+.04f*Sin(i*PI/6),y+.072f+.032f*Cos(i*PI/6),z);
                    Tube(p,q,.009f,.009f,ivory,Gloss,7,false);p=q;
                }
            }

            // Banquette continue, guéridons sur pieds de fonte, dossiers en bois courbé.
            B(5.407f,.231f,2.584f,.641f,.382f,4.491f,nut);
            B(5.427f,.452f,2.584f,.733f,.143f,4.526f,apricot);
            B(5.589f,.786f,2.584f,.237f,.827f,4.505f,apricot);
            Solid(5.412f,.547f,2.584f,.717f,1.081f,4.524f);
            for(int i=0;i<18;i++)
                Shaft(5.471f,.524f,.472f+i*.248f,.668f,.016f,.016f,0x9c4834,Clay,8);
            for(int i=0;i<3;i++)
            {
                float z=1.03f+i*1.54f;
                Pendant(4.621f,z,2.238f);
                Shaft(4.642f,floor,z,.081f,.312f,.262f,edge,Metal,22);
                Shaft(4.642f,.118f,z,.69f,.067f,.047f,edge,Metal,16);
                Shaft(4.642f,.768f,z,.069f,.446f,.446f,brass,Metal,32);
                Shaft(4.642f,.835f,z,.014f,.429f,.426f,ivory,Clay,32);
                if(i!=1)AlmaCup(4.502f,.849f,z+.056f);
                B(4.86f,.917f,z-.111f,.127f,.136f,.091f,nut);
                B(4.86f,.989f,z-.111f,.105f,.062f,.053f,ivory);
                for(int s=-1;s<=1;s+=2)
                {
                    for(int k=-1;k<=1;k+=2)
                        Tube(V(3.808f+k*.19f,floor,z+s*.191f),V(3.808f+k*.139f,.47f,z+s*.156f),.019f,.026f,nut);
                    Tube(V(3.611f,.458f,z+s*.141f),V(3.518f,.947f,z+s*.168f),.018f,.022f,nut);
                }
                Shaft(3.808f,.45f,z,.071f,.247f,.249f,nut,Clay,24);
                Shaft(3.808f,.521f,z,.024f,.231f,.231f,oak,Clay,24);
                Tube(V(3.518f,.947f,z-.17f),V(3.518f,.947f,z+.17f),.023f,.023f,nut);
                B(3.54f,.86f,z,.043f,.122f,.33f,oak);
                Solid(3.797f,.49f,z,.589f,.9f,.474f);
                Solid(4.632f,.439f,z,.853f,.805f,.885f);

                // Trois estampes de fruits sérigraphiées sur la cimaise.
                B(5.687f,2.039f,z,.114f,1.102f,.911f,nut);
                B(5.621f,2.039f,z,.024f,1.016f,.828f,ivory);
                Oval(V(5.603f,1.972f,z),V(.014f,.258f,.238f),i==1?0xd99c27:i==0?apricot:0x914538);
                Oval(V(5.601f,2.245f,z+.119f),V(.016f,.062f,.136f),fir);
            }

            // Meuble de torréfacteur contre le mur opposé. Le bord de l'allée reste libre.
            Wall(-5.39f,.511f,2.63f,.724f,.942f,4.092f,sage);
            B(-5.377f,1.003f,2.63f,.798f,.077f,4.152f,oak);
            B(-5.643f,1.836f,2.63f,.138f,1.623f,4.092f,nut);
            for(int i=0;i<3;i++)
            {
                float y=1.075f+i*.54f;
                B(-5.337f,y,2.63f,.672f,.069f,4.105f,oak);
                for(int j=0;j<11;j++)
                {
                    float z=.935f+j*.34f;
                    int ink=(i+j/4)%3==0?fir:(i+j/4)%3==1?apricot:0xb58651;
                    B(-5.302f,y+.189f,z,.184f,.313f,.204f,ink);
                    B(-5.302f,y+.361f,z,.113f,.036f,.216f,nut);
                    B(-5.204f,y+.205f,z,.02f,.121f,.144f,ivory);
                    B(-5.191f,y+.22f,z,.009f,.026f,.083f,edge);
                }
            }
            for(int j=0;j<=3;j++)B(-5.362f,1.817f,.599f+j*1.353f,.644f,1.618f,.048f,nut);
            B(-5.362f,2.65f,2.63f,.738f,.084f,4.201f,nut);
            B(-5.024f,2.591f,2.63f,.04f,.039f,3.993f,light,Glow);
            Solid(-5.366f,1.812f,2.63f,.718f,1.686f,4.119f);
        }
    }
}
