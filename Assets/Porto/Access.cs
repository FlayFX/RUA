using UnityEngine;

namespace Porto
{
    public sealed class Access : MonoBehaviour
    {
        bool leaving;
        public static bool InHome(Vector3 p) => p.z< -6.05f && p.z> -14 && p.x> -11 && p.x< -1;
        public static bool InShop(Vector3 p) => p.z>6 && p.z<14 && p.x>1 && p.x<11;

        public static CharacterController AddMotor(GameObject player)
        {
            player.layer=2;
            var motor=player.AddComponent<CharacterController>();
            motor.radius=.275f;
            motor.height=1.8f;
            motor.center=Vector3.up*.90f;
            motor.skinWidth=.025f;
            motor.stepOffset=.24f;
            motor.minMoveDistance=0;
            return motor;
        }

        public static GameObject MakeGate()
        {
            var gate=new GameObject("Porte du magasin");
            gate.transform.position=new Vector3(6,1.2f,6.04f);
            gate.AddComponent<Access>();
            gate.AddComponent<BoxCollider>().size=new Vector3(2.85f,2.4f,.075f);
            gate.SetActive(false);
            return gate;
        }

        public static void UpdateGate(GameObject gate,bool open,Vector3 playerPosition)
        {
            // Keep the exit clear until the trailing edge of the capsule leaves the track.
            var state=gate.GetComponent<Access>();
            if(InShop(playerPosition))state.leaving=true;
            else if(Mathf.Abs(playerPosition.x-6)>=1.65f || playerPosition.z<5.67f || playerPosition.z>6)state.leaving=false;
            bool closed=!open && !state.leaving;
            gate.SetActive(closed);
            Rooms.SetClosed(closed);
        }
    }
}
