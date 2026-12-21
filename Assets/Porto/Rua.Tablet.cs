using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Même sélection que Rooms.SetFurnishingLights, avant le budget de rendu.
        // Un tube compte pour un meuble installé, même s'il émet par deux sources.
        void TabletLighting(out int lamps,out int neons)
        {
            lamps=neons=0;
            foreach(var item in world.items)
            {
                if(item.slot!=Furnishing.Placed)continue;
                if(item.kind==3)lamps++;
                else if(item.kind==6)neons++;
            }
        }

        bool TabletAction(float x,float y,string title,string subtitle,bool allowed)
        {
            var rect=R(x,y,320,90);
            bool hot=allowed&&rect.Contains(Event.current.mousePosition);
            ButtonSurface(rect,hot,hot,allowed,false);
            Text(title,x+20,y+16,258,30,20,hot?dark:allowed?milk:muted,2);
            Text(allowed?subtitle:"Accès limité",x+20,y+46,272,26,15,hot?dark:muted);
            if(allowed)Mid(">",x+274,y,32,90,24,hot?dark:amber,2);
            if(!allowed||!Hit(rect))return false;
            Sound(0);
            return true;
        }

        // Quand une machine ou un plant aura un cycle partagé, fournir sa fraction
        // d'avancement réelle. Une donnée absente ne dessine jamais une jauge à zéro.
        void TabletActivity(float x,float y,string title,string state,float? progress=null)
        {
            Block(x,y,474,1,A(milk,.15f));
            Text(title,x,y+12,244,30,18,milk,2);
            Right(state,x+248,y+12,226,30,15,progress.HasValue?amber:muted);
            if(!progress.HasValue)return;
            Block(x,y+50,474,3,A(milk,.13f));
            Block(x,y+50,474*Mathf.Clamp01(progress.Value),3,amber);
        }

        void TabletPanel()
        {
            float x=X-450,y=Y-270,left=x+32,right=x+394;
            Block(x,y,900,540,C(0x060709,.99f),12);
            Border(x,y,900,540,A(milk,.2f),12);
            if(Event.current.type==EventType.Repaint)
                Brand(left+30,y+53,44,world.emblem,world.ink,world.decals);
            Kicker("Organisation",left+76,y+26,416,amber);
            FittedName(world.org.ToUpperInvariant(),left+76,y+41,474,42,29);
            Right("JOUR "+world.day,x+604,y+35,100,36,14,muted);
            Right(world.Clock,x+712,y+33,100,40,25,milk,2);
            if(CloseButton(x+836,y+36)){Back();return;}
            Block(left,y+102,836,1,A(milk,.18f));

            Kicker("Gestion",left,y+119,320,muted);
            if(TabletAction(left,y+145,"Identité","Nom et emblème",me.Allows(Member.Branding)))
            {Draft();return;}
            if(TabletAction(left,y+247,"Membres et accès",active.Count+" / 4 en ligne",true))
            {To(Page.Members);return;}
            if(TabletAction(left,y+349,"Aménagement","Surfaces et éclairage",me.Allows(Member.Furniture)))
            {BeginRenovation();return;}

            if(Event.current.type==EventType.Repaint)
            {
                Kicker("Activité du logement",right,y+119,474,muted);
                TabletLighting(out int lamps,out int neons);
                Block(right,y+145,474,142,A(amber,.065f),UiRadius);
                Kicker("Luminaires installés",right+20,y+166,324,milk);
                Right((lamps+neons).ToString(),right+342,y+153,112,40,27,amber,2);
                Block(right+20,y+197,434,1,A(milk,.15f));
                Text("Lampadaires",right+20,y+206,306,30,16,muted);
                Right(lamps.ToString(),right+342,y+206,112,30,18,milk,2);
                Text("Tubes néon",right+20,y+238,306,30,16,muted);
                Right(neons.ToString(),right+342,y+238,112,30,18,milk,2);
                TabletActivity(right,y+309,"Machines en marche","Suivi à venir");
                TabletActivity(right,y+379,"Croissance des plants","Suivi à venir");
            }
            Block(left,y+457,836,1,A(milk,.18f));
            Kicker(world.loft?"Tablette murale  /  Studio 12":"Tablette murale  /  Appartement 12",left,y+482,512,muted);
            if(EscButton("FERMER",x+660,y+469,208))Back();
        }
    }
}
