using UnityEngine;
using UnityEngine.Rendering;

namespace Porto
{
    // Le fichier source reste inchangé. Une seule lecture du masque alimente toute la boutique.
    internal sealed class MarketBrand
    {
        internal readonly RenderTexture logo;
        readonly Material ink;
        readonly Mesh quad;

        public MarketBrand(RoomAssets owner,Shader sign)
        {
            if(SystemInfo.graphicsDeviceType==GraphicsDeviceType.Null)return;
            var source=Resources.Load<Texture2D>("FMarket");
            var mask=owner.Keep(new Material(Resources.Load<Shader>("MarketMask")));
            logo=owner.Keep(new RenderTexture(1024,1024,0,RenderTextureFormat.ARGB32) {
                name="F-Market • transparence",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,
                useMipMap=true,autoGenerateMips=true, anisoLevel=4
            });
            var previous=RenderTexture.active;
            try { Graphics.Blit(source,logo,mask); }
            finally { RenderTexture.active=previous; }
            ink=owner.Keep(new Material(sign){name="F-Market • or",mainTexture=logo});
            ink.SetColor("_Ink",new Color32(255,205,85,255));
            quad=owner.Keep(new Mesh {name="F-Market • écusson"});
            quad.vertices=new[]{ new Vector3(-.5f,-.5f,0),new Vector3(-.5f,.5f,0),
                                 new Vector3(.5f,.5f,0),new Vector3(.5f,-.5f,0) };
            quad.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};
            quad.triangles=new[]{0,1,2,0,2,3};
        }
        public void Stamp(Transform parent,Vector3 center,float size,float yaw=0,float pitch=0)
        {
            if(!ink)return;
            var go=new GameObject("F-Market • symbole");
            go.transform.SetParent(parent,false);
            go.transform.localPosition=center;
            go.transform.localEulerAngles=new Vector3(pitch,yaw,0);
            go.transform.localScale=Vector3.one*size;
            go.AddComponent<MeshFilter>().sharedMesh=quad;
            var renderer=go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=ink;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
        }
    }
}
