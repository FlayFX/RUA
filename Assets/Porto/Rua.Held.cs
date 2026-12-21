using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Porto
{
    public sealed partial class Rua
    {
        sealed class HeldModel
        {
            internal MeshFilter mesh;
            internal MeshRenderer body;
            internal Citizen owner;
            internal int view;
        }
        readonly HeldModel myHand=new();
        readonly Dictionary<string,HeldModel> guestHands=new();
        Transform heldSource;
        RoomAssets heldAssets;

        int EquippedPocket=>InWorld && !ghost && !Self.seated && !Self.asleep && (uint)selection<9 ? selection+1 : 0;
        // Repère réservé à la présentation. Aucun faux meuble dans le monde.
        static readonly Furnishing looseHand=new Furnishing();
        Furnishing HandItem(Member m,int index) => m.HoldsLoose(index)?looseHand:world.At(m.id,index);
        Furnishing ReadPocket(Presence p)=>p!=null&&!p.seated&&!p.asleep&&p.pocket>=1&&p.pocket<=9
            ?HandItem(world.Person(p.id),p.pocket-1):null;

        // Un modèle réutilisé par poignet, sans collider. Les maillages viennent
        // du catalogue de la scène, jamais d’un identifiant envoyé par le client.
        void ShowHeld(HeldModel hand,Citizen person,Furnishing item,int view,Vector3 sizeOfRig)
        {
            bool first=view==0;
            if(item==null)
            {
                if(hand.body && hand.body.enabled)hand.body.enabled=false;
                return;
            }
            if(!hand.mesh || hand.owner!=person)
            {
                var model=new GameObject("Objet en main");
                hand.mesh=model.AddComponent<MeshFilter>();
                hand.body=model.AddComponent<MeshRenderer>();
                hand.body.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
                hand.owner=person;
            }
            if(heldSource!=scenery)
            {
                heldSource=scenery;
                heldAssets=scenery.GetComponentInChildren<RoomAssets>();
            }
            var wrist=person.RightWrist;
            var grip=hand.mesh.transform;
            var mesh=item==looseHand?heldAssets.loose:heldAssets.items[item.kind];
            if(!hand.body.enabled)hand.body.enabled=true;
            // Un objet dans le studio reçoit les mêmes sources que le meuble posé.
            // Revoir ce masque au changement d’étage, même si l’objet n’a pas changé.
            uint lighting=Rooms.IsLoft && Station.Upstairs(person.transform.position)?1u|Rooms.InteriorLightMask:1u;
            if(hand.body.renderingLayerMask!=lighting)hand.body.renderingLayerMask=lighting;
            if(grip.parent==wrist && hand.mesh.sharedMesh==mesh && hand.view==view)return;

            hand.view=view;
            grip.SetParent(wrist,false);
            hand.mesh.sharedMesh=mesh;
            hand.body.sharedMaterial=heldAssets.surface;
            hand.body.shadowCastingMode=first?ShadowCastingMode.Off:ShadowCastingMode.On;
            hand.body.receiveShadows=!first;

            // Le mobilier est présenté en réduction sur la paume. Conserver
            // ses proportions et poser le dessous du modèle sur les doigts.
            var box=mesh.bounds;
            var size=box.size;
            float length=item==looseHand?.104f:first ? item.kind switch
            {
                1=>.148f,2=>.144f,4=>.153f,_=>.17f
            } : item.kind==2?.218f:.245f;
            float scale=length/Mathf.Max(size.x,Mathf.Max(size.y,size.z));
            // Tourner dans le plan de la paume pour que le socle suive son
            // inclinaison. Les pieds de la chaise longent les doigts, les
            // petits socles reposent plus près du poignet.
            var support=V(-.023f,-.081f,0);
            // F5 déplace la caméra autour de l’avatar. La pose vue par les
            // autres joueurs et par les deux caméras externes reste identique.
            float yaw=item.kind==2?6:26;
            if(first)
            {
                yaw=34;
                if(item.kind==2)
                {
                    support=V(-.013f,-.076f,-.002f);
                    yaw=6;
                }
                else if(item.kind is 3 or 5 or 6 or 8)
                {
                    support=V(-.021f,-.062f,-.005f);
                    yaw=44;
                }
            }
            grip.localRotation=Quaternion.Inverse(CitizenHands.PalmUp)*Quaternion.Euler(0,yaw,0);
            // Le repère FPS compense déjà les proportions propres à chaque tenue.
            grip.localScale=first?Vector3.one*scale:V(scale/sizeOfRig.x,scale/sizeOfRig.y,scale/sizeOfRig.z);
            var bottom=V(box.center.x,box.min.y,box.center.z);
            grip.localPosition=support-grip.localRotation*Vector3.Scale(bottom,grip.localScale);
        }
    }
}
