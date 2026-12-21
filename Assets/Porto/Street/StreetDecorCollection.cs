using UnityEngine;

namespace Porto
{
    public static partial class Rooms
    {
        static GameObject decorLighting;

        internal static void SetDecorLights(bool on)
        {
            if(decorLighting && decorLighting.activeSelf!=on)decorLighting.SetActive(on);
        }

        // Le catalogue et les matériaux de texte sont prêts à ce stade. Toutes les
        // pièces d'exposition réemploient les maillages et les dimensions des achats.
        internal static void DecorStore(Transform shop,Transform shutter)
        {
            var collection=Child(shop,"Collection en magasin");
            void Exhibit(int type,float x,float y,float z,float yaw=0)
            {
                var item=Furniture(type,collection).transform;
                item.localPosition=V(x,y,z);
                item.localRotation=R(0,yaw,0);
            }
            foreach(var sample in Street.Samples)
            {
                Exhibit(sample.type,sample.x,sample.height,.83f,sample.yaw);
                string tag=$"{World.Names[sample.type]}   {World.Cost[sample.type]} $";
                Lettering(shop,tag,sample.x,sample.height-.142f,.188f,.916f,.116f,Milk);
            }
            Lettering(shutter,"FERMÉ",0,1.703f,-.032f,1.157f,.257f,0xffc797);
            Lettering(shutter,"7 h – 22 h",0,1.495f,-.033f,1.01f,.125f,Milk);
            Lettering(shop,"SORTIE",0,2.716f,.44f,1.133f,.143f,Milk,180);
            Lettering(shop,"DÉCORATIVE",0,2.431f,7.467f,2.819f,.363f,0xffd6a2);
            Lettering(shop,"CAISSE",0,.527f,5.15f,1.27f,.208f,Milk);
            for(int side=-1;side<=1;side+=2)
            {
                bool games=side>0;
                float island=side*2.834f;
                Lettering(shop,games?"SON":"OBJETS",island,.438f,2.685f,.689f,.121f,Milk);
                Exhibit(games?7:8,island,.683f,3.169f,side*19);
                Exhibit(games?7:5,island,.683f,4.058f,side*79);
                for(int j=-1;j<=1;j++)
                    Exhibit(games?7:j==0?8:5,5.282f*side,.435f,4.02f+j*1.168f,90*side);
                float bay=side*3.927f;
                Lettering(shop,games?"JEUX":"LUMIÈRES",bay,2.405f,7.551f,2.031f,.237f,Milk);
                if(games)
                {
                    Exhibit(9,bay-.588f,.274f,6.95f,-7);
                    Exhibit(9,bay+.588f,.274f,6.95f,7);
                }
                else
                {
                    Exhibit(6,bay,.274f,7.088f);
                    Exhibit(5,bay-.841f,.274f,6.921f,-12);
                    Exhibit(6,bay+.832f,.274f,7.078f,-20);
                }
            }
            // Les deux vitrines restent légèrement éclairées après la fermeture.
            // Les autres lampes se coupent ensemble quand le rideau descend.
            var lights=Child(shop,"Éclairage des rayons");
            decorLighting=lights.gameObject;
            void Beam(Transform parent,Vector3 origin,Vector3 target,int rgb,float power)
            {
                var head=LightAt(parent,origin,rgb,power,3.62f);
                head.type=LightType.Spot;
                head.spotAngle=126;
                head.innerSpotAngle=88;
                head.transform.localRotation=Quaternion.LookRotation(target-origin);
            }
            for(int s=-1;s<=1;s+=2)
            {
                float x=3.48f*s;
                Beam(shop,V(x,2.378f,.311f),V(x,.959f,.988f),s<0?0xb7eee3:0xffd3c8,4.53f);
                LightAt(lights,V(s*3.37f,2.628f,3.417f),0xffebc6,6.42f,4.128f);
                Beam(lights,V(s*3.92f,2.617f,6.324f),V(s*3.92f,.84f,7.25f),s<0?0xb7fbef:0xffc8c3,4.32f);
            }
            LightAt(lights,V(0,2.31f,4.864f),0xffe7c8,5.89f,4.513f);
        }
    }
}
