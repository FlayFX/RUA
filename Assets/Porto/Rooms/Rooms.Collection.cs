using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    public static partial class Rooms
    {
        // Nuancier propre à la revue artistique. Aucune ressource supplémentaire
        // n’est chargée dans les parties ni dans leurs mondes sauvegardés.
        internal static List<(Transform model,string key,DrumView level)> Collection(Transform parent)
        {
            var set=new List<(Transform,string,DrumView)>();
            var live=assets;
            try
            {
                assets=parent.gameObject.AddComponent<RoomAssets>();
                assets.Begin();
                Transform Part(string category,int id)
                {
                    var t=Child(parent,category+(id+1).ToString("00"));
                    t.gameObject.SetActive(false);
                    set.Add((t,t.name,null));
                    return t;
                }
                void PotOn(Transform root,int id,float height,out float earth)
                {
                    var pot=new Shape();
                    earth=DrawPot(pot,id);
                    pot.Finish(Child(root,"Pot",Vector3.up*height));
                }
                for(int id=0;id<10;id++)
                {
                    var plant=Part("V",id);
                    PotOn(plant,0,0,out float earth);
                    var leaves=new Shape();
                    DrawVariety(leaves,id);
                    leaves.Finish(Child(plant,"Plante",Vector3.up*earth));
                    var macro=Part("T",id);
                    var bloom=new Shape();
                    DrawFlower(bloom,id,Vector3.zero,V(.016f,.18f,0),.049f,true);
                    bloom.Finish(Child(macro,"Détail"));
                    var stand=Part("S",id);
                    var baseModel=new Shape();
                    float raised=DrawStand(baseModel,id);
                    baseModel.Finish(Child(stand,"Pied"));
                    PotOn(stand,0,raised,out _);
                    if(id<5)
                    {
                        PotOn(Part("P",id),id,0,out _);
                        var bin=Part("F",id);
                        set[set.Count-1]=(bin,bin.name,OpenStudy(bin,id));
                    }
                }
                assets.Finish();
                return set;
            }
            finally {assets=live;}
        }
    }
}
