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
        internal Citizen DecorClerk;
        internal Material River;
        internal Vector3 Clock;
        internal readonly Transform[] Hands=new Transform[2];
        int displayMinute=-1;

        internal void SetClock(int minute)
        {
            if(displayMinute==minute||!Hands[0])return;
            displayMinute=minute;
            var face=Quaternion.Euler(0,-90,0);
            Hands[0].localRotation=face*Quaternion.Euler(0,0,-.5f*(minute%720));
            Hands[1].localRotation=face*Quaternion.Euler(0,0,-6f*(minute%60));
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
