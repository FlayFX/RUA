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
        // Indices are part of the save format. The first five are also available for the base.
        static readonly Color[] emblemInks={
            C(0xf5c346),C(0x4ac48b),C(0xef736b),C(0x6fa8f7),C(0xf4f2e6),C(0x15161a),C(0xf18abf)
        };
        static Color Ink(int n) => emblemInks[n];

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
                case 1: Tilt(45,new Vector2(x,y),()=>Block(x-h*.72f,y-h*.72f,h*1.44f,h*1.44f,color,size*.09f));break;
                case 2: Block(x-h,y-h,size,size,color,size*.14f);break;
                case 3:
                    Block(x-h*.9f,y-h*.9f,size*.9f,size*.9f,color,size*.245f);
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
                float left=x+k*38;
                var rect=R(left,y,30,30);
                Block(left,y,30,30,Ink(k),2);
                if(rect.Contains(Event.current.mousePosition))Border(left,y,30,30,milk,2);
                if(k==chosen)Border(left-4,y-4,38,38,amber,3,2);
                if(Hit(rect)){chosen=k;Sound(0);}
            }
        }

        void EmblemPreview(float x,float y)
        {
            const float diameter=128;
            float cx=x+111,cy=y+111;
            Block(x,y,222,222,sheet,2);
            if(layer>=0)
            {
                var e=Event.current;
                Vector2 p=e.mousePosition;
                var d=design[layer];
                if(e.type==EventType.MouseDown && e.button==0 && R(x,y,222,222).Contains(p))
                {
                    dragging=true;
                    grab=p-new Vector2(cx+d.x*diameter/100,cy+d.y*diameter/100);
                    e.Use();
                }
                if(dragging && e.type==EventType.MouseDrag)
                {
                    d.x=Mathf.Clamp(Mathf.RoundToInt((p.x-grab.x-cx)*100/diameter),-35,35);
                    d.y=Mathf.Clamp(Mathf.RoundToInt((p.y-grab.y-cy)*100/diameter),-35,35);
                    design[layer]=d;e.Use();
                }
                if(e.rawType==EventType.MouseUp)dragging=false;
            }
            Brand(cx,cy,diameter,badge,tone,design);
            Text(layer<0?"Aperçu de l’emblème":"Glisse la forme pour la déplacer.",x,y+228,222,18,12,muted);
        }

        void LayerSettings(float x,Decal d)
        {
            Text("Taille",x,386,70,20,14,milk,1);
            d.scale=Mathf.RoundToInt(Slider(x+70,386,205,d.scale,8,60));
            if(Button("−15°",x+286,382,44,30,false,12))d.rotation=(d.rotation+345)%360;
            if(Button("+15°",x+336,382,44,30,false,12))d.rotation=(d.rotation+15)%360;
            Text("Opacité",x,417,70,20,14,milk,1);
            d.fade=100-Mathf.RoundToInt(Slider(x+70,417,205,100-d.fade,10,100));
            Right((100-d.fade)+" %",x+282,417,98,20,14,milk);

            if(Button("Reculer",x,450,90,34,false,13,layer>0))
            {
                design[layer]=design[layer-1];layer--;
            }
            if(Button("Avancer",x+96,450,90,34,false,13,layer<design.Count-1))
            {
                design[layer]=design[layer+1];layer++;
            }
            if(Button("Centrer",x+193,450,90,34,false,13))d.x=d.y=0;
            if(DangerButton("Supprimer",x+290,450,90,34))
            {
                design.RemoveAt(layer);
                layer=Math.Min(layer,design.Count-1);
            }
            else design[layer]=d;
        }

        void EditorPanel()
        {
            Block(24,24,660,538,pane,3);
            Kicker("ENTREPRISE · IDENTITÉ",44,43,568,amber);
            Text(creating?"Créer ton organisation":"Modifier l’identité",44,58,568,32,24,milk,2);
            if(CloseButton(632,44)){Back();return;}
            Kicker("NOM DE L’ORGANISATION",44,103,620,muted);
            orgDraft=Field(orgDraft,44,122,620,24);
            bool named=!string.IsNullOrWhiteSpace(orgDraft);
            if(!named)Right("Un nom est requis",364,101,300,18,13,coral);
            EmblemPreview(44,181);

            const float a=284;
            Kicker("CALQUES · "+design.Count+" SUR 8",a,180,380,muted);
            if(Button("Fond",a,200,57,32,layer<0,13))layer=-1;
            // Leave room for the disabled '+' when all eight layers are present.
            float step=design.Count==8?35:38;
            for(int i=0;i<design.Count;i++)
                if(Button((i+1).ToString(),a+63+i*step,200,32,32,layer==i,13))layer=i;
            if(Button("+",a+348,200,32,32,false,20,design.Count<8))
            {
                design.Add(new Decal{shape=1,tint=5,scale=44}); layer=design.Count-1;Sound(3);
            }
            bool baseLayer=layer<0;
            var activeLayer=baseLayer?default:design[layer];
            Kicker(baseLayer?"FORME DU FOND":"FORME DU CALQUE",a,245,380,muted);
            for(int i=0;i<(baseLayer?4:6);i++)
            {
                float x1=a+i*46;
                bool selected=i==(baseLayer?badge:activeLayer.shape);
                if(Button("",x1,265,40,40,selected))
                {
                    if(baseLayer)badge=i;else activeLayer.shape=i;
                }
                SimpleShape(x1+20,285,16,i,selected?dark:milk);
            }
            Kicker("COULEUR",a,318,380,muted);
            if(baseLayer)
            {
                Swatches(a,338,ref tone,5);
                if(design.Count==0)
                {
                    Text("Ajoute un calque avec + pour dessiner ton emblème.",a,386,380,20,13,milk,1);
                    Text("Tu peux aussi garder le motif du quartier.",a,412,380,20,13,muted);
                }
                else Text("Sélectionne un calque pour le modifier.",a,386,380,20,13,muted);
            }
            else
            {
                Swatches(a,338,ref activeLayer.tint,7);
                LayerSettings(a,activeLayer);
            }
            Block(44,493,620,1,A(milk,.15f));
            if(EscButton("Annuler",44,502,144))Back();
            if(Button("Confirmer",196,502,468,40,true,14,named&&!Waiting("org")))
                if(Act("org",badge,tone,creating?0:1,orgDraft,decals:design)&&!party.Visiting)To(creating?Page.Desk:ManagementPage);
        }
    }
}
