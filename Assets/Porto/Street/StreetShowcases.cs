using UnityEngine;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Même volume et même face extérieure que la coque. Seul le parement
        // côté salle reçoit une teinte neutre et une ombre légère en pied.
        void ShopWall(float x,float y,float z,float w,float h,float d,int shell,int liner,Vector3 inward)
        {
            float l=x-w/2,r=x+w/2,b=y-h/2,t=y+h/2,f=z-d/2,a=z+d/2;
            void Face(Vector3 p,Vector3 q,Vector3 u,Vector3 v,Vector3 normal)
            {
                if(normal!=inward)Quad(p,q,u,v,shell);
                else Quad(p,q,u,v,normal.y==0?Tone(liner,.86f):liner,Clay,liner);
            }
            Face(V(l,b,f),V(l,t,f),V(r,t,f),V(r,b,f),Vector3.back);
            Face(V(r,b,a),V(r,t,a),V(l,t,a),V(l,b,a),Vector3.forward);
            Face(V(l,b,a),V(l,t,a),V(l,t,f),V(l,b,f),Vector3.left);
            Face(V(r,b,f),V(r,t,f),V(r,t,a),V(r,b,a),Vector3.right);
            Face(V(l,t,f),V(l,t,a),V(r,t,a),V(r,t,f),Vector3.up);
            Face(V(l,b,a),V(l,b,f),V(r,b,f),V(r,b,a),Vector3.down);
            Solid(x,y,z,w,h,d);
        }

        void PublicInterior(CityPlan.Lot lot)
        {
            if(lot.name=="Chez Alma")Alma(lot);
            else if(lot.name=="La Rotonde")Rotonde(lot);
            else if(lot.name=="Bar du Port")PortBistro(lot);
            else if(lot.name=="Le Silo")SiloClub(lot);
            else if(lot.name=="Velours")Velours(lot);
            else if(lot.name=="Casino Bellevue")Bellevue(lot);
            else if(lot.Agency)Agency(lot);
            else if(lot.name=="Armurerie")Blason(lot);
            else if(lot.name=="Le Casse")Bagagerie(lot);
            else if(lot.name=="Poste")Poste(lot);
            else if(lot.name=="Outillage")Outillage(lot);
            else if(lot.name=="Garage")GarageOuvert(lot);
            else if(lot.name=="Serres du Canal")SerresOuvertes(lot);
            else if(lot.name=="Commissariat")CommissariatOuvert(lot);
            else if(lot.name=="Les Archives")ArchivesOuvertes(lot);
            else if(lot.name=="Maison de quartier"){MaisonForges(lot);MobilierForges();}
            else throw new System.InvalidOperationException(lot.name);
        }
    }
}
