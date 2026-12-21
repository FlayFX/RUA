using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        int drumAmount, drumShown;
        bool drumSubmitHeld;
        static readonly Color drumGold=C(0xf4c578),drumPaper=C(0xf5f1e7);

        void BeginDrum()
        {
            drumShown=DrumUnits;
            drumAmount=Mathf.Min(8,DrumUnits/10);
            drumSubmitHeld=false;
        }

        static string DrumWeight(int units) =>
            units/10+(units%10==0?"":","+units%10)+" g";

        bool DrumKeys(int max)
        {
            var e=Event.current;
            bool enter=e.keyCode==KeyCode.Return||e.keyCode==KeyCode.KeypadEnter;
            if(e.type==EventType.KeyUp&&(enter||e.keyCode==KeyCode.Space))drumSubmitHeld=false;
            if(e.type!=EventType.KeyDown)return false;
            if(enter||e.keyCode==KeyCode.Space)
            {
                // Espace active le bouton ciblé via Hit. Entrée valide la quantité.
                bool repeat=drumSubmitHeld;
                drumSubmitHeld=true;
                if(enter||repeat)e.Use();
                return enter&&!repeat&&GUIUtility.hotControl==0;
            }
            switch(e.keyCode)
            {
                case KeyCode.LeftArrow:case KeyCode.DownArrow:drumAmount--;break;
                case KeyCode.RightArrow:case KeyCode.UpArrow:drumAmount++;break;
                case KeyCode.Home:drumAmount=1;break;
                case KeyCode.End:drumAmount=max;break;
                default:return false;
            }
            GUIUtility.keyboardControl=0;
            e.Use();
            return false;
        }

        bool DrumButton(Rect r,string label,bool enabled,bool submit=false)
        {
            var e=Event.current;
            bool hover=enabled&&r.Contains(e.mousePosition);
            var fill=submit&&enabled?(hover?drumGold:drumPaper):A(milk,hover?.13f:.05f);
            Block(r.x,r.y,r.width,r.height,fill,2);
            Border(r.x,r.y,r.width,r.height,hover?drumPaper:A(milk,enabled?.32f:.12f),2);
            Mid(label,r.x,r.y,r.width,r.height,r.width==44?24:18,!enabled?edge:submit?dark:drumPaper,2);
            if(!enabled)
            {
                // Garder les identifiants des autres contrôles stables pendant un glissement.
                int inert=GUIUtility.GetControlID(FocusType.Keyboard,r);
                if(GUIUtility.hotControl==inert && e.type==EventType.MouseUp){GUIUtility.hotControl=0;e.Use();}
                return false;
            }
            if(submit&&hover&&e.type==EventType.MouseDown&&e.clickCount>1)e.Use();
            // Un changement de stock entre l’appui et le relâchement peut réduire la sélection.
            if(!Hit(r,submit?drumAmount+DrumUnits*16:0))return false;
            Sound(0);
            return true;
        }

        void DrumSlider(float x,float y,int max)
        {
            const float span=182;
            var bounds=R(x-10,y-22,span+20,44);
            var e=Event.current;
            int id=GUIUtility.GetControlID(FocusType.Keyboard,bounds);
            bool hover=max>1&&bounds.Contains(e.mousePosition);
            if(hover&&e.type==EventType.MouseDown&&e.button==0)
            {
                GUIUtility.hotControl=GUIUtility.keyboardControl=id;
            }
            if(GUIUtility.hotControl==id&&e.isMouse)
            {
                if(max>1)drumAmount=Mathf.RoundToInt(Mathf.Lerp(1,max,(e.mousePosition.x-x)/span));
                if(e.type==EventType.MouseUp)GUIUtility.hotControl=0;
                e.Use();
            }
            float offset=max==1?span:span*Mathf.InverseLerp(1,max,drumAmount);
            Block(x,y-2,span,4,A(milk,.25f),2);
            if(max==0)return;
            Block(x,y-2,offset,4,drumGold,2);
            Dot(x+offset,y,hover||GUIUtility.hotControl==id?10:8,drumGold);
        }

        void DrumPanel()
        {
            int units=DrumUnits,max=units/10;
            bool enter=DrumKeys(max);
            drumAmount=max==0?0:Mathf.Clamp(drumAmount,1,max);
            float x=width-474,y=Y-218;
            const float w=408;
            Block(x-26,y,460,398,C(0x101214),3);
            Text("BASSINE · VARIÉTÉ T2",x,y+17,306,22,14,muted,2);
            Text("Réserve en vrac",x,y+39,340,34,27,drumPaper,2);
            if(CloseButton(x+376,y+21)){Back();return;}
            Block(x,y+84,w,1,A(milk,.18f));

            Text("Dans le fût",x,y+96,210,29,18,drumPaper,2);
            Right(DrumWeight(units),x+212,y+96,196,29,19,drumPaper,2);
            Text("Retrait",x,y+136,210,30,18,drumPaper,2);
            Right(drumAmount+" g",x+212,y+136,196,30,23,drumGold,2);
            if(DrumButton(R(x,y+180,44,44),"-",drumAmount>1))drumAmount--;
            DrumSlider(x+64,y+202,max);
            if(DrumButton(R(x+266,y+180,44,44),"+",drumAmount<max))drumAmount++;
            if(DrumButton(R(x+326,y+180,82,44),"Max",drumAmount<max))drumAmount=max;

            Text("Restera dans le fût",x,y+235,222,26,18,drumPaper,2);
            Right(DrumWeight(units-10*drumAmount),x+222,y+235,186,26,18,drumPaper,2);
            Text("Sur toi",x,y+262,212,23,16,muted,2);
            Right(LooseGrams+" g",x+212,y+262,196,23,16,muted,2);

            string reason=units==0?"Le fût est vide.":max==0?"Moins de 1 g. Le reste est conservé.":DrumBlock;
            bool ready=string.IsNullOrEmpty(reason);
            bool click=DrumButton(R(x,y+296,w,46),max>0?"Retirer "+drumAmount+" g":"Retrait indisponible",ready,true);
            Mid(ready?"Flèches  -/+    Entrée  Retirer    Échap  Fermer":reason,
                x,y+352,w,25,14,ready?muted:drumGold,2);
            // Entrée ne valide jamais un nombre réduit par la dernière trame réseau
            // tant que le joueur n’a pas vu le nouveau solde.
            if(Event.current.type==EventType.Repaint)drumShown=units;
            if(ready&&(click||enter))
            {
                if(units!=drumShown)Notice("Stock modifié. Vérifie la quantité.",true);
                else Withdraw(drumAmount);
            }
        }
    }
}
