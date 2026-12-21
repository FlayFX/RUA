using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Quatre scènes fixes vues à travers la vitre. Le seuil et l'enveloppe
        // sont ceux de la façade. Aucun obstacle supplémentaire dans la rue.
        void AgencyWindow(float x,float w,bool jobs)
        {
            const int oak=0xa57a51, paper=0xe7dfcc, green=0x315855, blue=0x355573;
            int accent=jobs?blue:green;
            float span=w-.30f;
            B(x,1.33f,3.537f,span,2.46f,.106f,jobs?0xa8b1ae:green,Display);
            B(x,.51f,3.46f,span,.82f,.064f,jobs?blue:oak);
            B(x,.93f,3.438f,span,.04f,.091f,Iron,Metal);
            if(jobs)
            {
                if(x<0)Reception();
                else WaitingRoom();
            }
            else if(x<0)Diorama();
            else Listings();

            // Meuble bas à portes coulissantes, plinthe en retrait.
            void Cabinet(float cx,float z,float width,float height,float depth)
            {
                B(cx,.152f,z,width-.09f,.104f,depth-.091f,Ink);
                B(cx,.18f+(height-.224f)*.5f,z,width,height-.224f,depth,oak);
                B(cx,height-.022f,z,width+.065f,.044f,depth+.056f,0xc5a476,Display);
                for(int s=-1;s<=1;s+=2)
                {
                    B(cx+s*width*.25f,.19f+(height-.25f)*.5f,z-depth/2-.012f,
                      width*.5f-.022f,height-.25f,.027f,accent,Display);
                    B(cx+s*.094f,height-.147f,z-depth/2-.03f,.091f,.028f,.035f,Brass,Metal);
                }
            }

            void Diorama()
            {
                // Les hauteurs progressent vers le fond pour garder la rue miniature visible.
                Cabinet(x,1.14f,2.89f,.88f,1.35f);
                B(x,.91f,1.14f,2.75f,.06f,1.23f,0x798367,Display);
                B(x,.945f,.934f,2.76f,.012f,.218f,0x4a5352);
                B(x+.063f,.949f,1.331f,.177f,.016f,.804f,0x4a5352);
                for(int i=0;i<3;i++)
                {
                    float u=x-1.019f+i*.374f;
                    float h=i==1?.468f:.38f, top=.94f+h;
                    B(u,.94f+h/2,1.359f,.335f,h,.468f,i==0?0xb78861:paper,Display);
                    B(u-.088f,1.018f,1.118f,.085f,.151f,.016f,green);
                    for(int k=-1;k<=1;k+=2)B(u+.09f*k,top-.108f,1.118f,.098f,.112f,.018f,Ink);
                    Tri(V(u-.167f,top,1.125f),V(u,top+.146f,1.125f),V(u+.167f,top,1.125f),paper,Display);
                    Tri(V(u+.167f,top,1.593f),V(u,top+.146f,1.593f),V(u-.167f,top,1.593f),paper,Display);
                    for(int k=-1;k<=1;k+=2)
                    {
                        float front=k==1?1.102f:1.616f,back=2.718f-front;
                        Quad(V(u+k*.181f,top-.012f,front),V(u,top+.153f,front),
                             V(u,top+.153f,back),V(u+k*.181f,top-.012f,back),0x955841,Display);
                    }
                }
                for(int i=0;i<2;i++)
                {
                    float u=x+.462f+i*.478f;
                    int floors=5-i*2;
                    B(u,.94f+floors*.076f,1.36f,.442f,floors*.152f,.47f,paper,Display);
                    for(int j=0;j<floors;j++)
                    {
                        B(u,1.017f+j*.152f,1.116f,.357f,.087f,.025f,Iron);
                        B(u,1.088f+j*.152f,1.348f,.467f,.027f,.535f,0xb4a48f,Display);
                    }
                }
                foreach(float dx in new[]{-1.16f,-.91f,-.27f,.49f,.735f,1.08f})
                {
                    float h=.22f+.065f*Cos(dx*4);
                    Shaft(x+dx,.94f,.694f,h,.018f,.012f,Soil);
                    Oval(V(x+dx,.94f+h,.694f),V(.086f,.118f,.086f),0x537855,Display);
                }
                // Grande clé en relief au-dessus de la maquette.
                for(int j=0;j<24;j++)
                {
                    Vector3 Ring(float k)=>V(x-.572f+.283f*Cos(k*PI/12),1.939f+.283f*Sin(k*PI/12),3.446f);
                    Tube(Ring(j-.108f),Ring(j+1.108f),.049f,.049f,0xe6bf78,Display,10,false);
                }
                B(x+.278f,1.939f,3.446f,1.128f,.095f,.086f,0xe6bf78,Display);
                for(int j=0;j<2;j++)B(x+.765f-.229f*j,1.824f,3.446f,.104f,.188f,.086f,0xe6bf78,Display);
            }

            void Listings()
            {
                // Six annonces sur filins tendus du plafond au meuble.
                Cabinet(x,.61f,3.19f,.638f,.627f);
                for(int col=-1;col<=1;col++)
                {
                    float u=x+col*1.014f;
                    for(int side=-1;side<=1;side+=2)
                        Shaft(u+side*.387f,.638f,.443f,1.922f,.008f,.008f,Chrome,Metal,8);
                    for(int row=0;row<2;row++)
                    {
                        float y=1.159f+row*.796f;
                        B(u,y,.443f,.878f,.671f,.037f,Brass,Metal);
                        B(u,y,.422f,.849f,.648f,.012f,paper,Display);
                        Quad(V(u-.381f,y-.1f,.414f),V(u-.381f,y+.279f,.414f),V(u+.381f,y+.279f,.414f),
                             V(u+.381f,y-.1f,.414f),0x647b70,Display,row==1?0x8faaa9:0xc09674);
                        float p=u+col*.068f;
                        B(p,y-.004f,.405f,.412f,.198f,.012f,0xc6b191,Display);
                        if((row+col)%2==0)
                            Tri(V(p-.244f,y+.09f,.396f),V(p,y+.235f,.396f),V(p+.244f,y+.09f,.396f),0x814531,Display);
                        else B(p,y+.111f,.398f,.457f,.04f,.015f,Ink);
                        for(int i=-1;i<=1;i++)B(p+.138f*i,y,.393f,.077f,.108f,.017f,Ink);
                        B(u-.152f,y-.176f,.411f,.46f,.036f,.013f,green);
                        B(u-.216f,y-.243f,.411f,.33f,.024f,.013f,Iron);
                        B(u+.276f,y-.211f,.41f,.193f,.071f,.013f,row==col?0x964e3c:green);
                    }
                }
                Planter(x+1.312f,.1f,2.394f,.268f,0);
            }

            void Reception()
            {
                // Comptoir, poste informatique et dossiers des candidats.
                Cabinet(x,1.02f,3.09f,1.015f,.79f);
                B(x-.58f,1.036f,1.08f,.386f,.042f,.202f,Iron,Metal);
                Shaft(x-.58f,1.056f,1.08f,.186f,.036f,.029f,Iron,Metal);
                B(x-.58f,1.397f,1.046f,.732f,.415f,.068f,Ink);
                B(x-.58f,1.402f,1.009f,.668f,.355f,.008f,0x90adbd,Display);
                B(x-.58f,1.395f,1.002f,.522f,.285f,.01f,paper,Display);
                Oval(V(x-.749f,1.439f,.994f),V(.047f,.061f,.008f),blue,Display);
                Oval(V(x-.749f,1.35f,.994f),V(.079f,.041f,.008f),blue,Display);
                for(int j=0;j<4;j++)
                    B(x-.493f,1.472f-j*.05f,.995f,.233f-j*.02f,.018f,.008f,Iron);
                B(x-.583f,1.029f,.806f,.502f,.028f,.141f,Iron);
                Oval(V(x-.219f,1.036f,.843f),V(.039f,.023f,.058f),Ink);
                for(int j=0;j<3;j++)
                {
                    B(x+.319f,1.041f+.05f*j,.946f,.344f,.039f,.272f,paper,Display);
                    B(x+.319f,1.065f+.05f*j,.946f,.354f,.011f,.281f,j==1?0xa04f3d:blue);
                }
                Planter(x+1.213f,1.015f,1.002f,.145f,0);
                // Fauteuil derrière le comptoir, puis étagères d'archives sur le mur.
                Shaft(x-.532f,.1f,1.929f,.483f,.141f,.049f,Iron,Metal);
                B(x-.532f,.618f,1.929f,.567f,.105f,.522f,blue);
                B(x-.532f,.989f,2.167f,.538f,.73f,.111f,Ink);
                Cabinet(x,3.124f,3.397f,.899f,.552f);
                for(int j=0;j<3;j++)
                {
                    float u=x+.518f+.34f*j;
                    for(int i=0;i<4;i++)
                    {
                        int c=(i+j)%3==0?blue:0x775041;
                        B(u+i*.079f,.899f+.159f,3.061f,.073f,.318f,.291f,c,Display);
                        B(u+i*.079f,1.128f,2.911f,.053f,.111f,.012f,paper,Display);
                    }
                }
                float cx=x+.835f;
                Tube(V(cx,1.88f,3.482f),V(cx,1.88f,3.399f),.373f,.373f,Ink,Metal,36);
                Tube(V(cx,1.88f,3.399f),V(cx,1.88f,3.383f),.339f,.339f,paper,Display,36);
                for(int i=0;i<12;i++)
                    B(cx+.297f*Cos(i*PI/6),1.88f+.297f*Sin(i*PI/6),3.375f,.021f,.021f,.017f,Ink);
                Tube(V(cx,1.88f,3.384f),V(cx,1.88f,3.319f),.033f,.033f,Brass,Metal,16);
                owner.Clock=group.TransformPoint(V(cx,1.88f,3.36f));
            }

            void WaitingRoom()
            {
                // Trois sièges reliés par une seule traverse en métal.
                float bx=x-.343f;
                B(bx,.444f,1.592f,2.051f,.092f,.096f,Iron,Metal);
                for(int s=-1;s<=1;s+=2)
                {
                    float u=bx+s*.844f;
                    Shaft(u,.138f,1.592f,.318f,.038f,.036f,Iron,Metal);
                    Tube(V(u,.138f,1.312f),V(u,.138f,1.891f),.038f,.038f,Iron,Metal,14);
                }
                for(int j=-1;j<=1;j++)
                {
                    float u=bx+j*.68f;
                    int fabric=j==0?0xb47e40:blue;
                    B(u,.543f,1.592f,.552f,.103f,.468f,fabric,Display);
                    Tube(V(u-.276f,.543f,1.359f),V(u+.276f,.543f,1.359f),.051f,.051f,fabric,Display,16);
                    B(u,.828f,1.843f,.552f,.494f,.096f,fabric,Display);
                    Tube(V(u-.276f,1.075f,1.843f),V(u+.276f,1.075f,1.843f),.048f,.048f,fabric,Display,16);
                    for(int k=-1;k<=1;k+=2)
                        Tube(V(u+k*.211f,.452f,1.592f),V(u+k*.211f,.952f,1.916f),.022f,.022f,Iron,Metal);
                }
                Planter(x+1.363f,.1f,1.461f,.301f,0);
                // Panneau d'offres en liège, fiches punaisées à hauteurs différentes.
                B(bx,1.787f,3.427f,2.94f,1.154f,.079f,Iron);
                B(bx,1.787f,3.38f,2.862f,1.079f,.028f,0x8d6547,Display);
                for(int i=0;i<5;i++)
                {
                    float u=bx+(i-2)*.546f,y=1.80f+Cos(i*4)*.074f;
                    B(u,y,3.346f,.428f,.646f,.032f,paper,Display);
                    B(u,y+.201f,3.326f,.363f,.074f,.012f,i%2==0?blue:0x9e5a36);
                    int rows=i%3+3;
                    for(int j=0;j<rows;j++)
                        B(u-.013f*j,y+.072f-j*.066f,3.326f,.318f-j*.026f,.019f,.012f,Iron);
                    Oval(V(u,y+.281f,3.319f),Vector3.one*.021f,0xb1432b,Metal);
                }
            }
        }
    }
}
