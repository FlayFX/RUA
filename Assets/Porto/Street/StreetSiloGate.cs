using UnityEngine;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Grille ajourée à croisillons. Son groupe indépendant disparaît à l'ouverture.
        void SiloGrille()
        {
            var lot=CityPlan.Silo;
            Group("Le Silo · grille de nuit",lot.x,lot.z,lot.yaw);
            owner.SiloGate=group.gameObject;
            const float half=1.4f, pitch=.28f, step=.41f, depth=.025f;
            const int steel=0x575e64;
            Solid(0,1.29f,depth,2*half,2.58f,.087f);
            foreach(int side in new[]{-1,1})
            {
                B(side*.036f,1.31f,depth,.066f,2.52f,.062f,Iron,Metal);
                B(side*.145f,1.19f,-.044f,.039f,.217f,.047f,Brass,Metal);
                foreach(float y in new[]{1.09f,1.29f})B(side*.105f,y,-.032f,.111f,.025f,.035f,steel,Metal);
            }
            foreach(float h in new[]{.088f,2.566f})B(0,h,depth,2*half,.064f,.088f,Iron,Metal);
            for(int col=0;col<10;col++)
            {
                float x=-half+pitch*col;
                for(int row=0;row<6;row++)
                {
                    float y=.104f+step*row;
                    Tube(V(x,y,depth),V(x+pitch,y+step,depth),.018f,.018f,steel,Metal,6);
                    Tube(V(x+pitch,y,depth+.027f),V(x,y+step,depth+.027f),.018f,.018f,steel,Metal,6);
                    Tube(V(x+pitch*.5f,y+step*.5f,-.007f),V(x+pitch*.5f,y+step*.5f,depth),
                        .025f,.025f,Iron,Metal,8);
                }
            }
        }
    }
}
