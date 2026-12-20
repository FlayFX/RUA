using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        Citizen model;
        int fitting;
        Vector3 proportions=Vector3.one;
        float fittingYaw;
        bool rotatingModel;

        bool ByWardrobe(Member m) => Home(m.pos)&&m.pos.z< -10.65f&&Distance(m.pos,Rooms.Wardrobe)<1.34f;
        void TryOn()
        {
            fitting=me.look;fittingYaw=-12;
            // View restores the other players when leaving the fitting room.
            foreach(var guest in guests.Values)if(guest)guest.gameObject.SetActive(false);
            To(Page.Style);
        }
        void ClearFitting()
        {
            rotatingModel=false;
            if(model){model.gameObject.SetActive(false);Destroy(model.gameObject);model=null;}
        }
        void RefreshAvatar()
        {
            if(avatar&&lastLook==me.look)return;
            if(avatar){avatar.gameObject.SetActive(false);Destroy(avatar.gameObject);}
            avatar=Citizen.Create(player,me.look);lastLook=me.look;
            proportions=avatar.transform.localScale;
        }
        void FittingView()
        {
            avatar.Pose(0,false);
            sun.transform.rotation=Quaternion.Euler(32,151,0);
            sun.intensity=1.58f;
            if(!model||model.Look!=fitting)
            {
                if(model){model.gameObject.SetActive(false);Destroy(model.gameObject);}
                model=Citizen.Create(map,fitting);
            }
            // The aisle between the table and the furnishing zone stays free.
            // Align the model with the rotation controls at 250 UI pixels per metre.
            const float distance=2.52f, pixelsPerMetre=250;
            float halfHeight=Mathf.Max(360,640/cam.aspect);
            Vector3 spot=V(-6.15f,0,-9.78f);
            cam.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(halfHeight/(distance*pixelsPerMetre));
            cam.transform.SetPositionAndRotation(spot+V(-190/pixelsPerMetre,.75f,distance),Quaternion.Euler(0,180,0));
            model.transform.SetPositionAndRotation(spot,Quaternion.Euler(0,fittingYaw,0));
            model.Pose(0,false);
        }

        bool WardrobeArrow(float x,float y,float size,int direction)
        {
            bool clicked=Button("",x,y,size,size);
            float cx=x+size*.5f+direction*2.5f,cy=y+size*.5f;
            Tilt(direction<0?45:-135,new Vector2(cx,cy),()=>{
                Block(cx-1,cy-8,2,9,milk);
                Block(cx-1,cy-1,9,2,milk);
            });
            return clicked;
        }

        void StylePanel()
        {
            float x=width-464, a=x+20;
            Block(x,24,440,484,pane,6);
            Kicker("APPARTEMENT · 12",a,44,350,muted);
            Text("Mon vestiaire",a,60,350,26,20,milk,2);
            if(CloseButton(a+368,44)){Back();return;}
            for(int i=0;i<Wardrobe.Categories.Length;i++)
            {
                float t=102+i*56;
                int n=Wardrobe.Count(i), index=Wardrobe.Index(fitting,i);
                Block(a,t,400,50,A(milk,.05f),6);
                Kicker(Wardrobe.Categories[i].ToUpperInvariant(),a+12,t+7,248,muted);
                Text(Wardrobe.Label(fitting,i),a+12,t+22,248,20,15,milk,1);
                if(WardrobeArrow(a+268,t+9,32,-1))fitting=Wardrobe.Cycle(fitting,i,-1);
                Mid((index+1)+" / "+n,a+300,t+9,60,32,13,muted,0);
                if(WardrobeArrow(a+360,t+9,32,1))fitting=Wardrobe.Cycle(fitting,i,1);
            }
            if(Button("Réinitialiser",a,448,108,40,false,14))fitting=me.look;
            if(Button("Porter cette tenue",a+116,448,284,40,true,14,!Waiting("look")))
            {
                if(Act("look",fitting)&&!party.Visiting){To(Page.None);Notice("Tenue enregistrée");}
            }

            float left=X-340, row=Y+230;
            Block(left,row,40,40,pane,6);
            Block(left+46,row,208,40,A(dark,.84f),6);
            Block(left+260,row,40,40,pane,6);
            if(WardrobeArrow(left,row,40,-1))fittingYaw-=45;
            if(WardrobeArrow(left+260,row,40,1))fittingYaw+=45;
            Mid("Fais glisser pour tourner",left+46,row,208,40,13,muted,0);
            var e=Event.current;
            if(e.type==EventType.MouseDown && e.button==0 && R(left,row-520,300,500).Contains(e.mousePosition))
            {
                rotatingModel=true;e.Use();
            }
            if(rotatingModel&&e.type==EventType.MouseDrag){fittingYaw-=e.delta.x*.75f;e.Use();}
            if(e.rawType==EventType.MouseUp)rotatingModel=false;
        }
    }
}
