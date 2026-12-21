using UnityEngine;
using UnityEngine.UI;
using Label=UnityEngine.UI.Text;

namespace Porto
{
    public sealed partial class Rua
    {
        RectTransform promptRoot;
        Image promptSurface, promptKey, promptExtra;
        Label promptText, promptLetter, promptSecond;

        T TagElement<T>(string caption) where T:Graphic
        {
            var elem=new GameObject(caption,typeof(RectTransform)).AddComponent<T>();
            elem.rectTransform.SetParent(promptRoot,false);
            elem.raycastTarget=false;
            if(elem is Label text)
            {
                text.font=bold;
                text.fontSize=34;
                text.horizontalOverflow=HorizontalWrapMode.Overflow;
                text.verticalOverflow=VerticalWrapMode.Overflow;
                text.alignment=TextAnchor.MiddleCenter;
            }
            return elem;
        }
        void CreateTag()
        {
            var canvas=new GameObject("Action · dans le décor",typeof(RectTransform)).AddComponent<Canvas>();
            promptRoot=(RectTransform)canvas.transform;
            promptRoot.SetParent(map,false);
            canvas.renderMode=RenderMode.WorldSpace;
            canvas.worldCamera=cam;
            promptRoot.sizeDelta=new Vector2(800,144);
            promptSurface=TagElement<Image>("Action");
            promptKey=TagElement<Image>("Touche");
            promptExtra=TagElement<Image>("Alternative");
            promptLetter=TagElement<Label>("Raccourci");
            promptText=TagElement<Label>("Intitulé");
            promptSecond=TagElement<Label>("Autre action");
            promptSurface.color=A(Color.black,.83f);
            promptKey.color=milk;
            promptExtra.color=A(Color.black,.72f);
            promptLetter.color=dark;
            promptLetter.text="E";
            promptText.color=promptSecond.color=milk;
            promptSecond.fontSize=29;
        }
        static void FrameTag(Graphic graphic,float x,float y,float width,float height)
        {
            graphic.rectTransform.anchoredPosition=new Vector2(x,y);
            graphic.rectTransform.sizeDelta=new Vector2(width,height);
        }
        // Le point d’attache ne dépend pas de la position du pointeur.
        // Le test de profondeur du Canvas laisse les murs et les passants masquer l’action.
        void UpdateTag()
        {
            if(!InWorld || clean || ghost || string.IsNullOrEmpty(tip))
            {
                if(promptRoot && promptRoot.gameObject.activeSelf)promptRoot.gameObject.SetActive(false);
                return;
            }
            if(!promptRoot)CreateTag();
            Vector3 eye=cam.transform.position;
            Vector3 anchor=focus switch {
                "open"=>DoorPoint+(world.loft?V(-.22f,1.4f,0):V(0,1.4f,.22f)),
                "tablet"=>Station.Tablet+V(.045f,.29f,0),
                "desk"=>Rooms.Table+V(0,.52f,0),
                "shop"=>Rooms.Vendor+V(0,1.32f,-.42f),
                "villa"=>Rooftop.Door(Rooftop.AtStreet(player.position)?1:2)+V(0,crouched?1.14f:1.55f,.65f),
                "street"=>Rooftop.Vestibule(world.InVilla(player.position))+V(0,crouched?1.1f:1.50f,-.97f),
                "roof"=>Rooftop.Service+V(0,crouched?1.1f:1.50f,.92f),
                "downstairs"=>Rooftop.Exit+V(0,crouched?1.11f:1.51f,-1.14f),
                "drum"=>Rooms.DrumBase+V(0,.69f,.08f),
                "nursery"=>NurseryTill+V(0,1.28f,.08f),
                "delivery"=>ParcelPoint+V(0,.68f,0),
                "style"=>Rooms.Wardrobe+(world.loft?V(0,0,.44f):V(.2f,0,0)),
                "bed"=>Rooms.Bed+V(0,.53f,.48f),
                "deco"=>Street.DecorVendor+V(0,1.35f,-.48f),
                _ when closedVenue!=0=>guideLots[closedVenue].Front+V(0,1.4f,(guideLots[closedVenue].yaw==180?-1:1)*(Street.GateClosed(closedVenue)?-.19f:.96f)),
                _=>Distance(player.position,Street.DecorFront)<2.3f?Street.DecorFront+V(0,1.38f,-.22f):
                    AtCounter(player.position,1)?Street.DecorVendor+V(0,1.35f,-.48f):V(6,1.38f,5.76f)
            };
            var face=Vector3.zero;
            if((focus=="rack"||focus=="take") && aimed!=null)
            {
                var size=World.Size[aimed.kind];
                var rot=Quaternion.Euler(0,aimed.yaw,0);
                var p=Quaternion.Inverse(rot)*(eye-aimed.pos);
                bool front=Mathf.Abs(p.z)*size.x>=Mathf.Abs(p.x)*size.z;
                face=rot*(front?Vector3.forward*Mathf.Sign(p.z):Vector3.right*Mathf.Sign(p.x));
                anchor=aimed.pos+Vector3.up*(aimed.kind==0?1.21f:Mathf.Min(1.32f,size.y+.12f))
                    +face*(.09f+(front?size.z:size.x)*.5f);
            }
            Vector3 ray=anchor-eye;
            float distance=ray.magnitude;
            bool visible=distance>.16f&&Vector3.Dot(cam.transform.forward,ray)>0;
            if(promptRoot.gameObject.activeSelf!=visible)promptRoot.gameObject.SetActive(visible);
            if(!visible)return;
            Vector3 facing=face==Vector3.zero?ray:Vector3.Slerp(ray.normalized,-face,.32f);
            promptRoot.SetPositionAndRotation(anchor,Quaternion.LookRotation(facing,Vector3.up));
            float scale=.00191f*Mathf.Sqrt(distance*.54f)*Mathf.Tan(cam.fieldOfView*.5f*Mathf.Deg2Rad)/.727f;
            promptRoot.localScale=Vector3.one*Mathf.Clamp(scale,.00062f,.0048f);

            string extra=focus=="rack"?"R   Déplacer":focus=="desk"?(Self.seated?"T   Se lever":"T   S’asseoir"):"";
            bool canUse=focus!="";
            if(promptText.text==tip && promptSecond.text==extra && promptKey.enabled==canUse)return;
            promptText.text=tip;
            promptSecond.text=extra;
            promptKey.enabled=promptLetter.enabled=canUse;
            promptSecond.enabled=promptExtra.enabled=extra.Length>0;
            float textSpan=promptText.preferredWidth+38;
            float offset=canUse?33:0;
            FrameTag(promptSurface,offset,0,textSpan,62);
            FrameTag(promptText,offset,0,textSpan,62);
            FrameTag(promptKey,-textSpan*.5f,0,60,62);
            FrameTag(promptLetter,-textSpan*.5f,0,60,62);
            float secondSpan=promptSecond.preferredWidth+40;
            FrameTag(promptExtra,0,-64,secondSpan,51);
            FrameTag(promptSecond,0,-64,secondSpan,51);
        }
    }
}
