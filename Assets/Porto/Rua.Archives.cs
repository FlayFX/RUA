using System;
using System.IO;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        World archiveCandidate;
        int archiveSlot, archivePage;
        Storage.ArchiveEntry[] archiveList=Array.Empty<Storage.ArchiveEntry>();

        static bool ArchiveError(Exception e)
            => e is UnauthorizedAccessException || e is InvalidDataException || e is IOException;

        void OpenArchives()
        {
            try
            {
                archiveList=storage.Archives();archivePage=0;
                To(Page.Archives);
            }
            catch(Exception e) when(ArchiveError(e)){Notice("Archives inaccessibles",true);}
        }

        void ConfirmArchive()
        {
            // Garder le monde sélectionné même si un retour de focus relit les cinq emplacements.
            var chosen=archiveCandidate;
            Panel("MES MONDES    /    "+archiveSlot.ToString("00"),"Archiver cette partie ?",682,408);
            float x=X-305;
            Block(x,Y-89,610,84,sheet,2);
            Block(x,Y-79,3,64,amber);
            FittedName(chosen.title,x+19,Y-83,574,38,22);
            Text("Jour "+chosen.day+"    /    "+chosen.Clock+"      "+chosen.org,x+19,Y-45,574,32,16,muted);
            Text("Cette place sera libérée. Ton monde restera dans les archives.",x,Y+7,617,38,18,milk);
            Text("Tu pourras en restaurer une copie dans un emplacement libre.",x,Y+46,617,35,17,muted);
            if(Button("Annuler",x,Y+115,225,40))Back();
            if(Button("Archiver ce monde",x+238,Y+115,372,40,true))
            {
                try
                {
                    storage.Archive(archiveSlot,chosen);
                    Notice("Monde archivé    •    Emplacement "+archiveSlot+" libre");
                }
                catch(Exception e) when(ArchiveError(e)){Notice("Monde modifié, occupé ou inaccessible",true);}
                To(Page.Worlds);
            }
        }

        void ArchivePanel()
        {
            Panel("MES MONDES    /    SUR CE PC","Archives",924,652);
            float x=X-426;
            bool space=storage.FreeSlot()>0;
            Text(space?"Restaurer crée une copie. L’archive est conservée.":"Toutes les places sont prises. Archive d’abord un monde.",
                x,Y-219,845,42,17,space?milk:coral,1);
            int pages=Mathf.Max(1,(archiveList.Length+4)/5);
            if(archiveList.Length==0)
            {
                Mid("Aucun monde archivé",x,Y-33,852,44,23,milk);
                Mid("Choisis Archiver dans Mes mondes pour libérer une place.",x,Y+12,852,36,18,muted,0);
            }
            for(int row=0;row<5;row++)
            {
                int index=5*archivePage+row;
                if(index>=archiveList.Length)break;
                var item=archiveList[index];
                float top=Y-160+row*73;
                Block(x,top+68,852,1,A(milk,.15f));
                FittedName(item.title,x+12,top+2,453,32,17);
                Text("Jour "+item.day+"      "+item.org,x+12,top+31,453,27,14,muted);
                Right(item.archivedAt.ToString("dd.MM.yyyy  HH:mm"),x+470,top,195,64,14,muted);
                if(Button("Restaurer",x+689,top+12,151,40,true,14,space))
                {
                    try
                    {
                        int n=storage.Restore(item);
                        Notice(n==0?"Aucun emplacement libre":"Copie restaurée    •    Emplacement "+n,n==0);
                    }
                    catch(Exception e) when(ArchiveError(e)){Notice("Archive modifiée ou inaccessible",true);}
                    To(Page.Worlds);
                    return;
                }
            }
            if(Button("Mes mondes",x,Y+232,196,40))Back();
            if(pages<=1)return;
            if(Button("Précédente",x+441,Y+232,142,40,false,14,archivePage>0))archivePage--;
            Mid((archivePage+1)+" / "+pages,x+585,Y+232,121,40,14,milk);
            if(Button("Suivante",x+708,Y+232,144,40,false,14,archivePage+1<pages))archivePage++;
        }
    }
}
