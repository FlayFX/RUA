using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Porto
{
    public sealed partial class Rua
    {
        const int ProductLayer=29, ProductCount=World.DecorStart;
        const uint ProductLightMask=1u<<2;
        GameObject productStudio;
        Camera productCamera;
        RenderTexture productAtlas;
        Transform productSource;
        int firstProduct;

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

        void StageProduct(int slot)
        {
            int kind=firstProduct+slot;
            var item=Rooms.Furniture(kind,productStudio.transform);
            item.GetComponent<BoxCollider>().enabled=false;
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
            item.transform.localPosition=V(2*slot+1-ProductCount,0,0)-turn*(box.center*scale);
        }

        void UpdateProducts()
        {
            if(!Running || page!=Page.Shop)
            {
                if(productStudio)ReleaseProducts();
                return;
            }
            int first=shopIndex*ProductCount;
            if(productStudio && firstProduct==first && productSource==scenery)
            {
                // Une seule prise par catalogue. Si le pilote perd la texture, la refaire.
                bool capture=!productAtlas.IsCreated();
                if(productStudio.activeSelf!=capture)productStudio.SetActive(capture);
                return;
            }
            ReleaseProducts();
            firstProduct=first;
            productSource=scenery;
            productStudio=new GameObject("Vitrine du catalogue");
            productStudio.SetActive(false);
            productStudio.transform.position=V(0,400,0);
            const int side=320;
            productAtlas=new RenderTexture(side*ProductCount,side,24,RenderTextureFormat.ARGB32)
            {
                name="Articles du catalogue",wrapMode=TextureWrapMode.Clamp,
                useMipMap=true,autoGenerateMips=true,filterMode=FilterMode.Trilinear
            };
            var eye=productCamera=new GameObject("Caméra du catalogue").AddComponent<Camera>();
            eye.transform.SetParent(productStudio.transform,false);
            eye.transform.localPosition=V(0,0,-2.5f);
            eye.targetTexture=productAtlas;
            eye.orthographic=true;
            eye.orthographicSize=1;
            eye.aspect=ProductCount;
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
            // Sources éloignées pour éclairer les cinq articles de façon homogène.
            ProductLamp(V(-9,12,-16),new Color(1,.95f,.88f),640);
            ProductLamp(V(16,4,-10),new Color(.78f,.87f,1),235);
            ProductLamp(V(2,8,10),new Color(.86f,.94f,1),110);
            for(int slot=0;slot<ProductCount;slot++)StageProduct(slot);
            productStudio.SetActive(true);
        }

        void ProductImage(int kind,float x,float y,float w,float h)
        {
            if(Event.current.type!=EventType.Repaint || !Running || page!=Page.Shop)return;
            float side=Mathf.Min(w,h);
            x+=(w-side)*.5f;
            y+=(h-side)*.5f;
            int slot=kind-firstProduct;
            if((uint)slot>=ProductCount || !productAtlas || !productAtlas.IsCreated())
            {
                ItemIcon(kind,x,y,side);
                return;
            }
            GUI.DrawTextureWithTexCoords(R(x,y,side,side),productAtlas,
                R((float)slot/ProductCount,0,1f/ProductCount,1),true);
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
