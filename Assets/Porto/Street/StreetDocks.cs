using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Halle portuaire de la Traverse. La voûte se lit du boulevard comme du quai.
        // Les 3 niveleurs restent derrière le nu des butoirs, hors du trottoir.
        void PortDocks(Porto.CityPlan.Lot lot)
        {
            const int navy=0x1d3a51, blue=0x356885, seam=0x437993, dark=0x142937;
            const int orange=0xe67836, rubber=0x22252b, sill=0x8b908c, zinc=0xa1acaa;
            const float spring=6.34f,rise=2.18f;
            float w=lot.w,d=lot.d,r=w*.5f;
            float Arch(float x)=>spring+rise*(1-x*x/(r*r));
            Vector3 Normal(float x)=>V(2*rise*x/(r*r),1,0).normalized;

            B(0,.5f,d*.5f,w,1,d,sill);
            B(0,.115f,d*.5f,w+.042f,.23f,d+.042f,0x47545a);
            B(0,1.015f,d*.5f,w+.078f,.064f,d+.078f,navy,Metal);
            B(0,(spring+1)*.5f,d*.5f,w,spring-1,d,blue,Metal);

            // Même courbe pour les deux rives, la couverture et les abouts du bardage.
            const int divisions=48;
            for(int k=0;k<divisions;k++)
            {
                float x0=w*(k/(float)divisions-.5f),x1=w*((k+1)/(float)divisions-.5f);
                float y0=Arch(x0),y1=Arch(x1);
                Vector3 a=V(x0,y0+.105f,-.18f),b=V(x1,y1+.105f,-.18f),back=V(0,0,d+.36f);
                var n0=Normal(x0);var n1=Normal(x1);
                Smooth(a,a+back,b+back,b,n0,n0,n1,n1,navy,Metal);
                if(k%2==0)B(x0,y0+.123f,d*.5f,.056f,.047f,d+.33f,seam,Metal);

                void Gable(float z,float dir,float l,float h,float u,float v)
                {
                    if(u==spring)Tri(V(l,spring,z),V(h,v,z),V(h,spring,z),blue,Metal);
                    else if(v==spring)Tri(V(l,spring,z),V(l,u,z),V(h,spring,z),blue,Metal);
                    else Quad(V(l,spring,z),V(l,u,z),V(h,v,z),V(h,spring,z),blue,Metal);
                    float lip=z+dir*.18f;
                    Quad(V(l,u-.088f,lip),V(l,u+.108f,lip),V(h,v+.108f,lip),V(h,v-.088f,lip),orange,Metal);
                    Quad(V(l,u-.088f,lip),V(h,v-.088f,lip),V(h,v-.088f,z),V(l,u-.088f,z),navy,Metal);
                    float x=(l+h)*.5f,top=Arch(x)-.1f;
                    B(x,(top+1.045f)/2,z+dir*.021f,.048f,top-1.045f,.043f,seam,Metal);
                }
                Gable(0,-1,x0,x1,y0,y1);
                Gable(d,1,x1,x0,y1,y0);
            }
            // Les versants aboutissent à deux longs chéneaux, puis aux descentes d'angle.
            for(int s=-1;s<=1;s+=2)
            {
                B(s*(r+.026f),spring,d*.5f,.182f,.223f,d+.36f,navy,Metal);
                B(s*(r+.065f),spring+.084f,d*.5f,.121f,.064f,d+.36f,zinc,Metal);
                for(int f=0;f<2;f++)
                {
                    float z=f==0?.236f:d-.236f;
                    Shaft(s*(r+.061f),.028f,z,spring-.119f,.065f,.065f,navy,Metal,10);
                    for(int i=0;i<4;i++)
                        Shaft(s*(r+.061f),.386f+1.78f*i,z,.06f,.078f,.078f,zinc,Metal,10);
                }
                for(int i=0;i<30;i++)
                    B(s*(r+.019f),3.62f,d*(i+.5f)/30,.04f,5.14f,.047f,seam,Metal);
                for(int i=0;i<3;i++)
                {
                    float z=d*(i+.5f)/3;
                    B(s*(r+.051f),4.875f,z,.046f,1.41f,3.27f,navy,Metal);
                    B(s*(r+.08f),4.875f,z,.03f,1.226f,3.06f,i==2?0xb98a5e:0x60747e,i==2?Apartment:Gloss);
                    for(int j=-1;j<=1;j++) B(s*(r+.1f),4.875f,z+j*.765f,.043f,1.25f,.044f,dark,Metal);
                    B(s*(r+.086f),4.185f,z,.091f,.082f,3.29f,zinc,Metal);
                }
                float door=s>0?1.66f:d-1.66f;
                B(s*(r+.048f),1.223f,door,.056f,2.446f,1.31f,dark,Metal);
                B(s*(r+.083f),1.161f,door,.026f,2.312f,1.113f,orange,Metal);
                B(s*(r+.103f),1.755f,door,.031f,.466f,.707f,navy,Gloss);
                B(s*(r+.115f),1.081f,door+s*.335f,.06f,.05f,.211f,zinc,Metal);
                B(s*(r+.099f),.172f,door,.02f,.281f,1.082f,sill,Metal);
                for(int i=-1;i<=1;i++)
                    B(s*(r+.046f),3.05f,d*.5f+i*.544f,.059f,.692f,.528f,navy,Metal);
                for(int i=0;i<6;i++)B(s*(r+.092f),2.782f+i*.107f,d*.5f,.092f,.042f,1.594f,zinc,Metal);
            }

            // Bandeaux translucides. Le local de garde côté canal et la baie 2 restent allumés.
            void Clerestory(float x,bool rear,bool warm)
            {
                float z=rear?d:0,dir=rear?1:-1;
                B(x,5.61f,z+dir*.049f,4.776f,1.153f,.071f,dark,Metal);
                float glass=z+dir*.089f;
                float span=rear?-2.29f:2.29f;
                Quad(V(x-span,5.13f,glass),V(x-span,6.07f,glass),V(x+span,6.07f,glass),V(x+span,5.13f,glass),
                    warm?0x73503a:0x2b3b4a,warm?Apartment:Gloss,warm?0xffbc73:0x94aab3);
                for(int j=-2;j<=2;j++)B(x+j*.763f,5.602f,z+dir*.103f,.047f,.966f,.036f,navy,Metal);
                B(x,5.844f,z+dir*.103f,4.639f,.046f,.039f,navy,Metal);
                B(x,5.064f,z+dir*.081f,4.823f,.082f,.129f,zinc,Metal);
            }

            // Marquise suspendue au-dessus des trois quais, bande de rive orange.
            B(0,4.566f,-.974f,w-.667f,.115f,1.976f,navy,Metal);
            B(0,4.538f,-1.952f,w-.623f,.223f,.11f,orange,Metal);
            B(0,4.633f,-1.971f,w-.603f,.051f,.132f,zinc,Metal);
            for(int i=0;i<4;i++)
            {
                float x=(i-1.5f)*5.7f;
                B(x,4.466f,-1,.119f,.103f,1.924f,dark,Metal);
                B(x,5.556f,-.074f,.147f,.429f,.127f,navy,Metal);
                Tube(V(x,5.601f,-.092f),V(x,4.6f,-1.821f),.033f,.033f,zinc,Metal,8);
                B(x,3.732f,d+.064f,.192f,5.368f,.122f,navy,Metal);
            }
            for(int i=0;i<3;i++)
            {
                float x=5.7f*(i-1);
                Clerestory(x,false,i==1);Clerestory(x,true,i==0);
                B(x,4.459f,-1.32f,1.554f,.126f,.258f,Iron,Metal);
                if(i==1)owner.Lights.Lantern(group.TransformPoint(V(x,4.12f,-1.32f)));
                B(x,4.389f,-1.32f,1.41f,.033f,.191f,0xffe6ba,Glow);
                B(x,2.245f,-.056f,4.264f,4.37f,.117f,dark,Metal);
                // Tablier à lames et rangée de hublots.
                for(int j=0;j<7;j++)
                {
                    float y=1.083f+j*.428f;
                    B(x,y,-.105f,3.424f,.404f,.061f,j==6?0x74838b:0xa8b1b2,Metal);
                    B(x,y-.162f,-.138f,3.386f,.024f,.014f,sill,Metal);
                    if(j!=4)continue;
                    for(int p=-1;p<=1;p++)
                    {
                        B(x+p*1.01f,y,-.147f,.857f,.32f,.046f,rubber);
                        B(x+p*1.01f,y,-.173f,.761f,.238f,.021f,i==1?0xb67d48:0x3e5056,i==1?Apartment:Gloss);
                    }
                }
                // Housse de protection et repères réfléchissants.
                B(x,4.066f,-.146f,4.28f,.53f,.182f,rubber);
                B(x,4.364f,-.137f,4.368f,.082f,.232f,blue,Metal);
                B(x,.495f,-.136f,2.672f,.709f,.163f,0x495860,Metal);
                B(x,.817f,-.176f,2.752f,.058f,.133f,zinc,Metal);
                for(int s=-1;s<=1;s+=2)
                {
                    float side=x+s*1.912f;
                    B(side,2.308f,-.151f,.425f,3.034f,.173f,rubber);
                    B(side+s*.182f,2.302f,-.24f,.029f,2.957f,.022f,sill,Metal);
                    B(side,1.647f,-.244f,.103f,1.334f,.016f,orange);
                    B(x+s*1.646f,.52f,-.164f,.393f,.678f,.241f,rubber);
                    for(int k=0;k<4;k++)
                        B(x+s*(1.516f+k*.086f),.52f,-.278f,.038f,.607f,.04f,0x373941);
                    B(side+s*.443f,1.387f,-.126f,.253f,.55f,.152f,dark,Metal);
                    B(side+s*.443f,1.5f,-.224f,.091f,.094f,.053f,i==1?0x8be1b0:0xda7238,Glow);
                    B(side+s*.443f,1.293f,-.224f,.092f,.095f,.053f,sill,Metal);
                }
                // Petits chiffres au pochoir, sans nouvelle police ni panneau publicitaire.
                float n=x+1.664f;
                B(n,4.071f,-.246f,.524f,.45f,.046f,orange,Metal);
                void Mark(float dx,float dy,float width,float height)
                    =>B(n+dx-(i==0?.076f:0),4.071f+dy,-.274f,width,height,.016f,Chalk);
                Mark(.076f,.079f,.042f,.13f);
                Mark(i==1?-.076f:.076f,-.079f,.042f,.13f);
                if(i==0)Mark(.076f,0,.042f,.066f);
                else for(int k=-1;k<=1;k++)Mark(0,.139f*k,.193f,.038f);
                // Contre-façade côté quai, portes de maintenance et prises d'air.
                B(x,1.509f,d+.053f,3.116f,3.018f,.078f,dark,Metal);
                for(int s=-1;s<=1;s+=2)
                {
                    B(x+s*.725f,1.45f,d+.094f,1.416f,2.89f,.036f,navy,Metal);
                    B(x+s*.119f,1.113f,d+.116f,.032f,.333f,.043f,zinc,Metal);
                }
                B(x,2.77f,d+.117f,2.852f,.122f,.034f,orange,Metal);
                B(x,3.765f,d+.054f,2.337f,.816f,.085f,dark,Metal);
                for(int k=0;k<7;k++)
                    B(x,3.455f+k*.104f,d+.102f,2.296f,.057f,.083f,blue,Metal);
            }
        }
    }
}
