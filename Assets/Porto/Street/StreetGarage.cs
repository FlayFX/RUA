using UnityEngine;
using Lift=Porto.CityPlan.Garage;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Atelier de personnalisation. Repère du seuil, la rue est vers -Z.
        void GarageOuvert(CityPlan.Lot lot)
        {
            const int navy=0x233746, petrol=0x226570, lacquer=0x3c3d3f, red=0xcd4930,
                yellow=0xedb844, zinc=0x869598, eggshell=0xd8d5bf, coal=0x27292c, white=0xf4f5e8;
            const float axle=Lift.Axle, bay=Lift.Bay;
            float half=lot.w*.5f;
            void Wall(float x,float y,float z,float w,float h,float d,int color)
            {
                B(x,y,z,w,h,d,color);
                Solid(x,y,z,w,h,d);
            }
            void GlassPanel(float x,float y,float z,float w,float h)
            {
                if(!shopGlass)return;
                var a=V(x-w/2,y-h/2,z);var b=a+V(0,h,0);
                var c=b+V(w,0,0);var d=a+V(w,0,0);
                Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                Quad(d,c,b,a,Chalk,FinishType.StoreGlass);
            }

            Wall(0,0,6,lot.w,.08f,12,0x777a78);
            ShopWall(0,3.51f,6,lot.w,.168f,12,0xd1d1c1,0xd9dad9,Vector3.down);
            ShopWall(0,1.73f,11.88f,lot.w,3.46f,.24f,eggshell,0xd2d3d3,Vector3.back);
            B(0,.61f,11.741f,lot.w,1.22f,.042f,0x48494a);
            B(0,1.26f,11.739f,lot.w,.095f,.046f,0x2b2c2d);
            for(int j=1;j<=5;j++)B(0,.041f,2*j,lot.w,.003f,.013f,0x545656);
            for(int j=-4;j<=4;j++)B(j*2,.041f,6,.013f,.003f,12,0x545656);
            for(int j=0;j<4;j++)
            {
                float z=1.25f+j*3.12f;
                B(0,3.34f,z,18.67f,.168f,.088f,zinc,Metal);
                B(0,3.247f,z,18.67f,.028f,.197f,zinc,Metal);
                foreach(float x in new[]{-5.44f,0,5.2f})
                {
                    B(x,3.178f,z,2.75f,.112f,.38f,navy,Metal);
                    for(int k=-1;k<=1;k+=2)
                        B(x,3.11f,z+.085f*k,2.608f,.043f,.075f,white,Glow);
                }
            }
            owner.Lights.Lantern(group.TransformPoint(V(-5.44f,2.96f,4.37f)));
            owner.Lights.Lantern(group.TransformPoint(V(axle,2.97f,4.37f)));
            owner.Lights.Lantern(group.TransformPoint(V(0,2.97f,7.49f)));

            // Une baie vitrée basse côté visiteurs et une porte sectionnelle côté atelier.
            ShopWall(0,3.203f,.054f,lot.w,.792f,.35f,navy,0x424344,Vector3.forward);
            B(0,3.472f,-.139f,lot.w,.094f,.071f,red,Metal);
            B(0,2.84f,-.181f,lot.w,.074f,.158f,zinc,Metal);
            B(0,2.737f,-.23f,3.83f,.134f,1.13f,petrol,Metal);
            B(0,2.645f,-.706f,3.21f,.053f,.096f,white,Glow);
            for(int s=-1;s<=1;s+=2)
            {
                ShopWall(s*(half-.117f),1.73f,6,.234f,3.46f,12,eggshell,0xd2d3d3,Vector3.left*s);
                B(s*(half-.254f),.612f,6,.048f,1.224f,12,0x48494a);
                B(s*(half-.256f),1.26f,6,.052f,.095f,12,0x2b2c2d);
                B(s*8.91f,1.42f,.075f,1.18f,2.84f,.353f,petrol);
                B(s*1.8f,1.42f,.056f,.56f,2.84f,.394f,petrol);
                B(s*1.545f,1.385f,-.164f,.064f,2.77f,.104f,red,Metal);
                Solid(s*5.51f,1.406f,.064f,7.98f,2.812f,.323f);
                B(s*axle,.16f,0,6.26f,.32f,.18f,navy,Metal);
                for(int i=0;i<=4;i++)
                    B(s*(2.08f+i*1.56f),1.562f,-.01f,.069f,2.49f,.121f,navy,Metal);
                for(int j=1;j<=3;j++)
                    B(s*axle,.318f+j*.62f,.006f,6.26f,.051f,.105f,navy,Metal);
                GlassPanel(s*axle,1.56f,.017f,6.24f,2.486f);
                // Rails de guidage de la porte et deux butoirs.
                float rail=axle+s*3.087f;
                B(rail,1.4f,.148f,.092f,2.8f,.135f,zinc,Metal);
                B(rail,2.811f,1.802f,.092f,.099f,3.445f,zinc,Metal);
                B(rail,3.06f,3.458f,.048f,.47f,.05f,zinc,Metal);
                B(rail,.273f,.236f,.135f,.41f,.061f,yellow);
            }
            B(axle,2.694f,.024f,6.118f,.153f,.151f,red,Metal);
            B(axle,.178f,-.084f,6.223f,.274f,.054f,red,Metal);
            B(-axle,.343f,-.113f,6.246f,.089f,.109f,zinc,Metal);
            B(0,.047f,.756f,2.82f,.014f,1.44f,coal);
            for(int j=0;j<10;j++)B(0,.055f,.129f+.139f*j,2.79f,.004f,.051f,0x404341);

            // Emblème piston et bielle en relief, lisible depuis la chaussée.
            var joint=V(-.218f,3.006f,-.202f);
            Tube(joint,V(.196f,3.229f,-.202f),.055f,.077f,eggshell,Display,12);
            Tube(joint,joint+Vector3.back*.036f,.135f,.135f,eggshell,Display,24);
            Tube(joint+Vector3.back*.038f,joint+Vector3.back*.05f,.074f,.074f,navy,Metal,20);
            for(int j=0;j<3;j++)
            {
                var head=V(.135f+j*.061f,3.193f+j*.032f,-.216f);
                Tube(head+V(-.073f,.143f,0),head+V(.073f,-.143f,0),.033f,.033f,eggshell,Display,12);
            }

            // Cabine vitrée et comptoir. La partie arrière est réservée au personnel.
            Solid(-6.075f,1.7f,6.2f,6.85f,3.4f,3);
            B(-6.02f,1.72f,7.61f,6.66f,3.44f,.18f,0xb1b2b2);
            B(-2.747f,1.72f,6.23f,.182f,3.44f,2.93f,0x545556);
            B(-5.965f,2.915f,4.803f,6.6f,1.025f,.179f,0x4e4f50);
            B(-5.965f,2.416f,4.725f,6.6f,.081f,.132f,zinc,Metal);
            B(-5.965f,.509f,5.07f,6.6f,.942f,.663f,navy);
            B(-5.965f,.964f,5.07f,6.6f,.102f,.74f,0xab7348);
            B(-5.965f,.843f,4.733f,6.6f,.057f,.026f,red);
            for(int j=0;j<3;j++)
            {
                float x=-9.176f+j*1.054f;
                B(x,1.69f,4.86f,.074f,1.39f,.116f,zinc,Metal);
                if(j<2)GlassPanel(x+.528f,1.69f,4.87f,1.054f,1.39f);
            }
            B(-3.84f,1.038f,5.11f,.404f,.041f,.244f,coal);
            B(-3.84f,1.2f,5.11f,.074f,.325f,.067f,zinc,Metal);
            B(-3.84f,1.416f,5.143f,.712f,.41f,.069f,coal);
            B(-3.84f,1.41f,5.182f,.645f,.349f,.011f,0x608f99,Display);
            for(int j=0;j<3;j++)
                B(-5.86f+j*.021f,1.03f+j*.031f,5.07f,.384f,.031f,.276f,j==1?red:eggshell);
            // Panneau d'échantillons de carrosserie et clés de dépôt.
            B(-6.08f,1.608f,7.442f,5.207f,1.49f,.14f,0x303132);
            int[] paints={0x8f181f,0xdb6935,0xe6b322,0x147466,0x1f5692,0x64447a,0x6b7367,0x4e5054};
            for(int j=0;j<8;j++)
            {
                float x=-8.305f+.421f*j;
                for(int k=0;k<3;k++)
                    Oval(V(x,1.19f+k*.403f,7.352f),V(.171f,.14f,.065f),Tone(paints[j],.68f+.32f*k),Gloss,14);
            }
            for(int j=0;j<5;j++)
            for(int k=0;k<3;k++)
            {
                float x=-4.94f+.285f*j,y=1.339f+.399f*k;
                B(x,y,7.334f,.039f,.041f,.079f,Chrome,Metal);
                if((j+2*k)%4==1)continue;
                B(x,y-.061f,7.306f,.083f,.119f,.046f,coal);
                B(x,y-.152f,7.304f,.038f,.108f,.019f,Chrome,Metal);
                B(x+.04f,y-.096f,7.286f,.052f,.125f,.021f,k==2?red:yellow);
            }
            // Banquette adossée au pignon, hors de la ligne de marche.
            Solid(-8.89f,.6f,2.424f,.745f,1.12f,2.521f);
            for(int j=0;j<4;j++)
            {
                float z=1.49f+j*.625f;
                B(-8.9f,.245f,z,.432f,.412f,.457f,navy,Metal);
                B(-8.878f,.488f,z,.683f,.118f,.604f,petrol);
                B(-9.144f,.821f,z,.149f,.648f,.604f,petrol);
            }

            // Pont à deux colonnes. Le coupé repose sur les quatre patins,
            // avec la hauteur d'une roue entière entre le bas du pneu et le sol.
            const float rise=1.135f;
            Solid(axle,rise+.42f,bay,Lift.CarW,.978f,Lift.CarD);
            Solid(axle,rise+1.057f,bay+.244f,1.492f,.648f,2.222f);
            for(int s=-1;s<=1;s+=2)
            {
                B(axle+s*2.118f,.044f,bay,.081f,.007f,5.82f,yellow);
                B(axle,.044f,bay+s*2.91f,4.302f,.007f,.081f,yellow);
                B(axle+s*.803f,.044f,2.535f,.325f,.005f,4.489f,0x676d6a);
                float x=axle+s*Lift.Offset;
                Solid(x,1.488f,bay,Lift.PostW,2.903f,Lift.PostD);
                B(x,.099f,bay,.553f,.12f,.695f,coal,Metal);
                B(x,1.505f,bay,.331f,2.699f,.411f,lacquer,Metal);
                B(x,2.888f,bay,.39f,.101f,.49f,zinc,Metal);
                B(x-.173f*s,1.501f,bay,.043f,2.681f,.293f,coal,Metal);
                Shaft(x-.206f*s,.162f,bay,2.685f,.058f,.058f,Chrome,Metal,16);
                B(x-.28f*s,1.345f,bay,.319f,.561f,.425f,lacquer,Metal);
                B(x,1.538f,bay-.247f,.268f,.416f,.128f,coal,Metal);
                for(int i=0;i<3;i++)
                {
                    float y=1.432f+i*.115f;
                    Tube(V(x,y,bay-.31f),V(x,y,bay-.35f),.039f,.039f,i==2?0x752e2a:i==1?eggshell:0x304d47,Display,16);
                }
                for(int t=-1;t<=1;t+=2)
                {
                    var pivot=V(x-s*.315f,1.096f,bay+t*.137f);
                    var pad=V(axle+s*.652f,1.096f,bay+t*.811f);
                    Tube(pivot,pad,.085f,.085f,zinc,Metal,12);
                    Tube(pivot,Vector3.Lerp(pivot,pad,.617f),.123f,.123f,0x555658,Metal,12);
                    Shaft(pivot.x,.964f,pivot.z,.293f,.11f,.11f,coal,Metal,16);
                    Shaft(pad.x,1.104f,pad.z,.152f,.07f,.07f,Chrome,Metal,16);
                    Shaft(pad.x,1.251f,pad.z,.067f,.103f,.103f,Tyre,Clay,18);
                    foreach(float u in new[]{-.202f,.202f})
                        Shaft(x+u,.158f,bay+t*.264f,.041f,.03f,.03f,Chrome,Metal,6);
                }
            }
            // Passerelle de câbles au-dessus des colonnes, sous le plancher de l'étage.
            B(axle,3.018f,bay,3.56f,.182f,.279f,lacquer,Metal);
            Tube(V(axle-1.583f,2.85f,bay),V(axle+1.583f,2.85f,bay),.035f,.035f,coal,Metal,12);
            for(int i=0;i<2;i++)
            {
                float y=1.87f+i*.179f;
                B(9.182f,y,5.95f,.118f,.086f,11.42f,zinc,Metal);
                B(9.119f,y,5.95f,.011f,.041f,11.42f,i==0?coal:0x575859);
                for(int j=0;j<7;j++)
                    B(9.195f,y,.652f+j*1.745f,.167f,.138f,.062f,navy,Metal);
            }
            // A l'arrière de la cabine, rangements et séchage des éléments peints.
            Solid(-4.59f,1.17f,11.345f,9.251f,2.26f,.836f);
            for(int j=0;j<4;j++)
            {
                float x=-8.663f+1.064f*j;
                B(x,1.173f,11.378f,1.017f,2.267f,.729f,navy,Metal);
                for(int s=-1;s<=1;s+=2)
                {
                    float u=x+s*.25f;
                    B(u,1.183f,10.998f,.477f,2.161f,.041f,j==1?red:petrol,Metal);
                    for(int i=0;i<3;i++)B(u,1.876f+i*.061f,10.971f,.251f,.028f,.022f,coal);
                    B(u-s*.151f,1.114f,10.949f,.055f,.183f,.065f,Chrome,Metal);
                    B(u,1.588f,10.964f,.169f,.066f,.02f,eggshell);
                }
            }
            B(-2.429f,.452f,11.39f,4.785f,.824f,.663f,navy);
            B(-2.429f,.878f,11.373f,4.836f,.079f,.767f,zinc,Metal);
            for(int i=0;i<8;i++)
            {
                float x=-4.397f+i*.561f;
                Shaft(x,.913f,11.277f,.406f,.15f,.15f,Chrome,Metal,20);
                Shaft(x,.966f,11.277f,.295f,.153f,.153f,paints[i],Gloss,20);
                Shaft(x,1.32f,11.277f,.039f,.165f,.165f,coal,Metal,20);
            }
            B(-5.941f,1.724f,7.73f,5.87f,1.864f,.114f,0x404142);
            for(int i=0;i<5;i++)
            {
                float x=-8.165f+i*1.112f;
                Tube(V(x,1.731f,7.781f),V(x,1.731f,7.89f),.424f,.399f,Tyre,Clay,32);
                Tube(V(x,1.731f,7.89f),V(x,1.731f,7.931f),.311f,.291f,Chrome,Metal,32);
                Tube(V(x,1.731f,7.931f),V(x,1.731f,7.94f),.251f,.251f,coal,Metal,32);
                var c=V(x,1.731f,7.958f);
                int color=i==1?0xc58e4f:i==3?0x768088:Chrome;
                for(int j=0;j<5+i;j++)
                {
                    float t=2*PI*j/(5+i);
                    Tube(c,c+V(.257f*Cos(t),.257f*Sin(t),0),.039f,.024f,color,Metal,8);
                }
                Tube(c,c+Vector3.forward*.052f,.086f,.073f,color,Metal,20);
            }
            Solid(-5.941f,1.724f,7.845f,5.87f,1.864f,.325f);

            // Les deux modèles communs utilisent leur propre repère. Restituer
            // le repère du lot pour la façade et le volume de l'étage.
            void LocalGroup(string title,float x,float y,float z,float angle)
            {
                var p=lot.Front+Quaternion.Euler(0,lot.yaw,0)*V(x,y,z);
                Group(title,p.x,p.z,lot.yaw+angle);
                group.localPosition=p;
            }
            LocalGroup("Coupé sur le pont",axle,rise,bay,90);
            Coachwork(1,0x4a93a6,false,exhibit:true);
            LocalGroup("Garage · roues et servante",axle,-.06f,9.423f,0);
            ShopTools(0,7.98f,true);
            Solid(0,1.26f,1.241f,7.47f,2.32f,2.111f);
            Group(lot.name+" · étage",lot.x,lot.z,lot.yaw);
        }
    }
}
