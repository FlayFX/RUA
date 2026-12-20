using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // A compact painted environment for the quay. A single cubemap gives
        // curved metal and shop windows view-dependent reflections without a
        // second camera or six scene renders on every lighting change.
        ReflectionProbe QuayReflection()
        {
            if (!SystemInfo.SupportsTextureFormat(TextureFormat.RGBAHalf)) return null;
            const int size = 128;
            var cube=owner.Own(new Cubemap(size,TextureFormat.RGBAHalf,true) {
                name="Façades et ciel des quais",filterMode=FilterMode.Trilinear,
                wrapMode=TextureWrapMode.Clamp
            });
            var pixels = new Color[size*size];
            for (int i=0; i<6; ++i)
            {
                var face=(CubemapFace)i;
                for(int y=0;y<size;++y)
                for(int x=0;x<size;++x)
                {
                    float u=(x+.5f)*2/size-1, v=(y+.5f)*2/size-1;
                    var ray=face switch {
                        CubemapFace.PositiveX => V(1,v,-u),
                        CubemapFace.NegativeX => V(-1,v,u),
                        CubemapFace.PositiveY => V(u,1,-v),
                        CubemapFace.NegativeY => V(u,-1,v),
                        CubemapFace.PositiveZ => V(u,v,1),
                        _ => V(-u,v,-1)
                    };
                    pixels[y*size+x]=QuayColour(ray.normalized);
                }
                cube.SetPixels(pixels,face);
            }
            cube.Apply(true,true);
            var go=new GameObject("Reflets de la promenade");
            go.transform.SetParent(owner.transform,false);
            go.transform.localPosition=V(0,1.46f,0);
            var probe=go.AddComponent<ReflectionProbe>();
            probe.mode=ReflectionProbeMode.Custom;
            probe.customBakedTexture=cube;
            probe.size=V(76,11.6f,11.78f);
            probe.blendDistance=.6f;
            probe.boxProjection=false;
            return probe;
        }

        static Color QuayColour(Vector3 ray)
        {
            // A strip of pavement under the balconies and repeating sunlit
            // window jambs. Distances and storey heights match this street.
            float d=6/Max(.001f,Abs(ray.z));
            float x=d*ray.x, y=d*ray.y+1.46f;
            if (ray.y<0 && y<0)
            {
                float pavement=Abs(ray.z)*1.46f/-ray.y;
                return pavement>3.6f ? new Color(.45f,.37f,.26f) : new Color(.089f,.089f,.096f);
            }
            if(Abs(x)<37 && y<10.7f+1.45f*Sin(.45f*x))
            {
                float u=Repeat(x+.73f,3.1f), v=Repeat(y-.46f,3.12f);
                if(y<2.62f) return u<.19f ? new Color(.61f,.47f,.31f) : new Color(.054f,.083f,.093f);
                if(y<3.18f) return new Color(.28f,.107f,.051f);
                if(v<.36f || u<.15f) return new Color(1.02f,.92f,.77f);
                if(u>.64f && u<2.31f && v>.73f && v<2.72f)
                    return new Color(.047f,.072f,.084f);
                return ray.z>0 ? new Color(.49f,.33f,.21f) : new Color(.79f,.64f,.48f);
            }
            var sky=Color.Lerp(new Color(1.52f,1.66f,1.81f),new Color(.34f,.819f,1.58f),ray.y);
            float haze=Sin(11*ray.z+4*ray.x)+Cos(24*ray.y-5*ray.z);
            return Color.Lerp(sky,new Color(2.1f,2.03f,1.88f),InverseLerp(1.46f,2,haze));
        }
    }
}
