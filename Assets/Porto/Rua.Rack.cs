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
            bool edit=me.Allows(Member.Furniture);
            var crate=world.items.Find(i=>i.holder==identity&&i.kind==1&&i.slot>=0);
            int count=0;
            float x=width-484,y=24;
            Block(x,y,460,485,pane,6);x+=20;
            Kicker("Appartement · 12",x,y+19,300,muted);
            Text("Étagère",x,y+36,270,27,20,milk,2);
            if(CloseButton(x+388,y+20)){Back();return;}
            var rotation=Quaternion.Euler(0,rack.yaw,0);
            for(int j=0;j<8;j++)
            {
                int level=3-j/2;
                float left=x+213*(j%2),top=y+92+60*(j/2);
                var spot=rack.pos+rotation*V(j%2==0?-.31f:.31f,.18f+.52f*level,0);
                var box=world.items.Find(i=>i.support==rack.id && (i.pos-spot).sqrMagnitude<.003f);
                bool filled=box!=null;
                if(filled)count++;
                bool can=edit&&(filled||crate!=null)&&!Waiting("place")&&!Waiting("take");
                var rect=R(left,top,207,54);
                bool hot=can&&rect.Contains(Event.current.mousePosition);
                Block(left,top,207,54,hot?A(milk,.16f):sheet,6);
                if(can)Border(left,top,207,54,hot?milk:edge);
                if(filled)ItemIcon(1,left+13,top+15,24);
                else Mid("+",left+9,top,32,54,21,can?mint:edge);
                Text(filled?"Caisse":"Place libre",left+49,top+7,149,20,14,filled?milk:muted,1);
                Text(!edit?"Lecture seule":filled?"Mettre dans le sac":crate!=null?"Ranger une caisse":"Aucune caisse en sac",
                    left+49,top+28,154,17,12,can?muted:edge);
                if(can&&Hit(rect,filled?box.id:-crate.id))
                {
                    if(filled)Act("take",box.id);
                    else Act("place",crate.id,rack.id,point:spot,angle:rack.yaw);
                    return;
                }
            }
            Right(count+" / 8",x+264,y+35,104,27,15,mint,1);
            Text(count==0?"Tu peux remettre cette étagère dans ton sac.":"Les caisses restent sur l’étagère quand tu la déplaces.",x,y+338,420,28,13,muted);
            if(Button("Reprendre l’étagère",x,y+376,207,40,false,14,edit&&count==0)
                &&Act("take",rack.id))To(Page.None);
            if(Button("Déplacer",x+213,y+376,207,40,true,14,edit))StartPlace(rack);
            if(EscButton("Fermer",x,y+425,420))Back();
        }
    }
}
