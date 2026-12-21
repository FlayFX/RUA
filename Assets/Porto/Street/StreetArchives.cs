using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Le zéro local est le seuil sous l'horloge. Deux travées encadrent l'axe de l'accueil.
        void ArchivesOuvertes(CityPlan.Lot lot)
        {
            const int vert=0x294840, pin=0x18372f, laiton=0xc09051, noyer=0x623e30, chene=0xa36540,
                miel=0xc58b59, creme=0xe4d7b8, papier=0xefe1bd, brique=0x973f32, ombre=0x33231e,
                cuir=0x754036, lait=0xffeabb;
            float bord=lot.w*.5f;
            int[] sens={-1,1};

            void Mur(float x,float y,float z,float w,float h,float d,int teinte)
            {
                B(x,y,z,w,h,d,teinte);
                Solid(x,y,z,w,h,d);
            }

            Mur(0,3.51f,4,lot.w,.16f,8,creme);
            Mur(0,1.72f,7.89f,lot.w,3.44f,.22f,vert);
            Mur(0,3.05f,.03f,lot.w,1.1f,.29f,vert);
            B(0,3.38f,-.136f,lot.w,.082f,.09f,laiton,Metal);
            B(0,2.54f,-.126f,lot.w,.083f,.09f,pin);
            Solid(0,0,4,lot.w,.08f,8);
            for(int j=0;j<40;j++)
                B(0,.02f,.1f+j*.2f,lot.w,.04f,.2f,Tone(chene,1.09f+.05f*Sin(j*3.3f)));
            B(0,.042f,3.17f,2.32f,.004f,5.56f,brique);
            foreach(int s in sens)
            {
                B(s*1.055f,.045f,3.17f,.031f,.002f,5.56f,miel);
                B(0,.045f,3.17f+s*2.66f,2.11f,.002f,.031f,miel);
                Mur(s*(bord-.11f),1.72f,4,.22f,3.44f,8,creme);

                // Menuiseries des deux baies et livre ouvert en laiton sous la corniche.
                Solid(s*4.28f,1.25f,.03f,5.84f,2.5f,.22f);
                B(s*4.28f,.32f,.03f,5.84f,.64f,.22f,vert);
                B(s*4.28f,.645f,.03f,5.84f,.07f,.305f,creme);
                B(s*6.76f,1.56f,.03f,.88f,1.88f,.22f,vert);
                B(s*3.89f,2.08f,.03f,4.94f,.06f,.12f,pin);
                for(int i=0;i<=6;i++)
                    B(s*(1.45f+i*.81f),1.56f,.03f,i%3==0?.18f:.045f,1.88f,.16f,pin);
                if(shopGlass)
                {
                    float x=s*3.88f;
                    var a=V(x-2.43f,.64f,.035f); var b=V(x-2.43f,2.5f,.035f);
                    var c=V(x+2.43f,2.5f,.035f); var d=V(x+2.43f,.64f,.035f);
                    Quad(a,b,c,d,creme,FinishType.StoreGlass);
                    Quad(d,c,b,a,creme,FinishType.StoreGlass);
                }
                Tube(V(0,2.799f,-.137f),V(.45f*s,2.915f,-.137f),.021f,.021f,laiton,Metal);
                var p=V(0,2.861f,-.14f); var q=V(.403f*s,2.976f,-.14f);
                var haut=Vector3.up*.269f;
                if(s>0)Quad(p,p+haut,q+haut,q,papier,Display);
                else Quad(q,q+haut,p+haut,p,papier,Display);

                Rayons(s);
                Lecture(s*3.63f);
                B(s*1.825f,3.34f,4,.154f,.183f,7.64f,noyer);
                for(int i=0;i<2;i++)
                    Suspension(s*3.63f,1.48f+i*3.45f);
                owner.Lights.Showcase(group.TransformPoint(V(s*3.63f,2.88f,1.48f)),group.forward*.68f,false);
            }
            Suspension(0,4.93f);
            owner.Lights.Lantern(group.TransformPoint(V(0,2.747f,4.93f)));
            Accueil();

            void Suspension(float x,float z)
            {
                Shaft(x,3.047f,z,.383f,.014f,.014f,noyer,Metal);
                Shaft(x,3.002f,z,.113f,.174f,.065f,laiton,Metal,24);
                Oval(V(x,2.961f,z),V(.219f,.142f,.219f),lait,Glow,16);
            }

            // Les boîtes de conservation alternent avec les registres reliés.
            void Rayons(int s)
            {
                int[] teintes={0xb1936e,0x72827a,0xc4a479,0x937045,0x8d5941,0x405563};
                Solid(s*6.64f,1.4f,3.14f,.68f,2.8f,5.62f);
                B(s*6.925f,1.45f,3.14f,.105f,2.7f,5.62f,ombre);
                B(s*6.64f,.328f,3.14f,.66f,.576f,5.62f,noyer);
                B(s*6.64f,2.766f,3.14f,.68f,.067f,5.62f,chene);
                for(int j=0;j<=4;j++)
                    B(s*6.64f,1.661f,.37f+1.385f*j,.65f,2.14f,.069f,chene);
                for(int i=0;i<4;i++)
                {
                    float y=.62f+i*.526f;
                    B(s*6.64f,y,3.14f,.674f,.053f,5.62f,chene);
                    for(int j=0;j<4;j++)
                    {
                        bool livres=(j+i+s+1)%3==0;
                        int n=livres?8:5;
                        float largeur=1.285f/n;
                        for(int k=0;k<n;k++)
                        {
                            if(k==n-1 && (j+i)%3==0)break;
                            float z=.418f+1.385f*j+(k+.5f)*largeur;
                            int id=(j*17+i*7+k+5*s+5);
                            int ton=teintes[(livres?id:i+j+id/4)%teintes.Length];
                            float h=livres?.375f+.051f*Sin(id):.43f;
                            float x=6.345f+.018f*Cos(id*4);
                            B(s*(x+.229f),y+.027f+h/2,z,.458f,h,largeur-.009f,ton);
                            B(s*(x-.003f),y+h*.76f,z,.007f,livres?.03f:.105f,largeur*.71f,livres?laiton:papier);
                            if(!livres)
                                B(s*(x-.004f),y+.128f,z,.01f,.029f,.071f,ombre);
                        }
                    }
                }
            }

            void Lecture(float x)
            {
                const float z=3.28f;
                Solid(x,.59f,z,2.96f,1.1f,2.52f);
                B(x,.78f,z,2.96f,.094f,1.284f,chene);
                B(x,.702f,z,2.813f,.081f,1.151f,noyer);
                B(x,.829f,z,2.795f,.005f,1.143f,vert);
                foreach(int s in sens)
                {
                    B(x,.811f,z+s*.643f,2.95f,.012f,.008f,miel);
                    float centre=x+s*.724f;
                    Lampe(centre,.832f,z);
                    foreach(int t in sens)
                    {
                        Shaft(x+s*1.32f,.04f,z+t*.483f,.67f,.048f,.068f,noyer);
                        Shaft(x+s*1.32f,.04f,z+t*.483f,.067f,.053f,.055f,laiton,Metal);
                        Chaise(centre,z+t*(t==s?.945f:.887f),t);
                        if(t==s && x*s<0)
                            Registre(centre,.832f,z+t*.34f);
                        else if(t*s<0)
                        {
                            // Chemise à rabats et cote collée.
                            B(centre,.854f,z+t*.338f,.297f,.044f,.374f,papier);
                            B(centre,.882f,z+t*.338f,.314f,.012f,.389f,x*s<0?miel:cuir);
                            B(centre,.89f,z+t*.264f,.126f,.005f,.071f,creme);
                            B(centre,.892f,z+t*.434f,.314f,.007f,.019f,ombre);
                        }
                    }
                }
            }

            void Chaise(float x,float z,int face)
            {
                foreach(int s in sens)
                {
                    foreach(int t in sens)
                        Tube(V(x+s*.221f,.04f,z+t*.217f),V(x+s*.182f,.468f,z+t*.176f),
                            .018f,.028f,noyer,Clay,8);
                    Tube(V(x+s*.185f,.445f,z+face*.177f),V(x+s*.205f,1.011f,z+face*.239f),
                        .023f,.021f,noyer);
                }
                B(x,.461f,z,.477f,.047f,.461f,noyer);
                Oval(V(x,.494f,z),V(.263f,.059f,.234f),cuir,Clay,12);
                B(x,.847f,z+face*.222f,.477f,.275f,.062f,cuir);
                Tube(V(x-.248f,1,z+face*.236f),V(x+.248f,1,z+face*.236f),.034f,.034f,noyer,Clay,12);
            }

            // Abat-jour en verre vert cintré sur une tige de laiton.
            void Lampe(float x,float y,float z)
            {
                Shaft(x,y,z,.028f,.114f,.088f,laiton,Metal,20);
                Shaft(x,y+.027f,z,.294f,.017f,.011f,laiton,Metal);
                Tube(V(x-.149f,y+.296f,z),V(x+.149f,y+.296f,z),.025f,.025f,lait,Glow,12);
                foreach(int s in sens)
                    Tube(V(x+s*.18f,y+.351f,z),V(x,y+.212f,z),.009f,.009f,laiton,Metal);
                for(int i=0;i<10;i++)
                {
                    Vector3 Rebord(float u,int k)
                    {
                        float a=k*PI/10;
                        return V(x+u,y+.323f+.078f*Sin(a),z+.095f*Cos(a));
                    }
                    const float w=.169f;
                    Quad(Rebord(-w,i),Rebord(w,i),Rebord(w,i+1),Rebord(-w,i+1),0x197356,Gloss);
                    Tri(V(x+w,y+.323f,z),Rebord(w,i+1),Rebord(w,i),0x176149,Gloss);
                    Tri(V(x-w,y+.323f,z),Rebord(-w,i),Rebord(-w,i+1),0x176149,Gloss);
                }
            }

            void Registre(float x,float y,float z)
            {
                B(x,y+.012f,z,.542f,.024f,.388f,cuir);
                foreach(int s in sens)
                {
                    B(x+s*.128f,y+.041f,z,.251f,.038f,.364f,creme);
                    float l=x+s*.008f,r=x+s*.254f;
                    var a=V(l,y+.067f,z-.184f); var b=V(l,y+.067f,z+.184f);
                    var c=V(r,y+.094f,z+.184f); var d=V(r,y+.094f,z-.184f);
                    if(s>0)Quad(a,b,c,d,papier);
                    else Quad(d,c,b,a,papier);
                    for(int i=0;i<6;i++)
                    {
                        float ligne=z-.112f+i*.046f;
                        Tube(V(x+s*.038f,y+.071f,ligne),V(x+s*.215f,y+.091f,ligne),
                            .003f,.003f,i==5?brique:0x937858,Clay,5,false);
                    }
                }
                B(x,y+.069f,z-.029f,.015f,.005f,.439f,brique);
            }

            void Accueil()
            {
                // Le personnel garde un couloir privé derrière la banque, au droit du plan.
                Solid(0,1.11f,6.975f,lot.w,2.14f,2.05f);
                B(0,.524f,6.251f,4.43f,.968f,.532f,pin);
                B(0,1.053f,6.266f,4.562f,.09f,.632f,chene);
                B(0,.97f,5.976f,4.439f,.021f,.039f,laiton,Metal);
                B(0,.124f,5.97f,4.43f,.168f,.04f,noyer);
                for(int i=-3;i<=3;i++)
                {
                    B(i*.61f,.584f,5.978f,.546f,.654f,.028f,vert);
                    B(i*.61f,.584f,5.959f,.491f,.592f,.012f,0x233e36);
                }
                Registre(.546f,1.098f,6.231f);
                Lampe(-1.546f,1.098f,6.255f);
                Shaft(-.53f,1.098f,6.125f,.032f,.096f,.093f,ombre,Gloss);
                Oval(V(-.53f,1.126f,6.125f),V(.084f,.079f,.084f),laiton,Metal,16);
                Shaft(-.53f,1.199f,6.125f,.025f,.009f,.021f,laiton,Metal);
                foreach(int s in sens)
                {
                    // Meubles à plans, petits fichiers en partie haute et rouleaux en attente.
                    float cx=s*4.58f;
                    B(cx,.448f,6.393f,4.716f,.816f,.806f,noyer);
                    B(cx,.892f,6.393f,4.716f,.072f,.886f,chene);
                    B(cx,1.794f,7.551f,4.382f,2.937f,.428f,noyer);
                    B(cx,3.219f,7.537f,4.495f,.133f,.515f,chene);
                    for(int i=0;i<4;i++)
                    {
                        for(int j=0;j<3;j++)
                        {
                            float x=cx+1.526f*(j-1), y=.206f+.175f*i;
                            B(x,y,5.98f,1.493f,.153f,.043f,chene);
                            B(x,y,5.944f,.236f,.027f,.055f,laiton,Metal);
                        }
                        for(int j=0;j<7;j++)
                        {
                            float x=cx+.613f*(j-3),y=1.169f+i*.562f;
                            B(x,y,7.326f,.588f,.536f,.062f,Tone(chene,.9f+.09f*Sin(i+j*8+s)));
                            B(x,y+.052f,7.286f,.238f,.109f,.026f,laiton,Metal);
                            B(x,y+.052f,7.269f,.203f,.078f,.01f,papier);
                            B(x,y-.097f,7.242f,.139f,.043f,.112f,ombre,Metal);
                        }
                    }
                    B(cx,.934f,6.371f,1.168f,.012f,.674f,creme);
                    for(int k=0;k<3;k++)
                    {
                        float z=6.186f+.157f*k;
                        float x=cx+s*1.351f;
                        Tube(V(x-.392f,.989f,z),V(x+.39f,.989f,z),.061f,.061f,papier,Clay,16);
                        Tube(V(x-.049f,.989f,z),V(x+.051f,.989f,z),.065f,.065f,cuir,Clay,16);
                    }
                }
                Cadastre();
            }

            // Gravure du quartier, à jour lorsque les bâtiments ou les routes se déplacent.
            void Cadastre()
            {
                const float e=.016f,cy=2.041f;
                B(0,cy,7.681f,3.851f,2.556f,.165f,noyer);
                B(0,cy,7.578f,3.693f,2.415f,.048f,laiton,Metal);
                B(0,cy,7.541f,3.596f,2.326f,.045f,papier);
                void Rue(Vector4 r)=>B((r.z+r.y)*.5f*e,cy+r.x*e,7.514f,(r.z-r.y)*e,r.w*e,.006f,0xc0a377);
                void Parcelle(Rect rect,int teinte)=>B(rect.center.x*e,cy+rect.center.y*e,7.497f,
                    rect.width*e,rect.height*e,.007f,teinte);
                foreach(var r in CityPlan.EastWest)Rue(r);
                Rue(CityPlan.StationLane);
                foreach(var r in CityPlan.NorthSouth)
                    B(r.x*e,cy+(r.z+r.y)*.5f*e,7.51f,r.w*e,(r.z-r.y)*e,.006f,0xc0a377);
                foreach(var sentier in CityPlan.QuayPaths)
                    B(sentier.x*e,cy+(sentier.z+sentier.y)*.5f*e,7.511f,.017f,(sentier.z-sentier.y)*e,.004f,0xd5ba87);
                foreach(int cote in sens)
                    B(0,cy+cote*CityPlan.Towpath*e,7.489f,2*CityPlan.X*e,.023f,.004f,0x4f8186);
                foreach(var jardin in CityPlan.Gardens)
                    B((jardin.west+jardin.east)*.5f*e,cy+(jardin.south+jardin.north)*.5f*e,
                        7.504f,(jardin.east-jardin.west)*e,(jardin.north-jardin.south)*e,.006f,0x899068);
                Parcelle(CityPlan.GrandJardin,0x899068);
                Parcelle(CityPlan.Hangar,vert);
                Parcelle(CityPlan.Annex,0x926649);
                B(-11.36f*e,cy+8.46f*e,7.491f,3.58f*e,3.58f*e,.004f,0x4f8186);
                foreach(var adresse in CityPlan.Lots)
                {
                    var p=adresse.Center;
                    B(p.x*e,cy+p.z*e,7.497f,adresse.Width*e,adresse.Depth*e,.007f,
                        adresse.name==lot.name?brique:adresse.kind==CityPlan.Kind.Public?vert:0x926649);
                }
                foreach(int s in sens)
                {
                    B(0,cy+s*1.138f,7.492f,3.424f,.011f,.011f,noyer);
                    B(s*1.712f,cy,7.492f,.011f,2.287f,.011f,noyer);
                }
                const float x=-1.53f,y=cy+.847f,z=7.484f;
                Tri(V(x-.05f,y,z),V(x,y+.187f,z),V(x+.05f,y,z),brique);
                Tri(V(x+.05f,y,z),V(x,y-.135f,z),V(x-.05f,y,z),pin);
                B(x,y,z-.01f,.211f,.013f,.015f,pin);
            }
        }
    }
}
