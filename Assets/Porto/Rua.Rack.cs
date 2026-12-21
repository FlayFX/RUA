using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        int rackId,rackRevision;
        bool movingRack;
        readonly RaycastHit[] rackRay=new RaycastHit[20];
        readonly List<Renderer> originals=new List<Renderer>(9);

        bool PartOfRack(int id,GameObject hit)
        {
            foreach(var i in world.items)
                if((i.id==id || i.support==id) && decor.TryGetValue(i.id,out var go) && go==hit)return true;
            return false;
        }

        // L’aperçu est local. Le meuble réel reste en place et les collisions restent actives.
        void BeginRackMove(Furnishing rack)
        {
            movingRack=true;rackRevision=rack.change;turn=rack.yaw;
            foreach(var i in world.items)
            {
                if(i.id!=rack.id && i.support!=rack.id)continue;
                if(decor.TryGetValue(i.id,out var go))
                {
                    var renderer=go.GetComponent<Renderer>();
                    originals.Add(renderer);renderer.enabled=false;
                }
                if(i.support!=rack.id)continue;
                var replica=Rooms.Furniture(i.kind,ghost.transform);
                replica.GetComponent<Collider>().enabled=false;
                replica.transform.localPosition=Quaternion.Euler(0,-rack.yaw,0)*(i.pos-rack.pos);
                replica.transform.localRotation=Quaternion.identity;
            }
        }
        void EndRackMove()
        {
            foreach(var r in originals)if(r)r.enabled=true;
            originals.Clear();movingRack=false;
        }

        Vector3 InteractionPoint(Furnishing item)
        {
            if(item.slot==Furnishing.Delivery)return ParcelPoint;
            return item.support==0?item.pos:world.items.Find(x=>x.id==item.support)?.pos??item.pos;
        }

        Furnishing OpenRack => world.items.Find(i=>i.id==rackId && i.kind==0 && i.slot==Furnishing.Placed);
        bool CanBrowseRack()
        {
            var rack=OpenRack;
            return rack!=null && Home(player.position) && Distance(player.position,rack.pos)<=3.2f &&
                CanSeePlacement(player.position,crouched,rack.pos,0,0,rack.id);
        }
        void RackPanel()
        {
            var rack=OpenRack;
            if(rack==null){Back();return;}
            Bag();
            if(page!=Page.Rack)return;
            bool edit=me.Allows(Member.Furniture);
            var crate=moving==0?null:Picked??world.items.Find(i=>i.holder==identity&&i.kind==1&&i.slot>=0);
            if(crate!=null&&crate.kind!=1)crate=null;
            int count=0;
            float x=X+198,y=Y-284;
            Block(x,y,382,568,A(Color.black,.42f),6);x+=18;
            Text("Étagère",x,y+11,225,35,22,milk,2);
            Text("Appartement 12",x,y+43,220,23,13,muted);
            var rotation=Quaternion.Euler(0,rack.yaw,0);
            for(int j=0;j<8;j++)
            {
                int level=3-j/2;
                float left=x+178*(j%2),top=y+85+76*(j/2);
                var spot=rack.pos+rotation*V(j%2==0?-.31f:.31f,.18f+.52f*level,0);
                var box=world.items.Find(i=>i.support==rack.id && (i.pos-spot).sqrMagnitude<.003f);
                bool filled=box!=null;
                if(filled)count++;
                bool can=edit&&(filled||crate!=null)&&!Waiting("place")&&!Waiting("take");
                var rect=R(left,top,168,67);
                bool hot=can&&rect.Contains(Event.current.mousePosition);
                Block(left,top,168,67,smoked,4);
                if(hot)Border(left,top,168,67,milk,4,1.5f);
                if(filled)ItemIcon(1,left+13,top+19,29);
                else Mid("+",left+9,top,33,67,23,can?milk:edge);
                Text(filled?"Caisse":"Place libre",left+52,top+11,111,24,15,filled?milk:muted,1);
                Text(!edit?"Lecture seule":filled?"Retirer":crate!=null?"Déposer":"—",left+52,top+35,110,20,13,can?milk:edge);
                if(can&&Hit(rect,filled?box.id:-crate.id))
                {
                    if(filled)Act("take",box.id);
                    else if(Act("place",crate.id,rack.id,point:spot,angle:rack.yaw))moving=-1;
                    return;
                }
            }
            Right(count+" / 8",x+218,y+10,128,32,18,milk,2);
            Right((count*World.Cost[1])+" $",x+218,y+42,128,23,15,muted);
            Text(count==0?"Vide  ·  Tu peux reprendre le meuble.":"Les caisses suivent le meuble.",x,y+400,346,29,14,milk,1);
            Text("Une caisse par emplacement.",x,y+430,346,24,13,muted);
            Block(x,y+466,346,1,A(milk,.15f));
            if(Button("Reprendre",x,y+503,168,43,false,15,edit&&count==0)
                &&Act("take",rack.id))To(Page.None);
            if(Button("Déplacer",x+178,y+503,168,43,true,15,edit))StartPlace(rack);
        }
    }
}
