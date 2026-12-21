using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Noms saisis par les joueurs. Garder la largeur réservée aux actions à droite.
        void FittedName(string name,float x,float y,float w,float h,int size)
        {
            if(Event.current.type!=EventType.Repaint)return;
            while(size>10 && TextWidth(name,size,2)>w)size--;
            Text(name,x,y,w,h,size,milk,2);
        }

        // Affiches de la tablette. La marque et le nombre de membres viennent de la partie.
        static void OfficeBust(float x,float y,float s,Color ink)
        {
            Block(x-9*s,y-32*s,18*s,25*s,ink,8*s);
            Block(x-6*s,y-13*s,12*s,11*s,ink);
            Block(x-20*s,y-5*s,40*s,16*s,ink,7*s);
            Block(x-22*s,y+4*s,44*s,13*s,ink);
        }

        void OfficePoster(int section,float x,float y)
        {
            if(Event.current.type!=EventType.Repaint)return;
            Color black=C(0x08090b),grey=C(0x292b2f);
            if(section==0)
            {
                // Le monogramme surplombe les toits et les antennes du quartier.
                for(int i=0;i<22;i++)
                    Block(x,y+17*i,368,17,Color.Lerp(black,C(0x43464b),i/21f));
                Dot(x+184,y+150,122,A(milk,.055f));
                Border(x+76,y+42,216,216,A(milk,.3f),108);
                Brand(x+184,y+150,128,world.emblem,world.ink,world.decals);
                for(int i=0;i<16;i++)
                {
                    float l=x+i*23,h=26+(i*37%73);
                    Block(l,y+374-h,23,h,grey);
                    if(i%3==0)Block(l+10,y+364-h,2,10,grey);
                }
                for(int i=0;i<8;i++)
                {
                    float l=x+i*46,h=38+(i*19%65);
                    if(i==0||i==7)h=137;
                    Block(l,y+374-h,46,h,black);
                    Block(l+6,y+367-h,14,7,black);
                    if(i%2==0)
                    {
                        Block(l+31,y+351-h,1,24,black);
                        Block(l+24,y+356-h,16,1,black);
                    }
                    for(int j=0;j<4 && 14+j*13<h;j++)
                        for(int k=0;k<3;k++)
                            if((13*i+j*3+k*5)%7<3)
                                Block(l+8+k*12,y+382-h+j*13,6,6,A(milk,.32f));
                }
            }
            else
            {
                // Contre-jour sur la photo de groupe ou dans le salon du 12.
                for(int i=0;i<30;i++)
                    Block(x+16*i,y,16,128,Color.Lerp(black,C(0x494b50),Mathf.SmoothStep(0,1,i/29f)));
                if(section==1)
                {
                    OfficeBust(x+410,y+94,2,C(0x252629));
                    OfficeBust(x+308,y+94,2,C(0x1b1d20));
                    OfficeBust(x+358,y+86,2.45f,black);
                }
                else
                {
                    Block(x+314,y+13,143,91,C(0x909397));
                    for(int i=0;i<11;i++)
                    {
                        float h=15+i*17%32;
                        Block(x+314+13*i,y+104-h,13,h,grey);
                    }
                    for(int i=0;i<4;i++)Block(x+313+i*47,y+13,5,91,black);
                    Block(x+314,y+39,143,4,black);
                    Block(x+264,y,2,34,black);
                    Block(x+251,y+32,28,11,black,5);
                    Block(x+245,y+39,40,5,black);
                    Block(x+250,y+44,30,2,milk);
                    Block(x+277,y+77,156,42,black,8);
                    Block(x+354,y+77,2,27,grey);
                    Block(x+265,y+95,21,32,black,5);
                    Block(x+425,y+95,21,32,black,5);
                    Block(x+286,y+105,139,2,grey);
                }
                Block(x,y+126,480,2,black);
            }
        }

        bool OfficeCard(int section,float x,float y,string title,string detail,bool enabled)
        {
            bool tall=section==0;
            float w=tall?368:480,h=tall?436:128;
            var r=R(x,y,w,h);
            bool hot=enabled&&r.Contains(Event.current.mousePosition);
            Block(x,y,w,h,C(0x08090b));
            OfficePoster(section,x,y);
            if(tall)Block(x,y+h-94,w,94,C(0x08090b));
            if(!enabled)Block(x,y,w,h,A(Color.black,.48f));
            Border(x,y,w,h,hot?milk:A(milk,.29f),0,hot?2:1);
            float top=y+h-52;
            Text(enabled?detail:"ACCÈS LIMITÉ",x+20,top-33,242,24,13,enabled?muted:coral,1);
            float bar=tall?w-40:236;
            Block(x+20,top,bar,34,A(Color.black,.82f),UiRadius);
            ButtonSurface(R(x+20,top,bar,34),hot,hot,enabled,false);
            Text(title,x+31,top,bar-40,34,17,hot?Color.black:enabled?milk:muted,2);
            if(enabled)Mid(">",x+bar-5,top,24,34,18,hot?Color.black:amber,2);
            if(!enabled||!Hit(r))return false;
            Sound(0);
            return true;
        }

        bool CashButton(string label,float x,float y,bool enabled)
        {
            bool focus=enabled&&R(x,y,154,38).Contains(Event.current.mousePosition);
            return Button(label,x,y,154,38,focus,15,enabled);
        }

        void StudioDesk()
        {
            float x=X-424,y=Y-215,r=x+544;
            Color line=A(milk,.19f);
            bool created=!string.IsNullOrEmpty(world.org);
            bool ready=created&&!Waiting("cash"),withdraw=me.Allows(Member.Funds);
            Block(x-32,y,912,430,C(0x060709,.977f));
            Kicker("Table des affaires",x,y+20,480,muted);
            FittedName(created?world.org.ToUpperInvariant():"ORGANISATION À CRÉER",x,y+36,764,42,32);
            if(CloseButton(x+816,y+28)){Back();return;}
            Block(x,y+91,848,1,line);
            Block(x+512,y+118,1,205,line);

            Kicker("Sur la table",x,y+118,252,muted);
            Text(world.table+" $",x,y+138,258,52,39,mint,2);
            Kicker("En poche",x+276,y+118,204,muted);
            Text(me.cash+" $",x+276,y+138,204,52,28,milk,2);
            for(int i=0;i<3;i++)
            {
                float l=x+163*i;
                int give=i==0?5:i==1?25:me.cash;
                int take=i==0?5:i==1?25:world.table;
                if(CashButton(i==2?"TOUT DÉPOSER":"DÉPOSER "+give+" $",l,y+206,
                    ready&&give>0&&me.cash>=give&&world.table+give<=World.MaxFunds))
                    Act("cash",give);
                if(CashButton(i==2?"TOUT RETIRER":"RETIRER "+take+" $",l,y+253,
                    ready&&withdraw&&take>0&&world.table>=take&&me.cash+take<=World.MaxFunds))
                    Act("cash",-take);
            }
            string status=!created?"Transferts disponibles après la création.":
                !ready?"Transfert en cours…":!withdraw?"Retraits désactivés par le patron.":
                world.table==World.MaxFunds?"La table a atteint son plafond.":
                me.cash==World.MaxFunds?"Tes poches sont pleines.":"Les espèces sur la table sont communes.";
            Text(status,x,y+301,480,26,15,muted);

            // Rubriques du fixe, sans numéros ni appels tant que les contacts ne sont pas disponibles.
            Kicker("Téléphone fixe",r,y+118,304,muted);
            Text("RÉPERTOIRE",r,y+137,304,42,25,milk,2);
            for(int i=0;i<3;i++)
            {
                float top=y+183+36*i;
                Block(r,top,304,1,line);
                Text("0"+(i+1),r,top,32,36,14,muted,1);
                Text(i==0?"Grands fournisseurs":i==1?"Personnages principaux":"Dealers de l’organisation",
                    r+38,top,266,36,16,milk,1);
            }
            Text("Appels indisponibles",r,y+301,304,26,15,muted);
            Block(x,y+345,848,1,line);
            Text("Tablette murale près de la porte d’entrée",x,y+365,572,40,15,muted);
            if(EscButton("RETOUR AU SALON",x+594,y+365,254))To(Page.None);
        }

        void Desk()
        {
            if(world.loft){StudioDesk();return;}
            float x=width-942,r=width-550;
            Block(x-30,36,932,640,C(0x030406,.975f));
            Kicker("Organisation",x,56,320,muted);
            FittedName(world.org.ToUpperInvariant(),x,72,368,43,32);
            Kicker("Table des affaires",r,56,330,muted);
            Text("TRÉSORERIE",r,72,384,43,28,milk,2);
            if(CloseButton(r+448,66)){Back();return;}
            for(int i=0;i<3;i++)
            {
                float l=r+163*i;
                Block(l,121,154,59,sheet);
                Text(i==0?"EN POCHE":i==1?"SUR LA TABLE":"BANQUE",l+10,126,134,18,13,muted,1);
                if(i<2)Text((i==0?me.cash:world.table)+" $",l+10,143,134,33,25,mint,2);
                else Text("À VENIR",l+10,143,134,33,17,muted);
                int amount=i==0?5:i==1?25:me.cash;
                if(CashButton(i==2?"TOUT DÉPOSER":"DÉPOSER "+amount+" $",l,188,amount>0&&me.cash>=amount))
                    Act("cash",amount);
                int take=i==0?5:i==1?25:world.table;
                if(CashButton(i==2?"TOUT RETIRER":"RETIRER "+take+" $",l,233,take>0&&world.table>=take&&me.Allows(Member.Funds)))
                    Act("cash",-take);
            }
            if(OfficeCard(0,x,121,"IDENTITÉ","NOM ET EMBLÈME",me.Allows(Member.Branding)))Draft();
            if(OfficeCard(1,r,286,"MEMBRES ET ACCÈS",active.Count+" / 4 EN LIGNE",true))To(Page.Members);
            if(OfficeCard(2,r,429,"RÉNOVER LE LOGEMENT",world.loft?"STUDIO 12":"APPARTEMENT 12",me.Allows(Member.Furniture)))BeginRenovation();
            Block(x,578,872,1,A(milk,.24f));
            Kicker("Téléphone fixe",x,598,320,muted);
            Text("PABLO",x,615,114,32,20,milk,2);
            Text("INDISPONIBLE",x+106,615,228,32,15,muted);
            if(EscButton("RETOUR AU SALON",r+226,602,254))To(Page.None);
        }

        void Members()
        {
            float x=X-418,y=Y-260;
            Block(x-32,y,900,520,C(0x030406,.975f));
            Kicker(world.loft?"Tablette murale":"Table des affaires",x,y+23,520,muted);
            Text("MEMBRES ET ACCÈS",x,y+41,640,44,32,milk,2);
            if(CloseButton(x+804,y+28)){Back();return;}
            Kicker("Membre",x,y+105,286,muted);
            Kicker("Retraits",x+330,y+105,146,muted);
            Kicker("Mobilier",x+508,y+105,146,muted);
            Kicker("Identité",x+686,y+105,146,muted);
            Block(x,y+130,836,1,A(milk,.32f));
            for(int n=1;n<=4;n++)
            {
                var m=world.Person("local-"+n);
                float top=y+131+(n-1)*76;
                bool connected=Here("local-"+n)!=null;
                Block(x,top+10,56,56,sheet);
                OfficeBust(x+28,top+47,1.08f,m==null?edge:connected?milk:muted);
                string status=m==null?"AUCUN PERSONNAGE":connected?"EN LIGNE":"HORS LIGNE";
                bool owner=m!=null&&world.owner==m.id;
                Text("P"+n+(owner?" · PATRON":"")+(m?.id==identity?" · TOI":""),x+72,top+11,240,30,18,milk,2);
                Dot(x+76,top+51,4,connected?mint:edge);
                Text(status,x+89,top+40,221,22,13,muted);
                Block(x,top+75,836,1,A(milk,.17f));
                for(int i=0;i<3;i++)
                {
                    float l=x+330+i*178;
                    if(m==null){Text("—",l,top,150,75,17,edge);continue;}
                    int permission=i==0?Member.Funds:i==1?Member.Furniture:Member.Branding;
                    bool on=m.Allows(permission),edit=!owner&&identity==world.owner;
                    var rect=R(l,top+18,150,40);
                    bool hot=edit&&rect.Contains(Event.current.mousePosition);
                    if(edit)
                    {
                        Block(l,top+18,150,40,hot?milk:sheet);
                        Border(l,top+18,150,40,A(milk,.42f),0);
                    }
                    Text(on?"AUTORISÉ":"LIMITÉ",l+(edit?13:0),top+18,120,40,15,hot?Color.black:on?mint:muted,1);
                    if(edit)Mid(on?"−":"+",l+114,top+18,35,40,18,hot?Color.black:milk);
                    if(edit&&Hit(rect))Act("rights",permission,text:m.id);
                }
            }
            Text(identity==world.owner?"Sélectionne un droit pour le modifier.":"Seul le patron peut modifier les accès.",x,y+457,555,40,15,muted);
            if(EscButton(world.loft?"RETOUR À LA TABLETTE":"RETOUR À LA TABLE",x+582,y+457,254,true))Back();
        }

        void DiskPanel()
        {
            float x=X-290,y=Y-148;
            Block(x,y,580,225,pane,3);
            Dot(x+27,y+29,4,coral);
            Kicker("Sauvegarde",x+39,y+22,469,coral);
            Text("Écriture impossible",x+23,y+40,534,32,24,milk,2);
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
            "Inventaire · Téléphone · Carte","Choisir un objet","Placer ou confirmer · Annuler",
            "Rotation · Rotation fine · Grille","Sauvegarde rapide · Pause","Aide · Avancer à 22 h (test)",
            "Ambiance suivante · précédente","Interface suivante · précédente"};
        static readonly string[][] commandKeys={
            new[]{"Z","Q","S","D","ou","W","A","S","D"},new[]{"Maj","Espace","Ctrl"},new[]{"F5"},
            new[]{"F","ou","E","T"},new[]{"Tab","M","P"},new[]{"1","à","9","ou","Molette"},
            new[]{"Clic gauche","Clic droit"},new[]{"R","Maj + R","G"},new[]{"F6","Échap"},new[]{"F1","F8"},
            new[]{"F7","Maj + F7"},new[]{"F9","Maj + F9"}};
        void Guide()
        {
            float x=X-330,y=Y-316;
            Block(x,y,660,93+43*commands.Length,pane,3);
            x+=20;
            Kicker("Les bases",x,y+19,420,amber);
            Text("Commandes",x,y+35,445,32,24,milk,2);
            if(Button("",x+497,y+20,123,32))Back();
            Keycap("Échap",x+503,y+24,51);
            Text("Fermer",x+562,y+20,58,32,13,milk,1);
            for(int i=0;i<commands.Length;i++)
            {
                float top=y+73+i*43;
                Text(commands[i],x,top,329,43,15,milk,1);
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
                if(i<commands.Length-1)Block(x,top+42,620,1,A(milk,.15f));
            }
        }
    }
}
