using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Jardins de plain-pied autour des platanes de CityFurniture. Les traverses
        // gardent le pavage d'origine et tous les trottoirs restent praticables.
        void PocketGardens()
        {
            const float y=.009f;
            void Lawn(int index)
            {
                var (left,right,near,far,radius)=CityPlan.Gardens[index];
                const float lip=.083f;
                const int steps=9;
                const int count=4*(steps+1);
                float midX=(left+right)*.5f,midZ=(near+far)*.5f;
                float halfX=(right-left)*.5f,halfZ=(far-near)*.5f;
                // Les bandes et le gazon suivent exactement les mêmes quarts de cercle.
                Vector3 Rim(int i,float inset)
                {
                    int q=i/(steps+1)%4;
                    float a=PI-(q+(i%(steps+1))/(float)steps)*PI*.5f;
                    float cx=q==0||q==3?left+radius:right-radius;
                    float cz=q<2?far-radius:near+radius;
                    return V(cx+(radius-inset)*Cos(a),y,cz+(radius-inset)*Sin(a));
                }
                void GrassVertex(Vector3 p)=>Vertex(p,Vector3.up,new Vector2(.25f*p.x,.25f*p.z));
                int centre=vertices.Count;
                GrassVertex(V(midX,y,midZ));
                for(int j=0;j<count;j++)GrassVertex(Rim(j,lip));
                var turf=indices[(int)FinishType.Turf];
                for(int j=0;j<count;j++)
                {
                    turf.Add(centre);
                    turf.Add(centre+1+j);
                    turf.Add(centre+1+(j+1)%count);
                    var a=Rim(j,0);var b=Rim(j+1,0);
                    Quad(a,b,Rim(j+1,lip),Rim(j,lip),0x78674e,Metal);
                    Quad(a,a-Vector3.up*.035f,b-Vector3.up*.035f,b,0x54473a,Metal);
                }
                // Graminées courtes, sans consommer l'aléatoire des rues.
                int n=CeilToInt(halfX*halfZ*3.3f);
                var rng=new System.Random(RoundToInt(left*1933+near*97));
                for(int i=0;i<n;i++)
                {
                    float x=Lerp(left+.18f,right-.18f,(float)rng.NextDouble());
                    float z=Lerp(near+.18f,far-.18f,(float)rng.NextDouble());
                    float dx=Max(0,Abs(x-midX)-halfX+radius);
                    float dz=Max(0,Abs(z-midZ)-halfZ+radius);
                    if(dx*dx+dz*dz>(radius-.18f)*(radius-.18f))continue;
                    Tuft(V(x,y,z),x-z,.054f+.029f*Cos(x*1.31f+z));
                }
            }
            void Patch(float x,float z,bool alongZ=false)
            {
                for(int j=-1;j<=1;j++)
                {
                    float a=j*.697f,b=.167f*Cos(2*j+x);
                    float u=x+(alongZ?b:a),v=z+(alongZ?a:b);
                    Plant(V(u,y,v),j==0?.45f:.32f,1.96f,true);
                    PlantFoot(u,y,v,false);
                }
            }

            Group("Mail des villas");
            Lawn(0);
            Lawn(1);
            Patch(-21.11f,36.51f);
            Patch(-10.72f,38.24f);
            Patch(-2.13f,36.42f);

            Group("Prairie de la poste");
            Lawn(2);
            Patch(23.64f,36.52f);
            Patch(29.14f,38.34f);

            Group("Jardin du marché");
            Lawn(3);
            Patch(8.31f,16.76f);
            Patch(5.64f,19.25f);

            Group("Allée des bains");
            Lawn(4);
            Patch(42.22f,34.54f,true);

            Group("Prés du dépôt");
            Lawn(5);
            Lawn(6);
            Patch(4.53f,-36.08f);
            Patch(8.01f,-39.8f);
            Patch(17.81f,-39.84f);
            Patch(21.13f,-35.83f);

            Group("Passage des Marées");
            Lawn(7);
            Patch(45.31f,-32.88f,true);
        }
    }
}
