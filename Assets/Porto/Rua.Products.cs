using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Porto
{
    public sealed partial class Rua
    {
        const int ProductLayer=29;
        int ProductColumns=>World.DecorStart+(world.DrumTrial?1:0);
        int ProductRows=>world.loft?3:2;
        int ProductCount=>world.loft?World.Names.Length:World.GreenStart;
        bool stagedDrum;
        const uint ProductLightMask=1u<<2;
        GameObject productStudio;
        Camera productCamera;
        RenderTexture productAtlas;
        Transform productSource;
        readonly MeshFilter[] productModels=new MeshFilter[World.Names.Length+1];
        RenderTexture turntable;
        int turnedKind=-1,renderedKind=-1;
        float turnAngle,renderedAngle,turnLastX;
        bool turning;

        void EndTurn()
        {
            turning=false;
            turnAngle=0;
            turnedKind=-1;
        }

        void ProductLamp(Vector3 position,Color tint,float power,float range=44)
        {
            var lamp=new GameObject("Éclairage du catalogue").AddComponent<Light>();
            lamp.transform.SetParent(productStudio.transform,false);
            lamp.transform.localPosition=position;
            lamp.type=LightType.Point;
            lamp.range=range;
            lamp.color=tint;
            lamp.intensity=power;
            lamp.shadows=LightShadows.None;
            lamp.cullingMask=1<<ProductLayer;
            lamp.GetUniversalAdditionalLightData().renderingLayers=ProductLightMask;
        }

        void StageProduct(int kind)
        {
            bool loose=kind==World.Names.Length;
            var item=loose?Rooms.LooseModel(productStudio.transform):Rooms.Furniture(kind,productStudio.transform);
            if(!loose)item.GetComponent<BoxCollider>().enabled=false;
            item.layer=ProductLayer;
            var body=item.GetComponent<MeshRenderer>();
            body.renderingLayerMask=ProductLightMask;
            body.shadowCastingMode=ShadowCastingMode.Off;
            body.receiveShadows=false;

            productModels[kind]=item.GetComponent<MeshFilter>();
            PoseProduct(kind,0);
        }

        Vector3 TileCenter(int kind) =>
            V(2*(kind%ProductColumns)+1-ProductColumns,2*(kind/ProductColumns)+1-ProductRows,0);

        void PoseProduct(int kind,float angle)
        {
            var model=productModels[kind];
            // Le même cadrage garde la taille du meuble stable sur 360°.
            float pitch=kind switch {1=>26,2=>21,6=>10,_=>15};
            float yaw=kind switch {1=>32,2=>31,5=>16,6=>15,8=>12,_=>24};
            var turn=Quaternion.Euler(-pitch,0,0)*Quaternion.Euler(0,yaw+angle,0);
            var box=model.sharedMesh.bounds;
            var e=box.extents;
            float radius=Mathf.Sqrt(e.x*e.x+e.z*e.z);
            float top=e.y*Mathf.Cos(pitch*Mathf.Deg2Rad)+radius*Mathf.Sin(pitch*Mathf.Deg2Rad);
            float scale=.93f/Mathf.Max(radius,top);
            var t=model.transform;
            t.localScale=Vector3.one*scale;
            t.localRotation=turn;
            t.localPosition=TileCenter(kind)-turn*(box.center*scale);
        }

        // Réutiliser la caméra du catalogue. Une seule case est filmée pendant
        // le glisser. Les miniatures de la grille et du panier restent fixes.
        void CaptureProduct(int kind)
        {
            if(renderedKind>=0 && renderedKind!=kind)PoseProduct(renderedKind,0);
            renderedKind=kind;
            renderedAngle=turnAngle;
            bool single=kind>=0;
            if(single)
            {
                if(!turntable)turntable=new RenderTexture(384,384,24,RenderTextureFormat.ARGB32)
                {
                    name="Aperçu pivotant",wrapMode=TextureWrapMode.Clamp,
                    useMipMap=true,autoGenerateMips=true,filterMode=FilterMode.Trilinear
                };
                PoseProduct(kind,turnAngle);
            }
            productCamera.targetTexture=single?turntable:productAtlas;
            productCamera.orthographicSize=single?1:ProductRows;
            productCamera.aspect=single?1:(float)ProductColumns/ProductRows;
            productCamera.transform.localPosition=(single?TileCenter(kind):Vector3.zero)+V(0,0,-2.5f);
            productStudio.SetActive(true);
        }

        void ShopPreview(int kind,float x,float y)
        {
            const float size=167;
            if(turnedKind!=kind)EndTurn();
            var e=Event.current;
            bool over=R(x,y,size,size).Contains(e.mousePosition);
            if(over && e.type==EventType.MouseDown && e.button==0 && !CheckoutBusy)
            {
                GUI.FocusControl(null);
                turning=true;
                turnedKind=kind;
                turnLastX=e.mousePosition.x;
                e.Use();
            }
            if(turning && e.type==EventType.MouseDrag && e.button==0)
            {
                turnAngle=Mathf.Repeat(turnAngle-(e.mousePosition.x-turnLastX)*1.4f,360);
                turnLastX=e.mousePosition.x;
                e.Use();
            }
            if(e.rawType==EventType.MouseUp && e.button==0 && turning)
            {
                turning=false;
                if(e.type==EventType.MouseUp)e.Use();
            }
            if(e.type!=EventType.Repaint)return;
            if(turnedKind==kind && renderedKind==kind && turntable && turntable.IsCreated())
                GUI.DrawTexture(R(x,y,size,size),turntable);
            else ProductImage(kind,x,y,size,size);
            if(over || turning)
            {
                Mid("‹",x-13,y,20,size,22,shopWhite);
                Mid("›",x+size-7,y,20,size,22,shopWhite);
            }
        }

        void UpdateProducts()
        {
            if(!Running)
            {
                if(productStudio)ReleaseProducts();
                return;
            }
            if(productStudio && productSource==scenery && stagedDrum==world.DrumTrial)
            {
                // Une seule prise pour les deux boutiques, les poches et le sac.
                // La refaire si le pilote perd la texture ou si le décor change.
                if(page!=Page.Shop)EndTurn();
                if(!productAtlas.IsCreated())CaptureProduct(-1);
                else if(turnedKind>=0 && (turnedKind!=renderedKind || renderedAngle!=turnAngle ||
                    !turntable || !turntable.IsCreated()))CaptureProduct(turnedKind);
                else if(productStudio.activeSelf)productStudio.SetActive(false);
                return;
            }
            ReleaseProducts();
            productSource=scenery;
            stagedDrum=world.DrumTrial;
            productStudio=new GameObject("Vitrine du catalogue");
            productStudio.SetActive(false);
            productStudio.transform.position=V(0,400,0);
            const int side=320;
            productAtlas=new RenderTexture(side*ProductColumns,side*ProductRows,24,RenderTextureFormat.ARGB32)
            {
                name="Articles du catalogue",wrapMode=TextureWrapMode.Clamp,
                useMipMap=true,autoGenerateMips=true,filterMode=FilterMode.Trilinear
            };
            var eye=productCamera=new GameObject("Caméra du catalogue").AddComponent<Camera>();
            eye.transform.SetParent(productStudio.transform,false);
            eye.orthographic=true;
            eye.nearClipPlane=.1f;
            eye.farClipPlane=5;
            eye.cullingMask=1<<ProductLayer;
            eye.clearFlags=CameraClearFlags.SolidColor;
            eye.backgroundColor=Color.clear;
            eye.allowHDR=eye.allowMSAA=eye.useOcclusionCulling=false;
            var data=eye.GetUniversalAdditionalCameraData();
            data.renderShadows=data.renderPostProcessing=false;
            data.requiresDepthOption=data.requiresColorOption=CameraOverrideOption.Off;
            data.antialiasing=AntialiasingMode.None;
            // Sources éloignées pour éclairer les articles de façon homogène.
            ProductLamp(V(-9,12,-16),new Color(1,.95f,.88f),640);
            ProductLamp(V(16,4,-10),new Color(.78f,.87f,1),235);
            ProductLamp(V(2,8,10),new Color(.86f,.94f,1),110);
            // Un reflet sur le métal aide à lire la fine tige du lampadaire
            // dans la petite case du panier. La portée reste dans sa tuile.
            ProductLamp(TileCenter(3)+V(-.43f,0,-.6f),new Color(.92f,.98f,1),3.3f,1.25f);
            for(int kind=0;kind<ProductCount;kind++)StageProduct(kind);
            if(stagedDrum)StageProduct(World.Names.Length);
            CaptureProduct(-1);
        }

        void ItemIcon(int kind,float x,float y,float side) => ProductImage(kind,x,y,side,side);

        void ProductImage(int kind,float x,float y,float w,float h)
        {
            if(Event.current.type!=EventType.Repaint || (uint)kind>=ProductCount+(stagedDrum?1:0))return;
            float side=Mathf.Min(w,h);
            x+=(w-side)*.5f;
            y+=(h-side)*.5f;
            // Attendre la prise de vue 3D même pendant une recréation de la texture.
            if(!productAtlas || !productAtlas.IsCreated())return;
            float u=1f/ProductColumns,v=1f/ProductRows;
            GUI.DrawTextureWithTexCoords(R(x,y,side,side),productAtlas,
                R(kind%ProductColumns*u,kind/ProductColumns*v,u,v),true);
        }

        void ReleaseProducts()
        {
            if(productStudio)productStudio.SetActive(false);
            if(productCamera)productCamera.targetTexture=null;
            if(productStudio)Destroy(productStudio);
            if(productAtlas){productAtlas.Release();Destroy(productAtlas);}
            EndTurn();
            renderedKind=-1;
            if(turntable){turntable.Release();Destroy(turntable);turntable=null;}
            System.Array.Clear(productModels,0,productModels.Length);
            productStudio=null;
            productCamera=null;
            productAtlas=null;
            productSource=null;
        }
    }
}
