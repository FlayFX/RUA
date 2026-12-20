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
