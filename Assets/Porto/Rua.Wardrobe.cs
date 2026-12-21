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
            if(avatar)avatar.gameObject.SetActive(true);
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
            avatar.gameObject.SetActive(false);
            sun.transform.rotation=Quaternion.Euler(32,151,0);
            sun.intensity=1.58f;
            if(!model||model.Look!=fitting)
            {
                if(model){model.gameObject.SetActive(false);Destroy(model.gameObject);}
                model=Citizen.Create(map,fitting);
            }
            // The aisle between the table and the furnishing zone stays free.
            // Align the model with the rotation controls at 250 UI pixels per metre.
            float distance=world.loft?1.88f:2.52f;
            const float pixelsPerMetre=250;
            float halfHeight=Mathf.Max(360,640/cam.aspect);
            Vector3 spot=world.loft ? Station.At(-7.31f,4.2f,-12.15f) : V(-6.15f,0,-9.78f);
            cam.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(halfHeight/(distance*pixelsPerMetre));
            var look=Quaternion.Euler(0,180,0);
            cam.transform.SetPositionAndRotation(spot+V(-190/pixelsPerMetre,.75f,distance),look);
            model.transform.SetPositionAndRotation(spot,Quaternion.Euler(0,fittingYaw,0));
            model.Pose(0,false);
        }

        // Même repère dans les deux aperçus 3D. Il suit les flèches, sans ajouter de contrôle.
        void PreviewRow(float x,float y,float w,float h,float prevX,float nextX,float arrowY,bool changed)
        {
            Block(x,y+h+2,w,1,A(milk,.15f));
            var mouse=Event.current.mousePosition;
            if(R(prevX,arrowY,32,32).Contains(mouse)||R(nextX,arrowY,32,32).Contains(mouse))
                Block(x,y,w,h,sheet,2);
            if(changed)Tilt(15,new Vector2(x+2,y+h*.5f),()=>Block(x,y+h*.5f-9,4,18,amber));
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
            Block(x,24,440,484,pane,3);
            Kicker("APPARTEMENT · 12",a,43,350,amber);
            Text("Mon vestiaire",a,58,350,32,24,milk,2);
            if(CloseButton(a+368,44)){Back();return;}
            for(int i=0;i<Wardrobe.Categories.Length;i++)
            {
                float t=102+i*56;
                int n=Wardrobe.Count(i), index=Wardrobe.Index(fitting,i);
                bool changed=index!=Wardrobe.Index(me.look,i);
                PreviewRow(a,t,400,50,a+268,a+360,t+9,changed);
                Kicker(Wardrobe.Categories[i],a+12,t+6,248,muted);
                Text(Wardrobe.Label(fitting,i),a+12,t+21,248,22,16,changed?amber:milk,1);
                if(WardrobeArrow(a+268,t+9,32,-1))fitting=Wardrobe.Cycle(fitting,i,-1);
                Mid((index+1)+" / "+n,a+300,t+9,60,32,13,milk);
                if(WardrobeArrow(a+360,t+9,32,1))fitting=Wardrobe.Cycle(fitting,i,1);
            }
            if(Button("Réinitialiser",a,448,108,40,false,14))fitting=me.look;
            if(Button("Porter cette tenue",a+116,448,284,40,true,14,!Waiting("look")))
            {
                if(Act("look",fitting)&&!party.Visiting){To(Page.None);Notice("Tenue enregistrée");}
            }

            float left=X-340, row=Y+230;
            Block(left,row,40,40,pane,2);
            Block(left+46,row,208,40,pane,2);
            Block(left+260,row,40,40,pane,2);
            if(WardrobeArrow(left,row,40,-1))fittingYaw-=45;
            if(WardrobeArrow(left+260,row,40,1))fittingYaw+=45;
            Mid("Fais glisser pour tourner",left+46,row,208,40,13,milk);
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
