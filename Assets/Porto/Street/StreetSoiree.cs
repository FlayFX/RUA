using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        void ArchTrim(float x,float y,float w,float h,float z,int color,float radius)
        {
            var a=V(x+w,y,z);
            for(int i=1;i<=18;i++)
            {
                float v=PI*i/18;
                var b=V(x+w*Cos(v),y+h*Sin(v),z);
                Tube(a,b,radius,radius,color,Metal,7,false);
                a=b;
            }
        }

        // Fronton en escalier et baies à meneaux de la promenade.
        void BellevueEtages(float eave)
        {
            const int chalk=0xe3d5b9, deep=0x183936, frame=0x756149;
            B(0,6.71f,-.057f,21,6.06f,.105f,chalk);
            foreach(int side in new[]{-1,1})
            {
                float wing=side*6.72f;
                for(int i=0;i<3;i++)
                {
                    float x=wing+side*(i-1)*2.23f;
                    B(x,6.68f,-.15f,1.92f,4.87f,.15f,deep,Metal);
                    B(x,6.72f,-.237f,1.72f,4.58f,.038f,0x435653,Apartment);
                    for(int k=-1;k<=1;k++)B(x+k*.46f,6.72f,-.28f,.052f,4.68f,.085f,frame,Metal);
                    foreach(float y in new[]{5.24f,6.59f,8.38f})B(x,y,-.28f,1.81f,.065f,.089f,frame,Metal);
                    B(x,6.65f,-.32f,1.94f,.42f,.13f,deep);
                    B(x,6.67f,-.4f,1.68f,.029f,.048f,Brass,Metal);
                }
                for(int i=0;i<=3;i++)
                {
                    float x=wing+side*(i-1.5f)*2.23f;
                    B(x,6.81f,-.22f,.31f,5.64f,.39f,chalk);
                    B(x,6.9f,-.43f,.083f,4.81f,.028f,0xb39e75);
                }
                B(wing,4.22f,-.3f,7.36f,.18f,.56f,0xc5b799);
                B(wing,9.44f,-.25f,7.62f,.21f,.47f,deep);
                B(wing,9.58f,-.34f,7.61f,.047f,.2f,Brass,Metal);
            }
            for(int i=0;i<3;i++)
            {
                float top=eave+i*.42f;
                B(0,(top+3.64f)*.5f,-.31f-i*.1f,6.64f-i*.99f,top-3.64f,.51f,chalk);
                B(0,top,-.32f-i*.1f,6.86f-i*.99f,.116f,.65f,deep,Metal);
            }
            B(0,6.94f,-.79f,4.06f,5.96f,.094f,deep,Metal);
            for(int i=-7;i<=7;i++)
            {
                float angle=i*PI/15;
                Tube(V(0,7.18f,-.87f),V(Sin(angle)*1.79f,7.18f+Cos(angle)*2.33f,-.87f),
                    .018f,.04f,Brass,Metal,8);
            }
            ArchTrim(0,7.18f,1.8f,2.35f,-.87f,Brass,.046f);
            Oval(V(0,7.2f,-.89f),V(.44f,.44f,.074f),0xf6d294,Glow,24);
            for(int i=-4;i<=4;i++)B(i*.396f,5.61f,-.858f,.056f,2.96f-.12f*Abs(i),.05f,frame,Metal);
        }

        // Galerie en demi-lune et garde-corps continu du petit théâtre.
        void VeloursEtage(float eave)
        {
            const int bordeaux=0x713535, ivory=0xe0c7a3;
            B(0,5.19f,-.06f,17,3.04f,.108f,bordeaux);
            for(int j=-2;j<=2;j++)
            {
                float x=j*3.04f,y=5.42f;
                B(x,4.74f,-.143f,1.96f,1.43f,.071f,0x594041,Apartment);
                for(int i=0;i<16;i++)
                {
                    float t=PI*i/16,u=PI*(i+1)/16;
                    Tri(V(x,y,-.18f),V(x+Cos(u),y+.86f*Sin(u),-.18f),
                        V(x+Cos(t),y+.86f*Sin(t),-.18f),0x594041,Apartment);
                    if(i%4==0)Tube(V(x,y,-.21f),V(x+Cos(t),y+.86f*Sin(t),-.21f),.022f,.024f,Iron,Metal,6);
                }
                ArchTrim(x,y,1.06f,.92f,-.21f,ivory,.091f);
                B(x,y,-.22f,2.11f,.071f,.074f,Iron,Metal);
                B(x,6.29f,-.29f,.18f,.31f,.16f,ivory);
                for(int i=-1;i<=1;i++)B(x+i*.5f,4.74f,-.22f,.047f,1.4f,.068f,Iron,Metal);
                foreach(int side in new[]{-1,1})
                {
                    B(x+side*1.06f,4.73f,-.21f,.18f,1.42f,.18f,ivory);
                    B(x+side*1.06f,5.44f,-.225f,.32f,.135f,.28f,ivory);
                }
            }
            B(0,3.91f,-.45f,15.24f,.2f,.95f,ivory);
            B(0,4.77f,-.876f,15.18f,.058f,.067f,Iron,Metal);
            for(int i=-36;i<=36;i++)
                B(i*.21f,4.38f,-.876f,.03f,.76f,.038f,Iron,Metal);
            B(0,eave,-.29f,17.27f,.23f,.54f,ivory);
            for(int i=-22;i<=22;i++)B(i*.37f,eave-.192f,-.237f,.19f,.167f,.292f,ivory);
            ArchTrim(0,eave+.12f,2.44f,.94f,-.29f,ivory,.114f);
            for(int i=-8;i<=8;i++)B(i*.274f,eave+.095f,-.284f,.05f,1.77f*Sqrt(1-i*i/81f),.064f,Iron,Metal);
            Oval(V(0,eave+.49f,-.36f),V(.39f,.42f,.16f),Brass,Metal,20);
        }
    }
}
