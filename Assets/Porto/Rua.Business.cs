using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        void Desk()
        {
            float x=width-484,y=24;
            Block(x,y,460,564,pane,6);
            x+=20;
            Kicker("Table des affaires",x,y+19,295,muted);
            Brand(x+13,y+50,23,world.emblem,world.ink,world.decals);
            Text(world.org,x+36,y+35,323,30,20,milk,2);
            if(CloseButton(x+388,y+20)){Back();return;}
            for(int i=0;i<3;i++)
            {
                float l=x+142*i;
                Block(l,y+81,136,64,sheet,6);
                Kicker(i==0?"En poche":i==1?"Sur la table":"Banque",l+12,y+90,122,muted);
                if(i<2)Text((i==0?me.cash:world.table)+" $",l+12,y+106,122,30,22,i==0?mint:milk,2);
                else Text("À venir",l+12,y+106,118,30,15,muted);
                int amount=i==0?5:i==1?25:me.cash;
                if(Button(i==2?"Tout déposer":"Déposer "+amount+" $",l,y+163,136,40,i==2,14,amount>0&&me.cash>=amount))
                    Act("cash",amount);
                int take=i==0?5:i==1?25:world.table;
                if(Button(i==2?"Tout retirer":"Retirer "+take+" $",l,y+209,136,40,false,14,take>0&&world.table>=take&&me.Allows(Member.Funds)))
                    Act("cash",-take);
            }
            Block(x,y+267,420,1,A(edge,.27f));
            Kicker("Tablette · Organisation",x,y+284,287,muted);
            Block(x+334,y+287,8,8,mint,1);
            Right(active.Count+" / 4 en ligne",x+342,y+280,78,22,12,muted,0);
            if(Button("Identité",x,y+307,207,40,false,14,me.Allows(Member.Branding)))Draft();
            if(Button("Membres et accès",x+213,y+307,207,40))To(Page.Members);
            Block(x,y+365,420,1,A(edge,.27f));
            Kicker("Téléphone fixe",x,y+381,320,muted);
            Block(x,y+404,420,36,sheet,6);
            Text("Pablo",x+12,y+404,180,36,14,milk,1);
            Right("Indisponible",x+209,y+404,199,36,13,muted,0);
            if(Button("Rénover l’appartement",x,y+453,420,40,false,14,me.Allows(Member.Furniture)))BeginRenovation();
            if(EscButton("Retour au salon",x,y+504,420))To(Page.None);
        }

        void Members()
        {
            float x=X-380,y=Y-250;
            Block(x,y,760,410,pane,6);
            x+=20;
            Kicker("Tablette · Organisation",x,y+19,520,muted);
            Text("Membres et accès",x,y+34,540,30,20,milk,2);
            if(CloseButton(x+688,y+20)){Back();return;}
            Kicker("Membre",x+12,y+87,249,muted);
            Kicker("Retraits",x+300,y+87,144,muted);
            Kicker("Mobilier",x+444,y+87,144,muted);
            Kicker("Identité",x+588,y+87,132,muted);
            Block(x,y+110,720,1,A(edge,.68f));
            for(int n=1;n<=4;n++)
            {
                var m=world.Person("local-"+n);
                float top=y+111+(n-1)*55;
                bool connected=Here("local-"+n)!=null;
                if(connected)Block(x+12,top+23,8,8,mint,1);
                else Border(x+12,top+23,8,8,edge,1);
                string status=m==null?"Aucun personnage":connected?"En ligne":"Hors ligne";
                bool owner=m!=null&&world.owner==m.id;
                Text("P"+n+(owner?" · Patron":"")+(m?.id==identity?" · Toi":""),x+28,top+9,262,20,14,milk,1);
                Text(status,x+28,top+28,260,16,12,muted);
                Block(x,top+54,720,1,A(edge,.24f));
                for(int i=0;i<3;i++)
                {
                    float l=x+300+i*144;
                    if(m==null){Text("—",l,top,110,54,14,muted);continue;}
                    int permission=i==0?Member.Funds:i==1?Member.Furniture:Member.Branding;
                    bool on=m.Allows(permission), edit=!owner&&identity==world.owner;
                    var tone=on?mint:coral;
                    var r=R(l,top+12,76,30);
                    Block(l,top+12,76,30,A(tone,edit&&r.Contains(Event.current.mousePosition)?.24f:.10f),6);
                    Border(l,top+12,76,30,tone);
                    Mid(on?"Autorisé":"Limité",l,top+11.5f,76,30,13,tone,1);
                    if(edit&&Hit(r))Act("rights",permission,text:m.id);
                }
            }
            if(EscButton("Retour à la table",x+521,y+349,199,true))Back();
        }

        void DiskPanel()
        {
            float x=X-290,y=Y-148;
            Block(x,y,580,225,pane,6);
            Border(x,y,580,225,coral);
            Block(x+23,y+25,8,8,coral);
            Kicker("Sauvegarde",x+39,y+22,469,coral);
            Text("Écriture impossible",x+23,y+40,534,30,22,milk,2);
            Text("Le dernier enregistrement reste sur le disque.",x+23,y+88,534,22,15,milk);
            Text("Vérifie l’espace libre et l’accès au dossier puis réessaie.",x+23,y+112,534,19,13,muted);
            Text("Si tu quittes, tu perdras les changements récents.",x+23,y+133,534,20,13,coral,1);
            if(Button("Revenir",x+169,y+162,81,40))Back();
            if(DangerButton("Quitter sans enregistrer",x+258,y+162,190,40))
            {
                abandon=true;
                if(quitting)Application.Quit();else QuitWorld();
            }
            if(Button("Réessayer",x+456,y+162,101,40,true))
            {
                if(Save()){if(quitting)Application.Quit();else QuitWorld();}
            }
        }

        static readonly string[] commands={
            "Se déplacer","Courir · Sauter · S’accroupir","Changer de vue","Interagir · S’asseoir à la table",
            "Inventaire · Téléphone","Choisir un objet","Placer ou confirmer · Annuler",
            "Rotation · Rotation fine · Grille","Sauvegarde rapide · Pause","Aide · Avancer à 22 h (test)"};
        static readonly string[][] commandKeys={
            new[]{"Z","Q","S","D","ou","W","A","S","D"},new[]{"Maj","Espace","Ctrl"},new[]{"F5"},
            new[]{"F","ou","E","T"},new[]{"Tab","M"},new[]{"1","à","9","ou","Molette"},
            new[]{"Clic gauche","Clic droit"},new[]{"R","Maj + R","G"},new[]{"F6","Échap"},new[]{"F1","F8"}};
        void Guide()
        {
            float x=X-330,y=Y-316;
            Block(x,y,660,523,pane,6);
            x+=20;
            Kicker("Les bases",x,y+19,420,muted);
            Text("Commandes",x,y+35,445,29,20,milk,2);
            if(Button("",x+497,y+20,123,32))Back();
            Keycap("Échap",x+503,y+24,51);
            Text("Fermer",x+562,y+20,58,32,13,milk,1);
            for(int i=0;i<commands.Length;i++)
            {
                float top=y+73+i*43;
                Text(commands[i],x,top,329,43,14,milk);
                float end=x+620;
                var keys=commandKeys[i];
                for(int j=keys.Length-1;j>=0;j--)
                {
                    string k=keys[j];
                    if(k=="ou"||k=="à")
                    {
                        float small=TextWidth(k,12);
                        Mid(k,end-small,top,small+1,43,12,muted,0);end-=small+6;
                    }
                    else
                    {
                        float w=Mathf.Max(24,TextWidth(k,12,1)+14);
                        Keycap(k,end-w,top+9.5f,w);end-=w+6;
                    }
                }
                if(i<9)Block(x,top+42,620,1,A(edge,.24f));
            }
        }
    }
}
