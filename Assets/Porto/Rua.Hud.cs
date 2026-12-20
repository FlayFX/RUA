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
        int CurrentStep()
        {
            for(int i=0;i<FirstSteps.Length;i++)
                if(!StepDone(i)&&(i!=4||me.cash>0))return i;
            return -1;
        }
        string TaskName()
        {
            int current=CurrentStep();
            if(current<0)return world.deposited?"Quartier exploré":"Dépôt facultatif";
            if(current==2&&!world.ShopOpen)return "Acheter un meuble dès 7 h";
            if(current==3&&Delivered!=null)return "Retirer le colis au n° 12";
            return FirstSteps[current];
        }
        void Objectives()
        {
            int done=0,current=CurrentStep(),rows=1;
            for(int i=0;i<FirstSteps.Length;i++)
            {
                if(StepDone(i))done++;
                else if(i>current&&current>=0&&!ghost&&rows<3)rows++;
            }
            float x=width-314;
            Block(x,24,290,68+(rows-1)*24.5f,A(dark,.84f),6);
            Kicker("PREMIERS PAS",x+16,37,174,muted);
            Right(done+"  /  "+FirstSteps.Length,x+194,37,80,14,11,muted,1);
            if(current>=0)Block(x+16,65,8,8,mint);
            else if(done==FirstSteps.Length)
            {
                Tilt(45,new Vector2(x+17,69),()=>Block(x+17,68,5,2,mint));
                Tilt(-48,new Vector2(x+20,72),()=>Block(x+20,71,10,2,mint));
            }
            else Border(x+16,65,8,8,edge,0);
            Text(TaskName(),x+34,58,242,22,15,milk,1);
            int line=1;
            for(int i=current+1;i<FirstSteps.Length&&line<rows;i++)
            {
                if(StepDone(i))continue;
                float cy=95+(line++-1)*24;
                Border(x+16,cy-4,8,8,edge,0);
                Text(FirstSteps[i],x+34,cy-10,242,20,13,muted);
            }
        }
        void Mark(string name,Vector3 where,Color color)
        {
            float dist=Distance(player.position,where);
            if(dist<2.5f)return;
            Vector3 v=cam.WorldToScreenPoint(where);
            string label=name+"   "+Mathf.CeilToInt(dist)+" m";
            float w=Mathf.Ceil(TextWidth(label,13,1))+24;
            float x=v.x/unit,y=height-v.y/unit;
            if(v.z<=0){x=x>X?0:width;y=Y;}
            x=Mathf.Clamp(x,24+w*.5f,width-24-w*.5f);
            y=Mathf.Clamp(y,166,height-178);
            if(Mathf.Abs(x-X)<w*.5f+12&&Mathf.Abs(y-Y)<38)y=Y-46;
            Block(x-w*.5f,y-15,w,30,A(dark,.84f),6);
            Mid(label,x-w*.5f,y-15,w,30,13,color);
            Tilt(45,new Vector2(x,y+21),()=>Block(x-3,y+18,6,6,color));
        }
        void Hud()
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(ghost)PlacementHud();
            else if(markers||destination!=0)
            {
                if(!Home(player.position)&&!Shop(player.position))
                {
                    if(destination==0||destination==1)Mark("N° 12",DoorPoint+Vector3.up*2.84f,milk);
                    if(destination==0||destination==2)Mark("F-Market",V(6,3,6),mint);
                    if(destination==3 || destination==0&&Distance(player.position,Street.DecorVendor)<18f)
                        Mark("Décorative",Street.DecorVendor+V(0,2.8f,-1),C(0xffabd3));
                }
                if(Home(player.position)&&focus=="")
                {
                    if(world.org==""||world.arranged&&!world.deposited&&me.cash>0)
                        Mark("Affaires",Rooms.Table+Vector3.up*.61f,milk);
                    if(Delivered!=null)Mark("Livraison",ParcelPoint+Vector3.up,mint);
                }
            }
            string time=world.Clock,day="Jour "+world.day;
            float timeWidth=Mathf.Max(72,Mathf.Ceil(TextWidth(time,24,2)));
            float w=Mathf.Max(147,timeWidth+38+Mathf.Ceil(TextWidth(day,13)));
            Block(24,24,w,50,A(dark,.84f),6);
            Text(time,38,33,timeWidth+4,32,24,milk,2);
            Text(day,48+timeWidth,42,w-timeWidth-34,20,13,muted);
            Objectives();
            Dot(X,Y,5,A(dark,.72f));Dot(X,Y,3,milk);
            if(!ghost)InteractionHud();
            QuickBar();
        }
        void InteractionHud()
        {
            if(tip=="")
            {
                var selected=world.At(identity,selection);
                if(selected==null||!Home(player.position)||!me.Allows(Member.Furniture))return;
                string label="Placer · "+World.Names[selected.kind];
                float w=Mathf.Ceil(TextWidth(label,13,1))+80;
                Block(X-w*.5f,height-136,w,40,A(dark,.84f),6);
                Keycap("Clic G",X-w*.5f+8,height-128,50,true);
                Text(label,X-w*.5f+66,height-136,w-74,40,13,milk,1);
                return;
            }
            bool action=focus!="";
            float panel=Mathf.Ceil(TextWidth(tip,15,1))+(action?58:28);
            float x=X-panel*.5f;
            Block(x,Y+32,panel,42,A(dark,.84f),6);
            if(action)
            {
                Block(x+8,Y+40,26,26,milk,4);
                Mid("E",x+8,Y+40,26,26,13,dark,1);
            }
            Text(tip,x+(action?44:14),Y+32,panel-(action?52:22),42,15,milk,1);
            if(focus!="rack"&&focus!="desk")return;
            string second=focus=="rack"?"Déplacer":Self.seated?"Se lever":"S’asseoir";
            float sub=Mathf.Ceil(TextWidth(second,12))+44;
            x=X-sub*.5f;
            Block(x,Y+80,sub,30,A(dark,.72f),6);
            Border(x+6,Y+85,20,20,edge,4);
            Mid(focus=="rack"?"R":"T",x+6,Y+85,20,20,11,muted,1);
            Text(second,x+34,Y+80,sub-40,30,12,muted);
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
            Color color=legal?mint:coral;
            float w=Mathf.Ceil(TextWidth(placeTip,12,2))+20;
            float x=X-w*.5f,y=height-168;
            if(PreviewFrame(out var frame))
            {
                Block(frame.x,frame.y,frame.width,frame.height,A(color,.1f),6);
                Border(frame.x,frame.y,frame.width,frame.height,color,6,2);
                x=Mathf.Clamp(frame.x,24,width-w-24);
                y=Mathf.Clamp(frame.y-32,unwritten&&!party.Visiting?139:100,height-168);
                if(x<X+7&&x+w>X-7&&y<Y+7&&y+26>Y-7)y=Y-40;
            }
            Block(x,y,w,26,color,4);
            Mid(placeTip,x,y,w,26,12,dark,2);

            x=X-225;y=height-136;
            Block(x,y,450,40,A(dark,.84f),6);
            Keycap("Clic G",x+8,y+8,50,true);
            Text("Poser",x+66,y,51,40,13,milk,1);
            Keycap("R",x+120,y+8,24);
            Text("Tourner",x+152,y,63,40,13,muted);
            Keycap("G",x+218,y+8,24);
            Text(snap?"Grille · oui":"Grille · non",x+251,y,78,40,13,muted);
            Keycap("Clic D",x+330,y+8,50);
            Text("Annuler",x+388,y,60,40,13,muted);
        }
        void QuickBar()
        {
            float y=height-80;
            for(int i=0;i<9;i++)Slot(i,X-276+i*62,y,56,false);
            float x=X+290;
            string cash=me.cash+" $";
            float w=Mathf.Max(96,Mathf.Ceil(TextWidth(cash,20,2))+28);
            Block(x,y,w,56,A(dark,.84f),6);
            Kicker("EN POCHE",x+14,y+8,w-20,muted);
            Text(cash,x+14,y+22,w-22,26,20,mint,2);

            y=height-55;
            Block(24,y,193,31,A(dark,.72f),6);
            Text("Tab",36,y,25,31,12,milk,2);Text("Sac",61,y,32,31,12,muted);
            Text("M",96,y,14,31,12,milk,2);Text("Mobile",111,y,49,31,12,muted);
            Text("F1",163,y,18,31,12,milk,2);Text("Aide",181,y,35,31,12,muted);
            if(active.Count>1)
            {
                Block(width-152,y,128,31,A(dark,.72f),6);
                Mid(active.Count+" / 4 en local",width-152,y,128,31,12,milk);
            }
        }
        void Slot(int index,float x,float y,float sz,bool bag)
        {
            var item=world.At(identity,index);
            var rect=R(x,y,sz,sz);
            bool hover=bag&&rect.Contains(Event.current.mousePosition);
            bool chosen=bag?item!=null&&moving==item.id:
                ghost?item!=null&&item.id==placing:index==selection;
            Block(x,y,sz,sz,bag?sheet:A(dark,chosen?.84f:.72f),6);
            if(chosen||hover)Border(x,y,sz,sz,chosen?milk:edge,6,chosen?2:1);
            if(item!=null)
            {
                float side=sz*24/56;
                if(item.slot==index)
                {
                    ItemIcon(item.kind,x+(sz-side)*.5f,y+(sz-side)*.5f,side);
                    if(item.Width==2)Right("1/2",x+2,y+sz-17,sz-7,15,10,milk);
                }
                else Mid("2/2",x,y,sz,sz,12,muted);
            }
            if(index<9)Text((index+1).ToString(),x+6,y+3,18,14,10,chosen?milk:muted,chosen?1:0);
            if(bag&&Hit(rect))
            {
                if(moving>=0)
                {
                    if(item!=null&&moving==item.id) moving=-1;
                    else if(Act("move",moving,index)) moving=-1;
                }
                else if(item!=null){moving=item.id;selection=Mathf.Min(index,8);}
            }
        }
        void ItemIcon(int type,float x,float y,float s)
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
