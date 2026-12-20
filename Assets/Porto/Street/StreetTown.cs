using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Place traversante. Le 12 donne au sud, le comptoir de décoration au nord.
        void TownPaving()
        {
            Group("Centre · traversée et parvis");
            Solid(-18.5f,-.22f,16,39,.44f,20);
            Panel(V(-38,0,6),V(-38,0,26),V(1,0,26),V(1,0,6),9.75f,5,FinishType.Limestone);
            Panel(V(-24,.016f,-3.6f),V(-24,.016f,6),V(1,.016f,6),V(1,.016f,-3.6f),6.25f,2.4f,FinishType.Limestone);
            // Setts across the two raised entries to the pedestrian centre.
            foreach(float x in new[]{-24f,.92f})
            {
                Stripe(x,0,.18f,7.2f,0x524c49,.018f);
                for(int i=-3;i<=3;i++)
                {
                    Shaft(x,.01f,i,.062f,.082f,.082f,0xaca28d,Metal,10);
                    Shaft(x,.073f,i,.01f,.064f,.064f,Brass,Metal,10);
                }
            }
            // Courtyards visible between the houses, recessed fences and paired chimneys.
            foreach(int side in new[]{-1,1})
            {
                foreach(float x in new[]{-30.15f,-19.17f,-11.32f,11.3f,19.3f,30.16f})
                {
                    if(Rooms.IsLoft && side<0 && Abs(x-11.3f)<.05f)continue;
                    float z=side==1&&x<0?26:6*side;
                    Group("Passage privé",x*side,z,side==1?0:180);
                    B(0,-.115f,3,2.6f,.22f,7,0x5c5750);
                    // Keep the rear panel inside the gap, clear of the walls of the 12 and F-Market.
                    float panelWidth=Abs(x+11.32f)<.05f || Abs(x-11.3f)<.05f ? .68f : 1.75f;
                    B(0,1.38f,4,panelWidth,2.76f,.33f,0x595652);
                    Solid(0,1.55f,.065f,1.79f,3.1f,.19f);
                    B(0,.23f,.22f,1.77f,.46f,.22f,0x675f54);
                    for(int i=-6;i<=6;i++)
                        Shaft(i*.134f,.45f,.17f,1.35f+.16f*Cos(i*.48f),.018f,.018f,Iron,Metal,6);
                    B(0,1.58f,.17f,1.74f,.063f,.04f,Iron,Metal);
                    B(0,.64f,.17f,1.74f,.063f,.04f,Iron,Metal);
                }
            }
            // Stop the player and follow camera at the back of the recessed courtyards.
            Group("Limites du centre");
            Solid(-18.5f,1.2f,26.16f,39,4,.15f);
            Solid(-37.91f,1.2f,16,.17f,4,20);
            Solid(1.21f,1.9f,20,.12f,4,12);
            B(-18.5f,.11f,26.13f,39,.23f,.12f,0x867765);
            // Frame the far end with slate roofs, chimneys and a village clock tower.
            Group("Beffroi", -16.8f,33.8f);
            B(0,8,0,3.3f,16,3.3f,0x988a76);
            B(0,15.57f,0,3.74f,.26f,3.74f,0xb5a894);
            Shaft(0,16,0,5.3f,2.7f,.14f,0x38424d,Metal,8);
            Shaft(0,21.3f,0,.72f,.068f,.044f,Brass,Metal);
            Oval(V(0,22,0),Vector3.one*.153f,Brass,Metal);
            Tube(V(0,14.16f,-1.655f),V(0,14.16f,-1.735f),.98f,.98f,Ink,Metal,24);
            Tube(V(0,14.16f,-1.74f),V(0,14.16f,-1.79f),.83f,.83f,0xe4c69a,Display,24);
            Tube(V(0,14.16f,-1.8f),V(-.34f,14.54f,-1.8f),.057f,.04f,Ink);
            Tube(V(0,14.16f,-1.8f),V(.59f,14.55f,-1.8f),.045f,.025f,Ink);
        }

        void ResidentialEntry(float width,int wood,int wall)
        {
            B(0,1.8f,4,width,3.6f,8,wall);
            B(0,.37f,-.04f,width,.74f,.12f,0x716b64);
            B(0,1.43f,-.085f,1.93f,2.86f,.24f,0xb5a999);
            B(0,1.34f,-.225f,1.51f,2.68f,.11f,wood);
            B(0,2.32f,-.284f,1.37f,.46f,.052f,Ink,Gloss);
            for(int side=-1;side<=1;side+=2)
            {
                B(side*.35f,1.09f,-.31f,.51f,1.72f,.082f,Tone(wood,1.21f));
                B(side*.35f,1.09f,-.356f,.42f,1.61f,.02f,Tone(wood,.9f));
                Oval(V(side*.13f,1.13f,-.376f),Vector3.one*.059f,Brass,Metal,8);
                float x=side*width*.295f;
                Window(x,.9f,1.24f,1.82f,Style.Stucco,wood);
                Rail(x,.93f,-.302f,1.56f,Ink);
                if(side>0)Basket(x,1.03f,-.34f,1.2f);
            }
            B(1.12f,1.43f,-.12f,.27f,.41f,.16f,Iron,Metal);
            B(1.12f,1.46f,-.21f,.19f,.046f,.03f,Brass,Metal);
            B(0,2.94f,-.39f,2.18f,.11f,.87f,Iron,Metal);
            B(0,2.86f,-.52f,.4f,.095f,.21f,Warm,Glow);
            B(0,.063f,-.4f,1.79f,.126f,.77f,0x867970);
        }

        void PlaneTree(float x,float z,float h)
        {
            int bark=0x5d5141;
            Solid(x,h*.37f,z,.44f,h*.74f,.44f);
            if(ArtPass.Level>0)
            {
                // Smooth, broad crowns. Keep the trunk and all pedestrian clearances unchanged.
                int level=ArtPass.Level;
                int forks=level==1?5:level==2?4:level<=4?3:2;
                Shaft(x,0,z,h*.69f,.235f,.103f,bark,Clay,16);
                Shaft(x,0,z,.47f,.302f,.215f,0x51443b,Clay,16);
                float spread=level>=4?.74f:.96f;
                for(int i=0;i<forks;i++)
                {
                    float a=i*2*PI/forks+x*.89f+z;
                    var fork=V(x,h*(.41f+.04f*i),z);
                    var top=V(x,h*(.829f+.038f*Sin(2*a)),z)+Radial(a)*spread;
                    Tube(fork,top,.119f,.041f,bark,Clay,12);
                    float r=1.08f+.11f*Cos(3*a);
                    int green=level>=4 ? 0x4b6244 : i%2==0 ? 0x425934 : 0x53683e;
                    Oval(top,V(r,r*(level==2?1.15f:.89f),r),green,Clay,20);
                }
                Oval(V(x,h*.94f,z),V(1.53f,level==5?1.66f:1.34f,1.54f),
                    level==5?0x4b6244:0x5b7248,Clay,24);
                return;
            }
            Shaft(x,0,z,h*.55f,.235f,.145f,bark,Clay,10);
            Shaft(x,0,z,.53f,.33f,.215f,0x51443b);
            for(int i=0;i<6;i++)
            {
                float a=i*PI/3+x;
                var fork=V(x,h*(.37f+.027f*i),z);
                var mid=fork+Radial(a)*.48f+Vector3.up*.65f;
                var top=V(x,h*R(.71f,.9f),z)+Radial(a)*R(.8f,1.42f);
                Tube(fork,mid,.123f,.095f,bark,Clay,7);
                Tube(mid,top,.09f,.044f,bark,Clay,7);
                int leaf=i%3==0?0x425337:i%3==1?0x67733f:0x53643c;
                float r=R(.86f,1.27f);
                Oval(top,V(r,r*.88f,r),leaf,Clay,8);
                Oval(top+Radial(a+.64f)*.66f+Vector3.up*.39f,V(.83f,.64f,.89f),Tone(leaf,1.13f),Clay,8);
            }
            Oval(V(x,h*.93f,z),V(1.44f,1.15f,1.37f),0x687746,Clay,10);
        }
    }
}
