using UnityEngine;

namespace Porto
{
    public static class Street
    {
        static StreetContent current;

        // En vue intérieure, les embrasures et les vrais vitrages prennent le relais
        // des façades simplifiées. Chaque lecteur fait ce choix pour sa propre caméra.
        internal static void SetVillaSides(int villa,bool exterior)
        {
            if(!current)return;
            for(int side=0;side<2;side++)
            {
                var wall=current.HouseSides[villa,side];
                if(wall)wall.enabled=exterior;
            }
        }
        public static Vector3 DecorVendor => new(-5, 0, Rooms.IsLoft ? 32.43f : 26.97f);
        internal static readonly Vector3 DecorFront = new(-5, 0, 26);

        // Shop samples share the catalogue meshes and stay inside the existing street collider.
        internal static readonly (int type, float x, float height, float yaw)[] Samples =
        {
            (8, -4.76f, .77f, -12), (6, -3.48f, .52f, 0), (5, -2.20f, .66f, 12),
            (7,  2.20f, .67f, -18), (9,  3.48f, .32f, 0), (7,  4.76f, .67f, 18)
        };

        // Rooms.Build creates the item catalogue and lettering materials first.
        public static void DressDecorShop(Transform parent)
        {
            var shop = new GameObject("Décorative").transform;
            shop.SetParent(parent, false);
            shop.localPosition = DecorFront;
            if(Rooms.IsLoft)Rooms.DecorStore(shop, current.DecorShutter.transform);
            else Rooms.DecorWindow(shop, current.DecorShutter.transform);
            var clerk = current.DecorClerk = Citizen.Create(shop, 155623);
            clerk.name = "Décorative · vendeur";
            clerk.transform.localPosition = DecorVendor - DecorFront;
            clerk.transform.localRotation = Quaternion.Euler(0, 180, 0);
            SetDecorOpen(true);
        }

        public static void SetDecorOpen(bool open, bool exiting = false)
        {
            if (!current || !current.DecorClerk) return;
            var clerk = current.DecorClerk;
            bool unlocked = open || exiting;
            if (current.DecorShutter.activeSelf == unlocked) current.DecorShutter.SetActive(!unlocked);
            if (Rooms.IsLoft) Rooms.SetDecorLights(unlocked);
            if (clerk.gameObject.activeSelf != open) clerk.gameObject.SetActive(open);
            if (open) clerk.Pose(0, false);
        }

        internal static bool GateClosed(int id)
        {
            if(!current||id<0||id>=current.Gates.Length)return false;
            var gate=current.Gates[id];
            return gate&&gate.activeSelf;
        }

        internal static void UpdateGates(World world,Vector3 player,int leaving=0)
        {
            if(!current)return;
            foreach(int id in CityPlan.TimedDoors)
            {
                var gate=current.Gates[id];
                if(!gate)continue;
                var lot=CityPlan.DoorLots[id];
                // Un client sur le départ ne rouvre pas les autres lieux
                // ni la même porte pour le joueur qui attend dehors.
                bool crossing=(!gate.activeSelf||leaving==id) && CityPlan.OnThreshold(lot,player);
                bool shut=!world.DoorOpen(id) && !lot.Contains(player) && !crossing;
                if(gate.activeSelf!=shut)gate.SetActive(shut);
            }
        }

        public static void Build(Transform parent)
        {
            var district = new GameObject("Centre · Jardin des Tilleuls");
            district.transform.SetParent(parent, false);
            var content = district.AddComponent<StreetContent>();
            new StreetBuilder(content).Construct();
            current = content;
        }

        public static void SetNight(float intensity,bool lamps,int minute)
        {
            if (!current)return;
            current.Lights.SetNight(intensity,lamps);
            current.SetClock(minute);
        }
    }

    internal sealed partial class StreetBuilder
    {
        const int Ink = 0x233238, Iron = 0x344348, Brass = 0xc48e4e, Chalk = 0xffefd9,
                  Cream = 0xe7d5b7, Soil = 0x4e382f, Warm = 0xffd690;

        public void Construct()
        {
            if(Rooms.IsLoft)
            {
                BuildCity();
                Grounding();
                Finish();
                return;
            }
            Paving();
            TownPaving();
            Frontages();
            DecorShutter();
            Avenue();
            CityPark();
            QuarterWings();
            Nightlife();
            Coupe(-31, 2.42f, 0x803e2c, false);
            Coupe(14, -2.42f, 0x32515a, true);
            Coupe(29, 2.42f, 0xb6b3a7, false);
            Coupe(-29, -2.42f, 0x693237, true);
            Waterfront(1);
            Waterfront(-1);
            Grounding();
            Finish();
        }
    }
}
