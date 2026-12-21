using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Rideau à lames ajourées. Seul le panneau central disparaît aux heures de visite.
        void SupplierShutter(int id)
        {
            var lot=CityPlan.DoorLots[id];
            float span=id==CityPlan.Nursery||id==CityPlan.Tools?2.66f:2.8f;
            int edge=id switch{CityPlan.Blason=>0x365045,CityPlan.Bagagerie=>0x29354c,
                CityPlan.Nursery=>0x497860,_=>0x414e54};
            int band=id switch{CityPlan.Blason=>0xbe9c66,CityPlan.Bagagerie=>0xdf884d,
                CityPlan.Nursery=>0xc2d098,_=>0xe39647};
            Group(lot.name+" · volet métallique",lot.x,lot.z,lot.yaw);
            owner.Gates[id]=group.gameObject;
            Solid(0,1.29f,.03f,span,2.58f,.083f);
            foreach(int s in new[]{-1,1})B(s*(span*.5f-.025f),1.29f,.016f,.071f,2.58f,.093f,edge,Metal);
            B(0,.102f,0,span,.12f,.065f,edge,Metal);
            B(0,.147f,-.041f,span,.019f,.027f,band,Metal);
            for(int j=0;j<24;j++)
            {
                float y=.21f+j*.1f;
                bool vent=j>=9&&j<15;
                B(0,y,.023f,span-.08f,vent?.044f:.094f,.048f,edge,Metal);
                B(0,y+.026f,-.006f,span-.08f,.011f,.012f,j==8||j==15?band:Tone(edge,1.33f),Metal);
                if(vent)
                    for(int k=-4;k<=4;k++)B((k+(j%2==0?.24f:-.24f))*span/9,y+.052f,.02f,.029f,.066f,.048f,edge,Metal);
            }
            foreach(int s in new[]{-1,1})
            {
                B(s*.51f,.257f,-.052f,.29f,.028f,.032f,Brass,Metal);
                for(int i=-1;i<=1;i+=2)B(s*.51f+i*.127f,.232f,-.027f,.029f,.067f,.058f,Iron,Metal);
            }
        }

        // Ancien atelier de brique du boulevard des Forges. Châssis d’acier cintrés.
        void EtageBriqueterie(float eave)
        {
            const int copper=0x567062,cream=0xd1b798,rust=0x955039;
            Panel(V(-6,3.7f,-.014f),V(-6,eave,-.014f),V(6,eave,-.014f),V(6,3.7f,-.014f),3,.74f,FinishType.Brick);
            for(int k=-1;k<=1;k++)
            {
                float x=k*3.75f;
                const float y=5.73f;
                B(x,5.01f,-.107f,3.02f,1.46f,.12f,Ink,Metal);
                B(x,5.04f,-.18f,2.88f,1.36f,.044f,0x4d6264,Apartment);
                for(int n=0;n<20;n++)
                {
                    float a=n*PI/20,b=(n+1)*PI/20;
                    Tri(V(x,y,-.193f),V(x+1.44f*Cos(b),y+.48f*Sin(b),-.193f),
                        V(x+1.44f*Cos(a),y+.48f*Sin(a),-.193f),0x4d6264,Apartment);
                }
                ArchTrim(x,y,1.48f,.53f,-.194f,cream,.076f);
                ArchTrim(x,y,1.44f,.461f,-.227f,Ink,.036f);
                for(int n=-3;n<=3;n++)
                {
                    float h=1.4f+.46f*Sqrt(1-n*n/9f);
                    B(x+n*.48f,4.325f+h*.5f,-.233f,.052f,h,.063f,Ink,Metal);
                }
                foreach(float h in new[]{4.86f,5.72f})B(x,h,-.234f,2.92f,.047f,.063f,Ink,Metal);
                B(x,4.27f,-.18f,3.1f,.132f,.34f,cream);
                B(x,6.29f,-.225f,.185f,.206f,.164f,cream);
            }
            for(int k=0;k<4;k++)
            {
                float x=(k-1.5f)*3.75f;
                B(x,5.26f,-.131f,.393f,3.16f,.257f,rust);
                B(x,6.49f,-.126f,.57f,.117f,.358f,cream);
                B(x,6.81f,-.136f,.491f,.54f,.323f,rust);
                B(x,7.1f,-.136f,.568f,.092f,.4f,copper,Metal);
            }
            B(0,6.84f,-.13f,12.16f,.153f,.46f,copper,Metal);
            B(0,3.789f,-.124f,12.14f,.121f,.389f,copper,Metal);
        }

        // Atelier de bagagerie installé sous un logis à pans de bois.
        void EtageColombages(float eave)
        {
            const int oak=0x5a3b30,ochre=0xce8f53,paint=0x355061;
            B(0,5.19f,-.076f,14,2.92f,.13f,ochre);
            for(int k=-2;k<=2;k++)
            {
                float x=k*2.74f;
                if(k%2==0)
                {
                    B(x,5.26f,-.187f,1.56f,2.06f,.19f,oak);
                    B(x,5.29f,-.29f,1.37f,1.83f,.047f,0x495762,Apartment);
                    B(x,5.27f,-.329f,.066f,1.91f,.052f,Chalk);
                    B(x,5.62f,-.329f,1.37f,.054f,.052f,Chalk);
                    B(x,4.21f,-.237f,1.73f,.111f,.421f,paint);
                    for(int j=-1;j<=1;j+=2)
                    {
                        float u=x+j*1.035f;
                        B(u,5.26f,-.195f,.45f,2.01f,.112f,paint);
                        for(int l=-1;l<=1;l++)B(u+l*.135f,5.26f,-.266f,.117f,1.92f,.037f,0x496570);
                        for(int l=-1;l<=1;l+=2)B(u,5.26f+l*.641f,-.306f,.477f,.069f,.06f,Ink,Metal);
                    }
                }
                else
                {
                    for(int j=-1;j<=1;j+=2)
                    {
                        float dx=j*1.21f;
                        Quad(V(x-dx-.117f,3.92f,-.21f),V(x+dx-.117f,6.49f,-.21f),
                            V(x+dx+.117f,6.49f,-.21f),V(x-dx+.117f,3.92f,-.21f),oak);
                    }
                    B(x,5.21f,-.193f,.117f,2.7f,.118f,oak);
                    B(x,5.21f,-.226f,2.68f,.131f,.082f,oak);
                }
            }
            for(int k=0;k<6;k++)B((k-2.5f)*2.74f,5.2f,-.194f,.188f,2.88f,.174f,oak);
            foreach(float h in new[]{3.86f,eave-.14f})B(0,h,-.184f,14.23f,.193f,.34f,oak);
        }
    }
}
