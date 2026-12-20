using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        static readonly int[] DisplayInks =
        {
            0x346674, 0xcc6542, 0xe4bb6a, 0xf1ddb1, 0x823b37, 0x497468, 0x323d52
        };

        // A single, readable motif above each counter. No props outside the glass.
        void StillLife(Trade trade,float x,float w,int side,int frame)
        {
            int level=ArtPass.Level;
            bool night=trade==Trade.Bar || trade==Trade.Club;
            float top=night ? 1.07f : .805f;
            B(x,(top+.31f)/2,.631f,w-.018f,top-.31f,.874f,frame);
            if (level<=3) B(x,top-.049f,.639f,w-.016f,.098f,.918f,night?0x865947:0x926e54,Display);
            if (level==4 && side==1) return;
            int n=level==2 ? 5 : level==3 ? 3 : 1;
            for (int i=0; i<n; ++i)
            {
                float slot=w/(n+.6f), cx=x+slot*(i-(n-1)*.5f);
                float h=.414f+.12f*((i+side+1)%3);
                int dye=i%2==0 ? 0xb48352 : 0x596960;
                switch (trade)
                {
                    case Trade.Bar:
                        Shaft(cx,top,.66f,h*.68f,.103f,.098f,dye,Display,10);
                        Shaft(cx,top+h*.68f,.66f,h*.32f,.048f,.044f,dye,Display,10);
                        break;
                    case Trade.Club:
                        B(cx,top+h*.58f,1.854f,Min(.27f,slot*.61f),h*1.16f,.086f,
                            level==2 ? 0xc8687e : 0x986483,Display);
                        break;
                    case Trade.Books:
                        B(cx,top+h*.5f,.67f,Min(.44f,slot*.91f),h,.343f,dye,Display);
                        break;
                    case Trade.Records:
                        Album(cx,top+Min(.482f,slot*.46f),.715f,Min(.964f,slot*.92f),i%2);
                        break;
                    case Trade.Florist:
                        Shaft(cx,top,.674f,.319f,.115f,.167f,dye,Display,10);
                        Oval(V(cx,top+.347f+h*.313f,.674f),V(Min(slot*.46f,.322f),h*.447f,.24f),0x4d735b,Display,12);
                        break;
                    case Trade.Pastry:
                        Oval(V(cx,top+.123f,.67f),V(Min(.36f,slot*.45f),.144f,.198f),0xc18749,Display,12);
                        break;
                    case Trade.Ceramics:
                        float r=Min(slot*.432f,.251f);
                        Shaft(cx,top,.705f,h*.46f,r*.65f,r,dye,Display,12);
                        Shaft(cx,top+h*.46f,.705f,h*.54f,r,r*.37f,dye,Display,12);
                        break;
                }
            }
        }

        void ShopDisplay(Trade trade,float x,float w,int side,int wood)
        {
            const float z=1.781f;
            int accent=trade==Trade.Pastry ? 0x255d51 : trade==Trade.Records ? Ink : 0x805836;
            B(x,1.396f,2.103f,w,2.019f,.108f,accent,Display);
            B(x,1.396f,2.034f,w-.139f,1.867f,.077f,
              trade==Trade.Records?0x59403a:0xba8755,Display);
            B(x,.419f,.766f,w-.012f,.536f,.758f,Soil,Display);
            B(x,.453f,.364f,w-.059f,.468f,.069f,accent,Display);
            B(x,.278f,.322f,w-.117f,.023f,.036f,Brass,Metal);
            B(x,.655f,.322f,w-.117f,.027f,.036f,Brass,Metal);
            B(x,.722f,.741f,w,.078f,.86f,0xe6c99d,Display);
            B(x,.791f,.738f,w-.196f,.064f,.684f,0xad703d,Display);
            float top=.823f;
            if (trade==Trade.Pastry)
            {
                Bakery(x,w,side,top);
                return;
            }
            if (trade==Trade.Florist)
            {
                B(x,.974f,z,w,.109f,.436f,Soil,Display);
                for(int i=-1;i<=1;i++)
                {
                    float cx=x+i*w*.289f;
                    Planter(cx,1.029f,z,.179f,i+side);
                    Planter(cx,top,.747f,i==0?.254f:.199f,i-side);
                }
                for(int j=-1;j<=1;j+=2)
                {
                    float dx=x+j*w*.367f;
                    Shaft(dx,2.195f,1.528f,.582f,.012f,.012f,Brass,Metal,6);
                    for(int k=-1;k<=1;k+=2)
                        Tube(V(dx,2.2f,1.528f),V(dx+k*.11f,1.894f,1.528f),.008f,.008f,Brass,Metal,5);
                    Planter(dx,1.713f,1.528f,.113f,0);
                }
                return;
            }
            int shelves=trade==Trade.Books ? 4 : 3;
            for(int i=0;i<shelves;i++)
            {
                float y=.535f+i*1.857f/shelves;
                B(x,y,z,w,.066f,.515f,Soil,Display);
                B(x,y+.019f,1.519f,w,.022f,.024f,Brass,Metal);
                if(trade==Trade.Books)
                {
                    int count=FloorToInt(w/.143f);
                    for(int j=0;j<count;j++)
                    {
                        if ((i+j)%9==4) continue;
                        int k=(j*11+i*7+side*2+3)%DisplayInks.Length;
                        float h=.242f+.028f*((j+i*3)%6);
                        float dx=x+w*((j+.5f)/count-.5f);
                        B(dx,y+.033f+h*.5f,z,w/count-.013f,h,.284f,DisplayInks[k],Display);
                        B(dx,y+h-.033f,z-.145f,w/count-.047f,.021f,.014f,0xecc582,Display);
                    }
                }
                else if(trade==Trade.Ceramics)
                {
                    for(int j=-2;j<=2;j++)
                        Vase(x+j*w*.181f,y+.033f,z,.337f+.071f*((j+2+i)%3),.11f+(j%2==0?.017f:0),i+j+3);
                }
                else
                {
                    for (int j=-1;j<=1;j++)
                        Album(x+j*w*.282f,y+.302f,z,.539f,i+j+3);
                }
            }
            for(int j=-1;j<=1;j++)
            {
                float cx=x+j*w*.274f;
                if(trade==Trade.Ceramics)
                {
                    float height=j==0?.954f:.536f;
                    Vase(cx,top,.723f,height,height*.275f,j+2+side);
                }
                else if(trade==Trade.Books)
                {
                    for(int i=0;i<4+j;i++)
                    {
                        int hue=DisplayInks[(i+2+j)%DisplayInks.Length];
                        B(cx+.028f*(i%2),top+i*.094f+.047f,.721f,.503f,.094f,.404f,hue,Display);
                        B(cx+.028f*(i%2),top+i*.094f+.043f,.514f,.38f,.047f,.021f,Cream,Display);
                    }
                    B(cx,top+(4+j)*.094f+.191f,.691f,.286f,.382f,.082f,wood,Display);
                    B(cx,top+(4+j)*.094f+.24f,.645f,.228f,.061f,.024f,Cream,Display);
                }
                else
                {
                    Album(cx,top+.371f,.735f,.742f,2+j+side);
                    if(j==0)
                        Tube(V(cx+.213f,top+.671f,.628f),V(cx+.213f,top+.671f,.573f),.254f,.254f,
                             Ink,Gloss,24);
                }
            }
        }

        void Bakery(float x,float w,int side,float top)
        {
            B(x,.615f,1.786f,w,.871f,.61f,0x7e583f,Display);
            B(x,1.073f,1.752f,w,.057f,.713f,Cream,Display);
            if(side<0)
            {
                // Two tiers of bread behind a fine brass frame.
                for(int shelf=0;shelf<2;shelf++)
                {
                    float y=top+.319f*shelf;
                    B(x,y+.021f,.755f,w-.25f,.042f,.582f,Soil,Display);
                    int count=FloorToInt((w-.31f)/.508f);
                    for(int j=0;j<count;j++)
                    {
                        float cx=x+(.5f+j-count*.5f)*.509f;
                        if(shelf==0) CustardTart(cx,y+.044f,j);
                        else Loaf(cx,y+.044f,j);
                    }
                }
                for(int i=-1;i<=1;i+=2)
                    Shaft(x+i*(w*.5f-.168f),top,.49f,.717f,.018f,.018f,Brass,Metal,7);
                B(x,top+.71f,.628f,w-.174f,.054f,.342f,Brass,Metal);
                B(x,top+.674f,.657f,w-.262f,.022f,.157f,Warm,Glow);
                for(int j=-1;j<=1;j++)
                    FlourJar(x+w*j*.268f,1.102f,1.752f,j==0?.633f:.514f);
            }
            else
            {
                // Cafe wall with a brass espresso machine and a panel of cups.
                B(x,1.704f,1.936f,w-.14f,1.144f,.124f,0x27413c,Display);
                B(x,1.693f,1.687f,w-.176f,.048f,.337f,0x79523d,Display);
                for(int i=0;i<2;i++)
                    for(int j=-3;j<=3;j++)
                    {
                        float cx=x+w*j*.112f,y=1.102f+i*.615f;
                        bool stacked=(j+i)%2==0;
                        Cup(cx,y,1.692f,stacked?.142f:.203f,Chalk);
                        if(stacked) Cup(cx,y+.156f,1.692f,.142f,0x73a395);
                    }
                float mx=x-w*.19f;
                B(mx,top+.043f,.708f,1.056f,.088f,.474f,Ink,Metal);
                B(mx,top+.31f,.881f,1.01f,.561f,.187f,0x326453,Display);
                B(mx,top+.54f,.724f,1.144f,.236f,.447f,0xad5f29,Display);
                B(mx,top+.652f,.724f,1.169f,.033f,.468f,Brass,Metal);
                B(mx,top+.433f,.724f,1.169f,.026f,.464f,Brass,Metal);
                B(mx,top+.548f,.498f,.944f,.147f,.017f,0x422c24,Display);
                B(mx,top+.064f,.466f,1.062f,.025f,.013f,Chrome,Metal);
                B(mx,top+.67f,.724f,1.108f,.024f,.416f,Ink,Metal);
                for(int n=-2;n<=2;n++)
                    Cup(mx+n*.194f,top+.682f,.731f,.118f,Chalk);
                for(int j=-1;j<=1;j+=2)
                {
                    float cx=mx+j*.257f;
                    var gauge=V(cx,top+.549f,.483f);
                    Tube(gauge,gauge+Vector3.back*.019f,.069f,.062f,Brass,Metal,14);
                    Tube(gauge+Vector3.back*.021f,gauge+Vector3.back*.024f,.054f,.054f,Chalk,Display,14);
                    Tube(gauge+Vector3.back*.026f,gauge+V(-.023f,.036f,-.026f),.005f,.004f,Ink,Clay,5);
                    Oval(gauge+V(j*.162f,0,-.013f),Vector3.one*.022f,0xdf481e,Display,8);
                    Shaft(cx,top+.312f,.633f,.113f,.061f,.098f,Chrome,Metal,10);
                    Shaft(cx,top+.267f,.633f,.055f,.019f,.037f,Ink,Metal,8);
                    Tube(V(cx,top+.334f,.582f),V(cx+j*.131f,top+.322f,.396f),.017f,.028f,Iron,Metal,8);
                    Cup(cx,top+.088f,.639f,.124f,Chalk);
                }
                for(int j=0;j<3;j++)
                {
                    float cx=x+.348f+j*.341f;
                    float high=.264f+.118f*(j%2);
                    Shaft(cx,top,.718f,high,.128f,.128f,j%2==1?0x963f29:0xbf7541,Display,12);
                    Shaft(cx,top+high,.718f,.041f,.136f,.125f,Brass,Metal,12);
                    B(cx,top+high*.5f,.589f,.142f,.093f,.018f,Cream,Display);
                }
            }
        }

        void Cup(float x,float y,float z,float h,int glaze)
        {
            Shaft(x,y,z,h*.11f,h*.711f,h*.768f,glaze,Display,10);
            Shaft(x,y+h*.11f,z,h*.888f,h*.344f,h*.564f,glaze,Display,12);
            Shaft(x,y+h,z,h*.028f,h*.577f,h*.56f,Brass,Metal,12);
            Shaft(x,y+h*1.027f,z,.004f,h*.476f,h*.476f,Soil,Display,10);
            Vector3 Handle(float angle) => V(x+h*(.44f+Cos(angle)*.316f),y+h*(.567f+Sin(angle)*.244f),z);
            for(int i=0;i<5;i++)
                Tube(Handle((i*.2f-.5f)*PI),Handle((i*.2f-.3f)*PI),.008f,.008f,glaze,Display,5,false);
        }

        // Tilt the custard towards the glass so the central browning is
        // visible even from the opposite pavement.
        void CustardTart(float x,float y,int variant)
        {
            Shaft(x,y,.731f,.019f,.181f,.196f,Cream,Display,14);
            var p=V(x,y+.084f,.73f);
            var n=V(0,.931f,-.364f);
            Tube(p-n*.021f,p+n*.091f,.109f,.163f,0xca6923,Display,14);
            Tube(p+n*.071f,p+n*.096f,.164f,.168f,0xe59639,Display,14);
            Tube(p+n*.093f,p+n*.105f,.146f,.144f,0xffc349,Display,14);
            for(int i=0;i<4;i++)
            {
                float a=i*2.4f+variant;
                var q=p+n*.107f+V(.083f*Cos(a),.029f*Sin(a),.074f*Sin(a));
                Oval(q,V(.032f,.009f,.029f),0xa84c1a,Display,6);
            }
        }

        void Loaf(float x,float y,int variant)
        {
            var c=V(x,y+.104f,.731f);
            var r=variant%2==0 ? V(.221f,.107f,.169f) : V(.196f,.123f,.174f);
            Oval(c,r,variant%3==1?0xe5a448:0xc96a29,Display,14);
            for(int k=-1;k<=1;k++)
            {
                Vector3 Slash(float t)
                {
                    float u=k*.381f+.137f*t;
                    return c+Vector3.Scale(r,V(u,Sqrt(1-u*u)*Sin(t),-Sqrt(1-u*u)*Cos(t)));
                }
                for(int j=0;j<4;j++)
                    Tube(Slash(.18f+.31f*j),Slash(.49f+.31f*j),j==0?.004f:.014f,
                         j==3?.004f:.014f,0xffda92,Display,5,false);
            }
        }

        void FlourJar(float x,float y,float z,float h)
        {
            Shaft(x,y,z,h*.793f,.173f,.181f,0xb88149,Display,14);
            Shaft(x,y+.793f*h,z,.129f*h,.18f,.135f,0xad7143,Display,14);
            Shaft(x,y+.918f*h,z,.082f*h,.154f,.137f,0x552f1f,Display,14);
            Oval(V(x,y+h+.027f,z),Vector3.one*.038f,Brass,Metal,8);
            Oval(V(x,y+h*.438f,z-.171f),V(.086f,.105f,.012f),Cream,Display,10);
            B(x,y+h*.438f,z-.185f,.109f,.023f,.016f,Soil,Display);
        }

        void Vase(float x,float y,float z,float h,float r,int variant)
        {
            int body=variant%3==0 ? 0xe4bb8a : variant%3==1 ? 0xe5e0cc : 0x558e96;
            int ribbon=variant%3==0?0x944c37:0x2e5274;
            float neck=variant%2==1?.542f:.341f;
            void Ring(float a,float b,float u,float v,int colour)
                => Tube(V(x,y+h*a,z),V(x,y+h*b,z),r*u,r*v,colour,Display,14,false);
            Ring(0,.11f,.734f,.84f,body);
            Ring(.11f,.42f,.84f,1,body);
            Ring(.42f,.475f,1,1,ribbon);
            Ring(.475f,.567f,1,.973f,body);
            Ring(.567f,.608f,.973f,.949f,ribbon);
            Ring(.608f,.724f,.949f,.78f,body);
            Ring(.724f,.826f,.78f,neck,body);
            Ring(.826f,.95f,neck,neck,body);
            Shaft(x,y+h*.95f,z,h*.05f,r*neck,r*(neck+.09f),ribbon,Display);
            Shaft(x,y+h,z,.003f,r*neck*.891f,r*neck*.891f,Iron,Display);
        }

        void Album(float x,float y,float z,float w,int n)
        {
            B(x,y,z,w,w,.072f,DisplayInks[n%DisplayInks.Length],Display);
            Tube(V(x,y,z-.037f),V(x,y,z-.049f),w*.419f,w*.419f,0x222732,Gloss,22);
            Tube(V(x,y,z-.049f),V(x,y,z-.062f),w*.136f,w*.136f,n%2==0?Cream:0xffb142,Display,12);
        }

        void Planter(float x,float y,float z,float r,int index)
        {
            int pot=index%2==0?0xbc693f:0xe1ca94;
            Shaft(x,y,z,r*1.49f,r*.738f,r,pot,Display,12);
            Shaft(x,y+r*1.46f,z,r*.175f,r*1.078f,r*1.073f,pot,Display,12);
            Shaft(x,y+r*1.64f,z,.008f,r*.934f,r*.934f,Soil,Display,10);
            var origin=V(x,y+r*1.631f,z);
            for(int i=0;i<16;i++)
            {
                var d=Radial(i*2.4f+index);
                var edge=Vector3.Cross(d,Vector3.up)*r*.437f;
                var tip=origin+r*(d*(i<8 ? 1.45f : .784f)+Vector3.up*(.91f+(i%5)*.402f));
                var middle=(tip+origin)*.5f+Vector3.up*r*.576f;
                int green=i%2==0?0x376939:0x648639;
                Quad(origin,middle+edge,tip,middle-edge,green,Display);
                Quad(origin,middle-edge,tip,middle+edge,Tone(green,.85f),Display);
                if (i%3==0 && index!=0)
                    Oval(tip,Vector3.one*r*.281f,index>0 ? 0xf27f5a : 0xe8b947,Display,6);
            }
        }
    }
}
