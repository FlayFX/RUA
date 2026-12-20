using UnityEngine;
using System;

namespace Porto
{
    public sealed partial class Rua
    {
        Citizen model;
        GameObject podium;
        Material podiumMaterial;
        int fitting;
        Vector3 proportions=Vector3.one;
        float fittingYaw;
        bool rotatingModel;

        bool ByWardrobe(Member m) => Home(m.pos)&&m.pos.z< -10.65f&&Distance(m.pos,Rooms.Wardrobe)<1.34f;
        void TryOn()
        {
            fitting=me.look;fittingYaw=-12;
            To(Page.Style);
        }
        void ClearFitting()
        {
            rotatingModel=false;
            if(model){model.gameObject.SetActive(false);Destroy(model.gameObject);model=null;}
            if(podium)podium.SetActive(false);
            cam.clearFlags=CameraClearFlags.Skybox;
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
            if(!podium)
            {
                podium=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                podium.name="Cabine";
                podium.GetComponent<Collider>().enabled=false;
                podiumMaterial=new Material(Resources.Load<Material>("Solid"));
                podiumMaterial.color=C(0x3e8a7c);
                podium.GetComponent<Renderer>().sharedMaterial=podiumMaterial;
                podium.transform.localScale=V(1.72f,.075f,1.72f);
            }
            podium.SetActive(true);
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=C(0x102a30);
            cam.fieldOfView=44;
            float scale=Mathf.Max(1f,1440f/810f/cam.aspect);
            Vector3 origin=V(0,120,0);
            cam.transform.SetPositionAndRotation(origin+V(0,.92f,3.52f*scale),Quaternion.Euler(0,180,0));
            model.transform.SetPositionAndRotation(origin+V(1.01f,0,0),Quaternion.Euler(0,fittingYaw,0));
            podium.transform.position=model.transform.position-Vector3.up*.076f;
            model.Pose(0,false);
        }
        void StylePanel()
        {
            float x=X+5,y=Y-352,mx=X-288;
            Block(mx-150,Y+297,300,51,A(dark,.9f),20);
            Block(x,y,620,704,pane,22);
            float a=x+36;
            Text("APPARTEMENT   /   12",a,y+22,430,32,14,yellow,1);
            Text("Mon vestiaire",a,y+52,450,54,35,milk,2);
            if(Button("×",x+539,y+30,44,44,false,25))Back();
            for(int i=0;i<Wardrobe.Categories.Length;i++)
            {
                float t=y+122+i*77;
                int n=Wardrobe.Count(i), index=Wardrobe.Index(fitting,i);
                Block(a,t,548,68,dark,10);
                Text(Wardrobe.Categories[i].ToUpperInvariant(),a+17,t+4,239,27,13,muted,1);
                Text(Wardrobe.Label(fitting,i),a+17,t+25,280,37,19,milk,1);
                if(Button("‹",a+310,t+10,54,48,false,30))fitting=Wardrobe.Cycle(fitting,i,-1);
                Mid((index+1)+" / "+n,a+368,t+9,111,49,17,yellow);
                if(Button("›",a+480,t+10,54,48,false,30))fitting=Wardrobe.Cycle(fitting,i,1);
            }
            if(Button("Réinitialiser",a,y+606,202,61))fitting=me.look;
            if(Button("Porter cette tenue",a+214,y+606,334,61,true,18,!Waiting("look")))
            {
                if(Act("look",fitting)&&!party.Visiting){To(Page.None);Notice("Tenue enregistrée");}
            }
            if(Button("‹",mx-215,Y+296,57,51,false,27))fittingYaw-=45;
            if(Button("›",mx+158,Y+296,57,51,false,27))fittingYaw+=45;
            Mid("Fais glisser pour tourner",mx-156,Y+297,312,49,17,milk);
            if(Event.current.type==EventType.MouseDown&&R(mx-263,Y-350,530,630).Contains(Event.current.mousePosition))rotatingModel=true;
            if(rotatingModel&&Event.current.type==EventType.MouseDrag)fittingYaw-=Event.current.delta.x*.75f;
            if(Event.current.rawType==EventType.MouseUp)rotatingModel=false;
        }
    }
}
