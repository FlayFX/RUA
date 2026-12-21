namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Le parvis des Forges est traversant. L'auvent porte sur les jambages,
        // sans poteaux à esquiver entre le trottoir et l'accueil.
        void MaisonForges(CityPlan.Lot lot)
        {
            const int chaux=0xe4dac5, bois=0xd7a86f, terre=0xad563c, pin=0x185359,
                baie=0x233b3c, zinc=0x354348, laiton=0xd29f52, opale=0xffedc7;
            float bord=lot.w*.5f, fond=lot.d-.22f;
            void Paroi(float x,float y,float z,float w,float h,float d,int teinte)
            {
                B(x,y,z,w,h,d,teinte);
                Solid(x,y,z,w,h,d);
            }
            Paroi(0,3.52f,lot.d/2,lot.w,.16f,lot.d,chaux);
            Paroi(0,1.72f,lot.d-.11f,lot.w,3.44f,.22f,chaux);
            Paroi(0,3.05f,.1f,lot.w,.78f,.2f,pin);
            Solid(0,0,lot.d/2,lot.w,.08f,lot.d);
            Panel(V(-bord,.04f,0),V(-bord,.04f,lot.d),V(bord,.04f,lot.d),V(bord,.04f,0),
                lot.w/4,lot.d/4,FinishType.Limestone);
            // Grille encastrée au niveau de la dalle.
            Stripe(0,.58f,2.54f,1,zinc,.043f);
            for(int i=0;i<12;i++)Stripe(0,.137f+i*.08f,2.49f,.047f,0x575c58,.046f);

            for(int s=-1;s<=1;s+=2)
            {
                Paroi(s*(bord-.11f),1.72f,(fond+.2f)/2,.22f,3.44f,fond-.2f,chaux);
                // Deux baies de trois carreaux toute hauteur. Passage central de 2,64 m.
                Solid(s*(bord+1.32f)/2,1.33f,.1f,bord-1.32f,2.66f,.2f);
                B(s*5.1f,1.33f,.1f,.8f,2.66f,.2f,terre);
                B(s*5.095f,.19f,-.031f,.81f,.38f,.1f,zinc);
                B(s*5.095f,1.905f,-.069f,.81f,3.05f,.148f,terre);
                for(int j=0;j<4;j++)
                    B(s*(4.794f+j*.201f),1.90f,-.162f,.169f,3.04f,.07f,
                        j%2==0?0xc86b4a:0xb85d42);

                B(s*1.41f,1.33f,.1f,.18f,2.66f,.2f,pin);
                B(s*1.41f,1.33f,-.039f,.161f,2.66f,.08f,bois);
                B(s*3.1f,.151f,.1f,3.2f,.302f,.2f,baie);
                B(s*3.1f,.31f,.079f,3.23f,.052f,.23f,zinc,Metal);
                B(s*3.1f,2.643f,.1f,3.2f,.07f,.175f,baie);
                B(s*3.1f,2.128f,.1f,3.2f,.056f,.13f,baie);
                for(int j=0;j<=3;j++)
                    B(s*(1.53f+j*1.047f),1.47f,.1f,.059f,2.32f,.17f,baie,Metal);
                if(shopGlass)
                {
                    float x=s*3.1f;
                    var a=V(x-1.57f,.327f,.097f);var b=V(x-1.57f,2.63f,.097f);
                    var c=V(x+1.57f,2.63f,.097f);var d=V(x+1.57f,.327f,.097f);
                    Quad(a,b,c,d,chaux,FinishType.StoreGlass);
                    Quad(d,c,b,a,chaux,FinishType.StoreGlass);
                }
                // Bande de repérage du vitrage et poignée du coulissant replié.
                for(int j=0;j<3;j++)
                    B(s*(2.0535f+j*1.047f),1.143f,.097f,.976f,.04f,.008f,0xa2cabd);
                B(s*1.735f,1.25f,.037f,.045f,.62f,.047f,laiton,Metal);
                for(int j=0;j<2;j++)
                    B(s*1.735f,1.005f+.49f*j,.073f,.048f,.048f,.063f,laiton,Metal);
                B(s*3.08f,3.111f,-.041f,3.205f,.642f,.092f,bois);
                for(int j=0;j<15;j++)
                    B(s*(1.59f+j*.213f),3.108f,-.113f,.037f,.646f,.06f,0xb07d4c);

                // Tirants et sous-face de la marquise. Les trois têtes sous
                // le même toit donnent son insigne à la maison sans grand texte.
                Tube(V(s*1.294f,3.49f,-.021f),V(s*1.294f,2.91f,-1.457f),
                    .023f,.023f,zinc,Metal);
                B(s*1.294f,3.482f,-.04f,.13f,.132f,.09f,zinc,Metal);
                Tube(V(0,3.24f,-1.731f),V(s*.456f,3.034f,-1.731f),.03f,.03f,opale,Display);
            }
            B(0,2.738f,-.78f,9.38f,.143f,1.582f,pin);
            B(0,2.822f,-.78f,9.416f,.04f,1.61f,zinc,Metal);
            B(0,2.878f,-.771f,2.77f,.127f,1.526f,pin);
            B(0,2.986f,-.78f,2.84f,.104f,1.61f,zinc,Metal);
            B(0,2.894f,-1.57f,2.81f,.3f,.071f,pin);
            B(0,3.017f,-1.636f,1.23f,.66f,.111f,pin);
            B(0,3.361f,-1.656f,1.28f,.035f,.166f,zinc,Metal);
            for(int j=0;j<7;j++)
                B(0,2.646f,-.131f-j*.209f,9.296f,.05f,.196f,bois);
            B(0,2.611f,-.769f,2.26f,.035f,.128f,opale,Glow);
            owner.Lights.Showcase(group.TransformPoint(V(0,2.55f,-.769f)),-group.forward*.46f,false);
            for(int j=-1;j<=1;j++)
            {
                float x=j*.185f, y=j==0?3.064f:2.984f;
                Tube(V(x,y,-1.676f),V(x,y,-1.738f),.07f,.07f,j==0?laiton:opale,Display,18);
                B(x,y-.144f,-1.705f,.143f,.094f,.066f,j==0?laiton:opale,Display);
            }
        }

        // Fresque du mur ouest. Le bec pointe vers le retour de la venelle.
        // Les aplats suivent la façade et ne prennent aucun espace de circulation.
        void MartinPecheur()
        {
            const int fond=0x234453, jade=0x3e8684, nuit=0x172f3b, ciel=0x6ec8c0,
                plume=0x258697, ivoire=0xf6e3c5, rouille=0xdc6639, or=0xf4b04e;
            void Cercle(float x,float y,float z,float r,int c)
            {
                var p=V(x,y,-z);
                var last=p+V(r,0,0);
                for(int i=1;i<=48;i++)
                {
                    float t=i*UnityEngine.Mathf.PI/24;
                    var next=p+V(r*UnityEngine.Mathf.Cos(t),r*UnityEngine.Mathf.Sin(t),0);
                    Tri(p,next,last,c);last=next;
                }
            }
            void Trait(float x,float y,float z,float w,float h,int c)=>
                Quad(V(x,y,-z),V(x,y+h,-z),V(x+w,y+h,-z),V(x+w,y,-z),c);
            void Pointe(float x1,float y1,float x2,float y2,float x3,float y3,float z,int c)
            {
                var a=V(x1,y1,-z);var b=V(x2,y2,-z);var d=V(x3,y3,-z);
                if((x2-x1)*(y3-y1)>(x3-x1)*(y2-y1))Tri(a,d,b,c);
                else Tri(a,b,d,c);
            }
            Trait(-4.13f,.56f,.025f,8.38f,2.93f,fond);
            Cercle(.83f,2.08f,.027f,1.16f,or);
            for(int j=0;j<3;j++)
            {
                float h=.72f+.134f*j;
                for(int i=0;i<7;i++)
                    Trait(-3.84f+1.07f*i+.22f*(j%2),h,.029f,.58f+.14f*((i+j)%3),.048f,(i+j)%4==0?ivoire:jade);
            }
            for(int i=0;i<7;i++)
            {
                float x=-3.85f+.197f*i;
                float y=1.91f+.238f*(i%4);
                Pointe(x,.61f,x+.14f,.61f,x-.35f,y,.032f,jade);
                Pointe(x+.09f,.61f,x+.15f,.61f,x+.59f,y-.39f,.033f,ciel);
            }
            // Dos, gorge et tête en vol rasant sur les reflets du canal.
            Pointe(-2.85f,1.37f,-.34f,2.1f,-.5f,1.72f,.034f,ciel);
            Pointe(-1.66f,1.69f,.12f,2.58f,.98f,1.84f,.036f,nuit);
            Cercle(.59f,1.92f,.037f,.59f,rouille);
            Pointe(-1.23f,1.68f,.66f,2.31f,.67f,1.33f,.038f,rouille);
            Cercle(1.06f,2.25f,.039f,.5f,ivoire);
            Pointe(-.11f,1.73f,1.27f,2.45f,-.51f,2.43f,.04f,plume);
            Cercle(.985f,2.403f,.041f,.51f,plume);
            Pointe(1.1f,2.51f,3.5f,2.05f,1.11f,2.17f,.043f,nuit);
            Pointe(1.37f,2.24f,3.54f,2.04f,1.37f,2.13f,.045f,rouille);
            Cercle(1.1f,2.44f,.047f,.125f,ivoire);
            Cercle(1.12f,2.44f,.049f,.084f,nuit);
            Pointe(.66f,2.33f,-2.14f,3.37f,-.86f,2.29f,.051f,ciel);
            Pointe(.56f,2.24f,-2.51f,3.05f,-1.04f,2.04f,.053f,plume);
            Pointe(.39f,2.13f,-2.61f,2.67f,-.81f,1.83f,.055f,nuit);
            for(int k=0;k<6;k++)
                Trait(-1.62f+.24f*k,2.29f-.046f*k,.057f,.155f,.056f,ciel);
        }

        void ForgesEtage(float eave)
        {
            // Les châssis suivent l'éclairage des logements du même îlot.
            const int lame=0xd4a068, creux=0x794d37, vert=0x23645e;
            Panel(V(-5.5f,3.69f,-.012f),V(-5.5f,eave,-.012f),
                V(5.5f,eave,-.012f),V(5.5f,3.69f,-.012f),2.75f,(eave-3.69f)/4,FinishType.Brick);
            B(0,6.264f,-.194f,10.59f,.081f,.426f,vert,Metal);
            B(0,4.018f,-.164f,10.59f,.115f,.36f,vert,Metal);
            for(int j=-1;j<=1;j++)
            {
                float x=j*3.495f;
                int variante=j==0?0:j<0?5:7;
                Casement(x,4.17f,2.23f,1.94f,Style.Stucco,creux,variante);
                WindowLife(x,4.17f,2.23f,1.94f,11*(cityWindowIndex++)+variante,false);
                for(int s=-1;s<=1;s+=2)
                {
                    B(x+s*1.209f,5.148f,-.139f,.103f,2.153f,.255f,vert);
                    for(int i=0;i<3;i++)
                        B(x+s*(1.311f+i*.157f),5.149f,-.234f,.089f,2.151f,.184f,
                            i==1?0xc18c59:lame);
                }
            }
        }
    }
}
