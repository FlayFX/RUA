using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        static readonly string[] itemHelp={
            "Range jusqu’à huit caisses sur quatre niveaux.",
            "Pose-la au sol ou range-la sur une étagère.",
            "Une assise pour meubler le logement.",
            "Une lumière chaude pour la pièce.",
            "Prévois deux cases libres côte à côte.",
            "Un peu de verdure pour le logement.",
            "Un trait de lumière pour les murs sombres.",
            "Une enceinte pour la pièce libre.",
            "Une pièce décorative à poser au sol.",
            "Un coin arcade dans l’appartement."
        };
        Furnishing Picked => moving<0?null:world.items.Find(i=>i.id==moving&&i.slot>=0&&i.holder==identity);
        static readonly Color smoked=C(0x171719,.68f);

        // Les deux rangées interactives sont les poches puis le sac. Le matériel
        // de combat reste une réservation graphique tant qu'il n'y a rien à équiper.
        Vector2 BagCell(int index)
        {
            float x=X-(page==Page.Rack?558:338)+(EquipmentRail?(uiStyle==1?106:-106):0);
            int row=index<9?world.Capacity/9-1:index/9-1;
            float y=Y+(EquipmentRail?-54:8)+(row-(world.Capacity/9-2)*.5f)*79;
            return new Vector2(x+index%9*76,y);
        }
        static void GearIcon(float cx,float cy,int kind,Color c)
        {
            if(Event.current.type!=EventType.Repaint)return;
            void Stroke(float x,float y,float a,float b,float t=1.6f)
            {
                float w=a-x,h=b-y;
                Tilt(Mathf.Atan2(h,w)*Mathf.Rad2Deg,new Vector2(cx+x,cy+y),()=>
                    Block(cx+x-.45f,cy+y-t/2,Mathf.Sqrt(w*w+h*h)+.9f,t,c,t*.5f));
            }
            if(kind==0)
            {
                for(int k=-1;k<=1;k+=2)
                {
                    Stroke(0,-11,5*k,-15);Stroke(5*k,-15,6*k,-20);
                    Stroke(6*k,-20,14*k,-18);Stroke(14*k,-18,14*k,-9);
                    Stroke(14*k,-9,18*k,-4);Stroke(18*k,-4,16*k,18);
                    Stroke(16*k,18,0,20);Stroke(10*k,4,10*k,13);
                }
                Block(cx-10,cy-6,20,5,c,1);
                Stroke(-16,3,16,3);Stroke(-16,13,16,13);Stroke(0,4,0,12);
            }
            else if(kind==1)
            {
                Stroke(-32,0,-22,-4,5);Stroke(-32,-2,-32,6,3);
                Border(cx-20,cy-8,41,10,c,1,2);
                Stroke(21,-4,33,-4,2);Stroke(-12,-11,3,-11,2);
                Stroke(-16,3,-19,12,5);Stroke(3,3,7,12,7);
                Stroke(-10,7,-4,7);Stroke(-4,7,-2,3);
                for(int i=0;i<4;i++)Stroke(7+i*3,-5,7+i*3,-2,1);
            }
            else
            {
                Border(cx-21,cy-11,43,9,c,1,2);
                Stroke(-16,-1,-20,15,3);Stroke(-20,15,-9,15,2);Stroke(-9,15,-4,-1,2);
                Stroke(-5,6,3,6);Stroke(3,6,6,-1);Stroke(-1,-1,0,2);
                Stroke(-17,-14,-13,-14,2);Stroke(17,-13,19,-13,2);
                for(int k=0;k<3;k++)Stroke(-16+3*k,-8,-17+3*k,-5,1);
            }
        }
        void GearSpace(float x,float y,float w,int kind)
        {
            Block(x,y,w,74,A(Color.black,.32f),UiRadius);
            if(uiStyle==1)Corners(x,y,w,74,A(amber,.6f));
            else if(uiStyle==2)Block(x,y+72,w,2,A(amber,.54f));
            else if(uiStyle==4)Slant(x+5,y+5,8,13,amber,4);
            else Border(x,y,w,74,A(milk,.14f),UiRadius);
            GearIcon(x+w/2,y+37,kind,A(milk,.45f));
        }

        // Les variantes Acier et Transit groupent l’équipement sur le côté.
        bool EquipmentRail=>page!=Page.Rack && (uiStyle==1||uiStyle==4) && world.loft;

        void Bag()
        {
            if(moving==0?me.looseGrams==0:Picked==null)moving=-1;
            var a=BagCell(9);
            float x=a.x,top=a.y-195, head=a.y-49;
            float end=BagCell(0).y+94;
            if(EquipmentRail)
            {
                float side=uiStyle==1?x-223:x+716;
                float y=head-18;
                Block(x-23,y,722,end-y,A(UiBase,.94f));
                Block(side-12,y,190,end-y,A(UiBase,.94f));
                if(uiStyle==1)
                {
                    Corners(x-23,y,722,end-y,amber,13);
                    Corners(side-12,y,190,end-y,A(amber,.65f));
                }
                else Slant(side+139,y,27,26,amber,11);
                Text("ARMURE",side,head,154,23,15,milk,2);
                GearSpace(side,head+24,166,0);
                Text("ARMES",side,head+105,164,23,15,milk,2);
                GearSpace(side,head+130,80,1);
                GearSpace(side+86,head+130,80,2);
                if(CloseButton(x+645,head-3)){Back();return;}
            }
            else
            {
                bool floating=uiStyle==3;
                if(floating)
                {
                    Block(x-23,top-18,722,141,A(UiBase,.86f),14);
                    Block(x-23,top+132,722,end-top-132,A(UiBase,.9f),14);
                }
                else
                {
                    Block(x-23,top-18,722,end-top+18,A(UiBase,.92f),UiRadius);
                    Block(x,top+126,676,1,A(milk,.16f));
                    if(uiStyle==1)Corners(x-23,top-18,722,end-top+18,amber,15);
                    if(uiStyle==2)Block(x-23,top-18,722,4,amber);
                }
                Text("ARMURE",x,top,230,23,15,milk,2);
                Text("ARMES",x+228,top,260,23,15,milk,2);
                for(int i=0;i<3;i++)GearSpace(x+i*228,top+31,220,i);
                if(CloseButton(x+645,top-8)){Back();return;}
            }
            Text("INVENTAIRE",x,head,190,29,19,amber,2);
            var hover=Picked;
            bool bulk=moving==0;
            for(int i=0;i<world.Capacity;i++)
            {
                var cell=BagCell(i);
                if(!bulk&&hover==null&&R(cell.x,cell.y,68,68).Contains(Event.current.mousePosition))
                {
                    bulk=me.HoldsLoose(i);
                    hover=world.At(identity,i);
                }
                Slot(i,cell.x,cell.y,68,true);
            }
            if(bulk||hover!=null)Right(bulk?"Vrac T2 · "+LooseLabel:World.Names[hover.kind],x+213,head,EquipmentRail?414:463,29,15,milk);
        }
        void PocketInput()
        {
            for(int i=0;i<9;i++)
            {
                if(!Key((KeyCode)((int)KeyCode.Alpha1+i)))continue;
                var item=Picked;
                if((moving==0||item!=null) && !Act("move",moving,i))return;
                moving=-1;selection=i;
                return;
            }
        }
    }
}
