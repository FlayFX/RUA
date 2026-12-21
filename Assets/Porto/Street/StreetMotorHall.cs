using UnityEngine;
using static UnityEngine.Mathf;
using Lot=Porto.CityPlan.Lot;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Depuis la rue, la file de voitures laisse un passage continu au centre.
        // Le terrain est à niveau. Les impostes et les vantaux ouverts gardent
        // les mêmes dimensions physiques de jour et de nuit.
        void MotorHall(Lot lot)
        {
            const int anthracite=0x25272b, aluminium=0x8d9397, sun=0xffb70a, cold=0xd7ecfb;
            motorProbe=MotorReflection(lot);
            Group("Véla · galerie",lot.x,lot.z,lot.yaw);
            float depth=lot.d, edge=lot.w*.5f;
            B(0,.027f,depth/2,lot.w,.146f,depth,0x868989,Metal);
            Solid(0,.05f,depth/2,lot.w,.1f,depth);
            for(int q=-5;q<=5;q++)Stripe(q*1.2f,4.7f,.011f,depth,0x676762,.101f);
            for(int q=1;q<8;q++)Stripe(0,q*1.2f,lot.w,.011f,0x676762,.102f);
            B(0,2.24f,depth-.11f,lot.w,4.48f,.22f,0x9a9993);
            Solid(0,2.24f,depth-.11f,lot.w,4.48f,.22f);
            B(0,5.23f,4.65f,14.14f,1.86f,9.6f,anthracite);
            B(0,6.17f,4.65f,14.27f,.091f,9.74f,aluminium,Metal);
            B(0,4.318f,4.64f,14.19f,.083f,9.631f,aluminium,Metal);
            B(0,4.253f,-.113f,14.1f,.037f,.12f,cold,Glow);
            for(int k=-31;k<=31;k++)B(k*.22f,5.23f,-.161f,.019f,1.741f,.028f,0x363939,Metal);
            // Le repère jaune encadre la porte. Les deux pans vitrés
            // rentrent dans les châssis, avec un seuil sans marche.
            B(1.59f,4.68f,-.241f,.914f,2.714f,.246f,sun,Display);
            B(1.59f,3.277f,-.23f,.911f,.073f,.199f,Ink);
            B(0,2.874f,-.3f,3.86f,.135f,.843f,anthracite,Metal);
            B(0,2.795f,-.605f,3.63f,.033f,.053f,0xffe19d,Glow);
            B(0,.106f,.776f,2.098f,.012f,1.494f,0x303033);
            // Un quad par face, en conservant le rejet des faces arrière du
            // matériau commun. Le vitrage reste visible du hall et de la rue.
            void Window(Vector3 a,Vector3 b,Vector3 c,Vector3 d)
            {
                if(!shopGlass)return;
                Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                Quad(d,c,b,a,Chalk,FinishType.StoreGlass);
            }
            Window(V(-1.155f,2.905f,0),V(-1.155f,4.3f,0),V(1.155f,4.3f,0),V(1.155f,2.905f,0));
            for(int side=-1;side<=1;side+=2)
            {
                float cx=4.07f*side;
                Solid(cx,2.16f,0,5.84f,4.32f,.119f);
                Solid(side*(edge-.075f),2.16f,4.7f,.15f,4.32f,9.4f);
                B(cx,.166f,0,5.84f,.216f,.169f,anthracite);
                B(cx,3.548f,0,5.84f,.071f,.132f,anthracite,Metal);
                B(cx,1.128f,-.035f,5.84f,.022f,.03f,0x969e99,Metal);
                for(int i=0;i<=3;i++)
                    B(side*(1.155f+i*1.921f),2.187f,0,.078f,4.29f,.143f,anthracite,Metal);
                B(1.199f*side,1.45f,-.085f,.076f,2.786f,.11f,Chrome,Metal);
                for(int i=0;i<4;i++)
                    B(side*6.91f,2.15f,(i+1)*2.281f,.142f,4.301f,.113f,anthracite,Metal);
                B(side*6.91f,3.548f,4.66f,.15f,.071f,9.28f,anthracite,Metal);
                B(side*6.91f,.174f,4.66f,.18f,.218f,9.28f,anthracite);
                B(side*6.91f,2.15f,8.13f,.14f,4.3f,2.2f,0x464846);
                Window(V(cx-2.92f,.24f,0),V(cx-2.92f,4.302f,0),V(cx+2.92f,4.302f,0),V(cx+2.92f,.24f,0));
                float ex=side*6.913f;
                Window(V(ex,.24f,0),V(ex,4.3f,0),V(ex,4.3f,7.18f),V(ex,.24f,7.18f));
                B(cx,1.712f,9.107f,5.616f,3.259f,.111f,anthracite);
                for(int k=-1;k<=1;k++)
                {
                    float x=cx+.419f*k;
                    Quad(V(x-.771f,.645f,9.035f),V(x+.528f,3.06f,9.035f),
                         V(x+.828f,3.06f,9.035f),V(x-.471f,.645f,9.035f),k==1?sun:0x7a7e7b,Display);
                }
                for(int k=0;k<4;k++)
                {
                    float z=1.19f+2.12f*k;
                    B(cx,4.174f,z,4.064f,.241f,.48f,0x454748,Metal);
                    B(cx,4.04f,z,3.891f,.033f,.343f,cold,Glow);
                }
                owner.Lights.Showcase(group.TransformPoint(V(cx,3.981f,1.114f)),group.forward,true);
                // Petit pupitre de l'exposition.
                float px=side*2.243f;
                B(px,.148f,1.327f,.462f,.095f,.418f,Ink,Metal);
                B(px,.676f,1.327f,.202f,1.08f,.135f,Chrome,Metal);
                B(px,1.263f,1.327f,.456f,.316f,.067f,anthracite);
                B(px,1.268f,1.288f,.413f,.26f,.015f,Chalk,Display);
                B(px-.044f,1.322f,1.277f,.271f,.037f,.01f,Ink);
                for(int j=0;j<3;j++)B(px,1.26f-j*.033f,1.277f,.346f,.008f,.008f,0x585d5e);
                Solid(px,.752f,1.327f,.449f,1.3f,.35f);
            }
            MotorDesk();
            // Passages, stationnement en épi léger et traversée sécurisée.
            Group("Véla · parvis",lot.x,lot.z,lot.yaw);
            CityTile(-7.04f,7.04f,-7.12f,-.09f,.001f,FinishType.Asphalt);
            CityTile(-1.057f,1.057f,-8.55f,-.06f,.006f,FinishType.Limestone);
            for(int s=-1;s<=1;s+=2)
            {
                Stripe(s*4.06f,-7.084f,5.86f,.069f,0xe1dfcf,.009f);
                for(int i=0;i<3;i++)Stripe(s*(1.21f+2.813f*i),-4.221f,.061f,5.713f,0xe1dfcf,.009f);
                for(int k=0;k<2;k++)B(s*(2.634f+2.785f*k),.071f,-1.773f,1.713f,.142f,.193f,0xa89e86);
                B(s*6.863f,.136f,-6.67f,.273f,.266f,.273f,anthracite);
                Shaft(s*6.863f,.24f,-6.67f,3.538f,.058f,.046f,Iron,Metal,14);
                B(s*6.863f,3.76f,-6.66f,.486f,.172f,.319f,Ink,Metal);
                B(s*6.863f,3.668f,-6.66f,.419f,.023f,.237f,cold,Glow);
                Solid(s*6.863f,1.84f,-6.67f,.143f,3.68f,.143f);
                owner.Lights.Lantern(group.TransformPoint(V(s*6.863f,3.647f,-6.66f)));
            }
            Contact(lot.x,lot.z-4.71f,15,10.74f);
            void Car(float x,float z,float angle,int paint,int type,float length=4.416f,float width=1.853f)
            {
                var position=lot.Front+Quaternion.Euler(0,lot.yaw,0)*V(x,0,z);
                Group(type==3?"Véla · tout-terrain":type==2?"Véla · utilitaire":type==1?"Véla · familiale":"Véla · sport",position.x,position.z,lot.yaw+angle);
                bool inside=z>0;
                group.localPosition+=Vector3.up*(inside?.102f:.005f);
                if(type==3)
                {
                    Ridge(paint);
                    Solid(0,.64f,0,length,1.14f,width);
                    Solid(-.621f,1.555f,0,3.374f,.747f,1.821f);
                    Solid(.743f,1.322f,0,.205f,.19f,2.23f);
                }
                else
                {
                    if(type==2)UtilityVan(paint);else Coachwork(x,paint,type==1,exhibit:true);
                    Solid(0,.549f,0,length,1.042f,width);
                    if(type==2)Solid(-.31f,1.54f,0,3.999f,1.16f,1.851f);
                    else Solid(-.186f,1.175f,0,2.297f,type==1?.711f:.498f,1.462f);
                }
                Panel(V(-length*.58f,.012f,-1.112f),V(-length*.58f,.012f,1.112f),V(length*.58f,.012f,1.112f),
                      V(length*.58f,.012f,-1.112f),1,1,FinishType.Contact);
                Flush(showcase:true);
            }
            void Exterior(int slot,int paint,int model)
            {
                var car=CityPlan.ShowCars[slot];
                Car(car.x,car.z,85,paint,model,car.length,car.width);
            }
            Exterior(0,0x207267,3);
            Exterior(1,0xd7dbd3,1);
            Exterior(2,0xd45f21,0);
            Exterior(3,0x2659ab,0);
            Car(-4.184f,3.711f,25,0xc72d26,0);
            Car(4.127f,3.923f,147,0xc9cec8,2,4.712f);
        }
    }
}
