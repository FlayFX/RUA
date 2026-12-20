using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        Font medium,bold;
        readonly GUIContent measure=new GUIContent();
        bool keyboardMode;
        int pressedAction;

        void SetType(int size,int weight)
        {
            lettering.font=weight>1?bold:weight>0?medium:regular;
            lettering.fontSize=size;
        }
        float TextWidth(string s,int size,int weight=0)
        {
            SetType(size,weight);measure.text=s;
            return lettering.CalcSize(measure).x;
        }
        void Text(string s,float x,float y,float w,float h,int size,Color color,int weight=0,TextAnchor align=TextAnchor.MiddleLeft)
        {
            if(Event.current.type!=EventType.Repaint || string.IsNullOrEmpty(s))return;
            SetType(size,weight);
            lettering.alignment=align;
            // Une police à chasse fixe élargit certains libellés. Garder les boutons lisibles.
            measure.text=s;
            while(lettering.fontSize>10 && lettering.CalcSize(measure).x>w+1)lettering.fontSize--;
            // Les glyphes IMGUI subissent une conversion linéaire supplémentaire dans le lecteur URP.
            lettering.normal.textColor=QualitySettings.activeColorSpace==ColorSpace.Linear?color.gamma:color;
            measure.text=s;
            GUI.Label(R(x,y,w,h),measure,lettering);
        }
        void Mid(string s,float x,float y,float w,float h,int size,Color c,int weight=1)
            =>Text(s,x,y,w,h,size,c,weight,TextAnchor.MiddleCenter);
        void Right(string s,float x,float y,float w,float h,int size,Color c,int weight=1)
            =>Text(s,x,y,w,h,size,c,weight,TextAnchor.MiddleRight);
        void Kicker(string s,float x,float y,float w,Color color)
        {
            if(Event.current.type!=EventType.Repaint || string.IsNullOrEmpty(s))return;
            float stop=x+w;
            foreach(var letter in s.ToUpperInvariant())
            {
                string glyph=letter.ToString();
                float advance=letter==' '?3.2f:TextWidth(glyph,11,1);
                if(x+advance>stop+.5f)break;
                if(letter!=' ')Text(glyph,x,y,advance+2,14,11,color,1);
                x+=advance+1.4f;
            }
        }
        static void Border(float x,float y,float w,float h,Color c,float radius=6,float thick=1)
        {
            if(Event.current.type!=EventType.Repaint)return;
            GUI.DrawTexture(R(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,thick,radius);
        }
        void Keycap(string key,float x,float y,float w,bool primary=false)
        {
            Block(x,y,w,24,primary?milk:A(milk,.12f),2);
            Mid(key,x,y-.5f,w,24,12,primary?dark:milk,1);
        }

        // Un seul contrôle par interaction, y compris pour les icônes dessinées à la main.
        bool Hit(Rect r,int action=0)
        {
            var e=Event.current;
            if(automated&&e.isMouse)e.mousePosition=pointerPos/unit;
            int id=GUIUtility.GetControlID(FocusType.Keyboard,r);
            bool over=r.Contains(e.mousePosition);
            switch(e.GetTypeForControl(id))
            {
                case EventType.MouseDown:
                    if(!over || e.button!=0)break;
                    GUIUtility.hotControl=id;pressedAction=action;
                    GUIUtility.keyboardControl=id;
                    e.Use();break;
                case EventType.MouseUp:
                    if(GUIUtility.hotControl!=id || e.button!=0)break;
                    GUIUtility.hotControl=0;
                    e.Use();
                    return over&&pressedAction==action;
                case EventType.KeyDown:
                    if(FullMenu || GUIUtility.keyboardControl!=id || (e.keyCode!=KeyCode.Return && e.keyCode!=KeyCode.KeypadEnter && e.keyCode!=KeyCode.Space))break;
                    e.Use();return true;
                case EventType.Repaint:
                    if(GUIUtility.hotControl==id && over)Block(r.x,r.y,r.width,r.height,A(Color.black,.08f),2);
                    if(keyboardMode && GUIUtility.keyboardControl==id)Border(r.x-4,r.y-4,r.width+8,r.height+8,amber,3,2);
                    break;
            }
            return false;
        }
        bool Control(string label,float x,float y,float w,float h,int size,bool main,bool on,bool danger=false)
        {
            var r=R(x,y,w,h);
            bool hot=on&&r.Contains(Event.current.mousePosition);
            Color tone=main?amber:danger?A(coral,hot?.23f:.13f):A(milk,hot?.235f:.11f);
            Block(x,y,w,h,on?tone:A(milk,.045f),1);
            if(!main && !danger)Border(x,y,w,h,A(milk,hot?.63f:on?.23f:.08f),1);
            if(hot&&main)Block(x,y,w,h,A(milk,.16f),3);
            if(hot&&!main)Block(x,y,3,h,danger?coral:amber,1);
            if(!string.IsNullOrEmpty(label))Mid(label,x,y-.5f,w,h,size,!on?edge:main?dark:danger?coral:milk,main?2:1);
            if(!on||!Hit(r))return false;
            Sound(0);return true;
        }
        bool Button(string s,float x,float y,float w,float h,bool main=false,int size=14,bool on=true)
            => Control(s,x,y,w,h,size,main,on);
        bool DangerButton(string label,float x,float y,float w,float h,bool on=true)
            => Control(label,x,y,w,h,14,false,on,true);
        bool CloseButton(float x,float y)
        {
            bool hit=Button("",x,y,32,32);
            var pivot=new Vector2(x+16,y+16);
            Tilt(45,pivot,()=>{Block(x+9,y+15.2f,14,1.6f,milk,1);Block(x+15.2f,y+9,1.6f,14,milk,1);});
            return hit;
        }
        bool EscButton(string label,float x,float y,float w,bool main=false)
        {
            bool hit=Button("",x,y,w,40,main);
            var c=main?dark:milk;
            float l=x+(w-60-TextWidth(label,14,1))*.5f;
            Border(l,y+8,52,24,main?dark:edge,4);
            Mid("Échap",l,y+7,52,24,12,c,1);
            Text(label,l+60,y-.5f,x+w-l-60,40,14,c,1);
            return hit;
        }

        float Slider(float x,float y,float w,float value,float min,float max)
        {
            var e=Event.current;
            var bounds=R(x-4,y-4,w+8,28);
            int id=GUIUtility.GetControlID(FocusType.Keyboard,bounds);
            var position=automated?pointerPos/unit:e.mousePosition;
            bool pressed=e.type==EventType.MouseDown&&bounds.Contains(position)&&e.button==0;
            if(pressed){GUIUtility.hotControl=id;GUIUtility.keyboardControl=id;}
            if(pressed || GUIUtility.hotControl==id&&(e.type==EventType.MouseDrag || e.type==EventType.MouseUp))
            {
                value=Mathf.Lerp(min,max,(position.x-x-8)/(w-16));
                if(e.type==EventType.MouseUp)GUIUtility.hotControl=0;
                e.Use();
            }
            if(!FullMenu&&e.type==EventType.KeyDown&&GUIUtility.keyboardControl==id&&
                (e.keyCode==KeyCode.LeftArrow||e.keyCode==KeyCode.RightArrow))
            {
                value=Mathf.Clamp(value+(e.keyCode==KeyCode.RightArrow?1:-1)*(max-min)*.02f,min,max);
                e.Use();
            }
            float t=Mathf.InverseLerp(min,max,value);
            Block(x,y+8,w,4,A(milk,.22f));
            float offset=8+t*(w-16);
            Block(x,y+8,offset,4,milk);
            Dot(x+offset,y+10,5,amber);
            if(keyboardMode&&GUIUtility.keyboardControl==id)Border(x-3,y-3,w+6,26,milk,5,2);
            return value;
        }

        string Field(string value,float x,float y,float w,int max)
        {
            Block(x,y,w,40,sheet,2);
            string name="Champ "+page;
            GUI.SetNextControlName(name);
            string written=GUI.TextField(R(x+12,y,w-24,40),value,max,entry);
            bool editing=GUI.GetNameOfFocusedControl()==name;
            Block(x,y+38,w,2,editing?amber:A(edge,.44f));
            return written.Replace("<","").Replace(">","").Replace("\n","").Replace("\r","");
        }
    }
}
