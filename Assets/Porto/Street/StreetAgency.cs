using UnityEngine;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Les deux anciennes vitrines ont laissé place à des salles traversables
        // jusqu'au guichet. Les aiguilles suivent les minutes du monde partagé.
        void Agency(CityPlan.Lot lot)
        {
            if(lot.name=="Agence immobilière"){Immobilier(lot);return;}
            Emploi(lot);
        }

        Vector3 clockPivot;
        void OfficeClock(int first)
        {
            // Deux petits maillages indépendants, sans reconstruire la façade à chaque minute.
            for(int h=0;h<2;h++)
            {
                Group(h==0?"Heure":"Minutes");
                group.position=clockPivot;
                owner.Mount(first+h,group,-90);
                float z=h==0?0:-.02f;
                Tube(V(0,-.032f,z),V(0,h==0?.188f:.257f,z),h==0?.021f:.014f,.011f,h==0?0x355573:Ink);
            }
        }
    }
}
