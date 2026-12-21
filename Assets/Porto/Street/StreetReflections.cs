using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        ReflectionProbe motorProbe;

        ReflectionProbe QuayReflection() =>
            PaintedProbe("Reflets de la promenade","Façades et ciel des quais",
                V(0,1.46f,0),V(76,11.6f,11.78f),QuayColour);

        // Le seuil sépare les 7,10 m du parvis du hall. La sonde s'arrête
        // avant le garage voisin, même avec le fondu en bord de volume.
        ReflectionProbe MotorReflection(CityPlan.Lot lot)
        {
            const float apron=7.1f;
            var turn=Quaternion.Euler(0,lot.yaw,0);
            var inverse=Quaternion.Inverse(turn);
            var center=lot.Front+turn*V(0,1.46f,(lot.d-apron)*.5f);
            var size=V(lot.w+.6f,6.8f,lot.d+apron+.8f);
            if(lot.yaw%180!=0)size=V(size.z,size.y,size.x);
            var probe=PaintedProbe("Reflets de Véla","Vitrage et ciel du parvis",center,size,
                ray=>MotorColour(inverse*ray));
            if(probe)probe.importance=1;
            return probe;
        }

        // Une texture par lieu, générée au montage. Seule son intensité change
        // ensuite avec l'heure, sans caméra ni nouvelle capture des six faces.
        ReflectionProbe PaintedProbe(string label,string texture,Vector3 center,Vector3 extent,
                                    System.Func<Vector3,Color> colour)
        {
            if (!SystemInfo.SupportsTextureFormat(TextureFormat.RGBAHalf)) return null;
            const int size = 128;
            var cube=owner.Own(new Cubemap(size,TextureFormat.RGBAHalf,true) {
                name=texture,filterMode=FilterMode.Trilinear,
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
                    pixels[y*size+x]=colour(ray.normalized);
                }
                cube.SetPixels(pixels,face);
            }
            cube.Apply(true,true);
            var go=new GameObject(label);
            go.transform.SetParent(owner.transform,false);
            go.transform.localPosition=center;
            var probe=go.AddComponent<ReflectionProbe>();
            probe.mode=ReflectionProbeMode.Custom;
            probe.customBakedTexture=cube;
            probe.size=extent;
            probe.blendDistance=.6f;
            probe.boxProjection=false;
            return probe;
        }

        // Repère de la vitrine, +Z vers la galerie. Les longues lignes claires
        // dessinent les courbes du capot sans blanchir les fenêtres du véhicule.
        static Color MotorColour(Vector3 ray)
        {
            float d=4.35f/Max(.001f,ray.z);
            float x=ray.x*d, y=1.46f+ray.y*d;
            if(ray.z>0 && Abs(x)<7 && y>0 && y<6.2f)
            {
                if(Abs(x-1.59f)<.46f && y>3.28f && y<6.04f)return new Color(1.23f,.61f,.055f);
                if(y>4.3f)return new Color(.042f,.046f,.054f);
                if(y>4.18f)return new Color(1.76f,1.97f,2.13f);
                if(Abs(y-3.55f)<.055f || Abs(Repeat(Abs(x)-1.155f+.96f,1.92f)-.96f)<.059f)
                    return new Color(.025f,.031f,.041f);
                // Les deux rangées de plafonniers se resserrent vers le fond.
                if(y>2.3f)
                {
                    float ceiling=2.58f/ray.y;
                    float depth=ceiling*ray.z-4.35f;
                    if(Abs(Abs(ray.x*ceiling)-4.07f)<1.94f && depth>0 && depth<8.5f &&
                       Abs(Repeat(depth-.13f,2.12f)-1.06f)<.23f)
                        return new Color(3.3f,3.74f,4.02f);
                }
                return Color.Lerp(new Color(.056f,.074f,.079f),new Color(.39f,.51f,.62f),y*.24f);
            }
            if(ray.y<0)
            {
                float ground=1.46f/-ray.y;
                float u=Abs(ray.x*ground);
                if(ground<8 && (u<1.06f || Abs(Repeat(u+.196f,2.813f)-1.407f)<.067f))
                    return new Color(.39f,.37f,.31f);
                return new Color(.081f,.086f,.092f);
            }
            // Les ateliers et la ligne des arbres coupent le ciel au nord.
            if(ray.z<-.42f && ray.y<.32f)
            {
                float bay=Repeat(13*ray.x/-ray.z,2.08f);
                if(bay>.32f && ray.y>.078f && ray.y<.239f)return new Color(.125f,.18f,.22f);
                return new Color(.47f,.28f,.18f);
            }
            if(ray.y<.18f+.04f*Sin(17*ray.z))return new Color(.085f,.14f,.103f);
            return Color.Lerp(new Color(1.64f,1.72f,1.84f),new Color(.47f,.86f,1.48f),ray.y);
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
