using UnityEngine;

namespace Porto
{
    public static partial class Rooms
    {
        // Une façade opaque sépare chaque séjour de la rue. Ses éclairages et collisions
        // ne sont actifs que pour la personne qui le visite sur ce lecteur.
        static readonly GameObject[] villas=new GameObject[3];

        internal static void ShowVilla(int current)
        {
            for(int i=1;i<villas.Length;i++)
                if(villas[i] && villas[i].activeSelf!=(current==i))
                {
                    Street.SetVillaSides(i,current!=i);
                    villas[i].SetActive(current==i);
                    if(current==i)Physics.SyncTransforms();
                }
        }

        static void BuildVilla(Transform root,int id)
        {
            bool loft=id==1;
            string name=loft?"La Passerelle":"Les Roches";
            var home=Child(root,name+" · rez-de-chaussée",Rooftop.Origin(id));
            villas[id]=home.gameObject;
            villas[id].SetActive(false);
            float half=loft?6:6.5f;
            var s=new Shape();
            var glass=new Shape();
            var envelope=Child(home,"Sols et menuiseries");
            Solid(envelope,V(0,-.057f,5.5f),V(2*half,.114f,10));
            Solid(envelope,V(0,3.38f,5.5f),V(2*half,.16f,10));
            s.Box(loft?Shale:Lime,0,3.38f,5.5f,half*2,.16f,10);
            s.Box(Mortar,0,-.074f,5.5f,half*2,.1f,10);
            if(loft)
            {
                // Béton ciré en panneaux, profils de dilatation et chemin de câbles.
                for(int i=0;i<8;i++)
                    for(int j=0;j<6;j++)s.Box((i*3+j)%7==1?Shale:Flint,(i-3.5f)*1.5f,-.023f,
                        .5f+(j+.5f)*10/6,1.494f,.046f,10f/6-.006f);
                for(int side=-1;side<=1;side+=2)
                {
                    for(int i=0;i<2;i++)
                        s.Rod(i==0?IronCast:Oxide,V(side*(half-.32f-i*.16f),3.09f,.5f),
                            V(side*(half-.32f-i*.16f),3.09f,10.5f),.045f);
                    for(int j=0;j<5;j++)
                        s.Box(Zinc,side*(half-.31f),3.022f,1.1f+j*2,.61f,.036f,.065f);
                }
            }
            else
            {
                int[] boards={Timber,TimberLight,Timber,Fir,Heartwood};
                for(int j=0;j<40;j++)
                {
                    float from=-half;
                    for(int i=0;i<6&&from<half;i++)
                    {
                        float end=Mathf.Min(half,i==0?from+1.10f+j%4*.55f:from+3.04f);
                        s.Box(boards[(7*j+i*3)%boards.Length],(from+end)/2,-.022f,.625f+j*.25f,
                            end-from-.004f,.044f,.247f);
                        from=end;
                    }
                }
            }
            for(int i=0;i<4;i++)
            {
                float z=1.75f+i*2.5f;
                s.Box(loft?IronCast:Heartwood,0,3.196f,z,half*2,.197f,.15f);
                if(loft)s.Box(Zinc,0,3.095f,z,half*2,.024f,.25f);
            }
            for(int face=0;face<4;face++)
            {
                bool side=face%2==1;
                float span=side?10:half*2;
                var at=face switch{0=>V(0,0,.5f),1=>V(-half,0,5.5f),2=>V(0,0,10.5f),_=>V(half,0,5.5f)};
                var wall=Child(envelope,"Doublage",at,face*90);
                Solid(wall,V(0,1.65f,-.065f),V(span,3.3f,.13f));
                s.At(at.x,0,at.z,face*90);
                int plaster=loft?(side?Mortar:Lime):Lime;
                if(!side)s.Box(plaster,0,1.65f,-.07f,span,3.30f,.14f);
                else
                {
                    // Deux ouvertures de 2,16 m, embrasures sur toute l’épaisseur.
                    glass.At(at.x,0,at.z,face*90);
                    s.Box(plaster,0,.426f,-.25f,span,.854f,.5f);
                    s.Box(plaster,0,3.06f,-.25f,span,.48f,.5f);
                    s.Box(plaster,0,1.84f,-.25f,2.96f,1.98f,.5f);
                    for(int sign=-1;sign<=1;sign+=2)
                        s.Box(plaster,sign*4.31f,1.84f,-.25f,1.38f,1.98f,.5f);
                }
                s.Box(loft?IronCast:Heartwood,0,.072f,.018f,span,.144f,.035f);
                s.Box(loft?Zinc:Timber,0,3.215f,.039f,span,.163f,.078f);
                if(side)
                {
                    for(int j=-1;j<=1;j+=2)
                    {
                        VillaWindow(s,glass,j*2.55f,loft);
                        if(!loft)
                        {
                            for(int edge=-1;edge<=1;edge+=2)
                            {
                                float x=j*2.55f+edge*1.13f;
                                s.Fabric(Canvas|0xACA18D,V(x,.18f,.235f),.206f,.068f,
                                    V(x,2.95f,.235f),.157f,.054f);
                            }
                            s.Rod(Brass,V(j*2.55f-1.42f,2.97f,.24f),V(j*2.55f+1.42f,2.97f,.24f),.021f);
                        }
                    }
                    // Renvoi doux des baies, uniquement à l’intérieur.
                    var glow=Child(wall,"Jour diffus",V(0,2.53f,1.86f)).gameObject.AddComponent<Light>();
                    glow.type=LightType.Point;
                    glow.color=loft?new Color(.62f,.82f,1):new Color(1,.91f,.73f);
                    glow.intensity=1.6f;
                    glow.range=6.1f;
                    glow.shadows=LightShadows.None;
                }
                if(face==0)
                {
                    VillaDoor(s,0,loft?Ink:Pine,false);
                    Solid(wall,V(0,1.17f,.104f),V(1.34f,2.34f,.208f));
                }
                if(face==2 && loft)
                {
                    VillaDoor(s,5.1f,Enamel,true);
                    Solid(wall,V(5.1f,1.17f,.104f),V(1.34f,2.34f,.208f));
                    var beacon=Child(wall,"Veilleuse de l’escalier",V(5.1f,2.59f,.38f)).gameObject.AddComponent<Light>();
                    beacon.color=new Color(.47f,1,.84f);
                    beacon.intensity=1.12f;
                    beacon.range=2.5f;
                    beacon.shadows=LightShadows.None;
                }
            }
            s.Finish(envelope);
            if(assets.glass)
            {
                var panes=Child(envelope,"Vues sur les jardins");
                glass.Finish(panes);
                var renderer=panes.GetComponent<MeshRenderer>();
                renderer.sharedMaterial=assets.glass;
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            if(loft)FurnishLoftCanal(home);
            else FurnishRoches(home);
        }

        static void VillaWindow(Shape s,Shape glass,float x,bool loft)
        {
            int frame=loft?IronCast:Heartwood;
            glass.Box(Milk,x,1.84f,-.029f,2.06f,1.95f,.009f);
            for(int side=-1;side<=1;side+=2)
            {
                s.Box(frame,x+side*1.044f,1.84f,.002f,.088f,2.014f,.145f);
                s.Box(frame,x,1.84f+side*.968f,.002f,2.16f,.079f,.145f);
                s.Box(frame,x,1.84f+side*.31f,.01f,2.04f,.037f,.06f);
                if(loft)s.Box(frame,x+side*.513f,1.84f,.01f,.037f,1.94f,.065f);
            }
            s.Box(loft?Flint:TimberLight,x,.835f,.114f,2.3f,.092f,.23f,.01f);
            s.Box(frame,x,1.84f,.048f,.066f,1.99f,.12f);
            s.Box(WornSteel,x-.033f,1.675f,.122f,.135f,.027f,.055f,.007f);
        }

        static void VillaDoor(Shape s,float x,int color,bool service)
        {
            s.Box(IronCast,x,1.156f,.035f,1.31f,2.312f,.07f);
            s.Box(color,x,1.11f,.089f,1.135f,2.21f,.05f,.009f);
            for(int i=-1;i<=1;i+=2)
                s.Box(Zinc,x+i*.612f,1.15f,.093f,.071f,2.3f,.094f);
            s.Box(WornSteel,x,.13f,.118f,1.067f,.185f,.018f);
            s.Box(Zinc,x+.46f,1,.13f,.073f,.195f,.036f,.008f);
            s.Box(Brass,x+.39f,1.047f,.183f,.18f,.036f,.05f,.01f);
            if(service)
            {
                s.Box(IronCast,x,2.55f,.09f,.98f,.12f,.18f,.016f);
                s.Box(Glow|0x85E0C5,x,2.53f,.18f,.81f,.068f,.044f,.015f);
                for(int i=-1;i<=1;i+=2)
                    s.Box(Chalk,x+i*.073f,1.88f,.125f,.195f,.04f,.013f,roll:-i*35);
            }
            else
            {
                for(int i=0;i<4;i++)
                    s.Box(IronCast,x,.49f+.431f*i,.114f,1.12f,.009f,.008f);
                s.Rod(Brass,V(x,1.58f,.113f),V(x,1.58f,.127f),.035f);
            }
        }
    }
}
