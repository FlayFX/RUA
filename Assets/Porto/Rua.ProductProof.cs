using UnityEngine;
using System.Collections;

namespace Porto
{
    public sealed partial class Rua
    {
        // D110. Lire le résultat de la caméra uniquement dans le lecteur d’essai.
        void CheckProductPixels(RenderTexture frame,int columns,int rows,int count)
        {
            Confirm(frame && frame.IsCreated(),"Vitrine · texture disponible");
            var previous=RenderTexture.active;
            int side=frame.width/columns;
            var read=new Texture2D(frame.width,frame.height,TextureFormat.RGBA32,false);
            try
            {
                RenderTexture.active=frame;
                read.ReadPixels(new Rect(0,0,frame.width,frame.height),0,0,false);
                var pixels=read.GetPixels32();
                for(int i=0;i<count;i++)
                {
                    int first=i%columns*side+i/columns*side*frame.width;
                    int area=0,minX=side,maxX=-1,minY=side,maxY=-1;
                    for(int y=0;y<side;y++)
                    for(int x=0;x<side;x++)
                    {
                        var pixel=pixels[first+y*frame.width+x];
                        if(pixel.a<64)continue;
                        area++;
                        minX=Mathf.Min(minX,x);maxX=Mathf.Max(maxX,x);
                        minY=Mathf.Min(minY,y);maxY=Mathf.Max(maxY,y);
                    }
                    Confirm(area>side*side/100 && minX>1 && minY>1 && maxX<side-2 && maxY<side-2 &&
                        Mathf.Max(maxX-minX,maxY-minY)>side*.52f,
                        $"Vitrine · case {i} · {area} pixels, ({minX},{minY})–({maxX},{maxY})");
                }
            }
            finally
            {
                RenderTexture.active=previous;
                Destroy(read);
            }
        }

        void CheckProductAtlas()
        {
            int count=ProductCount+(world.DrumTrial?1:0);
            var source=scenery.GetComponentInChildren<RoomAssets>();
            for(int i=0;i<count;i++)
            {
                var model=productModels[i];
                var expected=i==World.Names.Length?source.loose:source.items[i];
                Confirm(expected && model && model.sharedMesh==expected &&
                    model.GetComponent<MeshRenderer>().sharedMaterial==source.surface,
                    "Vitrine · maillage et matière du monde "+i);
            }
            CheckProductPixels(productAtlas,ProductColumns,ProductRows,count);
        }

        IEnumerator InspectProduct(int kind)
        {
            // Glisser sur la grande vue, sans acheter ni toucher aux images du panier.
            int index=kind-shopIndex*World.DecorStart;
            yield return Tap(X-640+186+156*index+40,Y-360+345+90);
            Confirm(shopFeature==kind && basket[kind]==1,"Vitrine · ajout au panier "+kind);
            var original=productModels[kind].transform.localRotation;
            foreach(var action in new[]{EventType.MouseDown,EventType.MouseDrag,EventType.MouseUp})
            {
                float px=action==EventType.MouseDown?240:346;
                pointerPos=new Vector2(X-640+px,Y-360+192)*unit;
                pointer=new Event{type=action,button=0,clickCount=1};
                for(int wait=0;pointer!=null&&wait<10;wait++)yield return null;
                Confirm(pointer==null,"Vitrine · geste "+action);
            }
            yield return null;yield return null;
            Confirm(!turning && turnedKind==kind && renderedKind==kind && basket[kind]==1 &&
                Quaternion.Angle(original,productModels[kind].transform.localRotation)>140,
                "Vitrine · rotation 3D, panier intact "+kind);
            yield return Shot("objet-tour-"+kind);
            CheckProductPixels(turntable,1,1,1);
            Confirm(!productStudio.activeSelf,"Vitrine · caméra au repos");
            productAtlas.Release();
            for(int i=0;i<4;i++)yield return null;
            CheckProductAtlas();
            CheckProductPixels(turntable,1,1,1);
            Confirm(!productStudio.activeSelf && renderedKind==kind,"Vitrine · reprise après perte de texture");
            Debug.Log("RUA_INSPECT_OK "+kind);
        }

        void CheckHeldFrame(int kind)
        {
            var hand=myHand.mesh;
            Confirm(hand && hand.sharedMesh==productModels[kind].sharedMesh && myHand.body.enabled &&
                hand.transform.parent==avatar.RightWrist && (myHand.body.renderingLayerMask&Rooms.InteriorLightMask)==0,
                "Vitrine · objet en main identique au catalogue "+kind);
            var b=hand.sharedMesh.bounds;
            var matrix=hand.transform.localToWorldMatrix;
            var lo=Vector3.one*999;var hi=-lo;
            for(int j=0;j<8;j++)
            {
                var corner=V((j&1)==0?b.min.x:b.max.x,(j&2)==0?b.min.y:b.max.y,(j&4)==0?b.min.z:b.max.z);
                var screen=cam.WorldToViewportPoint(matrix.MultiplyPoint3x4(corner));
                lo=Vector3.Min(lo,screen);
                hi=Vector3.Max(hi,screen);
            }
            Debug.Log($"RUA_MESH_BOUNDS {kind} vue {myHand.view} à {cam.fieldOfView}° {lo:F3}–{hi:F3}");
            Confirm(lo.x>0 && lo.y>0 && lo.z>cam.nearClipPlane && hi.x<1 && hi.y<1,
                "Vitrine · modèle entier à l’écran "+kind);
        }

