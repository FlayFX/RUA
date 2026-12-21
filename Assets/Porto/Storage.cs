using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using UnityEngine;

namespace Porto
{
    public sealed partial class Storage
    {
        const int Capacity=5, MaxBytes=512*1024;
        static readonly Encoding Utf8=new UTF8Encoding(false,true);
        readonly string dir;
        public Storage(string folder)
        {
            dir=Path.GetFullPath(folder);
            // Un dossier momentanément inaccessible ne doit pas empêcher le démarrage.
            try { Directory.CreateDirectory(dir); }
            catch(IOException) {}
            catch(UnauthorizedAccessException) {}
        }
        public string FileAt(int n) => Path.Combine(dir, "monde-"+n+".json");
        public string Exchange => Path.Combine(dir,"Transfert.json");
        static bool InRange(int n) => n>=1 && n<=Capacity;
        public bool Exists(int n)
        {
            if(!InRange(n)) return false;
            string path=FileAt(n);
            return File.Exists(path) || File.Exists(path+".bak") || File.Exists(path+".prev") ||
                   Directory.Exists(path) || Read(path+".tmp")!=null;
        }
        FileStream Lock(string path)
        {
            Directory.CreateDirectory(dir);
            return new FileStream(path+".lock",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
        }
        public FileStream Acquire(int n,bool fresh=false)
        {
            if(!InRange(n)) throw new InvalidDataException("Emplacement invalide");
            var lease=Lock(FileAt(n));
            // La liste du menu peut avoir changé entre le clic et la prise du verrou.
            if(!fresh || !Exists(n)) return lease;
            lease.Dispose();
            throw new IOException("Emplacement déjà occupé");
        }
        public int FreeSlot()
        {
            for(int n=1;n<=Capacity;n++)
            {
                if(Exists(n)) continue;
                if(!File.Exists(FileAt(n)+".lock")) return n;
                try { using(Acquire(n,true)) return n; }
                catch(IOException) {}
                catch(UnauthorizedAccessException) {}
            }
            return 0;
        }
        public World Read(string path) => Read(path,out _);
        // Vérifier le format avant que JsonUtility ne remplace un champ manquant par zéro.
        // World.Valid reste responsable des valeurs, des droits et des liens entre objets.
        static string CheckSchema(JsonElement root,int version)
        {
            bool legacy=version==1;
            var keys=new HashSet<string>();
            bool Record(JsonElement obj)
            {
                if(obj.ValueKind!=JsonValueKind.Object) return false;
                keys.Clear();
                foreach(var field in obj.EnumerateObject())
                    if(!keys.Add(field.Name)) return false;
                return true;
            }
            bool Integer(JsonElement obj,string name,bool optional=false) =>
                obj.TryGetProperty(name,out var v) ? v.ValueKind==JsonValueKind.Number && v.TryGetInt32(out _) : optional;
            bool Real(JsonElement obj,string name) =>
                obj.TryGetProperty(name,out var v) && v.ValueKind==JsonValueKind.Number &&
                v.TryGetSingle(out var value) && World.Finite(value);
            bool Flag(JsonElement obj,string name) => obj.TryGetProperty(name,out var v) &&
                (v.ValueKind==JsonValueKind.True || v.ValueKind==JsonValueKind.False);
            bool Text(JsonElement obj,string name) => obj.TryGetProperty(name,out var v) &&
                v.ValueKind==JsonValueKind.String && v.GetString()!=null;
            bool Position(JsonElement obj) => obj.TryGetProperty("pos",out var pos) && Record(pos) &&
                Real(pos,"x") && Real(pos,"y") && Real(pos,"z") && Real(obj,"yaw");

            if(!Record(root) || !Integer(root,"next") || !Integer(root,"table") || !Integer(root,"day") ||
                !Integer(root,"emblem") || !Integer(root,"ink") || !Integer(root,"revision") || !Real(root,"minute") ||
                !Text(root,"title") || !Text(root,"owner") || !Text(root,"org") || !Flag(root,"unlocked") ||
                !Flag(root,"visited") || !Flag(root,"slept") || !Flag(root,"deposited") ||
                !Flag(root,"arranged") || !Flag(root,"bought")) return "champs du monde invalides";
            if(!legacy && (!Flag(root,"loft") || !root.GetProperty("loft").GetBoolean() ||
                !Integer(root,"interior") || !root.TryGetProperty("decals",out _))) return "monde de la ville incomplet";
            bool hasDrum=root.TryGetProperty("drumUnits",out _);
            if(hasDrum && !Integer(root,"drumUnits"))return "réserve invalide";
            if(!root.TryGetProperty("people",out var people) || people.ValueKind!=JsonValueKind.Array)
                return "champ people absent ou invalide";
            foreach(var m in people.EnumerateArray())
                if(!Record(m) || !Text(m,"id") || !Integer(m,"cash") || !Flag(m,"canManage") ||
                    m.TryGetProperty("looseGrams",out _)!=hasDrum || m.TryGetProperty("loosePocket",out _)!=hasDrum ||
                    hasDrum&&(!Integer(m,"looseGrams")||!Integer(m,"loosePocket")) ||
                    !Integer(m,"look") || !Integer(m,"denied",optional:legacy) || !Position(m)) return "membre incomplet ou invalide";
            if(!root.TryGetProperty("items",out var items) || items.ValueKind!=JsonValueKind.Array)
                return "champ items absent ou invalide";
            foreach(var i in items.EnumerateArray())
                if(!Record(i) || !Integer(i,"id") || !Integer(i,"kind") || !Integer(i,"slot") ||
                    !Integer(i,"support") || !Integer(i,"change",optional:legacy) || !Text(i,"holder") || !Position(i)) return "objet incomplet ou invalide";
            // Les premières sauvegardes v1 précèdent les permissions détaillées et les calques.
            if(root.TryGetProperty("decals",out var decals))
            {
                if(decals.ValueKind!=JsonValueKind.Array) return "champ decals invalide";
                foreach(var d in decals.EnumerateArray())
                    if(!Record(d) || !Integer(d,"shape") || !Integer(d,"tint") || !Integer(d,"x") || !Integer(d,"y") ||
                        !Integer(d,"scale") || !Integer(d,"rotation") || !Integer(d,"fade",optional:legacy))
                        return "calque incomplet ou invalide";
            }
            return null;
        }
        // Un fichier illisible temporairement ou d'une version plus récente n'est
        // pas un fichier corrompu que l'on peut remplacer par une ancienne copie.
        World Read(string path,out bool unavailable,bool verify=false)
        {
            World Reject(string reason)
            {
                if(verify) throw new InvalidDataException("Échec de vérification .tmp • "+reason);
                return null;
            }
            unavailable=false;
            string phase="ouverture";
            try
            {
                if(!File.Exists(path)) return Reject("absent");
                using(var stream=File.OpenRead(path))
                {
                    if(stream.Length==0 || stream.Length>MaxBytes) return Reject("taille hors limite");
                    using(var reader=new StreamReader(stream,Utf8))
                    {
                        phase="décodage";
                        string json=reader.ReadToEnd();
                        phase="JsonDocument";
                        using(var doc=JsonDocument.Parse(json))
                        {
                            var root=doc.RootElement;
                            if(root.ValueKind!=JsonValueKind.Object ||
                               !root.TryGetProperty("version",out var schema) || schema.ValueKind!=JsonValueKind.Number ||
                               !schema.TryGetInt32(out int version)) return Reject("version absente ou illisible");
                            if(version>3) { unavailable=true; return Reject("version future"); }
                            if(version<1) return Reject("version non reconnue");
                            if(version==1 && root.TryGetProperty("loft",out var previousLoft) && previousLoft.ValueKind==JsonValueKind.True)
                            {
                                unavailable=true;
                                return Reject("monde de la gare Preview, utiliser son lecteur d’origine");
                            }
                            string error=CheckSchema(root,version);
                            if(error!=null) return Reject(error);
                        }
                        phase="JsonUtility";
                        var data=JsonUtility.FromJson<World>(json);
                        if(data==null) return Reject("JsonUtility sans résultat");
                        if(data.version==3)
                        {
                            if(!data.HasNurseryItems){unavailable=true;return Reject("version 3 inconnue");}
                            data.version=2;
                        }
                        else if(data.HasNurseryItems)return Reject("articles incompatibles avec cette version");
                        phase="World.Valid";
                        return data.Valid() ? data : Reject("World.Valid a refusé la relecture");
                    }
                }
            }
            catch(JsonException e) { return Reject($"{phase} • JSON ligne {e.LineNumber}, octet {e.BytePositionInLine}"); }
            catch(InvalidOperationException) when(phase=="JsonDocument") { return Reject("texte JSON invalide"); }
            catch(ArgumentException e) { return Reject(phase+" • "+e.GetType().Name); }
            catch(Exception e) when(e is IOException || e is UnauthorizedAccessException)
            {
                unavailable=true;
                return Reject($"{phase} • {e.GetType().Name} (0x{e.HResult:X8})");
            }
        }
        public World Load(int n) => Load(n,out _);
        public World Load(int n,out bool recovered)
        {
            recovered=false;
            if(!InRange(n)) return null;
            string path=FileAt(n);
            var world=Read(path,out bool unavailable);
            if(world!=null || unavailable) return world;
            world=Read(path+".prev") ?? Read(path+".bak") ?? Read(path+".tmp");
            recovered=world!=null;
            return world;
        }
        public void Save(World world,int n)
        {
            using(var lease=Acquire(n)) Save(world,n,lease);
        }
        public void Save(World world,int n,FileStream lease)
        {
            if(!InRange(n) || lease==null || !lease.CanWrite || lease.Name!=FileAt(n)+".lock")
                throw new InvalidDataException("Emplacement non réservé");
            Write(world,FileAt(n));
        }
        public void Export(World world)
        {
            using(Lock(Exchange)) Write(world,Exchange);
        }
        public void ExportSlot(int n)
        {
            using(Acquire(n)) Export(Load(n));
        }
        public int Import()
        {
            try
            {
                using(Lock(Exchange))
                {
                    // Un transfert invalide doit être refusé, même si un ancien export existe.
                    var w=Read(Exchange);
                    if(w==null) return 0;
                    int length=Math.Min(22,w.title.Length);
                    if(length>0 && char.IsHighSurrogate(w.title[length-1])) length--;
                    w.title=w.title.Substring(0,length)+" • copie";
                    int n=FreeSlot();
                    if(n==0) return 0;
                    using(var lease=Acquire(n,true)) Save(w,n,lease);
                    return n;
                }
            }
            catch(IOException) { return 0; }
            catch(UnauthorizedAccessException) { return 0; }
        }
        static void Publish(string source,string path,string previous=null)
        {
            if(File.Exists(path)) File.Replace(source,path,previous);
            else File.Move(source,path);
        }
        void Write(World world,string path)
        {
            if(world==null || !world.Valid()) throw new InvalidDataException("État à vérifier");
            WriteBytes(Utf8.GetBytes(JsonUtility.ToJson(world.ForDisk(),true)),path);
        }
        void WriteBytes(byte[] bytes,string path,bool createOnly=false)
        {
            if(bytes.Length>MaxBytes) throw new InvalidDataException("Monde trop volumineux");
            string temp=path+".tmp",previous=path+".prev",backup=path+".bak";
            bool healthy=Read(path,out bool unavailable)!=null;
            if(unavailable) throw new IOException("Fichier indisponible ou version incompatible");
            if(createOnly && (File.Exists(path) || File.Exists(backup) || File.Exists(previous) ||
                              Directory.Exists(backup) || Directory.Exists(previous)))
                throw new IOException("Emplacement indisponible");
            if(File.Exists(temp))
            {
                // Une coupure lors de la toute première sauvegarde peut n'avoir laissé que le temporaire.
                var pending=Read(temp,out bool busy);
                if(busy) throw new IOException("Fichier temporaire indisponible");
                if(pending!=null && !healthy && Read(previous)==null && Read(backup)==null) Publish(temp,backup);
                else File.Delete(temp);
            }
            bool created=false;
            try
            {
                using(var stream=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                {
                    created=true;
                    stream.Write(bytes,0,bytes.Length);
                    stream.Flush(true);
                }
                Read(temp,out _,true);
                // Le remplacement du principal ne touche jamais à la copie de secours.
                // En cas de coupure pendant la rotation, Load sait aussi lire .prev.
                if(createOnly) File.Move(temp,path);
                else Publish(temp,path,healthy ? previous : null);
                created=false;
                if(healthy) Publish(previous,backup);
                else if(!File.Exists(backup) && !File.Exists(previous)) File.Copy(path,backup);
            }
            finally
            {
                if(created) File.Delete(temp);
            }
        }
    }
}
