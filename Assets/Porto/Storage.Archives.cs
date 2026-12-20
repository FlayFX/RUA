using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;

namespace Porto
{
    public sealed partial class Storage
    {
        string ArchiveRoot => Path.Combine(dir,"Archives");

        public sealed class ArchiveEntry
        {
            public readonly string title, org;
            public readonly int day;
            public readonly DateTime archivedAt;
            internal readonly string path, stamp;

            internal ArchiveEntry(World world,string path,DateTime created,string stamp)
            {
                title=world.title; org=world.org; day=world.day;
                archivedAt=created.ToLocalTime();
                this.path=path; this.stamp=stamp;
            }
        }

        static void CheckLocal(string path,bool directory=false)
        {
            var kind=File.GetAttributes(path)&(FileAttributes.ReparsePoint|FileAttributes.Directory);
            if(kind!=(directory ? FileAttributes.Directory : 0))
                throw new IOException("Chemin de sauvegarde inattendu");
        }

        public void Archive(int n,World expected)
        {
            using var lease=Acquire(n);
            string path=FileAt(n);
            CheckLocal(path);
            var current=Read(path); // Jamais Load, qui pourrait nous donner un secours.
            if(current==null || expected==null || !expected.Valid() ||
               JsonUtility.ToJson(current)!=JsonUtility.ToJson(expected))
                throw new InvalidDataException("Monde modifié ou indisponible");

            Directory.CreateDirectory(ArchiveRoot);
            CheckLocal(ArchiveRoot,true);
            string folder=Path.Combine(ArchiveRoot,Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            CheckLocal(folder,true);
            string target=Path.Combine(folder,Path.GetFileName(path));
            var moved=new List<string>();
            try
            {
                foreach(string suffix in new[]{".bak",".prev",".tmp"})
                {
                    try { CheckLocal(path+suffix); }
                    catch(FileNotFoundException) { continue; }
                    File.Move(path+suffix,target+suffix);
                    moved.Add(suffix);
                }
                // Avant ce déplacement, le monde reste actif et l'archive invisible.
                File.Move(path,target);
            }
            catch
            {
                foreach(string suffix in moved)
                {
                    // Si le retour échoue, conserver le fichier dans le dossier d'archive.
                    try { File.Move(target+suffix,path+suffix); }
                    catch(Exception e) when(e is IOException || e is UnauthorizedAccessException) {}
                }
                throw;
            }
        }

        static string Stamp(Stream file)
        {
            using var hash=SHA256.Create();
            return Convert.ToBase64String(hash.ComputeHash(file));
        }

        public ArchiveEntry[] Archives()
        {
            if(!Directory.Exists(ArchiveRoot)) return Array.Empty<ArchiveEntry>();
            CheckLocal(ArchiveRoot,true);
            var entries=new List<ArchiveEntry>();
            foreach(var folder in new DirectoryInfo(ArchiveRoot).EnumerateDirectories())
            {
                if(!Guid.TryParseExact(folder.Name,"N",out _)) continue;
                try
                {
                    CheckLocal(folder.FullName,true);
                    for(int n=1;n<=Capacity;n++)
                    {
                        string path=Path.Combine(folder.FullName,Path.GetFileName(FileAt(n)));
                        if(!File.Exists(path)) continue;
                        CheckLocal(path);
                        using var file=File.OpenRead(path);
                        var world=Read(path);
                        if(world!=null) entries.Add(new ArchiveEntry(world,path,folder.CreationTimeUtc,Stamp(file)));
                        break;
                    }
                }
                catch(Exception e) when(e is IOException || e is UnauthorizedAccessException) {}
            }
            entries.Sort((a,b)=>b.archivedAt.ToUniversalTime().CompareTo(a.archivedAt.ToUniversalTime()));
            return entries.ToArray();
        }

        public int Restore(ArchiveEntry entry)
        {
            if(entry==null || Path.GetDirectoryName(Path.GetDirectoryName(entry.path))!=ArchiveRoot)
                throw new InvalidDataException("Archive inconnue");
            int n=FreeSlot();
            if(n==0) return 0;
            using var lease=Acquire(n,true);
            CheckLocal(ArchiveRoot,true);
            CheckLocal(Path.GetDirectoryName(entry.path),true);
            CheckLocal(entry.path);
            using var file=File.OpenRead(entry.path);
            if(file.Length>MaxBytes || Stamp(file)!=entry.stamp)
                throw new InvalidDataException("Archive modifiée depuis la sélection");
            // Reprendre les octets v1 sans les renommer ni les convertir. WriteBytes
            // valide le temporaire avant publication et crée le secours du nouveau monde.
            WriteBytes(File.ReadAllBytes(entry.path),FileAt(n),createOnly:true);
            return n;
        }
    }
}