        IEnumerator ProductProof()
        {
            Back();notice=0;pitch=0;screenView=0;
            Warp(Station.Park,193);
            var initialFov=fov;
            me.cash=800;
            Confirm(world.Checkout(me,0,"1,1,1,1,1,0,0,0,0,0",false)==null &&
                world.Checkout(me,1,"0,0,0,0,0,1,1,1,1,1",false)==null && world.Valid(),
                "Vitrine · dix articles et le vrac en poche");
            Confirm(!Act("shop",World.GreenShop),"Les Serres · ouverture à distance refusée");
            Warp(NurseryTill+V(0,.045f,1.3f),180);pitch=15;
            yield return null;
            FindFocus();
            Confirm(focus=="nursery" && SafePoint(me.pos),"Les Serres · approche du comptoir");
            Use();
            yield return null;
            Confirm(page==Page.Shop && shopIndex==World.GreenShop && !Act("buy",1),"Les Serres · catalogue séparé");
            notice=0;
            int funds=me.cash;
            for(int k=World.GreenStart;k<World.Names.Length;k++)
            {
                if(k==World.GreenStart || k==World.GreenStart+3)yield return InspectProduct(k);
                else ChangeBasketItem(k,1);
                funds-=World.Cost[k];
            }
            yield return Shot("serres-panier");
            PayBasket();
            Confirm(me.cash==funds && world.items.Count==World.Names.Length && world.Valid(),"Les Serres · cinq achats au prix affiché");
            Back();notice=0;pitch=0;
            Warp(Station.Park,193);
            int checkedCount=0;
            for(int i=0;i<world.Capacity-1;i++)
            {
                var item=HandItem(me,i);
                if(item!=looseHand && item.slot!=i)continue;
                int kind=item==looseHand?World.Names.Length:item.kind;
                var displaced=world.At(identity,8);
                if(i>=9)Confirm(world.Move(me,displaced,world.Capacity-1)==null && world.Move(me,item,8)==null,"Vitrine · échange de case");
                selection=i<9?i:8;
                foreach(float angle in new[]{MinFov,MaxFov})
                {
                    fov=angle;
                    yield return null;yield return null;
                    CheckHeldFrame(kind);
                    if(kind==2||kind==3||kind>=World.GreenStart)yield return Shot("objet-main-"+kind+"-"+(int)angle);
                }
                if(i>=9)Confirm(world.Move(me,item,i)==null && world.Move(me,displaced,8)==null,"Vitrine · rendre la case");
                checkedCount++;
            }
            Confirm(checkedCount==World.Names.Length+1 && world.Valid(),"Vitrine · quinze articles et le vrac");
            fov=MinFov;selection=5;
            Confirm(world.At(identity,selection).kind==2,"Vitrine · chaise en main");
            screenView=1;
            yield return null;yield return null;
            CheckHeldFrame(2);
            var grip=myHand.mesh.transform;
            var angleBefore=grip.localRotation;var anchor=grip.localPosition;
            screenView=2;
            yield return null;yield return null;
            CheckHeldFrame(2);
            Confirm(myHand.view==2 && grip.localPosition==anchor && Quaternion.Angle(grip.localRotation,angleBefore)<.1f,
                "Vitrine · même prise de dos et de face");
            // Simuler un obstacle à 1,15 m du joueur sur le seul profil de test.
            var wall=new GameObject("Essai de cadrage").AddComponent<BoxCollider>();
            wall.transform.position=player.position+player.forward*1.2f+Vector3.up*1.35f;
            wall.transform.rotation=player.rotation;
            wall.size=V(2,2,.1f);
            Physics.SyncTransforms();
            yield return null;yield return null;
            CheckHeldFrame(2);
            Confirm(myHand.view==0 && screenView==2,"Vitrine · caméra rapprochée devant le mur");
            wall.enabled=false;Destroy(wall.gameObject);
            yield return null;yield return null;
            Confirm(myHand.view==2,"Vitrine · retour en vue de face après le mur");
            screenView=0;fov=initialFov;
            yield return null;yield return null;
            var before=productModels[2];
            RebuildDistrict();
            for(int n=0;n<5;n++)yield return null;
            Confirm(productModels[2]!=before && heldSource==scenery,"Vitrine · nouveau décor");
            CheckProductAtlas();
            CheckHeldFrame(2);
            var arch=world.items.Find(i=>i.kind==World.Arch);
            var pot=world.items.Find(i=>i.kind==World.GreenStart);
            int potId=pot.id;
            Confirm(Act("move",arch.id,pot.slot) && pot.kind==World.GreenStart+2 &&
                !world.items.Contains(arch) && world.Valid(),"Voûte · assemblage dans le sac");
            world.unlocked=true;
            Warp(Station.Stand,90);
            var point=Station.At(-3,Station.Height,-11);
            Confirm(world.Place(me,pot,point,0,0)==null && world.Valid(),"Voûte · ensemble posé");
            RefreshMap();
            int saved=slot;
            QuitWorld();
            Confirm(JsonUtility.FromJson<World>(System.IO.File.ReadAllText(storage.FileAt(saved))).version==3,
                "Sauvegarde avec articles des Serres protégée des anciennes versions");
            Begin(saved);
            yield return null;
            var restored=world.items.Find(i=>i.id==potId);
            Confirm(restored!=null && restored.kind==World.GreenStart+2 && restored.slot==Furnishing.Placed &&
                decor[potId].GetComponent<MeshFilter>().sharedMesh==productModels[restored.kind].sharedMesh &&
                me.cash==funds && world.Valid(),"Voûte · ensemble rechargé dans le studio");
            Warp(point+V(0,.03f,2.4f),180);pitch=15;notice=0;
            yield return null;
            yield return Shot("serres-studio");
            Debug.Log("RUA_SERRES_ACHAT_OK");
            Debug.Log("RUA_PRODUCTS_OK");
        }
    }
}
