using System;
using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    [Serializable]
    public struct Decal
    {
        public int shape, tint, x, y, scale, rotation, fade;
        public bool Valid => shape>=0 && shape<6 && tint>=0 && tint<7 && x>=-35 && x<=35 &&
            y>=-35 && y<=35 && fade>=0 && fade<=90 && scale>=8 && scale<=60 && rotation>=0 && rotation<360;
        public static bool ValidSet(List<Decal> layers)
        {
            if(layers==null)return true;
            if(layers.Count>8)return false;
            foreach(var layer in layers)if(!layer.Valid)return false;
            return true;
        }
    }

    public sealed partial class Rua
    {
        readonly List<Decal> design=new List<Decal>();
        int layer;
        bool dragging;
        Vector2 grab;
        static Color Ink(int n) => n==5?dark:n==6?C(0xf48fc1):palette[n];

        void StartDesign()
        {
            design.Clear();
            if(world.decals!=null)design.AddRange(world.decals);
            layer=-1; dragging=false;
        }

        static void SimpleShape(float x,float y,float size,int shape,Color color)
        {
            float h=size*.5f;
            switch(shape)
            {
                case 0: Dot(x,y,h,color);break;
                case 1: Tilt(45,new Vector2(x,y),()=>Block(x-h*.72f,y-h*.72f,h*1.44f,h*1.44f,color,size*.055f));break;
                case 2: Block(x-h,y-h,size,size,color,size*.14f);break;
                case 3:
                    for(int i=0;i<6;i++)Tilt(30*i,new Vector2(x,y),()=>Block(x-h,y-size*.108f,size,size*.216f,color,size*.04f));
                    break;
                case 4: Block(x-h,y-size*.13f,size,size*.26f,color,size*.125f);break;
                case 5:
                    Block(x-h,y-size*.15f,size,size*.3f,color,.06f*size);
                    Block(x-size*.15f,y-h,size*.3f,size,color,.06f*size);break;
            }
        }
        void Brand(float x,float y,float size,int shape,int tint,List<Decal> layers)
        {
            if(layers==null||layers.Count==0){Emblem(x,y,size,shape,Ink(tint));return;}
            SimpleShape(x,y,size,shape,Ink(tint));
            foreach(var d in layers)
            {
                var pivot=new Vector2(x+size*d.x*.01f,y+size*d.y*.01f);
                Tilt(d.rotation,pivot,()=>SimpleShape(pivot.x,pivot.y,d.scale*size*.01f,d.shape,A(Ink(d.tint),1-d.fade*.01f)));
            }
        }
        void Swatches(float x,float y,ref int chosen,int count)
        {
            for(int k=0;k<count;k++)
            {
                float cx=x+19+k*49;
                if(k==chosen)Dot(cx,y,21,milk);
                Dot(cx,y,18,dark);Dot(cx,y,15,Ink(k));
                if(k==5)Dot(cx,y,15,C(0x09171a));
                if(Hit(R(cx-21,y-21,42,42)))chosen=k;
            }
        }
        void EditorPanel()
        {
            Panel("ENTREPRISE   /   IDENTITÉ",creating?"Créer ton organisation":"Modifier l’identité",974,738);
            float x=X-445, y=Y-261;
            FieldLabel("NOM DE L’ORGANISATION",x,y-5);
            orgDraft=Field(orgDraft,x,y+28,890,24);
            float top=y+101;
            Block(x,top,375,395,dark,15);
            float cx=x+187,cy=top+180;
            const float diameter=224;
            if(layer>=0)
            {
                Vector2 p=Event.current.mousePosition;
                var d=design[layer];
                if(Event.current.type==EventType.MouseDown && R(x,top,375,345).Contains(p))
                {
                    dragging=true;
                    grab=p-new Vector2(cx+d.x*diameter/100,cy+d.y*diameter/100);
                    Event.current.Use();
                }
                if(dragging && Event.current.type==EventType.MouseDrag)
                {
                    d.x=Mathf.Clamp(Mathf.RoundToInt((p.x-grab.x-cx)*100/diameter),-35,35);
                    d.y=Mathf.Clamp(Mathf.RoundToInt((p.y-grab.y-cy)*100/diameter),-35,35);
                    design[layer]=d;Event.current.Use();
                }
                if(Event.current.rawType==EventType.MouseUp)dragging=false;
            }
            Brand(cx,cy,diameter,badge,tone,design);
            Mid(layer<0?"Aperçu de l’emblème":"Glisse la forme pour la déplacer",x,top+337,375,44,16,muted);
            float a=x+406;
            FieldLabel("CALQUES   /   "+design.Count+" SUR 8",a,top-2);
            if(Button("Fond",a,top+31,73,40,layer<0,15)) layer=-1;
            for(int i=0;i<design.Count;i++)if(Button((i+1).ToString(),a+80+i*43,top+31,38,40,layer==i,16))layer=i;
            if(Button("+",a+431,top+31,52,40,true,23,design.Count<8))
            {
                design.Add(new Decal{shape=1,tint=5,scale=44}); layer=design.Count-1;Sound(3);
            }
            bool baseLayer=layer<0;
            var activeLayer=baseLayer?default:design[layer];
            FieldLabel(baseLayer?"FORME DU FOND":"FORME DU CALQUE",a,top+84);
            for(int i=0;i<(baseLayer?4:6);i++)
            {
                float x1=a+i*81;
                bool selected=i==(baseLayer?badge:activeLayer.shape);
                if(Button("",x1,top+117,73,54,selected))
                {
                    if(baseLayer)badge=i;else activeLayer.shape=i;
                }
                SimpleShape(x1+36,top+144,32,i,selected?dark:milk);
            }
            FieldLabel("COULEUR",a,top+180);
            if(baseLayer)Swatches(a,top+234,ref tone,5);else Swatches(a,top+234,ref activeLayer.tint,7);
            if(baseLayer)
            {
                Text("Ajoute un calque avec + pour dessiner ton emblème.",a,top+282,490,42,17,milk,1);
                Text("Tu peux aussi garder le motif du quartier.",a,top+322,490,36,17,muted);
            }
            else
            {
                Text("Taille",a,top+266,75,36,16,milk,1);
                activeLayer.scale=Mathf.RoundToInt(GUI.HorizontalSlider(R(a+85,top+279,163,23),activeLayer.scale,8,60));
                if(Button("− 15°",a+276,top+263,98,40,false,16))activeLayer.rotation=(activeLayer.rotation+345)%360;
                if(Button("+ 15°",a+384,top+263,98,40,false,16))activeLayer.rotation=(activeLayer.rotation+15)%360;
                Text("Opacité",a,top+309,100,32,16,milk,1);
                activeLayer.fade=100-Mathf.RoundToInt(GUI.HorizontalSlider(R(a+86,top+321,289,24),100-activeLayer.fade,10,100));
                Right((100-activeLayer.fade)+" %",a+375,top+309,102,32,16,yellow);
                design[layer]=activeLayer;
                if(Button("Reculer",a,top+352,109,43,false,15,layer>0))
                {
                    design[layer]=design[layer-1];design[--layer]=activeLayer;
                }
                if(Button("Avancer",a+117,top+352,109,43,false,15,layer<design.Count-1))
                {
                    design[layer]=design[layer+1];design[++layer]=activeLayer;
                }
                if(Button("Centrer",a+234,top+352,109,43,false,15))
                {
                    activeLayer.x=activeLayer.y=0;design[layer]=activeLayer;
                }
                if(Button("Supprimer",a+351,top+352,131,43,false,15))
                {
                    design.RemoveAt(layer);
                    layer=Math.Min(layer,design.Count-1);
                }
            }
            if(Button("Annuler",x,y+529,208,56))Back();
            if(Button("Confirmer",x+230,y+529,660,56,true,19,!string.IsNullOrWhiteSpace(orgDraft)&&!Waiting("org")))
                if(Act("org",badge,tone,creating?0:1,orgDraft,decals:design)&&!party.Visiting)To(Page.Desk);
        }
    }
}
