using UnityEngine;
using static UnityEngine.Mathf;
using Lot=Porto.CityPlan.Lot;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Les trois voitures sont en attente. Le quatrième emplacement reste
        // vide pour que l'on voie la profondeur du hall depuis le trottoir.
        void TaxiRank(Lot lot)
        {
            Group(lot.name,lot.x,lot.z,lot.yaw);
            CityTile(-9.5f,9.5f,-.18f,10,.002f,FinishType.Asphalt);
            TaxiShelter();
            const int sand=0xe3c480;
            for(int sign=-1;sign<=1;sign+=2)
            {
                for(int j=0;j<3;j++)Stripe(sign*(1.92f+j*3.2f),3.01f,.058f,5.375f,sand,.008f);
                Stripe(sign*5.12f,5.7f,6.38f,.06f,sand,.008f);
                Stripe(sign*1.563f,4.793f,.086f,10.237f,Chalk,.009f);
                for(int p=0;p<2;p++)
                {
                    float x=sign*(3.5f+p*3.2f);
                    B(x,.073f,5.483f,1.41f,.146f,.143f,0x616360);
                    B(x,.15f,5.471f,.978f,.017f,.12f,sand);
                }
                B(1.38f*sign,.037f,-1.276f,.22f,.065f,1.998f,0xbdb5a9);
                Shaft(1.38f*sign,0,-1.969f,.823f,.071f,.061f,Iron,Metal,16);
                Shaft(1.38f*sign,.723f,-1.969f,.053f,.069f,.069f,Chalk,Metal,16);
                Solid(1.38f*sign,.416f,-1.969f,.143f,.832f,.142f);
                owner.Lights.Showcase(group.TransformPoint(V(4.88f*sign,3.343f,1.45f)),group.forward,false);
            }
            for(int k=0;k<22;k++)Stripe(0,.25f+.426f*k,1.8f,.365f,0x8a8981,.007f);
            for(int k=-3;k<=3;k++)Stripe(0,-5+.671f*k,2.019f,.296f,0xc8c4b8,.012f);
            // Les deux breaks et la berline ont leur propre plaque. Les composants
            // du lumineux sont liés au véhicule pour que le marquage suive le toit.
            void Cab(float x,int plate,bool tall)
            {
                float roof=tall?1.516f:1.383f;
                int tint=plate==2?0xc99433:plate==1?0xf1b32f:0xe3a127;
                Group("Station · taxi "+plate,lot.x-x,lot.z-3.11f,-90);
                Coachwork(plate==3?-1:1,tint,tall);
                B(-.31f,roof+.069f,0,.318f,.055f,.628f,Ink,Metal);
                B(-.31f,roof+.182f,0,.251f,.186f,.491f,0xffda61,Glow);
                for(int k=-1;k<=1;k+=2)
                {
                    B(-.31f,roof+.179f,k*.257f,.229f,.15f,.025f,k<0?0x8bcb94:0xe5ac54,Display);
                    B(-.063f,.652f,.916f*k,1.687f,.109f,.014f,0xdfd5b6);
                    for(int j=0;j<19;j++)
                        B((j-9)*.086f-.063f,.625f+j%2*.054f,.926f*k,.086f,.054f,.012f,0x211f23);
                }
                Solid(0,.54f,0,4.43f,.996f,1.872f);
                Solid(-.18f,1.163f,0,2.5f,tall?.778f:.554f,1.514f);
                Contact(lot.x-x,lot.z-3.11f,2.18f,5.06f);
            }
            Cab(-6.7f,1,true);Cab(-3.5f,2,false);Cab(6.7f,3,true);
        }
    }
}
