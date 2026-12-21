using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    // The district can be unloaded and rebuilt without retaining any runtime assets.
    internal sealed class StreetContent : MonoBehaviour
    {
        readonly List<Object> assets = new();
        internal readonly StreetLights Lights = new();
        internal GameObject DecorShutter;
        internal readonly MeshRenderer[,] HouseSides=new MeshRenderer[3,2];
        internal readonly GameObject[] Gates=new GameObject[CityPlan.DoorLots.Length];
        internal Citizen DecorClerk;
        internal Material River;
        // Chaque paire est ordonnée heures puis minutes.
        internal const int Employment=0, ArchivesFront=2, ArchivesBack=4, Police=6;
        internal readonly Transform[] Hands=new Transform[Police+2];
        readonly Quaternion[] faces=new Quaternion[Police/2+1];
        int displayMinute=-1;

        internal void Mount(int index,Transform hand,float yaw)
        {
            Hands[index]=hand;
            faces[index/2]=Quaternion.Euler(0,yaw,0);
            hand.localRotation=faces[index/2];
        }

        internal void SetClock(int minute)
        {
            if(displayMinute==minute)return;
            displayMinute=minute;
            var hours=Quaternion.Euler(0,0,-.5f*(minute%720));
            var minutes=Quaternion.Euler(0,0,-6f*(minute%60));
            for(int i=0;i<Hands.Length;i++)
                if(Hands[i])Hands[i].localRotation=faces[i/2]*(i%2==0?hours:minutes);
        }

        void LateUpdate()
        {
            if(River)River.SetTextureOffset("_BaseMap",new Vector2(Mathf.Repeat(Time.time*.008f,1),Mathf.Repeat(Time.time*.004f,1)));
        }

        public T Own<T>(T asset) where T : Object
        {
            assets.Add(asset);
            return asset;
        }

        void OnDestroy()
        {
            foreach (var asset in assets)
                if (asset) Destroy(asset);
        }
    }
}
