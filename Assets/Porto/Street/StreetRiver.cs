using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Les petites crêtes suivent la même direction que le chenal. Les UV glissent
        // sur le matériau commun, sans lecture de pixels ni caméra supplémentaire.
        Material CanalMaterial()
        {
            const int w=512,h=256;
            var texture=owner.Own(new Texture2D(w,h,TextureFormat.RGBA32,true){
                name="Eau · rides",filterMode=FilterMode.Trilinear,anisoLevel=8,wrapMode=TextureWrapMode.Repeat
            });
            var colors=new Color32[w*h];
            var random=new System.Random(134);
            var drift=new float[w*h];
            for(int i=0;i<drift.Length;i++)drift[i]=(float)random.NextDouble()*2-1;
            float Wave(float x,float y,int dx,int dy)
            {
                int i=FloorToInt(x/dx),j=FloorToInt(y/dy);
                float u=x/dx-i,v=y/dy-j;
                u=u*u*(3-2*u);v=v*v*(3-2*v);
                int a=(i*dx)&(w-1),b=((i+1)*dx)&(w-1),c=((j*dy)&(h-1))*w,d=(((j+1)*dy)&(h-1))*w;
                return Lerp(Lerp(drift[a+c],drift[b+c],u),Lerp(drift[a+d],drift[b+d],u),v);
            }
            Color deep=new Color(.105f,.245f,.299f),sky=new Color(.49f,.622f,.702f);
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)
            {
                float wake=Wave(x,y,64,32);
                float z=y+3.5f*wake+Wave(x,y,32,8)*1.35f;
                float v=.54f*Wave(x,z,32,4)+.36f*Wave(x,z,16,2)+.22f*Wave(x,z,8,1);
                Color c=Color.Lerp(deep,sky,.38f+v*.27f+wake*.25f);
                colors[x+y*w]=Color.Lerp(c,new Color(.91f,.97f,1),SmoothStep(0,.46f,InverseLerp(.49f,.84f,v)));
            }
            texture.SetPixels32(colors);texture.Apply(true,true);
            var m=owner.Own(new Material(Shader.Find("Universal Render Pipeline/Lit")){name="Canal · reflets"});
            m.SetTexture("_BaseMap",texture);
            m.SetFloat("_Metallic",.07f);
            m.SetFloat("_Smoothness",.57f);
            return m;
        }

        void Canals()
        {
            owner.River=CanalMaterial();
            for(int side=-1;side<=1;side+=2)
            {
                var water=new GameObject("Canal · courant").transform;
                water.SetParent(owner.transform,false);
                water.localRotation=Quaternion.Euler(0,side>0?0:180,0);
                float limit=side>0?110:107;
                const int across=400,deep=128;
                int stride=across+1,count=stride*(deep+1);
                var points=new Vector3[count];
                var normals=new Vector3[count];
                var uv=new Vector2[count];
                var triangles=new int[across*deep*6];
                int index=0;
                for(int j=0;j<=deep;j++)for(int i=0;i<=across;i++)
                {
                    int k=j*stride+i;
                    float x=250f*i/across-125;
                    float z=Lerp(72,limit,j/(float)deep);
                    float phase=.86f*x+6*z+Sin(x*.93f+z);
                    float wave=Sin(phase)*.009f+Cos(x*.3f-z*2.9f)*.024f;
                    points[k]=V(x,-.78f+wave,z);
                    normals[k]=V(.009f*Cos(phase),1,.052f*Cos(phase)+.072f*Sin(x*.3f-z*2.9f)).normalized;
                    uv[k]=new Vector2(x/12.11f,z/11.48f+.027f*Sin(x*.71f+z*.54f));
                    if(i==across||j==deep)continue;
                    triangles[index++]=k;triangles[index++]=k+stride;triangles[index++]=k+stride+1;
                    triangles[index++]=k;triangles[index++]=k+stride+1;triangles[index++]=k+1;
                }
                var mesh=owner.Own(new Mesh{name="Rides du canal"});
                mesh.vertices=points;mesh.normals=normals;mesh.uv=uv;mesh.triangles=triangles;
                mesh.RecalculateBounds();mesh.UploadMeshData(true);
                water.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=water.gameObject.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=owner.River;renderer.shadowCastingMode=ShadowCastingMode.Off;
                WaterFront(side);
            }
        }

        void WaterFront(int side)
        {
            Group(side>0?"Quai des Jardins":"Quai de la Traverse",0,side*72,side>0?0:180);
            CityTile(-92,92,-2.8f,.25f,-.006f,FinishType.GravelPath);
            B(0,-.561f,.49f,184,1.72f,.98f,0x726f61);
            const int bays=80;
            for(int i=0;i<bays;i++)
            {
                float x=-92+i*2.3f;
                B(x+1.15f,.326f,.413f,2.287f,.123f,1.13f,i%3==0?0xaea591:0xbfb7a0);
                if(i%5==0)
                {
                    Shaft(x,.385f,.07f,.126f,.119f,.083f,Ink,Metal,16);
                    Shaft(x,.492f,.07f,.471f,.079f,.056f,Iron,Metal,14);
                    Oval(V(x,.985f,.07f),Vector3.one*.08f,Ink,Metal,14);
                }
                else Shaft(x,.385f,.07f,.474f,.041f,.041f,Iron,Metal,12);
                B(x+1.15f,.535f,.07f,2.32f,.034f,.041f,Ink,Metal);
            }
            // Lisses et défenses à l’aplomb du quai.
            for(int i=-8;i<=8;i++)
            {
                float x=10.65f*i;
                Shaft(x,-1.08f,1.21f,1.49f,.192f,.176f,0x584736,Clay,18);
                Shaft(x,.24f,1.21f,.092f,.196f,.196f,Ink,Metal,18);
                Shaft(x,.41f,1.21f,.035f,.174f,.174f,0x998266,Clay,18);
            }
            Tube(V(-92,.872f,.07f),V(92,.872f,.07f),.054f,.054f,Iron,Metal,14);
        }

        void ViaductCap(float x)
        {
            const int steel=0x3e4941;
            B(x,.089f,-97,3.7f,2.01f,6.18f,0x766e62);
            B(x,1.14f,-97,3.76f,.24f,6.21f,0x979281);
            B(x,7.95f,-97,3.63f,1.13f,5.82f,0x776f61);
            B(x,7.398f,-97,3.81f,.245f,5.87f,0xa39c8c);
            B(x,8.51f,-97,4.22f,.38f,6.31f,0x999285);
            foreach(float s in new[]{-1f,1f})
            {
                B(x+s,4.25f,-94.45f,.35f,6.12f,.25f,0x706c61);
                Tube(V(x+1.31f*s,6.64f,-94.62f),V(x+4.72f*s,8.82f,-94.62f),.186f,.212f,steel,Metal);
            }
            B(x,9.12f,-93.43f,16.01f,.925f,.21f,steel,Metal);
            B(x,9.62f,-93.348f,16.01f,.117f,.349f,0x928771);
            B(x,8.646f,-93.348f,16.01f,.117f,.349f,Ink,Metal);
            for(int j=0;j<8;j++)
                B(x-7.96f+j*2,9.134f,-93.25f,.127f,.93f,.163f,Iron,Metal);
            B(x,10.639f,-93.5f,16.05f,.181f,.613f,0xb5ae98);
            B(x,13.739f,-96,4.237f,.102f,.191f,Ink,Metal);
            B(x,15.548f,-96,1.59f,.123f,.169f,Ink,Metal);
            Tube(V(x,13.84f,-96),V(x+16,13.84f,-96),.039f,.039f,Iron,Metal,8);
        }
    }
}
