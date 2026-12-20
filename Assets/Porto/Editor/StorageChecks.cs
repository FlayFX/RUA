using System;
using System.IO;
using System.Text.Json.Nodes;
using UnityEngine;

namespace Porto
{
    public static class StorageChecks
    {
        static bool Refused(Action action)
        {
            try { action(); return false; }
            catch(Exception e) when(e is IOException || e is InvalidDataException || e is UnauthorizedAccessException)
            {
                return true;
            }
        }

        public static int Run()
        {
            int checks=0;
            void Expect(bool ok,string label)
            {
                if(!ok) throw new Exception("RUA FAIL stockage • "+label);
                checks++;
            }

            string dir=Path.Combine(Path.GetTempPath(),"RuaStorage-"+Guid.NewGuid().ToString("N"));
            if(Directory.Exists(dir)) throw new IOException("Dossier de contrôle déjà occupé");
            var disk=new Storage(dir);
            try
            {
                var world=new World{title="La jetée"};
                var host=world.Join("local-1");
                world.Join("local-2").canManage=false;
                world.decals.Add(new Decal{shape=1,tint=2,scale=20,fade=40});
                world.Transfer(host,25);
                world.Buy(host,1,false);
                Expect(disk.FreeSlot()==1 && disk.Load(1)==null && disk.Import()==0,"dossier vide");
                Expect(Refused(()=>disk.Save(world,0)) && Refused(()=>disk.Save(world,6)) &&
                    disk.Load(0)==null && disk.Load(6)==null,"limites des emplacements");

                string main=disk.FileAt(1), backup=main+".bak", temp=main+".tmp";
                string exchange=disk.Exchange;
                File.Delete(exchange+".lock");
                Directory.Delete(dir);
                disk.Save(world,1);
                Expect(disk.Load(1,out bool recovered)?.title==world.title && !recovered &&
                    disk.Read(backup)?.day==1,"dossier recréé et première copie");
                world.day=2;
                disk.Save(world,1);
                string first=File.ReadAllText(backup), second=File.ReadAllText(main);
                bool Intact() => File.ReadAllText(main)==second && File.ReadAllText(backup)==first;
                Expect(disk.Load(1)?.day==2 && disk.Read(backup)?.day==1 && !File.Exists(temp),"rotation");

                // Éditer du JSON syntaxiquement valide, y compris les champs dont zéro est une valeur admise.
                var edited=JsonNode.Parse(second).AsObject();
                void RefuseEdit(string label)
                {
                    string json=edited.ToJsonString();
                    File.WriteAllText(main,json);
                    var saved=disk.Load(1,out bool rescued);
                    File.WriteAllText(main,second);
                    File.WriteAllText(exchange,json);
                    Expect(rescued && saved?.day==1 && saved.table==25 && saved.Person(host.id)?.cash==70 &&
                        saved.items.Count==1 && disk.Import()==0 && disk.FreeSlot()==2 && Intact() &&
                        File.ReadAllText(exchange)==json,"repli et refus de l'import • "+label);
                }
                void CheckField(JsonObject fields,string key,bool optional=false)
                {
                    var original=fields[key] ?? throw new Exception("RUA FAIL champ témoin absent • "+key);
                    fields.Remove(key);
                    if(!optional) RefuseEdit(key+" absent");
                    fields[key]=new JsonObject();
                    RefuseEdit(key+" de type incorrect");
                    fields[key]=original;
                }
                foreach(string key in new[]{"table","owner","minute","unlocked"}) CheckField(edited,key);
                var member=edited["people"][1].AsObject();
                foreach(string key in new[]{"cash","canManage","look"}) CheckField(member,key);
                CheckField(member["pos"].AsObject(),"x");
                CheckField(member,"denied",optional:true);
                var item=edited["items"][0].AsObject();
                foreach(string key in new[]{"kind","slot","support","holder","yaw"}) CheckField(item,key);
                CheckField(edited,"decals",optional:true);
                var layer=edited["decals"][0].AsObject();
                CheckField(layer,"rotation");
                CheckField(layer,"fade",optional:true);
                layer.Remove("fade");
                File.WriteAllText(main,edited.ToJsonString());
                var oldLayer=disk.Load(1,out recovered);
                Expect(!recovered && oldLayer?.decals.Count==1 && oldLayer.decals[0].fade==0,"calque v1 sans transparence");
                foreach(var player in edited["people"].AsArray()) player.AsObject().Remove("denied");
                edited.Remove("decals");
                string legacy=edited.ToJsonString();
                File.WriteAllText(main,legacy);
                var old=disk.Load(1,out recovered);
                Expect(!recovered && old?.day==2 && old.Person(host.id)?.cash==70 &&
                    old.Person("local-2")?.canManage==false && old.items.Count==1,"monde v1 sans calques ni droits détaillés");
                edited.Remove("table");
                File.WriteAllText(main,edited.ToJsonString());
                disk.Save(disk.Load(1),1);
                Expect(File.ReadAllText(backup)==first && disk.Load(1)?.table==25,"réparation d'un solde absent sans perte du secours");
                File.WriteAllText(main,second);
                world.day=3;
                Expect(Refused(()=>disk.Save(null,1)) && Refused(()=>disk.Save(new World(),1)) && Intact(),"état invalide");
                Directory.CreateDirectory(temp);
                Expect(Refused(()=>disk.Save(world,1)) && Intact(),"temporaire indisponible");
                Directory.Delete(temp);
                using(File.Open(main,FileMode.Open,FileAccess.Read,FileShare.Read))
                    Expect(Refused(()=>disk.Save(world,1)) && Intact() && !File.Exists(temp),"remplacement refusé");

                File.WriteAllText(main,"{\"version\":99}");
                Expect(disk.Load(1)==null && Refused(()=>disk.Save(world,1)) &&
                    File.ReadAllText(backup)==first,"version future protégée");
                File.WriteAllText(main,"{");
                Expect(disk.Load(1,out recovered)?.day==1 && recovered && disk.FreeSlot()==2,"principal corrompu");
                disk.Save(world,1);
                Expect(disk.Load(1,out recovered)?.day==3 && !recovered && File.ReadAllText(backup)==first,
                    "réparation sans écraser le secours");
                File.Delete(main);
                Expect(disk.Load(1,out recovered)?.day==1 && recovered,"principal absent");

                var other=new Storage(dir);
                var lease=disk.Acquire(1);
                using(lease)
                {
                    disk.Save(world,1,lease);
                    Expect(Refused(()=>other.Save(world,1)) && Refused(()=>other.ExportSlot(1)) &&
                        disk.Load(1)?.day==3,"monde déjà ouvert");
                    Expect(Refused(()=>disk.Save(world,2,lease)) && !disk.Exists(2),"verrou d'un autre monde");
                }
                Expect(Refused(()=>disk.Save(world,1,lease)),"verrou libéré");
                disk.ExportSlot(1);
                disk.Export(world);
                string valid=File.ReadAllText(exchange);
                Expect(disk.Read(exchange+".bak")?.day==3,"copie de transfert");
                using(File.Open(exchange+".lock",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None))
                    Expect(other.Import()==0 && Refused(()=>other.Export(world)) &&
                        File.ReadAllText(exchange)==valid,"transfert concurrent");

                foreach(string invalid in new[]{"", "{", "{}", "{\"version\":99}", valid+"{}", new string(' ',524289)})
                {
                    File.WriteAllText(exchange,invalid);
                    Expect(disk.Import()==0 && disk.FreeSlot()==2,"transfert illisible ou incompatible");
                }
                world.table=-1;
                File.WriteAllText(exchange,JsonUtility.ToJson(world));
                world.table=25;
                Expect(disk.Import()==0 && disk.Load(1)?.table==25,"transfert incohérent");
                File.WriteAllText(exchange,valid);
                using(disk.Acquire(2,true))
                {
                    Expect(other.FreeSlot()==3 && other.Import()==3 && !disk.Exists(2),"création et import concurrents");
                }
                var copy=disk.Load(3);
                Expect(copy!=null && copy.owner==host.id && copy.title==world.title+" • copie" &&
                    copy.Person(host.id)?.cash==70 && copy.Person("local-2")?.cash==0 && copy.table==25 &&
                    copy.items.Count==1 && copy.items[0].holder==host.id && File.ReadAllText(exchange)==valid,
                    "personnages, argent et objet dans la copie");
                File.WriteAllText(exchange,legacy);
                Expect(disk.FreeSlot()==2 && disk.Import()==2 && disk.Load(2)?.Person("local-2")?.canManage==false,
                    "ancien verrou réutilisé et import v1");
                File.WriteAllText(exchange,valid);
                Expect(Refused(()=>{using(other.Acquire(2,true)) {}}) && disk.Load(2)?.table==25,
                    "création refusée après l'import");

                string fourth=disk.FileAt(4);
                File.WriteAllText(fourth+".tmp",second);
                Expect(disk.FreeSlot()==5 && disk.Load(4,out recovered)?.day==2 && recovered,"temporaire seul");
                disk.Save(world,4);
                Expect(disk.Read(fourth+".bak")?.day==2 && disk.Load(4)?.day==3 &&
                    !File.Exists(fourth+".tmp"),"temporaire restauré");
                File.Move(fourth,fourth+".prev");
                Expect(disk.Load(4,out recovered)?.day==3 && recovered,"rotation interrompue");
                string last=disk.FileAt(5);
                File.WriteAllText(last+".tmp","{");
                Expect(disk.FreeSlot()==5 && disk.Import()==5,"temporaire incomplet écarté");
                File.WriteAllText(last,"{");
                File.WriteAllText(last+".bak","{");
                Expect(disk.Exists(5) && disk.Load(5,out recovered)==null && !recovered &&
                    disk.FreeSlot()==0 && disk.Import()==0 && File.ReadAllText(last)=="{","cinq places occupées");
                Debug.Log("[RUA] OK stockage • "+checks);
                return checks;
            }
            finally
            {
                if(Directory.Exists(dir)) Directory.Delete(dir,true);
            }
        }
    }
}
