using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        int shopIndex,originalFinish,draftFinish,roomAngle,shownFinish=-1;
        bool decorOffers;
        static readonly string[] finishes={"Murs","Sol","Plafond","Plafonnier","Éclairage"};
        static readonly string[] angles={"Salon","Chambre","Pièce libre"};
        static readonly string[] studioAngles={"Studio","Entrée","Charpente"};
        static readonly string[] studioSurfaces={"Pierre et enduit","Béton usé","Voliges de pin"};
        static readonly string[,] finishLabels={
            {"Pétrole écaillé","Brique rouge","Béton brut","Lambris noyer","Chaux claire"},
            {"Dalles usées","Parquet fumé","Damier rétro","Terre cuite","Chêne clair"},
            {"Tôle noire","Béton","Lattes de bois","Caissons","Plâtre blanc"},
            {"Tubes néon","Anneau","Cloche","Grille","Globe"},
            {"Cyan et rose","Ambre","Blanc","Lavande","Menthe"}
        };
        static readonly int[] accents={0x42f5ff,0xffac50,0xfff5df,0xb489ff,0x56ffac};

        void ShowFinish(int value)
        {
            if(shownFinish==value)return;
            Rooms.Renovate(World.Finish(value,0),World.Finish(value,1),World.Finish(value,2),
                World.Finish(value,3),World.Finish(value,4));
            shownFinish=value;
        }
        void BeginRenovation()
        {
            originalFinish=draftFinish=world.interior;
            roomAngle=0;
            foreach(var guest in guests.Values)if(guest)guest.gameObject.SetActive(false);
            To(Page.Renovation);
        }
        void EndRenovation()
        {
            if(avatar)avatar.gameObject.SetActive(true);
            ShowFinish(world?.interior??0);
        }
        void RenovationView()
        {
            avatar.gameObject.SetActive(false);
            ShowFinish(draftFinish);
            cam.fieldOfView=75;
            // Laisser le centre de la pièce à gauche du panneau.
            if(world.loft)
            {
                if(roomAngle==0)cam.transform.SetPositionAndRotation(Station.At(Station.East-.56f,5.79f,Station.North-.81f),Quaternion.Euler(4,-103,0));
                else if(roomAngle==1)cam.transform.SetPositionAndRotation(Station.At(Station.West+.56f,5.78f,Station.GateZ),Quaternion.Euler(2,91,0));
                else cam.transform.SetPositionAndRotation(Station.At(-5.97f,5.49f,Station.South+.76f),Quaternion.Euler(-24,21,0));
            }
            else if(roomAngle==0)cam.transform.SetPositionAndRotation(V(-5.95f,1.46f,-6.67f),Quaternion.Euler(-5,-122,0));
            else if(roomAngle==1)cam.transform.SetPositionAndRotation(V(-6.94f,1.33f,-11.4f),Quaternion.Euler(-4,-96,0));
            else cam.transform.SetPositionAndRotation(V(-5.07f,1.38f,-7.04f),Quaternion.Euler(-5,170,0));
        }
        void RenovationPanel()
        {
            float x=width-464,y=24;
            Block(x-20,y,460,584,C(0x030406,.96f));
            Kicker(world.loft?"Tablette murale · N° 12":"Table des affaires · N° 12",x,y+19,344,amber);
            Text(world.loft?"RÉNOVER LE STUDIO":"RÉNOVER L’APPARTEMENT",x,y+34,370,36,26,milk,2);
            if(CloseButton(x+388,y+20)){Back();return;}
            for(int index=0;index<3;index++)
                if(Button((world.loft?studioAngles:angles)[index].ToUpperInvariant(),x+142*index,y+80,136,38,index==roomAngle,14))roomAngle=index;
            for(int i=0;i<5;i++)
            {
                float top=y+134+i*65;
                int option=World.Finish(draftFinish,i);
                bool changed=option!=World.Finish(originalFinish,i);
                Block(x,top+60,420,1,A(milk,.18f));
                if(changed)Block(x,top+7,3,43,milk);
                for(int k=0;k<5;k++)Block(x+276+k*27,top+51,24,2,k==option?milk:A(milk,.22f));
                Kicker(finishes[i],x+12,top+9,235,muted);
                Text((world.loft&&i<3&&option==0?studioSurfaces[i]:finishLabels[i,option]).ToUpperInvariant(),x+12,top+25,214,25,17,milk,2);
                if(i==4)
                {
                    Block(x+227,top+22,16,16,C(accents[option]),3);
                    if(option==0)Block(x+236,top+22,8,16,C(0xff398d),2);
                }
                int direction=0;
                if(WardrobeArrow(x+276,top+13,32,-1))direction=-1;
                Mid((option+1)+" / 5",x+308,top+13,68,32,13,milk);
                if(WardrobeArrow(x+376,top+13,32,1))direction=1;
                if(direction!=0)draftFinish=World.ChangeFinish(draftFinish,i,(option+direction+5)%5);
            }
            bool ready=me.Allows(Member.Furniture)&&originalFinish==world.interior;
            Text(!ready?"Accès ou logement modifié. Rouvre le menu.":"L’aperçu reste privé jusqu’à la confirmation.",x,y+461,420,24,13,ready?muted:coral);
            if(Button("RÉINITIALISER",x,y+494,132,40,false,14))draftFinish=originalFinish;
            if(Button("APPLIQUER AU LOGEMENT",x+138,y+494,282,40,true,14,
                ready&&draftFinish!=originalFinish&&!Waiting("renovate")) &&
                Act("renovate",draftFinish,originalFinish)&&!party.Visiting)
            {To(ManagementPage);Notice("Logement rénové");}
            if(Hit(R(x,y+540,420,32)))Back();
            Keycap("Échap",x+87,y+544,52);
            Text(world.loft?"Retour à la tablette":"Annuler et revenir à la table",x+148,y+540,260,32,13,milk,1);
        }
    }
}
