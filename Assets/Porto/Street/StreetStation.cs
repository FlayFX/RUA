using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        void StationLane()
        {
            Group("Passage de la gare");
            void Pave(float l,float r,float near,float far,FinishType surface)
            {
                Panel(V(l,0,far),V(l,0,near),V(r,0,near),V(r,0,far),(r-l)/4,(near-far)/4,surface);
            }
            Solid(-9.325f,-.22f,-10,4.65f,.44f,8);
            Pave(-11.65f,-7,-6,-14,FinishType.Limestone);
            // Un caisson éclairé au débouché du parc. La façade masque le hangar jusqu'au virage.
            B(-8.18f,3.77f,-6.36f,2.9f,.095f,.12f,Iron,Metal);
            for(int i=0;i<2;i++)B(-7.52f-i*1.59f,3.66f,-6.36f,.055f,.26f,.055f,Iron,Metal);
            B(-8.31f,3.31f,-6.36f,2.18f,.63f,.24f,0x202B2D,Metal);
            B(-8.31f,2.97f,-6.36f,2.12f,.035f,.13f,0xf8c06d,Glow);
            foreach(float x in new[]{-11.58f,-7.07f})
            {
                B(x,.33f,-10,.14f,.66f,7.99f,0x57524e);
                B(x,3.06f,-13.67f,.123f,6.12f,.16f,0x384040,Metal);
                for(int j=0;j<3;j++)
                {
                    B(x,1.23f+2.01f*j,-13.67f,.178f,.067f,.217f,Iron);
                    if(j==0)continue;
                    for(int k=0;k<2;k++)
                    {
                        float z=-8.47f-3.51f*k;
                        B(x,1.94f+2.91f*j,z,.122f,1.82f,1.29f,0x293434,Gloss);
                        B(x,1.04f+2.91f*j,z,.24f,.095f,1.54f,0xa19683);
                        B(x,1.94f+2.91f*j,z,.168f,1.82f,.076f,0x7f7669);
                    }
                }
            }
            B(-11.56f,1.46f,-9.97f,.21f,2.92f,2.53f,Iron);
            B(-11.41f,1.42f,-9.97f,.12f,2.84f,2.29f,0x514f49);
            B(-11.36f,3.01f,-9.97f,.65f,.087f,2.72f,Iron,Metal);
            B(-11.28f,2.94f,-9.97f,.116f,.06f,.83f,0xffdfa6,Glow);
            for(int k=0;k<9;k++)B(-11.34f,.27f+k*.283f,-9.97f,.05f,.027f,2.29f,0x3b3936);
            Group("Rue de la Gare");
            Solid(-12.5f,-.22f,-18,27,.44f,8);
            Pave(-26,1,-14,-15.57f,FinishType.Limestone);
            Pave(-26,1,-15.57f,-20.43f,FinishType.Asphalt);
            Pave(-26,1,-20.43f,-22,FinishType.Limestone);
            foreach(float z in new[]{-15.57f,-20.43f})Stripe(-12.5f,z,27,.16f,0x999086);
            for(int i=0;i<6;i++)Stripe(-9.3f,-16.06f-.77f*i,1.74f,.37f,0xbbb3a3);
            for(int i=0;i<3;i++)
            {
                Stripe(-24.7f+2.8f*i,-18,1.19f,.075f,0xb7aa8f);
                Stripe(-6.3f+2.8f*i,-18,1.19f,.075f,0xb7aa8f);
            }
            Stripe(-14.99f,-20.26f,9.83f,.099f,0xe0ac58);
            // Le Passage et les Archives ont désormais des façades arrière complètes.
            Group("Réverbères",0,-14.88f);
            Lamp(-20.89f);Lamp(-3.23f);
            // Front bâti en retrait, plus bas que la rangée du parc.
            void Corner(float l,float r,int plaster,int wood)
            {
                float w=r-l;
                Group("Ateliers de la gare",(l+r)*.5f,-22,180);
                ResidentialEntry(w,wood,plaster);
                B(0,5.17f,4,w,3.14f,8,plaster);
                Solid(0,3.4f,4,w,6.8f,8);
                B(0,6.85f,4,w+.13f,.39f,8.28f,0x424240);
                B(0,6.54f,-.056f,w,.15f,.113f,0xaaa08d);
                int bays=Max(2,RoundToInt(w/3.1f));
                for(int j=0;j<bays;j++)Window((j+.5f-bays*.5f)*w/bays,4.06f,1.47f,1.84f,Style.Stucco,wood);
            }
            // Le côté ouest accueille l’escalier extérieur du 12.
            Corner(-8.8f,1,0x87776a,0x394647);
            CourAteliers();
            Group("Plaque émaillée");
            B(-7.60f,3.07f,-21.93f,2.04f,.4f,.08f,0x273744);
        }
    }
}
