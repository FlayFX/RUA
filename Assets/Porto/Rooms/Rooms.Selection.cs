using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        // D118. Même géométrie dans le rayon, le sac, la main et le logement.
        // Construit une fois par décor dans Catalog, puis partagé via RoomAssets.
        internal static Mesh SelectedPot(int index)
        {
            if((uint)index>4)throw new System.ArgumentOutOfRangeException(nameof(index));
            var s=new Shape();
            float pedestal=index>=2?DrawStand(s,8):0;
            if(index!=4)
            {
                bool slate=index%2==1;
                s.At(y:pedestal);
                float soil=DrawPot(s,slate?2:0);
                s.At(y:pedestal+soil);
                DrawVariety(s,slate?6:0,true);
            }
            int kind=World.GreenStart+index;
            s.FitFootprint(World.Size[kind]);
            return s.Bake(World.Names[kind]);
        }

        static void ShowSelection(Transform parent,int index,Vector3 position,float scale=1,float yaw=0)
        {
            string name=index switch
            {
                0=>"V01 · P01",1=>"V07 · P03",2=>"V01 · P01 · S09",3=>"V07 · P03 · S09",_=>"S09 · Voûte"
            };
            var model=Child(parent,name,position,yaw);
            Render(model,assets.items[World.GreenStart+index]);
            model.localScale=Vector3.one*scale;
        }

        // Silhouette distante commune au toit et à la vitrine. Garder la hauteur
        // de la voûte, le profil de chaque pot et les deux étages de feuillage.
        static void FarSelection(Shape s,int index,float scale)
        {
            bool slate=index%2==1;
            float raised=index>=2?.452f*scale:0;
            float soil=raised+(slate?.413f:.302f)*scale;
            if(raised>0)
            {
                for(int side=-1;side<=1;side+=2)
                    s.Box(Shale,side*.2f*scale,raised*.5f,0,.11f*scale,raised,.46f*scale);
                s.Box(IronCast,0,raised-.04f*scale,0,.54f*scale,.08f*scale,.53f*scale);
            }
            if(slate)s.Box(IronCast,0,raised+.22f*scale,0,.375f*scale,.44f*scale,.375f*scale);
            else s.Disc(Soot,0,raised+.16f*scale,0,.16f*scale,.32f*scale,.21f*scale,16);
            for(int i=0;i<5;i++)
            {
                float a=i*2.4f,r=i==4?0:.185f*scale;
                s.Oval(Limewash|(i%2==0?0x346734:0x245433),r*Cos(a),soil+(.49f+.11f*i)*scale,
                    r*Sin(a),(slate?.29f:.22f)*scale,(i==4?.315f:.37f)*scale,.20f*scale,yaw:-a*Rad2Deg,steps:10);
            }
            s.Rod(0x416638,V(0,soil,0),V(0,soil+.55f*scale,0),.017f*scale,sides:6);
        }
    }
}
