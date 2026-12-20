using System;
using System.IO;
using UnityEngine;
using UnityEditor;

namespace Porto
{
    public static class Checks
    {
        [MenuItem("RUA/Contrôles du monde")]
        public static void Run()
        {
            int checks=0;
            void Expect(bool valid,string label)
            {
                if(!valid) throw new Exception("RUA FAIL "+label);
                Debug.Log("[RUA] OK "+label); checks++;
            }
            var w=new World{title="Contrôles"};
            var a=w.Join("A"); var b=w.Join("B");
            Expect(a.cash==100&&b.cash==0&&b.canManage,"Nouveaux membres");
            Expect(w.Buy(b,1,false)!=null&&b.cash==0&&w.items.Count==0,"Refus sans argent");
            Expect(w.Buy(a,0,false)==null&&a.cash==70,"Achat");
            var rack=w.At(a.id,0);
            Expect(w.Place(a,rack,new Vector3(-6,0,-6),0,0)!=null && rack.slot==0,"Pas de blocage de porte");
            Expect(w.Place(a,rack,new Vector3(-3,0,-10),0,0)==null,"Placement libre");
            Expect(w.Buy(a,1,false)==null,"Caisse");
            var box=w.At(a.id,0);
            Expect(w.Place(a,box,rack.pos,45,0)!=null,"Collision refusée");
            Expect(w.Place(a,box,rack.pos+new Vector3(.31f,.7f,0),0,rack.id)==null,"Rangement sur support");
            Expect(w.Take(a,rack)!=null,"Étagère pleine protégée");
            Expect(w.Transfer(a,45)==null && w.table==45 && a.cash==20,"Dépôt commun");
            b.canManage=false;
            Expect(w.Transfer(b,-5)!=null&&w.table==45,"Droits de retrait");
            w.minute=1319; Expect(w.ShopOpen,"21 h 59"); w.Advance(1);
            Expect(!w.ShopOpen&&w.Night,"22 h");
            w.Advance(120); Expect(w.day==2 && w.Clock=="00:00","Minuit");
            w.Advance(420); Expect(w.ShopOpen && !w.Night,"7 h");
            Expect(World.Quorum(1)==1 && World.Quorum(2)==2 && World.Quorum(3)==2 && World.Quorum(4)==2,"Seuils sommeil");
            var bag=new World{title="Sac"}; var c=bag.Join("C");c.cash=5000;
            for(int i=0;i<18;i++) if(bag.Buy(c,4,false)!=null) break;
            Expect(bag.items.Count==16 && bag.At(c.id,1)==bag.At(c.id,0),"Objets doubles, lignes séparées");
            for(int i=0;i<4;i++) bag.Buy(c,1,false);
            var prev=c.cash;
            Expect(bag.Buy(c,0,false)!=null&&prev==c.cash&&bag.Valid(),"Sac plein sans débit");
            Expect(bag.Buy(c,2,true)==null && bag.items[20].slot==-2,"Livraison");
            string dir=Path.Combine(Path.GetTempPath(),"RuaTests-"+Guid.NewGuid().ToString("N"));
            var disk=new Storage(dir);
            w.unlocked=true; w.org="Quai 12";
            disk.Save(w,1); disk.Save(disk.Load(1),1);
            disk.Export(w); int target=disk.Import();
            var copy=disk.Load(target);
            Expect(target==2 && copy.Join("B").cash==0 && copy.Join("A").cash==20 && copy.unlocked && copy.items.Count==2 && copy.items[1].support==rack.id,"Inversion hôte et état individuel");
            File.WriteAllText(disk.Exchange,"{\"version\":99}");
            Expect(disk.Import()==0&&disk.FreeSlot()==3&&disk.Load(1).org=="Quai 12","Import incompatible isolé");
            File.WriteAllText(disk.FileAt(1),"{");
            Expect(disk.Load(1).table==45,"Copie de secours");
            int gear=0;
            for(int look=0;look<=40;look++)
            {
                if(look==1)continue;
                for(int category=0;category<Wardrobe.Categories.Length;category++)
                {
                    var next=Wardrobe.Cycle(look,category,1);
                    if(!Wardrobe.IsValid(next)|| Wardrobe.Label(look,category)==Wardrobe.Label(next,category))
                        throw new Exception("RUA FAIL tenue");
                    gear++;
                }
            }
            Expect(gear==240&&!Wardrobe.IsValid(1)&&!Wardrobe.IsValid(999999),"Compatibilité des tenues");
            a.Toggle(Member.Funds);
            Expect(!a.Allows(Member.Funds)&&a.Allows(Member.Branding)&&a.Allows(Member.Furniture),"Accès distincts");
            a.Toggle(Member.Funds);
            w.decals.Add(new Decal{shape=5,scale=47,tint=6,rotation=15});
            Expect(w.Valid(),"Emblème personnalisé");
            w.decals.Add(new Decal{shape=9,scale=97});
            Expect(!w.Valid(),"Emblème invalide rejeté");
            checks+=StorageChecks.Run();
            Debug.Log("RUA_CHECKS_OK "+checks);
        }
    }
}
