using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Cadrans opposés, l'un vers la place et l'autre vers le quai.
        void ArchiveClock(CityPlan.Lot lot,float height,int stone)
        {
            B(0,height+1.6f,lot.d*.5f,3.62f,5.02f,3.41f,0xb3a68a);
            B(0,height+3.96f,lot.d*.5f,4.01f,.211f,3.79f,stone);
            Shaft(0,height+4,lot.d*.5f,3.68f,2.627f,.29f,Ink,Metal,8);
            Shaft(0,height+7.56f,lot.d*.5f,1.16f,.064f,.046f,Brass,Metal);
            Oval(V(0,height+7.7f,lot.d*.5f),Vector3.one*.21f,Brass,Metal,16);
            float mid=height+2.48f;
            for(int k=-1;k<=1;k+=2)
            {
                float z=lot.d*.5f+1.72f*k;
                Tube(V(0,mid,z),V(0,mid,z+.063f*k),1.25f,1.25f,Ink,Metal,64);
                Tube(V(0,mid,z+.062f*k),V(0,mid,z+.081f*k),1.17f,1.17f,Brass,Metal,64);
                Tube(V(0,mid,z+.08f*k),V(0,mid,z+.096f*k),1.11f,1.11f,0xf3e1b6,Display,64);
                var centre=V(0,mid,z+.105f*k);
                for(int h=0;h<12;h++)
                {
                    var dir=V(Cos(h*PI/6),Sin(h*PI/6),0);
                    float r=h%3==0?.045f:.029f;
                    Tube(centre+dir*(h%3==0?.79f:.88f),centre+dir*1.02f,r,r,Ink,Metal,10);
                }
                Tube(centre,centre+Vector3.forward*(k*.13f),.092f,.084f,Brass,Metal,20);
            }
            // Les aiguilles seules tournent. Les cadrans restent dans le maillage du bâtiment.
            for(int k=-1;k<=1;k+=2)
            for(int h=0;h<2;h++)
            {
                Group(h==0?"Beffroi · heures":"Beffroi · minutes");
                group.position=lot.Front+Quaternion.Euler(0,lot.yaw,0)*V(0,mid,lot.d*.5f+k*(1.89f+h*.049f));
                int first=k<0?StreetContent.ArchivesFront:StreetContent.ArchivesBack;
                owner.Mount(first+h,group,lot.yaw+(k>0?180:0));
                Tube(V(0,-.16f,0),V(0,h==0?.57f:.864f,0),h==0?.065f:.045f,.027f,Ink,Metal,14);
            }
        }
    }
}
