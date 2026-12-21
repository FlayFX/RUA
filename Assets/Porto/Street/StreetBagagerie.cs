using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Le Casse · bagagerie. L'allée centrale est libre de la rue au comptoir.
        void Bagagerie(CityPlan.Lot lot)
        {
            const int ink=0x193149, slate=0x254b61, timber=0xb77c49, oak=0xe0b77c, tan=0x995331,
                orange=0xf59933, canvas=0xf0dfc2, strap=0x302d32, chrome=0xb4bfc3, light=0xffebc5;
            int[] paints={0xcb4c32,0x3e887c,0x416b9c,0xe9ac32,0x813745,0x729344,0xae6740};
            var up=Vector3.up;
            var right=Vector3.right;
            void Wall(float x,float y,float z,float w,float h,float d,int c)
            {
                B(x,y,z,w,h,d,c);
                Solid(x,y,z,w,h,d);
            }
            void Plank(Vector3 p,Vector3 axis,float w,float h,float d,int c,FinishType m=Clay)
            {
                B(p.x,p.y,p.z,axis.x==0?d:w,h,axis.x==0?w:d,c,m);
            }

            // Coque à coins arrondis. Quatre profils forment la courbure du bord.
            void Shell(Vector3 p,Vector3 axis,float w,float h,float d,float r,int c,FinishType mat)
            {
                var front=Vector3.Cross(up,axis);
                float bevel=Min(r*.42f,d*.24f);
                Vector3 Normal(int i)
                {
                    float a=PI*.5f*((i%20)/5+(i%5)*.25f);
                    return axis*Cos(a)+up*Sin(a);
                }
                Vector3 Corner(int i)
                {
                    int k=i%20;
                    return p+axis*((k<5||k>=15)?w*.5f-r:r-w*.5f)+up*(k<10?h*.5f-r:r-h*.5f);
                }
                for(int i=0;i<20;i++)
                {
                    var a=Normal(i);var b=Normal(i+1);
                    var u=Corner(i)+a*r;var v=Corner(i+1)+b*r;
                    var lift=front*(d*.5f-bevel);
                    var top=front*d*.5f;
                    var ub=u-a*bevel;var vb=v-b*bevel;
                    var na=(a+front).normalized;var nb=(b+front).normalized;
                    var ma=(a-front).normalized;var mb=(b-front).normalized;
                    Tri(p+top,vb+top,ub+top,c,mat);
                    Smooth(ub+top,vb+top,v+lift,u+lift,na,nb,b,a,c,mat);
                    Smooth(u+lift,v+lift,v-lift,u-lift,a,b,b,a,c,mat);
                    Smooth(u-lift,v-lift,vb-top,ub-top,a,b,mb,ma,c,mat);
                    Tri(p-top,ub-top,vb-top,c,mat);
                }
            }

            void Suitcase(Vector3 basePoint,Vector3 axis,int color,float h,bool raised)
            {
                var outwards=Vector3.Cross(up,axis);
                float w=h*.69f,d=h*.46f;
                var p=basePoint+up*(.071f+h*.5f);
                var face=p+outwards*(d*.5f);
                Shell(p,axis,w,h,d,.063f,color,Gloss);
                int trim=Tone(color,.74f);
                Shell(p,axis,w+.007f,h+.008f,.031f,.062f,strap,Metal);
                for(int j=-2;j<=2;j++)
                    Plank(face+axis*(j*w*.157f),axis,.017f,h*.74f,.013f,trim);
                Plank(face+up*h*.237f,axis,.123f,.056f,.019f,strap);
                Plank(face+up*h*.237f+outwards*.011f,axis,.078f,.018f,.009f,chrome,Metal);
                var t=p+up*h*.5f-outwards*d*.28f;
                float extension=raised?.25f:.039f;
                for(int side=-1;side<=1;side+=2)
                {
                    var peg=t+axis*(side*.103f);
                    Tube(peg,peg+up*extension,.012f,.012f,chrome,Metal,8,false);
                    for(int k=-1;k<=1;k+=2)
                    {
                        var wheel=basePoint+axis*(side*(w*.5f-.055f))+outwards*(k*d*.31f)+up*.038f;
                        Tube(wheel-axis*.022f,wheel+axis*.022f,.038f,.038f,strap,Clay,10);
                    }
                }
                Plank(t+up*extension,axis,.235f,.031f,.035f,strap);
            }

            void Duffle(Vector3 basePoint,Vector3 axis,int color,int tape)
            {
                var f=Vector3.Cross(up,axis);
                var p=basePoint+up*.187f;
                Tube(p-axis*.31f,p+axis*.31f,.19f,.19f,color,Clay,20);
                for(int side=-1;side<=1;side+=2)
                {
                    var end=p+axis*(side*.31f);
                    var band=p+axis*(side*.173f);
                    Tube(end,end+axis*(side*.041f),.19f,.153f,Tone(color,.8f),Clay,20);
                    Tube(end,end+axis*(side*.014f),.194f,.19f,strap,Clay,20,false);
                    Tube(band-axis*.024f,band+axis*.024f,.194f,.194f,tape,Clay,20,false);
                    var tip=band+up*.161f;
                    var grip=p+axis*(side*.071f)+up*.32f;
                    Tube(tip+f*.072f,grip,.018f,.017f,tape,Clay,8);
                    Tube(tip-f*.072f,grip,.018f,.017f,tape,Clay,8);
                }
                Tube(p-axis*.086f+up*.32f,p+axis*.086f+up*.32f,.022f,.022f,strap,Clay,10);
                var pocket=p+f*.177f;
                Shell(pocket,axis,.263f,.159f,.072f,.029f,Tone(color,.82f),Clay);
                Plank(pocket+f*.038f+up*.047f,axis,.224f,.014f,.014f,tape);
                Plank(pocket+f*.043f+up*.024f+axis*.085f,axis,.013f,.043f,.012f,chrome,Metal);
            }

            // Mannequin sur pied avec sacoche en bandoulière.
            void Bust(float x,int coat,int bag)
            {
                const float z=.88f;
                Shaft(x,.26f,z,.053f,.29f,.29f,ink,Metal,22);
                Shaft(x,.313f,z,.59f,.037f,.037f,chrome,Metal);
                var p=V(x,1.25f,z);
                Oval(p,V(.291f,.447f,.17f),coat,Clay,18);
                Oval(p+up*.206f,V(.349f,.155f,.17f),coat,Clay,16);
                Shaft(x,1.52f,z,.214f,.085f,.072f,oak);
                Oval(p+up*.624f,V(.126f,.17f,.121f),oak,Clay,18);
                Tube(p+V(-.21f,.329f,-.075f),p+V(.073f,-.046f,-.201f),.029f,.029f,strap);
                Tube(p+V(.071f,-.042f,-.201f),p+V(.24f,-.168f,-.104f),.029f,.029f,strap);
                Shell(p+V(.117f,-.108f,-.179f),right,.36f,.191f,.132f,.047f,bag,Clay);
                B(x+.117f,1.17f,z-.246f,.294f,.018f,.011f,strap);
                B(x+.192f,1.147f,z-.255f,.014f,.041f,.019f,chrome,Metal);
            }

            void Emblem(float x,float y,float z,float scale)
            {
                var p=V(x,y,z);
                Shell(p,right,scale,.331f*scale,.065f,.09f*scale,orange,Display);
                for(int s=-1;s<=1;s+=2)
                {
                    B(x+s*.26f*scale,y,z-.038f,.061f*scale,.33f*scale,.017f,ink);
                    B(x+s*.15f*scale,y+.222f*scale,z,.038f*scale,.14f*scale,.037f,orange,Display);
                }
                B(x,y+.29f*scale,z,.339f*scale,.033f*scale,.039f,orange,Display);
            }

            const float desk=6.70f;
            Wall(0,0,lot.d*.5f,lot.w,.08f,lot.d,0xbb926d);
            ShopWall(0,3.52f,lot.d*.5f,lot.w,.16f,lot.d,0xe4d9bd,0xe5e5e4,Vector3.down);
            ShopWall(0,1.74f,lot.d-.10f,lot.w,3.45f,.2f,ink,0xa8a9a9,Vector3.back);
            ShopWall(0,3.1f,.10f,lot.w,1,.20f,ink,0x353637,Vector3.forward);

            // Plancher et tapis cousu en retrait de la grille.
            for(int j=-11;j<=11;j++)
            {
                float x=j*.46f;
                B(x,.041f,3.42f,.009f,.003f,6.46f,0x8a6448);
                for(int n=0;n<3;n++)
                {
                    float z=.48f+((j+12)%3)*.64f+2.22f*n;
                    B(x+.23f,.041f,z,.448f,.003f,.011f,0x8a6448);
                }
            }
            B(0,.047f,3.49f,3.02f,.012f,6.36f,ink);
            B(0,.054f,3.48f,2.7f,.006f,6.18f,slate);
            for(int j=0;j<8;j++)
                B(0,.058f,.51f+j*.046f,2.6f,.003f,.021f,ink);

            // Un seul symbole sur le bandeau, deux vitrines donnant sur l'allée.
            B(0,3.08f,-.067f,lot.w,.84f,.151f,ink);
            B(0,3.50f,-.106f,lot.w,.084f,.336f,slate,Metal);
            B(0,2.65f,-.313f,3.42f,.08f,.74f,slate,Metal);
            B(0,2.652f,-.689f,3.42f,.051f,.022f,orange,Display);
            B(0,2.617f,-.27f,2.89f,.034f,.15f,light,Glow);
            Emblem(0,3.009f,-.20f,1.24f);
            for(int s=-1;s<=1;s+=2)
            {
                float bx=s*4.2f;
                ShopWall(s*6.9f,1.73f,5,.2f,3.46f,10,ink,0xa8a9a9,Vector3.left*s);
                Solid(bx,1.31f,.1f,5.6f,2.62f,.2f);
                B(bx,.122f,.09f,5.60f,.246f,.183f,slate);
                B(bx,.266f,.075f,5.6f,.051f,.221f,timber);
                B(bx,2.565f,.069f,5.6f,.093f,.21f,ink,Metal);
                B(s*1.491f,1.34f,.054f,.182f,2.68f,.243f,ink);
                B(s*1.49f,1.356f,-.074f,.044f,2.59f,.022f,orange,Metal);
                B(s*6.834f,1.364f,.034f,.32f,2.721f,.236f,ink);
                B(s*5.054f,1.34f,.074f,.073f,2.68f,.209f,ink,Metal);
                for(int r=0;r<3;r++)
                {
                    float w=5.56f-r*.48f;
                    B(s*(.874f+w*.5f),3.114f-.087f*r,-.148f,w,.024f,.023f,r==0?orange:timber,Metal);
                }
                if(shopGlass)
                {
                    var p=V(s*1.52f,.279f,.091f);var q=V(s*1.52f,2.54f,.091f);
                    var u=V(s*6.81f,2.54f,.091f);var v=V(s*6.81f,.279f,.091f);
                    Quad(p,q,u,v,Chalk,FinishType.StoreGlass);
                    Quad(v,u,q,p,Chalk,FinishType.StoreGlass);
                }

                // Bande de repérage sur le vitrage, dégagée à hauteur de regard.
                B(s*3.316f,.91f,.09f,3.48f,.023f,.012f,orange,Display);
                B(s*3.316f,.969f,.09f,3.48f,.012f,.012f,canvas,Display);
                for(int j=0;j<4;j++)
                {
                    float x=s*(4.732f-j*.122f);
                    Tube(V(x,.748f,.091f),V(x+s*.091f,.871f,.091f),.018f,.018f,orange,Display,6,false);
                }

                // Les valises étagées au premier plan restent visibles depuis l’autre trottoir.
                Solid(s*3.45f,1.05f,.81f,3.5f,2.1f,1.22f);
                B(s*3.45f,.185f,.81f,3.5f,.29f,1.22f,ink);
                B(s*3.45f,.33f,.81f,3.5f,.06f,1.22f,oak);
                for(int j=0;j<3;j++)
                {
                    int index=s>0?j:2-j;
                    float px=s*(2.37f+j*1.076f),h=.27f+.298f*index;
                    B(px,.36f+h*.5f,.855f,.93f,h,1.04f,index==1?slate:timber);
                    B(px,.36f+h,.855f,.963f,.045f,1.069f,canvas);
                    if(s<0&&j==1)Duffle(V(px,.3825f+h,.858f),right,0x972d2e,oak);
                    else Suitcase(V(px,.3825f+h,.87f),right,
                        s>0?paints[j]:j==0?0x62bbb1:0xe78439,.629f+index*.071f,j!=1);
                }
                owner.Lights.Showcase(group.TransformPoint(V(s*3.52f,2.43f,.23f)),group.forward*.39f,false);
                // Les deux retours accueillent les mannequins puis les rayons latéraux.
                Solid(s*6.1f,1.72f,3.45f,1.8f,3.44f,6.50f);
                B(s*6,.15f,.951f,1.6f,.22f,1.51f,timber);
                B(s*6,1.812f,1.62f,1.6f,3.26f,.14f,0x9a9b9c);
                B(s*6,2.525f,.97f,1.6f,.086f,1.284f,ink,Metal);
                B(s*6,2.478f,.713f,1.326f,.017f,.258f,light,Glow);
                Bust(s*6,s<0?ink:canvas,s<0?orange:0xbb4138);
                owner.Lights.Showcase(group.TransformPoint(V(s*6,2.368f,.352f)),group.forward*.49f,false);

                var axis=Vector3.back*s;
                B(s*6.189f,1.735f,4.18f,.16f,3.408f,5.00f,0x575959);
                B(s*5.666f,.165f,4.18f,.904f,.246f,5.0f,ink);
                B(s*5.646f,2.978f,4.18f,.913f,.273f,5.0f,timber);
                for(int i=0;i<4;i++)
                {
                    float z=1.746f+1.619f*i;
                    B(s*5.665f,1.56f,z,.936f,2.656f,.068f,ink,Metal);
                    B(s*5.206f,1.56f,z,.018f,2.596f,.026f,orange,Metal);
                }
                for(int row=0;row<3;row++)
                {
                    float y=.343f+row*.811f;
                    B(s*5.664f,y-.029f,4.18f,.922f,.058f,4.992f,oak);
                    B(s*5.336f,y-.075f,4.18f,.055f,.022f,4.82f,light,Display);
                    for(int i=0;i<3;i++)
                    {
                        float z=2.551f+1.619f*i;
                        bool hard=(s<0&&row<2)||(row==2&&i==1);
                        int color=(i*2+row*3+(s<0?1:4))%paints.Length;
                        if(hard)
                        {
                            Suitcase(V(s*5.614f,y,z-.296f),axis,paints[color],.58f,false);
                            Suitcase(V(s*5.57f,y,z+.325f),axis,paints[(color+3)%7],.427f,true);
                        }
                        else
                        {
                            bool pair=(i+row)%2==0;
                            Duffle(V(s*5.581f,y,pair?z-.367f:z),axis,paints[color],row==1?canvas:strap);
                            if(pair)Duffle(V(s*5.581f,y,z+.367f),axis,ink,orange);
                        }
                    }
                }

                B(s*1.43f,.055f,3.488f,.016f,.008f,6.30f,orange);
                B(s*3.53f,3.382f,4.91f,.105f,.116f,9.6f,ink,Metal);
                for(int k=0;k<4;k++)
                {
                    var hook=V(s*3.53f,3.33f,1.136f+k*1.807f);
                    var lens=hook+V(s*.133f,-.208f,0);
                    Tube(hook,lens,.069f,.098f,ink,Metal,12);
                    Tube(lens,lens+V(s*.016f,-.025f,0),.084f,.079f,light,Glow,12);
                }
                owner.Lights.Lantern(group.TransformPoint(V(s*4.235f,2.57f,4.10f)));
            }

            // Dos du comptoir. Vitrine centrale de voyage, deux niches de valises.
            Solid(0,1.714f,(lot.d+desk)*.5f,lot.w,3.428f,lot.d-desk);
            B(0,.535f,desk+.407f,10.41f,.984f,.806f,ink);
            B(0,1.075f,desk+.407f,10.41f,.096f,.814f,oak);
            B(0,.93f,desk+.013f,10.342f,.041f,.026f,orange,Display);
            for(int j=-20;j<=20;j++)
                B(j*.25f,.535f,desk+.012f,.205f,.658f,.023f,j%3==0?timber:tan);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*4.044f;
                B(x,1.748f,9.06f,3.19f,3.416f,.297f,timber);
                B(x,1.815f,8.9f,2.817f,2.53f,.045f,0x303132);
                B(s*5.9f,1.712f,7.86f,1.413f,3.411f,2.30f,0x575959);
                for(int j=0;j<2;j++)
                {
                    float y=.774f+j*1.111f;
                    B(x,y-.052f,8.45f,2.831f,.104f,.87f,oak);
                    for(int k=-1;k<=1;k++)
                        Suitcase(V(x+k*.821f,y,8.514f),right,paints[(s+3*k+5+j)%7],.66f-k*.056f,k==0);
                }
                Shaft(s*1.868f,2.723f,6.945f,.713f,.013f,.013f,ink,Metal);
                Shaft(s*1.868f,2.517f,6.945f,.215f,.264f,.096f,orange,Metal,22);
                Shaft(s*1.868f,2.487f,6.945f,.035f,.237f,.237f,light,Glow,22);
                owner.Lights.Lantern(group.TransformPoint(V(s*1.868f,2.371f,6.945f)));
            }
            B(0,1.732f,9.122f,4.95f,3.422f,.186f,0x484a4b);
            for(int j=0;j<3;j++)
                B(0,3.315f-j*.069f,9.014f,4.795f,.019f,.041f,orange,Metal);
            Emblem(0,2.228f,9.003f,1.814f);
            Duffle(V(-2.726f,1.123f,7.076f),right,0x963831,canvas);
            Suitcase(V(3.411f,1.123f,7.091f),right,0xe9ac32,.65f,true);
            B(.607f,1.164f,7.15f,.334f,.082f,.243f,ink);
            Shaft(.607f,1.205f,7.15f,.149f,.057f,.042f,chrome,Metal);
            Shell(V(.607f,1.464f,7.15f),right,.493f,.301f,.065f,.037f,strap,Metal);
            B(.607f,1.46f,7.116f,.117f,.034f,.017f,chrome,Metal);

            // Les rails de plafond donnent de la profondeur à l'axe de vente.
            for(int i=0;i<3;i++)
            {
                float z=.903f+i*1.972f;
                B(0,3.336f,z,3.747f,.116f,.213f,ink,Metal);
                B(0,3.266f,z,3.653f,.043f,.145f,light,Glow);
            }
            owner.Lights.Lantern(group.TransformPoint(V(0,2.99f,2.31f)));
        }
    }
}
