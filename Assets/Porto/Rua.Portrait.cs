using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Porto
{
    public sealed partial class Rua
    {
        // Le calque de caméra isole le décor. Le calque URP sépare les éclairages.
        const int PortraitLayer=30;
        const uint PortraitLightMask=1u<<1;
        GameObject portraitStudio;
        Camera portraitCamera;
        RenderTexture portraitFrame;
        Citizen portraitActor;
        Renderer[] portraitParts;

        void PortraitLamp(Vector3 offset,Color tint,float intensity)
        {
            var lamp=new GameObject("Éclairage du portrait").AddComponent<Light>();
            lamp.transform.SetParent(portraitStudio.transform,false);
            lamp.transform.localPosition=offset;
            lamp.type=LightType.Point;
            lamp.range=4;
            lamp.intensity=intensity;
            lamp.color=tint;
            lamp.shadows=LightShadows.None;
            lamp.cullingMask=1<<PortraitLayer;
            lamp.GetUniversalAdditionalLightData().renderingLayers=PortraitLightMask;
        }

        void CreatePortraitStudio()
        {
            portraitStudio=new GameObject("Aperçu de la tenue");
            portraitStudio.SetActive(false);
            // Hors de la portée de la caméra du quartier, sans modifier son masque.
            portraitStudio.transform.position=V(0,320,0);
            portraitFrame=new RenderTexture(256,320,24,RenderTextureFormat.ARGB32)
            {
                name="Silhouette du sac",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp
            };
            var eye=portraitCamera=new GameObject("Caméra du sac").AddComponent<Camera>();
            eye.transform.SetParent(portraitStudio.transform,false);
            eye.transform.localRotation=Quaternion.Euler(0,180,0);
            eye.targetTexture=portraitFrame;
            eye.orthographic=true;
            eye.aspect=256f/320;
            eye.nearClipPlane=.1f;
            eye.farClipPlane=4;
            eye.cullingMask=1<<PortraitLayer;
            eye.clearFlags=CameraClearFlags.SolidColor;
            eye.backgroundColor=Color.clear;
            eye.allowHDR=eye.allowMSAA=eye.useOcclusionCulling=false;
            var data=eye.GetUniversalAdditionalCameraData();
            data.renderShadows=false;
            data.renderPostProcessing=false;
            data.requiresDepthOption=data.requiresColorOption=CameraOverrideOption.Off;
            data.antialiasing=AntialiasingMode.None;
            PortraitLamp(V(.87f,2.12f,1.6f),new Color(1,.94f,.86f),3.7f);
            PortraitLamp(V(-1.1f,1.25f,-.65f),new Color(.68f,.81f,1),2.1f);
        }

        void DressPortrait()
        {
            if(portraitActor)
            {
                portraitActor.gameObject.SetActive(false);
                Destroy(portraitActor.gameObject);
            }
            portraitActor=Citizen.Create(portraitStudio.transform,me.look);
            portraitParts=portraitActor.GetComponentsInChildren<Renderer>(true);
            // Les deux maillages partagent des limites de culling volontairement larges.
            // Mesurer les jambes et la tenue dans leur pose de repos, à leur échelle réelle.
            Bounds body=new Bounds(portraitActor.transform.position,Vector3.zero);
            foreach(var part in portraitParts)
            {
                part.gameObject.layer=PortraitLayer;
                part.renderingLayerMask=PortraitLightMask;
                part.receiveShadows=false;
                if(part is SkinnedMeshRenderer skin && skin.sharedMesh)
                {
                    Bounds b=skin.sharedMesh.bounds;
                    body.Encapsulate(skin.transform.TransformPoint(b.min));
                    body.Encapsulate(skin.transform.TransformPoint(b.max));
                }
                else body.Encapsulate(part.bounds);
            }
            portraitCamera.transform.position=body.center+Vector3.forward*2;
            portraitCamera.orthographicSize=1.08f*Mathf.Max(body.extents.y,body.extents.x/portraitCamera.aspect);
        }

        bool PortraitVisible => Running && (page==Page.Inventory || page==Page.Rack);
        void UpdatePortrait()
        {
            if(!PortraitVisible)
            {
                if(portraitStudio && portraitStudio.activeSelf)portraitStudio.SetActive(false);
                return;
            }
            if(!portraitStudio)CreatePortraitStudio();
            if(!portraitActor || portraitActor.Look!=me.look)DressPortrait();
            if(!portraitStudio.activeSelf)portraitStudio.SetActive(true);
            portraitActor.Pose(0,false);
            // Pose réactive les ombres du buste à la troisième personne.
            foreach(var part in portraitParts)
                if(part.shadowCastingMode!=ShadowCastingMode.Off)part.shadowCastingMode=ShadowCastingMode.Off;
        }

        void DrawPortrait(float x,float y,float w,float h)
        {
            if(Event.current.type!=EventType.Repaint || !PortraitVisible || !portraitFrame ||
                !portraitFrame.IsCreated() || !portraitActor || portraitActor.Look!=me.look)return;
            GUI.DrawTexture(R(x,y,w,h),portraitFrame,ScaleMode.ScaleToFit,true);
        }

        void ReleasePortrait()
        {
            if(portraitStudio)
            {
                portraitStudio.SetActive(false);
                if(portraitCamera)portraitCamera.targetTexture=null;
                Destroy(portraitStudio);
            }
            if(portraitFrame){portraitFrame.Release();Destroy(portraitFrame);}
            portraitActor=null;portraitCamera=null;portraitStudio=null;portraitParts=null;portraitFrame=null;
        }
    }
}
