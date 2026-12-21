using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Les mêmes objectifs alimentent le HUD et le mobile, quel que soit l'ordre des actions.
        static readonly string[] FirstSteps={
            "Ouvrir la porte du 12","Créer l’organisation","Acheter un meuble",
            "Aménager la pièce libre","Déposer des espèces","Dormir dans le lit"
        };
        bool StepDone(int index)
        {
            switch(index)
            {
                case 0:return world.unlocked;
                case 1:return world.org!="";
                case 2:return world.bought;
                case 3:return world.arranged;
                case 4:return world.deposited;
                case 5:return world.slept;
                default:return false;
            }
        }
        int CurrentStep(int from=0)
        {
            for(int i=from;i<FirstSteps.Length;i++)
                if(!StepDone(i)&&(i!=4||me.cash>0))return i;
            return -1;
        }

        string StepLabel(int step) => world.loft && step==0 ? "Récupérer le studio 12" :
            world.loft && step==3 ? "Aménager le studio" : FirstSteps[step];

        string TaskName(int step)
        {
            if(world.loft && step==0)
            {
                var p=player.position;
                return Station.AtGate(p)?"Ouvrir le studio 12":Station.Inside(p)?"Ressortir sur la rue":
                    p.z> -6?"Rejoindre la gare":p.z> -14?"Traverser le passage":
                    Mathf.Abs(p.x-Station.Foot.x)<1.6f?"Monter au 12":"Escalier extérieur";
            }
            if(world.loft && step==1 && !Home(player.position))return "Monter au studio 12";
            if(step==0)return "Ouvrir le n° 12";
            if(step==2&&!world.ShopOpen)return "Acheter un meuble dès 7 h";
            if(step==3)return Delivered!=null?"Retirer le colis au n° 12":"Aménager la pièce";
            return StepLabel(step);
        }
        static Color HudLime=>amber;
        static readonly Color HudPaper=C(0xfff6e5);
        void Objectives()
        {
            int current=CurrentStep();
            if(current<0)return;
            float x=MapBounds.x,y=MapBounds.yMax+6;
            var accent=amber;
            string task=TaskName(current);
            float w=Mathf.Ceil(TextWidth(task,12,2))+33;
            Block(x,y,w,25,A(Color.black,.62f),UiRadius);
            Border(x+8,y+7.5f,10,10,accent,0,1.5f);
            Text(task,x+24,y,w-28,25,12,accent,2);
            int next=CurrentStep(current+1);
            if(next<0)return;
            string following=StepLabel(next);
            w=Mathf.Ceil(TextWidth(following,11,1))+29;
            Block(x+12,y+27,w,22,A(Color.black,.57f),UiRadius);
            Border(x+19,y+34,8,8,HudPaper,0);
            Text(following,x+33,y+27,w-25,22,11,HudPaper,1);
        }

        void Hud()
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(ghost)PlacementHud();
            else InteractionHud();
            Minimap();
            Objectives();
            float step=uiStyle switch {1=>54,2=>58,3=>61,4=>56,_=>59};
            float left=X-4*step-25;
            if(uiStyle==1||uiStyle==3)
                Block(left-7,height-77,step*8+64,64,A(UiBase,.58f),UiRadius+2);
            if(uiStyle==4)
                Slant(left-19,height-76,step*8+88,64,A(UiBase,.53f),14);
            for(int i=0;i<9;i++)
                Slot(i,left+i*step,height-70-(uiStyle==2&&i==selection?6:0),50,false);
        }
        void ActionLabel(string key,string label,float x,float y,float width,bool primary)
        {
            if(key!="")
            {
                float size=key.Length==1?20:44;
                Block(x-size-4,y+4,size,20,A(Color.black,.74f));
                Mid(key,x-size-4,y+4,size,20,11,HudPaper,2);
            }
            Block(x,y,width,28,A(Color.black,.65f));
            if(primary)Border(x,y,width,28,HudLime,0,1.5f);
            Mid(label,x,y,width,28,12,HudPaper,1);
        }
        int lastPlaceKind=-1;
        string placeLabel;
        void InteractionHud()
        {
            if(tip=="")
            {
                var selected=world.At(identity,selection);
                if(selected==null||!Home(player.position)||!me.Allows(Member.Furniture))return;
                if(lastPlaceKind!=selected.kind)
                {
                    lastPlaceKind=selected.kind;
                    placeLabel="Placer · "+World.Names[selected.kind];
                }
                float w=Mathf.Ceil(TextWidth(placeLabel,12,1))+24;
                ActionLabel("Clic G",placeLabel,X-(w-48)*.5f,height-128,w,true);
                return;
            }
        }

        // Projeter les huit coins locaux garde le cadre ajusté quand le meuble pivote.
        // En traversant le plan proche, les points derrière la caméra seraient inversés.
        bool PreviewFrame(out Rect frame)
        {
            frame=default;
            Bounds bounds=ghost.GetComponent<Renderer>().localBounds;
            Vector3 a=bounds.min,b=bounds.max;
            Matrix4x4 model=ghost.transform.localToWorldMatrix;
            float left=width,top=height,right=0,bottom=0;
            for(int i=0;i<8;i++)
            {
                Vector3 corner=V((i&1)==0?a.x:b.x,(i&2)==0?a.y:b.y,(i&4)==0?a.z:b.z);
                Vector3 screen=cam.WorldToScreenPoint(model.MultiplyPoint3x4(corner));
                if(screen.z<cam.nearClipPlane)return false;
                float x=screen.x/unit,y=height-screen.y/unit;
                left=Mathf.Min(left,x);right=Mathf.Max(right,x);
                top=Mathf.Min(top,y);bottom=Mathf.Max(bottom,y);
            }
            if(left>=right||top>=bottom)return false;
            frame=Rect.MinMaxRect(Mathf.Max(-8,left-3),Mathf.Max(-8,top-4),
                Mathf.Min(width+8,right+3),Mathf.Min(height+8,bottom+4));
            return true;
        }
        void PlacementHud()
        {
            Color color=legal?HudLime:coral;
            float w=Mathf.Ceil(TextWidth(placeTip,12,2))+20;
            float x=X-w*.5f,y=height-168;
            if(PreviewFrame(out var frame))
            {
                Block(frame.x,frame.y,frame.width,frame.height,A(color,.07f));
                Border(frame.x,frame.y,frame.width,frame.height,color,0,1.5f);
                x=Mathf.Clamp(frame.x,24,width-w-24);
                y=Mathf.Clamp(frame.y-32,unwritten&&!party.Visiting?139:100,height-168);
                if(x<MapBounds.x+234)y=Mathf.Max(y,MapBounds.yMax+61);
                if(x<X+7&&x+w>X-7&&y<Y+7&&y+26>Y-7)y=Y-40;
            }
            Block(x,y,w,26,A(Color.black,.7f));
            Mid(placeTip,x,y,w,26,12,color,2);

            x=X-215;y=height-128;
            ActionLabel("Clic G","Poser",x+48,y,55,true);
            ActionLabel("R","Tourner",x+135,y,66,false);
            ActionLabel("G",snap?"Grille · oui":"Grille · non",x+233,y,80,false);
            ActionLabel("Clic D","Annuler",x+369,y,62,false);
        }
        static readonly string[] SlotKeys={"1","2","3","4","5","6","7","8","9"};
        void Slot(int index,float x,float y,float sz,bool bag)
        {
            var item=world.At(identity,index);
            var rect=R(x,y,sz,sz);
            bool hover=bag&&rect.Contains(Event.current.mousePosition);
            bool chosen=bag?item!=null&&moving==item.id:
                ghost?item!=null&&item.id==placing:index==selection;
            SlotSurface(x,y,sz,bag,chosen,hover,bag&&index==selection,item!=null);
            if(!bag)
            {
                Mid(SlotKeys[index],x+.7f,y+sz-8,sz,19,14,A(Color.black,.78f),2);
                Mid(SlotKeys[index],x,y+sz-9.5f,sz,19,14,chosen?milk:A(milk,.91f),2);
            }
            if(item!=null)
            {
                if(item.slot==index)
                {
                    float side=sz-(bag?8:6);
                    ItemIcon(item.kind,x+(sz-side)*.5f,y+2,side);

                    if(bag && item.Width==2)Right("1/2",x+2,y+sz-15,sz-7,13,10,milk);
                }
                else
                {
                    // La deuxième poche prolonge le meuble sans répéter son icône.
                    if(!bag)Block(x-9,y+sz*.5f-1,9,2,A(HudPaper,.78f));
                    Mid("2/2",x,y,sz,sz,12,chosen?milk:muted);
                }
            }
            if(bag&&index<9)Text(SlotKeys[index],x+6,y+3,18,14,10,chosen?milk:muted,chosen?1:0);
            if(bag&&Hit(rect,item!=null?item.id:-index-1))
            {
                if(moving>=0)
                {
                    if(item!=null&&moving==item.id) moving=-1;
                    else if(Act("move",moving,index)) moving=-1;
                }
                else if(item!=null){moving=item.id;if(index<9)selection=index;}
            }
        }
        // Conserve les silhouettes si le pilote doit recréer l'atlas.
        void OutlineIcon(int type,float x,float y,float s)
        {
            if(Event.current.type!=EventType.Repaint)return;
            float k=s/24;
            Color ink=type==0?C(0xa1c7c2):type==1?C(0xead09c):type==2?C(0xd9ac88):
                type==3?C(0xf5d989):C(0xc7b5a4);
            void Line(float ax,float ay,float bx,float by)
            {
                float dx=bx-ax,dy=by-ay;
                var old=GUI.matrix;
                GUI.matrix=old*Matrix4x4.TRS(V(x+ax*k,y+ay*k,0),
                    Quaternion.Euler(0,0,Mathf.Atan2(dy,dx)*Mathf.Rad2Deg),Vector3.one);
                Block(-k,-k,(Mathf.Sqrt(dx*dx+dy*dy)+2)*k,2*k,ink,k);
                GUI.matrix=old;
            }
            switch(type)
            {
                case 0:
                    Line(5,1.5f,5,22.5f);Line(19,1.5f,19,22.5f);
                    for(int j=5;j<=19;j+=7)Line(5,j,19,j);
                    break;
                case 1:
                    Line(12,1.5f,1.5f,7);Line(12,1.5f,22.5f,7);
                    Line(1.5f,7,12,12.5f);Line(22.5f,7,12,12.5f);
                    Line(1.5f,7,1.5f,17);Line(22.5f,7,22.5f,17);
                    Line(12,12.5f,12,22.5f);
                    Line(1.5f,17,12,22.5f);Line(22.5f,17,12,22.5f);
                    break;
                case 2:
                    Line(5,2,5,22);Line(19,2,19,22);
                    Line(5,3,19,3);Line(5,8,19,8);Line(3,14,21,14);
                    break;
                case 3:
                    Line(7,2,17,2);Line(7,2,4,11);Line(17,2,20,11);
                    Line(4,11,20,11);Line(12,11,12,22);Line(7,22,17,22);
                    break;
                case 5:
                    ink=C(0x73dba1);
                    Line(12,2,12,16);Line(5,6,5,11);Line(5,11,12,11);
                    Line(19,5,19,9);Line(19,9,12,9);Line(6,17,18,17);
                    Line(7,17,9,22);Line(9,22,15,22);Line(15,22,17,17);
                    break;
                case 6:
                    ink=C(0xf992d1);
                    Border(x+10*k,y+k,4*k,19*k,ink,2*k,1.5f*k);Line(6,22,18,22);
                    break;
                case 7:
                    ink=C(0xd2c9fc);
                    Border(x+4*k,y+k,16*k,22*k,ink,2*k,1.6f*k);
                    Dot(x+12*k,y+6*k,2*k,ink);Border(x+7*k,y+10*k,10*k,10*k,ink,5*k,1.6f*k);
                    break;
                case 8:
                    ink=C(0xeac78d);
                    Line(12,1,4,10);Line(12,1,20,10);Line(4,10,12,19);Line(20,10,12,19);
                    Line(12,1,12,19);Line(6,22,18,22);
                    break;
                case 9:
                    ink=C(0x7cdadf);
                    Border(x+4*k,y+k,16*k,22*k,ink,2*k,1.5f*k);
                    Border(x+7*k,y+4*k,10*k,8*k,ink,1*k,1.5f*k);
                    Line(5,17,19,17);Dot(x+9*k,y+15*k,k,ink);Dot(x+15*k,y+15*k,k,ink);
                    break;
                case 4:
                    Border(x+3*k,y+k,18*k,22*k,ink,2*k,2*k);Line(12,2,12,22);
                    Dot(x+9*k,y+12*k,k,ink);Dot(x+15*k,y+12*k,k,ink);
                    break;
            }
        }
    }
}
