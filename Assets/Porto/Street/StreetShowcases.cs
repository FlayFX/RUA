using Lot=Porto.CityPlan.Lot;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // 3,60 m de profondeur réelle derrière le vitrage. Le rez-de-chaussée
        // conserve son volume de collision tant que le commerce n'est pas jouable.
        void PoliceShowroom(Lot l,int stone)
        {
            float w=l.w,edge=w/2,bay=edge-1.52f;
            const int frame=0x19304a,band=0x6481ae,lamp=0xcce5ff,wall=0xd2c7ad;
            B(0,1.8f,(l.d+3.6f)/2,w,3.6f,l.d-3.6f,wall);
            B(0,3.08f,1.79f,w,1.04f,3.62f,frame);
            B(0,.05f,1.71f,w,.1f,3.78f,0x8a806f);
            B(0,3.043f,-.108f,w-.22f,.748f,.25f,frame);
            B(0,3.457f,-.16f,w-.05f,.062f,.37f,stone);
            B(0,2.635f,-.207f,w-.22f,.07f,.472f,Ink,Metal);
            B(0,2.585f,-.36f,w-.42f,.031f,.061f,lamp,Glow);
            // Porte en retrait, joints cachés par les profilés.
            B(0,1.32f,1.73f,2.14f,2.63f,3.64f,frame);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*(1.125f+bay/2);
                B((edge-.195f)*s,1.33f,1.664f,.39f,2.66f,3.86f,stone);
                B(.507f*s,1.36f,-.137f,.986f,2.4f,.093f,Ink,Metal);
                Quad(V(.507f*s-.426f,.32f,-.191f),V(.507f*s-.426f,2.454f,-.191f),
                     V(.507f*s+.426f,2.454f,-.191f),V(.507f*s+.426f,.32f,-.191f),0x1e272e,Gloss,0x6d8088);
                B(.507f*s,1.4f,-.2f,.85f,.043f,.033f,band);
                Shaft(s*.15f,.865f,-.29f,.504f,.024f,.024f,Chrome,Metal,16);
                foreach(float y in new[]{.882f,1.35f})B(s*.15f,y,-.239f,.038f,.04f,.115f,Iron,Metal);

                float u=x-bay/2,v=x+bay/2;
                Quad(V(u,.106f,3.585f),V(u,2.552f,3.585f),V(v,2.552f,3.585f),V(v,.106f,3.585f),
                     Tone(wall,.4f),Display,wall);
                B(x,.535f,3.56f,bay,.874f,.053f,frame);
                B(x,1.034f,3.56f,bay,.107f,.05f,band);
                B(x,.149f,-.112f,bay,.116f,.128f,frame,Metal);
                B(x,.218f,-.167f,bay,.025f,.072f,band,Metal);
                if(shopGlass)
                    Quad(V(u,.2f,-.1f),V(u,2.549f,-.1f),V(v,2.549f,-.1f),V(v,.2f,-.1f),Chalk,FinishType.StoreGlass);
                foreach(float b in new[]{u,v})
                {
                    B(b,1.324f,-.083f,.103f,2.54f,.2f,Ink,Metal);
                    B(b,1.333f,-.19f,.032f,2.52f,.024f,frame,Metal);
                }
                for(int j=0;j<3;j++)
                {
                    float z=.375f+j*1.359f;
                    B(x,2.511f,z,bay-.18f,.104f,.129f,Iron,Metal);
                    B(x,2.451f,z,bay-.31f,.028f,.089f,lamp,Glow);
                }
                owner.Lights.Showcase(group.TransformPoint(V(x,2.343f,.089f)),group.forward,true);
                PoliceWindow(x,bay);
            }
        }
    }
}
