using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Chaque allée prend la largeur du chemin cartographié. Pas de marche
        // au changement de sol, les bordures sont affleurantes.
        void CanalPaths()
        {
            foreach(var lane in CityPlan.QuayPaths)
            {
                bool north=lane.y>0;
                float street=north?lane.y:lane.z, width=lane.w, half=width*.5f;
                float start=3.41f, end=CityPlan.Towpath-Abs(street)-.98f;
                bool timber=lane.x==15||lane.x==82.7f;
                bool yard=lane.x<0&&!north;
                Group(north?"Allée du quai des Jardins":"Passage de la Traverse",lane.x,street,north?0:180);
                // Palier de pierre entre le trottoir et le sable ou le platelage.
                CityTile(-half,half,start,5.73f,.004f,FinishType.Limestone);
                for(int i=0;i<4;i++)Stripe(0,3.97f+.58f*i,width,.012f,0x807e6e,.006f);
                if(timber)
                {
                    Stripe(0,(5.73f+end)*.5f,width,end-5.73f,0x463f39,-.013f);
                    int n=RoundToInt((end-5.73f)/.208f);
                    float interval=(end-5.73f)/n;
                    for(int i=0;i<n;i++)
                    {
                        float z=5.73f+(i+.5f)*interval;
                        Stripe(0,z,width,interval-.008f,Tone(0xa48867,1+.05f*Sin(i*4.2f)+.045f*Cos(i)),.003f);
                        for(int k=-1;k<=1;k+=2)
                        {
                            Stripe(k*(half-.136f),z,.021f,.021f,0x615541,.005f);
                            if(i%3==0)Stripe(k*.133f,z+.047f,width*.53f,.007f,0x907458,.005f);
                        }
                    }
                }
                else CityTile(-half,half,5.73f,end,.002f,yard?FinishType.Limestone:FinishType.GravelPath);

                int edge=yard?0x535964:timber?0x645644:0x948872;
                for(int k=-1;k<=1;k+=2)
                {
                    Stripe(k*(half-.044f),(start+end)/2,.088f,end-start,edge,.007f);
                    for(int n=0;n<8;n++)
                    {
                        float z=6.12f+1.29f*n+.32f*Cos(n+lane.x);
                        if(yard)
                        {
                            if(k>0)continue;
                            Stripe(0,z,width-.18f,.018f,0x777970,.004f);
                        }
                        else if(n%4!=1)
                        {
                            float w=.21f+.07f*Sin(n+lane.x);
                            for(int j=-1;j<=1;j++)
                                Tuft(V(k*(half+.28f+.094f*j),-.022f,z+j*.257f),n+lane.x+j,w);
                        }
                    }
                }
                // Médaillons de jalonnement, deux vaguelettes en creux sur fond de bronze.
                void Stud(float z)
                {
                    Shaft(0,.005f,z,.009f,.197f,.187f,0x554631,Metal,32);
                    Shaft(0,.014f,z,.004f,.163f,.163f,0xc39245,Metal,32);
                    for(int k=-1;k<=1;k+=2)
                    {
                        Vector3 Wave(int n)=>V(.029f*n,.018f,z+k*.039f+.024f*Sin(PI*n/4));
                        for(int n=-4;n<4;n++)Tube(Wave(n),Wave(n+1),.009f,.009f,0x3f423a,Clay,6,false);
                    }
                }
                Stud(4.87f);
                Stud(end-.59f);
            }
        }
    }
}
