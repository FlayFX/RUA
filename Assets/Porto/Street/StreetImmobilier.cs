using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Vitrine sur câbles, salon d’attente et maquette de part et d’autre du seuil.
        // Le couloir central rejoint la banque d’accueil puis les deux bureaux.
        void Immobilier(CityPlan.Lot lot)
        {
            const int pine=0x214944, forest=0x173632, ivory=0xeee6d5, brass=0xd3a358,
                oak=0xb18357, walnut=0x754d36, flax=0xded1b8, amber=0xdc983b, warm=0xffe7b6;
            const float floor=.04f;
            float half=lot.w/2;
            void Wall(float x,float y,float z,float w,float h,float d,int color)
            {
                B(x,y,z,w,h,d,color);
                Solid(x,y,z,w,h,d);
            }
            void Pane(float x,float w,float y,float cap)
            {
                if(!shopGlass)return;
                var a=V(x-w/2,y,0);var b=V(x-w/2,cap,0);
                var c=V(x+w/2,cap,0);var d=V(x+w/2,y,0);
                Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                Quad(d,c,b,a,Chalk,FinishType.StoreGlass);
            }
            Solid(0,0,4,lot.w,2*floor,8);
            // Lames de parquet à joints décalés, calepinage découpé aux murs.
            for(int i=0;i<32;i++)
            {
                float z=i*.25f;
                for(int j=-4;j<=3;j++)
                {
                    float x=j*2.02f+(i%3)*.68f;
                    float l=Max(-half,x),r=Min(half,x+2.02f);
                    if(r<=l)continue;
                    Quad(V(l,floor,z),V(l,floor,z+.25f),V(r,floor,z+.25f),V(r,floor,z),
                        Tone(oak,.76f+.04f*((i*7+j*3+24)%6)));
                }
            }
            Wall(0,3.49f,4,lot.w,.22f,8,ivory);
            Wall(0,1.69f,7.891f,lot.w,3.38f,.218f,pine);
            Wall(0,3.1f,0,lot.w,1,.32f,pine);
            B(0,3.439f,-.18f,lot.w,.066f,.184f,brass,Metal);
            B(0,2.645f,-.185f,lot.w,.083f,.238f,brass,Metal);
            B(0,2.581f,-.193f,lot.w,.05f,.216f,forest);
            B(0,2.228f,0,2.42f,.077f,.157f,pine);
            Solid(0,2.4f,0,2.42f,.42f,.154f);
            Pane(0,2.36f,2.261f,2.63f);
            B(0,.048f,.623f,2.19f,.016f,1.182f,forest);
            B(0,.059f,.623f,2.12f,.006f,1.118f,pine);
            for(int s=-1;s<=1;s+=2)
            {
                Wall(s*(half-.1f),1.7f,4,.2f,3.4f,8,flax);
                B(s*5.668f,.128f,4,.077f,.18f,7.7f,walnut);
                B(s*5.54f,3.26f,4,.352f,.24f,7.77f,pine);
                B(s*5.58f,3.118f,4,.077f,.041f,7.77f,warm,Glow);
                B(s*5.74f,1.3f,0,.32f,2.6f,.32f,pine);
                B(s*1.215f,1.302f,0,.13f,2.61f,.211f,pine);
                B(s*1.218f,1.292f,-.113f,.046f,2.54f,.023f,brass,Metal);
                B(s*3.42f,.153f,0,4.42f,.306f,.196f,pine);
                B(s*3.42f,.323f,0,4.42f,.034f,.213f,brass,Metal);
                B(s*3.42f,2.42f,.208f,4.42f,.051f,.083f,forest);
                Solid(s*3.525f,1.3f,.102f,4.75f,2.6f,.43f);
                Pane(s*3.42f,4.38f,.29f,2.61f);
                for(int j=0;j<4;j++)
                {
                    float x=s*(1.86f+1.04f*j);
                    for(int k=-1;k<=1;k+=2)
                        Shaft(x+k*.431f,.33f,.205f,2.08f,.008f,.008f,brass,Metal,6);
                    Listing(x,1.78f,j+(s>0?4:0));
                    Listing(x,1.056f,j+8+(s>0?4:0));
                }
                Office(s*3.835f,s);
                owner.Lights.Showcase(group.TransformPoint(V(s*3.32f,3.09f,1.52f)),group.forward*.72f,false);
                for(int j=0;j<3;j++)
                {
                    float z=1.06f+j*2.55f;
                    B(s*3.47f,3.341f,z,2.87f,.079f,.143f,forest);
                    B(s*3.47f,3.292f,z,2.79f,.02f,.086f,warm,Glow);
                }
            }

            // Petites illustrations originales imprimées dans les cadres rétroéclairés.
            void Listing(float x,float y,int id)
            {
                B(x,y,.205f,.89f,.638f,.047f,forest);
                B(x,y,.178f,.845f,.598f,.013f,ivory,Display);
                int paint=id%3==0?0xe5ba87:id%3==1?0xb38c74:0xe1d7bb;
                void Print(float u,float v,float w,float h,float z,int tint)=>
                    Quad(V(x+u-w/2,y+v-h/2,z),V(x+u-w/2,y+v+h/2,z),
                         V(x+u+w/2,y+v+h/2,z),V(x+u+w/2,y+v-h/2,z),tint,Display);
                Print(0,.075f,.781f,.38f,.17f,id%2==0?0x81abc2:0x93b2ae);
                Print(0,-.062f,.781f,.107f,.168f,0x547353);
                int count=1+id%3;
                for(int j=0;j<count;j++)
                {
                    float u=.207f*(j-(count-1)*.5f),h=.108f+.046f*((j+id)%3);
                    float w=count==1?.298f:.185f;
                    Print(u,h*.5f-.07f,w,h,.166f,paint);
                    float top=y+h-.07f;
                    Tri(V(x+u-w*.57f,top,.164f),V(x+u,top+.094f,.164f),V(x+u+w*.57f,top,.164f),id%2==1?0x844535:forest,Display);
                    Print(u-.039f,-.026f,.045f,.088f,.164f,forest);
                    Print(u+.047f,h-.116f,.05f,.052f,.164f,pine);
                }
                Print(-.173f,-.173f,.424f,.025f,.169f,pine);
                Print(-.235f,-.234f,.3f,.017f,.169f,walnut);
                Print(.276f,-.208f,.23f,.077f,.169f,id%5==0?0xbf593a:pine);
            }

            // Comptoir aux deux joues arrondies. Clé en laiton sur un mur de tasseaux.
            B(0,1.707f,7.726f,3.72f,3.334f,.12f,walnut);
            for(int i=-14;i<=14;i++)B(i*.127f,1.706f,7.621f,.071f,3.332f,.104f,oak);
            B(0,1.989f,7.527f,2.21f,1.123f,.115f,pine);
            for(int j=0;j<32;j++)
            {
                Vector3 Point(int n)=>V(-.529f+.31f*Cos(n*PI/16),2.004f+.31f*Sin(n*PI/16),7.408f);
                Tube(Point(j),Point(j+1),.056f,.056f,brass,Display,8,false);
            }
            B(.329f,2.004f,7.408f,1.103f,.122f,.101f,brass,Display);
            B(.79f,1.842f,7.408f,.155f,.201f,.101f,brass,Display);
            B(.538f,1.88f,7.408f,.115f,.139f,.101f,brass,Display);
            const float desk=5.47f;
            void Bar(float y,float h,float r,int tint)
            {
                B(0,y+h/2,desk,2.224f,h,2*r,tint);
                foreach(int s in new[]{-1,1})Shaft(s*1.11f,y+.001f,desk,h-.002f,r,r,tint,Clay,32);
            }
            Bar(floor,.112f,.354f,forest);
            Bar(.152f,.846f,.404f,ivory);
            Bar(.998f,.028f,.431f,brass);
            Bar(1.026f,.067f,.461f,oak);
            Solid(0,.566f,desk,3.092f,1.056f,.895f);
            Monitor(.803f,1.093f,desk);
            B(-.44f,1.114f,desk,.414f,.043f,.31f,pine);
            B(-.44f,1.138f,desk,.374f,.01f,.283f,ivory);
            Tube(V(-.306f,1.153f,5.375f),V(-.417f,1.153f,5.507f),.009f,.009f,forest);
            for(int i=-1;i<=1;i++)
            {
                float x=i*1.166f,y=i==0?2.63f:2.438f;
                Shaft(x,y,desk,3.38f-y,.012f,.012f,forest,Metal,8);
                Shaft(x,y,desk,.235f,.104f,.067f,brass,Metal,18);
                Oval(V(x,y-.102f,desk),V(.127f,.129f,.127f),warm,Glow,16);
            }
            owner.Lights.Lantern(group.TransformPoint(V(0,2.36f,desk)));
            owner.Lights.Lantern(group.TransformPoint(V(0,2.78f,1.637f)));

            void Monitor(float x,float y,float z)
            {
                B(x,y+.016f,z,.322f,.032f,.21f,forest,Metal);
                B(x,y+.166f,z-.053f,.065f,.295f,.08f,forest,Metal);
                B(x,y+.345f,z,.589f,.357f,.047f,Ink,Gloss);
                B(x,y+.345f,z+.027f,.563f,.324f,.011f,0x426269,Display);
                B(x-.204f,y+.345f,z+.034f,.14f,.286f,.004f,pine,Display);
                for(int j=0;j<3;j++)
                    B(x+.076f,y+.43f-j*.073f,z+.034f,.326f,.027f,.005f,flax,Display);
                B(x,y+.027f,z+.231f,.378f,.032f,.132f,Ink);
            }
            void Seat(float x,float z,int facing,int cloth)
            {
                for(int u=-1;u<=1;u+=2)
                for(int v=-1;v<=1;v+=2)
                    Tube(V(x+.242f*u,floor,z+.244f*v),V(x+.171f*u,.468f,z+.16f*v),
                         .021f,.03f,walnut,Clay,10);
                Oval(V(x,.482f,z),V(.361f,.109f,.317f),cloth,Clay,16);
                Oval(V(x,.727f,z-.242f*facing),V(.347f,.318f,.089f),cloth,Clay,16);
                Solid(x,.538f,z,.623f,.997f,.59f);
            }
            void Office(float x,int s)
            {
                float z=5.672f;
                B(x,.812f,z,2.37f,.076f,.956f,oak);
                B(x,.558f,z-.323f,2.039f,.43f,.057f,pine);
                for(int k=-1;k<=1;k+=2)
                {
                    B(x+k*1.059f,.404f,z,.082f,.746f,.841f,forest,Metal);
                    Seat(x+k*.473f,z-.937f,1,amber);
                }
                Solid(x,.448f,z,2.356f,.812f,.95f);
                Seat(x,z+.919f,-1,forest);
                Monitor(x+s*.588f,.85f,z);
                B(x-s*.516f,.864f,z,.456f,.029f,.362f,amber);
                B(x-s*.516f,.88f,z,.412f,.014f,.332f,ivory);
                // Rangement côté rue, classeurs de mandats et poignées.
                B(x,.539f,7.476f,3.342f,.999f,.563f,walnut);
                Solid(x,.539f,7.476f,3.342f,.999f,.563f);
                for(int i=-2;i<=2;i++)
                {
                    B(x+i*.651f,.564f,7.173f,.633f,.786f,.043f,oak);
                    B(x+i*.651f,.796f,7.143f,.136f,.026f,.045f,brass,Metal);
                }
                B(x,1.062f,7.457f,3.397f,.047f,.627f,ivory);
                B(x,2.11f,7.636f,2.458f,1.26f,.233f,forest);
                for(int j=0;j<=2;j++)B(x,1.487f+j*.595f,7.512f,2.532f,.045f,.49f,oak);
                for(int i=0;i<14;i++)
                {
                    float u=x+((i%7)*.144f-.445f)+(i<7?-.494f:.494f);
                    float y=1.517f+(i/7)*.596f;
                    B(u,y+.214f,7.452f,.134f,.428f,.304f,i%4==0?amber:i%2==0?pine:0x8d604d);
                    B(u,y+.268f,7.297f,.083f,.166f,.009f,ivory);
                }
            }

            // Banquette moutarde, passepoil et table basse à pied tulipe.
            B(-5.157f,.218f,2.07f,.923f,.356f,2.525f,walnut);
            B(-5.482f,.706f,2.07f,.282f,.795f,2.504f,amber);
            for(int i=-1;i<=1;i++)
            {
                float z=2.07f+.811f*i;
                B(-5.036f,.453f,z,.799f,.14f,.797f,amber);
                Tube(V(-4.639f,.479f,z-.389f),V(-4.639f,.479f,z+.389f),.01f,.01f,flax);
                Oval(V(-5.341f,.809f,z),V(.11f,.343f,.403f),amber,Clay,14);
            }
            Solid(-5.162f,.567f,2.07f,1.025f,1.059f,2.525f);
            Shaft(-3.732f,floor,2.07f,.053f,.302f,.227f,pine,Metal,22);
            Shaft(-3.732f,.091f,2.07f,.37f,.081f,.054f,brass,Metal,16);
            Shaft(-3.732f,.456f,2.07f,.054f,.522f,.524f,ivory,Clay,32);
            B(-3.75f,.537f,2.051f,.336f,.054f,.43f,pine);
            B(-3.728f,.577f,2.069f,.322f,.026f,.392f,walnut);
            Solid(-3.732f,.302f,2.07f,.918f,.504f,.939f);

            // Un îlot sur socle. Les reliefs se regardent aussi depuis l’arrière.
            const float model=3.519f;
            B(model,.48f,2.026f,2.53f,.88f,1.357f,pine);
            B(model,.943f,2.026f,2.62f,.078f,1.434f,oak);
            B(model,.994f,2.026f,2.563f,.028f,1.386f,0x7d9774);
            B(model,1.017f,1.972f,2.56f,.019f,.221f,0x656567);
            B(model,1.02f,1.675f,.207f,.021f,.625f,0x656567);
            Solid(model,.87f,2.026f,2.597f,1.653f,1.421f);
            for(int j=-2;j<=2;j++)
            {
                float x=model+.453f*j,h=.277f+(j+2)%3*.104f;
                B(x,1.01f+h/2,2.386f,.388f,h,.447f,j%2==0?ivory:0xc38d6c);
                for(int k=0;k<(j+2)%3+2;k++)
                    B(x,1.081f+k*.099f,2.386f,.303f,.062f,.455f,forest);
                float top=1.012f+h;
                Tri(V(x-.194f,top,2.16f),V(x,top+.128f,2.16f),V(x+.194f,top,2.16f),flax);
                Tri(V(x+.194f,top,2.613f),V(x,top+.128f,2.613f),V(x-.194f,top,2.613f),flax);
                for(int s=-1;s<=1;s+=2)
                {
                    float z=s==1?2.136f:2.637f,back=4.773f-z;
                    Quad(V(x+s*.215f,top-.007f,z),V(x,top+.134f,z),
                         V(x,top+.134f,back),V(x+s*.215f,top-.007f,back),s==1?0xa5543e:0x813e32);
                }
                if(j==0)continue;
                Shaft(x,1.01f,1.595f,.185f,.022f,.018f,walnut);
                Oval(V(x,1.24f,1.595f),V(.121f,.148f,.113f),pine,Clay,12);
            }

            // Le visiteur n’a pas accès à l’arrière des postes. Claustras fins entre les bureaux.
            foreach(int s in new[]{-1,1})
            {
                foreach(float u in new[]{2.035f,5.328f})
                {
                    float w=u<3?1.279f:.8f;
                    Wall(s*u,.52f,5.509f,w,.96f,.272f,pine);
                    B(s*u,1.024f,5.509f,w,.049f,.308f,oak);
                    for(int i=-3;i<=3;i++)
                        B(s*(u+w*.134f*i),2.218f,5.509f,.047f,2.331f,.091f,oak);
                    Solid(s*u,2.218f,5.509f,w,2.331f,.097f);
                }
                Shaft(s*5.233f,floor,4.72f,.544f,.209f,.293f,ivory,Clay,24);
                Shaft(s*5.233f,.568f,4.72f,.04f,.286f,.286f,walnut);
                Plant(V(s*5.233f,.587f,4.72f),1.048f,.624f,true);
                Solid(s*5.233f,.617f,4.72f,.521f,1.152f,.532f);
            }
        }
    }
}
