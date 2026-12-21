using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Porto
{
    public sealed partial class Rua
    {
        // Rendu de comparaison, exclusivement en profil de contrôle -ruaSerres.
        IEnumerator CollectionProof()
        {
            var path=Path.Combine(proofDir,"Serres");
            Directory.CreateDirectory(path);
            var stage=new GameObject("Atelier · Serres").transform;
            stage.position=V(0,440,0);
            var studies=Rooms.Collection(stage);
            Confirm(studies.Count==40,"Serres · 30 propositions et 10 détails");
            const int layer=28,side=1080;
            const uint lights=1u<<2;
            var frame=new RenderTexture(side,side,24,RenderTextureFormat.ARGB32);
            var read=new Texture2D(side,side,TextureFormat.RGBA32,false);
            var camera=new GameObject("Prises de vue").AddComponent<Camera>();
            camera.transform.SetParent(stage,false);
            camera.orthographic=true;
            camera.cullingMask=1<<layer;
            camera.targetTexture=frame;
            camera.aspect=1;
            camera.nearClipPlane=.1f;camera.farClipPlane=12;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=Color.clear;
            camera.allowMSAA=camera.allowHDR=camera.useOcclusionCulling=false;
            var options=camera.GetUniversalAdditionalCameraData();
            options.renderShadows=options.renderPostProcessing=false;
            options.requiresDepthOption=options.requiresColorOption=CameraOverrideOption.Off;
            void Lamp(Vector3 p,Color tint,float power)
            {
                var l=new GameObject("Réflecteur").AddComponent<Light>();
                l.transform.SetParent(stage,false);
                l.transform.localPosition=p;
                l.type=LightType.Point;l.range=18;l.color=tint;l.intensity=power;
                l.cullingMask=1<<layer;
                l.GetUniversalAdditionalLightData().renderingLayers=lights;
                l.shadows=LightShadows.None;
            }
            Lamp(V(-2.1f,3.4f,-3.6f),new Color(1,.956f,.87f),26);
            Lamp(V(3.3f,1.45f,-2.2f),new Color(.79f,.88f,1),9);
            Lamp(V(.7f,2.9f,2.16f),new Color(.98f,1,.91f),21);
            int count=0;
            // Mesurer la silhouette puis recadrer la caméra, en conservant le même
            // angle et la même échelle pour les niveaux de chaque fût.
            Rect Measure()
            {
                var previous=RenderTexture.active;
                try
                {
                    RenderTexture.active=frame;
                    read.ReadPixels(new Rect(0,0,side,side),0,0,false);
                    var pixels=read.GetPixels32();
                    int x0=side,x1=-1,y0=side,y1=-1;
                    for(int y=0;y<side;y++)
                    for(int x=0;x<side;x++)
                    {
                        if(pixels[y*side+x].a<128)continue;
                        if(x<x0)x0=x;if(x>x1)x1=x;
                        if(y<y0)y0=y;if(y>y1)y1=y;
                    }
                    return Rect.MinMaxRect(x0,y0,x1+1,y1+1);
                }
                finally {RenderTexture.active=previous;}
            }
            foreach(var (root,key,level) in studies)
            {
                int tris=0;
                foreach(var mesh in root.GetComponentsInChildren<MeshFilter>(true))
                {
                    mesh.gameObject.layer=layer;
                    mesh.GetComponent<Renderer>().renderingLayerMask=lights;
                    tris+=(int)mesh.sharedMesh.GetIndexCount(0)/3;
                }
                Debug.Log("RUA_MODEL "+key+" "+tris);
                root.gameObject.SetActive(true);
                var category=key[0];
                bool barrel=category=='F',plant=category=='V',macro=category=='T',stand=category=='S';
                int poses=barrel?3:plant||stand?2:1;
                for(int pose=0;pose<poses;pose++)
                {
                    if(barrel)level.Level(pose==0?1:pose==1?.50f:0);
                    if(stand)root.Find("Pot").gameObject.SetActive(pose==1);
                    if(!barrel || pose==0)
                    {
                        float pitch=barrel?49:macro?11:plant?(pose==0?8:34):stand?19:22;
                        float yaw=plant && pose!=0?-69:key=="F01"?6:barrel?23:19;
                        camera.transform.rotation=Quaternion.Euler(pitch,yaw,0);
                        camera.orthographicSize=plant?1.24f:macro?.20f:barrel?.91f:stand?.88f:.62f;
                        float h=plant?.8f:macro?.08f:barrel?.42f:stand?.35f:.18f;
                        camera.transform.localPosition=Vector3.up*h-camera.transform.forward*4;
                        yield return new WaitForEndOfFrame();
                        var r=Measure();
                        Confirm(r.width>20 && r.height>20 && r.xMin>0 && r.yMin>0 && r.xMax<side && r.yMax<side,
                            "Serres · silhouette "+key+" "+r);
                        float unit=2*camera.orthographicSize/side;
                        camera.transform.position+=unit*((r.center.x-side*.5f)*camera.transform.right+
                            (r.center.y-side*.5f)*camera.transform.up);
                        camera.orthographicSize=unit*Mathf.Max(r.width,r.height)*.55f;
                    }
                    yield return new WaitForEndOfFrame();
                    var bounds=Measure();
                    Confirm(bounds.xMin>8 && bounds.yMin>8 && bounds.xMax<side-8 && bounds.yMax<side-8 &&
                        Mathf.Max(bounds.width,bounds.height)>side*.79f,"Serres · cadrage "+key+" "+pose+" "+bounds);
                    File.WriteAllBytes(Path.Combine(path,key+"-"+pose+".png"),read.EncodeToPNG());
                    count++;
                }
                root.gameObject.SetActive(false);
            }
            camera.targetTexture=null;
            stage.gameObject.SetActive(false);
            Destroy(stage.gameObject);
            frame.Release();Destroy(frame);Destroy(read);
            Confirm(count==70,"Serres · 70 vues");
            Debug.Log("RUA_SERRES_OK");
        }
    }
}
