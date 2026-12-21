using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Porto
{
    public sealed partial class Rua
    {
        const int ProductLayer=29;
        int ProductColumns=>World.DecorStart+(world.DrumTrial?1:0);
        const int ProductRows=2;
        bool stagedDrum;
        const uint ProductLightMask=1u<<2;
        GameObject productStudio;
        Camera productCamera;
        RenderTexture productAtlas;
        Transform productSource;

        void ProductLamp(Vector3 position,Color tint,float power)
        {
            var lamp=new GameObject("Éclairage du catalogue").AddComponent<Light>();
            lamp.transform.SetParent(productStudio.transform,false);
            lamp.transform.localPosition=position;
            lamp.type=LightType.Point;
            lamp.range=44;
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

            // La face avant regarde vers -Z. Montrer davantage le dessus de la caisse
            // et de l'assise, garder les tubes et les deux orbites bien séparés.
            float pitch=kind switch {1=>26,2=>21,6=>10,_=>15};
            float yaw=kind switch {1=>32,2=>31,5=>16,6=>15,8=>12,_=>24};
            var turn=Quaternion.Euler(-pitch,0,0)*Quaternion.Euler(0,yaw,0);
            // Projection des huit coins dans le plan de la caméra. Chaque case fait
            // deux unités de côté, avec une marge transparente même au format panier.
            var box=body.localBounds;
            var projected=new Bounds(Vector3.zero,Vector3.zero);
            for(int n=0;n<8;n++)
            {
                var signs=V((n&1)==0?-1:1,(n&2)==0?-1:1,(n&4)==0?-1:1);
                projected.Encapsulate(turn*Vector3.Scale(box.extents,signs));
            }
            float scale=.91f/Mathf.Max(projected.extents.x,projected.extents.y);
            item.transform.localScale=Vector3.one*scale;
            item.transform.localRotation=turn;
            int column=kind%ProductColumns,row=kind/ProductColumns;
            item.transform.localPosition=V(2*column+1-ProductColumns,2*row+1-ProductRows,0)-turn*(box.center*scale);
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
                bool capture=!productAtlas.IsCreated();
                if(productStudio.activeSelf!=capture)productStudio.SetActive(capture);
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
            eye.transform.localPosition=V(0,0,-2.5f);
            eye.targetTexture=productAtlas;
            eye.orthographic=true;
            eye.orthographicSize=ProductRows;
            eye.aspect=(float)ProductColumns/ProductRows;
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
            for(int kind=0;kind<World.Names.Length;kind++)StageProduct(kind);
            if(stagedDrum)StageProduct(World.Names.Length);
            productStudio.SetActive(true);
        }

        void ItemIcon(int kind,float x,float y,float side) => ProductImage(kind,x,y,side,side);

        void ProductImage(int kind,float x,float y,float w,float h)
        {
            if(Event.current.type!=EventType.Repaint || (uint)kind>=World.Names.Length+(stagedDrum?1:0))return;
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
            productStudio=null;
            productCamera=null;
            productAtlas=null;
            productSource=null;
        }
    }
}
